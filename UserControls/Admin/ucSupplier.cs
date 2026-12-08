using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucSupplier : UserControl
    {
        private static readonly List<SupplierSample> SupplierSamples = CreateSupplierSamples();
        private static readonly List<OrderSample> OrderSamples = CreateOrderSamples();
        private PurchaseOrderEditor editor;
        private bool rebuildingSupplierFilter;

        public ucSupplier()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search suppliers by name or email");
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
                    string name = dialog.SupplierName;
                    if (SupplierSamples.Any(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show(owner, "A supplier with this name already exists.", "Supplier already exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        SupplierSamples.Add(new SupplierSample
                        {
                            Name = name,
                            Code = string.IsNullOrWhiteSpace(dialog.SupplierCode) ? "SUP-" + (SupplierSamples.Count + 1).ToString("000") : dialog.SupplierCode,
                            Contact = dialog.ContactPerson,
                            Address = dialog.SupplierAddress,
                            Email = dialog.EmailAddress,
                            Phone = dialog.PhoneNumber
                        });
                        RefreshSuppliers();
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
            editor.LoadSuppliers(SupplierSamples.Select(item => item.Name));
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
            OrderSamples.Insert(0, new OrderSample
            {
                Number = e.OrderNumber,
                Supplier = e.Supplier,
                Created = DateTime.Now.ToString("dd MMM yyyy"),
                Expected = e.ExpectedDate.ToString("dd MMM yyyy"),
                Status = e.IsDraft ? "Awaiting confirmation" : "Ordered",
                Total = e.Total
            });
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
            foreach (SupplierSample supplier in SupplierSamples.Where(item =>
                (filter == null || filter == "All suppliers" || item.Name == filter) &&
                (query.Length == 0 || item.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 item.Email.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)))
                suppliers.Rows.Add(supplier.Name, supplier.Contact, supplier.Address, supplier.Email, supplier.Phone);

            object selected = supplierFilter.SelectedItem;
            rebuildingSupplierFilter = true;
            supplierFilter.BeginUpdate();
            supplierFilter.Items.Clear();
            supplierFilter.Items.Add("All suppliers");
            foreach (string name in SupplierSamples.Select(item => item.Name).Distinct()) supplierFilter.Items.Add(name);
            supplierFilter.SelectedItem = selected != null && supplierFilter.Items.Contains(selected) ? selected : "All suppliers";
            supplierFilter.EndUpdate();
            rebuildingSupplierFilter = false;
        }

        private void RefreshOrders()
        {
            if (orders == null) return;
            string filter = orderFilter.SelectedItem as string;
            orders.Rows.Clear();
            foreach (OrderSample order in OrderSamples.Where(item => filter == null || filter == "All statuses" || item.Status == filter))
                orders.Rows.Add(order.Number, order.Supplier, order.Created, order.Expected, order.Status,
                    order.Total > 0 ? order.Total.ToString("C2") : "—");
        }

        private static List<SupplierSample> CreateSupplierSamples() => new List<SupplierSample>
        {
            new SupplierSample { Name = "Northline Foods", Code = "SUP-001", Contact = "Jamie Cruz", Address = "Quezon City", Email = "orders@northline.example", Phone = "0917 555 0101" },
            new SupplierSample { Name = "Daily Bakehouse", Code = "SUP-002", Contact = "Rina Lopez", Address = "Manila", Email = "hello@dailybakehouse.example", Phone = "0917 555 0102" }
        };

        private static List<OrderSample> CreateOrderSamples() => new List<OrderSample>
        {
            new OrderSample { Number = "PO-1048", Supplier = "Northline Foods", Created = "05 Dec 2026", Expected = "08 Dec 2026", Status = "Ordered", Total = 184.50m },
            new OrderSample { Number = "PO-1047", Supplier = "Daily Bakehouse", Created = "04 Dec 2026", Expected = "07 Dec 2026", Status = "Awaiting confirmation", Total = 76.00m },
            new OrderSample { Number = "PO-1046", Supplier = "Northline Foods", Created = "02 Dec 2026", Expected = "05 Dec 2026", Status = "Received", Total = 92.25m }
        };

        private sealed class SupplierSample
        {
            public string Name, Code, Contact, Address, Email, Phone;
        }

        private sealed class OrderSample
        {
            public string Number, Supplier, Created, Expected, Status;
            public decimal Total;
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
