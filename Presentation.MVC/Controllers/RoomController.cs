using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly IRoomRepository _roomRepo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoomController> _logger;

        public RoomController(IRoomRepository roomRepo, IMemoryCache cache, ILogger<RoomController> logger)
        {
            _roomRepo = roomRepo;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Room index accessed at {Time}", DateTime.Now);
            var cacheKey = "RoomsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Room> rooms))
            {
                rooms = await _roomRepo.GetAllAsync();
                _cache.Set(cacheKey, rooms, TimeSpan.FromMinutes(15));
            }
            return View(rooms);
        }

        [Authorize(Policy = "Admin")]
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal", new Room());
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create(Room room)
        {
            if (ModelState.IsValid)
            {
                await _roomRepo.AddAsync(room);
                _cache.Remove("RoomsList");
                _logger.LogInformation("Room created: {RoomId}", room.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> EditModal(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();
            return PartialView("_EditModal", room);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _roomRepo.UpdateAsync(room);
                _cache.Remove("RoomsList");
                _logger.LogInformation("Room updated: {RoomId}", room.Id);
                return Json(new { success = true });
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();
            return PartialView("_DeleteModal", room);
        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound();
            await _roomRepo.DeleteAsync(room);
            _cache.Remove("RoomsList");
            _logger.LogInformation("Room deleted: {RoomId}", id);
            return Json(new { success = true });
        }
    }
}