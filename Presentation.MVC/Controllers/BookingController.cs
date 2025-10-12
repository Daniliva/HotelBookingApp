using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingService bookingService, IRoomService roomService, IHotelService hotelService, IMemoryCache cache, ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _hotelService = hotelService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Booking index accessed at {Time}", DateTime.Now);
            var cacheKey = "BookingsList";
            IEnumerable<BookingDto> bookings;
            if (User.IsInRole("Admin"))
            {
                if (!_cache.TryGetValue(cacheKey, out bookings))
                {
                    bookings = await _bookingService.GetAllAsync();
                    _cache.Set(cacheKey, bookings, TimeSpan.FromMinutes(15));
                }
            }
            else if (User.IsInRole("Client"))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                bookings = await _bookingService.GetByUserIdAsync(userId);
            }
            else
            {
                return Unauthorized();
            }
            return View(bookings);
        }

        public async Task<IActionResult> CreateModal(int? roomId = null, string city = null, DateTime? checkIn = null, DateTime? checkOut = null)
        {
            var model = new BookingDto();
            RoomDto defaultRoom = null;
            if (roomId.HasValue)
            {
                defaultRoom = await _roomService.GetByIdAsync(roomId.Value);
                if (defaultRoom != null)
                {
                    model.RoomId = roomId.Value;

                    var hotel = _hotelService.GetByIdAsync(defaultRoom.HotelId).Result;
                    ViewBag.DefaultRoom = new
                    {
                        Id = defaultRoom.Id,
                        HotelId = defaultRoom.HotelId,
                        HotelName = hotel?.Name ?? "Unknown Hotel",
                        PricePerNight = defaultRoom.PricePerNight,
                        Capacity = defaultRoom.Capacity
                    };
                    ViewBag.HotelName = hotel?.Name ?? "Unknown Hotel";
                }
            }
            if (checkIn.HasValue && checkOut.HasValue)
            {
                model.CheckInDate = checkIn.Value;
                model.CheckOutDate = checkOut.Value;
            }
            var rooms = (city != null && checkIn.HasValue && checkOut.HasValue)
                ? await _hotelService.SearchRoomsAsync(city, checkIn.Value, checkOut.Value)
                : await _roomService.GetAllAsync();
            ViewBag.RoomOptions = await Task.WhenAll(rooms.Select(async r =>
            {
                var hotel = _hotelService.GetByIdAsync(r.HotelId).Result;
               
                var roomName = User.IsInRole("Admin")
                    ? $"Room {r.Id} at {hotel?.Name ?? "Unknown Hotel"} (${r.PricePerNight}/night, Capacity: {r.Capacity})"
                    : $"Room at {hotel?.Name ?? "Unknown Hotel"} (${r.PricePerNight}/night, Capacity: {r.Capacity})";
                return new { Id = r.Id, Name = roomName };
            }));
            if (!rooms.Any() && defaultRoom != null)
            {
                // Ensure default room is included if no other rooms are available
  
                var hotel = _hotelService.GetByIdAsync(defaultRoom.HotelId).Result;
                ViewBag.RoomOptions = new[]
                {
                    new
                    {
                        Id = defaultRoom.Id,
                        Name = User.IsInRole("Admin")
                            ? $"Room {defaultRoom.Id} at {hotel?.Name ?? "Unknown Hotel"} (${defaultRoom.PricePerNight}/night, Capacity: {defaultRoom.Capacity})"
                            : $"Room at {hotel?.Name ?? "Unknown Hotel"} (${defaultRoom.PricePerNight}/night, Capacity: {defaultRoom.Capacity})"
                    }
                };
            }
            return PartialView("_CreateModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookingDto bookingDto)
        {
            if (!User.IsInRole("Admin"))
            {
                bookingDto.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }
            if (ModelState.IsValid)
            {
                var createdBooking = await _bookingService.CreateAsync(bookingDto);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking created: {BookingId}", createdBooking.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize]
        public async Task<IActionResult> EditModal(int id)
        {
            var bookingDto = await _bookingService.GetByIdAsync(id);
            if (bookingDto == null) return NotFound();
            var rooms = await _roomService.GetAllAsync();
            ViewBag.RoomOptions = await Task.WhenAll(rooms.Select(async r =>
            {
                var hotel =  _hotelService.GetByIdAsync(r.HotelId).Result;
                return new
                {
                    Id = r.Id,
                    Name = $"Room {r.Id} at {hotel?.Name ?? "Unknown Hotel"} (${r.PricePerNight}/night, Capacity: {r.Capacity})"
                };
            }));
            var room = await _roomService.GetByIdAsync(bookingDto.RoomId);
            ViewBag.HotelName = (await _hotelService.GetByIdAsync(room.HotelId))?.Name ?? "Unknown Hotel";
            return PartialView("_EditModal", bookingDto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(int id, BookingDto bookingDto)
        {
            if (id != bookingDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _bookingService.UpdateAsync(id, bookingDto);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking updated: {BookingId}", id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize]
        public async Task<IActionResult> DeleteModal(int id)
        {
            var bookingDto = await _bookingService.GetByIdAsync(id);
            if (bookingDto == null) return NotFound();
            var room = await _roomService.GetByIdAsync(bookingDto.RoomId);
            ViewBag.HotelName = (await _hotelService.GetByIdAsync(room.HotelId))?.Name ?? "Unknown Hotel";
            return PartialView("_DeleteModal", bookingDto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookingService.DeleteAsync(id);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking deleted: {BookingId}", id);
            return Json(new { success = true });
        }

        public async Task<IActionResult> DetailsModal(int id)
        {
            var bookingDto = await _bookingService.GetByIdAsync(id);
            if (bookingDto == null) return NotFound();
            var room = await _roomService.GetByIdAsync(bookingDto.RoomId);
            ViewBag.HotelName = (await _hotelService.GetByIdAsync(room.HotelId))?.Name ?? "Unknown Hotel";
            ViewBag.RoomDetails = room != null ? new { PricePerNight = room.PricePerNight, Capacity = room.Capacity } : null;
            return PartialView("_DetailsModal", bookingDto);
        }
    }
}