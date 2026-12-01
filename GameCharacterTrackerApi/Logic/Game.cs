using GameCharacterTrackerApi.Dtos;
using GameCharacterTrackerApi.Models;

namespace GameCharacterTrackerApi.Logic;

public class Game
{
    private static PostCharacterDto[] _characters =
    {
        new PostCharacterDto()
        {
            Name = "Bowser",
            Game = "Mario",
            Power = 100,
            Rating = 100,
            Role = "Dragon"
        },
        
        new PostCharacterDto()
        {
        Name = "Ganon",
        Game = "Zelda",
        Power = 500,
        Rating = 200,
        Role = "Spirit"
        },
        
        new PostCharacterDto()
        {
            Name = "The Rock",
            Game = "Real Life",
            Power = 30,
            Rating = 10,
            Role = "Douche"
        }
        
    };
    
    public enum CharacterResult
    {
        Win,
        Lose,
        Draw
    }
    
    public static CharacterResult Fight(GameCharacter character)
    {
        if (character.Power > _characters[new Random().Next(_characters.Length)].Power)
        {
            return CharacterResult.Win;
        } 
        
        if (character.Power < _characters[new Random().Next(_characters.Length)].Power)
        {
            return CharacterResult.Lose;
        }
        
        return CharacterResult.Draw;
    }
}