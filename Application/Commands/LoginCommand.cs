using Application.DTOs;
using MediatR;

namespace Application.Commands
{
    public record LoginCommand(LoginDto Dto) : IRequest<AuthResponseDto>;
}