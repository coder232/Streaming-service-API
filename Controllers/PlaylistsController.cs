using System.Linq;
using KochetovStreaming.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PlaylistsController(AppDbContext db) => _db = db;

    private static string Fmt(TimeSpan ts) => $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlaylistDto>>> GetAll([FromQuery] string? username)
    {
        var query = _db.Playlists.Include(p => p.Tracks).AsQueryable();
        if (!string.IsNullOrWhiteSpace(username))
            query = query.Where(p => p.Username == username);

        var list = await query.ToListAsync();
        return Ok(list.Select(p => new PlaylistDto(p.Id, p.Name, p.Username, p.Tracks.Count, Fmt(p.TotalDuration()))));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlaylistDetailsDto>> GetById(int id)
    {
        var p = await _db.Playlists.Include(x => x.Tracks).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        return Ok(new PlaylistDetailsDto(p.Id, p.Name, p.Username, Fmt(p.TotalDuration()),
                                         p.Tracks.Select(TrackDto.From).ToList()));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(PlaylistinputDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username)) return BadRequest("Укажите username владельца");

        var user = await _db.Users.Include(u => u.Subscription).Include(u => u.Playlists)
                                  .FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user is null) return NotFound("Пользователь не найден");
        if (!user.canMakePlaylist())
            return Conflict("Достигнут лимит плейлистов для тарифа пользователя");

        var playlist = new Playlist { Name = dto.Name, Username = user.Username };
        _db.Playlists.Add(playlist);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = playlist.Id },
                               new PlaylistDto(playlist.Id, playlist.Name, playlist.Username, 0, Fmt(TimeSpan.Zero)));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Rename(int id, PlaylistinputDto dto)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return NotFound();
        playlist.Name = dto.Name;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return NotFound();
        _db.Playlists.Remove(playlist);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/tracks/{trackId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTrack(int id, int trackId)
    {
        var playlist = await _db.Playlists.Include(p => p.Tracks).FirstOrDefaultAsync(p => p.Id == id);
        if (playlist is null) return NotFound("Плейлист не найден");
        var track = await _db.Tracks.FindAsync(trackId);
        if (track is null) return NotFound("Трек не найден");

        if (!playlist.AddTrack(track)) return Conflict("Трек уже есть в плейлисте");
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}/tracks/{trackId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveTrack(int id, int trackId)
    {
        var playlist = await _db.Playlists.Include(p => p.Tracks).FirstOrDefaultAsync(p => p.Id == id);
        if (playlist is null) return NotFound("Плейлист не найден");

        if (!playlist.RemoveTrack(trackId)) return NotFound("Трека нет в плейлисте");
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
