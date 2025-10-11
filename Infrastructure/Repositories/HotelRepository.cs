using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class HotelRepository : Repository<Hotel>, IHotelRepository
{
    public HotelRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Hotel>> SearchByCityAsync(string city)
    {
        return await base.context.Hotels.Where(h => h.Address.Contains(city)).ToListAsync();
    }
}/*
public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Room>> GetRoomsByHotelIdAsync(int hotelId)
    {
        return await context.Rooms.Where(r => r.HotelId == hotelId).ToListAsync();
    }
}*/