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

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucPOS : UserControl
    {
        public ucPOS()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ucPOS_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSnacks_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblChange_Click(object sender, EventArgs e)
        {

        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            using (Receipt modalReceipt = new Receipt())
            {
                modalReceipt.StartPosition = FormStartPosition.CenterParent;
                modalReceipt.ShowDialog(this.FindForm());
            }
        }
    }
}
