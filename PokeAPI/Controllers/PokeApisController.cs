using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokeAPI.Models;
using PokeAPI.Services.Interfaces;
using System.Net.Http.Headers;

namespace PokeAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class PokeApisController : ControllerBase
    {
        private readonly IPokeApi _pokeApi;
        public PokeApisController(IPokeApi pokeApi)
        {
            _pokeApi = pokeApi;
        }
        [HttpPost]

        public async Task<PokemonMain> GetPokemon([FromBody] PostPokemon postPokemon )
        {
            int a = postPokemon.limit;
            return await _pokeApi.GetAllPokemonAsync(postPokemon);
            
             
        }

    }
}
