using System.ComponentModel.DataAnnotations;

namespace GameCharacterTrackerApi.Dtos;

public class CharacterDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Game { get; set; }
    public string? Role { get; set; }
    public int Power { get; set; }
    public int Rating { get; set; }
}

public class PostCharacterDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string Name { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string Game { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public required string Role { get; set; }
    public required int Power { get; set; }
    public required int Rating { get; set; }
}