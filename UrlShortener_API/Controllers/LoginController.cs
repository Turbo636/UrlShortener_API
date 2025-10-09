using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UrlShortener_API.Interfaces;
using UrlShortener_API.Records;

namespace UrlShortener_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly IAuthentication _authService;

        public LoginController(IAuthentication authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Please provide details.");

            var user = await _authService.AuthenticateUser(request.Username, request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials.");

            var token = _authService.GenerateJwtToken(user);

            return Ok(new
            {
                Message = "Login successful",
                User = user,
                Token = token.Result
            });
        }
    }
}
