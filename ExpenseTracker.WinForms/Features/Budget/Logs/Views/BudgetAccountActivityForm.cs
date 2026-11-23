using System.Text.Json;

using ExpenseTracker.WinForms.Features.Budget.Accounts.Models;
using ExpenseTracker.WinForms.Features.Budget.Logs.Api;
using ExpenseTracker.WinForms.Features.Budget.Logs.Models;

using ExpenseTracker.WinForms.Infrastructure.Dialogs;
using ExpenseTracker.WinForms.Infrastructure.Http;
using ExpenseTracker.WinForms.Infrastructure.Presentation;

namespace ExpenseTracker.WinForms.Features.Budget.Logs.Views;

public partial class BudgetAccountActivityForm : Form
{
    private const int MinimumReadableCardWidth = 420;

    private readonly BudgetAccount _budgetAccount;
    private readonly BudgetAccountLogsApiClient _budgetAccountLogsApiClient;
    private readonly DisplayFormatter _displayFormatter;

    private bool _hasLoaded;
    private bool _isLoading;

    public BudgetAccountActivityForm(
        BudgetAccount budgetAccount,
        BudgetAccountLogsApiClient budgetAccountLogsApiClient,
        DisplayFormatter displayFormatter)
    {
        ArgumentNullException.ThrowIfNull(
            budgetAccount);

        ArgumentNullException.ThrowIfNull(
            budgetAccountLogsApiClient);

        ArgumentNullException.ThrowIfNull(
            displayFormatter);

        InitializeComponent();

        _budgetAccount =
            budgetAccount;

        _budgetAccountLogsApiClient =
            budgetAccountLogsApiClient;

        _displayFormatter =
            displayFormatter;

        Load +=
            BudgetAccountActivityForm_Load;

        refreshButton.Click +=
            refreshButton_Click;

        activityFlowLayoutPanel.ClientSizeChanged +=
            activityFlowLayoutPanel_ClientSizeChanged;

        DisplayAccountSummary();
    }

    private async void BudgetAccountActivityForm_Load(
        object? sender,
        EventArgs e)
    {
        if (_hasLoaded)
        {
            return;
        }

        _hasLoaded = true;

        await LoadActivityAsync();
    }

    private async void refreshButton_Click(
        object? sender,
        EventArgs e)
    {
        await LoadActivityAsync();
    }

    private async Task LoadActivityAsync()
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoadingState(
                isLoading: true);

            IReadOnlyList<BudgetAccountLog> activity =
                await _budgetAccountLogsApiClient
                    .GetAllByBudgetAccountIdAsync(
                        _budgetAccount.BudgetAccountId);

