using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Presentation.MVC.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Presentation.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMemoryCache _cache;
        private readonly IHotelRepository _hotelRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IBookingRepository _bookingRepo;

        public HomeController(ILogger<HomeController> logger, IMemoryCache cache, IHotelRepository hotelRepo, IRoomRepository roomRepo, IBookingRepository bookingRepo)
        {
            _logger = logger;
            _cache = cache;
            _hotelRepo = hotelRepo;
            _roomRepo = roomRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Home dashboard accessed at {Time}", DateTime.Now);
            var model = new DashboardViewModel();

            // Cache visit count
            if (!_cache.TryGetValue("HomeVisitCount", out int visitCount))
            {
                visitCount = 1;
                _cache.Set("HomeVisitCount", visitCount, TimeSpan.FromMinutes(30));
            }
            else
            {
                visitCount++;
                _cache.Set("HomeVisitCount", visitCount, TimeSpan.FromMinutes(30));
            }
            model.VisitCount = visitCount;

            // Cache hotel count
            var hotelCacheKey = "HotelCount";
            if (!_cache.TryGetValue(hotelCacheKey, out int hotelCount))
            {
                hotelCount = (await _hotelRepo.GetAllAsync()).Count();
                _cache.Set(hotelCacheKey, hotelCount, TimeSpan.FromMinutes(15));
            }
            model.HotelCount = hotelCount;

            // Cache room count
            var roomCacheKey = "RoomCount";
            if (!_cache.TryGetValue(roomCacheKey, out int roomCount))
            {
                roomCount = (await _roomRepo.GetAllAsync()).Count();
                _cache.Set(roomCacheKey, roomCount, TimeSpan.FromMinutes(15));
            }
            model.RoomCount = roomCount;

            // Cache booking count based on role
            var bookingCacheKey = "BookingCount_" + (User.IsInRole("Admin") ? "Admin" : User.Identity?.Name);
            if (!_cache.TryGetValue(bookingCacheKey, out int bookingCount))
            {
                IEnumerable<Booking> bookings;
                if (User.IsInRole("Admin"))
                {
                    bookings = await _bookingRepo.GetAllAsync();
                }
                else if (User.IsInRole("Client"))
                {
                    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    bookings = (await _bookingRepo.GetAllAsync()).Where(b => b.UserId == userId);
                }
                else
                {
                    bookings = Enumerable.Empty<Booking>();
                }
                bookingCount = bookings.Count();
                _cache.Set(bookingCacheKey, bookingCount, TimeSpan.FromMinutes(15));
            }
            model.BookingCount = bookingCount;

            // Simple booking trend (last 7 days, dummy data for now)
            var trendCacheKey = "BookingTrend";
            if (!_cache.TryGetValue(trendCacheKey, out List<int> bookingTrend))
            {
                bookingTrend = Enumerable.Range(0, 7).Select(i => new Random().Next(1, 10)).ToList(); // Mock data
                _cache.Set(trendCacheKey, bookingTrend, TimeSpan.FromMinutes(30));
            }
            model.BookingTrend = bookingTrend;

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class DashboardViewModel
    {
        public int VisitCount { get; set; }
        public int HotelCount { get; set; }
        public int RoomCount { get; set; }
        public int BookingCount { get; set; }
        public List<int> BookingTrend { get; set; } = new List<int>();
    }
}