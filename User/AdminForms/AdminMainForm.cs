using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.UserControls;
using UMVC_Canteen_InventorySystem.UserControls.Admin;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class AdminMainForm : Form
    {
        private readonly ucPointOfSalePreview.RegisterState posRegister = new ucPointOfSalePreview.RegisterState();
        public AdminMainForm()
        {
            InitializeComponent();

            if (CanteenStore.CurrentUser != null) lblProfileName.Text = CanteenStore.CurrentUser.Name;
            profileMenu.Items.Insert(0, new ToolStripMenuItem("Set manager PIN", null, SetManagerPin));
            ShowDashboard();

        }
#if DEBUG
        internal AdminMainForm(bool inventoryPreview)
        {
            if (!inventoryPreview)
                throw new ArgumentException("This constructor opens the inventory preview only.", nameof(inventoryPreview));

            InitializeComponent();
            Text += " · Inventory Preview";
            lblProfileName.Text = "Preview";
            // Keep the sidebar available while limiting this offline preview to sample inventory.
            foreach (var button in new[] { btnDashboard, btnPointOfSale, btnSupplier,
                btnSalesManagement, btnReportAnalysis, btnAdministration })
                button.Enabled = false;

            btnProfileDropdown.Enabled = false;
            pnlProfile.ContextMenuStrip = null;
            profileMenu.Enabled = false;
            pnlContent.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Select Inventory in the sidebar to view the sample data.",
                TextAlign = ContentAlignment.MiddleCenter
            });
        }
#endif

        private void SetManagerPin(object sender, EventArgs args)
        {
            using (var dialog = new ManagerPinDialog(CanteenStore.UpdateManagerPin))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    MessageBox.Show(this, "Your manager PIN has been saved.", "Manager PIN", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadUserControl(UserControl uc, string title = null, PageLayout layout = PageLayout.Table)
        {
            bool inventoryActive = uc is ucAdminInventoryPreview || uc is InventoryOverview || uc is InventoryProductEditor || uc is InventoryStockOperations;
            btnInventoryManagement.BackColor = inventoryActive ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnInventoryManagement.ForeColor = inventoryActive ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            btnInventoryManagement.Image = inventoryActive ? Properties.Resources.InventorySelected : Properties.Resources.AdminInventory;
            bool suppliersActive = uc is ucSupplier;
            btnSupplier.BackColor = suppliersActive ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnSupplier.ForeColor = suppliersActive ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            bool transactionsActive = uc is ucTransactionHistory;
            btnSalesManagement.BackColor = transactionsActive ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnSalesManagement.ForeColor = transactionsActive ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            bool reportsActive = uc is ucReportsAnalytics;
            btnReportAnalysis.BackColor = reportsActive ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnReportAnalysis.ForeColor = reportsActive ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            bool usersActive = uc is ucUserManagement;
            btnAdministration.BackColor = usersActive ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnAdministration.ForeColor = usersActive ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            bool showRegister = uc is ucPointOfSalePreview;
            bool showDashboard = uc is ucAdminDashboard;
            btnPointOfSale.BackColor = showRegister ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnPointOfSale.ForeColor = showRegister ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            btnPointOfSale.Image = showRegister ? Properties.Resources.PosPointOfSaleIcon : Properties.Resources.AdminPointOfSale;
            btnDashboard.BackColor = showDashboard ? Utilities.UiTheme.PrimaryYellow : Utilities.UiTheme.PrimaryDark;
            btnDashboard.ForeColor = showDashboard ? Utilities.UiTheme.PrimaryDark : Color.FromArgb(253, 249, 242);
            btnDashboard.Image = showDashboard ? Properties.Resources.AdminDashboard : Properties.Resources.PosDashboardIcon;

            PageLoading.Show(pnlContent, uc, title, layout);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        internal void OpenInventory()
        {
            LoadUserControl(new InventoryOverview(), "Inventory", PageLayout.Inventory);
        }

        internal void OpenInventoryEditor(Product product, IDatabaseConnection database, IProductService productService)
        {
            var editor = new InventoryProductEditor(database, productService, product);
            LoadUserControl(editor);
        }

        internal void OpenInventoryStock() => LoadUserControl(new InventoryStockOperations());

        private void ShowDashboard()
        {
            var dashboard = new ucAdminDashboard();
            dashboard.CreateUserRequested += (s, e) => CreateUserAccount.ShowForAdmin(this, "Back to Dashboard");
            dashboard.AddProductRequested += (s, e) => ShowDashboardAddProduct();
            dashboard.StockInRequested += (s, e) => ShowDashboardStockIn();
            dashboard.CreatePurchaseOrderRequested += (s, e) => OpenPurchaseOrderEditor();
            dashboard.ViewPurchaseOrdersRequested += (s, e) => ShowSuppliers();
            dashboard.ReportsRequested += (s, e) => ShowReports();
            LoadUserControl(dashboard, "Dashboard", PageLayout.Dashboard);
        }

        private void ShowDashboardAddProduct()
        {
            InventoryProductEditor.ShowAddModal(this, "Back to Dashboard");
        }

        private void ShowDashboardStockIn()
        {
            MessageBox.Show(this, "Select a product in Inventory to open Record stock in.",
                "Record stock in", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowInventoryPreview(openStockInOnSelection: true);
        }

        private void OpenPurchaseOrderEditor()
        {
            PurchaseOrderEditor.ShowModal(this, "Back to Dashboard");
        }

        private void btnInventoryManagement_Click(object sender, EventArgs e)
        {
            ShowInventoryPreview();
        }

        private void ShowInventoryPreview(bool openStockInOnSelection = false)
        {
            if (!(pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is ucAdminInventoryPreview))
            {
                var inventory = new ucAdminInventoryPreview();
                if (openStockInOnSelection)
                    inventory.OpenStockInOnNextSelection();
                LoadUserControl(inventory, "Inventory", PageLayout.Inventory);
            }
        }

        private void btnPointOfSale_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucPointOfSalePreview(posRegister), "Point of Sale", PageLayout.Register);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void btnSalesManagement_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucTransactionHistory(), "Transactions", PageLayout.Inventory);
        }

        private void btnAdministration_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucUserManagement(), "Users");
        }

        private void OpenProfileMenu(object sender, EventArgs e)
        {
            // Anchor the native menu above the arrow so clicking outside dismisses it.
            if (!profileMenu.Enabled)
                return;
            profileMenu.Show(btnProfileDropdown, Point.Empty, ToolStripDropDownDirection.AboveRight);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            ShowSuppliers();
        }

        private void btnReportAnalysis_Click(object sender, EventArgs e)
        {
            ShowReports();
        }

        private void btnActivityLogs_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucActivityLogs(), "Activity Logs", PageLayout.Inventory);
        }

        private void ShowSuppliers() => LoadUserControl(new ucSupplier(), "Suppliers and purchase orders", PageLayout.Suppliers);

        private void ShowReports() => LoadUserControl(new ucReportsAnalytics(), "Reports", PageLayout.Inventory);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            using (Logout frmLogout = new Logout())
            {
                frmLogout.StartPosition = FormStartPosition.CenterParent;

                DialogResult result = frmLogout.ShowDialog(this);

                if (result == DialogResult.Yes)
                {
                    Close();
                }
            }
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }

