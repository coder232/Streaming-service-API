using KochetovStreaming.Dtos;
using KochetovStreaming.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistService _playlists;
    public PlaylistsController(IPlaylistService playlists) => _playlists = playlists;

    [HttpGet]
    public async Task<IActionResult> GetAll(string? username) =>
        Ok(await _playlists.GetAllAsync(username));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var playlist = await _playlists.GetByIdAsync(id);
        return playlist is null ? NotFound() : Ok(playlist);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(PlaylistInputDto dto)
    {
        var result = await _playlists.CreateAsync(dto);
        if (!result.IsOk) return this.ToErrorResult(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Rename(int id, PlaylistInputDto dto)
    {
        var result = await _playlists.RenameAsync(id, dto.Name);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _playlists.DeleteAsync(id);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }

    [HttpPost("{id:int}/tracks/{trackId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTrack(int id, int trackId)
    {
        var result = await _playlists.AddTrackAsync(id, trackId);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }

    [HttpDelete("{id:int}/tracks/{trackId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveTrack(int id, int trackId)
    {
        var result = await _playlists.RemoveTrackAsync(id, trackId);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }
}
