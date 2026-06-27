using MediatR;
namespace POS.Application.Modules.Products.Commands.DeactivateProduct;
public record DeactivateProductCommand(Guid ProductId) : IRequest<Unit>;
