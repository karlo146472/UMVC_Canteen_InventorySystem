namespace UMVC_Canteen_InventorySystem.UserControls
{
    partial class ucHistory
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            this.pageHeader = new System.Windows.Forms.Panel();
            this.breadcrumbLabel = new System.Windows.Forms.Label();
            this.pageBody = new System.Windows.Forms.Panel();
            this.historyContent = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.searchBar = new System.Windows.Forms.Panel();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.transactionTableCard = new System.Windows.Forms.Panel();
            this.dgvTransactionHistory = new System.Windows.Forms.DataGridView();
            this.colSale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.summaryCard = new System.Windows.Forms.Panel();
            this.summaryTitleLabel = new System.Windows.Forms.Label();
            this.paidBadge = new System.Windows.Forms.Label();
            this.tenderCaptionLabel = new System.Windows.Forms.Label();
            this.tenderValueLabel = new System.Windows.Forms.Label();
            this.refundCaptionLabel = new System.Windows.Forms.Label();
            this.refundValueLabel = new System.Windows.Forms.Label();
            this.summaryDivider = new System.Windows.Forms.Panel();
            this.actionCaptionLabel = new System.Windows.Forms.Label();
            this.actionValueLabel = new System.Windows.Forms.Label();
            this.authorizationCard = new System.Windows.Forms.Panel();
            this.authorizationTitleLabel = new System.Windows.Forms.Label();
            this.authorizationInfoLabel = new System.Windows.Forms.Label();
            this.reasonLabel = new System.Windows.Forms.Label();
            this.reasonComboBox = new System.Windows.Forms.ComboBox();
            this.managerPinLabel = new System.Windows.Forms.Label();
            this.managerPinTextBox = new System.Windows.Forms.TextBox();
            this.approvalNotice = new System.Windows.Forms.Panel();
            this.approvalNoticeTitle = new System.Windows.Forms.Label();
            this.approvalNoticeText = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.approveRefundButton = new System.Windows.Forms.Button();
            this.pageHeader.SuspendLayout();
            this.pageBody.SuspendLayout();
            this.historyContent.SuspendLayout();
            this.transactionTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionHistory)).BeginInit();
            this.summaryCard.SuspendLayout();
            this.authorizationCard.SuspendLayout();
            this.approvalNotice.SuspendLayout();
            this.SuspendLayout();
            // pageHeader
            this.pageHeader.BackColor = System.Drawing.Color.White;
            this.pageHeader.Controls.Add(this.breadcrumbLabel);
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(0, 0);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(1214, 72);
            this.pageHeader.TabIndex = 0;
            // breadcrumbLabel
            this.breadcrumbLabel.AutoSize = true;
            this.breadcrumbLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.breadcrumbLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90);
            this.breadcrumbLabel.Location = new System.Drawing.Point(28, 23);
            this.breadcrumbLabel.Name = "breadcrumbLabel";
            this.breadcrumbLabel.Size = new System.Drawing.Size(255, 21);
            this.breadcrumbLabel.TabIndex = 0;
            this.breadcrumbLabel.Text = "UMVC Canteen   /   Transaction History";
            // pageBody
            this.pageBody.AutoScroll = true;
            this.pageBody.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.pageBody.Controls.Add(this.historyContent);
            this.pageBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageBody.Location = new System.Drawing.Point(0, 72);
            this.pageBody.Name = "pageBody";
            this.pageBody.Size = new System.Drawing.Size(1214, 772);
            this.pageBody.TabIndex = 1;
            // historyContent
            this.historyContent.Name = "historyContent";
            this.historyContent.Size = new System.Drawing.Size(1214, 766);
            this.historyContent.MinimumSize = new System.Drawing.Size(1214, 766);
            this.historyContent.Controls.Add(this.titleLabel);
            this.historyContent.Controls.Add(this.subtitleLabel);
            this.historyContent.Controls.Add(this.searchBar);
            this.historyContent.Controls.Add(this.transactionTableCard);
            this.historyContent.Controls.Add(this.summaryCard);
            this.historyContent.Controls.Add(this.authorizationCard);
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.titleLabel.Location = new System.Drawing.Point(28, 17);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(321, 48);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Transaction History";
            // subtitleLabel
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90);
            this.subtitleLabel.Location = new System.Drawing.Point(30, 67);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(568, 21);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Look up a receipt, refund a paid sale, or void an open transaction.";
            // searchBox
            this.searchBar.BackColor = System.Drawing.Color.White;
            this.searchBar.Controls.Add(this.searchBox);
            this.searchBar.Location = new System.Drawing.Point(28, 116);
            this.searchBar.Name = "searchBar";
            this.searchBar.Size = new System.Drawing.Size(702, 51);
            this.searchBar.TabIndex = 2;
            this.searchBox.Name = "searchBox";
            this.searchBox.TabIndex = 0;
            // transactionTableCard
            this.transactionTableCard.BackColor = System.Drawing.Color.White;
            this.transactionTableCard.Controls.Add(this.dgvTransactionHistory);
            this.transactionTableCard.Location = new System.Drawing.Point(28, 176);
            this.transactionTableCard.Name = "transactionTableCard";
            this.transactionTableCard.Padding = new System.Windows.Forms.Padding(1);
            this.transactionTableCard.Size = new System.Drawing.Size(702, 469);
            this.transactionTableCard.TabIndex = 3;
            // dgvTransactionHistory
            this.dgvTransactionHistory.AllowUserToAddRows = false;
            this.dgvTransactionHistory.AllowUserToDeleteRows = false;
            this.dgvTransactionHistory.AllowUserToResizeRows = false;
            this.dgvTransactionHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactionHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransactionHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransactionHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTransactionHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTransactionHistory.ColumnHeadersHeight = 40;
            this.dgvTransactionHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colSale, this.colTime, this.colTender, this.colStatus, this.colTotal });
            this.dgvTransactionHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTransactionHistory.EnableHeadersVisualStyles = false;
            this.dgvTransactionHistory.Location = new System.Drawing.Point(1, 1);
            this.dgvTransactionHistory.MultiSelect = false;
            this.dgvTransactionHistory.Name = "dgvTransactionHistory";
            this.dgvTransactionHistory.ReadOnly = true;
            this.dgvTransactionHistory.RowHeadersVisible = false;
            this.dgvTransactionHistory.RowTemplate.Height = 63;
            this.dgvTransactionHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactionHistory.Size = new System.Drawing.Size(700, 467);
            this.dgvTransactionHistory.TabIndex = 0;
            this.dgvTransactionHistory.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 237, 230);
            this.dgvTransactionHistory.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90);
            this.dgvTransactionHistory.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvTransactionHistory.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.dgvTransactionHistory.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvTransactionHistory.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90);
            this.dgvTransactionHistory.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 242, 201);
            this.dgvTransactionHistory.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.dgvTransactionHistory.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvTransactionHistory.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.dgvTransactionHistory.GridColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.dgvTransactionHistory.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 242, 201);
            this.colSale.FillWeight = 84F; this.colSale.HeaderText = "Sale"; this.colSale.Name = "colSale"; this.colSale.ReadOnly = true;
            this.colTime.FillWeight = 100F; this.colTime.HeaderText = "Time"; this.colTime.Name = "colTime"; this.colTime.ReadOnly = true;
            this.colTender.FillWeight = 86F; this.colTender.HeaderText = "Tender"; this.colTender.Name = "colTender"; this.colTender.ReadOnly = true;
            this.colStatus.FillWeight = 96F; this.colStatus.HeaderText = "Status"; this.colStatus.Name = "colStatus"; this.colStatus.ReadOnly = true;
            this.colTotal.FillWeight = 92F; this.colTotal.HeaderText = "Total"; this.colTotal.Name = "colTotal"; this.colTotal.ReadOnly = true;
            // summaryCard
            this.summaryCard.BackColor = System.Drawing.Color.White;
            this.summaryCard.Controls.Add(this.summaryTitleLabel); this.summaryCard.Controls.Add(this.paidBadge);
            this.summaryCard.Controls.Add(this.tenderCaptionLabel); this.summaryCard.Controls.Add(this.tenderValueLabel);
            this.summaryCard.Controls.Add(this.refundCaptionLabel); this.summaryCard.Controls.Add(this.refundValueLabel);
            this.summaryCard.Controls.Add(this.summaryDivider); this.summaryCard.Controls.Add(this.actionCaptionLabel); this.summaryCard.Controls.Add(this.actionValueLabel);
            this.summaryCard.Location = new System.Drawing.Point(752, 116);
            this.summaryCard.Name = "summaryCard"; this.summaryCard.Size = new System.Drawing.Size(434, 196); this.summaryCard.TabIndex = 4;
            this.summaryTitleLabel.AutoSize = true; this.summaryTitleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold); this.summaryTitleLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.summaryTitleLabel.Location = new System.Drawing.Point(22, 17); this.summaryTitleLabel.Name = "summaryTitleLabel"; this.summaryTitleLabel.Text = "Sale #0148";
            this.paidBadge.BackColor = System.Drawing.Color.FromArgb(232, 243, 235); this.paidBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.paidBadge.ForeColor = System.Drawing.Color.FromArgb(43, 107, 80); this.paidBadge.Location = new System.Drawing.Point(360, 27); this.paidBadge.Name = "paidBadge"; this.paidBadge.Size = new System.Drawing.Size(56, 27); this.paidBadge.Text = "Paid"; this.paidBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tenderCaptionLabel.AutoSize = true; this.tenderCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 11F); this.tenderCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90); this.tenderCaptionLabel.Location = new System.Drawing.Point(24, 77); this.tenderCaptionLabel.Name = "tenderCaptionLabel"; this.tenderCaptionLabel.Text = "Tender";
            this.tenderValueLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold); this.tenderValueLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.tenderValueLabel.Location = new System.Drawing.Point(228, 77); this.tenderValueLabel.Name = "tenderValueLabel"; this.tenderValueLabel.Size = new System.Drawing.Size(177, 24); this.tenderValueLabel.Text = "Cash"; this.tenderValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.refundCaptionLabel.AutoSize = true; this.refundCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 11F); this.refundCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90); this.refundCaptionLabel.Location = new System.Drawing.Point(24, 112); this.refundCaptionLabel.Name = "refundCaptionLabel"; this.refundCaptionLabel.Text = "Amount eligible for refund";
            this.refundValueLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold); this.refundValueLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.refundValueLabel.Location = new System.Drawing.Point(258, 112); this.refundValueLabel.Name = "refundValueLabel"; this.refundValueLabel.Size = new System.Drawing.Size(147, 24); this.refundValueLabel.Text = "$20.52"; this.refundValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.summaryDivider.BackColor = System.Drawing.Color.FromArgb(230, 224, 214); this.summaryDivider.Location = new System.Drawing.Point(24, 148); this.summaryDivider.Name = "summaryDivider"; this.summaryDivider.Size = new System.Drawing.Size(381, 1);
            this.actionCaptionLabel.AutoSize = true; this.actionCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 11F); this.actionCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90); this.actionCaptionLabel.Location = new System.Drawing.Point(24, 158); this.actionCaptionLabel.Name = "actionCaptionLabel"; this.actionCaptionLabel.Text = "Action";
            this.actionValueLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold); this.actionValueLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.actionValueLabel.Location = new System.Drawing.Point(228, 158); this.actionValueLabel.Name = "actionValueLabel"; this.actionValueLabel.Size = new System.Drawing.Size(177, 24); this.actionValueLabel.Text = "Full refund"; this.actionValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // authorizationCard
            this.authorizationCard.BackColor = System.Drawing.Color.White;
            this.authorizationCard.Controls.Add(this.authorizationTitleLabel); this.authorizationCard.Controls.Add(this.authorizationInfoLabel);
            this.authorizationCard.Controls.Add(this.reasonLabel); this.authorizationCard.Controls.Add(this.reasonComboBox);
            this.authorizationCard.Controls.Add(this.managerPinLabel); this.authorizationCard.Controls.Add(this.managerPinTextBox);
            this.authorizationCard.Controls.Add(this.approvalNotice); this.authorizationCard.Controls.Add(this.cancelButton); this.authorizationCard.Controls.Add(this.approveRefundButton);
            this.authorizationCard.Location = new System.Drawing.Point(752, 332); this.authorizationCard.Name = "authorizationCard"; this.authorizationCard.Size = new System.Drawing.Size(434, 412); this.authorizationCard.TabIndex = 5;
            this.authorizationTitleLabel.AutoSize = true; this.authorizationTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); this.authorizationTitleLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.authorizationTitleLabel.Location = new System.Drawing.Point(22, 20); this.authorizationTitleLabel.Name = "authorizationTitleLabel"; this.authorizationTitleLabel.Text = "Manager authorization";
            this.authorizationInfoLabel.Font = new System.Drawing.Font("Segoe UI", 10F); this.authorizationInfoLabel.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90); this.authorizationInfoLabel.Location = new System.Drawing.Point(25, 67); this.authorizationInfoLabel.Name = "authorizationInfoLabel"; this.authorizationInfoLabel.Size = new System.Drawing.Size(382, 42); this.authorizationInfoLabel.Text = "A manager must confirm this refund before funds are returned.";
            this.reasonLabel.AutoSize = true; this.reasonLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.reasonLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.reasonLabel.Location = new System.Drawing.Point(24, 113); this.reasonLabel.Name = "reasonLabel"; this.reasonLabel.Text = "Reason";
            this.reasonComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.reasonComboBox.Font = new System.Drawing.Font("Segoe UI", 11F); this.reasonComboBox.FormattingEnabled = true; this.reasonComboBox.Location = new System.Drawing.Point(24, 140); this.reasonComboBox.Name = "reasonComboBox"; this.reasonComboBox.Size = new System.Drawing.Size(386, 28); this.reasonComboBox.TabIndex = 0;
            this.managerPinLabel.AutoSize = true; this.managerPinLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.managerPinLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.managerPinLabel.Location = new System.Drawing.Point(24, 180); this.managerPinLabel.Name = "managerPinLabel"; this.managerPinLabel.Text = "Manager PIN";
            this.managerPinTextBox.Font = new System.Drawing.Font("Segoe UI", 11F); this.managerPinTextBox.Location = new System.Drawing.Point(24, 207); this.managerPinTextBox.Name = "managerPinTextBox"; this.managerPinTextBox.Size = new System.Drawing.Size(386, 27); this.managerPinTextBox.TabIndex = 1; this.managerPinTextBox.UseSystemPasswordChar = true;
            this.approvalNotice.BackColor = System.Drawing.Color.FromArgb(255, 244, 206); this.approvalNotice.Controls.Add(this.approvalNoticeTitle); this.approvalNotice.Controls.Add(this.approvalNoticeText); this.approvalNotice.Location = new System.Drawing.Point(24, 249); this.approvalNotice.Name = "approvalNotice"; this.approvalNotice.Size = new System.Drawing.Size(386, 70); this.approvalNotice.TabIndex = 2;
            this.approvalNoticeTitle.AutoSize = true; this.approvalNoticeTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.approvalNoticeTitle.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28); this.approvalNoticeTitle.Location = new System.Drawing.Point(13, 9); this.approvalNoticeTitle.Name = "approvalNoticeTitle"; this.approvalNoticeTitle.Text = "Approval required";
            this.approvalNoticeText.Font = new System.Drawing.Font("Segoe UI", 9F); this.approvalNoticeText.ForeColor = System.Drawing.Color.FromArgb(108, 83, 50); this.approvalNoticeText.Location = new System.Drawing.Point(13, 34); this.approvalNoticeText.Name = "approvalNoticeText"; this.approvalNoticeText.Size = new System.Drawing.Size(360, 27); this.approvalNoticeText.Text = "The manager, reason, and time are recorded in the audit trail.";
            this.cancelButton.BackColor = System.Drawing.Color.White; this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34); this.cancelButton.Location = new System.Drawing.Point(24, 343); this.cancelButton.Name = "cancelButton"; this.cancelButton.Size = new System.Drawing.Size(104, 42); this.cancelButton.TabIndex = 3; this.cancelButton.Text = "Cancel"; this.cancelButton.UseVisualStyleBackColor = false;
            this.approveRefundButton.BackColor = System.Drawing.Color.FromArgb(239, 234, 225); this.approveRefundButton.Enabled = false; this.approveRefundButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.approveRefundButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.approveRefundButton.ForeColor = System.Drawing.Color.FromArgb(108, 99, 90); this.approveRefundButton.Location = new System.Drawing.Point(140, 343); this.approveRefundButton.Name = "approveRefundButton"; this.approveRefundButton.Size = new System.Drawing.Size(270, 42); this.approveRefundButton.TabIndex = 4; this.approveRefundButton.Text = "Approve refund · $20.52"; this.approveRefundButton.UseVisualStyleBackColor = false;
            // ucHistory
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Controls.Add(this.pageBody); this.Controls.Add(this.pageHeader); this.Name = "ucHistory"; this.Size = new System.Drawing.Size(1214, 844);
            this.searchBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.transactionTableCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.summaryCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.authorizationCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.historyContent.ResumeLayout(false);
            this.historyContent.PerformLayout();
            this.pageHeader.ResumeLayout(false); this.pageHeader.PerformLayout(); this.pageBody.ResumeLayout(false); this.pageBody.PerformLayout(); this.transactionTableCard.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionHistory)).EndInit(); this.summaryCard.ResumeLayout(false); this.summaryCard.PerformLayout(); this.authorizationCard.ResumeLayout(false); this.authorizationCard.PerformLayout(); this.approvalNotice.ResumeLayout(false); this.approvalNotice.PerformLayout(); this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pageHeader, pageBody, historyContent, searchBar, transactionTableCard, summaryCard, authorizationCard, summaryDivider, approvalNotice;
        private System.Windows.Forms.Label breadcrumbLabel, titleLabel, subtitleLabel, summaryTitleLabel, paidBadge, tenderCaptionLabel, tenderValueLabel, refundCaptionLabel, refundValueLabel, actionCaptionLabel, actionValueLabel, authorizationTitleLabel, authorizationInfoLabel, reasonLabel, managerPinLabel, approvalNoticeTitle, approvalNoticeText;
        private System.Windows.Forms.TextBox searchBox, managerPinTextBox;
        private System.Windows.Forms.DataGridView dgvTransactionHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSale, colTime, colTender, colStatus, colTotal;
        private System.Windows.Forms.ComboBox reasonComboBox;
        private System.Windows.Forms.Button cancelButton, approveRefundButton;
    }
}
