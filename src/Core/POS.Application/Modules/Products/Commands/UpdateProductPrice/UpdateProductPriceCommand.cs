using MediatR;
namespace POS.Application.Modules.Products.Commands.UpdateProductPrice;
public record UpdateProductPriceCommand(Guid ProductId, decimal NewPrice) : IRequest<Unit>;
