using System.Text.Json.Serialization;

namespace UrlShortener_API.Records
{
    public class CreateUrlRequest
    {
        [JsonPropertyName("url")]
        public string Url { get; set; }
        public UserDto User { get; set; }
    }
}
