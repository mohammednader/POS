using MediatR;
namespace POS.Application.Modules.Products.Commands.UpdateProductCost;
public record UpdateProductCostCommand(Guid ProductId, decimal NewCost) : IRequest<Unit>;
