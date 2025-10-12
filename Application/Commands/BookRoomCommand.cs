using Application.DTOs;
using MediatR;

namespace Application.Commands
{
    public record BookRoomCommand(int RoomId, string UserId, DateTime CheckIn, DateTime CheckOut) : IRequest<BookingDto>;
}
