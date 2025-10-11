using Application.DTOs;
using MediatR;

namespace Application.Commands;

public record CreateRoomCommand(RoomDto Dto) : IRequest<RoomDto>;