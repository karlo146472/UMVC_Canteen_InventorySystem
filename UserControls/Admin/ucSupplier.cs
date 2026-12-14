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
        private bool rebuildingSupplierFilter;

        public ucSupplier()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search suppliers by name or email");
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            supplierList = CanteenStore.SupplierDirectory();
            orderFilter.Items.Clear();
            orderFilter.Items.AddRange(new object[] { "All statuses", "Draft", "Pending", "Received", "Cancelled" });
            orders.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "orderDetails", HeaderText = "Details", Text = "View",
                UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            suppliers.Columns.Add("supplierStatus", "Status");
            suppliers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "supplierDetails", HeaderText = "Details", Text = "View / edit",
                UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            suppliers.CellContentClick += OpenSupplierDetails;
            orders.CellContentClick += OpenOrderDetails;
            orders.AccessibleDescription = "Use View to see order details and available actions.";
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

        private void OpenAddSupplier(object sender, EventArgs e) => EditSupplier(null);

        private void OpenSupplierDetails(object sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex >= 0 && args.ColumnIndex == suppliers.Columns["supplierDetails"].Index &&
                suppliers.Rows[args.RowIndex].Tag is DataRow row)
                EditSupplier(row);
        }

        private void EditSupplier(DataRow supplier)
        {
            Form owner = FindForm();
            if (owner == null) return;
            using (var dialog = supplier == null ? new AddSupplierDialog() : new AddSupplierDialog(supplier))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK) return;
                try
                {
                    if (supplier == null)
                        CanteenStore.CreateSupplier(dialog.SupplierName, dialog.ContactPerson, dialog.SupplierAddress,
                            dialog.EmailAddress, dialog.PhoneNumber, dialog.SupplierActive);
                    else
                        CanteenStore.UpdateSupplier((int)supplier["SupplierID"], dialog.SupplierName, dialog.ContactPerson,
                            dialog.SupplierAddress, dialog.EmailAddress, dialog.PhoneNumber, dialog.SupplierActive);
                    supplierList = CanteenStore.SupplierDirectory();
                    RefreshSuppliers();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, exception.Message, "Save supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void OpenPurchaseOrder(object sender, EventArgs e)
        {
            Form owner = FindForm();
            if (owner == null)
                return;

            var saved = PurchaseOrderEditor.ShowModal(owner, "Back to Suppliers");
            createOrder.Focus();
            if (saved == null)
                return;

            RefreshOrders();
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
                int index = suppliers.Rows.Add(row["SupplierID"], name, row["ContactPerson"], row["Address"], row["Email"],
                    row["Phone"], Convert.ToBoolean(row["IsActive"]) ? "Active" : "Inactive");
                suppliers.Rows[index].Tag = row;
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
                string status = DisplayStatus((string)order["Status"]);
                if (filter != null && filter != "All statuses" && filter != status) continue;
                int index = orders.Rows.Add(order["OrderNumber"], order["SupplierName"], CanteenStore.LocalDate(order["OrderDate"]).ToString("dd MMM yyyy"),
                    order.IsNull("ExpectedDate") ? "—" : ((DateTime)order["ExpectedDate"]).ToString("dd MMM yyyy"),
                    status, ((decimal)order["Total"]).ToString("C2", Peso.Culture));
                orders.Rows[index].Tag = order;
            }
        }

        internal static string DisplayStatus(string status) =>
            status == "Ordered" ? "Pending" : status == "Closed" ? "Received" : status;

        private void OpenOrderDetails(object sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0 || args.ColumnIndex != orders.Columns["orderDetails"].Index ||
                !(orders.Rows[args.RowIndex].Tag is DataRow order)) return;

            try
            {
                int id = (int)order["PurchaseOrderID"];
                var headers = CanteenStore.OrderHeader(id);
                if (headers.Rows.Count == 0) throw new InvalidOperationException("This order no longer exists.");
                var header = headers.Rows[0];
                var items = CanteenStore.OrderItems(id);
                var receipts = CanteenStore.OrderReceipts(id);
                string status = (string)header["Status"];
                using (var dialog = NewOrderDialog("Purchase order " + header["PurchaseOrderNumber"], 840, 525))
                {
                    var tabs = new TabControl { Dock = DockStyle.Fill };
                    var details = OrderGrid("Product", "Code", "Ordered", "Unit cost", "Subtotal");
                    foreach (DataRow item in items.Rows)
                        details.Rows.Add(item["ProductName"], item["ProductCode"],
                            ProductUnits.FormatStockQuantity((int)item["QuantityOrdered"], item["UnitOfMeasurementSnapshot"] as string),
                            Money(item["UnitCost"]), Money(item["LineTotal"]));
                    AddOrderTab(tabs, "Order items", details);

                    var history = OrderGrid("Received", "Received by", "Product", "Quantity");
                    foreach (DataRow receipt in receipts.Rows)
                        history.Rows.Add(CanteenStore.LocalDate(receipt["RecordedAt"]).ToString("g"), receipt["FullName"],
                            receipt["ProductName"], ProductUnits.FormatStockQuantity((int)receipt["QuantityChange"],
                                receipt["UnitOfMeasurementSnapshot"] as string));
                    AddOrderTab(tabs, "Receiving history", history);

                    var summary = new TextBox
                    {
                        Dock = DockStyle.Top, Height = 141, ReadOnly = true, Multiline = true,
                        ScrollBars = ScrollBars.Vertical, BackColor = UiTheme.MainBackground,
                        Text = DisplayStatus(status) + "  ·  " + header["SupplierName"] +
                            Environment.NewLine + "Contact: " + header["ContactPerson"] + "  " + header["Phone"] + "  " + header["Email"] +
                            Environment.NewLine + "Address: " + header["Address"] +
                            Environment.NewLine + "Created: " + CanteenStore.LocalDate(header["CreatedAt"]).ToString("g") + " by " + header["CreatedBy"] +
                            "   Expected: " + (header.IsNull("ExpectedDeliveryDate") ? "—" : Convert.ToDateTime(header["ExpectedDeliveryDate"]).ToString("d")) +
                            Environment.NewLine + "Notes: " + header["Notes"] +
                            Environment.NewLine + "Order total: " + Money(items.Rows.Cast<DataRow>().Sum(item => Convert.ToDecimal(item["LineTotal"]))) +
                            (status == "Ordered" ? Environment.NewLine + "Only confirmed receipts increase inventory." : string.Empty)
                    };
                    var buttons = OrderButtons();
                    var close = OrderButton(buttons, "Close", false, (s, e) => dialog.Close());
                    close.DialogResult = DialogResult.Cancel;
                    dialog.CancelButton = close;
                    OrderButton(buttons, "Export items", false, (s, e) => ReceiptPrinter.ExportGrid(dialog,
                        Convert.ToString(header["PurchaseOrderNumber"]), details));
                    if (status == "Ordered")
                        OrderButton(buttons, "Receive items", true, (s, e) =>
                        {
                            if (ReceiveItems(dialog, id, Convert.ToString(header["PurchaseOrderNumber"]))) dialog.Close();
                        });
                    if (status == "Draft")
                        OrderButton(buttons, "Submit order", true, (s, e) => ChangeStatus(dialog, id, true));
                    if (status == "Draft" || (status == "Ordered" && receipts.Rows.Count == 0))
                        OrderButton(buttons, "Cancel order", false, (s, e) => ChangeStatus(dialog, id, false));
                    dialog.Controls.Add(tabs);
                    dialog.Controls.Add(buttons);
                    dialog.Controls.Add(summary);
                    dialog.ShowDialog(FindForm());
                }
                RefreshOrders();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Purchase order details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ChangeStatus(Form owner, int order, bool submit)
        {
            if (MessageBox.Show(owner, submit ? "Submit this draft as a pending order?" : "Cancel this purchase order?",
                "Purchase order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                CanteenStore.ChangeOrderStatus(order, submit);
                owner.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(owner, exception.Message, "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static bool ReceiveItems(Form owner, int orderId, string number)
        {
            var lines = CanteenStore.OrderDeliveryPreview(orderId);
            var outstanding = new Dictionary<int, int>();
            using (var dialog = NewOrderDialog("Receive items · " + number, 650, 390))
            {
                var items = OrderGrid("Product", "Outstanding quantity", "Received now");
                items.ReadOnly = false;
                items.Columns[0].ReadOnly = items.Columns[1].ReadOnly = true;
                items.Columns[2].DefaultCellStyle.BackColor = UiTheme.MainBackground;
                foreach (DataRow line in lines.Rows)
                {
                    int remaining = CanteenStore.OutstandingOrderQuantity(line);
                    if (remaining <= 0) continue;
                    int lineId = (int)line["PurchaseOrderItemID"];
                    outstanding.Add(lineId, remaining);
                    int index = items.Rows.Add(line["ProductName"], ProductUnits.FormatStockQuantity(remaining,
                        line["UnitOfMeasurementSnapshot"] as string), "0");
                    items.Rows[index].Tag = lineId;
                }

                var prompt = new Label
                {
                    Text = outstanding.Count == 0 ? "There are no outstanding items." :
                        "Enter the actual quantity received for each item. Leave other items at zero.",
                    Dock = DockStyle.Top, Height = 40
                };
                var buttons = OrderButtons();
                var cancel = OrderButton(buttons, "Cancel", false, (s, e) => dialog.Close());
                cancel.DialogResult = DialogResult.Cancel;
                dialog.CancelButton = cancel;
                var receive = OrderButton(buttons, "Confirm receipt", true, (s, e) =>
                {
                    items.EndEdit();
                    var quantities = new Dictionary<int, int>();
                    foreach (DataGridViewRow row in items.Rows)
                    {
                        int lineId = (int)row.Tag;
                        if (!int.TryParse(Convert.ToString(row.Cells[2].Value), out int quantity) ||
                            quantity < 0 || quantity > outstanding[lineId])
                        {
                            MessageBox.Show(dialog, "Enter a whole quantity from zero to the outstanding amount.",
                                "Receive items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            items.CurrentCell = row.Cells[2];
                            return;
                        }
                        if (quantity > 0) quantities.Add(lineId, quantity);
                    }
                    try
                    {
                        bool completed = CanteenStore.ReceiveOrderItems(orderId, quantities, outstanding);
                        MessageBox.Show(dialog, completed ? "Receipt recorded. The order is fully received and stock has been updated." :
                            "Receipt recorded. Stock has been updated and outstanding items remain pending.",
                            "Receive items", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dialog.DialogResult = DialogResult.OK;
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(dialog, exception.Message, "Receive items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                });
                receive.Enabled = outstanding.Count > 0;
                dialog.Controls.Add(items);
                dialog.Controls.Add(buttons);
                dialog.Controls.Add(prompt);
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        internal static void ShowPurchasingReport(Form owner)
        {
            try
            {
                using (var dialog = NewOrderDialog("Purchasing and receiving report", 920, 520))
                {
                    var tabs = new TabControl { Dock = DockStyle.Fill };
                    var orders = OrderGrid("Order", "Supplier", "Created", "Status", "Total");
                    foreach (DataRow order in CanteenStore.Orders().Rows)
                        orders.Rows.Add(order["OrderNumber"], order["SupplierName"], CanteenStore.LocalDate(order["OrderDate"]).ToString("g"),
                            DisplayStatus((string)order["Status"]), Money(order["Total"]));
                    AddOrderTab(tabs, "Purchase orders", orders);
                    var receipts = OrderGrid("Order", "Supplier", "Received", "Received by", "Product", "Quantity");
                    foreach (DataRow line in CanteenStore.ReceivingReport().Rows)
                        receipts.Rows.Add(line["PurchaseOrderNumber"], line["SupplierName"],
                            CanteenStore.LocalDate(line["RecordedAt"]).ToString("g"), line["FullName"], line["ProductName"],
                            ProductUnits.FormatStockQuantity((int)line["QuantityChange"], line["UnitOfMeasurementSnapshot"] as string));
                    AddOrderTab(tabs, "Receiving history", receipts);

                    var buttons = OrderButtons();
                    var close = OrderButton(buttons, "Close", false, (s, e) => dialog.Close());
                    close.DialogResult = DialogResult.Cancel;
                    dialog.CancelButton = close;
                    OrderButton(buttons, "Export current tab", true, (s, e) =>
                    {
                        bool viewingOrders = tabs.SelectedIndex == 0;
                        ReceiptPrinter.ExportGrid(dialog, viewingOrders ? "purchase-orders" : "receiving-history",
                            viewingOrders ? orders : receipts);
                    });
                    dialog.Controls.Add(tabs);
                    dialog.Controls.Add(buttons);
                    dialog.ShowDialog(owner);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(owner, exception.Message, "Purchasing report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string Money(object amount) => Convert.ToDecimal(amount).ToString("C2", Peso.Culture);

        private static Form NewOrderDialog(string title, int width, int height) => new Form
        {
            Text = title, StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false,
            ClientSize = new Size(width, height), MinimumSize = new Size(530, 320),
            BackColor = UiTheme.MainBackground, ForeColor = UiTheme.PrimaryDark,
            Padding = new Padding(16), Font = new Font("Segoe UI", 10F)
        };

        private static DataGridView OrderGrid(params string[] headers)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            foreach (string heading in headers) grid.Columns.Add(heading, heading);
            return grid;
        }

        private static void AddOrderTab(TabControl tabs, string title, DataGridView grid)
        {
            var tab = new TabPage(title);
            tab.Controls.Add(grid);
            tabs.TabPages.Add(tab);
        }

        private static FlowLayoutPanel OrderButtons() => new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 53, FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false, Padding = new Padding(0, 10, 0, 0)
        };

        private static Button OrderButton(FlowLayoutPanel buttons, string text, bool primary, EventHandler click)
        {
            var button = new Button
            {
                Text = text, AutoSize = true, Height = 34, Padding = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat, BackColor = primary ? UiTheme.PrimaryYellow : Color.White
            };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            button.Click += click;
            buttons.Controls.Add(button);
            return button;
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
