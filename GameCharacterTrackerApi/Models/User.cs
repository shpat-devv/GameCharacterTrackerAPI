using System.ComponentModel.DataAnnotations;

namespace GameCharacterTrackerApi.Models;

public class User
{
    public int Id { get; set; }
    [StringLength(20, MinimumLength = 1)]
    public string? Username { get; set; }
    [StringLength(50, MinimumLength = 8)]
    public string? Password { get; set; }
    public int Points { get; set; }
}