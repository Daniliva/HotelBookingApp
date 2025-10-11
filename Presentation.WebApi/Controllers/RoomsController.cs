using Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("search")]
    public async Task<IActionResult> Search(string city, DateTime checkIn, DateTime checkOut)
    {
        var rooms = await _mediator.Send(new SearchRoomsQuery(city, checkIn, checkOut));
        return Ok(rooms);
    }
}