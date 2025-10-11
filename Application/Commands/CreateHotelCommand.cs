using Application.DTOs;
using MediatR;

namespace Application.Commands;

public record CreateHotelCommand(HotelDto Dto) : IRequest<HotelDto>;