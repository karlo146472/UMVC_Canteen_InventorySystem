using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class Logout : Form
    {
        public Logout()
        {
            InitializeComponent();
            roundedCorners.SetCornerRadius(this, 18);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void Logout_Load(object sender, EventArgs e)
        {

        }
    }
}
