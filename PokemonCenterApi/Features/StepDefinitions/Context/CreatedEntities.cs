namespace PokemonCenterApi.Features.StepDefinitions.Context
{
    public class CreatedEntities
    {
        private readonly HashSet<int> _createdPokemonIds = [];

        public void AddPokemon(int id) => _createdPokemonIds.Add(id);

        public void RemovePokemon(int id) => _createdPokemonIds.Remove(id);

        public IEnumerable<int> GetAllPokemon() => [.. _createdPokemonIds];

        public void Clear() => _createdPokemonIds.Clear();
    }
}
