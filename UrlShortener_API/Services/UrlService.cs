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
        public async Task<bool> CreateShortUrl(UserDto user, string url, string shortUrl)
        {
            var shortUrlSaved = await _db.SaveShortUrl(user, url, shortUrl);
            
            return shortUrlSaved;
        }

        public async Task<List<UrlClicksDto>> RetrieveClicks(UserDto user)
        {
            return await _db.RetrieveClicks(user);
        }

        public async Task<string> RetrieveOriginalUrl(string shortUrl)
        {
            return await _db.RetrieveUrl(shortUrl);
        }

        public void InsertClicks(string url)
        {
            _db.InsertClick(url);
        }
    }
}
