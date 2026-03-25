using PokemonCenterApi.Endpoints.Models;
using PokemonCenterApi.Features.StepDefinitions.Context;

namespace PokemonCenterApi.Endpoints
{
    public class CreatePokemonEndpoint(ResponseContext responseContext) : BaseEndpoint(responseContext)
    {
        protected override string Route => "pet";
        public PokemonModel? AddPokemon(PokemonModel pokemon) => Client.Post<PokemonModel>(Route, pokemon);

        //todo: public PokemonModel? AddEmptyPokemon() => Client.Post<PokemonModel>(Route, new PokemonModel(null, null, null, null, null, null));
    }
}
