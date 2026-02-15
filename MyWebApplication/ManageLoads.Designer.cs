namespace MyWebApplication
{
    partial class ManageLoads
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Descriptionlbl = new System.Windows.Forms.Label();
            this.Weightlbl = new System.Windows.Forms.Label();
            this.Descriptiontxt = new System.Windows.Forms.TextBox();
            this.Weighttxt = new System.Windows.Forms.TextBox();
            this.Addbtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.dltbtn = new System.Windows.Forms.Button();
            this.ManageLoadsgrdview = new System.Windows.Forms.DataGridView();
            this.Loadtxt = new System.Windows.Forms.TextBox();
            this.Loadidlbl = new System.Windows.Forms.Label();
            this.Adlbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ManageLoadsgrdview)).BeginInit();
            this.SuspendLayout();
            // 
            // Descriptionlbl
            // 
            this.Descriptionlbl.AutoSize = true;
            this.Descriptionlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Descriptionlbl.Location = new System.Drawing.Point(55, 119);
            this.Descriptionlbl.Name = "Descriptionlbl";
            this.Descriptionlbl.Size = new System.Drawing.Size(106, 23);
            this.Descriptionlbl.TabIndex = 0;
            this.Descriptionlbl.Text = "Description";
            // 
            // Weightlbl
            // 
            this.Weightlbl.AutoSize = true;
            this.Weightlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Weightlbl.Location = new System.Drawing.Point(55, 195);
            this.Weightlbl.Name = "Weightlbl";
            this.Weightlbl.Size = new System.Drawing.Size(70, 23);
            this.Weightlbl.TabIndex = 1;
            this.Weightlbl.Text = "Weight";
            // 
            // Descriptiontxt
            // 
            this.Descriptiontxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Descriptiontxt.Location = new System.Drawing.Point(58, 145);
            this.Descriptiontxt.Name = "Descriptiontxt";
            this.Descriptiontxt.Size = new System.Drawing.Size(314, 30);
            this.Descriptiontxt.TabIndex = 2;
            // 
            // Weighttxt
            // 
            this.Weighttxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Weighttxt.Location = new System.Drawing.Point(59, 221);
            this.Weighttxt.Name = "Weighttxt";
            this.Weighttxt.Size = new System.Drawing.Size(313, 30);
            this.Weighttxt.TabIndex = 3;
            // 
            // Addbtn
            // 
            this.Addbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Addbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Addbtn.Location = new System.Drawing.Point(59, 492);
            this.Addbtn.Name = "Addbtn";
            this.Addbtn.Size = new System.Drawing.Size(103, 37);
            this.Addbtn.TabIndex = 4;
            this.Addbtn.Text = "Add";
            this.Addbtn.UseVisualStyleBackColor = true;
            this.Addbtn.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // Updatebtn
            // 
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Updatebtn.Location = new System.Drawing.Point(337, 492);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(101, 34);
            this.Updatebtn.TabIndex = 5;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = true;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // dltbtn
            // 
            this.dltbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dltbtn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dltbtn.Location = new System.Drawing.Point(645, 492);
            this.dltbtn.Name = "dltbtn";
            this.dltbtn.Size = new System.Drawing.Size(110, 34);
            this.dltbtn.TabIndex = 6;
            this.dltbtn.Text = "Delete ";
            this.dltbtn.UseVisualStyleBackColor = true;
            this.dltbtn.Click += new System.EventHandler(this.dltbtn_Click);
            // 
            // ManageLoadsgrdview
            // 
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.ManageLoadsgrdview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ManageLoadsgrdview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.ManageLoadsgrdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ManageLoadsgrdview.Location = new System.Drawing.Point(182, 285);
            this.ManageLoadsgrdview.Name = "ManageLoadsgrdview";
            this.ManageLoadsgrdview.RowHeadersWidth = 51;
            this.ManageLoadsgrdview.RowTemplate.Height = 24;
            this.ManageLoadsgrdview.Size = new System.Drawing.Size(444, 184);
            this.ManageLoadsgrdview.TabIndex = 7;
            this.ManageLoadsgrdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ManageLoadsgrdview_CellContentClick);
            // 
            // Loadtxt
            // 
            this.Loadtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Loadtxt.Location = new System.Drawing.Point(59, 71);
            this.Loadtxt.Name = "Loadtxt";
            this.Loadtxt.Size = new System.Drawing.Size(314, 30);
            this.Loadtxt.TabIndex = 9;
            // 
            // Loadidlbl
            // 
            this.Loadidlbl.AutoSize = true;
            this.Loadidlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Loadidlbl.Location = new System.Drawing.Point(56, 45);
            this.Loadidlbl.Name = "Loadidlbl";
            this.Loadidlbl.Size = new System.Drawing.Size(79, 23);
            this.Loadidlbl.TabIndex = 8;
            this.Loadidlbl.Text = "Load ID";
            // 
            // Adlbl
            // 
            this.Adlbl.AutoSize = true;
            this.Adlbl.BackColor = System.Drawing.Color.Transparent;
            this.Adlbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adlbl.ForeColor = System.Drawing.Color.Transparent;
            this.Adlbl.Location = new System.Drawing.Point(429, 9);
            this.Adlbl.Name = "Adlbl";
            this.Adlbl.Size = new System.Drawing.Size(104, 46);
            this.Adlbl.TabIndex = 10;
            this.Adlbl.Text = "Load";
            // 
            // ManageLoads
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(800, 557);
            this.Controls.Add(this.Adlbl);
            this.Controls.Add(this.Loadtxt);
            this.Controls.Add(this.Loadidlbl);
            this.Controls.Add(this.ManageLoadsgrdview);
            this.Controls.Add(this.dltbtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Addbtn);
            this.Controls.Add(this.Weighttxt);
            this.Controls.Add(this.Descriptiontxt);
            this.Controls.Add(this.Weightlbl);
            this.Controls.Add(this.Descriptionlbl);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "ManageLoads";
            this.Text = "ManageLoads";
            this.Load += new System.EventHandler(this.ManageLoads_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ManageLoadsgrdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Descriptionlbl;
        private System.Windows.Forms.Label Weightlbl;
        private System.Windows.Forms.TextBox Descriptiontxt;
        private System.Windows.Forms.TextBox Weighttxt;
        private System.Windows.Forms.Button Addbtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button dltbtn;
        private System.Windows.Forms.DataGridView ManageLoadsgrdview;
        private System.Windows.Forms.TextBox Loadtxt;
        private System.Windows.Forms.Label Loadidlbl;
        private System.Windows.Forms.Label Adlbl;
    }
}