using Application.DTOs;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Application.Services;

namespace Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StatsApiController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public StatsApiController(IStatsService statsService)
        {
            _statsService = statsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStats([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate >= endDate)
                return BadRequest(new { errors = new[] { "Start date must be before end date." } });

            var bookingCount = await _statsService.GetBookingCountAsync(startDate, endDate);
            var totalRevenue = await _statsService.GetTotalRevenueAsync(startDate, endDate);
            var occupancyRate = await _statsService.GetRoomOccupancyRateAsync(startDate, endDate);
            var topHotels = await _statsService.GetTopHotelsByBookingsAsync(startDate, endDate, 5);

            var stats = new
            {
                BookingCount = bookingCount,
                TotalRevenue = totalRevenue.ToString("F2"),
                OccupancyRate = occupancyRate.ToString("F2"),
                TopHotels = topHotels
            };

            return Ok(stats);
        }
    }
}