using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucPointOfSalePreview : UserControl
    {
        private int demoItemCount = 4;
        private readonly int defaultCartTop;
        private string firstProductCode = "DRK-101";

        public ucPointOfSalePreview()
        {
            InitializeComponent();
            defaultCartTop = cartItems.Top;

            // The register-ready screen uses a fixed catalog for both roles.
            var products = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.FromArgb(224, 221, 214),
                Margin = Padding.Empty
            };
            products.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int row = 0; row < products.RowCount; row++)
                products.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / products.RowCount));

            AddSampleRow(products, 0, "Iced Coffee", "Drinks", "DRK-101", "₱4.50", "36", Properties.Resources.PosCupIcon, true);
            AddSampleRow(products, 1, "Sea Salt Chips", "Snacks", "SNK-204", "₱6.75", "24", Properties.Resources.PosBagIcon, false);
            AddSampleRow(products, 2, "Butter Croissant", "Bakery", "BKY-301", "₱3.25", "12", Properties.Resources.PosBreadIcon, true);
            AddSampleRow(products, 3, "Fresh Milk", "Essentials", "ESS-412", "₱3.80", "18", Properties.Resources.PosMilkIcon, false);
            AddSampleRow(products, 4, "Sparkling Water", "Drinks", "DRK-115", "₱2.40", "30", Properties.Resources.PosCupIcon, true);
            AddSampleRow(products, 5, "Oat Cookies", "Snacks", "SNK-426", "₱4.20", "5 left", Properties.Resources.PosBagIcon, false);

            results.Controls.Add(products);
            products.BringToFront();

            search.Paint += PaintCardBorder;
            results.Paint += PaintCardBorder;
            sale.Paint += PaintCardBorder;
            refund.Click += OpenRefundReview;
            takePayment.Click += OpenPaymentPreview;
            voidSale.Click += OpenVoidSale;
            cartItem1Remove.Click += (sender, e) => VoidPreviewProduct(cartItem1, cartItem1Name,
                firstProductCode, cartItem1QuantityValue, cartItem1Unit, cartItem1Total);
            cartItem2Remove.Click += (sender, e) => VoidPreviewProduct(cartItem2, cartItem2Name,
                "SNK-204", cartItem2QuantityValue, cartItem2Unit, cartItem2Total);
            cartItem3Remove.Click += (sender, e) => VoidPreviewProduct(cartItem3, cartItem3Name,
                "BKY-301", cartItem3QuantityValue, cartItem3Unit, cartItem3Total);
        }

        private void OpenPaymentPreview(object sender, System.EventArgs e)
        {
            if (demoItemCount == 0)
                return;

            var owner = FindForm();
            var workArea = Screen.FromControl(this).WorkingArea;
            using (var dialog = new Form
            {
                Text = "Take payment",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(716, workArea.Height - 24))
            })
            {
                var payment = new PosPaymentPanel(ParsePreviewAmount(subtotalAmount.Text), demoItemCount)
                {
                    Dock = DockStyle.Fill
                };
                dialog.Controls.Add(payment);
                payment.BackRequested += (source, args) => dialog.Close();
                payment.ReceiptRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCornerRadius(dialog, 16);
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK)
                    return;
            }

            using (var dialog = new Form
            {
                Text = "Sale complete",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(821, workArea.Height - 24))
            })
            {
                var receipt = new PosReceiptPanel(previewOnly: true) { Dock = DockStyle.Fill };
                dialog.Controls.Add(receipt);
                receipt.NextSaleRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCornerRadius(dialog, 16);
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) == DialogResult.OK)
                {
                    demoItemCount = 0;
                    voidNotice.Hide();
                    ShowEmptySale();
                }
            }
        }

        private void OpenRefundReview(object sender, System.EventArgs e)
        {
            var owner = FindForm();
            using (var review = new Forms.AdminForms.PosRefundPreviewDialog())
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, review) != DialogResult.OK)
                    return;
            }

            using (var complete = new Forms.AdminForms.PosRefundCompleteDialog())
                Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, complete);
        }

        private void OpenVoidSale(object sender, System.EventArgs e)
        {
            if (demoItemCount == 0)
                return;

            using (var dialog = new Forms.AdminForms.PosVoidDialog(previewOnly: true, previewItemCount: demoItemCount))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.Yes)
                    return;
            }

            demoItemCount = 0;
            ShowVoidNotice("Sale #0148 voided", "No payment was taken.");
            ShowEmptySale();
        }

        private void ShowEmptySale()
        {
            cartItems.Hide();
            cartSummary.Hide();
            voidItemCount.Show();
            voidItemCount.Text = "0 items";
            voidEmptyState.Show();
        }

        private void ShowVoidNotice(string title, string description)
        {
            voidNoticeTitle.Text = title;
            voidNoticeDescription.Text = description;
            voidNotice.Show();
        }

        private void MoveCartTop(int top)
        {
            // Reserve space for the notice while keeping the summary in place.
            cartItems.SetBounds(cartItems.Left, top, cartItems.Width, cartItems.Bottom - top);
        }

        private void VoidPreviewProduct(Panel row, Label name, string code, Label quantity, Label unit, Label lineTotal)
        {
            string unitPrice = unit.Text.Replace(" each", string.Empty);
            using (var dialog = new Forms.AdminForms.PosVoidDialog(name.Text, code, quantity.Text, unitPrice, lineTotal.Text))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.Yes)
                    return;
            }

            demoItemCount -= int.Parse(quantity.Text, System.Globalization.CultureInfo.InvariantCulture);
            row.Hide();
            ShowVoidNotice("Product voided", $"{name.Text} was removed from sale #0148.");
            if (demoItemCount == 0)
            {
                ShowEmptySale();
                return;
            }

            MoveCartTop(voidEmptyState.Top);
            int nextTop = 0;
            foreach (var remaining in new[] { cartItem1, cartItem2, cartItem3 })
            {
                if (!remaining.Visible)
                    continue;

                remaining.Top = nextTop;
                nextTop += remaining.Height;
            }
            cartEndDivider.Top = nextTop;

            voidItemCount.Text = demoItemCount == 1 ? "1 item" : $"{demoItemCount} items";
            voidItemCount.Show();
            voidItemCount.BringToFront();
            decimal remainingSubtotal = ParsePreviewAmount(subtotalAmount.Text) - ParsePreviewAmount(lineTotal.Text);
            UpdatePreviewTotals(remainingSubtotal);
        }

        private static decimal ParsePreviewAmount(string price) =>
            decimal.Parse(price, System.Globalization.NumberStyles.Currency, Peso.Culture);

        private void UpdatePreviewTotals(decimal subtotal)
        {
            decimal tax = System.Math.Round(subtotal * 0.08m, 2, System.MidpointRounding.AwayFromZero);
            subtotalAmount.Text = subtotal.ToString("C2", Peso.Culture);
            taxAmount.Text = tax.ToString("C2", Peso.Culture);
            totalAmount.Text = (subtotal + tax).ToString("C2", Peso.Culture);
        }

        private void StartPreviewSale(string name, string code, string price)
        {
            if (demoItemCount != 0)
                return;

            // Reuse the first cart row to demonstrate starting a sale with the selected product.
            demoItemCount = 1;
            firstProductCode = code;
            cartItem1.Top = 0;
            cartItem1.Show();
            cartItem1Name.Text = name;
            cartItem1Unit.Text = price + " each";
            cartItem1Total.Text = price;
            cartItem1QuantityValue.Text = "1";
            cartItem1QuantityMinus.AccessibleName = "Decrease " + name;
            cartItem1QuantityPlus.AccessibleName = "Increase " + name;
            cartItem1Remove.AccessibleName = "Remove " + name;
            cartItem2.Hide();
            cartItem3.Hide();
            cartEndDivider.Top = cartItem1.Bottom;

            UpdatePreviewTotals(ParsePreviewAmount(price));

            voidItemCount.Hide();
            voidNotice.Hide();
            voidEmptyState.Hide();
            MoveCartTop(defaultCartTop);
            cartItems.Show();
            cartSummary.Show();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F9 || demoItemCount == 0)
                return base.ProcessCmdKey(ref msg, keyData);

            OpenVoidSale(this, System.EventArgs.Empty);
            return true;
        }

        private void AddSampleRow(TableLayoutPanel products, int index, string name, string category,
            string code, string price, string stock, Image icon, bool yellowTile)
        {
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columnHeadings.ColumnCount,
                RowCount = 1,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, index == products.RowCount - 1 ? 0 : 1)
            };
            foreach (ColumnStyle column in columnHeadings.ColumnStyles)
                row.ColumnStyles.Add(new ColumnStyle(column.SizeType, column.Width));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var product = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var tile = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(36, 36),
                BackColor = yellowTile ? Color.FromArgb(255, 242, 204) : Color.FromArgb(247, 237, 227)
            };
            tile.Controls.Add(new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(7, 7),
                Size = new Size(22, 22)
            });
            roundedCorners.SetCornerRadius(tile, 8);

            var productName = CreateCell(name, true);
            productName.Dock = DockStyle.Top;
            productName.Height = 29;
            productName.TextAlign = ContentAlignment.BottomLeft;
            var categoryName = CreateCell(category);
            categoryName.Font = new Font("Poppins", 8.5F);
            categoryName.TextAlign = ContentAlignment.TopLeft;
            var productText = new Panel { Dock = DockStyle.Fill, Padding = new Padding(46, 3, 0, 0) };
            productText.Controls.Add(categoryName);
            productText.Controls.Add(productName);
            product.Controls.Add(productText);
            product.Controls.Add(tile);

            var stockValue = CreateCell(stock);
            if (stock.EndsWith(" left", System.StringComparison.Ordinal))
                stockValue.ForeColor = UiTheme.AccentBrown;

            var add = new Button
            {
                AccessibleName = "Add " + name,
                Text = "+",
                Size = new Size(33, 33),
                Anchor = AnchorStyles.None,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                UseVisualStyleBackColor = false,
                Font = new Font("Poppins", 15F)
            };
            add.FlatAppearance.BorderColor = Color.FromArgb(224, 221, 214);
            roundedCorners.SetCornerRadius(add, 7);
            row.Controls.Add(product, 0, 0);
            row.Controls.Add(CreateCell(code), 1, 0);
            row.Controls.Add(CreateCell(price, true), 2, 0);
            row.Controls.Add(stockValue, 3, 0);
            add.Click += (sender, e) => StartPreviewSale(name, code, price);
            row.Controls.Add(add, 4, 0);
            products.Controls.Add(row, 0, index);
        }

        private static Label CreateCell(string text, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(10, 0, 0, 0),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Poppins", 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? UiTheme.PrimaryDark : UiTheme.MutedBrown
            };
        }

        private void PaintCardBorder(object sender, PaintEventArgs e)
        {
            var card = (Control)sender;
            if (card.Width < 2 || card.Height < 2)
                return;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var outline = RoundedCorners.Outline(new RectangleF(0.5f, 0.5f, card.Width - 1, card.Height - 1),
                roundedCorners.GetCornerRadius(card)))
            using (var pen = new Pen(Color.FromArgb(224, 221, 214)))
                e.Graphics.DrawPath(pen, outline);
        }
    }
}
