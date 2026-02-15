namespace MyWebApplication
{
    partial class Payment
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
            this.Palbl = new System.Windows.Forms.Label();
            this.PaymentIDtxt = new System.Windows.Forms.TextBox();
            this.PaymentIDlbl = new System.Windows.Forms.Label();
            this.paygdview = new System.Windows.Forms.DataGridView();
            this.Dltbtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Addbtn = new System.Windows.Forms.Button();
            this.Amounttxt = new System.Windows.Forms.TextBox();
            this.lntxt = new System.Windows.Forms.TextBox();
            this.PaymentMethodlbl = new System.Windows.Forms.Label();
            this.Amountlbl = new System.Windows.Forms.Label();
            this.lnlbl = new System.Windows.Forms.Label();
            this.paytxt = new System.Windows.Forms.TextBox();
            this.PaymentDate = new System.Windows.Forms.Label();
            this.date = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.paygdview)).BeginInit();
            this.SuspendLayout();
            // 
            // Palbl
            // 
            this.Palbl.AutoSize = true;
            this.Palbl.BackColor = System.Drawing.Color.Transparent;
            this.Palbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Palbl.ForeColor = System.Drawing.Color.Transparent;
            this.Palbl.Location = new System.Drawing.Point(325, 28);
            this.Palbl.Name = "Palbl";
            this.Palbl.Size = new System.Drawing.Size(166, 46);
            this.Palbl.TabIndex = 62;
            this.Palbl.Text = "Payment";
            // 
            // PaymentIDtxt
            // 
            this.PaymentIDtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentIDtxt.Location = new System.Drawing.Point(34, 49);
            this.PaymentIDtxt.Name = "PaymentIDtxt";
            this.PaymentIDtxt.Size = new System.Drawing.Size(206, 30);
            this.PaymentIDtxt.TabIndex = 60;
            // 
            // PaymentIDlbl
            // 
            this.PaymentIDlbl.AutoSize = true;
            this.PaymentIDlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentIDlbl.ForeColor = System.Drawing.Color.Transparent;
            this.PaymentIDlbl.Location = new System.Drawing.Point(31, 23);
            this.PaymentIDlbl.Name = "PaymentIDlbl";
            this.PaymentIDlbl.Size = new System.Drawing.Size(110, 23);
            this.PaymentIDlbl.TabIndex = 59;
            this.PaymentIDlbl.Text = "Payment ID";
            // 
            // paygdview
            // 
            this.paygdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paygdview.Location = new System.Drawing.Point(293, 122);
            this.paygdview.Name = "paygdview";
            this.paygdview.RowHeadersWidth = 51;
            this.paygdview.RowTemplate.Height = 24;
            this.paygdview.Size = new System.Drawing.Size(505, 220);
            this.paygdview.TabIndex = 58;
            this.paygdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.paygdview_CellContentClick);
            // 
            // Dltbtn
            // 
            this.Dltbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dltbtn.Location = new System.Drawing.Point(643, 444);
            this.Dltbtn.Name = "Dltbtn";
            this.Dltbtn.Size = new System.Drawing.Size(75, 32);
            this.Dltbtn.TabIndex = 57;
            this.Dltbtn.Text = "Delete";
            this.Dltbtn.UseVisualStyleBackColor = true;
            // 
            // Updatebtn
            // 
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.Location = new System.Drawing.Point(347, 444);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(83, 32);
            this.Updatebtn.TabIndex = 56;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = true;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // Addbtn
            // 
            this.Addbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Addbtn.Location = new System.Drawing.Point(68, 444);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(75, 32);
            this.Addbtn.TabIndex = 55;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            this.Addbtn.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // Amounttxt
            // 
            this.Amounttxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Amounttxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Amounttxt.Location = new System.Drawing.Point(33, 197);
            this.Amounttxt.Name = "Amounttxt";
            this.Amounttxt.Size = new System.Drawing.Size(206, 30);
            this.Amounttxt.TabIndex = 54;
            // 
            // lntxt
            // 
            this.lntxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lntxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lntxt.Location = new System.Drawing.Point(33, 122);
            this.lntxt.Name = "lntxt";
            this.lntxt.Size = new System.Drawing.Size(206, 30);
            this.lntxt.TabIndex = 53;
            // 
            // PaymentMethodlbl
            // 
            this.PaymentMethodlbl.AutoSize = true;
            this.PaymentMethodlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentMethodlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.PaymentMethodlbl.Location = new System.Drawing.Point(31, 249);
            this.PaymentMethodlbl.Name = "PaymentMethodlbl";
            this.PaymentMethodlbl.Size = new System.Drawing.Size(154, 23);
            this.PaymentMethodlbl.TabIndex = 52;
            this.PaymentMethodlbl.Text = "Payment Method";
            // 
            // Amountlbl
            // 
            this.Amountlbl.AutoSize = true;
            this.Amountlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Amountlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Amountlbl.Location = new System.Drawing.Point(30, 171);
            this.Amountlbl.Name = "Amountlbl";
            this.Amountlbl.Size = new System.Drawing.Size(76, 23);
            this.Amountlbl.TabIndex = 51;
            this.Amountlbl.Text = "Amount";
            // 
            // lnlbl
            // 
            this.lnlbl.AutoSize = true;
            this.lnlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lnlbl.Location = new System.Drawing.Point(30, 96);
            this.lnlbl.Name = "lnlbl";
            this.lnlbl.Size = new System.Drawing.Size(131, 23);
            this.lnlbl.TabIndex = 50;
            this.lnlbl.Text = "Lorry Number";
            // 
            // paytxt
            // 
            this.paytxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paytxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.paytxt.Location = new System.Drawing.Point(33, 286);
            this.paytxt.Name = "paytxt";
            this.paytxt.Size = new System.Drawing.Size(206, 30);
            this.paytxt.TabIndex = 63;
            // 
            // PaymentDate
            // 
            this.PaymentDate.AutoSize = true;
            this.PaymentDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentDate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.PaymentDate.Location = new System.Drawing.Point(33, 338);
            this.PaymentDate.Name = "PaymentDate";
            this.PaymentDate.Size = new System.Drawing.Size(125, 23);
            this.PaymentDate.TabIndex = 64;
            this.PaymentDate.Text = "PaymentDate";
            // 
            // date
            // 
            this.date.Location = new System.Drawing.Point(37, 374);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(255, 22);
            this.date.TabIndex = 65;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(819, 504);
            this.Controls.Add(this.date);
            this.Controls.Add(this.PaymentDate);
            this.Controls.Add(this.paytxt);
            this.Controls.Add(this.Palbl);
            this.Controls.Add(this.PaymentIDtxt);
            this.Controls.Add(this.PaymentIDlbl);
            this.Controls.Add(this.paygdview);
            this.Controls.Add(this.Dltbtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Amounttxt);
            this.Controls.Add(this.lntxt);
            this.Controls.Add(this.PaymentMethodlbl);
            this.Controls.Add(this.Amountlbl);
            this.Controls.Add(this.lnlbl);
            this.Name = "Payment";
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.Payment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.paygdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Palbl;
        private System.Windows.Forms.TextBox PaymentIDtxt;
        private System.Windows.Forms.Label PaymentIDlbl;
        private System.Windows.Forms.DataGridView paygdview;
        private System.Windows.Forms.Button Dltbtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.TextBox Amounttxt;
        private System.Windows.Forms.TextBox lntxt;
        private System.Windows.Forms.Label PaymentMethodlbl;
        private System.Windows.Forms.Label Amountlbl;
        private System.Windows.Forms.Label lnlbl;
        private System.Windows.Forms.TextBox paytxt;
        private System.Windows.Forms.Label PaymentDate;
        private System.Windows.Forms.DateTimePicker date;
    }
}