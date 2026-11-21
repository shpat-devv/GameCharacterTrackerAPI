using GameCharacterTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

//EF (Entity Framework) Core is a lightweight version of EF, It's an ORM (Object-Relational Mapping)
//tool that allows developers to interact with databases using .NET objects. In this case GameCharacter will be the entity

//TODO: Primary Constructor fix
namespace GameCharacterTrackerApi.Data;

public class AppDbContext (DbContextOptions<AppDbContext> options) : DbContext (options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<GameCharacter> GameCharacters { get; set; } = null!; // DbSet is a collection of entities of type GameCharacter
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion(
                role => role.Value,                 // to database (string)
                value => UserRole.FromValue(value)  // from database
            );
    }
}