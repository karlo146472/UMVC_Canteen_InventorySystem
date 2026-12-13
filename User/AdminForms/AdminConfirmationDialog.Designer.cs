using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    partial class AdminConfirmationDialog
    {
        private IContainer components;
        private RoundedCorners roundedCorners;
        private Label heading;
        private Label description;
        private Label detail;
        private Button backButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.roundedCorners = new RoundedCorners(this.components);
            this.heading = new Label();
            this.description = new Label();
            this.detail = new Label();
            this.backButton = new Button();
            this.SuspendLayout();

            this.heading.Location = new Point(24, 19);
            this.heading.Size = new Size(472, 44);
            this.heading.Font = new Font("Poppins", 22F, FontStyle.Bold);
            this.heading.Text = "Confirmation";

            this.description.Location = new Point(24, 66);
            this.description.Size = new Size(472, 32);
            this.description.ForeColor = UiTheme.MutedBrown;
            this.description.Text = "Your changes were saved successfully.";

            this.detail.Location = new Point(24, 106);
            this.detail.Size = new Size(472, 55);
            this.detail.BackColor = Color.FromArgb(230, 242, 233);
            this.detail.ForeColor = Color.FromArgb(32, 90, 74);
            this.detail.Padding = new Padding(14, 0, 14, 0);
            this.detail.TextAlign = ContentAlignment.MiddleLeft;
            this.detail.AutoEllipsis = true;
            this.detail.Font = new Font("Poppins", 12F, FontStyle.Bold);
            this.detail.Text = "Details";

            this.backButton.Location = new Point(292, 181);
            this.backButton.Size = new Size(204, 42);
            this.backButton.BackColor = UiTheme.PrimaryYellow;
            this.backButton.FlatStyle = FlatStyle.Flat;
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Font = new Font("Poppins", 10F, FontStyle.Bold);
            this.backButton.Text = "Back";
            this.backButton.DialogResult = DialogResult.OK;

            this.AcceptButton = this.backButton;
            this.CancelButton = this.backButton;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.White;
            this.ClientSize = new Size(520, 246);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.description);
            this.Controls.Add(this.detail);
            this.Controls.Add(this.backButton);
            this.Font = new Font("Poppins", 10F);
            this.ForeColor = UiTheme.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "AdminConfirmationDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Confirmation";
            this.ResumeLayout(false);
        }
    }
}
