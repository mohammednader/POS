using MediatR;

namespace POS.Application.Modules.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Username,
    string Email,
    string FullName,
    string Password,
    string? PhoneNumber,
    Guid? DefaultWarehouseId,
    bool MustChangePassword,
    IReadOnlyList<string> Roles) : IRequest<Guid>;
