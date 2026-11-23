using System.Text.Json;

using ExpenseTracker.WinForms.Features.Budget.Accounts.Api;
using ExpenseTracker.WinForms.Features.Budget.Accounts.Models;
using ExpenseTracker.WinForms.Features.Budget.Accounts.Views;

using ExpenseTracker.WinForms.Features.Budget.Logs.Api;
using ExpenseTracker.WinForms.Features.Budget.Logs.Views;

using ExpenseTracker.WinForms.Features.Settings.Services;

using ExpenseTracker.WinForms.Infrastructure.Dialogs;
using ExpenseTracker.WinForms.Infrastructure.Http;
using ExpenseTracker.WinForms.Infrastructure.Presentation;

namespace ExpenseTracker.WinForms.Features.Budget.Views;

public partial class BudgetsView : UserControl
{
    private const int MinimumReadableCardWidth = 520;

    private readonly BudgetAccountsApiClient
        _budgetAccountsApiClient;

    private readonly BudgetAccountLogsApiClient
        _budgetAccountLogsApiClient;

    private readonly DisplayFormatter
        _displayFormatter;

    private readonly DisplaySettingsService
        _displaySettingsService;

    private IReadOnlyList<BudgetAccount>
        _budgetAccounts = [];

    private bool _hasLoaded;
    private bool _isLoading;

    public BudgetsView(
        BudgetAccountsApiClient budgetAccountsApiClient,
        BudgetAccountLogsApiClient budgetAccountLogsApiClient,
        DisplayFormatter displayFormatter,
        DisplaySettingsService displaySettingsService)
    {
        InitializeComponent();

        _budgetAccountsApiClient =
            budgetAccountsApiClient;

        _budgetAccountLogsApiClient =
            budgetAccountLogsApiClient;

        _displayFormatter =
            displayFormatter;

        _displaySettingsService =
            displaySettingsService;

        Load +=
            BudgetsView_Load;

        refreshButton.Click +=
            refreshButton_Click;

        addAccountButton.Click +=
            addAccountButton_Click;

        accountsFlowLayoutPanel.ClientSizeChanged +=
            accountsFlowLayoutPanel_ClientSizeChanged;

        _displaySettingsService.SettingsChanged +=
            displaySettingsService_SettingsChanged;
    }

    private async void BudgetsView_Load(
        object? sender,
        EventArgs e)
    {
        if (_hasLoaded)
        {
            return;
        }

        _hasLoaded = true;

        await LoadAccountsAsync();
    }

    private async void refreshButton_Click(
        object? sender,
        EventArgs e)
    {
        await LoadAccountsAsync();
    }

    private async void addAccountButton_Click(
        object? sender,
        EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        using var editorForm =
            new BudgetAccountEditorForm();

        DialogResult dialogResult =
            editorForm.ShowDialog(this);

        if (dialogResult != DialogResult.OK ||
            editorForm.CreateRequest is null)
        {
            return;
        }

        await CreateAccountAsync(
            editorForm.CreateRequest);
    }

    private async Task LoadAccountsAsync()
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoadingState(
                isLoading: true);

            _budgetAccounts =
                await _budgetAccountsApiClient
                    .GetAllAsync();

