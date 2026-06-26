namespace SanctionScreening.API.DTOs;

public class BatchScreenRequestDto
{
    public List<ScreenRequestDto> Requests { get; set; } = new();
}