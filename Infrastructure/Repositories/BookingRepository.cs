using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return !await context.Bookings.AnyAsync(b => b.RoomId == roomId &&
                                                         (checkIn < b.CheckOutDate && checkOut > b.CheckInDate));
        }

        public async Task<IEnumerable<Booking>> GetByUserIdAsync(string userId)
        {
            return await context.Bookings.Where(x => x.UserId == userId).ToListAsync();
        }

        public async Task<List<Booking>> GetByRoomIdAsync(int roomId)
        {
            return await context.Bookings.Where(x => x.RoomId == roomId).ToListAsync();
        }
    }
}