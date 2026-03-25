using PokemonCenterApi.Features.StepDefinitions.Context;
using PokemonCenterApi.Helpers.ApiClientUtilities;

namespace PokemonCenterApi.Endpoints
{
    public abstract class BaseEndpoint(ResponseContext responseContext)
    {
        protected readonly ApiClient Client = new(responseContext);
        protected const string api_key = "api_key";

        protected abstract string Route { get; }
    }
}
