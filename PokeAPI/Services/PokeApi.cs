using PokeAPI.Models;
using PokeAPI.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PokeAPI.Services
{
    public class PokeApi : IPokeApi
    {
        public async Task<PokemonMain> GetAllPokemonAsync(PostPokemon postPokemon)
        {
            try
            {
                int limit = postPokemon.limit;
                int offset = postPokemon.offset;
                using var httpClient = new HttpClient();
                var response = await httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?limit={limit}&offset={offset}");
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var pokemonMain = JsonSerializer.Deserialize<PokemonMain>(response, options);
                if (pokemonMain != null)
                {
                    Console.WriteLine($"Total pokemons: {pokemonMain.count}");
                    foreach (var p in pokemonMain.results)
                    {
                        Console.WriteLine($"{p.name} → {p.url}");
                    }
                }
                else
                {
                    Console.WriteLine("Deserialization returned null");
                }
                return pokemonMain;

            }
            catch (Exception ex) {
                Console.WriteLine("Deserialization returned null");
                throw new Exception($"Ocurró un error inesperado", ex);
            }

        }

        public Task<string> GetPokemonByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetPokemonByNameAsync(string name)
        {
            Console.WriteLine("Deserialization returned null");
            throw new NotImplementedException();
        }
    }
}
