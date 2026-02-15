namespace MyWebApplication
{
    partial class Login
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
            this.Usernamelbl = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.Usertxt = new System.Windows.Forms.TextBox();
            this.Usertypecobx = new System.Windows.Forms.ComboBox();
            this.Passwordlbl = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.passwordtxtbox = new System.Windows.Forms.TextBox();
            this.Exitbtn = new System.Windows.Forms.Button();
            this.Adlbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Usernamelbl
            // 
            this.Usernamelbl.AutoSize = true;
            this.Usernamelbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usernamelbl.Location = new System.Drawing.Point(487, 81);
            this.Usernamelbl.Name = "Usernamelbl";
            this.Usernamelbl.Size = new System.Drawing.Size(95, 23);
            this.Usernamelbl.TabIndex = 0;
            this.Usernamelbl.Text = "Username";
            this.Usernamelbl.Click += new System.EventHandler(this.Usernamelbl_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(372, 394);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 33);
            this.button1.TabIndex = 1;
            this.button1.Text = "Login ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Loginbtn);
            // 
            // Usertxt
            // 
            this.Usertxt.Location = new System.Drawing.Point(491, 107);
            this.Usertxt.Multiline = true;
            this.Usertxt.Name = "Usertxt";
            this.Usertxt.Size = new System.Drawing.Size(243, 40);
            this.Usertxt.TabIndex = 2;
            this.Usertxt.TextChanged += new System.EventHandler(this.Usertxt_TextChanged);
            // 
            // Usertypecobx
            // 
            this.Usertypecobx.AccessibleName = "";
            this.Usertypecobx.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Usertypecobx.FormattingEnabled = true;
            this.Usertypecobx.Location = new System.Drawing.Point(491, 275);
            this.Usertypecobx.Name = "Usertypecobx";
            this.Usertypecobx.Size = new System.Drawing.Size(243, 24);
            this.Usertypecobx.TabIndex = 3;
            this.Usertypecobx.UseWaitCursor = true;
            // 
            // Passwordlbl
            // 
            this.Passwordlbl.AutoSize = true;
            this.Passwordlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passwordlbl.Location = new System.Drawing.Point(487, 167);
            this.Passwordlbl.Name = "Passwordlbl";
            this.Passwordlbl.Size = new System.Drawing.Size(90, 23);
            this.Passwordlbl.TabIndex = 4;
            this.Passwordlbl.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(487, 249);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "User Type";
            // 
            // passwordtxtbox
            // 
            this.passwordtxtbox.Location = new System.Drawing.Point(491, 193);
            this.passwordtxtbox.Multiline = true;
            this.passwordtxtbox.Name = "passwordtxtbox";
            this.passwordtxtbox.Size = new System.Drawing.Size(243, 37);
            this.passwordtxtbox.TabIndex = 12;
            // 
            // Exitbtn
            // 
            this.Exitbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exitbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Exitbtn.Location = new System.Drawing.Point(865, 394);
            this.Exitbtn.Name = "Exitbtn";
            this.Exitbtn.Size = new System.Drawing.Size(75, 33);
            this.Exitbtn.TabIndex = 13;
            this.Exitbtn.Text = "Exit";
            this.Exitbtn.UseVisualStyleBackColor = true;
            // 
            // Adlbl
            // 
            this.Adlbl.AutoSize = true;
            this.Adlbl.BackColor = System.Drawing.Color.Transparent;
            this.Adlbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adlbl.ForeColor = System.Drawing.Color.Transparent;
            this.Adlbl.Location = new System.Drawing.Point(59, 22);
            this.Adlbl.Name = "Adlbl";
            this.Adlbl.Size = new System.Drawing.Size(267, 46);
            this.Adlbl.TabIndex = 14;
            this.Adlbl.Text = "E-Shift System";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1215, 609);
            this.Controls.Add(this.Adlbl);
            this.Controls.Add(this.Exitbtn);
            this.Controls.Add(this.passwordtxtbox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Passwordlbl);
            this.Controls.Add(this.Usertypecobx);
            this.Controls.Add(this.Usertxt);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Usernamelbl);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "Login";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Usernamelbl;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox Usertxt;
        private System.Windows.Forms.ComboBox Usertypecobx;
        private System.Windows.Forms.Label Passwordlbl;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox passwordtxtbox;
        private System.Windows.Forms.Button Exitbtn;
        private System.Windows.Forms.Label Adlbl;
    }
}

