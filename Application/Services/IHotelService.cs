using Application.DTOs;

namespace Application.Services;

public interface IHotelService : IGenericService<HotelDto>
{
 
    Task<IEnumerable<HotelDto>> SearchByCityAsync(string city);
    Task<BookingDto> BookRoomAsync(int roomId, string userId, DateTime checkIn, DateTime checkOut);
Task<IEnumerable<RoomDto>> SearchRoomsAsync(string city, DateTime checkIn, DateTime checkOut);
}