using MediatR;
namespace POS.Application.Modules.Products.Commands.SetReorderLevels;
public record SetReorderLevelsCommand(
    Guid ProductId,
    decimal ReorderPoint,
    decimal Min,
    decimal Max
) : IRequest<Unit>;
