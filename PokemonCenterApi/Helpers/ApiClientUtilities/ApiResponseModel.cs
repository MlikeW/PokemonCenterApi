using System.Net;
using System.Net.Http.Headers;

namespace PokemonCenterApi.Helpers.ApiClientHelper
{
    public class ApiResponseModel
    {
        public HttpStatusCode StatusCode { get; init; }
        public HttpResponseHeaders Headers { get; init; } = null!;
        public string Body { get; init; } = string.Empty;
    }
}
