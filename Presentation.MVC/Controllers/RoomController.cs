using Application.DTOs;
using Application.Services;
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
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoomController> _logger;

        public RoomController(IRoomService roomService, IHotelService hotelService, IMemoryCache cache, ILogger<RoomController> logger)
        {
            _roomService = roomService;
            _hotelService = hotelService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Room index accessed at {Time}", DateTime.Now);
            var cacheKey = "RoomsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<RoomDto> rooms))
            {
                rooms = await _roomService.GetAllAsync();
                _cache.Set(cacheKey, rooms, TimeSpan.FromMinutes(15));
            }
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
        public async Task<IActionResult> Delete(int id)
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
    }
}