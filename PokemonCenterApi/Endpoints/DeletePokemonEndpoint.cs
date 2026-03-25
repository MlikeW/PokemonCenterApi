using PokemonCenterApi.Endpoints.Models;
using PokemonCenterApi.Features.StepDefinitions.Context;
using PokemonCenterApi.Helpers.Config;

namespace PokemonCenterApi.Endpoints
{
    public class DeletePokemonEndpoint(ResponseContext responseContext) : BaseEndpoint(responseContext)
    {
        protected override string Route => "pet";
        public PokemonAbsentModel? DeletePokemon(int pokemonId) =>
            Client.Delete<PokemonAbsentModel>($"{Route}/{pokemonId}", headers: new Dictionary<string, string>
            {
                [api_key] = AppConfig.ApiKey
            });
    }
}
