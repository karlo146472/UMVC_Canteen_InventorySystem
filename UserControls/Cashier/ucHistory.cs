using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucHistory : UserControl
    {
        private RoundedCorners roundedCorners;
        private bool updatingRows;

        public ucHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            pageBody.ClientSizeChanged += ResizeHistoryContent;
            ResizeHistoryContent(pageBody, EventArgs.Empty);

            roundedCorners = new RoundedCorners(components);
            roundedCorners.SetCornerRadius(transactionTableCard, 13);
            roundedCorners.SetCornerRadius(summaryCard, 13);
            roundedCorners.SetCornerRadius(authorizationCard, 13);
            roundedCorners.SetCornerRadius(approvalNotice, 9);
            roundedCorners.SetCornerRadius(paidBadge, 7);
            roundedCorners.SetCornerRadius(cancelButton, 8);
            roundedCorners.SetCornerRadius(approveRefundButton, 8);
            roundedCorners.SetCornerRadius(reasonComboBox, 7);
            roundedCorners.SetCornerRadius(managerPinTextBox, 7);

            reasonComboBox.Items.AddRange(new object[] { "Customer return", "Incorrect item", "Duplicate charge", "Other" });
            reasonComboBox.SelectedIndex = 0;
            PosSearchStyle.Apply(searchBar, searchBox, roundedCorners, "Search by receipt or sale number");
            searchBox.TextChanged += SearchBox_TextChanged;
            dgvTransactionHistory.SelectionChanged += DgvTransactionHistory_SelectionChanged;
            reasonComboBox.SelectedIndexChanged += AuthorizationFields_Changed;
            managerPinTextBox.TextChanged += AuthorizationFields_Changed;
            approveRefundButton.Click += ApproveRefund_Click;
            cancelButton.Click += (sender, args) =>
            {
                managerPinTextBox.Clear();
                reasonComboBox.SelectedIndex = 0;
            };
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

        private void ResizeHistoryContent(object sender, EventArgs e)
        {
            historyContent.Width = Math.Max(historyContent.MinimumSize.Width, pageBody.ClientSize.Width);
        }

        private void SearchBox_TextChanged(object sender, EventArgs e) => RenderTransactions();

        private void RenderTransactions()
        {
            if (dgvTransactionHistory.IsDisposed) return;
            string query = searchBox.Text.Trim();
            updatingRows = true;
            dgvTransactionHistory.Rows.Clear();
            foreach (CashierTransactionRecord transaction in CashierTransactionStore.Records.Where(item =>
                string.IsNullOrEmpty(query) || item.Sale.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                int index = dgvTransactionHistory.Rows.Add(transaction.Sale, transaction.Time, transaction.Tender,
                    transaction.Status, transaction.Total.HasValue ? transaction.Total.Value.ToString("C2") : "—");
                DataGridViewRow row = dgvTransactionHistory.Rows[index];
                row.Tag = transaction;
                row.Cells[0].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
                reasonComboBox.Enabled = false;
                managerPinTextBox.Enabled = false;
                return;
            }

            summaryTitleLabel.Text = "Sale " + selected.Sale;
            paidBadge.Text = selected.Status;
            paidBadge.BackColor = selected.Status == "Paid" ? Color.FromArgb(232, 243, 235) :
                selected.Status == "Refunded" ? Color.FromArgb(250, 233, 230) : Color.FromArgb(247, 245, 240);
            paidBadge.ForeColor = selected.Status == "Paid" ? Color.FromArgb(43, 107, 80) :
                selected.Status == "Refunded" ? Color.FromArgb(149, 52, 43) : Color.FromArgb(108, 99, 90);
            tenderValueLabel.Text = selected.Tender;
            refundValueLabel.Text = selected.Status == "Paid" && selected.Total.HasValue ? selected.Total.Value.ToString("C2") : "—";
            actionValueLabel.Text = selected.Status == "Paid" ? "Full refund" : selected.Status;
            approveRefundButton.Text = "Approve refund · " + refundValueLabel.Text;
            bool paid = selected.Status == "Paid";
            reasonComboBox.Enabled = paid;
            managerPinTextBox.Enabled = paid;
            approveRefundButton.Enabled = paid && reasonComboBox.SelectedIndex >= 0 && managerPinTextBox.Text.Trim().Length >= 4;
        }

        private void AuthorizationFields_Changed(object sender, EventArgs e) => UpdateSelectedSale();

        private void ApproveRefund_Click(object sender, EventArgs e)
        {
            CashierTransactionRecord selected = dgvTransactionHistory.SelectedRows.Count > 0
                ? dgvTransactionHistory.SelectedRows[0].Tag as CashierTransactionRecord : null;
            if (selected == null || selected.Status != "Paid") return;
            if (managerPinTextBox.Text.Trim().Length < 4 || reasonComboBox.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Select a reason and enter a manager PIN with at least four characters.",
                    "Manager authorization", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this, "Approve a full refund of " + (selected.Total ?? 0m).ToString("C2") +
                " for sale " + selected.Sale + "?", "Confirm refund", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            selected.Status = "Refunded";
            selected.RefundReason = Convert.ToString(reasonComboBox.SelectedItem);
            selected.RefundedAt = DateTime.Now;
            selected.ApprovedBy = "Manager";
            managerPinTextBox.Clear();
            RenderTransactions();
        }
    }

    internal sealed class CashierTransactionRecord
    {
        public CashierTransactionRecord(string sale, string time, string tender, string status, decimal? total)
        { Sale = sale; Time = time; Tender = tender; Status = status; Total = total; }
        public string Sale { get; private set; }
        public string Time { get; private set; }
        public string Tender { get; private set; }
        public string Status { get; set; }
        public decimal? Total { get; private set; }
        public string RefundReason { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string ApprovedBy { get; set; }
    }

    internal static class CashierTransactionStore
    {
        private static readonly List<CashierTransactionRecord> transactions = new List<CashierTransactionRecord>
        {
            new CashierTransactionRecord("#0148", "2:42 PM", "Cash", "Paid", 20.52m),
            new CashierTransactionRecord("#0147", "2:36 PM", "Card", "Paid", 34.78m),
            new CashierTransactionRecord("#0146", "2:30 PM", "Cash", "Refunded", 8.10m),
            new CashierTransactionRecord("#0145", "2:18 PM", "—", "Voided", null),
            new CashierTransactionRecord("#0144", "2:01 PM", "Card", "Paid", 42.66m),
            new CashierTransactionRecord("#0143", "1:54 PM", "Cash", "Paid", 16.20m)
        };

        public static IList<CashierTransactionRecord> Records => transactions;

        public static void AddOrReplace(string sale, DateTime time, string tender, string status, decimal? total)
        {
            CashierTransactionRecord existing = transactions.FirstOrDefault(item =>
                string.Equals(item.Sale, sale, StringComparison.OrdinalIgnoreCase));
            if (existing != null) transactions.Remove(existing);
            transactions.Insert(0, new CashierTransactionRecord(sale, time.ToString("h:mm tt"), tender, status, total));
        }
    }
}
