using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using UrlShortener_API.Interfaces;
using UrlShortener_API.Records;

namespace UrlShortener_API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly IUrl _urlService;


        public UrlController(IUrl url)
        {
            _urlService = url;


        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateShortUrl([FromBody] CreateUrlRequest request)
        {
            if (string.IsNullOrEmpty(request.Url))
                return BadRequest("URL cannot be empty.");

            string shortUrl = Guid.NewGuid().ToString("N")[..6];
            //var shortUrl = $"https://short.ly/{Guid.NewGuid().ToString().Substring(0, 8)}";
            shortUrl = await _urlService.CreateShortUrl(request.User, request.Url, shortUrl);

            return Ok(new
            {
                originalUrl = request.Url,
                shortUrl
            });
        }
    }
}
