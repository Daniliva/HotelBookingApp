using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatsController : Controller
    {
        private readonly IStatsService _statsService;

        public StatsController(IStatsService statsService)
        {
            _statsService = statsService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                ModelState.AddModelError("", "Start date must be before end date.");
                return View();
            }

            var bookingCount = await _statsService.GetBookingCountAsync(startDate, endDate);
            var totalRevenue = await _statsService.GetTotalRevenueAsync(startDate, endDate);
            var occupancyRate = await _statsService.GetRoomOccupancyRateAsync(startDate, endDate);
            var topHotels = await _statsService.GetTopHotelsByBookingsAsync(startDate, endDate, 5);

            ViewBag.Stats = new
            {
                BookingCount = bookingCount,
                TotalRevenue = totalRevenue,
                OccupancyRate = occupancyRate,
                TopHotels = topHotels
            };
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");

            return View();
        }
    }
}