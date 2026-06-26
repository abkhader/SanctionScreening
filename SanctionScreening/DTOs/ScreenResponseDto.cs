namespace SanctionScreening.API.DTOs;

public class ScreenResponseDto
{
    public bool IsMatch { get; set; }
    public double MatchScore { get; set; }
    public string? MatchedName { get; set; }
}
