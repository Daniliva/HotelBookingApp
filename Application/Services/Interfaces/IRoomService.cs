using Application.DTOs;

namespace Application.Services.Interfaces
{
    public interface IRoomService : IGenericService<RoomDto>
    {
        Task<IEnumerable<RoomDto>> GetRoomsByHotelIdAsync(int hotelId);
    }
}