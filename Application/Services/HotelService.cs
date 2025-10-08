using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _hotelRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly IMapper _mapper;
    public HotelService(IHotelRepository hotelRepo, IBookingRepository bookingRepo, IMapper mapper)
    {
        _hotelRepo = hotelRepo;
        _bookingRepo = bookingRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<HotelDto>> GetAllHotelsAsync()
    {
        var hotels = await _hotelRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<HotelDto>>(hotels);
    }

    public async Task<IEnumerable<RoomDto>> SearchRoomsAsync(string city, DateTime checkIn, DateTime checkOut)
    {
        var hotels = await _hotelRepo.SearchByCityAsync(city);
        var rooms = hotels.SelectMany(h => h.Rooms).ToList(); 
        var availableRooms = await Task.WhenAll(rooms.Select(async r => new { Room = r, IsAvailable = await _bookingRepo.IsRoomAvailableAsync(r.Id, checkIn, checkOut) }));
        return _mapper.Map<IEnumerable<RoomDto>>(availableRooms.Where(r => r.IsAvailable).Select(r => r.Room));
    }

    public async Task<BookingDto> BookRoomAsync(int roomId, string userId, DateTime checkIn, DateTime checkOut)
    {
        if (!await _bookingRepo.IsRoomAvailableAsync(roomId, checkIn, checkOut))
            throw new Exception("Room not available");
        var booking = new Booking { UserId = userId, RoomId = roomId, CheckInDate = checkIn, CheckOutDate = checkOut };
        await _bookingRepo.AddAsync(booking);
        return _mapper.Map<BookingDto>(booking);
    }
}