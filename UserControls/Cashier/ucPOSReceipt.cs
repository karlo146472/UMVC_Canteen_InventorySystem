using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucPOSReceipt : UserControl
    {
        private readonly List<ReceiptItem> items = new List<ReceiptItem>();
        private readonly PrintDocument printDocument = new PrintDocument();
        private string receiptNumber;
        private string cashierName;
        private DateTime completedAt;
        private decimal subtotal;
        private decimal tax;
        private decimal total;
        private decimal cashReceived;
        private decimal change;

        public event EventHandler StartNextSaleRequested;

        public ucPOSReceipt()
        {
            InitializeComponent();
            components.Add(printDocument);
            flpReceiptItems.SizeChanged += ReceiptItems_SizeChanged;
            btnStartNextSale.Click += (s, e) => StartNextSaleRequested?.Invoke(this, EventArgs.Empty);
            btnPrintReceipt.Click += PrintReceipt_Click;
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public void SetReceipt(string receiptNumber, string cashierName, DateTime completedAt,
            decimal subtotal, decimal tax, decimal total, decimal cashReceived, decimal change,
            IEnumerable<ReceiptItem> receiptItems)
        {
            this.receiptNumber = receiptNumber;
            this.cashierName = cashierName;
            this.completedAt = completedAt;
            this.subtotal = subtotal;
            this.tax = tax;
            this.total = total;
            this.cashReceived = cashReceived;
            this.change = change;
            items.Clear();
            items.AddRange(receiptItems);

            string number = receiptNumber.Replace("Sale #", "").Trim();
            lblReceiptNumber.Text = number;
            lblReceiptDate.Text = completedAt.ToString("dd MMM yyyy  ·  h:mm tt", CultureInfo.GetCultureInfo("en-US"));
            lblCashier.Text = cashierName;
            lblSaleMethodTime.Text = receiptNumber + "  ·  Cash  ·  " + completedAt.ToString("h:mm tt", CultureInfo.GetCultureInfo("en-US"));
            lblPaidValue.Text = Money(total);
            lblCashValue.Text = Money(cashReceived);
            lblChangeValue.Text = Money(change);
            lblReceiptSubtotal.Text = Money(subtotal);
            lblReceiptTax.Text = Money(tax);
            lblReceiptTotal.Text = Money(total);
            lblReceiptCash.Text = Money(cashReceived);
            lblReceiptChange.Text = Money(change);
            BuildReceiptItems();
        }

        private void ReceiptItems_SizeChanged(object sender, EventArgs e)
        {
            int width = Math.Max(200, flpReceiptItems.ClientSize.Width - 22);
            foreach (Control row in flpReceiptItems.Controls)
                row.Width = width;
        }

        private void BuildReceiptItems()
        {
            flpReceiptItems.SuspendLayout();
            flpReceiptItems.Controls.Clear();
            foreach (ReceiptItem item in items)
            {
                var row = new TableLayoutPanel
                {
                    Width = Math.Max(200, flpReceiptItems.ClientSize.Width - 22),
                    Height = 34,
                    ColumnCount = 2,
                    RowCount = 1,
                    Margin = new Padding(0, 0, 0, 3),
                    BackColor = Color.White
                };
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
                row.Controls.Add(new Label
                {
                    Text = item.Quantity + " × " + item.Name,
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 9.5F),
                    ForeColor = Color.FromArgb(41, 37, 34),
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                }, 0, 0);
                row.Controls.Add(new Label
                {
                    Text = Money(item.Quantity * item.UnitPrice),
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 9.5F),
                    ForeColor = Color.FromArgb(41, 37, 34),
                    TextAlign = ContentAlignment.MiddleRight
                }, 1, 0);
                flpReceiptItems.Controls.Add(row);
            }
            flpReceiptItems.ResumeLayout(true);
        }

        private async void PrintReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                if (await PrintReview.PrintAsync(btnPrintReceipt, printDocument))
                    lblPrinterStatus.Text = "●   Receipt sent to printer";
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Could not print receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            using (var titleFont = new Font("Arial", 15F, FontStyle.Bold))
            using (var bodyFont = new Font("Consolas", 9.5F))
            using (var boldFont = new Font("Consolas", 9.5F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString("UMVC Canteen", titleFont, brush, x, y); y += 30;
                e.Graphics.DrawString("SALES RECEIPT", bodyFont, brush, x, y); y += 24;
                e.Graphics.DrawString("Receipt: " + receiptNumber.Replace("Sale #", "").Trim(), bodyFont, brush, x, y); y += 18;
                e.Graphics.DrawString("Date: " + completedAt.ToString("dd MMM yyyy h:mm tt", CultureInfo.GetCultureInfo("en-US")), bodyFont, brush, x, y); y += 18;
                e.Graphics.DrawString("Register: 01    Cashier: " + cashierName, bodyFont, brush, x, y); y += 26;
                foreach (ReceiptItem item in items)
                {
                    e.Graphics.DrawString(item.Quantity + " x " + item.Name, bodyFont, brush, x, y);
                    e.Graphics.DrawString(Money(item.Quantity * item.UnitPrice), bodyFont, brush, x + 260, y);
                    y += 20;
                }
                y += 10;
                e.Graphics.DrawString("Subtotal     " + Money(subtotal), bodyFont, brush, x, y); y += 20;
                e.Graphics.DrawString("Sales tax    " + Money(tax), bodyFont, brush, x, y); y += 20;
                e.Graphics.DrawString("TOTAL        " + Money(total), boldFont, brush, x, y); y += 20;
                e.Graphics.DrawString("Cash         " + Money(cashReceived), bodyFont, brush, x, y); y += 20;
                e.Graphics.DrawString("Change       " + Money(change), bodyFont, brush, x, y); y += 28;
                e.Graphics.DrawString("Thank you for your purchase!", bodyFont, brush, x, y);
            }
            e.HasMorePages = false;
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("C2", Peso.Culture);
        }

        public sealed class ReceiptItem
        {
            public ReceiptItem(string name, int quantity, decimal unitPrice)
            {
                Name = name;
                Quantity = quantity;
                UnitPrice = unitPrice;
            }

            public string Name { get; private set; }
            public int Quantity { get; private set; }
            public decimal UnitPrice { get; private set; }
        }
    }
}
