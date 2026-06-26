using SanctionScreening.API.Data;
using SanctionScreening.Entities;
using System;

namespace SanctionScreening.Services
{
    public class UsageTrackingService
    {
        private readonly ScreeningDbContext _db;

        public UsageTrackingService(ScreeningDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(int clientId, string endpoint, string ip)
        {
            var log = new ApiUsageLog
            {
                ClientId = clientId,
                RequestTime = DateTime.UtcNow,
                Endpoint = endpoint,
                RequestCount = 1,
                IpAddress = ip
            };

            _db.ApiUsageLogs.Add(log);

            await _db.SaveChangesAsync();
        }
    }
}
