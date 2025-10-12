using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Application.Services.Interfaces;

namespace Application.Services
{
    public class RoomService : GenericService<Room, RoomDto>, IRoomService
    {
        public RoomService(IRoomRepository roomRepo, IMapper mapper) : base(roomRepo, mapper) { }
        public async Task<IEnumerable<RoomDto>> GetRoomsByHotelIdAsync(int hotelId)
        {
            var rooms = await _repository.GetAllAsync();
            var filteredRooms = rooms.Where(r => r.HotelId == hotelId);
            return _mapper.Map<IEnumerable<RoomDto>>(filteredRooms);
        }
    }
}