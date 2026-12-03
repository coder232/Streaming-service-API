using KochetovStreaming.Data;
using KochetovStreaming.Dtos;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Services;

public interface IReportService
{
    Task<IReadOnlyList<PlaylistSummaryDto>> PlaylistsSummaryAsync(int minTracks);
    Task<IReadOnlyList<TrackDetailsDto>> TracksDetailsAsync(string? genre, int minSeconds);
    Task<IReadOnlyList<TopMusicianDto>> TopMusiciansAsync(int count);
    Task<IReadOnlyList<UserSubscriptionDto>> UsersSubscriptionsAsync(bool? withoutAds);
    Task<IReadOnlyList<GenreStatDto>> GenreStatsAsync();
}

public class ReportService : IReportService
{
    private readonly AppDbContext _db;
    public ReportService(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<PlaylistSummaryDto>> PlaylistsSummaryAsync(int minTracks)
    {
        var playlists = await _db.Playlists
            .Include(p => p.User).ThenInclude(u => u!.Subscription)
            .Include(p => p.Tracks)
            .ToListAsync();

        return playlists
            .Where(p => p.Tracks.Count >= minTracks)
            .Select(p => (PlaylistSummaryDto)p)
            .OrderByDescending(x => x.TracksCount)
            .ToList();
    }
    public async Task<IReadOnlyList<TrackDetailsDto>> TracksDetailsAsync(string? genre, int minSeconds)
    {
        var tracks = await _db.Tracks
            .Include(t => t.Genre).Include(t => t.Album)
            .Include(t => t.Musicians).Include(t => t.Bands)
            .ToListAsync();

        return tracks
            .Where(t => t.Duration.TotalSeconds >= minSeconds)
            .Where(t => string.IsNullOrWhiteSpace(genre) ||
                        t.Genre!.Name.Equals(genre, StringComparison.OrdinalIgnoreCase))
            .Select(t => (TrackDetailsDto)t)
            .ToList();
    }
    public async Task<IReadOnlyList<TopMusicianDto>> TopMusiciansAsync(int count)
    {
        var musicians = await _db.Musicians.Include(m => m.Tracks).Include(m => m.Bands).ToListAsync();

        return musicians
            .OrderByDescending(m => m.MonthlyListeners)
            .Take(count)
            .Select(m => (TopMusicianDto)m)
            .ToList();
    }
    public async Task<IReadOnlyList<UserSubscriptionDto>> UsersSubscriptionsAsync(bool? withoutAds)
    {
        var users = await _db.Users.Include(u => u.Subscription).Include(u => u.Playlists).ToListAsync();

        return users
            .Where(u => !withoutAds.HasValue || u.Subscription!.HasAds != withoutAds.Value)
            .Select(u => (UserSubscriptionDto)u)
            .ToList();
    }
    public async Task<IReadOnlyList<GenreStatDto>> GenreStatsAsync()
    {
        var genres = await _db.Genres.Include(g => g.Tracks).ToListAsync();

        return genres
            .Select(g => (GenreStatDto)g)
            .OrderByDescending(x => x.TracksCount)
            .ToList();
    }
}
