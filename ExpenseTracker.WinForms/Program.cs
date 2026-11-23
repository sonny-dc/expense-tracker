using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using ExpenseTracker.WinForms.Features.Items.Api;
using ExpenseTracker.WinForms.Features.Expenses.Api;
using ExpenseTracker.WinForms.Features.Budget.Accounts.Api;
using ExpenseTracker.WinForms.Features.Budget.Logs.Api;

using ExpenseTracker.WinForms.Features.Expenses.Views;
using ExpenseTracker.WinForms.Features.Home.Views;
using ExpenseTracker.WinForms.Features.Items.Views;
using ExpenseTracker.WinForms.Features.Budget.Views;

using ExpenseTracker.WinForms.Features.Home.BudgetAccounts;
using ExpenseTracker.WinForms.Features.Home.ExpenseSummary;
using ExpenseTracker.WinForms.Features.Home.RecentExpenses;

using ExpenseTracker.WinForms.Features.Settings.Models;
using ExpenseTracker.WinForms.Features.Settings.Views;
using ExpenseTracker.WinForms.Features.Settings.Services;

using ExpenseTracker.WinForms.Shell;
using ExpenseTracker.WinForms.Infrastructure.Presentation;
using ExpenseTracker.WinForms.Infrastructure.Http;

namespace ExpenseTracker.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        RegionalPresets.Validate();

        HostApplicationBuilder builder =
            Host.CreateApplicationBuilder();

        string apiBaseAddress =
            builder.Configuration["Api:BaseAddress"]
            ?? throw new InvalidOperationException(
                "Configuration value 'Api:BaseAddress' was not found.");

        if (!Uri.TryCreate(
                apiBaseAddress,
                UriKind.Absolute,
                out Uri? apiBaseUri))
        {
            throw new InvalidOperationException(
                "Configuration value 'Api:BaseAddress' must be a valid absolute URI.");
        }

        builder.Services.AddApiHttpClient(apiBaseUri);

        builder.Services.AddSingleton<ItemsApiClient>();
        builder.Services.AddSingleton<ExpensesApiClient>();
        builder.Services.AddSingleton<BudgetAccountsApiClient>();
        builder.Services.AddSingleton<BudgetAccountLogsApiClient>();

        builder.Services.AddSingleton<DisplaySettingsService>();
        builder.Services.AddSingleton<DisplayFormatter>();

        builder.Services.AddSingleton<BudgetAccountsPanel>();
        builder.Services.AddSingleton<ExpenseSummaryPanel>();
        builder.Services.AddSingleton<RecentExpensesPanel>();

        builder.Services.AddSingleton<HomeView>();
        builder.Services.AddSingleton<ItemsView>();
        builder.Services.AddSingleton<ExpensesView>();
        builder.Services.AddSingleton<BudgetsView>();
        builder.Services.AddSingleton<SettingsView>();

        builder.Services.AddSingleton<MainForm>();

        using IHost host = builder.Build();

        host.StartAsync()
            .GetAwaiter()
            .GetResult();

        try
        {
            MainForm mainForm =
                host.Services.GetRequiredService<MainForm>();

            Application.Run(mainForm);
        }
        finally
        {
            host.StopAsync()
                .GetAwaiter()
                .GetResult();
        }
    }
}
