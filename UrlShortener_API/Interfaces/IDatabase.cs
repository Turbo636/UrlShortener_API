using UrlShortener_API.Models;
using UrlShortener_API.Records;

namespace UrlShortener_API.Interfaces
{
    public interface IDatabase
    {
        Task<UserDto> RetrieveUser(string username, string password);

        Task<string> UpdateWallet(decimal amount);

        Task<List<UrlClicksDto>> RetrieveClicks(UserDto user);

        Task<bool> SaveShortUrl(UserDto user, string originalUrl, string shortUrl);

        Task<string> RetrieveUrl(string shortUrl);

        void InsertClick(string url);
    }
}
