namespace PokemonCenterApi.Endpoints.Models
{
    public class PokemonModel(string name)
    {
        public int id { get; set; } = Random.Shared.Next(1, int.MaxValue);
        public PokemonCategoryModel category { get; set; } = default!;
        public string name { get; set; } = name;
        public List<string> photoUrls { get; set; } = default!;
        public List<PokemonTagModel> tags { get; set; } = default!;
        public string status { get; set; } = default!;
    }
}