namespace ExpenseTracker.WinForms.Features.Budget.Logs.Views;

partial class BudgetAccountActivityForm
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
        pageLayoutPanel =
            new TableLayoutPanel();

        headerPanel =
            new Panel();

        accountNameLabel =
            new Label();

        currentBalanceCaptionLabel =
            new Label();

        balanceValueLabel =
            new Label();

        statusCaptionLabel =
            new Label();

        statusValueLabel =
            new Label();

        activityHeadingPanel =
            new Panel();

        activityTitleLabel =
            new Label();

        activityDescriptionLabel =
            new Label();

        refreshButton =
            new Button();

        activityFlowLayoutPanel =
            new FlowLayoutPanel();

        footerPanel =
            new Panel();

        statusLabel =
            new Label();

        closeButton =
            new Button();

        pageLayoutPanel.SuspendLayout();
        headerPanel.SuspendLayout();
        activityHeadingPanel.SuspendLayout();
        footerPanel.SuspendLayout();
        SuspendLayout();

        //
        // pageLayoutPanel
        //
        pageLayoutPanel.ColumnCount = 1;

        pageLayoutPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,
                100F));

        pageLayoutPanel.Controls.Add(
            headerPanel,
            0,
            0);

        pageLayoutPanel.Controls.Add(
            activityHeadingPanel,
            0,
            1);

        pageLayoutPanel.Controls.Add(
            activityFlowLayoutPanel,
            0,
            2);

        pageLayoutPanel.Controls.Add(
            footerPanel,
            0,
            3);

        pageLayoutPanel.Dock =
            DockStyle.Fill;

        pageLayoutPanel.Location =
            new Point(0, 0);

        pageLayoutPanel.Name =
            "pageLayoutPanel";

        pageLayoutPanel.Padding =
            new Padding(24);

        pageLayoutPanel.RowCount = 4;

        pageLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                148F));

        pageLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                72F));

        pageLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,
                100F));

        pageLayoutPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                68F));

        pageLayoutPanel.Size =
            new Size(900, 720);

        pageLayoutPanel.TabIndex = 0;

        //
        // headerPanel
        //
        headerPanel.BackColor =
            Color.FromArgb(247, 250, 248);

        headerPanel.BorderStyle =
            BorderStyle.FixedSingle;

        headerPanel.Controls.Add(
            statusValueLabel);

        headerPanel.Controls.Add(
            statusCaptionLabel);

        headerPanel.Controls.Add(
            balanceValueLabel);

        headerPanel.Controls.Add(
            currentBalanceCaptionLabel);

        headerPanel.Controls.Add(
            accountNameLabel);

        headerPanel.Dock =
            DockStyle.Fill;

        headerPanel.Location =
            new Point(27, 27);

        headerPanel.Name =
            "headerPanel";

        headerPanel.Size =
            new Size(846, 126);

        headerPanel.TabIndex = 0;

        //
        // accountNameLabel
        //
        accountNameLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        accountNameLabel.AutoEllipsis =
            true;

        accountNameLabel.Font =
            new Font(
                "Segoe UI",
                19F,
                FontStyle.Bold);

        accountNameLabel.ForeColor =
            Color.FromArgb(32, 40, 48);

        accountNameLabel.Location =
            new Point(20, 14);

        accountNameLabel.Name =
            "accountNameLabel";

        accountNameLabel.Size =
            new Size(520, 45);

        accountNameLabel.TabIndex = 0;

        accountNameLabel.Text =
            "Budget Account";

        //
        // currentBalanceCaptionLabel
        //
        currentBalanceCaptionLabel.AutoSize =
            true;

        currentBalanceCaptionLabel.Font =
            new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold);

        currentBalanceCaptionLabel.ForeColor =
            Color.DimGray;

        currentBalanceCaptionLabel.Location =
            new Point(22, 68);

        currentBalanceCaptionLabel.Name =
            "currentBalanceCaptionLabel";

        currentBalanceCaptionLabel.Size =
            new Size(136, 20);

        currentBalanceCaptionLabel.TabIndex = 1;

        currentBalanceCaptionLabel.Text =
            "CURRENT BALANCE";

        //
        // balanceValueLabel
        //
        balanceValueLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        balanceValueLabel.AutoEllipsis =
            true;

        balanceValueLabel.Font =
            new Font(
                "Segoe UI",
                15F,
                FontStyle.Bold);

        balanceValueLabel.ForeColor =
            Color.Green;

        balanceValueLabel.Location =
            new Point(20, 88);

        balanceValueLabel.Name =
            "balanceValueLabel";

        balanceValueLabel.Size =
            new Size(520, 34);

        balanceValueLabel.TabIndex = 2;

        balanceValueLabel.Text =
            "₱0.00";

        //
        // statusCaptionLabel
        //
        statusCaptionLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        statusCaptionLabel.Font =
            new Font(
                "Segoe UI",
                8.5F,
                FontStyle.Bold);

        statusCaptionLabel.ForeColor =
            Color.DimGray;

        statusCaptionLabel.Location =
            new Point(623, 27);

        statusCaptionLabel.Name =
            "statusCaptionLabel";

        statusCaptionLabel.Size =
            new Size(198, 22);

        statusCaptionLabel.TabIndex = 3;

        statusCaptionLabel.Text =
            "STATUS";

        statusCaptionLabel.TextAlign =
            ContentAlignment.MiddleRight;

        //
        // statusValueLabel
        //
        statusValueLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        statusValueLabel.AutoEllipsis =
            true;

        statusValueLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold);

        statusValueLabel.ForeColor =
            Color.Green;

        statusValueLabel.Location =
            new Point(623, 51);

        statusValueLabel.Name =
            "statusValueLabel";

        statusValueLabel.Size =
            new Size(198, 32);

        statusValueLabel.TabIndex = 4;

        statusValueLabel.Text =
            "Open";

        statusValueLabel.TextAlign =
            ContentAlignment.MiddleRight;

        //
        // activityHeadingPanel
        //
        activityHeadingPanel.Controls.Add(
            refreshButton);

        activityHeadingPanel.Controls.Add(
            activityDescriptionLabel);

        activityHeadingPanel.Controls.Add(
            activityTitleLabel);

        activityHeadingPanel.Dock =
            DockStyle.Fill;

        activityHeadingPanel.Location =
            new Point(27, 159);

        activityHeadingPanel.Name =
            "activityHeadingPanel";

        activityHeadingPanel.Size =
            new Size(846, 66);

        activityHeadingPanel.TabIndex = 1;

        //
        // activityTitleLabel
        //
        activityTitleLabel.AutoSize =
            true;

        activityTitleLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold);

        activityTitleLabel.Location =
            new Point(0, 7);

        activityTitleLabel.Name =
            "activityTitleLabel";

        activityTitleLabel.Size =
            new Size(168, 28);

        activityTitleLabel.TabIndex = 0;

        activityTitleLabel.Text =
            "Account Activity";

        //
        // activityDescriptionLabel
        //
        activityDescriptionLabel.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

        activityDescriptionLabel.AutoEllipsis =
            true;

        activityDescriptionLabel.ForeColor =
            Color.DimGray;

        activityDescriptionLabel.Location =
            new Point(1, 39);

        activityDescriptionLabel.Name =
            "activityDescriptionLabel";

        activityDescriptionLabel.Size =
            new Size(700, 23);

        activityDescriptionLabel.TabIndex = 1;

        activityDescriptionLabel.Text =
            "Review expenses and balance changes for this account.";

        //
        // refreshButton
        //
        refreshButton.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        refreshButton.Cursor =
            Cursors.Hand;

        refreshButton.Location =
            new Point(752, 14);

        refreshButton.Name =
            "refreshButton";

        refreshButton.Size =
            new Size(94, 40);

        refreshButton.TabIndex = 2;

        refreshButton.Text =
            "Refresh";

        refreshButton.UseVisualStyleBackColor =
            true;

        //
        // activityFlowLayoutPanel
        //
        activityFlowLayoutPanel.AutoScroll =
            true;

        activityFlowLayoutPanel.BackColor =
            Color.FromArgb(245, 247, 250);

        activityFlowLayoutPanel.BorderStyle =
            BorderStyle.FixedSingle;

        activityFlowLayoutPanel.Dock =
            DockStyle.Fill;

        activityFlowLayoutPanel.FlowDirection =
            FlowDirection.TopDown;

        activityFlowLayoutPanel.Location =
            new Point(27, 231);

        activityFlowLayoutPanel.Name =
            "activityFlowLayoutPanel";

        activityFlowLayoutPanel.Padding =
            new Padding(10);

        activityFlowLayoutPanel.Size =
            new Size(846, 394);

        activityFlowLayoutPanel.TabIndex = 2;

        activityFlowLayoutPanel.WrapContents =
            false;

        //
        // footerPanel
        //
        footerPanel.Controls.Add(
            closeButton);

        footerPanel.Controls.Add(
            statusLabel);

        footerPanel.Dock =
            DockStyle.Fill;

        footerPanel.Location =
            new Point(27, 631);

        footerPanel.Name =
            "footerPanel";

        footerPanel.Size =
            new Size(846, 62);

        footerPanel.TabIndex = 3;

        //
        // statusLabel
        //
        statusLabel.Anchor =
            AnchorStyles.Left;

        statusLabel.AutoEllipsis =
            true;

        statusLabel.ForeColor =
            Color.DimGray;

        statusLabel.Location =
            new Point(0, 18);

        statusLabel.Name =
            "statusLabel";

        statusLabel.Size =
            new Size(620, 24);

        statusLabel.TabIndex = 0;

        statusLabel.Text =
            "Loading account activity...";

        //
        // closeButton
        //
        closeButton.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Right;

        closeButton.Cursor =
            Cursors.Hand;

        closeButton.DialogResult =
            DialogResult.OK;

        closeButton.Location =
            new Point(728, 10);

        closeButton.Name =
            "closeButton";

        closeButton.Size =
            new Size(118, 40);

        closeButton.TabIndex = 1;

        closeButton.Text =
            "Close";

        closeButton.UseVisualStyleBackColor =
            true;

        //
        // BudgetAccountActivityForm
        //
        AcceptButton =
            closeButton;

        AutoScaleDimensions =
            new SizeF(8F, 20F);

        AutoScaleMode =
            AutoScaleMode.Font;

        BackColor =
            Color.FromArgb(245, 247, 250);

        CancelButton =
            closeButton;

        ClientSize =
            new Size(900, 720);

        Controls.Add(
            pageLayoutPanel);

        FormBorderStyle =
            FormBorderStyle.Sizable;

        MaximizeBox =
            true;

        MinimizeBox =
            false;

        MinimumSize =
            new Size(760, 600);

        Name =
            "BudgetAccountActivityForm";

        ShowInTaskbar =
            false;

        StartPosition =
            FormStartPosition.CenterParent;

        Text =
            "Budget Account Activity";

        pageLayoutPanel.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        activityHeadingPanel.ResumeLayout(false);
        activityHeadingPanel.PerformLayout();
        footerPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel pageLayoutPanel;

    private Panel headerPanel;
    private Label accountNameLabel;
    private Label currentBalanceCaptionLabel;
    private Label balanceValueLabel;
    private Label statusCaptionLabel;
    private Label statusValueLabel;

    private Panel activityHeadingPanel;
    private Label activityTitleLabel;
    private Label activityDescriptionLabel;
    private Button refreshButton;

    private FlowLayoutPanel activityFlowLayoutPanel;

    private Panel footerPanel;
    private Label statusLabel;
    private Button closeButton;
}
