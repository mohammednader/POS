using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Audit.Commands.LogUserAction;

public record LogUserActionCommand(
    UserActionType ActionType,
    string Description,
    string? ReferenceType = null,
    Guid? ReferenceId = null,
    string? Metadata = null,
    bool IsSuccessful = true) : IRequest<Guid>;
