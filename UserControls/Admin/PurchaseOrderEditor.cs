using System;
using System.Collections.Generic;
using System.Globalization;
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
        private IList<Product> catalog;
        private string orderReference = CanteenStore.NewReference("PO");
        public PurchaseOrderEditor()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            supplier.DisplayMember = "SupplierName";
            supplier.ValueMember = "SupplierID";
            supplier.DataSource = CanteenStore.Suppliers();
            catalog = CanteenStore.Catalog.GetProducts();
            lineItems.SelectionChanged += (sender, args) => UpdateLineActions();
            lineItems.CellDoubleClick += (sender, args) =>
            {
                if (args.RowIndex >= 0 && lineItems.Rows[args.RowIndex].Tag is PurchaseOrderItemDraft)
                    EditItem(lineItems.Rows[args.RowIndex]);
            };
            send.Text = "Create order";
            saveDraft.Visible = false;
            InventoryInputHint.Set(supplier, "Select supplier");
            ResizeSurface(this, EventArgs.Empty);
            UpdateSummary();
            saveDraft.Click += (sender, args) => SaveOrder(true);
            send.Click += (sender, args) => SaveOrder(false);
        }

        internal event EventHandler CancelRequested;
        internal event EventHandler<PurchaseOrderSavedEventArgs> OrderSaved;

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(925, viewport.ClientSize.Width);
        }

        private void GoBack(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AddLineItem(object sender, EventArgs e) => EditItem(null);

        private void EditLineItem(object sender, EventArgs e)
        {
            if (lineItems.CurrentRow?.Tag is PurchaseOrderItemDraft)
                EditItem(lineItems.CurrentRow);
        }

        private void EditItem(DataGridViewRow row)
        {
            var existing = row?.Tag as PurchaseOrderItemDraft;
            using (var dialog = new PurchaseOrderItemDialog(catalog, existing))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    ShowItem(dialog.Item, row);
        }

        private void ShowItem(PurchaseOrderItemDraft item, DataGridViewRow row)
        {
            if (row == null) row = lineItems.Rows[lineItems.Rows.Add()];
            row.Tag = item;
            row.SetValues(item.Product.ProductName + " · " + item.Product.ProductCode,
                item.Product.StockQuantity, item.Quantity, item.UnitCost.ToString("C2", Peso.Culture), item.LineTotal.ToString("C2", Peso.Culture));
            lineItems.CurrentCell = row.Cells[lineItemsProduct.Index];
            row.Selected = true;
            UpdateSummary();
        }

        private void RemoveLineItem(object sender, EventArgs e)
        {
            if (!(lineItems.CurrentRow?.Tag is PurchaseOrderItemDraft)) return;
            lineItems.Rows.Remove(lineItems.CurrentRow);
            UpdateSummary();
        }

        private List<PurchaseOrderItemDraft> GetOrderItems() =>
            lineItems.Rows.Cast<DataGridViewRow>().Select(row => row.Tag).OfType<PurchaseOrderItemDraft>().ToList();

        private void UpdateLineActions()
        {
            bool hasSelection = lineItems.CurrentRow?.Tag is PurchaseOrderItemDraft;
            editItem.Enabled = hasSelection;
            removeItem.Enabled = hasSelection;
        }

        private void SaveOrder(bool isDraft)
        {
            if (!(supplier.SelectedValue is int supplierId))
            {
                MessageBox.Show(this, "Select a supplier.", "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplier.Focus();
                return;
            }
            var orderItems = GetOrderItems();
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
            var orderItems = GetOrderItems();
            itemsValue.Text = orderItems.Count.ToString(CultureInfo.CurrentCulture);
            quantityValue.Text = orderItems.Sum(item => (long)item.Quantity).ToString(CultureInfo.CurrentCulture);
            subtotalValue.Text = orderItems.Sum(item => item.LineTotal).ToString("C2", Peso.Culture);
            UpdateLineActions();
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
            roundedCorners.SetCornerRadius(draftBadge, 10);
            roundedCorners.SetCornerRadius(saveDraft, 8);
            roundedCorners.SetCornerRadius(addItem, 8);
            roundedCorners.SetCornerRadius(editItem, 8);
            roundedCorners.SetCornerRadius(removeItem, 8);
            roundedCorners.SetCornerRadius(lineItemsCard, 12);
            roundedCorners.SetCornerRadius(lineItems, 12);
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
