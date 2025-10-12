using System.Data.SqlClient;
using UrlShortener_API.Interfaces;
using UrlShortener_API.Models;
using UrlShortener_API.Records;

namespace UrlShortener_API.Database
{
    public class Database : IDatabase
    {
        private readonly string _connectionString = "Server=.;Database=UrlShortener;Trusted_Connection=True;TrustServerCertificate=True;";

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

        public async Task<List<UrlClicksDto>> RetrieveClicks(UserDto user)
        {
            const string sqlQuery = @"
                SELECT ShortUrl, OriginalUrl, UrlClicks 
                FROM dbo.Urls
                WHERE UserId = @userId";

            var results = new List<UrlClicksDto>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sqlQuery, connection);
            command.Parameters.AddWithValue("@userId", user.Id);

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                results.Add(new UrlClicksDto
                {
                    ShortUrl = reader["ShortUrl"]?.ToString(),
                    OriginalUrl = reader["OriginalUrl"]?.ToString(),
                    Clicks = reader.IsDBNull(reader.GetOrdinal("UrlClicks"))
                        ? 0
                        : Convert.ToInt32(reader["UrlClicks"])
                });
            }

            return results;
        }


        public async Task<string> RetrieveUrl(string shortUrl)
        {
            var sqlQuery = "select OriginalUrl from dbo.Urls WHERE ShortUrl = @shortUrl";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@shortUrl", shortUrl);

                await connection.OpenAsync();

                var result = await command.ExecuteScalarAsync();

                return result?.ToString();
            }
        }

        public async void InsertClick(string url)
        {
            var urlId = await GetUrlIdAsync(url);
            const string sqlQuery = @"
                    INSERT INTO dbo.UrlClicks (ShortUrlId)
                    VALUES (@urlId);
                ";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {

                command.Parameters.AddWithValue("@urlId", urlId);

                connection.OpenAsync();

                int rowsAffected = command.ExecuteNonQuery();

                

            }
        }

        private async Task<int?> GetUrlIdAsync(string shortUrl)
        {
            const string sqlQuery = "SELECT Id FROM dbo.Urls WHERE ShortUrl = @shortUrl";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sqlQuery, connection);
            command.Parameters.AddWithValue("@shortUrl", shortUrl);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
                return null;

            return Convert.ToInt32(result);
        }
    }
}
