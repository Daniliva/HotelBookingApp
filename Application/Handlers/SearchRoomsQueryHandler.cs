using Application.DTOs;
using Application.Queries;
using Application.Services.Interfaces;
using MediatR;

namespace Application.Handlers;

public class SearchRoomsQueryHandler : IRequestHandler<SearchRoomsQuery, IEnumerable<RoomDto>>
{
    private readonly IHotelService _hotelService;
    public SearchRoomsQueryHandler(IHotelService hotelService) => _hotelService = hotelService;

    public async Task<IEnumerable<RoomDto>> Handle(SearchRoomsQuery request, CancellationToken cancellationToken)
    {
        return await _hotelService.SearchRoomsAsync(request.City, request.CheckIn, request.CheckOut);
    }
}