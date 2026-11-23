namespace ExpenseTracker.WinForms.Features.Budget.Accounts.Views;

partial class BudgetAccountEditorForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(
        bool disposing)
    {
        if (disposing &&
            components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components =
            new System.ComponentModel.Container();

        formLayoutPanel =
            new TableLayoutPanel();

        headingPanel =
            new Panel();

        titleLabel =
            new Label();

        descriptionLabel =
            new Label();

        nameLabel =
            new Label();

        nameTextBox =
            new TextBox();

        accountDescriptionLabel =
            new Label();

        descriptionTextBox =
            new TextBox();

        balanceLabel =
            new Label();

        balanceNumericUpDown =
            new NumericUpDown();

        balanceHelpLabel =
            new Label();

        statusLabel =
            new Label();

        statusComboBox =
            new ComboBox();

        buttonPanel =
            new FlowLayoutPanel();

        saveButton =
            new Button();

        cancelButton =
            new Button();

        errorProvider =
            new ErrorProvider(components);

        formLayoutPanel.SuspendLayout();
        headingPanel.SuspendLayout();

        ((System.ComponentModel.ISupportInitialize)
            balanceNumericUpDown).BeginInit();

        buttonPanel.SuspendLayout();

        ((System.ComponentModel.ISupportInitialize)
            errorProvider).BeginInit();

        SuspendLayout();

        //
        // formLayoutPanel
        //
        formLayoutPanel.ColumnCount = 1;

        formLayoutPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,
                100F));

        formLayoutPanel.Controls.Add(
            headingPanel,
            0,
            0);

        formLayoutPanel.Controls.Add(
            nameLabel,
            0,
            1);

        formLayoutPanel.Controls.Add(
            nameTextBox,
            0,
            2);

        formLayoutPanel.Controls.Add(
            accountDescriptionLabel,
            0,
            3);

        formLayoutPanel.Controls.Add(
            descriptionTextBox,
            0,
            4);

        formLayoutPanel.Controls.Add(
            balanceLabel,
            0,
            5);

        formLayoutPanel.Controls.Add(
            balanceNumericUpDown,
            0,
            6);

        formLayoutPanel.Controls.Add(
            balanceHelpLabel,
            0,
            7);

        formLayoutPanel.Controls.Add(
            statusLabel,
            0,
            8);

        formLayoutPanel.Controls.Add(
            statusComboBox,
            0,
            9);

        formLayoutPanel.Controls.Add(
            buttonPanel,
            0,
            10);

        formLayoutPanel.Dock =
            DockStyle.Fill;

        formLayoutPanel.Location =
            new Point(0, 0);

        formLayoutPanel.Name =
            "formLayoutPanel";

        formLayoutPanel.Padding =
            new Padding(24);

        formLayoutPanel.RowCount = 11;

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                78F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                28F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                42F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                28F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                92F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                28F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                42F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                48F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                28F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                42F));

        formLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,
                100F));

        formLayoutPanel.Size =
            new Size(560, 650);

        formLayoutPanel.TabIndex = 0;

        //
        // headingPanel
        //
        headingPanel.Controls.Add(
            descriptionLabel);

        headingPanel.Controls.Add(
            titleLabel);

        headingPanel.Dock =
            DockStyle.Fill;

        headingPanel.Location =
            new Point(27, 27);

        headingPanel.Name =
            "headingPanel";

        headingPanel.Size =
            new Size(506, 72);

        headingPanel.TabIndex = 0;

        //
        // titleLabel
        //
        titleLabel.AutoSize =
            true;

        titleLabel.Font =
            new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold);

        titleLabel.ForeColor =
            Color.FromArgb(32, 40, 48);

        titleLabel.Location =
            new Point(-3, -5);

        titleLabel.Name =
            "titleLabel";

        titleLabel.Size =
            new Size(301, 41);

        titleLabel.TabIndex = 0;

        titleLabel.Text =
            "Add Budget Account";

        //
        // descriptionLabel
        //
        descriptionLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        descriptionLabel.AutoEllipsis =
            true;

        descriptionLabel.ForeColor =
            Color.DimGray;

        descriptionLabel.Location =
            new Point(0, 40);

        descriptionLabel.Name =
            "descriptionLabel";

        descriptionLabel.Size =
            new Size(506, 24);

        descriptionLabel.TabIndex = 1;

        descriptionLabel.Text =
            "Create an account for tracking available funds.";

        //
        // nameLabel
        //
        nameLabel.Dock =
            DockStyle.Fill;

        nameLabel.ForeColor =
            Color.FromArgb(64, 64, 64);

        nameLabel.Location =
            new Point(27, 102);

        nameLabel.Name =
            "nameLabel";

        nameLabel.Size =
            new Size(506, 28);

        nameLabel.TabIndex = 1;

        nameLabel.Text =
            "Account Name";

        nameLabel.TextAlign =
            ContentAlignment.BottomLeft;

        //
        // nameTextBox
        //
        nameTextBox.Dock =
            DockStyle.Top;

        nameTextBox.Location =
            new Point(27, 133);

        nameTextBox.MaxLength =
            100;

        nameTextBox.Name =
            "nameTextBox";

        nameTextBox.PlaceholderText =
            "Example: Daily Expenses";

        nameTextBox.Size =
            new Size(506, 27);

        nameTextBox.TabIndex = 2;

        //
        // accountDescriptionLabel
        //
        accountDescriptionLabel.Dock =
            DockStyle.Fill;

        accountDescriptionLabel.ForeColor =
            Color.FromArgb(64, 64, 64);

        accountDescriptionLabel.Location =
            new Point(27, 172);

        accountDescriptionLabel.Name =
            "accountDescriptionLabel";

        accountDescriptionLabel.Size =
            new Size(506, 28);

        accountDescriptionLabel.TabIndex = 3;

        accountDescriptionLabel.Text =
            "Description (optional)";

        accountDescriptionLabel.TextAlign =
            ContentAlignment.BottomLeft;

        //
        // descriptionTextBox
        //
        descriptionTextBox.Dock =
            DockStyle.Fill;

        descriptionTextBox.Location =
            new Point(27, 203);

        descriptionTextBox.MaxLength =
            500;

        descriptionTextBox.Multiline =
            true;

        descriptionTextBox.Name =
            "descriptionTextBox";

        descriptionTextBox.PlaceholderText =
            "Example: Meals, transportation, and daily needs";

        descriptionTextBox.ScrollBars =
            ScrollBars.Vertical;

        descriptionTextBox.Size =
            new Size(506, 86);

        descriptionTextBox.TabIndex = 4;

        //
        // balanceLabel
        //
        balanceLabel.Dock =
            DockStyle.Fill;

        balanceLabel.ForeColor =
            Color.FromArgb(64, 64, 64);

        balanceLabel.Location =
            new Point(27, 292);

        balanceLabel.Name =
            "balanceLabel";

        balanceLabel.Size =
            new Size(506, 28);

        balanceLabel.TabIndex = 5;

        balanceLabel.Text =
            "Opening Balance";

        balanceLabel.TextAlign =
            ContentAlignment.BottomLeft;

        //
        // balanceNumericUpDown
        //
        balanceNumericUpDown.DecimalPlaces =
            2;

        balanceNumericUpDown.Dock =
            DockStyle.Top;

        balanceNumericUpDown.Increment =
            100M;

        balanceNumericUpDown.Location =
            new Point(27, 323);

        balanceNumericUpDown.Maximum =
            9999999999999999.99M;

        balanceNumericUpDown.Minimum =
            -9999999999999999.99M;

        balanceNumericUpDown.Name =
            "balanceNumericUpDown";

        balanceNumericUpDown.Size =
            new Size(506, 27);

        balanceNumericUpDown.TabIndex = 6;

        balanceNumericUpDown.TextAlign =
            HorizontalAlignment.Right;

        balanceNumericUpDown.ThousandsSeparator =
            true;

        //
        // balanceHelpLabel
        //
        balanceHelpLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        balanceHelpLabel.AutoEllipsis =
            true;

        balanceHelpLabel.ForeColor =
            Color.DimGray;

        balanceHelpLabel.Location =
            new Point(27, 362);

        balanceHelpLabel.Name =
            "balanceHelpLabel";

        balanceHelpLabel.Size =
            new Size(506, 40);

        balanceHelpLabel.TabIndex = 7;

        balanceHelpLabel.Text =
            "This amount will be saved as the account's starting balance.";

        //
        // statusLabel
        //
        statusLabel.Dock =
            DockStyle.Fill;

        statusLabel.ForeColor =
            Color.FromArgb(64, 64, 64);

        statusLabel.Location =
            new Point(27, 410);

        statusLabel.Name =
            "statusLabel";

        statusLabel.Size =
            new Size(506, 28);

        statusLabel.TabIndex = 8;

        statusLabel.Text =
            "Status";

        statusLabel.TextAlign =
            ContentAlignment.BottomLeft;

        //
        // statusComboBox
        //
        statusComboBox.Dock =
            DockStyle.Top;

        statusComboBox.DropDownStyle =
            ComboBoxStyle.DropDownList;

        statusComboBox.FormattingEnabled =
            true;

        statusComboBox.Location =
            new Point(27, 441);

        statusComboBox.Name =
            "statusComboBox";

        statusComboBox.Size =
            new Size(506, 28);

        statusComboBox.TabIndex = 9;

        //
        // buttonPanel
        //
        buttonPanel.Controls.Add(
            saveButton);

        buttonPanel.Controls.Add(
            cancelButton);

        buttonPanel.Dock =
            DockStyle.Fill;

        buttonPanel.FlowDirection =
            FlowDirection.RightToLeft;

        buttonPanel.Location =
            new Point(27, 483);

        buttonPanel.Name =
            "buttonPanel";

        buttonPanel.Padding =
            new Padding(0, 24, 0, 0);

        buttonPanel.Size =
            new Size(506, 140);

        buttonPanel.TabIndex = 10;

        buttonPanel.WrapContents =
            false;

        //
        // saveButton
        //
        saveButton.BackColor =
            Color.Green;

        saveButton.Cursor =
            Cursors.Hand;

        saveButton.FlatAppearance.BorderSize =
            0;

        saveButton.FlatStyle =
            FlatStyle.Flat;

        saveButton.Font =
            new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold);

        saveButton.ForeColor =
            Color.White;

        saveButton.Location =
            new Point(364, 27);

        saveButton.Name =
            "saveButton";

        saveButton.Size =
            new Size(139, 40);

        saveButton.TabIndex = 0;

        saveButton.Text =
            "Add Account";

        saveButton.UseVisualStyleBackColor =
            false;

        saveButton.Click +=
            saveButton_Click;

        //
        // cancelButton
        //
        cancelButton.Cursor =
            Cursors.Hand;

        cancelButton.DialogResult =
            DialogResult.Cancel;

        cancelButton.Location =
            new Point(241, 27);

        cancelButton.Margin =
            new Padding(3, 3, 8, 3);

        cancelButton.Name =
            "cancelButton";

        cancelButton.Size =
            new Size(112, 40);

        cancelButton.TabIndex = 1;

        cancelButton.Text =
            "Cancel";

        cancelButton.UseVisualStyleBackColor =
            true;

        //
        // errorProvider
        //
        errorProvider.BlinkStyle =
            ErrorBlinkStyle.NeverBlink;

        errorProvider.ContainerControl =
            this;

        //
        // BudgetAccountEditorForm
        //
        AcceptButton =
            saveButton;

        AutoScaleDimensions =
            new SizeF(8F, 20F);

        AutoScaleMode =
            AutoScaleMode.Font;

        BackColor =
            Color.White;

        CancelButton =
            cancelButton;

        ClientSize =
            new Size(560, 650);

        Controls.Add(
            formLayoutPanel);

        FormBorderStyle =
            FormBorderStyle.FixedDialog;

        MaximizeBox =
            false;

        MinimizeBox =
            false;

        Name =
            "BudgetAccountEditorForm";

        ShowInTaskbar =
            false;

        StartPosition =
            FormStartPosition.CenterParent;

        Text =
            "Add Budget Account";

        formLayoutPanel.ResumeLayout(false);
        formLayoutPanel.PerformLayout();
        headingPanel.ResumeLayout(false);
        headingPanel.PerformLayout();

        ((System.ComponentModel.ISupportInitialize)
            balanceNumericUpDown).EndInit();

        buttonPanel.ResumeLayout(false);

        ((System.ComponentModel.ISupportInitialize)
            errorProvider).EndInit();

        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel formLayoutPanel;

    private Panel headingPanel;
    private Label titleLabel;
    private Label descriptionLabel;

    private Label nameLabel;
    private TextBox nameTextBox;

    private Label accountDescriptionLabel;
    private TextBox descriptionTextBox;

    private Label balanceLabel;
    private NumericUpDown balanceNumericUpDown;
    private Label balanceHelpLabel;

    private Label statusLabel;
    private ComboBox statusComboBox;

    private FlowLayoutPanel buttonPanel;
    private Button saveButton;
    private Button cancelButton;

    private ErrorProvider errorProvider;
}
