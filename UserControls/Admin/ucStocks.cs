using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucStocks : UserControl
    {
        public ucStocks()
        {
            InitializeComponent();
        }

        private void btnStockin_Click(object sender, EventArgs e)
        {
            using (StockIn stockIn = new StockIn())
            {

                stockIn.StartPosition = FormStartPosition.CenterParent;
                stockIn.ShowDialog(this.FindForm());


            }
        }

        private void btnStockout_Click(object sender, EventArgs e)
        {
            using (StockOut stockOut = new StockOut())
            {

                stockOut.StartPosition = FormStartPosition.CenterParent;
                stockOut.ShowDialog(this.FindForm());


            }
        }

        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            using (StockAdjustment stockAdjustment = new StockAdjustment())
            {

                stockAdjustment.StartPosition = FormStartPosition.CenterParent;
                stockAdjustment.ShowDialog(this.FindForm());


            }
        }
    }
}
