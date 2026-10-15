using KochetovStreaming.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TracksController : ControllerBase
{
    private readonly AppDbContext _db;
    public TracksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrackDto>>> GetAll([FromQuery] int? genreId, [FromQuery] string? search)
    {
        var query = _db.Tracks.AsQueryable();
        if (genreId.HasValue)
            query = query.Where(t => t.GenreId == genreId.Value);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Name.ToLower().Contains(search.ToLower()));

        var tracks = await query.OrderBy(t => t.Name).ToListAsync();
        return Ok(tracks.Select(TrackDto.From));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrackDto>> GetById(int id)
    {
        var track = await _db.Tracks.FindAsync(id);
        return track is null ? NotFound() : Ok(TrackDto.From(track));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TrackDto>> Create(TrackInputDto dto)
    {
        if (!await _db.Genres.AnyAsync(g => g.Id == dto.GenreId)) return BadRequest("Жанр не найден");
        if (!await _db.Albums.AnyAsync(a => a.Id == dto.AlbumId)) return BadRequest("Альбом не найден");

        var track = new Track
        {
            Name = dto.Name,
            Duration = TimeSpan.FromSeconds(dto.DurationSeconds),
            ReleaseDate = dto.ReleaseDate,
            GenreId = dto.GenreId,
            AlbumId = dto.AlbumId
        };
        if (dto.MusicianIds is { Count: > 0 })
            track.Musicians = await _db.Musicians.Where(m => dto.MusicianIds.Contains(m.Id)).ToListAsync();

        _db.Tracks.Add(track);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = track.Id }, TrackDto.From(track));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, TrackInputDto dto)
    {
        var track = await _db.Tracks.Include(t => t.Musicians).FirstOrDefaultAsync(t => t.Id == id);
        if (track is null) return NotFound();
        if (!await _db.Genres.AnyAsync(g => g.Id == dto.GenreId)) return BadRequest("Жанр не найден");
        if (!await _db.Albums.AnyAsync(a => a.Id == dto.AlbumId)) return BadRequest("Альбом не найден");

        track.Name = dto.Name;
        track.Duration = TimeSpan.FromSeconds(dto.DurationSeconds);
        track.ReleaseDate = dto.ReleaseDate;
        track.GenreId = dto.GenreId;
        track.AlbumId = dto.AlbumId;
        if (dto.MusicianIds is not null)
            track.Musicians = await _db.Musicians.Where(m => dto.MusicianIds.Contains(m.Id)).ToListAsync();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var track = await _db.Tracks.FindAsync(id);
        if (track is null) return NotFound();
        _db.Tracks.Remove(track);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
