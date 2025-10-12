using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingApiController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IHotelService _hotelService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BookingApiController> _logger;

        public BookingApiController(IBookingService bookingService, IRoomService roomService, IHotelService hotelService, IMemoryCache cache, ILogger<BookingApiController> logger)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _hotelService = hotelService;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<BookingDto> bookings;
            var cacheKey = "BookingsList";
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
            _logger.LogInformation("Retrieved bookings at {Time}", DateTime.Now);
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null)
                return NotFound();
            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookingDto bookingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                bookingDto.UserId = userId;
            }

            await _bookingService.CreateAsync(bookingDto);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking created: {BookingId}", bookingDto.Id);
            return CreatedAtAction(nameof(GetById), new { id = bookingDto.Id }, bookingDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookingDto bookingDto)
        {
            if (id != bookingDto.Id || !ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            var existingBooking = await _bookingService.GetByIdAsync(id);
            if (existingBooking == null)
                return NotFound();

            if (!User.IsInRole("Admin") && existingBooking.UserId != User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                return Forbid();

            await _bookingService.UpdateAsync(id, bookingDto);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking updated: {BookingId}", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null)
                return NotFound();

            if (!User.IsInRole("Admin") && booking.UserId != User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
                return Forbid();

            await _bookingService.DeleteAsync(id);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking deleted: {BookingId}", id);
            return NoContent();
        }
    }
}