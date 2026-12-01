using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Services;
using UMVC_Canteen_InventorySystem.UserControls;


namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class MainForm : Form
    {

        private readonly IProductService productService;
        private PrivateFontCollection fonts = new PrivateFontCollection();

        public MainForm()
        {
            InitializeComponent();

            IDatabaseConnection database = new Database();

            IProductRepository repository =
                new ProductRepository(database);

            productService = new ProductService(repository);

            fonts.AddFontFile(
                Path.Combine(Application.StartupPath,
                "Resources", "fonts", "Poppins-Bold.ttf")
            );

            Font navFont = new Font(fonts.Families[0], 10f, FontStyle.Bold);

            btnDashboard.UseCompatibleTextRendering = true;
            btnPOS.UseCompatibleTextRendering = true;
            btnInventory.UseCompatibleTextRendering = true;
            btnHistory.UseCompatibleTextRendering = true;

            btnDashboard.Font = navFont;
            btnPOS.Font = navFont;
            btnInventory.Font = navFont;
            btnHistory.Font = navFont;

            LoadPOSUserControl(new ucDashboard());

        }

        // Method for loading UserControls
        private void LoadPOSUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();

            uc.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(uc);

            uc.BringToFront();
        }

        private void picbLogo_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(
                    new ucInventory(productService)
                );
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucPOS());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucDashboard());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            LoadPOSUserControl(new ucHistory());
        }

     

        private void btnLogout_Click(object sender, EventArgs e)
        {

            using (Logout frmLogout = new Logout())
            {

                frmLogout.StartPosition = FormStartPosition.CenterParent;
                frmLogout.ShowDialog(this.FindForm());

                DialogResult result = frmLogout.ShowDialog(this);

                if (result == DialogResult.Yes)
                {
                    // Proceed with logout
                    LoginForm login = new LoginForm();
                    login.Show();

                    this.Close();
                }
            }


        }
    }
}