using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingService bookingService, IRoomService roomService, IMemoryCache cache, ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _roomService = roomService;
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
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                bookings = await _bookingService.GetByUserIdAsync(userId);
            }
            else
            {
                return Unauthorized();
            }
            return View(bookings);
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> CreateModal(int? roomId = null)
        {
            var model = new BookingDto();
            if (roomId.HasValue)
            {
                var roomDto = await _roomService.GetByIdAsync(roomId.Value);
                if (roomDto != null)
                {
                    model.RoomId = roomId.Value;
                    ViewBag.DefaultRoom = roomDto.Id; // For display
                }
            }
            return PartialView("_CreateModal", model);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(BookingDto bookingDto)
        {
            if (ModelState.IsValid)
            {
                await _bookingService.CreateAsync(bookingDto);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking created: {BookingId}", bookingDto.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var bookingDto = await _bookingService.GetByIdAsync(id);
            if (bookingDto == null) return NotFound();
            return PartialView("_EditModal", bookingDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, BookingDto bookingDto)
        {
            if (ModelState.IsValid)
            {
                await _bookingService.UpdateAsync(id, bookingDto);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking updated: {BookingId}", id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var bookingDto = await _bookingService.GetByIdAsync(id);
            if (bookingDto == null) return NotFound();
            return PartialView("_DeleteModal", bookingDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookingService.DeleteAsync(id);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking deleted: {BookingId}", id);
            return Json(new { success = true });
        }
    }
}