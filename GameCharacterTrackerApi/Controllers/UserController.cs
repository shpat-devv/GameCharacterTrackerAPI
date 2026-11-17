using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GameCharacterTrackerApi.Models;
using GameCharacterTrackerApi.Dtos;
using GameCharacterTrackerApi.Data;

namespace GameCharacterTrackerApi.Controllers;

//Create API Controller for User
[ApiController]
[Route("api/user")]
public class UserController : ControllerBase //inherit Base Controller
{
    //inherit db context
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }
    
    //Define Request Types
    [HttpPost("{opt}")]
    public async Task<ActionResult<User>> CreateUser(string opt, PostUserDto user)
    {
        //Create user
        var newUser = new User
        {
            Username = user.Username,
            Password = user.Password,
            Points = 0
        };
        
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Username == user.Username);
        PasswordHasher<User> passwordHasher = new PasswordHasher<User>();

        if (opt == "r")
        {
            //Check if username already exists
            if (existingUser != null)
            {
                return Conflict("Username already exists");
            }
        
            //Hash Password
            newUser.Password = passwordHasher.HashPassword(newUser, newUser.Password);
        
            //Add user to database
            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            return Accepted();
        }
        
        if (opt == "l")
        {
            if (existingUser == null)
            {
                return NotFound("User not found");
            }
            
            if (passwordHasher.VerifyHashedPassword(existingUser, existingUser.Password, user.Password) == PasswordVerificationResult.Success)
            {
                return Accepted();
            }

            return Unauthorized("Invalid password");
        }

        return BadRequest();
    }
}