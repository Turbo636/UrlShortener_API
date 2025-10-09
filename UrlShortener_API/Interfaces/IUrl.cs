using UrlShortener_API.Records;

namespace UrlShortener_API.Interfaces
{
    public interface IUrl
    {
        Task<string> CreateShortUrl(UserDto user, string url, string shortUrl);

        Task<object> RetrieveClicks(UserDto user);
    }
}
