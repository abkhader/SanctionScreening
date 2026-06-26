namespace SanctionScreening.API.DTOs;

public class ScreenRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
}
