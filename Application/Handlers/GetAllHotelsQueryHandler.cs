using Application.DTOs;
using Application.Queries;
using Application.Services.Interfaces;
using MediatR;
namespace Application.Handlers;
public class GetAllHotelsQueryHandler : IRequestHandler<GetAllHotelsQuery, IEnumerable<HotelDto>>
{
    private readonly IHotelService _hotelService;
    public GetAllHotelsQueryHandler(IHotelService hotelService) => _hotelService = hotelService;

    public async Task<IEnumerable<HotelDto>> Handle(GetAllHotelsQuery request, CancellationToken cancellationToken)
    {
        return await _hotelService.GetAllAsync();
    }
}