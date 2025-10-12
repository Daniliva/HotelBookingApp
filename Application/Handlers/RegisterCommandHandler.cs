using Application.Commands;
using Application.DTOs;
using Application.Services.Interfaces;
using MediatR;

namespace Application.Handlers;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;
    public RegisterCommandHandler(IAuthService authService) => _authService = authService;

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await _authService.RegisterAsync(request.Dto);
    }
}