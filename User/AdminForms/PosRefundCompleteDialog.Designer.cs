namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    partial class PosRefundCompleteDialog
    {
        private System.ComponentModel.IContainer components;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label dialogTitle;
        private System.Windows.Forms.TextBox subtitle;
        private System.Windows.Forms.Button closeDialog;
        private System.Windows.Forms.Panel refundBody;
        private System.Windows.Forms.Panel headerDivider;
        private System.Windows.Forms.Panel refundInfoBorder;
        private System.Windows.Forms.Panel refundInfo;
        private System.Windows.Forms.Label refundMethod;
        private System.Windows.Forms.Label refundMessage;
        private System.Windows.Forms.Label cashAmount;
        private System.Windows.Forms.Panel footerDivider;
        private System.Windows.Forms.Button backToRegister;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.dialogTitle = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.TextBox();
            this.closeDialog = new System.Windows.Forms.Button();
            this.refundBody = new System.Windows.Forms.Panel();
            this.headerDivider = new System.Windows.Forms.Panel();
            this.refundInfoBorder = new System.Windows.Forms.Panel();
            this.refundInfo = new System.Windows.Forms.Panel();
            this.refundMethod = new System.Windows.Forms.Label();
            this.refundMessage = new System.Windows.Forms.Label();
            this.cashAmount = new System.Windows.Forms.Label();
            this.footerDivider = new System.Windows.Forms.Panel();
            this.backToRegister = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.dialogTitle.Name = "dialogTitle";
            this.dialogTitle.Location = new System.Drawing.Point(24, 19);
            this.dialogTitle.Size = new System.Drawing.Size(430, 42);
            this.dialogTitle.Text = "Refund complete";
            this.dialogTitle.Font = new System.Drawing.Font("Poppins", 22F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.dialogTitle);
            this.subtitle.Name = "subtitle";
            this.subtitle.ReadOnly = true; this.subtitle.BorderStyle = System.Windows.Forms.BorderStyle.None; this.subtitle.BackColor = System.Drawing.Color.White; this.subtitle.AccessibleName = "Refunded receipt number";
            this.subtitle.Location = new System.Drawing.Point(24, 62);
            this.subtitle.Size = new System.Drawing.Size(472, 35);
            this.subtitle.Text = "Receipt #0147 has been refunded.";
            this.subtitle.Font = new System.Drawing.Font("Poppins", 11F, System.Drawing.FontStyle.Regular);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.Controls.Add(this.subtitle);
            this.closeDialog.Name = "closeDialog";
            this.closeDialog.Location = new System.Drawing.Point(457, 19);
            this.closeDialog.Size = new System.Drawing.Size(39, 38);
            this.closeDialog.Text = "×";
            this.closeDialog.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.closeDialog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeDialog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.closeDialog.UseVisualStyleBackColor = false;
            this.closeDialog.BackColor = System.Drawing.Color.White;
            this.roundedCorners.SetCornerRadius(this.closeDialog, 8);
            this.Controls.Add(this.closeDialog);
            this.closeDialog.AccessibleName = "Close refund confirmation";
            this.closeDialog.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.refundBody.Name = "refundBody";
            this.refundBody.Location = new System.Drawing.Point(0, 98);
            this.refundBody.Size = new System.Drawing.Size(520, 126);
            this.Controls.Add(this.refundBody);
            this.refundBody.BackColor = System.Drawing.Color.FromArgb(244, 242, 237);
            this.headerDivider.Name = "headerDivider";
            this.headerDivider.Location = new System.Drawing.Point(0, 0);
            this.headerDivider.Size = new System.Drawing.Size(520, 1);
            this.refundBody.Controls.Add(this.headerDivider);
            this.headerDivider.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.refundInfoBorder.Name = "refundInfoBorder";
            this.refundInfoBorder.Location = new System.Drawing.Point(24, 22);
            this.refundInfoBorder.Size = new System.Drawing.Size(472, 82);
            this.refundBody.Controls.Add(this.refundInfoBorder);
            this.refundInfoBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.roundedCorners.SetCornerRadius(this.refundInfoBorder, 9);
            this.refundInfo.Name = "refundInfo";
            this.refundInfo.Location = new System.Drawing.Point(1, 1);
            this.refundInfo.Size = new System.Drawing.Size(470, 80);
            this.refundInfoBorder.Controls.Add(this.refundInfo);
            this.refundInfo.BackColor = System.Drawing.Color.White;
            this.roundedCorners.SetCornerRadius(this.refundInfo, 8);
            this.refundInfo.BackColor = System.Drawing.Color.FromArgb(230, 242, 233);
            this.refundInfo.ForeColor = System.Drawing.Color.FromArgb(32, 90, 74);
            this.refundMethod.Name = "refundMethod";
            this.refundMethod.Location = new System.Drawing.Point(16, 13);
            this.refundMethod.Size = new System.Drawing.Size(310, 24);
            this.refundMethod.Text = "Cash to return";
            this.refundMethod.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            this.refundInfo.Controls.Add(this.refundMethod);
            this.refundMessage.Name = "refundMessage";
            this.refundMessage.Location = new System.Drawing.Point(16, 46);
            this.refundMessage.Size = new System.Drawing.Size(310, 24);
            this.refundMessage.Text = "The current sale has not changed.";
            this.refundMessage.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Regular);
            this.refundInfo.Controls.Add(this.refundMessage);
            this.footerDivider.Name = "footerDivider";
            this.footerDivider.Location = new System.Drawing.Point(0, 224);
            this.footerDivider.Size = new System.Drawing.Size(520, 1);
            this.Controls.Add(this.footerDivider);
            this.footerDivider.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.backToRegister.Name = "backToRegister";
            this.backToRegister.Location = new System.Drawing.Point(354, 239);
            this.backToRegister.Size = new System.Drawing.Size(142, 42);
            this.backToRegister.Text = "Back to register";
            this.backToRegister.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.backToRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backToRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.backToRegister.UseVisualStyleBackColor = false;
            this.backToRegister.BackColor = System.Drawing.Color.White;
            this.roundedCorners.SetCornerRadius(this.backToRegister, 8);
            this.Controls.Add(this.backToRegister);
            this.backToRegister.FlatAppearance.BorderSize = 0;
            this.backToRegister.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.backToRegister.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.cashAmount.Name = "cashAmount";
            this.cashAmount.Location = new System.Drawing.Point(330, 13);
            this.cashAmount.Size = new System.Drawing.Size(122, 24);
            this.cashAmount.Text = "$4.86";
            this.cashAmount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.cashAmount.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            this.refundInfo.Controls.Add(this.cashAmount);
            this.CancelButton = this.closeDialog;
            this.AcceptButton = this.backToRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(520, 296);
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.Name = "PosRefundCompleteDialog";
            this.Text = "Refund complete";
            this.roundedCorners.SetCornerRadius(this, 16);
            this.ResumeLayout(false);
        }
    }
}
