using System.Text.Json;

namespace PokemonCenterApi.Helpers.Config
{
    public static class AppConfig
    {
        private static readonly JsonDocument Document =
            JsonDocument.Parse(File.ReadAllText("appsettings.json"));

        public static string BaseUrl =>
            Document.RootElement.GetProperty(nameof(BaseUrl)).GetString()!;

        public static string ApiKey =>
            Document.RootElement.GetProperty(nameof(ApiKey)).GetString()!;
    }
}
