namespace SanctionScreening.Services
{
    public class RateLimiterService
    {
        private static Dictionary<int, List<DateTime>> requests = new();

        public bool IsAllowed(int clientId)
        {
            var now = DateTime.UtcNow;

            if (!requests.ContainsKey(clientId))
                requests[clientId] = new List<DateTime>();

            requests[clientId].RemoveAll(x => (now - x).TotalMinutes > 1);

            if (requests[clientId].Count >= 100)
                return false;

            requests[clientId].Add(now);

            return true;
        }
    }
}
