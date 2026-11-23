using System.Text.Json;

using ExpenseTracker.WinForms.Features.Expenses.Api;
using ExpenseTracker.WinForms.Features.Expenses.Models;
using ExpenseTracker.WinForms.Infrastructure.Dialogs;
using ExpenseTracker.WinForms.Infrastructure.Http;
using ExpenseTracker.WinForms.Infrastructure.Presentation;

using ExpenseTracker.WinForms.Features.Items.Models;
using ExpenseTracker.WinForms.Features.Items.Api;

using ExpenseTracker.WinForms.Features.Budget.Accounts.Models;
using ExpenseTracker.WinForms.Features.Budget.Accounts.Api;

using ExpenseTracker.WinForms.Features.Settings.Services;

namespace ExpenseTracker.WinForms.Features.Expenses.Views;

public partial class ExpensesView : UserControl
{
    private readonly ExpensesApiClient _expensesApiClient;
    private readonly ItemsApiClient _itemsApiClient;
    private readonly BudgetAccountsApiClient _budgetAccountsApiClient;
    private readonly DisplayFormatter _displayFormatter;
    private readonly DisplaySettingsService _displaySettingsService;

    private IReadOnlyList<ExpenseResult> _expenses = [];

    private bool _hasLoaded;
    private bool _isLoading;

    public ExpensesView(
        ExpensesApiClient expensesApiClient,
        ItemsApiClient itemsApiClient,
        BudgetAccountsApiClient budgetAccountsApiClient,
        DisplayFormatter displayFormatter,
        DisplaySettingsService displaySettingsService)
    {
        InitializeComponent();

        _expensesApiClient = expensesApiClient;
        _itemsApiClient = itemsApiClient;
        _budgetAccountsApiClient = budgetAccountsApiClient;
        _displayFormatter = displayFormatter;
        _displaySettingsService = displaySettingsService;

        Load += ExpensesView_Load;
        refreshButton.Click += refreshButton_Click;
        recordExpenseButton.Click += recordExpenseButton_Click;

        expensesFlowLayoutPanel.ClientSizeChanged +=
            expensesFlowLayoutPanel_ClientSizeChanged;

        _displaySettingsService.SettingsChanged +=
            displaySettingsService_SettingsChanged;
    }

    private async void ExpensesView_Load(
        object? sender,
        EventArgs e)
    {
        if (_hasLoaded)
        {
            return;
        }

        _hasLoaded = true;

        await LoadExpensesAsync();
    }

