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
        private string orderReference = CanteenStore.NewReference("PO");
        public PurchaseOrderEditor()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            supplier.DisplayMember = "SupplierName";
            supplier.ValueMember = "SupplierID";
            supplier.DataSource = CanteenStore.Suppliers();
            productPicker.DisplayMember = nameof(Product.ProductName);
            productPicker.DataSource = CanteenStore.Catalog.GetProducts();
            productPicker.SelectedIndexChanged += (sender, args) => FillUnitCost();
            FillUnitCost();
            InventoryInputHint.Set(supplier, "Select supplier");
            ResizeSurface(this, EventArgs.Empty);
            UpdateSummary();
            send.Click += (sender, args) => SaveOrder(false);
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
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(Math.Min(1214, workArea.Width - 24), Math.Min(780, workArea.Height - 24))
            })
            using (var corners = new RoundedCorners(null))
            {
                var editor = new PurchaseOrderEditor { Dock = DockStyle.Fill };
                dialog.Controls.Add(editor);
                corners.SetCornerRadius(dialog, 16);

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
                    using (var confirmation = new AdminConfirmationDialog("Purchase order created",
                        "The purchase order was saved successfully.", saved.OrderNumber, returnButtonText))
                        Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, confirmation);
                }
                return saved;
            }
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(925, viewport.ClientSize.Width);
        }

        private void GoBack(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void FillUnitCost()
        {
            unitCostInput.Text = productPicker.SelectedItem is Product product
                ? product.CostPrice.ToString("C2", Peso.Culture)
                : string.Empty;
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
                Height = 86,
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
                Size = new Size(row.Width - 130, 29), ForeColor = UiTheme.MutedBrown
            });

            var minus = CreateSummaryButton("−", row.Width - 126, "Decrease " + item.Product.ProductName);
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
                Text = item.Quantity.ToString(CultureInfo.CurrentCulture),
                Location = new Point(row.Width - 96, 44),
                Size = new Size(30, 30), TextAlign = ContentAlignment.MiddleCenter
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

        private void SaveOrder(bool isDraft)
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

            string number = string.IsNullOrWhiteSpace(draftNumber.Text) ? orderReference : draftNumber.Text.Trim();
            DateTime expected = expectedDelivery.Checked ? expectedDelivery.Value.Date : DateTime.Today.AddDays(7);
            try
            {
                CanteenStore.CreateOrder(number, supplierId, expected, notes.Text.Trim(), lines);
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
            quantityValue.Text = orderItems.Sum(item => (long)item.Quantity).ToString(CultureInfo.CurrentCulture);
            subtotalValue.Text = orderItems.Sum(item => item.LineTotal).ToString("C2", Peso.Culture);
            UpdateSelectedItems();
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(cancel, 8);
            roundedCorners.SetCornerRadius(send, 8);
            roundedCorners.SetCornerRadius(orderInformation, 14);
            roundedCorners.SetCornerRadius(supplierBox, 8);
            roundedCorners.SetCornerRadius(expectedDeliveryBox, 8);
            roundedCorners.SetCornerRadius(draftNumberBox, 8);
            roundedCorners.SetCornerRadius(sendToBox, 8);
            roundedCorners.SetCornerRadius(summary, 14);
            roundedCorners.SetCornerRadius(itemInformation, 14);
            roundedCorners.SetCornerRadius(addItem, 8);
            roundedCorners.SetCornerRadius(notesCard, 14);
            roundedCorners.SetCornerRadius(notesBox, 8);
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
