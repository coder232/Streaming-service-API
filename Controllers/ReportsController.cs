using KochetovStreaming.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    private static string Fmt(TimeSpan ts) => $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";

    [HttpGet("playlists-summary")]
    public async Task<IActionResult> PlaylistsSummary([FromQuery] int minTracks = 0)
    {
        var playlists = await _db.Playlists.Include(p => p.User).ThenInclude(u => u!.Subscription)
            .Include(p => p.Tracks)
            .ToListAsync();

        var result = playlists
            .Where(p => p.Tracks.Count >= minTracks)
            .Select(p => new
            {
                p.Id,
                Playlist = p.Name,
                Owner = p.Username,
                OwnerEmail = p.User!.Email,
                Subscription = p.User.Subscription!.Benefits,
                TracksCount = p.Tracks.Count,
                TotalDuration = Fmt(p.TotalDuration())
            })
            .OrderByDescending(x => x.TracksCount);
        return Ok(result);
    }

    [HttpGet("tracks-details")]
    public async Task<IActionResult> TracksDetails([FromQuery] string? genre, [FromQuery] int minSeconds = 0)
    {
        var tracks = await _db.Tracks
            .Include(t => t.Genre).Include(t => t.Album)
            .Include(t => t.Musicians).Include(t => t.Bands)
            .ToListAsync();

        var result = tracks
            .Where(t => t.Duration.TotalSeconds >= minSeconds)
            .Where(t => string.IsNullOrWhiteSpace(genre) ||
                        t.Genre!.Name.Equals(genre, StringComparison.OrdinalIgnoreCase))
            .Select(t => new
            {
                t.Id,
                Track = t.Name,
                Duration = t.DurationText(),
                Genre = t.Genre!.Name,
                Album = t.Album!.Name,
                Artists = t.Musicians.Select(m => m.Name).Concat(t.Bands.Select(b => b.Name)).ToList()
            });
        return Ok(result);
    }

    [HttpGet("top-musicians")]
    public async Task<IActionResult> TopMusicians([FromQuery] int count = 5)
    {
        var musicians = await _db.Musicians.Include(m => m.Tracks).Include(m => m.Bands).ToListAsync();

        var result = musicians
            .OrderByDescending(m => m.MonthlyListeners)
            .Take(count)
            .Select(m => new
            {
                m.Id,
                m.Name,
                m.MonthlyListeners,
                IsPopular = m.IsPopular(),
                TracksCount = m.Tracks.Count,
                Bands = m.Bands.Select(b => b.Name).ToList()
            });
        return Ok(result);
    }

    [HttpGet("users-subscriptions")]
    public async Task<IActionResult> UsersSubscriptions([FromQuery] bool? withoutAds)
    {
        var users = await _db.Users.Include(u => u.Subscription).Include(u => u.Playlists).ToListAsync();

        var result = users
            .Where(u => !withoutAds.HasValue || u.Subscription!.HasAds != withoutAds.Value)
            .Select(u => new
            {
                u.Username,
                u.Email,
                u.Role,
                Subscription = u.Subscription!.Benefits,
                u.Subscription.HasAds,
                MonthlyCost = u.Subscription.MonthlyCost(),
                PlaylistsCount = u.Playlists.Count,
                CanCreatePlaylist = u.canMakePlaylist()
            });
        return Ok(result);
    }

    [HttpGet("genre-stats")]
    public async Task<IActionResult> GenreStats()
    {
        var genres = await _db.Genres.Include(g => g.Tracks).ToListAsync();

        var result = genres
            .Select(g => new
            {
                Genre = g.Name,
                TracksCount = g.Tracks.Count,
                TotalDuration = Fmt(TimeSpan.FromTicks(g.Tracks.Sum(t => t.Duration.Ticks)))
            })
            .OrderByDescending(x => x.TracksCount);
        return Ok(result);
    }
}
