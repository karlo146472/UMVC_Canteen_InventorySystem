using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucReportsAnalytics : UserControl
    {
        public ucReportsAnalytics()
        {
            InitializeComponent();
            SalesChart chart = new SalesChart();

            chart.Location = new Point(10, 10);
            chart.Size = new Size(610, 217);

            pnlChart.Controls.Add(chart);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
