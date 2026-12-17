using KochetovStreaming.Services;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
    private readonly ILookupService _lookups;
    public LookupsController(ILookupService lookups) => _lookups = lookups;

    [HttpGet("genres")]
    public async Task<IActionResult> Genres() => Ok(await _lookups.GetGenresAsync());

    [HttpGet("albums")]
    public async Task<IActionResult> Albums() => Ok(await _lookups.GetAlbumsAsync());

    [HttpGet("musicians")]
    public async Task<IActionResult> Musicians() => Ok(await _lookups.GetMusiciansAsync());

    [HttpGet("subscriptions")]
    public async Task<IActionResult> Subscriptions() => Ok(await _lookups.GetSubscriptionsAsync());
}
