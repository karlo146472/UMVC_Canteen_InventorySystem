using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PurchaseOrderEditor : UserControl
    {
        private readonly List<PurchaseOrderItemDraft> orderItems = new List<PurchaseOrderItemDraft>();
        private const decimal MaxUnitCost = 999999999999.99m;
        private readonly string orderReference = CanteenStore.NewReference("PO");
        public PurchaseOrderEditor()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            supplier.DisplayMember = "SupplierName";
            supplier.ValueMember = "SupplierID";
            supplier.DataSource = CanteenStore.Suppliers();
            productPicker.DisplayMember = nameof(Product.ProductName);
            productPicker.SelectedIndexChanged += (sender, args) => FillUnitCost();
            supplier.SelectedValueChanged += (sender, args) => LoadSupplierProducts();
            LoadSupplierProducts();
            InventoryInputHint.Set(supplier, "Select supplier");
            draftNumber.Text = orderReference;
            if (supplier.Items.Count == 0)
                subtitle.Text = "Register or activate a supplier in Suppliers before creating an order.";
            ResizeSurface(this, EventArgs.Empty);
            UpdateSummary();
            send.Click += (sender, args) => SaveOrder(false);
            saveDraft.Click += (sender, args) => SaveOrder(true);
        }

        internal event EventHandler CancelRequested;
        internal event EventHandler<PurchaseOrderSavedEventArgs> OrderSaved;

        internal static PurchaseOrderSavedEventArgs ShowModal(Form owner, string returnButtonText)
        {
            var workArea = Screen.FromControl(owner).WorkingArea;
            using (var dialog = new Form
            {
                Text = "Create purchase order",
                FormBorderStyle = FormBorderStyle.None,
                BackColor = UiTheme.MainBackground,
                Padding = new Padding(owner.LogicalToDeviceUnits(1)),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(Math.Min(1214, workArea.Width - 24), Math.Min(780, workArea.Height - 24))
            })
            using (var corners = new RoundedCorners(null))
            {
                var editor = new PurchaseOrderEditor { Dock = DockStyle.Fill };
                dialog.Controls.Add(editor);
                corners.SetCardBorder(dialog, 16);

                PurchaseOrderSavedEventArgs saved = null;
                editor.CancelRequested += (sender, e) => dialog.DialogResult = DialogResult.Cancel;
                editor.OrderSaved += (sender, e) =>
                {
                    saved = e;
                    dialog.DialogResult = DialogResult.OK;
                };
                Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog);
                if (saved != null)
                {
                    using (var confirmation = new AdminConfirmationDialog(saved.IsDraft ? "Draft saved" : "Purchase order submitted",
                        saved.IsDraft ? "Open the draft in Suppliers to submit it." :
                        "The order is pending. Stock updates when items are received.", saved.OrderNumber, returnButtonText))
                        Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, confirmation);
                }
                return saved;
            }
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(925, viewport.ClientSize.Width);
        }

        private void CopyPurchaseOrderNumber(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetDataObject(orderReference, true, 5, 50);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "The clipboard is busy. Try copying the purchase order number again.",
                    "Copy purchase order number", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GoBack(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void LoadSupplierProducts()
        {
            var products = supplier.SelectedValue is int supplierId
                ? CanteenStore.ProductsForSupplier(supplierId)
                : Array.Empty<Product>();
            productPicker.DataSource = products;
            productPicker.Enabled = addItem.Enabled = products.Count > 0;
            productLabel.Text = products.Count > 0 ? "Product *" : supplier.SelectedIndex < 0
                ? "Select a supplier first" : "No products assigned to this supplier";
            FillUnitCost();
        }

        private void FillUnitCost()
        {
            var product = productPicker.SelectedItem as Product;
            if (product != null)
                productLabel.Text = "Product * · " + product.ProductCode + " · " +
                    ProductUnits.FormatStockQuantity(product.StockQuantity, product.UnitOfMeasurement) + " on hand";
            unitCostInput.Text = product?.CostPrice.ToString("C2", Peso.Culture) ?? string.Empty;
            string unit = product?.UnitOfMeasurement;
            orderQtyUnit.Text = ProductUnits.IsValid(unit) ? unit : product != null ? "units" : string.Empty;
            orderQtyInput.AccessibleName = "Quantity to order" +
                (orderQtyUnit.Text.Length == 0 ? string.Empty : " (" + orderQtyUnit.Text + ")");
        }

        private void AddLineItem(object sender, EventArgs e)
        {
            if (!(productPicker.SelectedItem is Product product))
            {
                ShowItemWarning("Select a product to order.", productPicker);
                return;
            }
            if (!int.TryParse(orderQtyInput.Text.Trim(), NumberStyles.None, Peso.Culture, out int units) || units <= 0)
            {
                ShowItemWarning("Enter a whole quantity greater than zero.", orderQtyInput);
                return;
            }
            if (!decimal.TryParse(unitCostInput.Text.Trim(), NumberStyles.Currency, Peso.Culture, out decimal cost) ||
                cost < 0 || cost > MaxUnitCost || decimal.Round(cost, 2) != cost)
            {
                ShowItemWarning("Enter a valid unit cost with up to two decimal places.", unitCostInput);
                return;
            }

            orderItems.Add(new PurchaseOrderItemDraft(product, units, cost));
            orderQtyInput.Text = "1";
            UpdateSummary();
        }

        private void ShowItemWarning(string message, Control field)
        {
            MessageBox.Show(this, message, "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }

        private void UpdateSelectedItems()
        {
            selectedItems.SuspendLayout();
            int scrollTop = -selectedItems.AutoScrollPosition.Y;
            selectedItems.AutoScrollPosition = Point.Empty;
            while (selectedItems.Controls.Count > 0)
                selectedItems.Controls[0].Dispose();

            for (int index = 0; index < orderItems.Count; index++)
                selectedItems.Controls.Add(CreateSummaryRow(index, orderItems[index]));

            selectedItems.ResumeLayout();
            selectedItems.AutoScrollPosition = new Point(0, scrollTop);
        }

        private Control CreateSummaryRow(int index, PurchaseOrderItemDraft item)
        {
            var row = new Panel
            {
                Width = selectedItems.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2,
                Height = 111,
                Margin = Padding.Empty
            };
            var divider = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.InputBorder };
            row.Controls.Add(divider);
            row.Controls.Add(new Label
            {
                Text = item.Product.ProductName, AutoEllipsis = true, Location = new Point(0, 10),
                Size = new Size(row.Width - 108, 25), Font = new Font("Poppins", 10F, FontStyle.Bold)
            });
            row.Controls.Add(new Label
            {
                Text = item.LineTotal.ToString("C2", Peso.Culture), Location = new Point(row.Width - 112, 10),
                Size = new Size(112, 25), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Poppins", 10F, FontStyle.Bold)
            });
            row.Controls.Add(new Label
            {
                Text = item.UnitCost.ToString("C2", Peso.Culture) + " each", Location = new Point(0, 46),
                Size = new Size(row.Width - 196, 29), ForeColor = UiTheme.MutedBrown
            });

            row.Controls.Add(new Label
            {
                Text = item.Product.ProductCode + "  ·  " + ProductUnits.FormatStockQuantity(item.Product.StockQuantity,
                    item.Product.UnitOfMeasurement) + " on hand",
                Location = new Point(0, 78), Size = new Size(row.Width, 25),
                AutoEllipsis = true, ForeColor = UiTheme.MutedBrown
            });

            var minus = CreateSummaryButton("−", row.Width - 192, "Decrease " + item.Product.ProductName);
            minus.Enabled = item.Quantity > 1;
            minus.Click += (sender, args) => ChangeOrderQuantity(index, -1);
            var plus = CreateSummaryButton("+", row.Width - 66, "Increase " + item.Product.ProductName);
            plus.Enabled = item.Quantity < int.MaxValue;
            plus.Click += (sender, args) => ChangeOrderQuantity(index, 1);
            var remove = CreateSummaryButton(string.Empty, row.Width - 30, "Remove " + item.Product.ProductName);
            remove.Image = Properties.Resources.PosTrashIcon;
            remove.Click += (sender, args) =>
            {
                orderItems.RemoveAt(index);
                UpdateSummary();
            };
            row.Controls.Add(new Label
            {
                Text = ProductUnits.FormatStockQuantity(item.Quantity, item.Product.UnitOfMeasurement),
                AutoEllipsis = true, Location = new Point(row.Width - 162, 44),
                Size = new Size(96, 30), TextAlign = ContentAlignment.MiddleCenter
            });
            row.Controls.AddRange(new Control[] { minus, plus, remove });
            return row;
        }

        private Button CreateSummaryButton(string text, int left, string accessibleName)
        {
            var button = new Button
            {
                Text = text, AccessibleName = accessibleName, Location = new Point(left, 44),
                Size = new Size(30, 30), FlatStyle = FlatStyle.Flat, BackColor = Color.White,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            roundedCorners.SetCornerRadius(button, 6);
            return button;
        }

        private void ChangeOrderQuantity(int index, int change)
        {
            var item = orderItems[index];
            int quantity = item.Quantity + change;
            if (quantity <= 0)
                return;

            orderItems[index] = new PurchaseOrderItemDraft(item.Product, quantity, item.UnitCost);
            UpdateSummary();
        }

        private async void SaveOrder(bool isDraft)
        {
            if (!(supplier.SelectedValue is int supplierId))
            {
                MessageBox.Show(this, "Select a supplier.", "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplier.Focus();
                return;
            }
            if (orderItems.Count == 0)
            {
                MessageBox.Show(this, "Add at least one product to the purchase order.", "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                addItem.Focus();
                return;
            }
            var lines = orderItems.Select(item => new CanteenStore.OrderLine
            {
                ProductId = item.Product.ProductID,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost
            }).ToList();

            string number = orderReference;
            DateTime expected = expectedDelivery.Checked ? expectedDelivery.Value.Date : DateTime.Today.AddDays(7);
            try
            {
                string orderNotes = notes.Text.Trim();
                await ButtonLoading.RunAsync(isDraft ? saveDraft : send, isDraft ? "Saving…" : "Sending…",
                    () => CanteenStore.CreateOrder(number, supplierId, expected, orderNotes, lines, isDraft));
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OrderSaved?.Invoke(this, new PurchaseOrderSavedEventArgs(number, supplier.Text, expected, orderItems.Sum(item => item.LineTotal), isDraft));
        }

        private void UpdateSummary()
        {
            supplier.Enabled = orderItems.Count == 0;
            quantityValue.Text = orderItems.Sum(item => (long)item.Quantity).ToString(CultureInfo.CurrentCulture);
            subtotalValue.Text = orderItems.Sum(item => item.LineTotal).ToString("C2", Peso.Culture);
            UpdateSelectedItems();
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(cancel, 8);
            roundedCorners.SetCornerRadius(saveDraft, 8);
            roundedCorners.SetCornerRadius(send, 8);
            roundedCorners.SetCardBorder(orderInformation, 14);
            roundedCorners.SetCardBorder(supplierBox, 8);
            roundedCorners.SetCardBorder(expectedDeliveryBox, 8);
            roundedCorners.SetCardBorder(draftNumberBox, 8);
            roundedCorners.SetCornerRadius(copyOrderNumber, 5);
            roundedCorners.SetCardBorder(sendToBox, 8);
            roundedCorners.SetCardBorder(summary, 14);
            roundedCorners.SetCardBorder(itemInformation, 14);
            roundedCorners.SetCornerRadius(addItem, 8);
            roundedCorners.SetCardBorder(notesCard, 14);
            roundedCorners.SetCardBorder(notesBox, 8);
        }
    }

    internal sealed class PurchaseOrderSavedEventArgs : EventArgs
    {
        public PurchaseOrderSavedEventArgs(string orderNumber, string supplier, DateTime expectedDate, decimal total, bool isDraft)
        { OrderNumber = orderNumber; Supplier = supplier; ExpectedDate = expectedDate; Total = total; IsDraft = isDraft; }
        public string OrderNumber { get; private set; }
        public string Supplier { get; private set; }
        public DateTime ExpectedDate { get; private set; }
        public decimal Total { get; private set; }
        public bool IsDraft { get; private set; }
    }
}
