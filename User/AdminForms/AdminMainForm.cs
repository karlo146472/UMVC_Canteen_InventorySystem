using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls;
using UMVC_Canteen_InventorySystem.UserControls.Admin;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
            LoadUserControl(new ucAdminDashboard());

        }
        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();

            uc.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(uc);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInventoryManagement_Click(object sender, EventArgs e)
        {
            pnlInventorySubmenu.Visible =
             !pnlInventorySubmenu.Visible;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucProducts());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucAdminDashboard());
        }

        private void btnSalesManagement_Click(object sender, EventArgs e)
        {
            pnlSalesSubmenu.Visible =
            !pnlSalesSubmenu.Visible;
        }

        private void btnAdministration_Click(object sender, EventArgs e)
        {
            pnlAdministrationSubmenu.Visible =
            !pnlAdministrationSubmenu.Visible;
        }

        private void btnStocks_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucStocks());
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucCategory());
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucSupplier());
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucOrders());
        }

        private void btnTransactionHistory_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucTransactionHistory());
        }

        private void btnRefundVoid_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucRefundVoid());
        }

        private void btnReportAnalysis_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucReportsAnalytics());
        }

        private void btnActivityLogs_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ucActivityLogs());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            using (Logout frmLogout = new Logout())
            {
                frmLogout.StartPosition = FormStartPosition.CenterParent;

                DialogResult result = frmLogout.ShowDialog(this);

                if (result == DialogResult.Yes)
                {
                    LoginForm login = new LoginForm();
                    login.Show();

                    this.Close();
                }
            }
        }
    }
    }

