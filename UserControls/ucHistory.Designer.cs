namespace UMVC_Canteen_InventorySystem.UserControls
{
    partial class ucHistory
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTransactionHistory = new System.Windows.Forms.DataGridView();
            this.dgvTransaction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnReprintReceipt = new System.Windows.Forms.Button();
            this.btnRequestRefund = new System.Windows.Forms.Button();
            this.btnRequestVoid = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionHistory)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(751, 55);
            this.panel3.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(183)))), ((int)(((byte)(105)))));
            this.label2.Location = new System.Drawing.Point(14, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Transaction History";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(18, 73);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(715, 80);
            this.panel1.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.label1.Location = new System.Drawing.Point(18, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 17);
            this.label1.TabIndex = 15;
            this.label1.Text = "Date Range";
            // 
            // dgvTransactionHistory
            // 
            this.dgvTransactionHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactionHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvTransactionHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTransactionHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvTransactionHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTransactionHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactionHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTransaction,
            this.dgvAmount,
            this.dgvDate,
            this.dgvStatus});
            this.dgvTransactionHistory.Location = new System.Drawing.Point(37, 23);
            this.dgvTransactionHistory.Name = "dgvTransactionHistory";
            this.dgvTransactionHistory.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTransactionHistory.RowHeadersVisible = false;
            this.dgvTransactionHistory.Size = new System.Drawing.Size(675, 249);
            this.dgvTransactionHistory.TabIndex = 16;
            // 
            // dgvTransaction
            // 
            this.dgvTransaction.HeaderText = "Transaction";
            this.dgvTransaction.Name = "dgvTransaction";
            // 
            // dgvAmount
            // 
            this.dgvAmount.HeaderText = "Amount";
            this.dgvAmount.Name = "dgvAmount";
            // 
            // dgvDate
            // 
            this.dgvDate.HeaderText = "Date";
            this.dgvDate.Name = "dgvDate";
            // 
            // dgvStatus
            // 
            this.dgvStatus.HeaderText = "Status";
            this.dgvStatus.Name = "dgvStatus";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dgvTransactionHistory);
            this.panel2.Location = new System.Drawing.Point(18, 171);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(715, 275);
            this.panel2.TabIndex = 16;
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(223)))));
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnViewDetails.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnViewDetails.Location = new System.Drawing.Point(18, 475);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(346, 39);
            this.btnViewDetails.TabIndex = 18;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnReprintReceipt
            // 
            this.btnReprintReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(223)))));
            this.btnReprintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReprintReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReprintReceipt.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReprintReceipt.Location = new System.Drawing.Point(386, 475);
            this.btnReprintReceipt.Name = "btnReprintReceipt";
            this.btnReprintReceipt.Size = new System.Drawing.Size(348, 39);
            this.btnReprintReceipt.TabIndex = 19;
            this.btnReprintReceipt.Text = "Reprint Receipt";
            this.btnReprintReceipt.UseVisualStyleBackColor = false;
            // 
            // btnRequestRefund
            // 
            this.btnRequestRefund.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(223)))));
            this.btnRequestRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestRefund.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnRequestRefund.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRequestRefund.Location = new System.Drawing.Point(18, 533);
            this.btnRequestRefund.Name = "btnRequestRefund";
            this.btnRequestRefund.Size = new System.Drawing.Size(348, 39);
            this.btnRequestRefund.TabIndex = 20;
            this.btnRequestRefund.Text = "Request Refund";
            this.btnRequestRefund.UseVisualStyleBackColor = false;
            this.btnRequestRefund.Click += new System.EventHandler(this.btnRequestRefund_Click);
            // 
            // btnRequestVoid
            // 
            this.btnRequestVoid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(223)))));
            this.btnRequestVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestVoid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnRequestVoid.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRequestVoid.Location = new System.Drawing.Point(386, 533);
            this.btnRequestVoid.Name = "btnRequestVoid";
            this.btnRequestVoid.Size = new System.Drawing.Size(348, 39);
            this.btnRequestVoid.TabIndex = 21;
            this.btnRequestVoid.Text = "Request Void";
            this.btnRequestVoid.UseVisualStyleBackColor = false;
            // 
            // ucHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(223)))));
            this.Controls.Add(this.btnRequestVoid);
            this.Controls.Add(this.btnRequestRefund);
            this.Controls.Add(this.btnReprintReceipt);
            this.Controls.Add(this.btnViewDetails);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Name = "ucHistory";
            this.Size = new System.Drawing.Size(751, 634);
            this.Load += new System.EventHandler(this.ucHistory_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactionHistory)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTransactionHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvStatus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnReprintReceipt;
        private System.Windows.Forms.Button btnRequestRefund;
        private System.Windows.Forms.Button btnRequestVoid;
    }
}
