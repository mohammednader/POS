using MediatR;
using POS.Application.Modules.Users.Dtos;

namespace POS.Application.Modules.Users.Queries.GetUsers;

public record GetUsersQuery(string? Search = null) : IRequest<IReadOnlyList<UserListItemDto>>;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDetailsDto?>;