            DisplayActivity(activity);
        }
        catch (ApiClientException exception)
        {
            DisplayUnavailable();

            statusLabel.Text =
                exception.Title;

            ApiErrorDialog.Show(
                this,
                exception);
        }
        catch (HttpRequestException)
        {
            DisplayUnavailable();

            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "Account activity could not be loaded. " +
                "Make sure the ExpenseTracker service is running, then try again.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            DisplayUnavailable();

            statusLabel.Text =
                "The service returned an unexpected response.";

            MessageBox.Show(
                this,
                "The account activity could not be read. " +
                "The application components may not be using matching data contracts.",
                "Response Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            DisplayUnavailable();

            statusLabel.Text =
                "The request timed out.";

            MessageBox.Show(
                this,
                "Loading the account activity took too long. Please try again.",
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

    private void DisplayAccountSummary()
    {
        Text =
            $"{_budgetAccount.Name} Activity";

        accountNameLabel.Text =
            _budgetAccount.Name;

        statusValueLabel.Text =
            _budgetAccount.Status.ToString();

        statusValueLabel.ForeColor =
            GetStatusColor(
                _budgetAccount.Status);

        balanceValueLabel.Text =
            _displayFormatter.FormatCurrency(
                _budgetAccount.Balance);

        balanceValueLabel.ForeColor =
            GetBalanceColor(
                _budgetAccount.Balance);
    }

    private void DisplayActivity(
        IReadOnlyList<BudgetAccountLog> activity)
    {
        activityFlowLayoutPanel.SuspendLayout();

        try
        {
            ClearActivityControls();

            if (activity.Count == 0)
            {
                activityFlowLayoutPanel.Controls.Add(
                    CreateMessagePanel(
                        title:
                            "No account activity",
                        description:
                            "Changes to this account will appear here."));
            }
            else
            {
                foreach (BudgetAccountLog activityItem
                    in activity)
                {
                    activityFlowLayoutPanel.Controls.Add(
                        CreateActivityCard(
                            activityItem));
                }
            }
        }
        finally
        {
            activityFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }

        UpdateActivityCardWidths();

        statusLabel.Text =
            activity.Count switch
            {
                0 =>
                    "No account activity",

                1 =>
                    "1 activity record",

                _ =>
                    $"{activity.Count} activity records"
            };
    }

    private void DisplayUnavailable()
    {
        activityFlowLayoutPanel.SuspendLayout();

        try
        {
            ClearActivityControls();

            activityFlowLayoutPanel.Controls.Add(
                CreateMessagePanel(
                    title:
                        "Account activity unavailable",
                    description:
                        "Activity information could not be loaded."));
        }
        finally
        {
            activityFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }

        UpdateActivityCardWidths();
    }

    private void ClearActivityControls()
    {
        Control[] controls =
            activityFlowLayoutPanel.Controls
                .Cast<Control>()
                .ToArray();

        activityFlowLayoutPanel.Controls.Clear();

        foreach (Control control in controls)
        {
            control.Dispose();
        }
    }

    private Control CreateActivityCard(
        BudgetAccountLog activityItem)
    {
        var cardPanel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Height = 168,
            Margin = new Padding(0, 0, 0, 10),
            Width = MinimumReadableCardWidth
        };

        var activityTypeLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold),
            ForeColor =
                Color.FromArgb(32, 40, 48),
            Location = new Point(16, 12),
            Size = new Size(
                cardPanel.Width - 270,
                28),
            Text =
                GetActivityTitle(
                    activityItem.LogType)
        };

        var dateLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            AutoEllipsis = true,
            ForeColor = Color.DimGray,
            Location = new Point(
                cardPanel.Width - 250,
                14),
            Size = new Size(232, 24),
            Text =
                _displayFormatter.FormatUtcDateTime(
                    activityItem.LogDateTime),
            TextAlign =
                ContentAlignment.MiddleRight
        };

        var descriptionLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            ForeColor =
                Color.FromArgb(70, 70, 70),
            Location = new Point(16, 48),
            Size = new Size(
                cardPanel.Width - 190,
                25),
            Text =
                GetActivityDescription(
                    activityItem)
        };

        var amountLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold),
            ForeColor =
                GetAmountColor(
                    activityItem.Amount),
            Location = new Point(
                cardPanel.Width - 172,
                46),
            Size = new Size(154, 28),
            Text =
                FormatSignedAmount(
                    activityItem.Amount),
            TextAlign =
                ContentAlignment.MiddleRight
        };

        var dividerPanel = new Panel
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            BackColor =
                Color.FromArgb(225, 228, 232),
            Location = new Point(16, 84),
            Size = new Size(
                cardPanel.Width - 34,
                1)
        };

        var previousBalanceCaptionLabel = new Label
        {
            AutoSize = true,
            Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(16, 100),
            Text = "PREVIOUS BALANCE"
        };

        var previousBalanceValueLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold),
            ForeColor =
                GetBalanceColor(
                    activityItem.BalanceBefore),
            Location = new Point(16, 124),
            Size = new Size(
                Math.Max(
                    cardPanel.Width / 2 - 30,
                    150),
                28),
            Text =
                _displayFormatter.FormatCurrency(
                    activityItem.BalanceBefore)
        };

        var availableBalanceCaptionLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(
                cardPanel.Width / 2,
                100),
            Size = new Size(
                Math.Max(
                    cardPanel.Width / 2 - 18,
                    150),
                22),
            Text = "AVAILABLE BALANCE",
            TextAlign =
                ContentAlignment.MiddleRight
        };

        var availableBalanceValueLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold),
            ForeColor =
                GetBalanceColor(
                    activityItem.BalanceAfter),
            Location = new Point(
                cardPanel.Width / 2,
                124),
            Size = new Size(
                Math.Max(
                    cardPanel.Width / 2 - 18,
                    150),
                28),
            Text =
                _displayFormatter.FormatCurrency(
                    activityItem.BalanceAfter),
            TextAlign =
                ContentAlignment.MiddleRight
        };

        cardPanel.Controls.Add(
            activityTypeLabel);

        cardPanel.Controls.Add(
            dateLabel);

        cardPanel.Controls.Add(
            descriptionLabel);

        cardPanel.Controls.Add(
            amountLabel);

        cardPanel.Controls.Add(
            dividerPanel);

        cardPanel.Controls.Add(
            previousBalanceCaptionLabel);

        cardPanel.Controls.Add(
            previousBalanceValueLabel);

        cardPanel.Controls.Add(
            availableBalanceCaptionLabel);

        cardPanel.Controls.Add(
            availableBalanceValueLabel);

        return cardPanel;
    }

    private Control CreateMessagePanel(
        string title,
        string description)
    {
        var messagePanel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Height = 112,
            Margin = new Padding(0),
            Width = MinimumReadableCardWidth
        };

        var titleLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold),
            Location = new Point(18, 19),
            Size = new Size(
                messagePanel.Width - 36,
                28),
            Text = title
        };

        var descriptionLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            ForeColor = Color.DimGray,
            Location = new Point(18, 55),
            Size = new Size(
                messagePanel.Width - 36,
                40),
            Text = description
        };

        messagePanel.Controls.Add(
            titleLabel);

        messagePanel.Controls.Add(
            descriptionLabel);

        return messagePanel;
    }

    private string FormatSignedAmount(
        decimal amount)
    {
        string formattedAmount =
            _displayFormatter.FormatCurrency(
                Math.Abs(amount));

        return amount switch
        {
            > 0m =>
                $"+{formattedAmount}",

            < 0m =>
                $"-{formattedAmount}",

            _ =>
                formattedAmount
        };
    }

    private static string GetActivityTitle(
        BudgetAccountLogType logType)
    {
        return logType switch
        {
            BudgetAccountLogType.StartingBalance =>
                "Account Opened",

            BudgetAccountLogType.Expense =>
                "Expense",

            BudgetAccountLogType.Adjustment =>
                "Balance Change",

            _ =>
                "Account Activity"
        };
    }

    private static string GetActivityDescription(
        BudgetAccountLog activityItem)
    {
        return activityItem.LogType switch
        {
            BudgetAccountLogType.StartingBalance =>
                "Opening balance",

            BudgetAccountLogType.Expense
                when activityItem.ExpenseEntryId.HasValue =>
                    $"Expense #{activityItem.ExpenseEntryId.Value}",

            BudgetAccountLogType.Expense =>
                "Recorded expense",

            BudgetAccountLogType.Adjustment =>
                "Manual balance update",

            _ =>
                "Account balance activity"
        };
    }

    private void activityFlowLayoutPanel_ClientSizeChanged(
        object? sender,
        EventArgs e)
    {
        UpdateActivityCardWidths();
    }

    private void UpdateActivityCardWidths()
    {
        activityFlowLayoutPanel.SuspendLayout();

        try
        {
            foreach (Control activityCard
                in activityFlowLayoutPanel.Controls)
            {
                activityCard.Width =
                    GetActivityCardWidth(
                        activityCard.Margin);
            }
        }
        finally
        {
            activityFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }
    }

    private int GetActivityCardWidth(
        Padding cardMargin)
    {
        int verticalScrollBarWidth =
            activityFlowLayoutPanel.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth
                : 0;

        int availableWidth =
            activityFlowLayoutPanel.ClientSize.Width -
            activityFlowLayoutPanel.Padding.Horizontal -
            cardMargin.Horizontal -
            verticalScrollBarWidth -
            4;

        return Math.Max(
            availableWidth,
            MinimumReadableCardWidth);
    }

    private void SetLoadingState(
        bool isLoading)
    {
        _isLoading = isLoading;

        UseWaitCursor =
            isLoading;

        refreshButton.Enabled =
            !isLoading;

        activityFlowLayoutPanel.Enabled =
            !isLoading;

        if (isLoading)
        {
            statusLabel.Text =
                "Loading account activity...";
        }
    }

    private static Color GetAmountColor(
        decimal amount)
    {
        return amount switch
        {
            > 0m =>
                Color.Green,

            < 0m =>
                Color.Firebrick,

            _ =>
                Color.FromArgb(32, 40, 48)
        };
    }

    private static Color GetBalanceColor(
        decimal balance)
    {
        return balance switch
        {
            > 0m =>
                Color.Green,

            < 0m =>
                Color.Firebrick,

            _ =>
                Color.FromArgb(32, 40, 48)
        };
    }

    private static Color GetStatusColor(
        BudgetAccountStatus status)
    {
        return status switch
        {
            BudgetAccountStatus.Open =>
                Color.Green,

            BudgetAccountStatus.Archived =>
                Color.DarkOrange,

            BudgetAccountStatus.Settled =>
                Color.DimGray,

            _ =>
                Color.FromArgb(32, 40, 48)
        };
    }

    protected override void OnShown(
        EventArgs e)
    {
        base.OnShown(e);

        closeButton.Focus();
    }
}
