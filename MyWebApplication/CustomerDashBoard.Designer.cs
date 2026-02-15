namespace MyWebApplication
{
    partial class CustomerDashBoard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBookJob = new System.Windows.Forms.Button();
            this.txtNotifications = new System.Windows.Forms.TextBox();
            this.customerlbl = new System.Windows.Forms.Label();
            this.btnCancelJob = new System.Windows.Forms.Button();
            this.lstBookedJobs = new System.Windows.Forms.ListBox();
            this.cbxAvailableJobs = new System.Windows.Forms.ComboBox();
            this.cudelbl = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Paypanel = new System.Windows.Forms.Panel();
            this.Paymentlbl = new System.Windows.Forms.Label();
            this.Paytxt = new System.Windows.Forms.TextBox();
            this.Paybtn = new System.Windows.Forms.Button();
            this.Logoutbtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.Paypanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBookJob
            // 
            this.btnBookJob.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookJob.Location = new System.Drawing.Point(43, 489);
            this.btnBookJob.Name = "btnBookJob";
            this.btnBookJob.Size = new System.Drawing.Size(103, 34);
            this.btnBookJob.TabIndex = 9;
            this.btnBookJob.Text = "Book Job";
            this.btnBookJob.UseVisualStyleBackColor = true;
            this.btnBookJob.Click += new System.EventHandler(this.btnBookJob_Click);
            // 
            // txtNotifications
            // 
            this.txtNotifications.Location = new System.Drawing.Point(742, 50);
            this.txtNotifications.Multiline = true;
            this.txtNotifications.Name = "txtNotifications";
            this.txtNotifications.Size = new System.Drawing.Size(283, 69);
            this.txtNotifications.TabIndex = 8;
            this.txtNotifications.TextChanged += new System.EventHandler(this.txtNotifications_TextChanged);
            // 
            // customerlbl
            // 
            this.customerlbl.AutoSize = true;
            this.customerlbl.BackColor = System.Drawing.Color.Transparent;
            this.customerlbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerlbl.ForeColor = System.Drawing.Color.Transparent;
            this.customerlbl.Location = new System.Drawing.Point(12, 9);
            this.customerlbl.Name = "customerlbl";
            this.customerlbl.Size = new System.Drawing.Size(376, 46);
            this.customerlbl.TabIndex = 7;
            this.customerlbl.Text = "Customer Dashboard";
            // 
            // btnCancelJob
            // 
            this.btnCancelJob.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelJob.Location = new System.Drawing.Point(389, 489);
            this.btnCancelJob.Name = "btnCancelJob";
            this.btnCancelJob.Size = new System.Drawing.Size(90, 34);
            this.btnCancelJob.TabIndex = 10;
            this.btnCancelJob.Text = "Cancel";
            this.btnCancelJob.UseVisualStyleBackColor = true;
            this.btnCancelJob.Click += new System.EventHandler(this.btnCancelJob_Click);
            // 
            // lstBookedJobs
            // 
            this.lstBookedJobs.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstBookedJobs.FormattingEnabled = true;
            this.lstBookedJobs.ItemHeight = 22;
            this.lstBookedJobs.Location = new System.Drawing.Point(50, 121);
            this.lstBookedJobs.Name = "lstBookedJobs";
            this.lstBookedJobs.Size = new System.Drawing.Size(260, 202);
            this.lstBookedJobs.TabIndex = 11;
            this.lstBookedJobs.SelectedIndexChanged += new System.EventHandler(this.lstBookedJobs_SelectedIndexChanged);
            // 
            // cbxAvailableJobs
            // 
            this.cbxAvailableJobs.FormattingEnabled = true;
            this.cbxAvailableJobs.Location = new System.Drawing.Point(24, 56);
            this.cbxAvailableJobs.Name = "cbxAvailableJobs";
            this.cbxAvailableJobs.Size = new System.Drawing.Size(185, 24);
            this.cbxAvailableJobs.TabIndex = 12;
            this.cbxAvailableJobs.SelectedIndexChanged += new System.EventHandler(this.cbxAvailableJobs_SelectedIndexChanged);
            // 
            // cudelbl
            // 
            this.cudelbl.AutoSize = true;
            this.cudelbl.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cudelbl.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cudelbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cudelbl.Location = new System.Drawing.Point(28, 15);
            this.cudelbl.Name = "cudelbl";
            this.cudelbl.Size = new System.Drawing.Size(190, 25);
            this.cudelbl.TabIndex = 13;
            this.cudelbl.Text = "Customer Details ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.lstBookedJobs);
            this.panel1.Controls.Add(this.cbxAvailableJobs);
            this.panel1.Controls.Add(this.cudelbl);
            this.panel1.Location = new System.Drawing.Point(43, 91);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(436, 374);
            this.panel1.TabIndex = 14;
            // 
            // Paypanel
            // 
            this.Paypanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Paypanel.Controls.Add(this.Paymentlbl);
            this.Paypanel.Controls.Add(this.Paytxt);
            this.Paypanel.Controls.Add(this.Paybtn);
            this.Paypanel.Location = new System.Drawing.Point(614, 164);
            this.Paypanel.Name = "Paypanel";
            this.Paypanel.Size = new System.Drawing.Size(319, 250);
            this.Paypanel.TabIndex = 15;
            // 
            // Paymentlbl
            // 
            this.Paymentlbl.AutoSize = true;
            this.Paymentlbl.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Paymentlbl.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Paymentlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Paymentlbl.Location = new System.Drawing.Point(27, 18);
            this.Paymentlbl.Name = "Paymentlbl";
            this.Paymentlbl.Size = new System.Drawing.Size(101, 25);
            this.Paymentlbl.TabIndex = 14;
            this.Paymentlbl.Text = "Payment";
            // 
            // Paytxt
            // 
            this.Paytxt.Location = new System.Drawing.Point(67, 99);
            this.Paytxt.Multiline = true;
            this.Paytxt.Name = "Paytxt";
            this.Paytxt.Size = new System.Drawing.Size(206, 35);
            this.Paytxt.TabIndex = 18;
            // 
            // Paybtn
            // 
            this.Paybtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Paybtn.Location = new System.Drawing.Point(213, 186);
            this.Paybtn.Name = "Paybtn";
            this.Paybtn.Size = new System.Drawing.Size(90, 34);
            this.Paybtn.TabIndex = 17;
            this.Paybtn.Text = "Pay";
            this.Paybtn.UseVisualStyleBackColor = true;
            this.Paybtn.Click += new System.EventHandler(this.Paybtn_Click);
            // 
            // Logoutbtn
            // 
            this.Logoutbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Logoutbtn.Location = new System.Drawing.Point(961, 585);
            this.Logoutbtn.Name = "Logoutbtn";
            this.Logoutbtn.Size = new System.Drawing.Size(90, 34);
            this.Logoutbtn.TabIndex = 16;
            this.Logoutbtn.Text = "Logout";
            this.Logoutbtn.UseVisualStyleBackColor = true;
            this.Logoutbtn.Click += new System.EventHandler(this.Logoutbtn_Click);
            // 
            // CustomerDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1081, 631);
            this.Controls.Add(this.Logoutbtn);
            this.Controls.Add(this.Paypanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancelJob);
            this.Controls.Add(this.btnBookJob);
            this.Controls.Add(this.txtNotifications);
            this.Controls.Add(this.customerlbl);
            this.Name = "CustomerDashBoard";
            this.Text = "CustomerDashBoard";
            this.Load += new System.EventHandler(this.CustomerDashBoard_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.Paypanel.ResumeLayout(false);
            this.Paypanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnBookJob;
        private System.Windows.Forms.TextBox txtNotifications;
        private System.Windows.Forms.Label customerlbl;
        private System.Windows.Forms.Button btnCancelJob;
        private System.Windows.Forms.ListBox lstBookedJobs;
        private System.Windows.Forms.ComboBox cbxAvailableJobs;
        private System.Windows.Forms.Label cudelbl;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel Paypanel;
        private System.Windows.Forms.Button Paybtn;
        private System.Windows.Forms.TextBox Paytxt;
        private System.Windows.Forms.Label Paymentlbl;
        private System.Windows.Forms.Button Logoutbtn;
    }
}