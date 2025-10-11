using Application.DTOs;
using MediatR;
namespace Application.Queries;

public record GetAllHotelsQuery : IRequest<IEnumerable<HotelDto>>;