using KochetovStreaming.Data;
using KochetovStreaming.Dtos;
using KochetovStreaming.Models;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Services;

public interface IPlaylistService
{
    Task<IReadOnlyList<PlaylistDto>> GetAllAsync(string? username);
    Task<PlaylistDetailsDto?> GetByIdAsync(int id);
    Task<ServiceResult<PlaylistDto>> CreateAsync(PlaylistInputDto dto);
    Task<ServiceResult> RenameAsync(int id, string name);
    Task<ServiceResult> DeleteAsync(int id);
    Task<ServiceResult> AddTrackAsync(int playlistId, int trackId);
    Task<ServiceResult> RemoveTrackAsync(int playlistId, int trackId);
}

public class PlaylistService : IPlaylistService
{
    private readonly AppDbContext _db;
    public PlaylistService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<PlaylistDto>> GetAllAsync(string? username)
    {
        var query = _db.Playlists.Include(p => p.Tracks).AsQueryable();
        if (!string.IsNullOrWhiteSpace(username))
            query = query.Where(p => p.Username == username);

        var list = await query.ToListAsync();
        return list.Select(p => (PlaylistDto) p).ToList();
    }

    public async Task<PlaylistDetailsDto?> GetByIdAsync(int id)
    {
        var p = await _db.Playlists.Include(x => x.Tracks).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return null;
        return (PlaylistDetailsDto) p;
    }

    public async Task<ServiceResult<PlaylistDto>> CreateAsync(PlaylistInputDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username))
            return ServiceResult<PlaylistDto>.BadRequest("Укажите username владельца");

        var user = await _db.Users.Include(u => u.Subscription).Include(u => u.Playlists)
                                  .FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user is null) return ServiceResult<PlaylistDto>.NotFound("Пользователь не найден");
        if (!user.canMakePlaylist())
            return ServiceResult<PlaylistDto>.Conflict("Достигнут лимит плейлистов для тарифа пользователя");

        var playlist = new Playlist { Name = dto.Name, Username = user.Username };
        _db.Playlists.Add(playlist);
        await _db.SaveChangesAsync();
        return ServiceResult<PlaylistDto>.Ok((PlaylistDto) playlist);
    }

    public async Task<ServiceResult> RenameAsync(int id, string name)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return ServiceResult.NotFound();
        playlist.Name = name;
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return ServiceResult.NotFound();
        _db.Playlists.Remove(playlist);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> AddTrackAsync(int playlistId, int trackId)
    {
        var playlist = await _db.Playlists.Include(p => p.Tracks).FirstOrDefaultAsync(p => p.Id == playlistId);
        if (playlist is null) return ServiceResult.NotFound("Плейлист не найден");
        var track = await _db.Tracks.FindAsync(trackId);
        if (track is null) return ServiceResult.NotFound("Трек не найден");

        if (!playlist.AddTrack(track)) return ServiceResult.Conflict("Трек уже есть в плейлисте");
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RemoveTrackAsync(int playlistId, int trackId)
    {
        var playlist = await _db.Playlists.Include(p => p.Tracks).FirstOrDefaultAsync(p => p.Id == playlistId);
        if (playlist is null) return ServiceResult.NotFound("Плейлист не найден");

        if (!playlist.RemoveTrack(trackId)) return ServiceResult.NotFound("Трека нет в плейлисте");
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
