using UrlShortener_API.Records;

namespace UrlShortener_API.Interfaces
{
    public interface IUrl
    {
        Task<bool> CreateShortUrl(UserDto user, string url, string shortUrl);

        Task<object> RetrieveClicks(UserDto user);
    }
}
