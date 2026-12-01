using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GameCharacterTrackerApi.Models;
using GameCharacterTrackerApi.Dtos;
using GameCharacterTrackerApi.Data;
using GameCharacterTrackerApi.Logic;
using Microsoft.AspNetCore.Authorization;

namespace GameCharacterTrackerApi.Controllers;

[ApiController]
[Route("api/characters")]
public class CharacterController : ControllerBase
{
    //inherit db context
    private readonly AppDbContext _db;
    public CharacterController(AppDbContext db)
    {
        _db = db;
    }
    
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<GameCharacter>>> GetCharacters()
    {
        var characters = _db.GameCharacters.AsNoTracking();

        if (!User.IsInRole("Admin"))
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            characters = characters.Where(character => character.UserId == userId);
        }

        return await characters.ToListAsync();
    }
    
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameCharacter>> GetCharacter(int id)
    {
        var character = await _db.GameCharacters.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        
        if (character == null)
        {
            return NotFound();
        }
        
        if (character.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
        {
            return Unauthorized();
        }

        return character;
    }
    
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<GameCharacter>> CreateCharacter(PostCharacterDto character)
    {
        var newCharacter = new GameCharacter
        {
            Name = character.Name,
            Game = character.Game,
            Role = character.Role,
            Power = character.Power,
            Rating = character.Rating,
            UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
        };

        _db.GameCharacters.Add(newCharacter);
        await _db.SaveChangesAsync();
    
        return CreatedAtAction(nameof(GetCharacter), new { id = newCharacter.Id }, newCharacter);
    }

    
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCharacter(int id, PostCharacterDto updatedCharacter)
    {
        var character = await _db.GameCharacters.FindAsync(id);

        if (character is null)
        {
            return NotFound();
        }
        
        if (character.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
        {
            return Unauthorized();
        }

        character.Name = updatedCharacter.Name;
        character.Game = updatedCharacter.Game;
        character.Role = updatedCharacter.Role;
        character.Power = updatedCharacter.Power;
        character.Rating = updatedCharacter.Rating;

        await _db.SaveChangesAsync();

        return NoContent();
    }


    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCharacter(int id)
    {
        var character = await _db.GameCharacters.FindAsync(id);
        
        if (character is null)
        {
            return NotFound();
        }
        
        if (character.UserId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
        {
            return Unauthorized();
        }

        _db.GameCharacters.Remove(character);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [Authorize]
    [HttpGet("fight/{id:int}")]
    public async Task<IActionResult> CharacterFight(int id)
    {
        //fight
        //return result

        var character = await _db.GameCharacters.FindAsync(id);
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        var user = _db.Users.Find(userId);
        
        if (character is null)
        {
            return NotFound();
        }
        
        if (character.UserId != userId)
        {
            return Unauthorized();
        }

        var result = Game.Fight(character);

        if (result == Game.CharacterResult.Win)
        {
            user.Points += 100;
            await _db.SaveChangesAsync();
        }
        
        if (result == Game.CharacterResult.Lose)
        {
            user.Points -= 50;
            await _db.SaveChangesAsync();
        }

        return Ok(result);
    }
}