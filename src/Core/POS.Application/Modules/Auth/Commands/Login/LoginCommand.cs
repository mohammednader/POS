using MediatR;
using POS.Application.Modules.Auth.Dtos;

namespace POS.Application.Modules.Auth.Commands.Login;

public record LoginCommand(string UsernameOrEmail, string Password, string? IpAddress = null) : IRequest<AuthResultDto>;
