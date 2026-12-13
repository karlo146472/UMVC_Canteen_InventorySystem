namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    partial class PosVoidDialog
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel productSummary;
        private System.Windows.Forms.Label productName;
        private System.Windows.Forms.Label productDetails;
        private System.Windows.Forms.Label productTotal;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.eyebrow = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.description = new System.Windows.Forms.Label();
            this.reasonLabel = new System.Windows.Forms.Label();
            this.reasonBox = new System.Windows.Forms.Panel();
            this.reason = new System.Windows.Forms.ComboBox();
            this.pinLabel = new System.Windows.Forms.Label();
            this.pinBox = new System.Windows.Forms.Panel();
            this.pin = new System.Windows.Forms.TextBox();
            this.keepSale = new System.Windows.Forms.Button();
            this.approve = new System.Windows.Forms.Button();
            this.productSummary = new System.Windows.Forms.Panel();
            this.productName = new System.Windows.Forms.Label();
            this.productDetails = new System.Windows.Forms.Label();
            this.productTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.reasonBox.SuspendLayout();
            this.pinBox.SuspendLayout();
            // eyebrow
            this.eyebrow.Name = "eyebrow";
            this.eyebrow.Location = new System.Drawing.Point(26, 24);
            this.eyebrow.Size = new System.Drawing.Size(300, 22);
            this.eyebrow.Text = "MANAGER AUTHORIZATION";
            this.eyebrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.eyebrow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.eyebrow.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
            // title
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(26, 43);
            this.title.Size = new System.Drawing.Size(448, 41);
            this.title.Text = "Void this sale?";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.title.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // description
            this.description.Name = "description";
            this.description.Location = new System.Drawing.Point(26, 84);
            this.description.Size = new System.Drawing.Size(448, 62);
            this.description.Text = "Voiding this open sale removes its items and records the action in the audit trail.";
            this.description.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.description.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.description.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // reasonLabel
            this.reasonLabel.Name = "reasonLabel";
            this.reasonLabel.Location = new System.Drawing.Point(26, 151);
            this.reasonLabel.Size = new System.Drawing.Size(200, 24);
            this.reasonLabel.Text = "Reason";
            this.reasonLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.reasonLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.reasonLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // reasonBox
            this.roundedCorners.SetCornerRadius(this.reasonBox, 8);
            this.reasonBox.Name = "reasonBox";
            this.reasonBox.Location = new System.Drawing.Point(26, 177);
            this.reasonBox.Size = new System.Drawing.Size(448, 45);
            this.reasonBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.reasonBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // reason
            this.reason.Name = "reason";
            this.reason.Location = new System.Drawing.Point(12, 11);
            this.reason.Size = new System.Drawing.Size(424, 25);
            this.reason.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.reason.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reason.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.reason.Text = "Select a reason";
            this.reason.AccessibleName = "Reason";
            // pinLabel
            this.pinLabel.Name = "pinLabel";
            this.pinLabel.Location = new System.Drawing.Point(26, 238);
            this.pinLabel.Size = new System.Drawing.Size(190, 23);
            this.pinLabel.Text = "Manager PIN";
            this.pinLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pinLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.pinLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // pinBox
            this.roundedCorners.SetCornerRadius(this.pinBox, 8);
            this.pinBox.Name = "pinBox";
            this.pinBox.Location = new System.Drawing.Point(26, 263);
            this.pinBox.Size = new System.Drawing.Size(448, 45);
            this.pinBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.pinBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // pin
            this.pin.Name = "pin";
            this.pin.Location = new System.Drawing.Point(13, 12);
            this.pin.Size = new System.Drawing.Size(422, 25);
            this.pin.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.pin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.pin.UseSystemPasswordChar = true;
            this.pin.AccessibleName = "Manager PIN";
            // keepSale
            this.roundedCorners.SetCornerRadius(this.keepSale, 9);
            this.keepSale.Name = "keepSale";
            this.keepSale.Location = new System.Drawing.Point(271, 325);
            this.keepSale.Size = new System.Drawing.Size(87, 44);
            this.keepSale.Text = "Keep sale";
            this.keepSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.keepSale.FlatAppearance.BorderSize = 1;
            this.keepSale.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.keepSale.UseVisualStyleBackColor = false;
            this.keepSale.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.keepSale.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.keepSale.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // approve
            this.roundedCorners.SetCornerRadius(this.approve, 9);
            this.approve.Name = "approve";
            this.approve.Location = new System.Drawing.Point(366, 326);
            this.approve.Size = new System.Drawing.Size(108, 42);
            this.approve.Text = "Approve void";
            this.approve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.approve.FlatAppearance.BorderSize = 0;
            this.approve.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.approve.UseVisualStyleBackColor = false;
            this.approve.BackColor = System.Drawing.Color.FromArgb(238, 234, 226);
            this.approve.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.approve.Enabled = false;
            this.Controls.Add(this.eyebrow);
            this.Controls.Add(this.title);
            this.Controls.Add(this.description);
            this.Controls.Add(this.reasonLabel);
            this.Controls.Add(this.reasonBox);
            this.reasonBox.Controls.Add(this.reason);
            this.Controls.Add(this.pinLabel);
            this.Controls.Add(this.pinBox);
            this.pinBox.Controls.Add(this.pin);
            this.Controls.Add(this.keepSale);
            this.Controls.Add(this.approve);
            this.productSummary.Name = "productSummary";
            this.productSummary.Location = new System.Drawing.Point(26, 147);
            this.productSummary.Size = new System.Drawing.Size(448, 64);
            this.productSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.productSummary.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.productSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.productSummary.Visible = false;
            this.roundedCorners.SetCornerRadius(this.productSummary, 8);
            this.Controls.Add(this.productSummary);
            this.productName.Name = "productName";
            this.productName.Location = new System.Drawing.Point(12, 9);
            this.productName.Size = new System.Drawing.Size(300, 22);
            this.productName.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.productSummary.Controls.Add(this.productName);
            this.productDetails.Name = "productDetails";
            this.productDetails.Location = new System.Drawing.Point(12, 32);
            this.productDetails.Size = new System.Drawing.Size(300, 22);
            this.productDetails.Font = new System.Drawing.Font("Poppins", 10F);
            this.productDetails.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.productSummary.Controls.Add(this.productDetails);
            this.productTotal.Name = "productTotal";
            this.productTotal.Location = new System.Drawing.Point(326, 10);
            this.productTotal.Size = new System.Drawing.Size(108, 42);
            this.productTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.productTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.productTotal.Font = new System.Drawing.Font("Poppins", 11F, System.Drawing.FontStyle.Bold);
            this.productSummary.Controls.Add(this.productTotal);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.Name = "PosVoidDialog";
            this.ClientSize = new System.Drawing.Size(500, 395);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.Text = "Void this sale?";
            this.CancelButton = this.keepSale;
            this.pinBox.ResumeLayout(false);
            this.reasonBox.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label eyebrow;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label description;
        private System.Windows.Forms.Label reasonLabel;
        private System.Windows.Forms.Panel reasonBox;
        private System.Windows.Forms.ComboBox reason;
        private System.Windows.Forms.Label pinLabel;
        private System.Windows.Forms.Panel pinBox;
        private System.Windows.Forms.TextBox pin;
        private System.Windows.Forms.Button keepSale;
        private System.Windows.Forms.Button approve;
    }
}
