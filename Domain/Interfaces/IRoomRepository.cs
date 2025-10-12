using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(int hotelId);
    }
}