using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class HotelController : Controller
    {
        private readonly IHotelService _hotelService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HotelController> _logger;
        private readonly IRoomService _roomService;

        public HotelController(IHotelService hotelService, IMemoryCache cache, ILogger<HotelController> logger, IRoomService roomService)
        {
            _hotelService = hotelService;
            _cache = cache;
            _logger = logger;
            _roomService = roomService;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Hotel index accessed at {Time}", DateTime.Now);
            var cacheKey = "HotelsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<HotelDto> hotels))
            {
                hotels = await _hotelService.GetAllAsync();
                _cache.Set(cacheKey, hotels, TimeSpan.FromMinutes(15));
            }
            return View(hotels);
        }

        [Authorize(Policy = "Admin")]
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal", new HotelDto());
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(HotelDto hotelDto)
        {
            if (ModelState.IsValid)
            {
                await _hotelService.CreateAsync(hotelDto);
                _cache.Remove("HotelsList");
                _logger.LogInformation("Hotel created: {HotelId}", hotelDto.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var hotelDto = await _hotelService.GetByIdAsync(id);
            if (hotelDto == null) return NotFound();
            return PartialView("_EditModal", hotelDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, HotelDto hotelDto)
        {
            if (id != hotelDto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _hotelService.UpdateAsync(id, hotelDto);
                _cache.Remove("HotelsList");
                _logger.LogInformation("Hotel updated: {HotelId}", hotelDto.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var hotelDto = await _hotelService.GetByIdAsync(id);
            if (hotelDto == null)
                return NotFound();
            return PartialView("_DeleteModal", hotelDto);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _hotelService.DeleteAsync(id);
            _cache.Remove("HotelsList");
            _logger.LogInformation("Hotel deleted: {HotelId}", id);
            return Json(new { success = true });
        }
        public async Task<IActionResult> DetailsModal(int id)
        {
            var hotelDto = await _hotelService.GetByIdAsync(id);
            if (hotelDto == null) return NotFound();
            var rooms = await _roomService.GetRoomsByHotelIdAsync(id); 
            ViewBag.Rooms = rooms;
            return PartialView("_DetailsModal", hotelDto);
        }
    }
}