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
            if (string.IsNullOrWhiteSpace(request.ShortUrl) || string.IsNullOrWhiteSpace(request.LongUrl))
                return BadRequest("URL cannot be empty.");


            //var shortUrl = $"https://short.ly/{Guid.NewGuid().ToString().Substring(0, 8)}";
            var created = await _urlService.CreateShortUrl(request.User, request.LongUrl, request.ShortUrl);

            if (!request.ShortUrl.Contains("http://localhost:8080")) request.ShortUrl = $"http://localhost:8080/{request.ShortUrl}";

            return Ok(new
            {
                originalUrl = request.LongUrl,
                shortUrl = request.ShortUrl
            });
        }


        [Authorize]
        [HttpPost("clicks")]
        public async Task<IActionResult> RetrieveUserUrlClicks([FromBody] UserDto request)
        {
            var urlClicks = await _urlService.RetrieveClicks(request);
            return Ok(urlClicks);
        }

        [AllowAnonymous]
        [HttpGet("{shortCode}")]
        public async Task<IActionResult> GetOriginalUrl(string shortCode)
        {
            if (string.IsNullOrWhiteSpace(shortCode)) return BadRequest("Please provide shortCode");

            var link = await _urlService.RetrieveOriginalUrl(shortCode);
            if (link == null)
                return NotFound(new { message = "Link not found" });

            //link.ClickCount++;
            _urlService.InsertClicks(shortCode);

            return Ok(new { originalUrl = link });
        }
    }
}
