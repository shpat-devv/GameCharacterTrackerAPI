using System.ComponentModel.DataAnnotations;
using GameCharacterTrackerApi.Models;

namespace GameCharacterTrackerApi.Dtos;

public class PostUserDto
{
    [StringLength(20, MinimumLength = 1)]
    public required string Username { get; set; }

    [StringLength(50, MinimumLength = 8)]
    public required string Password { get; set; }
}

public class UpdateUserDto
{
    [StringLength(20, MinimumLength = 1)]
    public required string Username { get; set; }

    [StringLength(50, MinimumLength = 8)]
    public required string Password { get; set; }
    
    public required UserRole Role { get; set; }

    [Range(0, int.MaxValue)]
    public int Points { get; set; }
}

// never return PasswordHash to clients
public class UserResponseDto
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required UserRole Role { get; set; }
    public int Points { get; set; }
}