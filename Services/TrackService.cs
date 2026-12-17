using KochetovStreaming.Data;
using KochetovStreaming.Dtos;
using KochetovStreaming.Models;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Services;

public interface ITrackService
{
    Task<IReadOnlyList<TrackDto>> GetAllAsync(int? genreId, string? search);
    Task<TrackDto?> GetByIdAsync(int id);
    Task<ServiceResult<TrackDto>> CreateAsync(TrackInputDto dto);
    Task<ServiceResult> UpdateAsync(int id, TrackInputDto dto);
    Task<ServiceResult> DeleteAsync(int id);
}

public class TrackService : ITrackService
{
    private readonly AppDbContext _db;
    public TrackService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<TrackDto>> GetAllAsync(int? genreId, string? search)
    {
        var query = _db.Tracks
            .Include(t => t.Musicians)
            .Include(t => t.Bands)
            .AsQueryable();

        if (genreId.HasValue)
            query = query.Where(t => t.GenreId == genreId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(s));
        }

        var tracks = await query.OrderBy(t => t.Name).ToListAsync();
        return tracks.Select(t => (TrackDto)t).ToList();
    }

    public async Task<TrackDto?> GetByIdAsync(int id)
    {
        var track = await _db.Tracks
            .Include(t => t.Musicians)
            .Include(t => t.Bands)
            .FirstOrDefaultAsync(t => t.Id == id);
        return track is null ? null : (TrackDto)track;
    }

    public async Task<ServiceResult<TrackDto>> CreateAsync(TrackInputDto dto)
    {
        if (!await _db.Genres.AnyAsync(g => g.Id == dto.GenreId))
            return ServiceResult<TrackDto>.BadRequest("Жанр не найден");
        if (!await _db.Albums.AnyAsync(a => a.Id == dto.AlbumId))
            return ServiceResult<TrackDto>.BadRequest("Альбом не найден");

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
        return ServiceResult<TrackDto>.Ok((TrackDto)track);
    }

    public async Task<ServiceResult> UpdateAsync(int id, TrackInputDto dto)
    {
        var track = await _db.Tracks.Include(t => t.Musicians).FirstOrDefaultAsync(t => t.Id == id);
        if (track is null) return ServiceResult.NotFound();
        if (!await _db.Genres.AnyAsync(g => g.Id == dto.GenreId)) return ServiceResult.BadRequest("Жанр не найден");
        if (!await _db.Albums.AnyAsync(a => a.Id == dto.AlbumId)) return ServiceResult.BadRequest("Альбом не найден");

        track.Name = dto.Name;
        track.Duration = TimeSpan.FromSeconds(dto.DurationSeconds);
        track.ReleaseDate = dto.ReleaseDate;
        track.GenreId = dto.GenreId;
        track.AlbumId = dto.AlbumId;
        if (dto.MusicianIds is not null)
            track.Musicians = await _db.Musicians.Where(m => dto.MusicianIds.Contains(m.Id)).ToListAsync();

        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var track = await _db.Tracks.FindAsync(id);
        if (track is null) return ServiceResult.NotFound();
        _db.Tracks.Remove(track);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
