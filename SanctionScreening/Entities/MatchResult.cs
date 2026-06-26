namespace SanctionScreening.Entities
{
    public class MatchResult
    {
        public string Algorithm { get; set; }

        public double Score { get; set; }

        public bool IsMatch { get; set; }
    }
}
