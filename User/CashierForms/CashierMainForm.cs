using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls;
using UMVC_Canteen_InventorySystem.UserControls.Admin;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class MainForm : Form
    {
        private Utilities.RoundedCorners runtimeRoundedCorners;

        public MainForm()
        {
            InitializeComponent();
            if (Repositories.CanteenStore.CurrentUser != null) lblProfileName.Text = Repositories.CanteenStore.CurrentUser.Name;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
            LoadPOSUserControl(new ucAdminPointOfSale(true));
        }

        private void ApplyRoundedCorners()
        {
            runtimeRoundedCorners = new Utilities.RoundedCorners(components);
            runtimeRoundedCorners.SetCornerRadius(brandTile, 21);
            runtimeRoundedCorners.SetCornerRadius(btnPOS, 9);
            runtimeRoundedCorners.SetCornerRadius(btnInventory, 9);
            runtimeRoundedCorners.SetCornerRadius(btnHistory, 9);
            runtimeRoundedCorners.SetCornerRadius(pnlProfile, 10);
        }

        private void LoadPOSUserControl(UserControl uc)
        {
            SetNavigationState(btnPOS, uc is ucAdminPointOfSale);
            SetNavigationState(btnInventory, uc is ucInventory);
            SetNavigationState(btnHistory, uc is ucHistory);

            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            uc.BringToFront();
        }

        private static void SetNavigationState(Button button, bool isActive)
        {
            button.BackColor = isActive
                ? Utilities.UiTheme.PrimaryYellow
                : Utilities.UiTheme.PrimaryDark;
            button.ForeColor = isActive
                ? Utilities.UiTheme.PrimaryDark
                : Color.FromArgb(253, 249, 242);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucInventory());
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucAdminPointOfSale(true));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucHistory());
        }

        private void OpenProfileMenu(object sender, EventArgs e)
        {
            // Anchor the native menu above the arrow so clicking outside dismisses it.
            profileMenu.Show(btnProfileDropdown, Point.Empty, ToolStripDropDownDirection.AboveRight);
        }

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
    }
}
