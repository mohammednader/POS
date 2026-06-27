using MediatR;
using POS.Domain.Entities.Audit;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;

namespace POS.Application.Modules.Audit.Commands.LogUserAction;

public class LogUserActionCommandHandler(
    IGenericRepository<UserActionLog> repo,
    IUnitOfWork uow,
    ICurrentUserService currentUser)
    : IRequestHandler<LogUserActionCommand, Guid>
{
    public async Task<Guid> Handle(LogUserActionCommand request, CancellationToken ct)
    {
        var log = UserActionLog.Create(
            request.ActionType, request.Description,
            currentUser.UserId, currentUser.UserName,
            request.ReferenceType, request.ReferenceId,
            request.Metadata, currentUser.IpAddress, currentUser.UserAgent,
            request.IsSuccessful);

        await repo.AddAsync(log, ct);
        await uow.SaveChangesAsync(ct);
        return log.Id;
    }
}
