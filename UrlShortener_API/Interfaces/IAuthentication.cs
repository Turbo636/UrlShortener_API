using UrlShortener_API.Records;

namespace UrlShortener_API.Interfaces
{
    public interface IAuthentication
    {
        public Task<string> GenerateJwtToken(UserDto user);

        public Task<UserDto> AuthenticateUser(string username, string password);
    }
}
