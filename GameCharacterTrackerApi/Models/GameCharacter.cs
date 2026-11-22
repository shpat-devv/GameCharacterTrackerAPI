using System.ComponentModel.DataAnnotations;

namespace GameCharacterTrackerApi.Models;

public class GameCharacter
{
    public int Id { get; set; }
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }
    [StringLength(50, MinimumLength = 1)]
    public string? Game { get; set; }
    [StringLength(50, MinimumLength = 1)]
    public string? Role { get; set; }
    public int Power { get; set; }
    public int Rating { get; set; }
    public required int  UserId { get; set; }
}