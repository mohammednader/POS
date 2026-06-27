using FluentValidation;
using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Expenses.Commands.CreateExpense;

public class CreateExpenseCommandHandler(IGenericRepository<Expense> repo, IUnitOfWork uow)
    : IRequestHandler<CreateExpenseCommand, Guid>
{
    public async Task<Guid> Handle(CreateExpenseCommand request, CancellationToken ct)
    {
        var expense = Expense.Create(request.Category, request.Amount, request.PaymentMethod,
            request.ExpenseDate, request.CostCenter, request.Notes);
        await repo.AddAsync(expense, ct);
        await uow.SaveChangesAsync(ct);
        return expense.Id;
    }
}

public class CreateExpenseCommandValidator : AbstractValidator<CreateExpenseCommand>
{
    public CreateExpenseCommandValidator()
    {
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
