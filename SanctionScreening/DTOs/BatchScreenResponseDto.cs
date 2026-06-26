namespace SanctionScreening.API.DTOs;

public class BatchScreenResponseDto
{
    public List<ScreenResponseDto> Results { get; set; } = new();
}