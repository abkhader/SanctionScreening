using Microsoft.EntityFrameworkCore;
using SanctionScreening.API.Entities;
using SanctionScreening.Entities;

namespace SanctionScreening.API.Data;

public class ScreeningDbContext : DbContext
{
    public ScreeningDbContext(DbContextOptions<ScreeningDbContext> options)
        : base(options)
    {
    }

    public DbSet<SanctionEntity> Sanctions => Set<SanctionEntity>();
    public DbSet<ScreeningHistory> ScreeningHistories => Set<ScreeningHistory>();

    public DbSet<ApiUsageLog> ApiUsageLogs { get; set; }
    public DbSet<Client> Clients => Set<Client>();
}