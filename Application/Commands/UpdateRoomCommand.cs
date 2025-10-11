using Application.DTOs;
using MediatR;

namespace Application.Commands;

public record UpdateRoomCommand(int Id, RoomDto Dto) : IRequest<RoomDto>;