using PokemonCenterApi.Endpoints.Models;
using PokemonCenterApi.Features.StepDefinitions.Context;

namespace PokemonCenterApi.Endpoints
{
    public class GetPokemonEndpoint(ResponseContext responseContext) : BaseEndpoint(responseContext)
    {
        protected override string Route => "pet";
        public T? GetById<T>(int pokemonId) => Client.Get<T>($"{Route}/{pokemonId}");
    }
}
