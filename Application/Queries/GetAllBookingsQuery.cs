using Application.DTOs;
using MediatR;

namespace Application.Queries;

public record GetAllBookingsQuery : IRequest<IEnumerable<BookingDto>>;