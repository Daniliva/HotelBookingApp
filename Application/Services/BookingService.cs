using Application.DTOs;
using Application.Services.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class BookingService : GenericService<Booking, BookingDto>, IBookingService
    {
        public BookingService(IBookingRepository bookingRepo, IMapper mapper) : base(bookingRepo, mapper) { }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return await ((IBookingRepository)_repository).IsRoomAvailableAsync(roomId, checkIn, checkOut);
        }

        public async Task<IEnumerable<BookingDto>> GetByUserIdAsync(string userId)
        {
            var bookings = await ((IBookingRepository)_repository).GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }

        public async Task<IEnumerable<BookingDto>> GetByRoomIdAsync(int roomId)
        {
            var bookings = await((IBookingRepository)_repository).GetByRoomIdAsync(roomId);
            return _mapper.Map<IEnumerable<BookingDto>>(bookings);
        }
    }
}