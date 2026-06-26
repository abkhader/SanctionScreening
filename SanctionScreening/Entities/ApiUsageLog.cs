namespace SanctionScreening.Entities
{
    public class ApiUsageLog
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public DateTime RequestTime { get; set; }

        public string Endpoint { get; set; }

        public int RequestCount { get; set; }

        public string IpAddress { get; set; }
    }
}
