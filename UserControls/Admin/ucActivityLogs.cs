using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucActivityLogs : UserControl
    {
        private ActivityEntry[] entries = Array.Empty<ActivityEntry>();
        private int currentPage;
        private bool loaded;
        private bool settingFilters;

        public ucActivityLogs()
        {
            InitializeComponent();
            InventoryInputHint.Set(searchInput, "Search by user, description, module or activity", true);
            metricHints.SetToolTip(totalCard, "All recorded activities.");
            metricHints.SetToolTip(todayCard, "All activities recorded today.");
            metricHints.SetToolTip(activeCard, "Distinct accounts in the current results.");
            metricHints.SetToolTip(criticalCard, "Voids, refunds, manager PIN changes and product price changes in the current results.");

            dateFilter.Items.AddRange(new object[] { "All dates", "Today", "Last 7 days", "Last 30 days", "Custom date range" });
            pageSize.Items.AddRange(new object[] { 10, 25, 50 });
            dateFilter.SelectedIndex = 0;
            pageSize.SelectedIndex = 0;
            SetOptions(moduleFilter, "All modules", Array.Empty<string>());
            SetOptions(typeFilter, "All activities", Array.Empty<string>());
            SetOptions(userFilter, "All users", Array.Empty<string>());
            previousPage.Enabled = nextPage.Enabled = false;
            clearFilters.Enabled = filterCard.Enabled = false;

            viewport.SizeChanged += (sender, args) => ResizeSurface();
            searchInput.TextChanged += ResetPage;
            moduleFilter.SelectedIndexChanged += ResetPage;
            typeFilter.SelectedIndexChanged += ResetPage;
            userFilter.SelectedIndexChanged += ResetPage;
            dateFilter.SelectedIndexChanged += (sender, args) =>
            {
                bool custom = dateFilter.SelectedIndex == 4;
                fromLabel.Visible = toLabel.Visible = dateFrom.Visible = dateTo.Visible = custom;
                ResetPage(sender, args);
            };
            dateFrom.ValueChanged += ResetPage;
            dateTo.ValueChanged += ResetPage;
            pageSize.SelectedIndexChanged += ResetPage;
            clearFilters.Click += ClearFilters;
            previousPage.Click += (sender, args) => { currentPage--; RefreshGrid(); };
            nextPage.Click += (sender, args) => { currentPage++; RefreshGrid(); };
            dataGridView1.CellContentClick += ViewDetails;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (loaded || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            loaded = true;
            ResizeSurface();
            try
            {
                var records = await Task.Run(CanteenStore.Activity);
                if (!IsDisposed && !Disposing)
                    LoadRecords(records);
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                    tableState.Text = "Activity logs could not be loaded. Reopen Activity Logs to try again.";
            }
        }

        private void ResizeSurface()
        {
            surface.Size = new Size(
                Math.Max(LogicalToDeviceUnits(920), viewport.ClientSize.Width),
                Math.Max(LogicalToDeviceUnits(664), viewport.ClientSize.Height));
        }

        private void LoadRecords(DataTable records)
        {
            entries = records.Rows.Cast<DataRow>().Select(row => new ActivityEntry(row)).ToArray();
            settingFilters = true;
            SetOptions(moduleFilter, "All modules", entries.Select(entry => entry.Module));
            SetOptions(typeFilter, "All activities", entries.Select(entry => entry.Type));
            SetOptions(userFilter, "All users", entries.Select(entry => entry.Account));
            dateFrom.Value = DateTime.Today.AddDays(-6);
            dateTo.Value = DateTime.Today;
            settingFilters = false;
            totalValue.Text = entries.Length.ToString("N0");
            todayValue.Text = entries.Count(entry => entry.Timestamp.Date == DateTime.Today).ToString("N0");
            clearFilters.Enabled = filterCard.Enabled = true;
            RefreshGrid();
        }

        private static void SetOptions(ComboBox filter, string all, IEnumerable<string> values)
        {
            filter.Items.Clear();
            filter.Items.Add(all);
            filter.Items.AddRange(values.Where(value => value.Length > 0).Distinct()
                .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase).ToArray());
            filter.SelectedIndex = 0;
        }

        private void ClearFilters(object sender, EventArgs e)
        {
            settingFilters = true;
            searchInput.Clear();
            moduleFilter.SelectedIndex = typeFilter.SelectedIndex = userFilter.SelectedIndex = dateFilter.SelectedIndex = 0;
            dateFrom.Value = DateTime.Today.AddDays(-6);
            dateTo.Value = DateTime.Today;
            settingFilters = false;
            ResetPage(sender, e);
        }

        private void ResetPage(object sender, EventArgs e)
        {
            if (settingFilters)
                return;
            currentPage = 0;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            string query = searchInput.Text.Trim();
            DateTime today = DateTime.Today;
            DateTime firstDay = DateTime.MinValue;
            DateTime lastDay = DateTime.MaxValue;
            switch (dateFilter.SelectedIndex)
            {
                case 1: firstDay = lastDay = today; break;
                case 2: firstDay = today.AddDays(-6); lastDay = today; break;
                case 3: firstDay = today.AddDays(-29); lastDay = today; break;
                case 4: firstDay = dateFrom.Value.Date; lastDay = dateTo.Value.Date; break;
            }

            var matches = entries.Where(entry =>
                entry.Timestamp.Date >= firstDay && entry.Timestamp.Date <= lastDay &&
                Matches(moduleFilter, entry.Module) && Matches(typeFilter, entry.Type) && Matches(userFilter, entry.Account) &&
                (query.Length == 0 || Contains(entry.Account, query) || Contains(entry.Module, query) ||
                 Contains(entry.Type, query) || Contains(entry.Action, query) || Contains(entry.Details, query))).ToArray();

            activeValue.Text = matches.Select(entry => entry.ActorId).Distinct().Count().ToString("N0");
            criticalValue.Text = matches.Count(entry => entry.IsCritical).ToString("N0");

            int size = pageSize.SelectedItem is int selectedSize ? selectedSize : 10;
            int pages = Math.Max(1, (matches.Length + size - 1) / size);
            currentPage = Math.Max(0, Math.Min(currentPage, pages - 1));
            int start = currentPage * size;
            dataGridView1.Rows.Clear();
            foreach (var entry in matches.Skip(start).Take(size))
            {
                int index = dataGridView1.Rows.Add(entry.Timestamp.ToString("dd MMM yyyy  HH:mm"), entry.UserName,
                    entry.Role, entry.Module, entry.Type, entry.Description);
                var row = dataGridView1.Rows[index];
                row.Tag = entry;
                row.Cells[dgvDescription.Index].ToolTipText = entry.Description;
                ApplyActivityStyle(row.Cells[dgvActivity.Index], entry.Type);
            }
            dataGridView1.ClearSelection();

            bool hasResults = matches.Length != 0;
            tableState.Text = firstDay > lastDay
                ? "Choose an end date on or after the start date."
                : "No activities found\r\n\r\nTry adjusting your search or filters to find the activity you're looking for.";
            tableState.Visible = !hasResults;
            dataGridView1.Visible = hasResults;
            recordsShown.Text = hasResults
                ? $"Showing {start + 1:N0}–{Math.Min(start + size, matches.Length):N0} of {matches.Length:N0} activities"
                : "Showing 0 activities";
            pageIndicator.Text = $"Page {currentPage + 1} of {pages}";
            previousPage.Enabled = currentPage > 0;
            nextPage.Enabled = currentPage + 1 < pages;
        }

        private static bool Matches(ComboBox filter, string value) =>
            filter.SelectedIndex <= 0 || string.Equals(filter.Text, value, StringComparison.OrdinalIgnoreCase);

        private static bool Contains(string value, string query) =>
            value.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;

        private static void ApplyActivityStyle(DataGridViewCell cell, string type)
        {
            Color foreground;
            Color background;
            switch (type)
            {
                case "Create":
                case "Stock In":
                    foreground = Color.FromArgb(32, 91, 65); background = Color.FromArgb(231, 244, 235); break;
                case "Update":
                case "Stock Adjustment":
                    foreground = Color.FromArgb(40, 80, 128); background = Color.FromArgb(233, 240, 250); break;
                case "Void":
                    foreground = Color.FromArgb(136, 47, 51); background = Color.FromArgb(249, 234, 234); break;
                case "Login":
                    foreground = Color.FromArgb(91, 59, 125); background = Color.FromArgb(242, 234, 249); break;
                case "Stock Out":
                case "Refund":
                    foreground = UiTheme.AccentBrown; background = Color.FromArgb(253, 240, 224); break;
                default:
                    foreground = UiTheme.MutedBrown; background = UiTheme.MainBackground; break;
            }
            cell.Style.ForeColor = cell.Style.SelectionForeColor = foreground;
            cell.Style.BackColor = cell.Style.SelectionBackColor = background;
        }

        private void ViewDetails(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvDetails.Index ||
                !(dataGridView1.Rows[e.RowIndex].Tag is ActivityEntry entry))
                return;

            using (var dialog = new ActivityDetailsDialog(entry.GetDetailText()))
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
        }

        private sealed class ActivityEntry
        {
            internal ActivityEntry(DataRow record)
            {
                Id = Convert.ToString(record["AuditLogID"]);
                ActorId = Convert.ToString(record["ActorUserID"]);
                UserName = Convert.ToString(record["Name"]);
                string username = Convert.ToString(record["Username"]);
                Account = username.Length == 0 ? UserName : $"{UserName} ({username})";
                Role = FormatRole(Convert.ToString(record["RoleName"]));
                Timestamp = CanteenStore.LocalDate(record["LoggedAt"]);
                Action = Convert.ToString(record["Action"]);
                Details = Convert.ToString(record["Details"]);
                TargetType = Convert.ToString(record["TargetType"]);
                TargetId = Convert.ToString(record["TargetID"]);
                (Module, Type) = Classify(Action);
            }

            internal string Id { get; }
            internal string ActorId { get; }
            internal string UserName { get; }
            internal string Account { get; }
            internal string Role { get; }
            internal DateTime Timestamp { get; }
            internal string Action { get; }
            internal string Details { get; }
            internal string TargetType { get; }
            internal string TargetId { get; }
            internal string Module { get; }
            internal string Type { get; }
            internal string Description => Details.Length == 0 ? Action : $"{Action} · {Details}";
            internal bool IsCritical => Type == "Void" || Type == "Refund" ||
                Action == "Manager PIN updated" || Action == "Product price changed";

            private static string FormatRole(string role)
            {
                switch (role)
                {
                    case CanteenStore.Admin: return "Admin / Manager";
                    case CanteenStore.Clerk: return "Inventory Clerk";
                    default: return role;
                }
            }

            private static (string Module, string Type) Classify(string action)
            {
                switch (action)
                {
                    case "Sign in": return ("Accounts", "Login");
                    case "User created": return ("Users", "Create");
                    case "Manager PIN updated": return ("Users", "Update");
                    case "Product created":
                    case "Product category created": return ("Inventory", "Create");
                    case "Product updated":
                    case "Product price changed": return ("Inventory", "Update");
                    case "Stock StockIn": return ("Inventory", "Stock In");
                    case "Stock StockOut": return ("Inventory", "Stock Out");
                    case "Stock Adjustment": return ("Inventory", "Stock Adjustment");
                    case "Supplier created":
                    case "Purchase order created": return ("Suppliers", "Create");
                    case "Purchase order received": return ("Suppliers", "Receive");
                    case "Sale voided":
                    case "Sale item voided": return ("POS", "Void");
                    case "Refund requested":
                    case "Refund processed": return ("POS", "Refund");
                    case "Sale completed": return ("POS", "Sale");
                    default: return ("Other", action);
                }
            }

            internal string GetDetailText()
            {
                var lines = new List<string>
                {
                    $"Activity ID: {Id}", $"Date & time: {Timestamp:dd MMM yyyy  HH:mm:ss}",
                    $"User: {Account}"
                };
                if (Role.Length > 0) lines.Add($"Account role: {Role}");
                lines.Add($"Module: {Module}");
                lines.Add($"Activity type: {Type}");
                if (TargetType.Length > 0) lines.Add($"Target type: {TargetType}");
                if (TargetId.Length > 0) lines.Add($"Target ID: {TargetId}");
                lines.Add("");
                lines.Add(Action);
                if (Details.Length > 0) lines.Add(Details);
                return string.Join(Environment.NewLine, lines);
            }
        }
    }
}
