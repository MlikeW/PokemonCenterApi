using PokemonCenterApi.Endpoints.Models;

namespace PokemonCenterApi.Features.StepDefinitions.Context
{
    public class PokemonContext
    {
        private readonly Dictionary<string, int> _pokemonIds = [];

        public PokemonModel? LastCreatedPokemon { get; set; }
        public PokemonModel? LastFetchedPokemon { get; set; }
        public PokemonAbsentModel? LastAbsentResponse { get; set; }

        public void Remember(string name, int id) => _pokemonIds[name] = id;

        public int GetId(string name) => _pokemonIds[name];
    }
}
