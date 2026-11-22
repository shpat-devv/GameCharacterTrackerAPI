using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GameCharacterTrackerApi.Models;
using GameCharacterTrackerApi.Dtos;
using GameCharacterTrackerApi.Data;
using GameCharacterTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GameCharacterTrackerApi.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase //inherit Base Controller
{
    //inherit db context
    private readonly AppDbContext _db;
    private readonly AuthService _authService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserController(AppDbContext db, AuthService authService, IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _authService = authService;
        _passwordHasher = passwordHasher;
    }
    

    [HttpPost("login")] //returns raw string token, perhaps return response object
    public async Task<ActionResult<string>> Login(PostUserDto user)
    {
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Username.Trim() == user.Username.Trim());
        
        if (existingUser == null)
        {
            return Unauthorized("Invalid Credentials");
        }

        var passwordCheck = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.PasswordHash, user.Password);
        
        if (passwordCheck == PasswordVerificationResult.Success)
        {
            var token = _authService.CreateToken(existingUser);
            return Ok(token);
        }

        return Unauthorized("Invalid Credentials");
    }
    
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(PostUserDto user)
    {
        var newUser = new User
        {
            Username = user.Username,
            PasswordHash = user.Password,
            Role = UserRole.User,
            Points = 0
        };
        
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Username.Trim() == user.Username.Trim());

        if (existingUser != null)
        {
            return Conflict("Username already exists");
        }
    
        newUser.PasswordHash = _passwordHasher.HashPassword(newUser, newUser.PasswordHash);
        
        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();

        return Ok(newUser);
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _db.Users.FindAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return NoContent();
    }
    
    //Authentication testing
    [Authorize]
    [HttpGet]
    public IActionResult Authenticated()
    {
        return Ok("Authenticated");
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return Ok("You are an authenticated admin");
    }
}