    private async void recordExpenseButton_Click(
        object? sender,
        EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoadingState(
                isLoading: true);

            statusLabel.Text =
                "Loading available items and accounts...";

            Task<IReadOnlyList<Item>> itemsTask =
                _itemsApiClient.GetAllAsync();

            Task<IReadOnlyList<BudgetAccount>> accountsTask =
                _budgetAccountsApiClient.GetAllAsync();

            await Task.WhenAll(
                itemsTask,
                accountsTask);

            IReadOnlyList<Item> items =
                await itemsTask;

            IReadOnlyList<BudgetAccount> openAccounts =
                (await accountsTask)
                    .Where(account =>
                        account.Status ==
                        BudgetAccountStatus.Open)
                    .OrderBy(account =>
                        account.Name)
                    .ThenBy(account =>
                        account.BudgetAccountId)
                    .ToList();

            if (items.Count == 0)
            {
                statusLabel.Text =
                    "No items are available.";

                MessageBox.Show(
                    this,
                    "An expense cannot be recorded until at least one item exists. " +
                    "Add an item from the Items page, then try again.",
                    "No Items Available",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using var recordExpenseForm =
                new RecordExpenseForm(
                    items,
                    openAccounts,
                    _displayFormatter);

            DialogResult dialogResult =
                recordExpenseForm.ShowDialog(this);

            if (dialogResult != DialogResult.OK ||
                recordExpenseForm.ExpenseRequest is null)
            {
                UpdateStatus();

                return;
            }

            await CreateExpenseAsync(
                recordExpenseForm.ExpenseRequest);
        }
        catch (ApiClientException exception)
        {
            statusLabel.Text =
                exception.Title;

            ApiErrorDialog.Show(
                this,
                exception);
        }
        catch (HttpRequestException)
        {
            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "Available items and budget accounts could not be loaded. " +
                "Make sure the ExpenseTracker service is running, then try again.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            statusLabel.Text =
                "The service returned an unexpected response.";

            MessageBox.Show(
                this,
                "The available item or budget account information could not be read. " +
                "The application components may not be using matching data contracts.",
                "Response Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text =
                "The request timed out.";

            MessageBox.Show(
                this,
                "Loading the available items and budget accounts took too long. " +
                "Please try again.",
                "Request Timeout",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            SetLoadingState(
                isLoading: false);
        }
    }

    private async void refreshButton_Click(
        object? sender,
        EventArgs e)
    {
        await LoadExpensesAsync();
    }

    private async Task LoadExpensesAsync()
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoadingState(isLoading: true);

            _expenses =
                await _expensesApiClient.GetAllAsync();

            DisplayExpenses();
        }
        catch (ApiClientException exception)
        {
            _expenses = [];

            expensesFlowLayoutPanel.Controls.Clear();

            statusLabel.Text = exception.Title;

            ApiErrorDialog.Show(
                this,
                exception);
        }
        catch (HttpRequestException)
        {
            _expenses = [];

            expensesFlowLayoutPanel.Controls.Clear();

            statusLabel.Text =
                "Unable to connect to the ExpenseTracker API.";

            MessageBox.Show(
                this,
                "The expense list could not be loaded. " +
                "Make sure the ExpenseTracker API is running, then try again.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            _expenses = [];

            expensesFlowLayoutPanel.Controls.Clear();

            statusLabel.Text =
                "The API returned an unexpected response.";

            MessageBox.Show(
                this,
                "The API response could not be read. " +
                "The client and API contracts may not match.",
                "Response Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text =
                "The request timed out.";

            MessageBox.Show(
                this,
                "The API request took too long to complete. " +
                "Please try again.",
                "Request Timeout",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            SetLoadingState(isLoading: false);
        }
    }

    private async Task CreateExpenseAsync(
        CreateExpenseRequest request)
    {
        try
        {
            SetLoadingState(isLoading: true);

            statusLabel.Text =
                "Recording expense...";

            ExpenseResult createdExpense =
                await _expensesApiClient.CreateAsync(
                    request);

            _expenses =
                await _expensesApiClient.GetAllAsync();

            DisplayExpenses();

            using var expenseResultForm =
                new ExpenseDetailsForm(
                    createdExpense,
                    _displayFormatter,
                    showRecordedSuccess: true);

            expenseResultForm.ShowDialog(this);
        }
        catch (ApiClientException exception)
        {
            statusLabel.Text = exception.Title;

            ApiErrorDialog.Show(
                this,
                exception);
        }
        catch (HttpRequestException)
        {
            statusLabel.Text =
                "Unable to connect to the ExpenseTracker API.";

            MessageBox.Show(
                this,
                "The expense could not be recorded because the API is unavailable. " +
                "Make sure the ExpenseTracker API is running, then try again.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            statusLabel.Text =
                "The API returned an unexpected response.";

            MessageBox.Show(
                this,
                "The expense may have been recorded, but the API response " +
                "could not be read. Refresh the expense list before trying again.",
                "Response Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text =
                "The request timed out.";

            MessageBox.Show(
                this,
                "The request took too long to complete. " +
                "Refresh the expense list before trying again.",
                "Request Timeout",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            SetLoadingState(isLoading: false);
        }
    }

    private void DisplayExpenses()
    {
        expensesFlowLayoutPanel.SuspendLayout();

        try
        {
            expensesFlowLayoutPanel.Controls.Clear();

            foreach (ExpenseResult expense in _expenses)
            {
                Control expenseCard =
                    CreateExpenseCard(expense);

                expensesFlowLayoutPanel.Controls.Add(
                    expenseCard);
            }

            UpdateExpenseCardWidths();
            UpdateStatus();
        }
        finally
        {
            expensesFlowLayoutPanel.ResumeLayout();
        }
    }

    private Control CreateExpenseCard(
        ExpenseResult expense)
    {
        ExpenseEntry entry = expense.ExpenseEntry;

        var cardPanel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(18),
            Width = 740,
            Height = 176
        };

        var titleLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            AutoSize = false,
            Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold),
            ForeColor = Color.FromArgb(
                red: 32,
                green: 40,
                blue: 48),
            Location = new Point(18, 14),
            Size = new Size(
                cardPanel.Width - 250,
                32),
            Text = entry.Title
        };

        var totalLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold),
            ForeColor = Color.Green,
            Location = new Point(
                cardPanel.Width - 216,
                14),
            Size = new Size(196, 32),
            Text = _displayFormatter.FormatCurrency(entry.TotalCost),
            TextAlign =
                ContentAlignment.MiddleRight
        };

        var numberLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(18, 51),
            Text =
                $"Expense #{entry.ExpenseEntryId}"
        };

        var dateLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(150, 51),
            Text = _displayFormatter.FormatUtcDateTime(
                entry.ExpenseDateTime)
        };

        var itemCountLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(18, 82),
            Text = GetItemCountText(
                expense.ExpenseItems.Count)
        };

