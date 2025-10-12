using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface IBookingService : IGenericService<BookingDto>
    {
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<BookingDto>> GetByUserIdAsync(string userId);
        Task<IEnumerable<BookingDto>> GetByRoomIdAsync(int roomId);
    }
}