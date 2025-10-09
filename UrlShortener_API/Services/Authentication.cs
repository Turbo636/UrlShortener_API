using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UrlShortener_API.Interfaces;
using UrlShortener_API.Records;

namespace UrlShortener_API.Services
{
    public class Authentication : IAuthentication
    {
        private readonly IDatabase _db;
        private readonly IConfiguration _config;

        public Authentication(IConfiguration config, IDatabase db)
        {
            _config = config;
            _db = db;
        }
        public async Task<UserDto> AuthenticateUser(string username, string password)
        {
            UserDto user = await _db.RetrieveUser(username, await HashPassword(password));

            return user;
        }

        private async Task<string> HashPassword(string password)
        {
            return await Task.Run(() =>
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    // Convert the input string to bytes and compute hash
                    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                    // Convert byte array to hexadecimal string
                    StringBuilder builder = new StringBuilder();
                    foreach (byte b in bytes)
                        builder.Append(b.ToString("x2"));

                    return builder.ToString().ToUpper(); // matches your sample hash casing
                }
            });
        }

        public async Task<string> GenerateJwtToken(UserDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MySuperSecureJwtSecretKey_ISitMEyouARElookingFOR_1234567890")); // keep in appsettings
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("UserId", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: "URLSHORTERNER",
                audience: "URLSHORTERNER",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
