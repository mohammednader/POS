using MediatR;
namespace POS.Application.Modules.Products.Commands.AddProductRecipeLine;
public record AddProductRecipeLineCommand(
    Guid ProductId,
    Guid IngredientProductId,
    decimal Quantity,
    string Uom
) : IRequest<Guid>;
