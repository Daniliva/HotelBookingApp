using System.Security.Claims;
using Application.Commands;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IBookingRepository _bookingRepo; // Для GetByUserIdAsync

    public BookingsController(IMediator mediator, IBookingRepository bookingRepo)
    {
        _mediator = mediator;
        _bookingRepo = bookingRepo;
    }

    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookRoomCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var bookings = await _bookingRepo.GetByUserIdAsync(userId!);
        return Ok(bookings);
    }

    // Для админа: [HttpGet("all")], [Authorize(Roles = "Admin")]
}