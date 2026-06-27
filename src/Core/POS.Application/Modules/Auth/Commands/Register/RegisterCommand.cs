using MediatR;

namespace POS.Application.Modules.Auth.Commands.Register;

public record RegisterCommand(
    string Username,
    string Email,
    string FullName,
    string Password,
    string? PhoneNumber = null,
    Guid? DefaultWarehouseId = null,
    IReadOnlyList<string>? Roles = null) : IRequest<Guid>;
