using MediatR;

namespace POS.Application.Modules.Users.Commands.UpdateUser;

public record UpdateUserCommand(
    Guid Id,
    string Email,
    string FullName,
    string? PhoneNumber,
    Guid? DefaultWarehouseId,
    IReadOnlyList<string> Roles) : IRequest;
