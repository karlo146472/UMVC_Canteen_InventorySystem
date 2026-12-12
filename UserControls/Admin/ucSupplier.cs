using System;
using System.Drawing;
using System.Data;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucSupplier : UserControl
    {
        private DataTable supplierList;
        private PurchaseOrderEditor editor;
        private bool rebuildingSupplierFilter;

        public ucSupplier()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search suppliers by name or email");
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            supplierList = CanteenStore.Suppliers();
            orderFilter.Items.Clear();
            orderFilter.Items.AddRange(new object[] { "All statuses", "Draft", "Ordered", "Closed", "Cancelled" });
            orders.CellDoubleClick += ReceiveOrder;
            orders.AccessibleDescription = "Double-click an outstanding order to record its delivery.";
            supplierFilter.SelectedIndex = 0;
            orderFilter.SelectedIndex = 0;
            search.TextChanged += (sender, args) => RefreshSuppliers();
            supplierFilter.SelectedIndexChanged += (sender, args) => { if (!rebuildingSupplierFilter) RefreshSuppliers(); };
            orderFilter.SelectedIndexChanged += (sender, args) => RefreshOrders();
            RefreshSuppliers();
            RefreshOrders();
            ResizeSurface(this, EventArgs.Empty);
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(880, viewport.ClientSize.Width);
        }

        private void OpenAddSupplier(object sender, EventArgs e)
        {
            Form owner = FindForm();
            if (owner == null)
                return;

            using (var shade = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = owner.RectangleToScreen(owner.ClientRectangle),
                BackColor = Color.Black,
                Opacity = 0.4
            })
            using (var dialog = new AddSupplierDialog())
            {
                shade.Show(owner);
                if (dialog.ShowDialog(shade) == DialogResult.OK)
                {
                    try
                    {
                        CanteenStore.CreateSupplier(dialog.SupplierName, dialog.ContactPerson,
                            dialog.SupplierAddress, dialog.EmailAddress, dialog.PhoneNumber);
                        supplierList = CanteenStore.Suppliers();
                        RefreshSuppliers();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(owner, exception.Message, "Save supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            owner.Activate();
            addSupplier.Focus();
        }

        private void OpenPurchaseOrder(object sender, EventArgs e)
        {
            editor = new PurchaseOrderEditor { Dock = DockStyle.Fill };
            editor.CancelRequested += ClosePurchaseOrder;
            editor.OrderSaved += SaveOrder;
            viewport.Visible = false;
            Controls.Add(editor);
            editor.Focus();
        }

        private void ClosePurchaseOrder(object sender, EventArgs e)
        {
            if (editor == null) return;
            editor.Dispose();
            editor = null;
            viewport.Visible = true;
            createOrder.Focus();
        }

        private void SaveOrder(object sender, PurchaseOrderSavedEventArgs e)
        {
            RefreshOrders();
            ClosePurchaseOrder(sender, EventArgs.Empty);
            MessageBox.Show(this, e.IsDraft ? "Purchase order draft saved." : "Purchase order created.",
                "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshSuppliers()
        {
            if (suppliers == null || search == null) return;
            string query = search.Text.Trim();
            string filter = supplierFilter.SelectedItem as string;
            suppliers.Rows.Clear();
            foreach (DataRow row in supplierList.Rows)
            {
                string name = (string)row["SupplierName"];
                if (filter != null && filter != "All suppliers" && filter != name) continue;
                if (name.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0 && Convert.ToString(row["Email"]).IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;
                suppliers.Rows.Add(name, row["ContactPerson"], row["Address"], row["Email"], row["Phone"]);
            }

            object selected = supplierFilter.SelectedItem;
            rebuildingSupplierFilter = true;
            supplierFilter.BeginUpdate();
            supplierFilter.Items.Clear();
            supplierFilter.Items.Add("All suppliers");
            foreach (string name in supplierList.Rows.Cast<DataRow>().Select(row => (string)row["SupplierName"]).Distinct()) supplierFilter.Items.Add(name);
            supplierFilter.SelectedItem = selected != null && supplierFilter.Items.Contains(selected) ? selected : "All suppliers";
            supplierFilter.EndUpdate();
            rebuildingSupplierFilter = false;
        }

        private void RefreshOrders()
        {
            if (orders == null) return;
            string filter = orderFilter.SelectedItem as string;
            orders.Rows.Clear();
            foreach (DataRow order in CanteenStore.Orders().Rows)
            {
                if (filter != null && filter != "All statuses" && filter != (string)order["Status"]) continue;
                int index = orders.Rows.Add(order["OrderNumber"], order["SupplierName"], CanteenStore.LocalDate(order["OrderDate"]).ToString("dd MMM yyyy"),
                    order.IsNull("ExpectedDate") ? "—" : ((DateTime)order["ExpectedDate"]).ToString("dd MMM yyyy"),
                    order["Status"], ((decimal)order["Total"]).ToString("C2", Peso.Culture));
                orders.Rows[index].Tag = order;
            }
        }

        private void ReceiveOrder(object sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0 || !(orders.Rows[args.RowIndex].Tag is DataRow row)) return;
            string status = (string)row["Status"];
            if (status != "Ordered") return;
            if (MessageBox.Show(this, "Record all outstanding items on " + row["OrderNumber"] + " as received?",
                "Receive purchase order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                CanteenStore.ReceiveOrder((int)row["PurchaseOrderID"]);
                RefreshOrders();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Receive purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(addSupplier, 8);
            roundedCorners.SetCornerRadius(createOrder, 8);
            roundedCorners.SetCornerRadius(searchBox, 8);
            roundedCorners.SetCornerRadius(supplierFilterBox, 8);
            roundedCorners.SetCornerRadius(suppliersCard, 12);
            roundedCorners.SetCornerRadius(suppliers, 12);
            roundedCorners.SetCornerRadius(orderFilterBox, 8);
            roundedCorners.SetCornerRadius(ordersCard, 12);
            roundedCorners.SetCornerRadius(orders, 12);
        }
    }
}
