using System.ComponentModel.DataAnnotations;

namespace SanctionScreening.API.Entities;

public class SanctionEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string? Nationality { get; set; }
}