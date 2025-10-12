using Application.Commands;
using Application.DTOs;
using Application.Services.Interfaces;
using MediatR;

namespace Application.Handlers;

public class BookRoomCommandHandler : IRequestHandler<BookRoomCommand, BookingDto>
{
    private readonly IHotelService _hotelService;
    public BookRoomCommandHandler(IHotelService hotelService) => _hotelService = hotelService;

    public async Task<BookingDto> Handle(BookRoomCommand request, CancellationToken cancellationToken)
    {
        return await _hotelService.BookRoomAsync(request.RoomId, request.UserId, request.CheckIn, request.CheckOut);
    }
}