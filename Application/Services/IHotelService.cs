using Application.DTOs;

namespace Application.Services;
public interface IHotelService
{
    Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
    Task<IEnumerable<RoomDto>> SearchRoomsAsync(string city, DateTime checkIn, DateTime checkOut);
    Task<BookingDto> BookRoomAsync(int roomId, string userId, DateTime checkIn, DateTime checkOut);
}