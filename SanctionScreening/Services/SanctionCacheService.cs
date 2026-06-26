using Microsoft.EntityFrameworkCore;
using SanctionScreening.API.Data;
using SanctionScreening.API.Entities;

namespace SanctionScreening.API.Services;

public class SanctionCacheService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private List<SanctionEntity> _sanctions = new();

    public SanctionCacheService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task LoadAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ScreeningDbContext>();

        _sanctions = await context.Sanctions.AsNoTracking().ToListAsync();

        Console.WriteLine($"Loaded {_sanctions.Count} sanctions into memory.");
    }

    public List<SanctionEntity> GetAll()
    {
        return _sanctions;
    }
}