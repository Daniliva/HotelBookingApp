using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace Infrastructure.Services
{
    public class StatsService
    {
        private readonly string _connString;
        public StatsService(IConfiguration config) => _connString = config.GetConnectionString("DefaultConnection")!;

        public async Task<int> GetBookingCountAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Bookings WHERE CheckInDate >= @Start AND CheckOutDate <= @End",
                new { Start = start, End = end });
        }
    }
}