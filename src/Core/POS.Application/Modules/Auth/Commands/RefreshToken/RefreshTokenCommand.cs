using MediatR;
using POS.Application.Modules.Auth.Dtos;

namespace POS.Application.Modules.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken, string? IpAddress = null) : IRequest<AuthResultDto>;
