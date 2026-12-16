using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Forms.CashierForms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucPointOfSalePreview : UserControl, IPageLoading, IMessageFilter
    {
        private const int ScanIdleTimeout = 700;
        private const int KeyDownMessage = 0x0100;
        private const int CharacterMessage = 0x0102;
        private int itemCount;
        private readonly List<RegisterItem> cart = new List<RegisterItem>();
        private readonly Dictionary<int, Product> catalogById = new Dictionary<int, Product>();
        private readonly int defaultCartTop;
        private readonly RegisterState register;
        private readonly TableLayoutPanel products = new TableLayoutPanel();
        private readonly Label catalogNotice = new Label();
        private readonly StringBuilder scanBuffer = new StringBuilder(BarcodeHelper.MaxLength + 1);
        private int lastScanCharacter;
        private IntPtr scanTarget;
        private Timer catalogTimer;
        private bool checkingCatalog;
        private bool registerDialogOpen;
        private int catalogRefreshVersion;

        internal sealed class RegisterState
        {
            internal readonly Dictionary<int, int> Quantities = new Dictionary<int, int>();
            internal string SaleReference = CanteenStore.NewReference("POS");
            internal string VoidTitle;
            internal string VoidDescription;
            private DateTime openingFloatDate;

            private int openingFloatAccountId;

            internal bool NeedsOpeningFloat => CanteenStore.CurrentUser != null &&
                (openingFloatDate != DateTime.Today || openingFloatAccountId != CanteenStore.CurrentUser.Id);

            internal async Task<bool> EnsureOpeningFloatAsync(Form owner, Button loadingButton = null)
            {
                if (!NeedsOpeningFloat) return true;

                DateTime date = DateTime.Today;
                int accountId = CanteenStore.CurrentUser.Id;
                decimal? existing = loadingButton == null
                    ? await Task.Run(() => CanteenStore.AccountOpeningFloat(date, accountId))
                    : await ButtonLoading.RunAsync(loadingButton, "Checking…", () => CanteenStore.AccountOpeningFloat(date, accountId));
                if (owner == null || owner.IsDisposed || date != DateTime.Today || CanteenStore.CurrentUser?.Id != accountId) return false;

                if (!existing.HasValue)
                {
                    using (var dialog = new OpeningFloatDialog(date))
                        if (ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK)
                            return false;
                }

                openingFloatDate = date;
                openingFloatAccountId = accountId;
                return !NeedsOpeningFloat;
            }
        }


        public ucPointOfSalePreview() : this(new RegisterState()) { }

        internal ucPointOfSalePreview(RegisterState register, bool useCashierCardStyle = false)
        {
            this.register = register;
            InitializeComponent();
            if (useCashierCardStyle) roundedCorners.SetCardBorder(sale, 12);
            defaultCartTop = cartItems.Top;
            saleHeading.Text = "Current sale";
            saleHeading.AccessibleDescription = register.SaleReference;
        }

        async Task IPageLoading.LoadPageAsync()
        {
            var catalog = await Task.Run(() => (Categories: CanteenStore.Catalog.GetCategories(), Products: CanteenStore.Catalog.GetProducts()));
            if (!IsDisposed) InitializeRegister(catalog.Products, catalog.Categories);
        }

        private void InitializeRegister(IEnumerable<Product> catalogProducts, IEnumerable<ProductCategory> categories)
        {
            products.Dock = DockStyle.Top;
            products.ColumnCount = 1;
            products.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            products.BackColor = UiTheme.InputBorder;
            products.Margin = Padding.Empty;
            products.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            var headingsHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = columnHeadings.Height,
                BackColor = columnHeadings.BackColor
            };
            headingsHost.Controls.Add(columnHeadings);
            columnHeadings.Dock = DockStyle.Fill;

            var catalogViewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            catalogViewport.ClientSizeChanged += (sender, e) =>
                headingsHost.Padding = new Padding(0, 0, catalogViewport.Width - catalogViewport.ClientSize.Width, 0);
            catalogViewport.Controls.Add(products);
            catalogNotice.Name = "catalogNotice";
            catalogNotice.Dock = DockStyle.Top;
            catalogNotice.Height = LogicalToDeviceUnits(46);
            catalogNotice.Padding = new Padding(LogicalToDeviceUnits(12), 0, LogicalToDeviceUnits(12), 0);
            catalogNotice.TextAlign = ContentAlignment.MiddleLeft;
            catalogNotice.BackColor = Color.FromArgb(255, 244, 206);
            catalogNotice.ForeColor = UiTheme.PrimaryDark;
            catalogNotice.AccessibleRole = AccessibleRole.Alert;
            catalogNotice.Visible = false;
            catalogViewport.Controls.Add(catalogNotice);
            results.Controls.Add(headingsHost);
            results.Controls.Add(catalogViewport);
            catalogViewport.BringToFront();

            LoadActiveCatalog(catalogProducts);
            categoryFilter.Items.Add("All");
            categoryFilter.Items.AddRange(categories.Cast<object>().ToArray());
            categoryFilter.SelectedIndexChanged += (sender, e) => ApplyCategoryFilter();
            categoryFilter.SelectedIndex = 0;
            InventoryInputHint.Set(searchInput, "Scan barcode or search by product name or code", true);
            searchInput.TextChanged += (sender, e) => ApplyCategoryFilter();
            searchInput.KeyDown += SubmitCatalogSearch;

            if (register.VoidTitle != null)
                ShowVoidNotice(register.VoidTitle, register.VoidDescription);
            dismissVoidNotice.Click += (sender, e) =>
            {
                ClearVoidNotice();
                RefreshCart();
            };

            Disposed += (sender, e) =>
            {
                Application.RemoveMessageFilter(this);
                foreach (var item in cart)
                    if (item.CatalogRow.Parent == null)
                        item.CatalogRow.Dispose();
            };
            refund.Click += OpenRefundReview;
            takePayment.Click += OpenPaymentPreview;
            voidSale.Click += OpenVoidSale;
            catalogTimer = new Timer(components) { Interval = 2000 };
            catalogTimer.Tick += RefreshCatalogOnTimer;
            ParentChanged += UpdateCatalogTimer;
            VisibleChanged += UpdateCatalogTimer;
            UpdateCatalogTimer(this, EventArgs.Empty);
            RefreshCart();
            Application.AddMessageFilter(this);
        }

        private void LoadActiveCatalog(IEnumerable<Product> catalogProducts)
        {
            cartItem1.Hide();
            cartItem2.Hide();
            cartItem3.Hide();
            cartItem4.Hide();
            cartItem5.Hide();
            cartItem6.Hide();

            foreach (var product in catalogProducts)
            {
                if (product.IsActive)
                    AddCatalogProduct(product);
                else
                    catalogById[product.ProductID] = product;
            }
        }

        private void AddCatalogProduct(Product product)
        {
            catalogById[product.ProductID] = product;
            var item = CreateCartItem(product);

            string stock = ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement);
            if (product.StockQuantity <= product.CriticalStockLevel) stock += " left";
            AddCatalogRow(item, stock);
        }

        private RegisterItem CreateCartItem(Product product)
        {
            var row = new Panel
            {
                Size = new Size(cartItems.ClientSize.Width, cartItem1.Height),
                Anchor = cartItem1.Anchor,
                BackColor = cartItem1.BackColor,
                Visible = false
            };
            var divider = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.InputBorder };
            var name = CreateCartLabel(cartItem1Name, row.Width);
            var unit = CreateCartLabel(cartItem1Unit, row.Width);
            var total = CreateCartLabel(cartItem1Total, row.Width);
            var count = CreateCartLabel(cartItem1QuantityValue, cartItem1.Width);
            count.AutoEllipsis = false;
            count.AccessibleName = "Quantity";
            var stepper = new Panel
            {
                Bounds = cartItem1Quantity.Bounds,
                Anchor = cartItem1Quantity.Anchor,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            stepper.Left += row.Width - cartItem1.Width;
            roundedCorners.SetCornerRadius(stepper, 6);

            var minus = CreateCartButton(cartItem1QuantityMinus);
            var plus = CreateCartButton(cartItem1QuantityPlus);
            var remove = CreateCartButton(cartItem1Remove);
            remove.Left += row.Width - cartItem1.Width;
            stepper.Controls.AddRange(new Control[] { minus, count, plus });
            row.Controls.AddRange(new Control[] { divider, name, unit, total, stepper, remove });
            cartItems.Controls.Add(row);
            return new RegisterItem(product.ProductName, product.SellingPrice,
                product.StockQuantity, 0, row, name, unit, total, count, minus, plus, remove)
                { Product = product };
        }

        private Label CreateCartLabel(Label template, int rowWidth)
        {
            var label = new Label
            {
                Bounds = template.Bounds, Anchor = template.Anchor, TextAlign = template.TextAlign,
                Font = template.Font, ForeColor = template.ForeColor, AutoEllipsis = true
            };
            if ((template.Anchor & AnchorStyles.Right) != 0)
            {
                if ((template.Anchor & AnchorStyles.Left) != 0)
                    label.Width += rowWidth - cartItem1.Width;
                else
                    label.Left += rowWidth - cartItem1.Width;
            }
            return label;
        }

        private static Button CreateCartButton(Button template)
        {
            var button = new Button
            {
                Bounds = template.Bounds, Anchor = template.Anchor, Text = template.Text, Image = template.Image,
                Font = template.Font, FlatStyle = template.FlatStyle, BackColor = template.BackColor,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = template.FlatAppearance.BorderSize;
            button.FlatAppearance.BorderColor = template.FlatAppearance.BorderColor;
            return button;
        }

        private void ApplyCategoryFilter(bool keepScroll = false)
        {
            var viewport = (ScrollableControl)products.Parent;
            int scrollTop = keepScroll ? -viewport.AutoScrollPosition.Y : 0;
            viewport.AutoScrollPosition = Point.Empty;
            products.SuspendLayout();
            products.Controls.Clear();
            products.RowStyles.Clear();
            string query = searchInput.Text.Trim();
            int index = 0;
            bool hasStock = false;
            bool canAdd = false;
            foreach (var item in cart)
            {
                bool matches = categoryFilter.SelectedIndex == 0 ||
                    (categoryFilter.SelectedItem is ProductCategory category
                        ? item.Product.CategoryID == category.CategoryID
                        : string.Equals(item.Product.CategoryName, categoryFilter.SelectedItem as string, StringComparison.Ordinal));
                if (!item.Product.IsActive || !matches || !BarcodeHelper.MatchesSearch(item.Product, query))
                    continue;

                hasStock |= item.Stock > 0;
                canAdd |= item.Quantity < item.QuantityLimit;
                products.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(58)));
                products.Controls.Add(item.CatalogRow, 0, index++);
            }
            products.RowCount = index;
            products.Height = index * LogicalToDeviceUnits(58);
            products.ResumeLayout();
            foreach (var item in cart.Where(line => line.CatalogRow.Parent == products))
                FitCatalogBarcode(item);
            viewport.AutoScrollPosition = new Point(0, scrollTop);
            productCount.Text = index == 1 ? "1 product shown" : $"{index} products shown";
            ShowCatalogNotice(SearchMessage(query, index, hasStock, canAdd));
        }

        private string SearchMessage(string query, int count, bool hasStock, bool canAdd)
        {
            if (query.Length == 0 || canAdd)
                return null;
            if (count > 0)
                return hasStock ? "The matching items’ available stock is already in this sale."
                    : "The matching items are out of stock.";

            var matches = catalogById.Values.Where(product => BarcodeHelper.MatchesSearch(product, query));
            if (matches.Any(product => product.IsActive))
                return "No matching items in this category.";
            return matches.Any() ? "The matching items are currently unavailable."
                : "No item found. Check the name, SKU, or barcode.";
        }

        private void SubmitCatalogSearch(object sender, KeyEventArgs e)
        {
            string query = searchInput.Text.Trim();
            if (e.KeyCode != Keys.Enter || query.Length == 0)
                return;

            e.SuppressKeyPress = true;
            if (SubmitCatalogQuery(query, backgroundScan: false))
                searchInput.Clear();
            else
                searchInput.SelectAll();
        }

        private bool SubmitCatalogQuery(string query, bool backgroundScan)
        {
            var matches = BarcodeHelper.FindMatches(catalogById.Values, query, includeInactive: true);
            if (matches.Count != 1)
            {
                if (backgroundScan)
                    ShowCatalogNotice(matches.Count == 0 ? "No item found for this barcode or SKU."
                        : "This scan matches more than one item. Search by product name.");
                else if (products.Controls.Count > 0 && catalogNotice.Text.Length == 0)
                    ShowCatalogNotice("No unique barcode or SKU match. Choose an item from the results.");
                return false;
            }

            var product = matches[0];
            var item = cart.FirstOrDefault(line => line.Product.ProductID == product.ProductID);
            if (!product.IsActive || item == null)
                ShowCatalogNotice("This item is currently unavailable.");
            else if (item.Stock == 0)
                ShowCatalogNotice("This item is out of stock.");
            else if (item.Quantity >= item.QuantityLimit)
                ShowCatalogNotice("All available stock for this item is already in the sale.");
            else
            {
                ChangeQuantity(item, 1);
                ShowCatalogNotice(null);
                return true;
            }

            return false;
        }

        bool IMessageFilter.PreFilterMessage(ref Message message)
        {
            if (message.Msg != KeyDownMessage && message.Msg != CharacterMessage)
                return false;

            var target = Control.FromChildHandle(message.HWnd);
            var form = FindForm();
            if (!Visible || !Enabled || registerDialogOpen || form == null || target?.FindForm() != form ||
                target is TextBoxBase || target is ComboBox)
            {
                scanBuffer.Clear();
                return false;
            }

            int now = Environment.TickCount;
            if (scanTarget != message.HWnd || unchecked(now - lastScanCharacter) >= ScanIdleTimeout)
                scanBuffer.Clear();
            scanTarget = message.HWnd;

            int key = message.WParam.ToInt32();
            if (key == (int)Keys.Enter && scanBuffer.Length > 0)
            {
                string query = scanBuffer.ToString().Trim();
                scanBuffer.Clear();
                SubmitCatalogQuery(query, backgroundScan: true);
                return true;
            }

            if (message.Msg == KeyDownMessage)
            {
                if (key == (int)Keys.Space && scanBuffer.Length > 0)
                {
                    AppendScanCharacter(' ', now);
                    return true;
                }
                if (key == (int)Keys.Tab || key == (int)Keys.Escape || (key >= (int)Keys.F1 && key <= (int)Keys.F24))
                    scanBuffer.Clear();
                return false;
            }

            char character = (char)key;
            if (char.IsControl(character) || (char.IsWhiteSpace(character) && scanBuffer.Length == 0))
                return false;

            AppendScanCharacter(character, now);
            return true;
        }

        private void AppendScanCharacter(char character, int timestamp)
        {
            if (scanBuffer.Length <= BarcodeHelper.MaxLength)
                scanBuffer.Append(character);
            lastScanCharacter = timestamp;
        }

        private void ShowCatalogNotice(string message)
        {
            catalogNotice.Text = message ?? string.Empty;
            catalogNotice.Visible = message != null;
        }

        private void UpdateCatalogTimer(object sender, EventArgs e)
        {
            if (Visible && Parent != null)
                catalogTimer.Start();
            else
                catalogTimer.Stop();
        }

        private async void RefreshCatalogOnTimer(object sender, EventArgs e)
        {
            if (checkingCatalog || registerDialogOpen)
                return;

            checkingCatalog = true;
            int version = catalogRefreshVersion;
            try
            {
                var knownIds = new HashSet<int>(cart.Select(item => item.Product.ProductID));
                DataTable availability = await Task.Run(CanteenStore.RegisterAvailability);
                if (!CanApplyCatalogRefresh(version))
                    return;

                ApplyCatalogAvailability(availability);
                if (availability.Rows.Cast<DataRow>().All(row => knownIds.Contains((int)row["ProductID"])))
                    return;

                var additions = await Task.Run(() =>
                {
                    var newProducts = CanteenStore.Catalog.GetProducts()
                        .Where(product => product.IsActive && !knownIds.Contains(product.ProductID)).ToList();
                    return (Products: newProducts, Categories: CanteenStore.Catalog.GetCategories());
                });
                if (CanApplyCatalogRefresh(version))
                    AddNewCatalogProducts(additions.Products, additions.Categories);
            }
            catch (DbException)
            {
                // Retain the displayed catalog and retry on the next tick.
                // Checkout still requires a fresh price and stock check.
            }
            finally
            {
                checkingCatalog = false;
            }
        }

        private bool CanApplyCatalogRefresh(int version) =>
            !IsDisposed && Visible && Parent != null && !registerDialogOpen && version == catalogRefreshVersion;

        private void AddNewCatalogProducts(IList<Product> newProducts, IEnumerable<ProductCategory> categories)
        {
            if (newProducts.Count == 0)
                return;

            AddMissingCategories(categories);

            foreach (var product in newProducts)
                AddCatalogProduct(product);

            cart.Sort((left, right) => StringComparer.CurrentCultureIgnoreCase.Compare(left.Name, right.Name));
            ApplyCategoryFilter(keepScroll: true);
            RefreshCart();
        }

        private void AddMissingCategories(IEnumerable<ProductCategory> categories)
        {
            var categoryIds = new HashSet<int>(categoryFilter.Items.OfType<ProductCategory>()
                .Select(category => category.CategoryID));
            categoryFilter.BeginUpdate();
            foreach (var category in categories)
                if (categoryIds.Add(category.CategoryID))
                    categoryFilter.Items.Add(category);
            categoryFilter.EndUpdate();
        }

        private bool ApplyCatalogAvailability(DataTable availability)
        {
            var byProduct = availability.Rows.Cast<DataRow>().ToDictionary(row => (int)row["ProductID"]);
            bool refreshCart = false;
            bool identifiersChanged = false;
            bool quantityChanged = false;
            bool availabilityChanged = false;
            var updatedCategories = new List<ProductCategory>();
            foreach (var item in cart)
            {
                byProduct.TryGetValue(item.Product.ProductID, out DataRow row);
                availabilityChanged |= item.Product.IsActive != (row != null);
                item.Product.IsActive = row != null;
                int stock = row == null ? 0 : (int)row["StockQuantity"];
                bool unitChanged = row != null && item.Product.UnitOfMeasurement != row.Field<string>("UnitOfMeasurement");
                if (unitChanged) item.Product.UnitOfMeasurement = row.Field<string>("UnitOfMeasurement");
                if (item.Stock != stock || unitChanged)
                {
                    availabilityChanged = true;
                    int previousQuantity = item.Quantity;
                    UpdateCatalogStock(item, stock);
                    quantityChanged |= item.Quantity != previousQuantity;
                    refreshCart = true;
                }

                if (row == null)
                    continue;

                string name = (string)row["ProductName"];
                int categoryId = (int)row["CategoryID"];
                string categoryName = (string)row["CategoryName"];
                if (item.Name != name || item.Product.CategoryID != categoryId || item.Product.CategoryName != categoryName)
                {
                    item.UpdateCatalogIdentity(name, categoryId, categoryName);
                    updatedCategories.Add(new ProductCategory { CategoryID = categoryId, CategoryName = categoryName });
                }

                string code = (string)row["ProductCode"];
                string barcode = row.IsNull("Barcode") ? null : (string)row["Barcode"];
                if (item.Product.ProductCode != code || item.Product.Barcode != barcode)
                {
                    item.Product.ProductCode = code;
                    item.Product.Barcode = barcode;
                    FitCatalogBarcode(item);
                    identifiersChanged = true;
                }

                if ((decimal)row["SellingPrice"] == item.Price)
                    continue;

                item.Product.SellingPrice = (decimal)row["SellingPrice"];
                item.CatalogPrice.Text = item.Price.ToString("C2", Peso.Culture);
                refreshCart |= item.Quantity > 0;
            }
            if (updatedCategories.Count != 0)
            {
                AddMissingCategories(updatedCategories);
                cart.Sort((left, right) => StringComparer.CurrentCultureIgnoreCase.Compare(left.Name, right.Name));
            }
            if (identifiersChanged || updatedCategories.Count != 0 || availabilityChanged)
                ApplyCategoryFilter(keepScroll: true);
            if (refreshCart || updatedCategories.Count != 0)
                RefreshCart();

            return quantityChanged;
        }

        private async void OpenPaymentPreview(object sender, EventArgs e)
        {
            if (itemCount == 0 || registerDialogOpen)
                return;

            registerDialogOpen = true;
            catalogRefreshVersion++;
            try
            {
                if (!await register.EnsureOpeningFloatAsync(FindForm(), takePayment)) return;
                var availability = await ButtonLoading.RunAsync(takePayment, "Checking stock…", CanteenStore.RegisterAvailability);
                if (ApplyCatalogAvailability(availability))
                {
                    MessageBox.Show(FindForm(), "Available stock has changed. Review the updated cart before taking payment.",
                        "Stock changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ShowPayment();
            }
            catch (DbException)
            {
                MessageBox.Show(FindForm(), "Product prices and available stock could not be checked. Try taking payment again.",
                    "Catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                registerDialogOpen = false;
            }
        }

        private void ShowPayment()
        {
            if (itemCount == 0)
                return;

            PosSaleReceipt savedReceipt;
            var owner = FindForm();
            var workArea = Screen.FromControl(this).WorkingArea;
            using (var dialog = new Form
            {
                Text = "Take payment",
                FormBorderStyle = FormBorderStyle.None,
                BackColor = UiTheme.MainBackground,
                Padding = new Padding(LogicalToDeviceUnits(1)),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(716, workArea.Height - 24))
            })
            {
                var payment = new PosPaymentPanel(GetCartLines(), register.SaleReference, cart.Sum(item => item.LineTotal))
                {
                    Dock = DockStyle.Fill
                };
                payment.UseRegisterModalLayout(itemCount);
                dialog.Controls.Add(payment);
                payment.BackRequested += (source, args) => dialog.Close();
                payment.ReceiptRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCardBorder(dialog, 16);
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK)
                    return;

                savedReceipt = payment.CompletedReceipt;
                if (savedReceipt == null) return;
            }

            foreach (var item in cart.Where(item => item.Quantity > 0))
                UpdateCatalogStock(item, item.Stock - item.Quantity);
            ClearVoidNotice();
            CloseCurrentSale();

            using (var dialog = new Form
            {
                Text = "Sale complete",
                FormBorderStyle = FormBorderStyle.None,
                BackColor = UiTheme.MainBackground,
                Padding = new Padding(LogicalToDeviceUnits(1)),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(821, workArea.Height - 24))
            })
            {
                var receipt = new PosReceiptPanel(savedReceipt) { Dock = DockStyle.Fill };
                dialog.Controls.Add(receipt);
                receipt.NextSaleRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCardBorder(dialog, 16);
                Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog);
            }
        }

        private IList<PosCartLine> GetCartLines() => cart.Where(item => item.Quantity > 0)
            .Select(item => new PosCartLine { Product = item.Product, Quantity = item.Quantity }).ToList();

        private void OpenRefundReview(object sender, EventArgs e)
        {
            var owner = FindForm();
            using (var review = new PosRefundPreviewDialog(liveLookup: true))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, review) != DialogResult.OK)
                    return;

                try
                {
                    PosSaleReceipt receipt = review.RefundableReceipt;
                    var restock = MessageBox.Show(owner, "Return all refunded items to sellable stock?", "Refund stock",
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (restock == DialogResult.Cancel)
                        return;

                    string refundReason = review.SelectedReason;
                    using (var approval = new ManagerPinDialog("Approve refund",
                        $"Full refund of {receipt.Total.ToString("C2", Peso.Culture)} for {receipt.ReceiptNumber}.",
                        "Approve refund", (manager, pin) => CanteenStore.RefundSale(receipt.SaleID,
                            refundReason, manager, pin, restock == DialogResult.Yes)))
                    {
                        if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, approval) != DialogResult.OK)
                            return;
                    }

                    using (var complete = new PosRefundCompleteDialog(receipt))
                        Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, complete);

                    if (restock == DialogResult.Yes)
                        RefreshCatalogStock();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, exception.Message, "Refund", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void OpenVoidSale(object sender, EventArgs e)
        {
            if (itemCount == 0)
                return;

            string reference = register.SaleReference;
            using (var dialog = new PosVoidDialog(reference, itemCount))
            {
                dialog.Authorize = (reason, manager, pin) =>
                    CanteenStore.VoidSale(reference, GetCartLines(), reason, manager, pin);
                if (!ShowVoidApproval(dialog))
                    return;
            }

            ShowVoidNotice($"Sale {reference} voided", "No payment was taken.");
            CloseCurrentSale();
        }

        private bool ShowVoidApproval(PosVoidDialog dialog)
        {
            registerDialogOpen = true;
            catalogRefreshVersion++;
            try
            {
                return Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.Yes;
            }
            finally
            {
                registerDialogOpen = false;
            }
        }

        private void RefreshCatalogStock()
        {
            try
            {
                catalogRefreshVersion++;
                ApplyCatalogAvailability(CanteenStore.RegisterAvailability());
            }
            catch (DbException)
            {
                MessageBox.Show(FindForm(), "Reopen Point of Sale to refresh available stock.", "Catalog unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void UpdateCatalogStock(RegisterItem item, int quantity)
        {
            item.UpdateStock(quantity);
            item.Product.StockQuantity = quantity;
            item.Quantity = Math.Min(item.Quantity, quantity);
            bool low = quantity <= item.Product.CriticalStockLevel;
            item.CatalogStock.Text = ProductUnits.FormatQuantity(quantity, item.Product.UnitOfMeasurement) + (low ? " left" : "");
            item.CatalogStock.ForeColor = low ? UiTheme.AccentBrown : UiTheme.MutedBrown;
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
            register.VoidTitle = title;
            register.VoidDescription = description;
            voidNoticeTitle.Text = title;
            voidNoticeDescription.Text = description;
            voidNotice.Show();
        }

        private void ClearVoidNotice()
        {
            register.VoidTitle = null;
            register.VoidDescription = null;
            voidNotice.Hide();
        }

        private void MoveCartTop(int top)
        {
            // Reserve space for the notice while keeping the summary in place.
            cartItems.SetBounds(cartItems.Left, top, cartItems.Width, cartItems.Bottom - top);
        }

        private void VoidProduct(RegisterItem item)
        {
            if (item.Quantity <= 0)
                return;

            using (var dialog = new PosVoidDialog(register.SaleReference, item.Name, item.Quantity))
            {
                dialog.Authorize = (reason, manager, pin) =>
                    CanteenStore.RecordItemVoid(register.SaleReference, item.Product, item.Quantity, reason, manager, pin);
                if (!ShowVoidApproval(dialog))
                    return;
            }

            item.Quantity = 0;
            ShowVoidNotice("Product voided", $"{item.Name} was removed from {register.SaleReference}.");
            RefreshCart();
        }

        private void CloseCurrentSale()
        {
            foreach (var item in cart)
                item.Quantity = 0;
            register.SaleReference = CanteenStore.NewReference("POS");
            saleHeading.Text = "Current sale";
            saleHeading.AccessibleDescription = register.SaleReference;
            RefreshCart();
        }

        private async void ChangeQuantity(RegisterItem item, int change)
        {
            if (registerDialogOpen) return;
            if (change > 0 && register.NeedsOpeningFloat)
            {
                registerDialogOpen = true;
                try
                {
                    if (!await register.EnsureOpeningFloatAsync(FindForm()) || IsDisposed) return;
                }
                catch (DbException exception)
                {
                    MessageBox.Show(FindForm(), exception.Message, "Opening float unavailable",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally
                {
                    registerDialogOpen = false;
                }
            }

            if (change > 0 && item.Quantity >= item.QuantityLimit)
                return;

            int quantity = item.Quantity + change;
            if (quantity < 1)
                return;

            item.Quantity = quantity;
            RefreshCart();
        }

        private void RefreshCart()
        {
            register.Quantities.Clear();
            foreach (var item in cart)
                if (item.Quantity > 0) register.Quantities[item.Product.ProductID] = item.Quantity;

            itemCount = cart.Sum(item => item.Quantity);
            UpdatePreviewTotals(cart.Sum(item => item.LineTotal));

            int scrollTop = -cartItems.AutoScrollPosition.Y;
            cartItems.AutoScrollPosition = Point.Empty;
            cartItems.SuspendLayout();
            int nextTop = 0;
            foreach (var item in cart)
            {
                item.RefreshRow();
                if (item.Quantity == 0)
                    continue;

                item.Row.Top = nextTop;
                nextTop += item.Row.Height;
            }
            cartEndDivider.Top = nextTop;
            cartItems.ResumeLayout();

            if (itemCount == 0)
            {
                ShowEmptySale();
                return;
            }

            voidEmptyState.Hide();
            voidItemCount.Text = itemCount == 1 ? "1 item" : $"{itemCount} items";
            voidItemCount.Show();
            voidItemCount.BringToFront();
            MoveCartTop(register.VoidTitle != null ? voidEmptyState.Top : defaultCartTop + voidItemCount.Height);
            cartItems.Show();
            cartItems.AutoScrollPosition = new Point(0, scrollTop);
            cartSummary.Show();
        }

        private void UpdatePreviewTotals(decimal subtotal)
        {
            decimal tax = CanteenStore.SaleTax(subtotal);
            subtotalAmount.Text = subtotal.ToString("C2", Peso.Culture);
            taxAmount.Text = tax.ToString("C2", Peso.Culture);
            totalAmount.Text = (subtotal + tax).ToString("C2", Peso.Culture);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2 || keyData == Keys.F4)
            {
                searchInput.Focus();
                searchInput.SelectAll();
                return true;
            }

            if (keyData != Keys.F9 || itemCount == 0)
                return base.ProcessCmdKey(ref msg, keyData);

            OpenVoidSale(this, System.EventArgs.Empty);
            return true;
        }

        private void FitCatalogBarcode(RegisterItem item)
        {
            if (item.CatalogRow.Parent != products) return;
            int index = products.GetRow(item.CatalogRow);
            if (index < 0 || index >= products.RowStyles.Count) return;

            int textHeight = ProductCatalogStyle.WrapBarcode(item.CatalogBarcode, item.Product.Barcode);
            int height = Math.Max(LogicalToDeviceUnits(58), textHeight + LogicalToDeviceUnits(12));
            if (products.RowStyles[index].Height == height) return;

            products.RowStyles[index].Height = height;
            products.Height = products.RowStyles.Cast<RowStyle>().Sum(style => (int)style.Height);
            products.PerformLayout();
        }

        private void AddCatalogRow(RegisterItem item, string stock)
        {
            if (register.Quantities.TryGetValue(item.Product.ProductID, out int quantity))
                item.Quantity = Math.Min(quantity, item.Stock);
            cart.Add(item);
            item.Minus.Click += (sender, e) => ChangeQuantity(item, -1);
            item.Plus.Click += (sender, e) => ChangeQuantity(item, 1);
            item.Remove.Click += (sender, e) => VoidProduct(item);

            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columnHeadings.ColumnCount,
                RowCount = 1,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 1)
            };
            foreach (ColumnStyle column in columnHeadings.ColumnStyles)
                row.ColumnStyles.Add(new ColumnStyle(column.SizeType, column.Width));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var product = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var tile = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(36, 36)
            };
            item.CatalogIcon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(7, 7),
                Size = new Size(22, 22)
            };
            tile.Controls.Add(item.CatalogIcon);
            roundedCorners.SetCornerRadius(tile, 8);

            var productName = CreateCell(item.Name, true);
            productName.Dock = DockStyle.Top;
            productName.Height = 29;
            productName.TextAlign = ContentAlignment.BottomLeft;
            var categoryName = CreateCell(item.Product.CategoryName);
            item.CatalogName = productName;
            item.CatalogCategory = categoryName;
            categoryName.Font = new Font("Poppins", 8.5F);
            categoryName.TextAlign = ContentAlignment.TopLeft;
            var productText = new Panel { Dock = DockStyle.Fill, Padding = new Padding(46, 3, 0, 0) };
            productText.Controls.Add(categoryName);
            productText.Controls.Add(productName);
            product.Controls.Add(productText);
            product.Controls.Add(tile);

            var stockValue = CreateCell(stock);
            item.CatalogStock = stockValue;
            if (item.Stock <= 0 || stock.EndsWith(" left", System.StringComparison.Ordinal))
                stockValue.ForeColor = UiTheme.AccentBrown;

            var add = new Button
            {
                AccessibleName = "Add " + item.Name,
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
            item.CatalogBarcode = CreateCell(string.IsNullOrEmpty(item.Product.Barcode) ? "—" : item.Product.Barcode);
            ProductCatalogStyle.EnableBarcodeCopy(item.CatalogBarcode, () => item.Product.Barcode);
            row.Controls.Add(item.CatalogBarcode, 1, 0);
            item.CatalogPrice = CreateCell(item.Price.ToString("C2", Peso.Culture), true);
            row.Controls.Add(item.CatalogPrice, 2, 0);
            row.Controls.Add(stockValue, 3, 0);
            add.Click += (sender, e) => ChangeQuantity(item, 1);
            item.CatalogAdd = add;
            row.Controls.Add(add, 4, 0);
            item.CatalogRow = row;
            item.CatalogBarcode.AutoEllipsis = false;
            item.CatalogBarcode.UseMnemonic = false;
            int barcodeWidth = item.CatalogBarcode.Width;
            item.CatalogBarcode.SizeChanged += (sender, e) =>
            {
                if (barcodeWidth == item.CatalogBarcode.Width) return;
                barcodeWidth = item.CatalogBarcode.Width;
                if (IsHandleCreated) BeginInvoke(new Action(() => FitCatalogBarcode(item)));
            };
            item.UpdateCatalogIdentity(item.Name, item.Product.CategoryID, item.Product.CategoryName);
        }

        private sealed class RegisterItem
        {
            internal RegisterItem(string name, decimal price, int stock, int quantity,
                Panel row, Label nameLabel, Label unitLabel, Label totalLabel, Label quantityLabel,
                Button minus, Button plus, Button remove)
            {
                this.nameLabel = nameLabel;
                this.unitLabel = unitLabel;
                Stock = stock;
                Quantity = quantity;
                Row = row;
                this.totalLabel = totalLabel;
                this.quantityLabel = quantityLabel;
                Minus = minus;
                Plus = plus;
                Remove = remove;

                nameLabel.Text = name;
                unitLabel.Text = price.ToString("C2", Peso.Culture) + " each";
                minus.AccessibleName = "Decrease " + name;
                plus.AccessibleName = "Increase " + name;
                remove.AccessibleName = "Remove " + name;
            }

            internal string Name => Product.ProductName;
            internal decimal Price => Product.SellingPrice;
            internal int Stock { get; private set; }
            internal Product Product { get; set; }
            internal void UpdateStock(int stock) => Stock = stock;
            internal Label CatalogStock { get; set; }
            internal Label CatalogPrice { get; set; }
            internal Label CatalogBarcode { get; set; }
            internal int QuantityLimit => Stock;
            internal int Quantity { get; set; }
            internal decimal LineTotal => Price * Quantity;
            internal Panel Row { get; }
            internal Button Minus { get; }
            internal Button Plus { get; }
            internal Button Remove { get; }
            internal Button CatalogAdd { get; set; }
            internal Control CatalogRow { get; set; }
            internal Label CatalogName { get; set; }
            internal Label CatalogCategory { get; set; }
            internal PictureBox CatalogIcon { get; set; }
            private readonly Label nameLabel;

            internal void UpdateCatalogIdentity(string name, int categoryId, string category)
            {
                Product.ProductName = name;
                Product.CategoryID = categoryId;
                Product.CategoryName = category;
                CatalogName.Text = nameLabel.Text = name;
                CatalogCategory.Text = category;
                CatalogAdd.AccessibleName = "Add " + name;
                Minus.AccessibleName = "Decrease " + name;
                Plus.AccessibleName = "Increase " + name;
                Remove.AccessibleName = "Remove " + name;

                bool beverage = string.Equals(category, "Beverages", StringComparison.OrdinalIgnoreCase);
                bool bakery = string.Equals(category, "Bakery", StringComparison.OrdinalIgnoreCase);
                CatalogIcon.Image = beverage ? Properties.Resources.PosCupIcon :
                    bakery ? Properties.Resources.PosBreadIcon : Properties.Resources.PosBagIcon;
                CatalogIcon.Parent.BackColor = beverage || bakery
                    ? Color.FromArgb(255, 242, 204) : Color.FromArgb(247, 237, 227);
            }
            private readonly Label unitLabel;
            private readonly Label totalLabel;
            private readonly Label quantityLabel;

            internal void RefreshRow()
            {
                Row.Visible = Quantity > 0;
                quantityLabel.Text = Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture);
                int quantityWidth = Math.Max(Minus.Width + Minus.Width / 2,
                    quantityLabel.GetPreferredSize(Size.Empty).Width);
                int widthChange = quantityWidth - quantityLabel.Width;
                if (widthChange != 0)
                {
                    Control stepper = quantityLabel.Parent;
                    stepper.SetBounds(stepper.Left - widthChange, stepper.Top,
                        stepper.Width + widthChange, stepper.Height);
                    quantityLabel.Width = quantityWidth;
                    Plus.Left = quantityLabel.Right;
                }
                unitLabel.Text = Price.ToString("C2", Peso.Culture) +
                    (ProductUnits.IsValid(Product.UnitOfMeasurement) ? " / " + Product.UnitOfMeasurement : " each");
                totalLabel.Text = LineTotal.ToString("C2", Peso.Culture);
                // Removing the last unit uses the existing product-void flow.
                Minus.Enabled = Quantity > 1;
                Plus.Enabled = CatalogAdd.Enabled = Quantity < QuantityLimit;
            }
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

    }
}
