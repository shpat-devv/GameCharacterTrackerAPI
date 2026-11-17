using System.ComponentModel.DataAnnotations;

namespace GameCharacterTrackerApi.Dtos;

public class PostUserDto
{
    [StringLength(20, MinimumLength = 1)]
    public string? Username { get; set; }
    [StringLength(50, MinimumLength = 8)]
    public string? Password { get; set; }
}