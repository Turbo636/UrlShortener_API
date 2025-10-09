using System.Data.SqlClient;
using UrlShortener_API.Interfaces;
using UrlShortener_API.Models;
using UrlShortener_API.Records;

namespace UrlShortener_API.Database
{
    public class Database : IDatabase
    {
        private readonly string _connectionString = "Server=.;Database=UrlShortener;Trusted_Connection=True;TrustServerCertificate=True;";

        public Task<UserDto> RetrieveClicks(UserModel user)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDto> RetrieveUser(string username, string password)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand($"SELECT Id, Username, FirstName, LastName, Email, PasswordHash FROM Users WHERE Username = '{username}'", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader["PasswordHash"].ToString();
                            if (storedHash == password)
                            {
                                return new UserDto
                                {
                                    Id = (int)reader["Id"],
                                    Username = reader["Username"].ToString(),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Email = reader["Email"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }

        public Task<string> UpdateWallet(decimal amount)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> SaveShortUrl(UserDto user, string originalUrl, string shortUrl)
        {
            const string sqlQuery = @"
                    INSERT INTO dbo.Urls (UserId, ShortUrl, OriginalUrl, UrlClicks, SharePercentage)
                    VALUES (@UserId, @ShortUrl, @OriginalUrl, @UrlClicks, @SharePercentage);
                ";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@UserId", user.Id);
                command.Parameters.AddWithValue("@ShortUrl", shortUrl);
                command.Parameters.AddWithValue("@OriginalUrl", originalUrl);
                command.Parameters.AddWithValue("@UrlClicks", 0);
                command.Parameters.AddWithValue("@SharePercentage", 10);

                await connection.OpenAsync();

                int rowsAffected = await command.ExecuteNonQueryAsync(); 

                return rowsAffected > 0; 
            }
        }

        public Task<UserDto> RetrieveClicks(UserDto user)
        {
            throw new NotImplementedException();
        }
    }
}
