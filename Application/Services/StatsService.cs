using Application.DTOs;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace Application.Services
{
    public class StatsService : IStatsService
    {
        private readonly string _connString;

        public StatsService(IConfiguration config)
        {
            _connString = config.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException(nameof(config), "Connection string 'DefaultConnection' not found.");
        }

        public async Task<int> GetBookingCountAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QuerySingleAsync<int>(
                "SELECT COUNT(*) FROM Bookings WHERE CheckInDate >= @Start AND CheckOutDate <= @End",
                new { Start = start, End = end });
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QuerySingleAsync<decimal>(
                @"SELECT COALESCE(SUM(DATEDIFF(LEAST(b.CheckOutDate, @End), GREATEST(b.CheckInDate, @Start)) * r.PricePerNight), 0)
                  FROM Bookings b
                  JOIN Rooms r ON b.RoomId = r.Id
                  WHERE b.CheckInDate <= @End AND b.CheckOutDate >= @Start",
                new { Start = start, End = end });
        }

        public async Task<double> GetRoomOccupancyRateAsync(DateTime start, DateTime end)
        {
            using var conn = new MySqlConnection(_connString);
            var daysInRange = (end - start).TotalDays;
            if (daysInRange <= 0) return 0;

            var totalRoomDays = await conn.QuerySingleAsync<int>("SELECT COUNT(*) FROM Rooms") * daysInRange;
            var bookedDays = await conn.QuerySingleAsync<int>(
                @"SELECT SUM(DATEDIFF(LEAST(CheckOutDate, @End), GREATEST(CheckInDate, @Start)))
                  FROM Bookings 
                  WHERE CheckInDate <= @End AND CheckOutDate >= @Start",
                new { Start = start, End = end });

            return totalRoomDays > 0 ? (bookedDays / totalRoomDays) * 100 : 0;
        }

        public async Task<IEnumerable<HotelBookingStatsDto>> GetTopHotelsByBookingsAsync(DateTime start, DateTime end, int limit)
        {
            using var conn = new MySqlConnection(_connString);
            return await conn.QueryAsync<HotelBookingStatsDto>(
                @"SELECT h.Name AS HotelName, COUNT(b.Id) AS BookingCount
                  FROM Hotels h
                  JOIN Rooms r ON h.Id = r.HotelId
                  JOIN Bookings b ON r.Id = b.RoomId
                  WHERE b.CheckInDate >= @Start AND b.CheckOutDate <= @End
                  GROUP BY h.Id, h.Name
                  ORDER BY BookingCount DESC
                  LIMIT @Limit",
                new { Start = start, End = end, Limit = limit });
        }
    }
}