        var notesLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            AutoSize = false,
            ForeColor = Color.FromArgb(
                red: 70,
                green: 70,
                blue: 70),
            Location = new Point(18, 111),
            Size = new Size(
                cardPanel.Width - 174,
                42),
            Text = GetNotesPreview(entry.Notes)
        };

        var viewMoreButton = new Button
        {
            Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right,
            Cursor = Cursors.Hand,
            Location = new Point(
                cardPanel.Width - 126,
                115),
            Size = new Size(106, 38),
            Text = "View More",
            UseVisualStyleBackColor = true
        };

        viewMoreButton.Click +=
            (_, _) => ShowExpenseDetails(expense);

        cardPanel.Controls.Add(titleLabel);
        cardPanel.Controls.Add(totalLabel);
        cardPanel.Controls.Add(numberLabel);
        cardPanel.Controls.Add(dateLabel);
        cardPanel.Controls.Add(itemCountLabel);
        cardPanel.Controls.Add(notesLabel);
        cardPanel.Controls.Add(viewMoreButton);

        return cardPanel;
    }

    private void ShowExpenseDetails(
        ExpenseResult expense)
    {
        using var expenseDetailsForm =
            new ExpenseDetailsForm(
                expense,
                _displayFormatter);

        expenseDetailsForm.ShowDialog(this);
    }

    private void expensesFlowLayoutPanel_ClientSizeChanged(
        object? sender,
        EventArgs e)
    {
        UpdateExpenseCardWidths();
    }

    private void UpdateExpenseCardWidths()
    {
        int availableWidth =
            expensesFlowLayoutPanel.ClientSize.Width -
            expensesFlowLayoutPanel.Padding.Horizontal -
            SystemInformation.VerticalScrollBarWidth -
            4;

        foreach (Control expenseCard
            in expensesFlowLayoutPanel.Controls)
        {
            expenseCard.Width =
                Math.Max(
                    availableWidth,
                    300);
        }
    }

    private void SetLoadingState(
        bool isLoading)
    {
        _isLoading = isLoading;

        UseWaitCursor = isLoading;

        refreshButton.Enabled = !isLoading;
        recordExpenseButton.Enabled = !isLoading;
        expensesFlowLayoutPanel.Enabled = !isLoading;

        if (isLoading)
        {
            statusLabel.Text =
                "Loading expenses...";
        }
    }

    private void UpdateStatus()
    {
        statusLabel.Text =
            _expenses.Count switch
            {
                0 =>
                    "No expenses have been recorded.",

                1 =>
                    "1 expense",

                _ =>
                    $"{_expenses.Count} expenses"
            };
    }

    private static string GetItemCountText(
        int itemCount)
    {
        return itemCount == 1
            ? "1 item"
            : $"{itemCount} items";
    }

    private static string GetNotesPreview(
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            return "No notes";
        }

        string normalizedNotes = string.Join(
            " ",
            notes.Split(
                ['\r', '\n'],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries));

        const int maximumLength = 100;

        if (normalizedNotes.Length <= maximumLength)
        {
            return normalizedNotes;
        }

        return string.Concat(
            normalizedNotes.AsSpan(
                start: 0,
                length: maximumLength),
            "...");
    }

    private void displaySettingsService_SettingsChanged(
        object? sender,
        EventArgs e)
    {
        if (!_hasLoaded)
        {
            return;
        }

        DisplayExpenses();
    }

}
