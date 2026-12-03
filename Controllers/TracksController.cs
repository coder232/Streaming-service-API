using KochetovStreaming.Dtos;
using KochetovStreaming.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TracksController : ControllerBase
{
    private readonly ITrackService _tracks;
    public TracksController(ITrackService tracks) => _tracks = tracks;

    [HttpGet]
    public async Task<IActionResult> GetAll(int? genreId, string? search) =>
        Ok(await _tracks.GetAllAsync(genreId, search));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var track = await _tracks.GetByIdAsync(id);
        return track is null ? NotFound() : Ok(track);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(TrackInputDto dto)
    {
        var result = await _tracks.CreateAsync(dto);
        if (!result.IsOk) return this.ToErrorResult(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, TrackInputDto dto)
    {
        var result = await _tracks.UpdateAsync(id, dto);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tracks.DeleteAsync(id);
        return result.IsOk ? NoContent() : this.ToErrorResult(result);
    }
}
