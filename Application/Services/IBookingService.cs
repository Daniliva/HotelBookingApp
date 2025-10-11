using Application.DTOs;

namespace Application.Services;

public interface IBookingService : IGenericService<BookingDto>
{
    Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
    Task<IEnumerable<BookingDto>> GetByUserIdAsync(string userId);
}