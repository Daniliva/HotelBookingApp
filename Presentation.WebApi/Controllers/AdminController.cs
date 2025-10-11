using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IHotelRepository _hotelRepo;
    private readonly IBookingRepository _bookingRepo;
    private readonly StatsService _statsService;

    public AdminController(IHotelRepository hotelRepo, IBookingRepository bookingRepo, StatsService statsService)
    {
        _hotelRepo = hotelRepo;
        _bookingRepo = bookingRepo;
        _statsService = statsService;
    }

    // CRUD for Hotels
    /// <summary>
    /// Retrieves all hotels.
    /// </summary>
    /// <returns>List of hotels.</returns>
    [HttpGet("hotels")]
    public async Task<IActionResult> GetAllHotels() => Ok(await _hotelRepo.GetAllAsync());

    /// <summary>
    /// Creates a new hotel.
    /// </summary>
    /// <param name="hotel">Hotel details.</param>
    /// <returns>Created hotel.</returns>
    [HttpPost("hotels")]
    public async Task<IActionResult> CreateHotel([FromBody] Hotel hotel)
    {
        await _hotelRepo.AddAsync(hotel);
        return CreatedAtAction(nameof(GetHotelById), new { id = hotel.Id }, hotel);
    }

    /// <summary>
    /// Retrieves a hotel by ID.
    /// </summary>
    /// <param name="id">Hotel ID.</param>
    /// <returns>Hotel details.</returns>
    [HttpGet("hotels/{id}")]
    public async Task<IActionResult> GetHotelById(int id)
    {
        var hotel = await _hotelRepo.GetByIdAsync(id);
        return hotel == null ? NotFound() : Ok(hotel);
    }

    /// <summary>
    /// Updates an existing hotel.
    /// </summary>
    /// <param name="id">Hotel ID.</param>
    /// <param name="hotel">Updated hotel details.</param>
    /// <returns>No content if successful.</returns>
    [HttpPut("hotels/{id}")]
    public async Task<IActionResult> UpdateHotel(int id, [FromBody] Hotel hotel)
    {
        if (id != hotel.Id) return BadRequest();
        await _hotelRepo.UpdateAsync(hotel);
        return NoContent();
    }

    /// <summary>
    /// Deletes a hotel by ID.
    /// </summary>
    /// <param name="id">Hotel ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("hotels/{id}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var hotel = await _hotelRepo.GetByIdAsync(id);
        if (hotel == null) return NotFound();
        await _hotelRepo.DeleteAsync(hotel);
        return NoContent();
    }

    // CRUD for Bookings
    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>List of bookings.</returns>
    [HttpGet("bookings")]
    public async Task<IActionResult> GetAllBookings() => Ok(await _bookingRepo.GetAllAsync());

    /// <summary>
    /// Creates a new booking (admin override).
    /// </summary>
    /// <param name="booking">Booking details.</param>
    /// <returns>Created booking.</returns>
    [HttpPost("bookings")]
    public async Task<IActionResult> CreateBooking([FromBody] Booking booking)
    {
        await _bookingRepo.AddAsync(booking);
        return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
    }

    /// <summary>
    /// Retrieves a booking by ID.
    /// </summary>
    /// <param name="id">Booking ID.</param>
    /// <returns>Booking details.</returns>
    [HttpGet("bookings/{id}")]
    public async Task<IActionResult> GetBookingById(int id)
    {
        var booking = await _bookingRepo.GetByIdAsync(id);
        return booking == null ? NotFound() : Ok(booking);
    }

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    /// <param name="id">Booking ID.</param>
    /// <param name="booking">Updated booking details.</param>
    /// <returns>No content if successful.</returns>
    [HttpPut("bookings/{id}")]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] Booking booking)
    {
        if (id != booking.Id) return BadRequest();
        await _bookingRepo.UpdateAsync(booking);
        return NoContent();
    }

    /// <summary>
    /// Deletes a booking by ID.
    /// </summary>
    /// <param name="id">Booking ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("bookings/{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _bookingRepo.GetByIdAsync(id);
        if (booking == null) return NotFound();
        await _bookingRepo.DeleteAsync(booking);
        return NoContent();
    }

    // Stats (unchanged)
    /// <summary>
    /// Retrieves booking count for a date range.
    /// </summary>
    /// <param name="start">Start date.</param>
    /// <param name="end">End date.</param>
    /// <returns>Booking count.</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> GetBookingStats(DateTime start, DateTime end)
        => Ok(new { Count = await _statsService.GetBookingCountAsync(start, end) });
}