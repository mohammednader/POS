using MediatR;
namespace POS.Application.Modules.Products.Commands.ActivateProduct;
public record ActivateProductCommand(Guid ProductId) : IRequest<Unit>;
