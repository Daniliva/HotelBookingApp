using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class HotelController : Controller
    {
        private readonly IHotelRepository _hotelRepo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HotelController> _logger;

        public HotelController(IHotelRepository hotelRepo, IMemoryCache cache, ILogger<HotelController> logger)
        {
            _hotelRepo = hotelRepo;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Hotel index accessed at {Time}", DateTime.Now);
            var cacheKey = "HotelsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Hotel> hotels))
            {
                hotels = await _hotelRepo.GetAllAsync();
                _cache.Set(cacheKey, hotels, TimeSpan.FromMinutes(15));
            }
            return View(hotels);
        }

        [Authorize(Policy = "Admin")]
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal", new Hotel());
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                await _hotelRepo.AddAsync(hotel);
                _cache.Remove("HotelsList");
                _logger.LogInformation("Hotel created: {HotelId}", hotel.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var hotel = await _hotelRepo.GetByIdAsync(id);
            if (hotel == null) return NotFound();
            return PartialView("_EditModal", hotel);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, Hotel hotel)
        {
            if (id != hotel.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _hotelRepo.UpdateAsync(hotel);
                _cache.Remove("HotelsList");
                _logger.LogInformation("Hotel updated: {HotelId}", hotel.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var hotel = await _hotelRepo.GetByIdAsync(id);
            if (hotel == null) return NotFound();
            return PartialView("_DeleteModal", hotel);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotel = await _hotelRepo.GetByIdAsync(id);
            if (hotel == null) return NotFound();
            await _hotelRepo.DeleteAsync(hotel);
            _cache.Remove("HotelsList");
            _logger.LogInformation("Hotel deleted: {HotelId}", id);
            return Json(new { success = true });
        }
    }
}