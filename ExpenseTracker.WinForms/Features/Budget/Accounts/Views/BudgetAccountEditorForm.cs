using ExpenseTracker.WinForms.Features.Budget.Accounts.Models;

namespace ExpenseTracker.WinForms.Features.Budget.Accounts.Views;

public partial class BudgetAccountEditorForm : Form
{
    private readonly BudgetAccount? _budgetAccount;

    public BudgetAccountEditorForm()
    {
        InitializeComponent();

        ConfigureCreateMode();
    }

    public BudgetAccountEditorForm(
        BudgetAccount budgetAccount)
    {
        ArgumentNullException.ThrowIfNull(
            budgetAccount);

        InitializeComponent();

        _budgetAccount = budgetAccount;

        ConfigureEditMode();
    }

    public CreateBudgetAccountRequest? CreateRequest
    {
        get;
        private set;
    }

    public UpdateBudgetAccountRequest? UpdateRequest
    {
        get;
        private set;
    }

    private void ConfigureCreateMode()
    {
        Text = "Add Budget Account";

        titleLabel.Text =
            "Add Budget Account";

        descriptionLabel.Text =
            "Create an account for tracking available funds.";

        balanceLabel.Text =
            "Opening Balance";

        balanceHelpLabel.Text =
            "This amount will be saved as the account's starting balance.";

        statusLabel.Visible = false;
        statusComboBox.Visible = false;

        saveButton.Text =
            "Add Account";
    }

    private void ConfigureEditMode()
    {
        if (_budgetAccount is null)
        {
            return;
        }

        Text = "Edit Budget Account";

        titleLabel.Text =
            "Edit Budget Account";

        descriptionLabel.Text =
            "Update the account details, balance, or status.";

        balanceLabel.Text =
            "Current Balance";

        balanceHelpLabel.Text =
            "Changing the balance will appear in the account activity as a Balance Change.";

        nameTextBox.Text =
            _budgetAccount.Name;

        descriptionTextBox.Text =
            _budgetAccount.Description ?? string.Empty;

        balanceNumericUpDown.Value =
            _budgetAccount.Balance;

        ConfigureStatusOptions();

        statusComboBox.SelectedItem =
            _budgetAccount.Status;

        saveButton.Text =
            "Save Changes";
    }

    private void ConfigureStatusOptions()
    {
        statusComboBox.DataSource =
            Enum.GetValues<BudgetAccountStatus>();
    }

    private void saveButton_Click(
        object? sender,
        EventArgs e)
    {
        if (!ValidateInput())
        {
            return;
        }

        string name =
            nameTextBox.Text.Trim();

        string description =
            descriptionTextBox.Text.Trim();

        decimal balance =
            balanceNumericUpDown.Value;

        string? normalizedDescription =
            string.IsNullOrWhiteSpace(description)
                ? string.Empty
                : description;

        if (_budgetAccount is null)
        {
            CreateRequest =
                new CreateBudgetAccountRequest
                {
                    Name = name,
                    Description = normalizedDescription,
                    Balance = balance
                };
        }
        else
        {
            BudgetAccountStatus selectedStatus =
                statusComboBox.SelectedItem
                    is BudgetAccountStatus status
                        ? status
                        : _budgetAccount.Status;

            UpdateRequest =
                new UpdateBudgetAccountRequest
                {
                    Name = name,
                    Description = normalizedDescription,
                    Balance = balance,
                    Status = selectedStatus
                };
        }

        DialogResult =
            DialogResult.OK;

        Close();
    }

    private bool ValidateInput()
    {
        errorProvider.Clear();

        if (string.IsNullOrWhiteSpace(
                nameTextBox.Text))
        {
            errorProvider.SetError(
                nameTextBox,
                "Account name is required.");

            nameTextBox.Focus();

            return false;
        }

        if (_budgetAccount is not null &&
            statusComboBox.SelectedItem is null)
        {
            errorProvider.SetError(
                statusComboBox,
                "Select an account status.");

            statusComboBox.Focus();

            return false;
        }

        return true;
    }

    protected override void OnShown(
        EventArgs e)
    {
        base.OnShown(e);

        nameTextBox.Focus();
        nameTextBox.SelectAll();
    }
}
