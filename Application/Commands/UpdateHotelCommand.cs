using Application.DTOs;
using MediatR;

namespace Application.Commands;

public record UpdateHotelCommand(int Id, HotelDto Dto) : IRequest<HotelDto>;