using MediatR;

namespace Application.Commands;

public record DeleteHotelCommand(int Id) : IRequest;