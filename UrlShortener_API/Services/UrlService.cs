using UrlShortener_API.Interfaces;
using UrlShortener_API.Records;

namespace UrlShortener_API.Services
{
    public class UrlService : IUrl
    {
        private readonly IDatabase _db;
        private readonly IConfiguration _config;

        public UrlService(IDatabase db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }
        public async Task<string> CreateShortUrl(UserDto user, string url, string shortUrl)
        {
            var shortUrlSaved = await _db.SaveShortUrl(user, url, shortUrl);
            if (shortUrlSaved)
            {
                return $"{_config.GetValue<string>("BaseUrl")}/{shortUrl}"; 
            }
            return "";
        }

        public Task<object> RetrieveClicks(UserDto user)
        {
            throw new NotImplementedException();
        }
    }
}
