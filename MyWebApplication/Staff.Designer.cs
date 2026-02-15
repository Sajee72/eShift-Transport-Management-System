namespace MyWebApplication
{
    partial class Staff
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
            this.LicenseNumbertxt = new System.Windows.Forms.TextBox();
            this.LicenseNumberlbl = new System.Windows.Forms.Label();
            this.StaffIDtxt = new System.Windows.Forms.TextBox();
            this.StaffIDlbl = new System.Windows.Forms.Label();
            this.Staffgdview = new System.Windows.Forms.DataGridView();
            this.Dltbtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Addbtn = new System.Windows.Forms.Button();
            this.Emailtxt = new System.Windows.Forms.TextBox();
            this.Phonetxt = new System.Windows.Forms.TextBox();
            this.FullNametxt = new System.Windows.Forms.TextBox();
            this.Emailbl = new System.Windows.Forms.Label();
            this.Phonelbl = new System.Windows.Forms.Label();
            this.FullNamelbl = new System.Windows.Forms.Label();
            this.StaffTypeIDlbl = new System.Windows.Forms.Label();
            this.ExperienceYeartxt = new System.Windows.Forms.TextBox();
            this.ExperienceYearlbl = new System.Windows.Forms.Label();
            this.StaffTypeIDCbox = new System.Windows.Forms.ComboBox();
            this.Adlbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Staffgdview)).BeginInit();
            this.SuspendLayout();
            // 
            // LicenseNumbertxt
            // 
            this.LicenseNumbertxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LicenseNumbertxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.LicenseNumbertxt.Location = new System.Drawing.Point(36, 340);
            this.LicenseNumbertxt.Name = "LicenseNumbertxt";
            this.LicenseNumbertxt.Size = new System.Drawing.Size(206, 30);
            this.LicenseNumbertxt.TabIndex = 49;
            // 
            // LicenseNumberlbl
            // 
            this.LicenseNumberlbl.AutoSize = true;
            this.LicenseNumberlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LicenseNumberlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.LicenseNumberlbl.Location = new System.Drawing.Point(33, 314);
            this.LicenseNumberlbl.Name = "LicenseNumberlbl";
            this.LicenseNumberlbl.Size = new System.Drawing.Size(142, 23);
            this.LicenseNumberlbl.TabIndex = 48;
            this.LicenseNumberlbl.Text = "LicenseNumber";
            // 
            // StaffIDtxt
            // 
            this.StaffIDtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StaffIDtxt.Location = new System.Drawing.Point(35, 32);
            this.StaffIDtxt.Name = "StaffIDtxt";
            this.StaffIDtxt.Size = new System.Drawing.Size(206, 30);
            this.StaffIDtxt.TabIndex = 47;
            // 
            // StaffIDlbl
            // 
            this.StaffIDlbl.AutoSize = true;
            this.StaffIDlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StaffIDlbl.ForeColor = System.Drawing.Color.Transparent;
            this.StaffIDlbl.Location = new System.Drawing.Point(32, 6);
            this.StaffIDlbl.Name = "StaffIDlbl";
            this.StaffIDlbl.Size = new System.Drawing.Size(78, 23);
            this.StaffIDlbl.TabIndex = 46;
            this.StaffIDlbl.Text = "Staff ID";
            // 
            // Staffgdview
            // 
            this.Staffgdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Staffgdview.Location = new System.Drawing.Point(258, 163);
            this.Staffgdview.Name = "Staffgdview";
            this.Staffgdview.RowHeadersWidth = 51;
            this.Staffgdview.RowTemplate.Height = 24;
            this.Staffgdview.Size = new System.Drawing.Size(505, 220);
            this.Staffgdview.TabIndex = 45;
            this.Staffgdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Staffgdview_CellContentClick);
            // 
            // Dltbtn
            // 
            this.Dltbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dltbtn.Location = new System.Drawing.Point(639, 581);
            this.Dltbtn.Name = "Dltbtn";
            this.Dltbtn.Size = new System.Drawing.Size(75, 32);
            this.Dltbtn.TabIndex = 44;
            this.Dltbtn.Text = "Delete";
            this.Dltbtn.UseVisualStyleBackColor = true;
            this.Dltbtn.Click += new System.EventHandler(this.Dltbtn_Click);
            // 
            // Updatebtn
            // 
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.Location = new System.Drawing.Point(343, 581);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(75, 32);
            this.Updatebtn.TabIndex = 43;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = true;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // Addbtn
            // 
            this.Addbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Addbtn.Location = new System.Drawing.Point(64, 581);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(75, 32);
            this.Addbtn.TabIndex = 42;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            this.Addbtn.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // Emailtxt
            // 
            this.Emailtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Emailtxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Emailtxt.Location = new System.Drawing.Point(35, 263);
            this.Emailtxt.Name = "Emailtxt";
            this.Emailtxt.Size = new System.Drawing.Size(205, 30);
            this.Emailtxt.TabIndex = 41;
            // 
            // Phonetxt
            // 
            this.Phonetxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phonetxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Phonetxt.Location = new System.Drawing.Point(34, 180);
            this.Phonetxt.Name = "Phonetxt";
            this.Phonetxt.Size = new System.Drawing.Size(206, 30);
            this.Phonetxt.TabIndex = 40;
            // 
            // FullNametxt
            // 
            this.FullNametxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FullNametxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FullNametxt.Location = new System.Drawing.Point(34, 105);
            this.FullNametxt.Name = "FullNametxt";
            this.FullNametxt.Size = new System.Drawing.Size(206, 30);
            this.FullNametxt.TabIndex = 39;
            // 
            // Emailbl
            // 
            this.Emailbl.AutoSize = true;
            this.Emailbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Emailbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Emailbl.Location = new System.Drawing.Point(30, 226);
            this.Emailbl.Name = "Emailbl";
            this.Emailbl.Size = new System.Drawing.Size(58, 23);
            this.Emailbl.TabIndex = 38;
            this.Emailbl.Text = "Email";
            // 
            // Phonelbl
            // 
            this.Phonelbl.AutoSize = true;
            this.Phonelbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phonelbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Phonelbl.Location = new System.Drawing.Point(31, 154);
            this.Phonelbl.Name = "Phonelbl";
            this.Phonelbl.Size = new System.Drawing.Size(62, 23);
            this.Phonelbl.TabIndex = 37;
            this.Phonelbl.Text = "Phone";
            // 
            // FullNamelbl
            // 
            this.FullNamelbl.AutoSize = true;
            this.FullNamelbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FullNamelbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FullNamelbl.Location = new System.Drawing.Point(31, 79);
            this.FullNamelbl.Name = "FullNamelbl";
            this.FullNamelbl.Size = new System.Drawing.Size(90, 23);
            this.FullNamelbl.TabIndex = 36;
            this.FullNamelbl.Text = "FullName";
            // 
            // StaffTypeIDlbl
            // 
            this.StaffTypeIDlbl.AutoSize = true;
            this.StaffTypeIDlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StaffTypeIDlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.StaffTypeIDlbl.Location = new System.Drawing.Point(35, 468);
            this.StaffTypeIDlbl.Name = "StaffTypeIDlbl";
            this.StaffTypeIDlbl.Size = new System.Drawing.Size(125, 23);
            this.StaffTypeIDlbl.TabIndex = 52;
            this.StaffTypeIDlbl.Text = "Staff Type ID";
            // 
            // ExperienceYeartxt
            // 
            this.ExperienceYeartxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExperienceYeartxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ExperienceYeartxt.Location = new System.Drawing.Point(37, 417);
            this.ExperienceYeartxt.Name = "ExperienceYeartxt";
            this.ExperienceYeartxt.Size = new System.Drawing.Size(205, 30);
            this.ExperienceYeartxt.TabIndex = 51;
            // 
            // ExperienceYearlbl
            // 
            this.ExperienceYearlbl.AutoSize = true;
            this.ExperienceYearlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExperienceYearlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ExperienceYearlbl.Location = new System.Drawing.Point(32, 380);
            this.ExperienceYearlbl.Name = "ExperienceYearlbl";
            this.ExperienceYearlbl.Size = new System.Drawing.Size(144, 23);
            this.ExperienceYearlbl.TabIndex = 50;
            this.ExperienceYearlbl.Text = "ExperienceYear";
            // 
            // StaffTypeIDCbox
            // 
            this.StaffTypeIDCbox.FormattingEnabled = true;
            this.StaffTypeIDCbox.Location = new System.Drawing.Point(35, 506);
            this.StaffTypeIDCbox.Name = "StaffTypeIDCbox";
            this.StaffTypeIDCbox.Size = new System.Drawing.Size(207, 24);
            this.StaffTypeIDCbox.TabIndex = 53;
            // 
            // Adlbl
            // 
            this.Adlbl.AutoSize = true;
            this.Adlbl.BackColor = System.Drawing.Color.Transparent;
            this.Adlbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adlbl.ForeColor = System.Drawing.Color.Transparent;
            this.Adlbl.Location = new System.Drawing.Point(356, 16);
            this.Adlbl.Name = "Adlbl";
            this.Adlbl.Size = new System.Drawing.Size(98, 46);
            this.Adlbl.TabIndex = 54;
            this.Adlbl.Text = "Staff";
            // 
            // Staff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 625);
            this.Controls.Add(this.Adlbl);
            this.Controls.Add(this.StaffTypeIDCbox);
            this.Controls.Add(this.StaffTypeIDlbl);
            this.Controls.Add(this.ExperienceYeartxt);
            this.Controls.Add(this.ExperienceYearlbl);
            this.Controls.Add(this.LicenseNumbertxt);
            this.Controls.Add(this.LicenseNumberlbl);
            this.Controls.Add(this.StaffIDtxt);
            this.Controls.Add(this.StaffIDlbl);
            this.Controls.Add(this.Staffgdview);
            this.Controls.Add(this.Dltbtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Emailtxt);
            this.Controls.Add(this.Phonetxt);
            this.Controls.Add(this.FullNametxt);
            this.Controls.Add(this.Emailbl);
            this.Controls.Add(this.Phonelbl);
            this.Controls.Add(this.FullNamelbl);
            this.Name = "Staff";
            this.Text = "Staff";
            this.Load += new System.EventHandler(this.Staff_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Staffgdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox LicenseNumbertxt;
        private System.Windows.Forms.Label LicenseNumberlbl;
        private System.Windows.Forms.TextBox StaffIDtxt;
        private System.Windows.Forms.Label StaffIDlbl;
        private System.Windows.Forms.DataGridView Staffgdview;
        private System.Windows.Forms.Button Dltbtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.TextBox Emailtxt;
        private System.Windows.Forms.TextBox Phonetxt;
        private System.Windows.Forms.TextBox FullNametxt;
        private System.Windows.Forms.Label Emailbl;
        private System.Windows.Forms.Label Phonelbl;
        private System.Windows.Forms.Label FullNamelbl;
        private System.Windows.Forms.Label StaffTypeIDlbl;
        private System.Windows.Forms.TextBox ExperienceYeartxt;
        private System.Windows.Forms.Label ExperienceYearlbl;
        private System.Windows.Forms.ComboBox StaffTypeIDCbox;
        private System.Windows.Forms.Label Adlbl;
    }
}