namespace PokeAPI.Models
{
    public class PokemonMain
    {
        public int count { get; set; }
        public string? next { get; set; }
        public string? previous { get; set; }
        public List<Pokemon> results { get; set; } = new();
    }
    public class Pokemon
    {
        public string name { get; set; }
        public string url { get; set; }
    }

    public class PostPokemon
    {
        public int limit { get; set; }
        public int offset { get; set; }
    }



}
