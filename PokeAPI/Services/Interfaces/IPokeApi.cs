using PokeAPI.Models;

namespace PokeAPI.Services.Interfaces
{
    public interface IPokeApi
    {
        Task<PokemonMain> GetAllPokemonAsync(PostPokemon postPokemon);
        Task<string> GetPokemonByNameAsync(string name);
        Task<string> GetPokemonByIdAsync(int id);
    }
}
