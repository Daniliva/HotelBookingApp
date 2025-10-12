using Application.DTOs;

namespace Application.Services
{
    public interface IStatsService
    {
        Task<int> GetBookingCountAsync(DateTime start, DateTime end);
        Task<decimal> GetTotalRevenueAsync(DateTime start, DateTime end);
        Task<double> GetRoomOccupancyRateAsync(DateTime start, DateTime end);
        Task<IEnumerable<HotelBookingStatsDto>> GetTopHotelsByBookingsAsync(DateTime start, DateTime end, int limit);
    }
}