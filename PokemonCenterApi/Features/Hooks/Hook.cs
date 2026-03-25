using Reqnroll;
using PokemonCenterApi.Endpoints;
using PokemonCenterApi.Features.StepDefinitions.Context;

namespace PokemonCenterApi.Features.Hooks
{
    [Binding]
    public class Hook(CreatedEntities createdEntities, ResponseContext responseContext)
    {
        private readonly CreatedEntities _createdEntities = createdEntities;
        private readonly DeletePokemonEndpoint _deletePokemonEndpoint = new DeletePokemonEndpoint(responseContext);

        [AfterScenario]
        public void AfterScenarioCleanupPokemons()
        {
            var ids = _createdEntities.GetAllPokemon().ToList();
            foreach (var id in ids)
            {
                try
                {
                    _deletePokemonEndpoint.DeletePokemon(id);
                }
                finally
                {
                    _createdEntities.RemovePokemon(id);
                }
            }
        }
    }
}

