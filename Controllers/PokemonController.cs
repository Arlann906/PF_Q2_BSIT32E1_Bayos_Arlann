using Microsoft.AspNetCore.Mvc;

namespace PokemonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        [HttpGet("{name}")]
        public IActionResult GetPokemon(string name)
        {
            var pokemonList = new Dictionary<string, object>()
            {
                { "pikachu", new { id = 25, name = "pikachu", height = 4, weight = 60, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/25.png" } },
                { "bulbasaur", new { id = 1, name = "bulbasaur", height = 7, weight = 69, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/1.png" } },
                { "charmander", new { id = 4, name = "charmander", height = 6, weight = 85, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/4.png" } },
                { "squirtle", new { id = 7, name = "squirtle", height = 5, weight = 90, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/7.png" } },
                { "gengar", new { id = 94, name = "gengar", height = 15, weight = 405, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/94.png" } },
                { "mewtwo", new { id = 150, name = "mewtwo", height = 20, weight = 1220, spriteFrontDefault = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/150.png" } }
            };

            name = name.ToLower();

            if (pokemonList.ContainsKey(name))
            {
                return Ok(pokemonList[name]);
            }

            return NotFound("Pokemon not found");
        }
    }
}