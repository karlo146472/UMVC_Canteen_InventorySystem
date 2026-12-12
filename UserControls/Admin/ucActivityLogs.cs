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

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucActivityLogs : UserControl
    {
        public ucActivityLogs()
        {
            InitializeComponent();
            if (!(System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)) return;
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All users");
            foreach (string name in CanteenStore.Activity().Rows.Cast<DataRow>().Select(row => (string)row["Name"]).Distinct())
                comboBox1.Items.Add(name);
            comboBox1.SelectedIndexChanged += (sender, args) => ReloadActivity();
            btnActivity.Click += (sender, args) => { comboBox1.SelectedIndex = 0; ReloadActivity(); };
            btnUsers.Click += (sender, args) => comboBox1.DroppedDown = true;
            comboBox1.SelectedIndex = 0;
        }

        private void ReloadActivity()
        {
            dataGridView1.Rows.Clear();
            foreach (DataRow row in CanteenStore.Activity().Rows)
            {
                if (comboBox1.SelectedIndex > 0 && (string)row["Name"] != comboBox1.Text) continue;
                dataGridView1.Rows.Add(CanteenStore.LocalDate(row["LoggedAt"]).ToString("g"), row["Name"],
                    string.Join(" · ", new[] { Convert.ToString(row["Action"]), Convert.ToString(row["Details"]) }.Where(text => text.Length > 0)));
            }
        }
    }
}
