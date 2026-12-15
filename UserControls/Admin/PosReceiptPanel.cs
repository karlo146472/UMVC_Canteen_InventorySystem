using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using System.Globalization;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PosReceiptPanel : UserControl
    {
        public event EventHandler NextSaleRequested;

        public PosReceiptPanel()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
        }

        internal PosReceiptPanel(bool previewOnly) : this()
        {
            if (!previewOnly)
                return;

            SuspendLayout();
            breadcrumb.Hide();
            header.Height = 102;
            header.Controls.Add(title);
            title.Location = new Point(28, 13);
            header.Controls.Add(intro);
            intro.SetBounds(28, 57, 710, 31);
            closeReceipt.Show();
            previewHeaderRule.Show();
            roundedCorners.SetCornerRadius(closeReceipt, 8);

            columns.Top = 126;
            confirmation.Top = 0;
            print.Top = 264;
            print.FlatAppearance.BorderSize = 1;
            print.BackColor = Color.White;
            print.Font = new Font("Poppins", 10F, FontStyle.Bold);
            next.Top = 263;
            next.FlatAppearance.BorderSize = 0;
            next.BackColor = UiTheme.PrimaryYellow;
            next.Font = new Font("Poppins", 10F, FontStyle.Bold);
            previewTotal.Font = new Font("Consolas", 10F, FontStyle.Bold);
            printerDot.Top = printerStatus.Top = 325;
            AutoScrollMinSize = new Size(850, 821);

            foreach (Control control in new Control[] { previewSaleMeta, previewPaid, previewReceived,
                previewChange, printerDot, printerStatus, previewReceiptDate, previewReceiptId, previewRegisterId,
                previewCashier, previewCoffee, previewCoffeeTotal, previewChips, previewChipsTotal, previewCroissant,
                previewCroissantTotal, previewSubtotal, previewTax, previewTotal, previewCash, previewChangeLine })
            {
                control.Show();
            }

            foreach (Control control in new Control[] { title, intro, success, paid, received, change, print, next, previewTitle, store, receiptTitle })
            {
                var font = control.Font;
                control.Font = new Font("Poppins", font.SizeInPoints, font.Style);
            }
            ResumeLayout();
        }

        public PosReceiptPanel(PosSaleReceipt receipt) : this()
        {
            if (receipt == null) throw new ArgumentNullException(nameof(receipt));
            print.Click += async (sender, args) =>
            {
                try
                {
                    await ReceiptPrinter.PrintReceiptAsync(print, receipt);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(this, exception.Message, "Could not print receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            breadcrumb.Hide();
            closeReceipt.Show();
            receiptId.Text = "Receipt";
            registerId.Text = "Register";
            cashier.Text = "Cashier";
            previewReceiptId.Text = receipt.ReceiptNumber;
            previewRegisterId.Text = "01";
            previewCashier.Text = receipt.CashierName;
            previewReceiptId.Show();
            previewRegisterId.Show();
            previewCashier.Show();
            receiptTitle.Text = "SALES RECEIPT  ·  " + receipt.PaidAt.ToString("dd MMM yyyy  ·  h:mm tt", CultureInfo.GetCultureInfo("en-US"));
            previewSaleMeta.Text = receipt.ReceiptNumber + " · " + receipt.PaymentMethod;
            previewSaleMeta.Show();
            paid.Text = "Total paid";
            received.Text = receipt.PaymentMethod == "Cash" ? "Cash received" : "Card payment";
            change.Text = "Change to give";
            sub.Text = "Subtotal";
            tax.Text = "Sales tax";
            total.Text = "TOTAL";
            cash.Text = receipt.PaymentMethod == "Cash" ? "Cash received" : "Card payment";
            changeLine.Text = "Change";

            AddValue(confirmation, "paidAmount", receipt.Total.ToString("C2", Peso.Culture), 330, 104, 268, 32, 11F, FontStyle.Bold, Color.FromArgb(41, 37, 34));
            AddValue(confirmation, "receivedAmount", receipt.AmountTendered.ToString("C2", Peso.Culture), 330, 139, 268, 32, 11F, FontStyle.Bold, Color.FromArgb(41, 37, 34));
            AddValue(confirmation, "changeAmount", receipt.Change.ToString("C2", Peso.Culture), 330, 181, 268, 32, 15F, FontStyle.Bold, Color.FromArgb(36, 101, 72));
            int extraHeight = Math.Max(0, receipt.Items.Count - 3) * 33;
            foreach (Control control in new Control[] { paperRule2, sub, tax, total, cash, changeLine, paperRule3, thanks })
                control.Top += extraHeight;
            paper.Height += extraHeight;
            paper.Parent.Height += extraHeight;
            columns.Height += extraHeight;
            AutoScrollMinSize = new Size(850, columns.Bottom + 24);

            AddValue(paper, "subtotalAmount", receipt.Subtotal.ToString("C2", Peso.Culture), paper.ClientSize.Width - 169, 409 + extraHeight, 142, 28, 9.5F, FontStyle.Regular, Color.FromArgb(41, 37, 34));
            AddValue(paper, "taxAmount", receipt.Tax.ToString("C2", Peso.Culture), paper.ClientSize.Width - 169, 442 + extraHeight, 142, 28, 9.5F, FontStyle.Regular, Color.FromArgb(41, 37, 34));
            AddValue(paper, "totalAmount", receipt.Total.ToString("C2", Peso.Culture), paper.ClientSize.Width - 169, 475 + extraHeight, 142, 28, 9.5F, FontStyle.Bold, Color.FromArgb(41, 37, 34));
            AddValue(paper, "cashAmount", receipt.AmountTendered.ToString("C2", Peso.Culture), paper.ClientSize.Width - 169, 508 + extraHeight, 142, 28, 9.5F, FontStyle.Regular, Color.FromArgb(41, 37, 34));
            AddValue(paper, "changeAmount", receipt.Change.ToString("C2", Peso.Culture), paper.ClientSize.Width - 169, 541 + extraHeight, 142, 28, 9.5F, FontStyle.Regular, Color.FromArgb(41, 37, 34));

            int y = 293;
            int priceLeft = paper.ClientSize.Width - 169;
            foreach (PosCartLine item in receipt.Items)
            {
                var itemName = new TextBox
                {
                    Text = ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName,
                    AccessibleName = "Receipt item",
                    Location = new Point(27, y + 4),
                    Size = new Size(Math.Max(1, priceLeft - 39), 26),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Consolas", 9.5F),
                    ForeColor = UiTheme.PrimaryDark, BackColor = Color.White,
                    ReadOnly = true, BorderStyle = BorderStyle.None
                };
                paper.Controls.Add(itemName);
                AddValue(paper, "lineAmount", item.LineTotal.ToString("C2", Peso.Culture),
                    priceLeft, y, 142, 28, 9.5F, FontStyle.Regular, UiTheme.PrimaryDark);
                y += 33;
            }
        }

        private void ClosePreviewClick(object sender, EventArgs e) => FindForm()?.Close();

        private void NextClick(object sender, EventArgs e) => NextSaleRequested?.Invoke(this, e);

        private static void AddValue(Control parent, string name, string value, int x, int y, int width, int height,
            float fontSize, FontStyle style, Color color)
        {
            parent.Controls.Add(new Label
            {
                Name = name,
                Text = value,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", fontSize, style),
                ForeColor = color,
                BackColor = Color.Transparent
            });
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCardBorder(confirmation, 16);
            roundedCorners.SetCornerRadius(successTile, 10);
            roundedCorners.SetCornerRadius(print, 9);
            roundedCorners.SetCornerRadius(next, 9);
            roundedCorners.SetCardBorder(paper, 16);
        }
    }
}
