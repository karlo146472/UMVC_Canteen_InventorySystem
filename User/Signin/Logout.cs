using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class Logout : Form
    {
        private const int CornerRadius = 18;

        public Logout()
        {
            InitializeComponent();
            roundedCorners.SetCornerRadius(this, CornerRadius);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            float scale = DeviceDpi / 96f;
            float inset = 1.5f * scale;
            RectangleF bounds = ClientRectangle;
            bounds.Inflate(-inset, -inset);
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var outline = Utilities.RoundedCorners.Outline(bounds, CornerRadius * scale - inset))
            using (var pen = new Pen(Color.FromArgb(140, 129, 115), 2f * scale))
                e.Graphics.DrawPath(pen, outline);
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
