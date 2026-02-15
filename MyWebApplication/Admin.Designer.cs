namespace MyWebApplication
{
    partial class Admin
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
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.Emaillbl = new System.Windows.Forms.Label();
            this.Adtxt = new System.Windows.Forms.TextBox();
            this.Adminidlbl = new System.Windows.Forms.Label();
            this.Admingdview = new System.Windows.Forms.DataGridView();
            this.Dltbtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Addbtn = new System.Windows.Forms.Button();
            this.Passwordtxt = new System.Windows.Forms.TextBox();
            this.Usernametxt = new System.Windows.Forms.TextBox();
            this.Nametxt = new System.Windows.Forms.TextBox();
            this.Passwordlbl = new System.Windows.Forms.Label();
            this.Usernamelbl = new System.Windows.Forms.Label();
            this.Namelbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Admingdview)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBox2.Location = new System.Drawing.Point(40, 353);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(206, 30);
            this.textBox2.TabIndex = 35;
            // 
            // Emaillbl
            // 
            this.Emaillbl.AutoSize = true;
            this.Emaillbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Emaillbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Emaillbl.Location = new System.Drawing.Point(37, 327);
            this.Emaillbl.Name = "Emaillbl";
            this.Emaillbl.Size = new System.Drawing.Size(58, 23);
            this.Emaillbl.TabIndex = 34;
            this.Emaillbl.Text = "Email";
            // 
            // Adtxt
            // 
            this.Adtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adtxt.Location = new System.Drawing.Point(39, 45);
            this.Adtxt.Name = "Adtxt";
            this.Adtxt.Size = new System.Drawing.Size(206, 30);
            this.Adtxt.TabIndex = 33;
            // 
            // Adminidlbl
            // 
            this.Adminidlbl.AutoSize = true;
            this.Adminidlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adminidlbl.ForeColor = System.Drawing.Color.Transparent;
            this.Adminidlbl.Location = new System.Drawing.Point(36, 19);
            this.Adminidlbl.Name = "Adminidlbl";
            this.Adminidlbl.Size = new System.Drawing.Size(90, 23);
            this.Adminidlbl.TabIndex = 32;
            this.Adminidlbl.Text = "Admin ID";
            // 
            // Admingdview
            // 
            this.Admingdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Admingdview.Location = new System.Drawing.Point(262, 86);
            this.Admingdview.Name = "Admingdview";
            this.Admingdview.RowHeadersWidth = 51;
            this.Admingdview.RowTemplate.Height = 24;
            this.Admingdview.Size = new System.Drawing.Size(505, 220);
            this.Admingdview.TabIndex = 29;
            this.Admingdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Admingdview_CellContentClick);
            // 
            // Dltbtn
            // 
            this.Dltbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dltbtn.Location = new System.Drawing.Point(640, 454);
            this.Dltbtn.Name = "Dltbtn";
            this.Dltbtn.Size = new System.Drawing.Size(75, 32);
            this.Dltbtn.TabIndex = 28;
            this.Dltbtn.Text = "Delete";
            this.Dltbtn.UseVisualStyleBackColor = true;
            this.Dltbtn.Click += new System.EventHandler(this.Dltbtn_Click);
            // 
            // Updatebtn
            // 
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.Location = new System.Drawing.Point(344, 454);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(82, 32);
            this.Updatebtn.TabIndex = 27;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = true;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // Addbtn
            // 
            this.Addbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Addbtn.Location = new System.Drawing.Point(65, 454);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(75, 32);
            this.Addbtn.TabIndex = 26;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            this.Addbtn.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // Passwordtxt
            // 
            this.Passwordtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passwordtxt.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Passwordtxt.Location = new System.Drawing.Point(39, 276);
            this.Passwordtxt.Name = "Passwordtxt";
            this.Passwordtxt.Size = new System.Drawing.Size(205, 30);
            this.Passwordtxt.TabIndex = 24;
            // 
            // Usernametxt
            // 
            this.Usernametxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usernametxt.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Usernametxt.Location = new System.Drawing.Point(38, 193);
            this.Usernametxt.Name = "Usernametxt";
            this.Usernametxt.Size = new System.Drawing.Size(206, 30);
            this.Usernametxt.TabIndex = 23;
            // 
            // Nametxt
            // 
            this.Nametxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nametxt.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Nametxt.Location = new System.Drawing.Point(38, 118);
            this.Nametxt.Name = "Nametxt";
            this.Nametxt.Size = new System.Drawing.Size(206, 30);
            this.Nametxt.TabIndex = 22;
            // 
            // Passwordlbl
            // 
            this.Passwordlbl.AutoSize = true;
            this.Passwordlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passwordlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Passwordlbl.Location = new System.Drawing.Point(34, 239);
            this.Passwordlbl.Name = "Passwordlbl";
            this.Passwordlbl.Size = new System.Drawing.Size(90, 23);
            this.Passwordlbl.TabIndex = 20;
            this.Passwordlbl.Text = "Password";
            // 
            // Usernamelbl
            // 
            this.Usernamelbl.AutoSize = true;
            this.Usernamelbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usernamelbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Usernamelbl.Location = new System.Drawing.Point(35, 167);
            this.Usernamelbl.Name = "Usernamelbl";
            this.Usernamelbl.Size = new System.Drawing.Size(95, 23);
            this.Usernamelbl.TabIndex = 19;
            this.Usernamelbl.Text = "Username";
            // 
            // Namelbl
            // 
            this.Namelbl.AutoSize = true;
            this.Namelbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Namelbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Namelbl.Location = new System.Drawing.Point(35, 92);
            this.Namelbl.Name = "Namelbl";
            this.Namelbl.Size = new System.Drawing.Size(90, 23);
            this.Namelbl.TabIndex = 18;
            this.Namelbl.Text = "FullName";
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 519);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.Emaillbl);
            this.Controls.Add(this.Adtxt);
            this.Controls.Add(this.Adminidlbl);
            this.Controls.Add(this.Admingdview);
            this.Controls.Add(this.Dltbtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Passwordtxt);
            this.Controls.Add(this.Usernametxt);
            this.Controls.Add(this.Nametxt);
            this.Controls.Add(this.Passwordlbl);
            this.Controls.Add(this.Usernamelbl);
            this.Controls.Add(this.Namelbl);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Admin";
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Admingdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label Emaillbl;
        private System.Windows.Forms.TextBox Adtxt;
        private System.Windows.Forms.Label Adminidlbl;
        private System.Windows.Forms.DataGridView Admingdview;
        private System.Windows.Forms.Button Dltbtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.TextBox Passwordtxt;
        private System.Windows.Forms.TextBox Usernametxt;
        private System.Windows.Forms.TextBox Nametxt;
        private System.Windows.Forms.Label Passwordlbl;
        private System.Windows.Forms.Label Usernamelbl;
        private System.Windows.Forms.Label Namelbl;
    }
}