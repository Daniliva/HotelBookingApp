using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;
        private readonly IBookingService _bookingService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoomController> _logger;

        public RoomController(IRoomService roomService, IHotelService hotelService, IBookingService bookingService, IMemoryCache cache, ILogger<RoomController> logger)
        {
            _roomService = roomService;
            _hotelService = hotelService;
            _bookingService = bookingService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int? hotelId = null)
        {
            _logger.LogInformation("Room index accessed at {Time}", DateTime.Now);
            IEnumerable<RoomDto> rooms;
            var cacheKey = hotelId.HasValue ? $"RoomsList_Hotel_{hotelId}" : "RoomsList";
            if (!_cache.TryGetValue(cacheKey, out rooms))
            {
                rooms = hotelId.HasValue
                    ? await _roomService.GetRoomsByHotelIdAsync(hotelId.Value)
                    : await _roomService.GetAllAsync();
                _cache.Set(cacheKey, rooms, TimeSpan.FromMinutes(15));
            }
            ViewBag.HotelId = hotelId;
            ViewBag.HotelName = hotelId.HasValue ? (await _hotelService.GetByIdAsync(hotelId.Value))?.Name : null;
            return View(rooms);
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> CreateModal()
        {
            var hotels = await _hotelService.GetAllAsync();
            ViewBag.HotelOptions = hotels.Select(h => new { Id = h.Id, Name = h.Name }).ToList();
            return PartialView("_CreateModal", new RoomDto());
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(RoomDto roomDto)
        {
            if (ModelState.IsValid)
            {
                await _roomService.CreateAsync(roomDto);
                _cache.Remove("RoomsList");
                _logger.LogInformation("Room created: {RoomId}", roomDto.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var roomDto = await _roomService.GetByIdAsync(id);
            if (roomDto == null) return NotFound();
            var hotels = await _hotelService.GetAllAsync();
            ViewBag.HotelOptions = hotels.Select(h => new { Id = h.Id, Name = h.Name }).ToList();
            return PartialView("_EditModal", roomDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, RoomDto roomDto)
        {
            if (id != roomDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _roomService.UpdateAsync(id, roomDto);
                _cache.Remove("RoomsList");
                _logger.LogInformation("Room updated: {RoomId}", id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteModal(int id)
        {
            var roomDto = await _roomService.GetByIdAsync(id);
            if (roomDto == null) return NotFound();
            return PartialView("_DeleteModal", roomDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _roomService.DeleteAsync(id);
            _cache.Remove("RoomsList");
            _logger.LogInformation("Room deleted: {RoomId}", id);
            return Json(new { success = true });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> ViewBookingsForRoom(int roomId)
        {
            var bookings = await _bookingService.GetByRoomIdAsync(roomId);
            var room = await _roomService.GetByIdAsync(roomId);
            var hotel = room != null ? await _hotelService.GetByIdAsync(room.HotelId) : null;
            ViewBag.RoomName = room != null ? $"Room {room.Id} at {hotel?.Name ?? "Unknown Hotel"}" : "Unknown Room";
            return PartialView("_ViewBookingsModal", bookings);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string city, DateTime? checkIn, DateTime? checkOut)
        {
            if (string.IsNullOrEmpty(city) || !checkIn.HasValue || !checkOut.HasValue || checkIn >= checkOut)
            {
                return Json(new { success = false, errors = new[] { "Invalid search parameters. Please provide a city and valid check-in/check-out dates." } });
            }
            var rooms = await _hotelService.SearchRoomsAsync(city, checkIn.Value, checkOut.Value);
            var enrichedRooms = await Task.WhenAll(rooms.Select(async r =>
            {
                var hotel = await _hotelService.GetByIdAsync(r.HotelId);
                return new
                {
                    r.Id,
                    r.PricePerNight,
                    r.Capacity,
                    r.HotelId,
                    HotelName = hotel?.Name ?? "Unknown Hotel"
                };
            }));
            return Json(new { success = true, rooms = enrichedRooms });
        }

        [HttpGet]
        public async Task<IActionResult> GetHotelName(int hotelId)
        {
            var hotel = await _hotelService.GetByIdAsync(hotelId);
            return Json(new { name = hotel?.Name ?? "Unknown Hotel" });
        }
    }
}