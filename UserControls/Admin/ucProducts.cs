using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucProducts : UserControl
    {
        public ucProducts()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNewProduct_Click(object sender, EventArgs e)
        {


            using (NewProduct addProduct = new NewProduct())
            {

                addProduct.StartPosition = FormStartPosition.CenterParent;
                addProduct.ShowDialog(this.FindForm());

               
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            using (EditProduct editProduct = new EditProduct())
            {

                editProduct.StartPosition = FormStartPosition.CenterParent;
                editProduct.ShowDialog(this.FindForm());

            }
        }

        private void ucProducts_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string barcode = txtSearch.Text.Trim();
                e.SuppressKeyPress = true;
            }


        }
    }
}
