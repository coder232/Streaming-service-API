using KochetovStreaming.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;
    public ReportsController(IReportService reports) => _reports = reports;

    [HttpGet("playlists-summary")]
    public async Task<IActionResult> PlaylistsSummary(int minTracks = 0) =>
        Ok(await _reports.PlaylistsSummaryAsync(minTracks));

    [HttpGet("tracks-details")]
    public async Task<IActionResult> TracksDetails(string? genre, int minSeconds = 0) =>
        Ok(await _reports.TracksDetailsAsync(genre, minSeconds));

    [HttpGet("top-musicians")]
    public async Task<IActionResult> TopMusicians(int count = 5) =>
        Ok(await _reports.TopMusiciansAsync(count));

    [HttpGet("users-subscriptions")]
    public async Task<IActionResult> UsersSubscriptions(bool? withoutAds) =>
        Ok(await _reports.UsersSubscriptionsAsync(withoutAds));

    [HttpGet("genre-stats")]
    public async Task<IActionResult> GenreStats() =>
        Ok(await _reports.GenreStatsAsync());
}
