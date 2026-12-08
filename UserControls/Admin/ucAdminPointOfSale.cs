using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminPointOfSale : UserControl
    {
        private const int SetCueBanner = 0x1501;
        private const decimal TaxRate = 0.08m;
        private readonly bool cashierMode;
        private readonly List<PosCartLine> cart = new List<PosCartLine>();
        private readonly List<Product> catalogItems = new List<Product>();
        private readonly FlowLayoutPanel productRows = new FlowLayoutPanel();
        private readonly FlowLayoutPanel cartRows = new FlowLayoutPanel();
        private string categoryFilter = "All";
        private UserControl activeStep;
        private int saleSequence = 148;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        public ucAdminPointOfSale() : this(false) { }

        public ucAdminPointOfSale(bool cashierMode)
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            this.cashierMode = cashierMode;
            bool designTime = LicenseManager.UsageMode == LicenseUsageMode.Designtime || (Site != null && Site.DesignMode);

            productRows.Dock = DockStyle.Fill; productRows.AutoScroll = true; productRows.WrapContents = false;
            productRows.FlowDirection = FlowDirection.TopDown; productRows.BackColor = Color.White; productRows.Padding = new Padding(0, 0, 0, 3);
            productRows.SizeChanged += (s, e) => RenderProducts();
            productRows.Location = new Point(0, columnHeadings.Bottom); productRows.Height = results.Height - columnHeadings.Height;
            results.Controls.Add(productRows); productRows.BringToFront();

            cartRows.Location = new Point(14, 108); cartRows.Size = new Size(Math.Max(300, sale.Width - 28), 445);
            cartRows.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartRows.AutoScroll = true; cartRows.WrapContents = false; cartRows.FlowDirection = FlowDirection.TopDown; cartRows.BackColor = Color.White;
            sale.Controls.Add(cartRows); cartRows.BringToFront();
            // Keep the summary and action buttons above the scrolling cart.
            foreach (Control control in new Control[] { saleHeading, openBadge, saleDivider, subtotal, salesTax, totalDivider, totalDue, btnPayment, btnVoid, voidKey }) control.BringToFront();

            btnPayment.Click += OpenPayment; btnVoid.Click += OpenVoidDialog;
            searchInput.HandleCreated += SearchInput_HandleCreated;
            searchInput.TextChanged += (s, e) => RenderProducts();
            btnAll.Click += (s, e) => SelectCategory("All", btnAll);
            btnDrinks.Click += (s, e) => SelectCategory("Drinks", btnDrinks);
            btnSnacks.Click += (s, e) => SelectCategory("Snacks", btnSnacks);
            btnBakery.Click += (s, e) => SelectCategory("Bakery", btnBakery);
            btnEssentials.Click += (s, e) => SelectCategory("Essentials", btnEssentials);
            if (!designTime)
            {
                LoadCatalog();
                UpdateCart();
            }
        }

        private void LoadCatalog()
        {
            catalogItems.Clear();
            catalogItems.AddRange(new[]
            {
                new Product { ProductID = 1, CategoryID = 1, CategoryName = "Beverages", ProductCode = "DRK-101", ProductName = "Iced Coffee", SellingPrice = 4.50m, CostPrice = 2.10m, StockQuantity = 36, IsActive = true },
                new Product { ProductID = 2, CategoryID = 2, CategoryName = "Snacks", ProductCode = "SNK-204", ProductName = "Sea Salt Chips", SellingPrice = 6.75m, CostPrice = 3.20m, StockQuantity = 24, IsActive = true },
                new Product { ProductID = 3, CategoryID = 3, CategoryName = "Bakery", ProductCode = "BKY-301", ProductName = "Butter Croissant", SellingPrice = 3.25m, CostPrice = 1.40m, StockQuantity = 12, IsActive = true },
                new Product { ProductID = 4, CategoryID = 4, CategoryName = "Essentials", ProductCode = "ESS-412", ProductName = "Fresh Milk", SellingPrice = 3.80m, CostPrice = 2.05m, StockQuantity = 18, IsActive = true },
                new Product { ProductID = 5, CategoryID = 1, CategoryName = "Beverages", ProductCode = "DRK-115", ProductName = "Sparkling Water", SellingPrice = 2.40m, CostPrice = 0.90m, StockQuantity = 30, IsActive = true },
                new Product { ProductID = 6, CategoryID = 2, CategoryName = "Snacks", ProductCode = "SNK-426", ProductName = "Oat Cookies", SellingPrice = 4.20m, CostPrice = 2.10m, StockQuantity = 5, CriticalStockLevel = 5, IsActive = true }
            });
            RenderProducts();
        }

        private void RenderProducts()
        {
            if (productRows.IsDisposed) return;
            productRows.SuspendLayout(); productRows.Controls.Clear();
            int width = Math.Max(520, productRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            string query = (searchInput.Text ?? string.Empty).Trim();
            IEnumerable<Product> filtered = catalogItems.Where(p =>
                (categoryFilter == "All" || CategoryMatches(p.CategoryName, categoryFilter)) &&
                (query.Length == 0 || (p.ProductName ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 (p.ProductCode ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 (p.Barcode ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0));
            foreach (Product product in filtered) productRows.Controls.Add(CreateProductRow(product, width));
            if (productRows.Controls.Count == 0)
                productRows.Controls.Add(new Label { Text = "No products match this search.", Width = width, Height = 58, Padding = new Padding(18), ForeColor = Color.FromArgb(109, 100, 91), Font = new Font("Segoe UI", 10F) });
            productRows.ResumeLayout();
        }

        private Control CreateProductRow(Product product, int width)
        {
            var row = new TableLayoutPanel { Width = width, Height = 76, ColumnCount = 5, RowCount = 1, BackColor = Color.White, Margin = new Padding(0), Padding = new Padding(0) };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39)); row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13)); row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            var name = new Label { Text = product.ProductName + Environment.NewLine + (product.CategoryName ?? ""), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 4, 0), Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(41, 37, 34), AutoEllipsis = true };
            var code = Cell(product.ProductCode); var price = Cell(product.SellingPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US"))); price.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            var stock = Cell(product.StockQuantity.ToString(CultureInfo.InvariantCulture));
            var add = new Button { Text = product.StockQuantity > 0 ? "+" : "—", Width = 38, Height = 38, Anchor = AnchorStyles.None, FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 16F), Enabled = product.StockQuantity > 0, Cursor = Cursors.Hand };
            add.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214); add.Click += (s, e) => AddToCart(product);
            row.Controls.Add(name, 0, 0); row.Controls.Add(code, 1, 0); row.Controls.Add(price, 2, 0); row.Controls.Add(stock, 3, 0); row.Controls.Add(add, 4, 0);
            row.Paint += (s, e) => { using (var pen = new Pen(Color.FromArgb(230, 224, 214))) e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1); };
            return row;
        }

        private static Label Cell(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(109, 100, 91), AutoEllipsis = true };

        private static bool CategoryMatches(string name, string filter)
        {
            if (string.Equals(name, filter, StringComparison.OrdinalIgnoreCase)) return true;
            return filter == "Drinks" && string.Equals(name, "Beverages", StringComparison.OrdinalIgnoreCase);
        }

        private void SelectCategory(string category, Button selected)
        {
            categoryFilter = category;
            foreach (Button button in new[] { btnAll, btnDrinks, btnSnacks, btnBakery, btnEssentials })
            {
                bool active = button == selected; button.BackColor = active ? Color.FromArgb(41, 37, 34) : Color.White;
                button.ForeColor = active ? Color.White : Color.FromArgb(41, 37, 34);
            }
            RenderProducts();
        }

        private void AddToCart(Product product)
        {
            PosCartLine line = cart.FirstOrDefault(i => i.Product.ProductID == product.ProductID);
            int qty = line == null ? 0 : line.Quantity;
            if (qty >= product.StockQuantity) { MessageBox.Show("The cart quantity cannot exceed stock on hand.", "Stock limit", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (line == null) cart.Add(new PosCartLine { Product = product, Quantity = 1 }); else line.Quantity++;
            UpdateCart();
        }

        private void UpdateCart()
        {
            cartRows.SuspendLayout(); cartRows.Controls.Clear();
            int width = Math.Max(260, cartRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            foreach (PosCartLine item in cart.ToList())
            {
                var row = new Panel { Width = width, Height = 82, BackColor = Color.White, Margin = new Padding(0) };
                var title = new Label { Text = item.Product.ProductName, Location = new Point(5, 5), Size = new Size(Math.Max(120, width - 115), 28), Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoEllipsis = true };
                var unit = new Label { Text = item.Product.SellingPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US")) + " each", Location = new Point(5, 38), Size = new Size(width / 2, 27), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(109, 100, 91) };
                var amount = new Label { Text = item.LineTotal.ToString("C2", CultureInfo.GetCultureInfo("en-US")), Location = new Point(width - 95, 5), Size = new Size(88, 28), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
                var less = CartButton("−", width - 120); less.Click += (s, e) => ChangeQuantity(item, -1);
                var count = new Label { Text = item.Quantity.ToString(), Location = new Point(width - 83, 39), Size = new Size(34, 28), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
                var more = CartButton("+", width - 47); more.Click += (s, e) => ChangeQuantity(item, 1);
                row.Controls.Add(title); row.Controls.Add(unit); row.Controls.Add(amount); row.Controls.Add(less); row.Controls.Add(count); row.Controls.Add(more);
                row.Paint += (s, e) => { using (var pen = new Pen(Color.FromArgb(230, 224, 214))) e.Graphics.DrawLine(pen, 4, row.Height - 1, row.Width - 4, row.Height - 1); };
                cartRows.Controls.Add(row);
            }
            cartRows.ResumeLayout();
            decimal sub = cart.Sum(i => i.LineTotal); decimal tax = Math.Round(sub * TaxRate, 2, MidpointRounding.AwayFromZero); decimal total = sub + tax;
            subtotal.Text = "Subtotal     " + sub.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            salesTax.Text = "Sales tax (8%)     " + tax.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            totalDue.Text = "Total due     " + total.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            btnPayment.Enabled = cart.Count > 0;
            btnVoid.Enabled = cart.Count > 0;
            btnPayment.Text = cart.Count == 0 ? "  Add products to start" : "  Confirm payment  ·  " + total.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            openBadge.Text = cart.Count == 0 ? "OPEN" : cart.Sum(i => i.Quantity) + " items";
        }

        private Button CartButton(string text, int x)
        {
            var button = new Button { Text = text, Location = new Point(x, 38), Size = new Size(34, 30), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 12F), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214); return button;
        }

        private void ChangeQuantity(PosCartLine item, int delta)
        {
            if (delta > 0 && item.Quantity >= item.Product.StockQuantity) return;
            item.Quantity += delta; if (item.Quantity <= 0) cart.Remove(item); UpdateCart();
        }

        private void OpenPayment(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;
            var payment = new PosPaymentPanel(!cashierMode, cart.Select(i => new PosCartLine { Product = i.Product, Quantity = i.Quantity }).ToList(),
                cashierMode ? "Cashier" : "Admin", cart.Sum(i => i.LineTotal));
            payment.BackRequested += ReturnToRegister; payment.ReceiptRequested += OpenReceipt; ShowStep(payment);
        }

        private void OpenReceipt(object sender, EventArgs e)
        {
            var payment = sender as PosPaymentPanel;
            if (payment == null || payment.CompletedReceipt == null) return;
            var receipt = new PosReceiptPanel(payment.CompletedReceipt);
            receipt.NextSaleRequested += (s, args) => { cart.Clear(); saleSequence++; UpdateCart(); LoadCatalog(); ReturnToRegister(s, args); };
            ShowStep(receipt);
        }

        private void ReturnToRegister(object sender, EventArgs e) => ShowStep(null);

        private void ShowStep(UserControl next)
        {
            SuspendLayout(); activeStep?.Dispose(); activeStep = next;
            header.Visible = workspace.Visible = next == null; AutoScrollPosition = Point.Empty;
            if (next != null) { next.Dock = DockStyle.Fill; Controls.Add(next); next.BringToFront(); }
            ResumeLayout(true); if (next == null) searchInput.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (activeStep == null && keyData == Keys.F9 && cart.Count > 0) { OpenVoidDialog(this, EventArgs.Empty); return true; }
            if (activeStep == null && keyData == Keys.F2) { searchInput.Focus(); searchInput.SelectAll(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenVoidDialog(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;
            var owner = FindForm(); if (owner == null) return;
            DialogResult result;
            string reason;
            int itemCount = cart.Sum(item => item.Quantity);
            using (var shade = new Form()) using (var dialog = new Forms.AdminForms.PosVoidDialog("Sale #" + saleSequence.ToString("0000"), itemCount))
            {
                shade.FormBorderStyle = FormBorderStyle.None; shade.ShowInTaskbar = false; shade.StartPosition = FormStartPosition.Manual;
                shade.Bounds = owner.RectangleToScreen(owner.ClientRectangle); shade.BackColor = Color.Black; shade.Opacity = 0.40; shade.Show(owner);
                result = dialog.ShowDialog(shade);
                reason = dialog.SelectedReason;
            }
            owner.Activate(); btnVoid.Focus();
            if (result != DialogResult.Yes) return;

            cart.Clear();
            saleSequence++;
            UpdateCart();
            MessageBox.Show("Sale voided with manager approval. The cart was cleared.\nReason: " + reason,
                "Sale voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SearchInput_HandleCreated(object sender, EventArgs e) => SendMessage(searchInput.Handle, SetCueBanner, new IntPtr(1), "Search by product name or code");
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(sale, 16);
            roundedCorners.SetCornerRadius(search, 10);
            roundedCorners.SetCornerRadius(searchKey, 8);
            roundedCorners.SetCornerRadius(btnAll, 8);
            roundedCorners.SetCornerRadius(btnDrinks, 8);
            roundedCorners.SetCornerRadius(btnSnacks, 8);
            roundedCorners.SetCornerRadius(btnBakery, 8);
            roundedCorners.SetCornerRadius(btnEssentials, 8);
            roundedCorners.SetCornerRadius(results, 13);
            roundedCorners.SetCornerRadius(columnHeadings, 9);
            roundedCorners.SetCornerRadius(openBadge, 8);
            roundedCorners.SetCornerRadius(btnPayment, 9);
            roundedCorners.SetCornerRadius(btnVoid, 9);
            roundedCorners.SetCornerRadius(voidKey, 8);
        }
    }
}
