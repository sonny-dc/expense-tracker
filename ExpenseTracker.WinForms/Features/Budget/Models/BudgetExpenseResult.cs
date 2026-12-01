using ExpenseTracker.WinForms.Features.Budget.Accounts.Models;
using ExpenseTracker.WinForms.Features.Budget.Logs.Models;

namespace ExpenseTracker.WinForms.Features.Budget.Models;

public sealed class BudgetExpenseResult
{
    public BudgetAccount BudgetAccount { get; set; } = new();

    public BudgetAccountLog BudgetAccountLog { get; set; } = new();
}
