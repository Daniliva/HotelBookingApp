using Application.DTOs;
using MediatR;

namespace Application.Commands
{
    public record RegisterCommand(RegisterDto Dto) : IRequest<AuthResponseDto>;
}