namespace MyWebApplication
{
    partial class Lorry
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
            this.Lorrytxt = new System.Windows.Forms.TextBox();
            this.Lorrylbl = new System.Windows.Forms.Label();
            this.lorrygdview = new System.Windows.Forms.DataGridView();
            this.Dltbtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Addbtn = new System.Windows.Forms.Button();
            this.Capacitytxt = new System.Windows.Forms.TextBox();
            this.lntxt = new System.Windows.Forms.TextBox();
            this.ContainerIDlbl = new System.Windows.Forms.Label();
            this.Capacitylbl = new System.Windows.Forms.Label();
            this.lnlbl = new System.Windows.Forms.Label();
            this.Containercbox = new System.Windows.Forms.ComboBox();
            this.llbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.lorrygdview)).BeginInit();
            this.SuspendLayout();
            // 
            // Lorrytxt
            // 
            this.Lorrytxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lorrytxt.Location = new System.Drawing.Point(34, 72);
            this.Lorrytxt.Name = "Lorrytxt";
            this.Lorrytxt.Size = new System.Drawing.Size(206, 30);
            this.Lorrytxt.TabIndex = 47;
            // 
            // Lorrylbl
            // 
            this.Lorrylbl.AutoSize = true;
            this.Lorrylbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lorrylbl.ForeColor = System.Drawing.Color.Transparent;
            this.Lorrylbl.Location = new System.Drawing.Point(31, 46);
            this.Lorrylbl.Name = "Lorrylbl";
            this.Lorrylbl.Size = new System.Drawing.Size(85, 23);
            this.Lorrylbl.TabIndex = 46;
            this.Lorrylbl.Text = "Lorry ID";
            // 
            // lorrygdview
            // 
            this.lorrygdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lorrygdview.Location = new System.Drawing.Point(274, 103);
            this.lorrygdview.Name = "lorrygdview";
            this.lorrygdview.RowHeadersWidth = 51;
            this.lorrygdview.RowTemplate.Height = 24;
            this.lorrygdview.Size = new System.Drawing.Size(505, 220);
            this.lorrygdview.TabIndex = 45;
            this.lorrygdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.lorrygdview_CellContentClick);
            // 
            // Dltbtn
            // 
            this.Dltbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dltbtn.Location = new System.Drawing.Point(638, 425);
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
            this.Updatebtn.Location = new System.Drawing.Point(342, 425);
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
            this.Addbtn.Location = new System.Drawing.Point(63, 425);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(75, 32);
            this.Addbtn.TabIndex = 42;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            // 
            // Capacitytxt
            // 
            this.Capacitytxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Capacitytxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Capacitytxt.Location = new System.Drawing.Point(33, 220);
            this.Capacitytxt.Name = "Capacitytxt";
            this.Capacitytxt.Size = new System.Drawing.Size(206, 30);
            this.Capacitytxt.TabIndex = 40;
            // 
            // lntxt
            // 
            this.lntxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lntxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lntxt.Location = new System.Drawing.Point(33, 145);
            this.lntxt.Name = "lntxt";
            this.lntxt.Size = new System.Drawing.Size(206, 30);
            this.lntxt.TabIndex = 39;
            // 
            // ContainerIDlbl
            // 
            this.ContainerIDlbl.AutoSize = true;
            this.ContainerIDlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ContainerIDlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ContainerIDlbl.Location = new System.Drawing.Point(31, 272);
            this.ContainerIDlbl.Name = "ContainerIDlbl";
            this.ContainerIDlbl.Size = new System.Drawing.Size(120, 23);
            this.ContainerIDlbl.TabIndex = 38;
            this.ContainerIDlbl.Text = "Container ID";
            // 
            // Capacitylbl
            // 
            this.Capacitylbl.AutoSize = true;
            this.Capacitylbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Capacitylbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Capacitylbl.Location = new System.Drawing.Point(30, 194);
            this.Capacitylbl.Name = "Capacitylbl";
            this.Capacitylbl.Size = new System.Drawing.Size(85, 23);
            this.Capacitylbl.TabIndex = 37;
            this.Capacitylbl.Text = "Capacity";
            // 
            // lnlbl
            // 
            this.lnlbl.AutoSize = true;
            this.lnlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lnlbl.Location = new System.Drawing.Point(30, 119);
            this.lnlbl.Name = "lnlbl";
            this.lnlbl.Size = new System.Drawing.Size(131, 23);
            this.lnlbl.TabIndex = 36;
            this.lnlbl.Text = "Lorry Number";
            // 
            // Containercbox
            // 
            this.Containercbox.FormattingEnabled = true;
            this.Containercbox.Location = new System.Drawing.Point(35, 298);
            this.Containercbox.Name = "Containercbox";
            this.Containercbox.Size = new System.Drawing.Size(205, 24);
            this.Containercbox.TabIndex = 48;
            // 
            // llbl
            // 
            this.llbl.AutoSize = true;
            this.llbl.BackColor = System.Drawing.Color.Transparent;
            this.llbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbl.ForeColor = System.Drawing.Color.Transparent;
            this.llbl.Location = new System.Drawing.Point(320, 9);
            this.llbl.Name = "llbl";
            this.llbl.Size = new System.Drawing.Size(114, 46);
            this.llbl.TabIndex = 49;
            this.llbl.Text = "Lorry";
            // 
            // Lorry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.llbl);
            this.Controls.Add(this.Containercbox);
            this.Controls.Add(this.Lorrytxt);
            this.Controls.Add(this.Lorrylbl);
            this.Controls.Add(this.lorrygdview);
            this.Controls.Add(this.Dltbtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Capacitytxt);
            this.Controls.Add(this.lntxt);
            this.Controls.Add(this.ContainerIDlbl);
            this.Controls.Add(this.Capacitylbl);
            this.Controls.Add(this.lnlbl);
            this.Name = "Lorry";
            this.Text = "Lorry";
            this.Load += new System.EventHandler(this.Lorry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lorrygdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox Lorrytxt;
        private System.Windows.Forms.Label Lorrylbl;
        private System.Windows.Forms.DataGridView lorrygdview;
        private System.Windows.Forms.Button Dltbtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.TextBox Capacitytxt;
        private System.Windows.Forms.TextBox lntxt;
        private System.Windows.Forms.Label ContainerIDlbl;
        private System.Windows.Forms.Label Capacitylbl;
        private System.Windows.Forms.Label lnlbl;
        private System.Windows.Forms.ComboBox Containercbox;
        private System.Windows.Forms.Label llbl;
    }
}