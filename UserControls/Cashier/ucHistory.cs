using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucHistory : UserControl, IPageLoading
    {
        private RoundedCorners roundedCorners;
        private bool updatingRows;
        private List<CashierTransactionRecord> transactions = new List<CashierTransactionRecord>();

        public ucHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            TransactionTableStyle.Apply(dgvTransactionHistory, transactionTableCard, TransactionTableStyle.SelectedRowColor);
            dgvTransactionHistory.RowTemplate.MinimumHeight = dgvTransactionHistory.RowTemplate.Height;
            Load += (sender, args) =>
                pageBody.AutoScrollMinSize = new Size(LogicalToDeviceUnits(1010), authorizationCard.Bottom + LogicalToDeviceUnits(28));

            roundedCorners = new RoundedCorners(components);
            roundedCorners.SetCornerRadius(transactionTableCard, 13);
            roundedCorners.SetCornerRadius(summaryCard, 13);
            roundedCorners.SetCornerRadius(authorizationCard, 13);
            roundedCorners.SetCornerRadius(approvalNotice, 9);
            roundedCorners.SetCornerRadius(paidBadge, 7);
            roundedCorners.SetCornerRadius(cancelButton, 8);
            roundedCorners.SetCornerRadius(approveRefundButton, 8);
            roundedCorners.SetCornerRadius(reasonComboBox, 7);

            reasonComboBox.Items.AddRange(new object[] { "Customer return", "Incorrect item", "Duplicate charge", "Other" });
            reasonComboBox.SelectedIndex = 0;
            PosSearchStyle.Apply(searchBar, searchBox, roundedCorners, "Search by receipt or sale number");
            searchBox.TextChanged += SearchBox_TextChanged;
            dgvTransactionHistory.SelectionChanged += DgvTransactionHistory_SelectionChanged;
            reasonComboBox.SelectedIndexChanged += AuthorizationFields_Changed;
            approveRefundButton.Click += ApproveRefund_Click;
            cancelButton.Click += (sender, args) =>
            {
                reasonComboBox.SelectedIndex = 0;
            };
            if (components == null) components = new Container();
            var historyActions = new ContextMenuStrip(components);
            historyActions.Items.Add("Request manager approval", null, RequestApproval);
            dgvTransactionHistory.ContextMenuStrip = historyActions;
            dgvTransactionHistory.CellMouseDown += (sender, args) =>
            {
                if (args.Button == MouseButtons.Right && args.RowIndex >= 0)
                    dgvTransactionHistory.CurrentCell = dgvTransactionHistory.Rows[args.RowIndex].Cells[0];
            };
        }

        async Task IPageLoading.LoadPageAsync()
        {
            int userId = CanteenStore.CurrentUser.Id;
            var loaded = await Task.Run(() => ReadTransactions(userId));
            if (IsDisposed) return;
            transactions = loaded;
            RenderTransactions();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F2)
                return base.ProcessCmdKey(ref msg, keyData);

            searchBox.Focus();
            searchBox.SelectAll();
            return true;
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) => RenderTransactions();

        private void ReloadTransactions()
        {
            transactions = ReadTransactions(CanteenStore.CurrentUser.Id);
            RenderTransactions();
        }

        private static List<CashierTransactionRecord> ReadTransactions(int userId) =>
            CanteenStore.Sales(userId).Rows.Cast<DataRow>().Select(row =>
                new CashierTransactionRecord((int)row["SaleID"], (string)row["ReceiptNumber"],
                    CanteenStore.LocalDate(row["SaleDate"]).ToString("g"), Convert.ToString(row["Tender"]),
                    (string)row["Status"] == "Completed" ? "Paid" : (string)row["Status"] == "PartiallyRefunded" ? "Partially refunded" : (string)row["Status"],
                    (string)row["Status"] == "Voided" ? (decimal?)null : (decimal)row["TotalAmount"])).ToList();

        private void RenderTransactions()
        {
            if (dgvTransactionHistory.IsDisposed) return;
            string query = searchBox.Text.Trim();
            updatingRows = true;
            dgvTransactionHistory.Rows.Clear();
            foreach (CashierTransactionRecord transaction in transactions.Where(item =>
                string.IsNullOrEmpty(query) || item.Sale.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                int index = dgvTransactionHistory.Rows.Add(transaction.Sale, transaction.Time, transaction.Tender,
                    transaction.Status, transaction.Total.HasValue ? transaction.Total.Value.ToString("C2", Peso.Culture) : "—");
                DataGridViewRow row = dgvTransactionHistory.Rows[index];
                row.Tag = transaction;
                row.Cells[colSale.Index].ToolTipText = transaction.Sale;
                row.Cells[0].Style.Font = TransactionTableStyle.BoldText;
                row.Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[3].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (transaction.Status == "Paid")
                {
                    row.Cells[3].Style.BackColor = Color.FromArgb(232, 243, 235);
                    row.Cells[3].Style.ForeColor = Color.FromArgb(43, 107, 80);
                }
                else if (transaction.Status == "Refunded")
                {
                    row.Cells[3].Style.BackColor = Color.FromArgb(250, 233, 230);
                    row.Cells[3].Style.ForeColor = Color.FromArgb(149, 52, 43);
                }
                else
                {
                    row.Cells[3].Style.BackColor = Color.FromArgb(247, 245, 240);
                    row.Cells[3].Style.ForeColor = Color.FromArgb(108, 99, 90);
                }
                if (index == 0) row.Selected = true;
            }
            updatingRows = false;
            UpdateSelectedSale();
        }

        private void DgvTransactionHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (!updatingRows) UpdateSelectedSale();
        }

        private void UpdateSelectedSale()
        {
            CashierTransactionRecord selected = dgvTransactionHistory.SelectedRows.Count > 0
                ? dgvTransactionHistory.SelectedRows[0].Tag as CashierTransactionRecord : null;
            if (selected == null)
            {
                summaryTitleLabel.Text = "No sale selected";
                paidBadge.Text = "—";
                tenderValueLabel.Text = "—";
                refundValueLabel.Text = "—";
                actionValueLabel.Text = "—";
                approveRefundButton.Enabled = false;
                approveRefundButton.BackColor = Color.FromArgb(239, 234, 225);
                reasonComboBox.Enabled = false;
                return;
            }

            summaryTitleLabel.Text = "Sale " + selected.Sale;
            paidBadge.Text = selected.Status;
            paidBadge.BackColor = selected.Status == "Paid" ? Color.FromArgb(232, 243, 235) :
                selected.Status == "Refunded" ? Color.FromArgb(250, 233, 230) : Color.FromArgb(247, 245, 240);
            paidBadge.ForeColor = selected.Status == "Paid" ? Color.FromArgb(43, 107, 80) :
                selected.Status == "Refunded" ? Color.FromArgb(149, 52, 43) : Color.FromArgb(108, 99, 90);
            tenderValueLabel.Text = selected.Tender;
            refundValueLabel.Text = selected.Status == "Paid" && selected.Total.HasValue ? selected.Total.Value.ToString("C2", Peso.Culture) : "—";
            actionValueLabel.Text = selected.Status == "Paid" ? "Full refund" : selected.Status;
            approveRefundButton.Text = "Continue to approval";
            bool paid = selected.Status == "Paid";
            reasonComboBox.Enabled = paid;
            approveRefundButton.Enabled = paid && reasonComboBox.SelectedIndex >= 0;
            approveRefundButton.BackColor = approveRefundButton.Enabled ? UiTheme.PrimaryYellow : Color.FromArgb(239, 234, 225);
        }

        private void AuthorizationFields_Changed(object sender, EventArgs e) => UpdateSelectedSale();

        private void RequestApproval(object sender, EventArgs args)
        {
            if (!(dgvTransactionHistory.CurrentRow?.Tag is CashierTransactionRecord sale) || sale.Status != "Paid") return;
            using (var dialog = new Forms.RequestRefund(sale.Sale, sale.Total ?? 0m))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    MessageBox.Show(this, "The refund request is awaiting a manager.", "Refund request", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ApproveRefund_Click(object sender, EventArgs e)
        {
            CashierTransactionRecord selected = dgvTransactionHistory.SelectedRows.Count > 0
                ? dgvTransactionHistory.SelectedRows[0].Tag as CashierTransactionRecord : null;
            if (selected == null || selected.Status != "Paid" || reasonComboBox.SelectedIndex < 0) return;
            string reason = Convert.ToString(reasonComboBox.SelectedItem);
            var restock = MessageBox.Show(this, "Return all refunded items to sellable stock?", "Refund stock",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (restock == DialogResult.Cancel) return;

            using (var dialog = new ManagerPinDialog("Approve refund",
                "Full refund of " + (selected.Total ?? 0m).ToString("C2", Peso.Culture) + " for " + selected.Sale + ".",
                "Approve refund", (username, pin) => CanteenStore.RefundSale(selected.Id, reason,
                    username, pin, restock == DialogResult.Yes)))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) ReloadTransactions();
            }
        }
    }

    internal sealed class CashierTransactionRecord
    {
        public CashierTransactionRecord(int id, string sale, string time, string tender, string status, decimal? total)
        { Id = id; Sale = sale; Time = time; Tender = tender; Status = status; Total = total; }
        public int Id { get; }
        public string Sale { get; private set; }
        public string Time { get; private set; }
        public string Tender { get; private set; }
        public string Status { get; set; }
        public decimal? Total { get; private set; }
        public string RefundReason { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string ApprovedBy { get; set; }
    }

}
