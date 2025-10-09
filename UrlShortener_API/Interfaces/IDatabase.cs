using UrlShortener_API.Models;
using UrlShortener_API.Records;

namespace UrlShortener_API.Interfaces
{
    public interface IDatabase
    {
        Task<UserDto> RetrieveUser(string username, string password);

        Task<string> UpdateWallet(decimal amount);

        Task<UserDto> RetrieveClicks(UserDto user);

        Task<bool> SaveShortUrl(UserDto user, string originalUrl, string shortUrl);
    }
}
