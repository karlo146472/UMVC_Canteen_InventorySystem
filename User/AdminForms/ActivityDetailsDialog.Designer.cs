using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    partial class ActivityDetailsDialog
    {
        private IContainer components;
        private RoundedCorners roundedCorners;
        private Label heading;
        private Label description;
        private Button closeButton;
        private TextBox recordedDetails;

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
            this.closeButton = new Button();
            this.recordedDetails = new TextBox();
            this.SuspendLayout();

            this.heading.Location = new Point(24, 20);
            this.heading.Size = new Size(468, 43);
            this.heading.Font = new Font("Poppins", 21F, FontStyle.Bold);
            this.heading.Text = "Activity details";

            this.description.Location = new Point(24, 69);
            this.description.Size = new Size(480, 27);
            this.description.ForeColor = UiTheme.MutedBrown;
            this.description.Text = "Recorded activity and account information";

            this.closeButton.Location = new Point(530, 21);
            this.closeButton.Size = new Size(36, 36);
            this.closeButton.Text = "×";
            this.closeButton.AccessibleName = "Close activity details";
            this.closeButton.Font = new Font("Poppins", 12F, FontStyle.Bold);
            this.closeButton.FlatStyle = FlatStyle.Flat;
            this.closeButton.FlatAppearance.BorderColor = UiTheme.InputBorder;
            this.closeButton.BackColor = Color.White;
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.DialogResult = DialogResult.Cancel;

            this.recordedDetails.Location = new Point(24, 108);
            this.recordedDetails.Size = new Size(542, 286);
            this.recordedDetails.Name = "recordedDetails";
            this.recordedDetails.AccessibleName = "Recorded activity details";
            this.recordedDetails.Multiline = true;
            this.recordedDetails.ReadOnly = true;
            this.recordedDetails.ScrollBars = ScrollBars.Vertical;
            this.recordedDetails.BackColor = UiTheme.MainBackground;
            this.recordedDetails.ForeColor = UiTheme.PrimaryDark;

            this.CancelButton = this.closeButton;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.White;
            this.ClientSize = new Size(590, 420);
            this.Font = new Font("Poppins", 10F);
            this.ForeColor = UiTheme.PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Add(this.heading);
            this.Controls.Add(this.description);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.recordedDetails);
            this.Name = "ActivityDetailsDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Activity details";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
