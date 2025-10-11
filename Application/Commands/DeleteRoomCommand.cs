using MediatR;

namespace Application.Commands;

public record DeleteRoomCommand(int Id) : IRequest;