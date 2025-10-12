using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class HotelApiController : ControllerBase
    {
        private readonly IHotelService _hotelService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<HotelApiController> _logger;

        public HotelApiController(IHotelService hotelService, IMemoryCache cache, ILogger<HotelApiController> logger)
        {
            _hotelService = hotelService;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cacheKey = "HotelsList";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<HotelDto> hotels))
            {
                hotels = await _hotelService.GetAllAsync();
                _cache.Set(cacheKey, hotels, TimeSpan.FromMinutes(15));
            }
            _logger.LogInformation("Retrieved all hotels at {Time}", DateTime.Now);
            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hotel = await _hotelService.GetByIdAsync(id);
            if (hotel == null)
                return NotFound();
            return Ok(hotel);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HotelDto hotelDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            await _hotelService.CreateAsync(hotelDto);
            _cache.Remove("HotelsList");
            _logger.LogInformation("Hotel created: {HotelId}", hotelDto.Id);
            return CreatedAtAction(nameof(GetById), new { id = hotelDto.Id }, hotelDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] HotelDto hotelDto)
        {
            if (id != hotelDto.Id || !ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

            var existingHotel = await _hotelService.GetByIdAsync(id);
            if (existingHotel == null)
                return NotFound();

            await _hotelService.UpdateAsync(id, hotelDto);
            _cache.Remove("HotelsList");
            _logger.LogInformation("Hotel updated: {HotelId}", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var hotel = await _hotelService.GetByIdAsync(id);
            if (hotel == null)
                return NotFound();

            await _hotelService.DeleteAsync(id);
            _cache.Remove("HotelsList");
            _logger.LogInformation("Hotel deleted: {HotelId}", id);
            return NoContent();
        }
    }
}