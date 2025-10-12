using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {   
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<Booking>> GetByUserIdAsync(string userId);
        Task<List<Booking>> GetByRoomIdAsync(int roomId);
    }
}