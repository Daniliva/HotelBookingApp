using Application.DTOs;
using Domain.Entities;

namespace Application.Services;
public interface IHotelService
{
    Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
    Task<IEnumerable<RoomDto>> SearchRoomsAsync(string city, DateTime checkIn, DateTime checkOut);
    Task<BookingDto> BookRoomAsync(int roomId, string userId, DateTime checkIn, DateTime checkOut);
}
/*
public interface IRoomService
{
    Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
    Task<RoomDto> GetRoomByIdAsync(int id);
    Task AddRoomAsync(RoomDto dto);
    Task UpdateRoomAsync(RoomDto dto);
    Task DeleteRoomAsync(int id);
    Task<IEnumerable<RoomDto>> GetRoomsByHotelIdAsync(int hotelId);
}*/