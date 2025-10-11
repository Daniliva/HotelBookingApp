using MediatR;

namespace Application.Queries;

public record GetBookingStatsQuery(DateTime Start, DateTime End) : IRequest<int>;