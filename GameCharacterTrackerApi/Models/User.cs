using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GameCharacterTrackerApi.Models;


[Index(nameof(Username), IsUnique = true)]
public class User
{
    public int Id { get; set; }

    [MaxLength(20)]
    public required string Username { get; set; }

    [MaxLength(300)]
    public required string PasswordHash { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    public int Points { get; set; }
}