using Microsoft.EntityFrameworkCore;
using SanctionScreening.API.Data;

namespace SanctionScreening.API.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ScreeningDbContext db)
    {
        if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key missing");
            return;
        }

        var apiKey = extractedApiKey.ToString();

        var client = await db.Clients
            .FirstOrDefaultAsync(c => c.ApiKey == apiKey && c.IsActive);

        if (client == null)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        context.Items["Client"] = client;

        await _next(context);
    }
}