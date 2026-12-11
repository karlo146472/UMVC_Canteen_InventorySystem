using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminPointOfSale : UserControl
    {
        private const int SetCueBanner = 0x1501;
        private const decimal TaxRate = 0.08m;
        private readonly bool cashierMode;
        private readonly IProductRepository productRepository;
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
            : this(cashierMode, new ProductRepository(new global::UMVC_Canteen_InventorySystem.Database())) { }

        internal ucAdminPointOfSale(bool cashierMode, IProductRepository productRepository)
        {
            this.productRepository = productRepository;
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
            searchInput.KeyDown += SearchInput_KeyDown;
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
            try
            {
                catalogItems.AddRange(productRepository.GetAll().Where(product => product.IsActive));
            }
            catch (System.Data.Common.DbException)
            {
                // The register can still be previewed while the database is unavailable.
            }

            bool usingDemoCatalog = catalogItems.Count == 0;
            if (usingDemoCatalog)
                LoadDemoCatalog();

            title.Text = usingDemoCatalog ? "Point of Sale (Demo)" : "Point of Sale";
            RenderProducts();
        }

        // Demo items are kept in memory and never written to the product repository.
        private void LoadDemoCatalog()
        {
            AddDemoProduct(1, "Iced Coffee", "Beverages", 45m, 36);
            AddDemoProduct(2, "Sea Salt Chips", "Snacks", 25m, 24);
            AddDemoProduct(3, "Butter Croissant", "Bakery", 35m, 12);
            AddDemoProduct(4, "Fresh Milk", "Essentials", 38m, 18);
            AddDemoProduct(5, "Sparkling Water", "Beverages", 24m, 30);
            AddDemoProduct(6, "Oat Cookies", "Snacks", 20m, 5);
        }

        private void AddDemoProduct(int id, string name, string category, decimal price, int quantity)
        {
            catalogItems.Add(new Product
            {
                ProductID = -id,
                ProductCode = $"DEMO-{id:000}",
                Barcode = $"200000000{id:0000}",
                ProductName = name,
                CategoryName = category,
                SellingPrice = price,
                StockQuantity = quantity,
                IsActive = true
            });
        }

        private void SearchInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            if (activeStep != null || string.IsNullOrWhiteSpace(searchInput.Text))
                return;

            var matches = BarcodeHelper.FindMatches(catalogItems, searchInput.Text);
            if (matches.Count == 1)
            {
                searchInput.Clear();
                AddToCart(matches[0]);
                return;
            }

            string message = matches.Count == 0
                ? "No product has that barcode or product code."
                : "More than one product uses that barcode or product code. Select the product manually.";
            MessageBox.Show(this, message, "Product scan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            searchInput.SelectAll();
        }

        private void RenderProducts()
        {
            if (productRows.IsDisposed) return;
            productRows.SuspendLayout();
            while (productRows.Controls.Count > 0)
                productRows.Controls[0].Dispose();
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

        private void SearchInput_HandleCreated(object sender, EventArgs e) => SendMessage(searchInput.Handle, SetCueBanner, new IntPtr(1), "Scan a barcode or search by product name or code");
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
