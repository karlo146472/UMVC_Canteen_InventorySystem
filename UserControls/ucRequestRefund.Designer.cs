namespace UMVC_Canteen_InventorySystem.UserControls
{
    partial class ucRequestRefund
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTransactionNumber = new System.Windows.Forms.MaskedTextBox();
            this.txtAmount = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rdRefund = new System.Windows.Forms.RadioButton();
            this.rdVoid = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRequestReason = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Chocolate;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(431, 69);
            this.panel3.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(227)))), ((int)(((byte)(125)))));
            this.label2.Location = new System.Drawing.Point(153, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Refund/Void";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.label3.Location = new System.Drawing.Point(27, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 17);
            this.label3.TabIndex = 19;
            this.label3.Text = "Transaction Number";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.label1.Location = new System.Drawing.Point(27, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 20;
            this.label1.Text = "Amount";
            // 
            // txtTransactionNumber
            // 
            this.txtTransactionNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransactionNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTransactionNumber.Location = new System.Drawing.Point(170, 105);
            this.txtTransactionNumber.Name = "txtTransactionNumber";
            this.txtTransactionNumber.Size = new System.Drawing.Size(225, 21);
            this.txtTransactionNumber.TabIndex = 21;
            // 
            // txtAmount
            // 
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAmount.Location = new System.Drawing.Point(170, 146);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(225, 21);
            this.txtAmount.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.label4.Location = new System.Drawing.Point(27, 202);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Request type";
            // 
            // rdRefund
            // 
            this.rdRefund.AutoSize = true;
            this.rdRefund.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.rdRefund.Location = new System.Drawing.Point(30, 238);
            this.rdRefund.Name = "rdRefund";
            this.rdRefund.Size = new System.Drawing.Size(60, 17);
            this.rdRefund.TabIndex = 24;
            this.rdRefund.TabStop = true;
            this.rdRefund.Text = "Refund";
            this.rdRefund.UseVisualStyleBackColor = true;
            // 
            // rdVoid
            // 
            this.rdVoid.AutoSize = true;
            this.rdVoid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.rdVoid.Location = new System.Drawing.Point(118, 238);
            this.rdVoid.Name = "rdVoid";
            this.rdVoid.Size = new System.Drawing.Size(46, 17);
            this.rdVoid.TabIndex = 25;
            this.rdVoid.TabStop = true;
            this.rdVoid.Text = "Void";
            this.rdVoid.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(113)))), ((int)(((byte)(104)))));
            this.label5.Location = new System.Drawing.Point(27, 282);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 13);
            this.label5.TabIndex = 26;
            this.label5.Text = "Reason for request";
            // 
            // txtRequestReason
            // 
            this.txtRequestReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequestReason.Location = new System.Drawing.Point(30, 308);
            this.txtRequestReason.Multiline = true;
            this.txtRequestReason.Name = "txtRequestReason";
            this.txtRequestReason.Size = new System.Drawing.Size(365, 46);
            this.txtRequestReason.TabIndex = 27;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(117)))), ((int)(((byte)(49)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(30, 378);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(365, 33);
            this.button1.TabIndex = 28;
            this.button1.Text = "Submit Request";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // ucRequestRefund
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtRequestReason);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.rdVoid);
            this.Controls.Add(this.rdRefund);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtTransactionNumber);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel3);
            this.Name = "ucRequestRefund";
            this.Size = new System.Drawing.Size(431, 440);
            this.Load += new System.EventHandler(this.ucRequestRefund_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txtTransactionNumber;
        private System.Windows.Forms.MaskedTextBox txtAmount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdRefund;
        private System.Windows.Forms.RadioButton rdVoid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRequestReason;
        private System.Windows.Forms.Button button1;
    }
}
