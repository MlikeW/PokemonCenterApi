using PokemonCenterApi.Endpoints;
using PokemonCenterApi.Endpoints.Models;
using PokemonCenterApi.Features.StepDefinitions.Context;
using Reqnroll;

namespace PokemonCenterApi.Features.StepDefinitions
{
    [Binding]
    public class PokemonStepDefinitions(PokemonContext pokemonContext, ResponseContext responseContext, CreatedEntities createdEntities)
    {
        private readonly CreatePokemonEndpoint _createPokemonEndpoint = new CreatePokemonEndpoint(responseContext);
        private readonly DeletePokemonEndpoint _deletePokemonEndpoint = new DeletePokemonEndpoint(responseContext);
        private readonly GetPokemonEndpoint _getPokemonEndpoint = new GetPokemonEndpoint(responseContext);
        private readonly PokemonContext _pokemonContext = pokemonContext;
        private readonly ResponseContext _responseContext = responseContext;
        private readonly CreatedEntities _createdEntities = createdEntities;

        [When("I delete '{int}' pokemon")]
        public void WhenIDeletePokemon(int pokemonId)
        {
            _deletePokemonEndpoint.DeletePokemon(pokemonId);
            _createdEntities.RemovePokemon(pokemonId);
        }

        [When("I delete {string} pokemon by its id")]
        public void WhenIDeletePokemonByItsId(string name)
        {
            int pokemonId = _pokemonContext.GetId(name);
            _deletePokemonEndpoint.DeletePokemon(pokemonId);
            _createdEntities.RemovePokemon(pokemonId);
        }

        [When("I try to delete non-existing {string} pokemon by its id")]
        public void WhenITryToDeleteNonExistingPokemonByItsId(string name)
        {
            _deletePokemonEndpoint.DeletePokemon(_pokemonContext.GetId(name));
        }

        [Given("pokemon {string} is registered with id '{int}'")]
        public void GivenPokemonIsRegisteredWithId(string name, int id)
        {
            _pokemonContext.Remember(name, id);
        }

        [When("I add a new pokemon with name {string}")]
        public void WhenIAddANewPokemonWithName(string name)
        {
            var pokemon = _createPokemonEndpoint.AddPokemon(new PokemonModel(name));
            if (pokemon is not null)
            {
                _pokemonContext.LastCreatedPokemon = pokemon;
                _pokemonContext.Remember(name, pokemon.id);
                _createdEntities.AddPokemon(pokemon.id);
            }
        }

        [When("I get pokemon {string} by its id")]
        public void WhenIGetPokemonByItsId(string name)
        {
            _pokemonContext.LastFetchedPokemon = _getPokemonEndpoint.GetById<PokemonModel>(_pokemonContext.GetId(name));
        }

        [When("I try to get non-existing pokemon {string} by its id")]
        public void WhenITryToGetNonExistingPokemonByItsId(string name)
        {
            _pokemonContext.LastAbsentResponse = _getPokemonEndpoint.GetById<PokemonAbsentModel>(_pokemonContext.GetId(name));
        }

        [Then("the returned pokemon name is {string}")]
        public void ThenTheReturnedPokemonNameIs(string name)
        {
            Assert.That(_pokemonContext.LastFetchedPokemon!.name, Is.EqualTo(name));
        }

        [Then("the created pokemon name is {string}")]
        public void ThenTheCreatedPokemonNameIs(string name)
        {
            Assert.That(_pokemonContext.LastCreatedPokemon!.name, Is.EqualTo(name));
        }

        [Then("the error message is {string}")]
        public void ThenTheErrorMessageIs(string message)
        {
            Assert.That(_pokemonContext.LastAbsentResponse!.message, Is.EqualTo(message));
        }

        [Then("the response status code is '{int}'")]
        public void ThenTheResponseStatusCodeIs(int statusCode)
        {
            Assert.That((int)_responseContext.LastResponse!.StatusCode, Is.EqualTo(statusCode));
        }
    }
}
