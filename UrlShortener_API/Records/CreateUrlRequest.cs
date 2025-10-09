using System.Text.Json.Serialization;

namespace UrlShortener_API.Records
{
    public class CreateUrlRequest
    {
        [JsonPropertyName("longUrl")]
        public string LongUrl { get; set; }

        [JsonPropertyName("shortUrl")]
        public string ShortUrl { get; set; }
        public UserDto User { get; set; }
    }
}
