using MediatR;
using POS.Application.Modules.Auth.Dtos;

namespace POS.Application.Modules.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<CurrentUserDto?>;
