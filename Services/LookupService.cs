using KochetovStreaming.Data;
using KochetovStreaming.Dtos;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Services;
public interface ILookupService
{
    Task<IReadOnlyList<GenreLookupDto>> GetGenresAsync();
    Task<IReadOnlyList<AlbumLookupDto>> GetAlbumsAsync();
    Task<IReadOnlyList<MusicianLookupDto>> GetMusiciansAsync();
    Task<IReadOnlyList<SubscriptionLookupDto>> GetSubscriptionsAsync();
}

public class LookupService : ILookupService
{
    private readonly AppDbContext _db;
    public LookupService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<GenreLookupDto>> GetGenresAsync() =>
        await _db.Genres.AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GenreLookupDto { Id = g.Id, Name = g.Name })
            .ToListAsync();

    public async Task<IReadOnlyList<AlbumLookupDto>> GetAlbumsAsync() =>
        await _db.Albums.AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new AlbumLookupDto { Id = a.Id, Name = a.Name, ReleaseDate = a.ReleaseDate })
            .ToListAsync();

    public async Task<IReadOnlyList<MusicianLookupDto>> GetMusiciansAsync() =>
        await _db.Musicians.AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MusicianLookupDto { Id = m.Id, Name = m.Name, MonthlyListeners = m.MonthlyListeners })
            .ToListAsync();

    public async Task<IReadOnlyList<SubscriptionLookupDto>> GetSubscriptionsAsync() =>
        await _db.Subscriptions.AsNoTracking()
            .OrderBy(s => s.Cost)
            .Select(s => new SubscriptionLookupDto
            {
                Id = s.Id,
                Benefits = s.Benefits,
                Cost = s.Cost,
                DurationMonths = s.DurationMonths,
                HasAds = s.HasAds
            })
            .ToListAsync();
}
