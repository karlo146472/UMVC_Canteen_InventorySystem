using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PurchaseOrderEditor : UserControl
    {
        private bool updatingSummary;
        public PurchaseOrderEditor()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(supplier, "Select supplier");
            ResizeSurface(this, EventArgs.Empty);
            lineItems.CellValueChanged += (sender, args) => UpdateSummary();
            lineItems.RowsRemoved += (sender, args) => UpdateSummary();
            lineItems.CellEndEdit += (sender, args) => UpdateSummary();
            saveDraft.Click += (sender, args) => SaveOrder(true);
            send.Click += (sender, args) => SaveOrder(false);
        }

        internal event EventHandler CancelRequested;
        internal event EventHandler<PurchaseOrderSavedEventArgs> OrderSaved;

        internal void LoadSuppliers(IEnumerable<string> names)
        {
            supplier.Items.Clear();
            supplier.Items.AddRange(names.Cast<object>().ToArray());
            if (supplier.Items.Count > 0) supplier.SelectedIndex = 0;
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(925, viewport.ClientSize.Width);
        }

        private void GoBack(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AddLineItem(object sender, EventArgs e)
        {
            int rowIndex = lineItems.Rows.Add();
            lineItems.CurrentCell = lineItems.Rows[rowIndex].Cells[lineItemsProduct.Index];
            lineItems.Focus();
            lineItems.BeginEdit(true);
        }

        private void SaveOrder(bool isDraft)
        {
            if (supplier.SelectedItem == null)
            {
                MessageBox.Show(this, "Select a supplier.", "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplier.Focus();
                return;
            }
            if (lineItems.IsCurrentCellInEditMode) lineItems.EndEdit();
            var populatedRows = lineItems.Rows.Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow && !string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[lineItemsProduct.Index].Value))).ToList();
            if (populatedRows.Count == 0)
            {
                MessageBox.Show(this, "Add at least one product to the purchase order.", "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            foreach (DataGridViewRow row in populatedRows)
            {
                int orderQuantity;
                decimal unitCost;
                if (!int.TryParse(Convert.ToString(row.Cells[lineItemsOrderqty.Index].Value), out orderQuantity) || orderQuantity <= 0 ||
                    !decimal.TryParse(Convert.ToString(row.Cells[lineItemsUnitcost.Index].Value), NumberStyles.Currency,
                        CultureInfo.CurrentCulture, out unitCost) || unitCost < 0)
                {
                    MessageBox.Show(this, "Enter a product, a positive order quantity, and a valid unit cost for each line.",
                        "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lineItems.CurrentCell = row.Cells[lineItemsOrderqty.Index];
                    lineItems.Focus();
                    return;
                }
                row.Cells[lineItemsLinetotal.Index].Value = (orderQuantity * unitCost).ToString("C2");
                total += orderQuantity * unitCost;
            }

            string number = string.IsNullOrWhiteSpace(draftNumber.Text) ? "PO-" + DateTime.Now.ToString("MMddHHmm") : draftNumber.Text.Trim();
            OrderSaved?.Invoke(this, new PurchaseOrderSavedEventArgs(number, Convert.ToString(supplier.SelectedItem),
                expectedDelivery.Checked ? expectedDelivery.Value.Date : DateTime.Today.AddDays(7), total, isDraft));
        }

        private void UpdateSummary()
        {
            if (lineItems == null || updatingSummary) return;
            updatingSummary = true;
            try
            {
            int itemCount = 0;
            int totalQuantity = 0;
            decimal total = 0;
            foreach (DataGridViewRow row in lineItems.Rows)
            {
                if (row.IsNewRow || string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[lineItemsProduct.Index].Value))) continue;
                int qty;
                decimal cost;
                if (!int.TryParse(Convert.ToString(row.Cells[lineItemsOrderqty.Index].Value), out qty)) qty = 0;
                if (!decimal.TryParse(Convert.ToString(row.Cells[lineItemsUnitcost.Index].Value), NumberStyles.Currency,
                    CultureInfo.CurrentCulture, out cost)) cost = 0;
                itemCount++;
                totalQuantity += qty;
                total += qty * cost;
                row.Cells[lineItemsLinetotal.Index].Value = (qty * cost).ToString("C2");
            }
            itemsValue.Text = itemCount.ToString();
            quantityValue.Text = totalQuantity.ToString();
            subtotalValue.Text = total.ToString("C2");
            }
            finally
            {
                updatingSummary = false;
            }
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
