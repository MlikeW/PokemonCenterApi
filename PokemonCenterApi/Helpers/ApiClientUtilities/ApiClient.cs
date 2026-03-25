using PokemonCenterApi.Features.StepDefinitions.Context;
using PokemonCenterApi.Helpers.ApiClientHelper;
using PokemonCenterApi.Helpers.Config;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PokemonCenterApi.Helpers.ApiClientUtilities
{
    public class ApiClient(ResponseContext responseContext)
    {
        private static readonly HttpClient HttpClient = new()
        {
            BaseAddress = new Uri(AppConfig.BaseUrl)
        };

        private const string ApplicationJson = "application/json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly ResponseContext _responseContext = responseContext;

        public T? Get<T>(string endpoint, Dictionary<string, string>? headers = null) => Send<T>(HttpMethod.Get, endpoint, headers);

        public T? Post<T>(string endpoint, object body, Dictionary<string, string>? headers = null) => Send<T>(HttpMethod.Post, endpoint, headers, body);

        public T? Delete<T>(string endpoint, object? body = null, Dictionary<string, string>? headers = null) => Send<T>(HttpMethod.Delete, endpoint, headers, body);

        public T? Send<T>(HttpMethod method, string endpoint, Dictionary<string, string>? headers = null, object? body = null)
        {
            using var request = new HttpRequestMessage(method, endpoint);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(ApplicationJson));

            if (body is not null)
            {
                var json = JsonSerializer.Serialize(body, JsonOptions);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            if (headers is not null)
            {
                foreach (var (key, value) in headers)
                {
                    request.Headers.Add(key, value);
                }
            }

            var response = HttpClient.Send(request);
            return StoreAndDeserialize<T>(response);
        }

        private T? StoreAndDeserialize<T>(HttpResponseMessage response)
        {
            var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            _responseContext.LastResponse = new ApiResponseModel
            {
                StatusCode = response.StatusCode,
                Headers = response.Headers,
                Body = body
            };

            if (string.IsNullOrEmpty(body))
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(body, JsonOptions);
            }
            catch (JsonException)
            {
                return default;
            }
        }
    }
}
