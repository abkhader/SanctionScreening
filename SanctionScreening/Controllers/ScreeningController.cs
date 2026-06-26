using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using SanctionScreening.API.DTOs;
using SanctionScreening.API.Middleware;
using SanctionScreening.API.Services;
using SanctionScreening.Services;

namespace SanctionScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScreeningController : ControllerBase
{
    private readonly ScreeningService _service;
    private readonly UsageTrackingService _usageService;
    private readonly RateLimiterService _rateLimiter;

    public ScreeningController(
        ScreeningService service,
        UsageTrackingService usageService,
        RateLimiterService rateLimiter)
    {
        _service = service;
        _usageService = usageService;
        _rateLimiter = rateLimiter;
    }

    [HttpPost]
    public async Task<IActionResult> Screen(ScreenRequestDto request)
    {
        var clientId = (int)HttpContext.Items["ClientId"];

        if (!_rateLimiter.IsAllowed(clientId))
        {
            return StatusCode(429, "Rate limit exceeded");
        }

        var result = await _service.ScreenAsync(request);

        await _usageService.LogAsync(
            clientId,
            "screen",
            HttpContext.Connection.RemoteIpAddress?.ToString()
        );

        return Ok(result);
    }


    [HttpPost("batch")]
    public async Task<IActionResult> BatchScreen(BatchScreenRequestDto request)
    {
        var clientId = (int)HttpContext.Items["ClientId"];

        if (!_rateLimiter.IsAllowed(clientId))
        {
            return StatusCode(429, "Rate limit exceeded");
        }

        var result = await _service.BatchScreenAsync(request);

        await _usageService.LogAsync(
            clientId,
            "batch_screen",
            HttpContext.Connection.RemoteIpAddress?.ToString()
        );

        return Ok(result);
    }
}