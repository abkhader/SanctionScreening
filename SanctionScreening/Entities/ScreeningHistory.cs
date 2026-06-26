using System.ComponentModel.DataAnnotations;

namespace SanctionScreening.API.Entities;

public class ScreeningHistory
{
    [Key]
    public int Id { get; set; }
    public int? ClientId { get; set; }
    public Client? Client { get; set; }

    public string RequestName { get; set; } = string.Empty;

    public DateTime? RequestDateOfBirth { get; set; }

    public string? RequestNationality { get; set; }

    public double MatchScore { get; set; }

    public bool IsMatch { get; set; }

    public string? MatchedSanctionName { get; set; }

    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
}