            DisplayAccounts();
        }
        catch (ApiClientException exception)
        {
            _budgetAccounts = [];

            DisplayUnavailable();

            statusLabel.Text =
                exception.Title;

            ApiErrorDialog.Show(
                this,
                exception);
        }
        catch (HttpRequestException)
        {
            _budgetAccounts = [];

            DisplayUnavailable();

            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "Budget accounts could not be loaded. " +
                "Make sure the ExpenseTracker service is running, then try again.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            _budgetAccounts = [];

            DisplayUnavailable();

            statusLabel.Text =
                "The service returned an unexpected response.";

            MessageBox.Show(
                this,
                "The budget account information could not be read. " +
                "The application components may not be using matching data contracts.",
                "Response Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            _budgetAccounts = [];

            DisplayUnavailable();

            statusLabel.Text =
                "The request timed out.";

            MessageBox.Show(
                this,
                "Loading budget accounts took too long. Please try again.",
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

    private async Task CreateAccountAsync(
        CreateBudgetAccountRequest request)
    {
        try
        {
            SetLoadingState(
                isLoading: true);

            statusLabel.Text =
                "Adding budget account...";

            BudgetAccount createdAccount =
                await _budgetAccountsApiClient
                    .CreateAsync(request);

            await ReloadAccountsAfterMutationAsync();

            MessageBox.Show(
                this,
                $"The account \"{createdAccount.Name}\" was added successfully.",
                "Account Added",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ApiClientException exception)
        {
            ShowApiError(exception);
        }
        catch (HttpRequestException)
        {
            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "The account could not be added because the service is unavailable. " +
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
                "The account may have been added, but the response could not be read. " +
                "Refresh the account list before trying again.",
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
                "Refresh the account list before trying again.",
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

    private async Task EditAccountAsync(
        BudgetAccount budgetAccount)
    {
        using var editorForm =
            new BudgetAccountEditorForm(
                budgetAccount);

        DialogResult dialogResult =
            editorForm.ShowDialog(this);

        if (dialogResult != DialogResult.OK ||
            editorForm.UpdateRequest is null)
        {
            return;
        }

        try
        {
            SetLoadingState(
                isLoading: true);

            statusLabel.Text =
                "Saving account changes...";

            BudgetAccount updatedAccount =
                await _budgetAccountsApiClient.UpdateAsync(
                    budgetAccount.BudgetAccountId,
                    editorForm.UpdateRequest);

            await ReloadAccountsAfterMutationAsync();

            MessageBox.Show(
                this,
                $"The account \"{updatedAccount.Name}\" was updated successfully.",
                "Account Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ApiClientException exception)
        {
            ShowApiError(exception);
        }
        catch (HttpRequestException)
        {
            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "The account could not be updated because the service is unavailable. " +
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
                "The account may have been updated, but the response could not be read. " +
                "Refresh the account list before trying again.",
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
                "Refresh the account list before trying again.",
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

    private async Task DeleteAccountAsync(
        BudgetAccount budgetAccount)
    {
        DialogResult confirmationResult =
            MessageBox.Show(
                this,
                $"Delete \"{budgetAccount.Name}\"?\n\n" +
                "This will permanently remove the account and its activity history. " +
                "Existing expense records will remain available.",
                "Delete Budget Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

        if (confirmationResult != DialogResult.Yes)
        {
            return;
        }

        try
        {
            SetLoadingState(
                isLoading: true);

            statusLabel.Text =
                "Deleting budget account...";

            await _budgetAccountsApiClient.DeleteAsync(
                budgetAccount.BudgetAccountId);

            await ReloadAccountsAfterMutationAsync();

            MessageBox.Show(
                this,
                $"The account \"{budgetAccount.Name}\" was deleted successfully.",
                "Account Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ApiClientException exception)
        {
            ShowApiError(exception);
        }
        catch (HttpRequestException)
        {
            statusLabel.Text =
                "Unable to connect to the ExpenseTracker service.";

            MessageBox.Show(
                this,
                "The account could not be deleted because the service is unavailable. " +
                "Make sure the ExpenseTracker service is running, then try again.",
                "Connection Error",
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
                "Refresh the account list before trying again.",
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

    private void ShowAccountActivity(
        BudgetAccount budgetAccount)
    {
        if (_isLoading)
        {
            return;
        }

        using var activityForm =
            new BudgetAccountActivityForm(
                budgetAccount,
                _budgetAccountLogsApiClient,
                _displayFormatter);

        activityForm.ShowDialog(this);
    }

    private async Task ReloadAccountsAfterMutationAsync()
    {
        _budgetAccounts =
            await _budgetAccountsApiClient
                .GetAllAsync();

        DisplayAccounts();
    }

    private void DisplayAccounts()
    {
        accountsFlowLayoutPanel.SuspendLayout();

        try
        {
            ClearAccountCards();

            if (_budgetAccounts.Count == 0)
            {
                accountsFlowLayoutPanel.Controls.Add(
                    CreateEmptyStatePanel());
            }
            else
            {
                foreach (BudgetAccount budgetAccount
                    in _budgetAccounts)
                {
                    accountsFlowLayoutPanel.Controls.Add(
                        CreateAccountCard(
                            budgetAccount));
                }
            }
        }
        finally
        {
            accountsFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }

        UpdateAccountCardWidths();
        UpdateStatus();
    }

    private void DisplayUnavailable()
    {
        accountsFlowLayoutPanel.SuspendLayout();

        try
        {
            ClearAccountCards();

            accountsFlowLayoutPanel.Controls.Add(
                CreateMessagePanel(
                    title:
                        "Budget accounts unavailable",
                    description:
                        "Account information could not be loaded.",
                    includeAddButton:
                        false));
        }
        finally
        {
            accountsFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }

        UpdateAccountCardWidths();
    }

    private void ClearAccountCards()
    {
        Control[] controls =
            accountsFlowLayoutPanel.Controls
                .Cast<Control>()
                .ToArray();

        accountsFlowLayoutPanel.Controls.Clear();

        foreach (Control control in controls)
        {
            control.Dispose();
        }
    }

    private Control CreateAccountCard(
        BudgetAccount budgetAccount)
    {
        var cardPanel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Height = 216,
            Margin = new Padding(0, 0, 0, 12),
            Width = MinimumReadableCardWidth
        };

        var nameLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold),
            ForeColor =
                Color.FromArgb(32, 40, 48),
            Location = new Point(18, 14),
            Size = new Size(
                cardPanel.Width - 150,
                32),
            Text = budgetAccount.Name
        };

        var statusLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold),
            ForeColor =
                GetStatusColor(
                    budgetAccount.Status),
            Location = new Point(
                cardPanel.Width - 130,
                17),
            Size = new Size(110, 27),
            Text =
                budgetAccount.Status.ToString(),
            TextAlign =
                ContentAlignment.MiddleRight
        };

        var balanceCaptionLabel = new Label
        {
            AutoSize = true,
            Font = new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold),
            ForeColor =
                Color.DimGray,
            Location =
                new Point(18, 57),
            Text =
                "AVAILABLE BALANCE"
        };

        var balanceValueLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                17F,
                FontStyle.Bold),
            ForeColor =
                GetBalanceColor(
                    budgetAccount.Balance),
            Location = new Point(16, 80),
            Size = new Size(
                cardPanel.Width - 32,
                42),
            Text =
                _displayFormatter.FormatCurrency(
                    budgetAccount.Balance)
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
            Location = new Point(18, 126),
            Size = new Size(
                cardPanel.Width - 36,
                24),
            Text =
                GetDescriptionText(
                    budgetAccount.Description)
        };

        var updatedLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font(
                "Segoe UI",
                8.5F),
            ForeColor =
                Color.DimGray,
            Location = new Point(18, 153),
            Size = new Size(
                cardPanel.Width - 378,
                24),
            Text =
                "Updated " +
                _displayFormatter.FormatUtcDateTime(
                    budgetAccount.LastUpdatedDateTime)
        };

        var activityButton = new Button
        {
            Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right,
            Cursor = Cursors.Hand,
            Location = new Point(
                cardPanel.Width - 338,
                164),
            Size = new Size(104, 36),
            Text = "Activity",
            UseVisualStyleBackColor = true
        };

        var editButton = new Button
        {
            Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right,
            Cursor = Cursors.Hand,
            Enabled =
                budgetAccount.Status !=
                BudgetAccountStatus.Settled,
            Location = new Point(
                cardPanel.Width - 224,
                164),
            Size = new Size(94, 36),
            Text = "Edit",
            UseVisualStyleBackColor = true
        };

        var deleteButton = new Button
        {
            Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right,
            Cursor = Cursors.Hand,
            ForeColor =
                Color.Firebrick,
            Location = new Point(
                cardPanel.Width - 120,
                164),
            Size = new Size(100, 36),
            Text = "Delete",
            UseVisualStyleBackColor = true
        };

        activityButton.Click +=
            (_, _) =>
                ShowAccountActivity(
                    budgetAccount);

        editButton.Click +=
            async (_, _) =>
                await EditAccountAsync(
                    budgetAccount);

        deleteButton.Click +=
            async (_, _) =>
                await DeleteAccountAsync(
                    budgetAccount);

        cardPanel.Controls.Add(
            nameLabel);

        cardPanel.Controls.Add(
            statusLabel);

        cardPanel.Controls.Add(
            balanceCaptionLabel);

        cardPanel.Controls.Add(
            balanceValueLabel);

        cardPanel.Controls.Add(
            descriptionLabel);

        cardPanel.Controls.Add(
            updatedLabel);

        cardPanel.Controls.Add(
            activityButton);

        cardPanel.Controls.Add(
            editButton);

        cardPanel.Controls.Add(
            deleteButton);

        return cardPanel;
    }

    private Control CreateEmptyStatePanel()
    {
        return CreateMessagePanel(
            title:
                "No budget accounts yet",
            description:
                "Create an account to organize and monitor money available for different expenses.",
            includeAddButton:
                true);
    }

    private Control CreateMessagePanel(
        string title,
        string description,
        bool includeAddButton)
    {
        var messagePanel = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Height = includeAddButton
                ? 180
                : 132,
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
                12F,
                FontStyle.Bold),
            Location = new Point(20, 20),
            Size = new Size(
                messagePanel.Width - 40,
                30),
            Text = title,
            TextAlign =
                ContentAlignment.MiddleCenter
        };

        var descriptionLabel = new Label
        {
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right,
            ForeColor =
                Color.DimGray,
            Location = new Point(40, 60),
            Size = new Size(
                messagePanel.Width - 80,
                48),
            Text = description,
            TextAlign =
                ContentAlignment.TopCenter
        };

        messagePanel.Controls.Add(
            titleLabel);

        messagePanel.Controls.Add(
            descriptionLabel);

        if (includeAddButton)
        {
            var addButton = new Button
            {
                Anchor =
                    AnchorStyles.Top,
                BackColor =
                    Color.Green,
                Cursor =
                    Cursors.Hand,
                FlatStyle =
                    FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold),
                ForeColor =
                    Color.White,
                Location = new Point(
                    messagePanel.Width / 2 - 75,
                    122),
                Size = new Size(150, 40),
                Text = "Add Account",
                UseVisualStyleBackColor =
                    false
            };

            addButton.FlatAppearance.BorderSize =
                0;

            addButton.Click +=
                addAccountButton_Click;

            messagePanel.Controls.Add(
                addButton);
        }

        return messagePanel;
    }

    private void accountsFlowLayoutPanel_ClientSizeChanged(
        object? sender,
        EventArgs e)
    {
        UpdateAccountCardWidths();
    }

    private void UpdateAccountCardWidths()
    {
        accountsFlowLayoutPanel.SuspendLayout();

        try
        {
            foreach (Control accountCard
                in accountsFlowLayoutPanel.Controls)
            {
                accountCard.Width =
                    GetAccountCardWidth(
                        accountCard.Margin);
            }
        }
        finally
        {
            accountsFlowLayoutPanel.ResumeLayout(
                performLayout: true);
        }
    }

    private int GetAccountCardWidth(
        Padding cardMargin)
    {
        int verticalScrollBarWidth =
            accountsFlowLayoutPanel.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth
                : 0;

        int availableWidth =
            accountsFlowLayoutPanel.ClientSize.Width -
            accountsFlowLayoutPanel.Padding.Horizontal -
            cardMargin.Horizontal -
            verticalScrollBarWidth -
            4;

        return Math.Max(
            availableWidth,
            MinimumReadableCardWidth);
    }

    private void UpdateStatus()
    {
        statusLabel.Text =
            _budgetAccounts.Count switch
            {
                0 =>
                    "No budget accounts have been added.",

                1 =>
                    "1 budget account",

                _ =>
                    $"{_budgetAccounts.Count} budget accounts"
            };
    }

    private void SetLoadingState(
        bool isLoading)
    {
        _isLoading =
            isLoading;

        UseWaitCursor =
            isLoading;

        refreshButton.Enabled =
            !isLoading;

        addAccountButton.Enabled =
            !isLoading;

        accountsFlowLayoutPanel.Enabled =
            !isLoading;

        if (isLoading)
        {
            statusLabel.Text =
                "Loading budget accounts...";
        }
    }

    private void ShowApiError(
        ApiClientException exception)
    {
        statusLabel.Text =
            exception.Title;

        ApiErrorDialog.Show(
            this,
            exception);
    }

    private void displaySettingsService_SettingsChanged(
        object? sender,
        EventArgs e)
    {
        if (!_hasLoaded)
        {
            return;
        }

        DisplayAccounts();
    }

    private static string GetDescriptionText(
        string? description)
    {
        return string.IsNullOrWhiteSpace(
                description)
            ? "No description"
            : description.Trim();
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
}
