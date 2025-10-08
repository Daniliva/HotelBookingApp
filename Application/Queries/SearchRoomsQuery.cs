using Application.DTOs;
using MediatR;

namespace Application.Queries;

public record SearchRoomsQuery(string City, DateTime CheckIn, DateTime CheckOut) : IRequest<IEnumerable<RoomDto>>;