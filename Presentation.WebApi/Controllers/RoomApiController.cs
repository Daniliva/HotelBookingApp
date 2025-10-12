using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomApiController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;
        private readonly IBookingService _bookingService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoomApiController> _logger;

        public RoomApiController(IRoomService roomService, IHotelService hotelService, IBookingService bookingService, IMemoryCache cache, ILogger<RoomApiController> logger)
        {
            _roomService = roomService;
            _hotelService = hotelService;
            _bookingService = bookingService;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? hotelId = null)
        {
            var cacheKey = hotelId.HasValue ? $"RoomsList_Hotel_{hotelId}" : "RoomsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<RoomDto> rooms))
            {
                rooms = hotelId.HasValue
                    ? await _roomService.GetRoomsByHotelIdAsync(hotelId.Value)
                    : await _roomService.GetAllAsync();
                _cache.Set(cacheKey, rooms, TimeSpan.FromMinutes(15));
            }
            _logger.LogInformation("Retrieved rooms at {Time}", DateTime.Now);
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null)
                return NotFound();
            return Ok(room);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create([FromBody] RoomDto roomDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            await _roomService.CreateAsync(roomDto);
            _cache.Remove("RoomsList");
            _logger.LogInformation("Room created: {RoomId}", roomDto.Id);
            return CreatedAtAction(nameof(GetById), new { id = roomDto.Id }, roomDto);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] RoomDto roomDto)
        {
            if (id != roomDto.Id || !ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            var existingRoom = await _roomService.GetByIdAsync(id);
            if (existingRoom == null)
                return NotFound();

            await _roomService.UpdateAsync(id, roomDto);
            _cache.Remove("RoomsList");
            _logger.LogInformation("Room updated: {RoomId}", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null)
                return NotFound();

            await _roomService.DeleteAsync(id);
            _cache.Remove("RoomsList");
            _logger.LogInformation("Room deleted: {RoomId}", id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string city, [FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut)
        {
            if (string.IsNullOrEmpty(city) || !checkIn.HasValue || !checkOut.HasValue || checkIn >= checkOut)
                return BadRequest(new { errors = new[] { "Invalid search parameters. Please provide a city and valid check-in/check-out dates." } });

            var rooms = await _hotelService.SearchRoomsAsync(city, checkIn.Value, checkOut.Value);
            var enrichedRooms = await Task.WhenAll(rooms.Select(async r =>
            {
                var hotel = await _hotelService.GetByIdAsync(r.HotelId);
                return new
                {
                    r.Id,
                    PricePerNight = r.PricePerNight.ToString("F2"),
                    r.Capacity,
                    r.HotelId,
                    HotelName = hotel?.Name ?? "Unknown Hotel"
                };
            }));
            return Ok(new { success = true, rooms = enrichedRooms });
        }

        [HttpGet("{id}/bookings")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetBookingsForRoom(int id)
        {
            var bookings = await _bookingService.GetByRoomIdAsync(id);
            return Ok(bookings);
        }
    }
}