using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingRepository bookingRepo, IMemoryCache cache, ILogger<BookingController> logger)
        {
            _bookingRepo = bookingRepo;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Booking index accessed at {Time}", DateTime.Now);
            var cacheKey = "BookingsList";
            IEnumerable<Booking> bookings;
            if (User.IsInRole("Admin"))
            {
                if (!_cache.TryGetValue(cacheKey, out bookings))
                {
                    bookings = await _bookingRepo.GetAllAsync();
                    _cache.Set(cacheKey, bookings, TimeSpan.FromMinutes(15));
                }
            }
            else if (User.IsInRole("Client"))
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                bookings = (await _bookingRepo.GetAllAsync()).Where(b => b.UserId == userId);
            }
            else
            {
                return Unauthorized();
            }
            return View(bookings);
        }

        [Authorize(Policy = "Admin")]
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal", new Booking());
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                await _bookingRepo.AddAsync(booking);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking created: {BookingId}", booking.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return PartialView("_EditModal", booking);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _bookingRepo.UpdateAsync(booking);
                _cache.Remove("BookingsList");
                _logger.LogInformation("Booking updated: {BookingId}", booking.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return PartialView("_DeleteModal", booking);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking == null) return NotFound();
            await _bookingRepo.DeleteAsync(booking);
            _cache.Remove("BookingsList");
            _logger.LogInformation("Booking deleted: {BookingId}", id);
            return Json(new { success = true });
        }
    }
}