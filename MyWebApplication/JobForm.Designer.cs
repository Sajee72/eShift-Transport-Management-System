namespace MyWebApplication
{
    partial class JobForm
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
            this.Joblbl = new System.Windows.Forms.Label();
            this.transcbox = new System.Windows.Forms.ComboBox();
            this.jobtxt = new System.Windows.Forms.TextBox();
            this.jobidlbl = new System.Windows.Forms.Label();
            this.Jobgdview = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.declinebtn = new System.Windows.Forms.Button();
            this.Acceptbtn = new System.Windows.Forms.Button();
            this.desttxt = new System.Windows.Forms.TextBox();
            this.starttxt = new System.Windows.Forms.TextBox();
            this.IDlbl = new System.Windows.Forms.Label();
            this.destlbl = new System.Windows.Forms.Label();
            this.Startlbl = new System.Windows.Forms.Label();
            this.Statuslbl = new System.Windows.Forms.Label();
            this.Statustxt = new System.Windows.Forms.TextBox();
            this.backbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Jobgdview)).BeginInit();
            this.SuspendLayout();
            // 
            // Joblbl
            // 
            this.Joblbl.AutoSize = true;
            this.Joblbl.BackColor = System.Drawing.Color.Transparent;
            this.Joblbl.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Joblbl.ForeColor = System.Drawing.Color.Transparent;
            this.Joblbl.Location = new System.Drawing.Point(316, 1);
            this.Joblbl.Name = "Joblbl";
            this.Joblbl.Size = new System.Drawing.Size(80, 46);
            this.Joblbl.TabIndex = 62;
            this.Joblbl.Text = "Job";
            // 
            // transcbox
            // 
            this.transcbox.FormattingEnabled = true;
            this.transcbox.Location = new System.Drawing.Point(31, 290);
            this.transcbox.Name = "transcbox";
            this.transcbox.Size = new System.Drawing.Size(205, 24);
            this.transcbox.TabIndex = 61;
            // 
            // jobtxt
            // 
            this.jobtxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.jobtxt.Location = new System.Drawing.Point(30, 64);
            this.jobtxt.Name = "jobtxt";
            this.jobtxt.Size = new System.Drawing.Size(206, 30);
            this.jobtxt.TabIndex = 60;
            // 
            // jobidlbl
            // 
            this.jobidlbl.AutoSize = true;
            this.jobidlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.jobidlbl.ForeColor = System.Drawing.Color.Transparent;
            this.jobidlbl.Location = new System.Drawing.Point(27, 38);
            this.jobidlbl.Name = "jobidlbl";
            this.jobidlbl.Size = new System.Drawing.Size(66, 23);
            this.jobidlbl.TabIndex = 59;
            this.jobidlbl.Text = "Job ID";
            // 
            // Jobgdview
            // 
            this.Jobgdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Jobgdview.Location = new System.Drawing.Point(305, 94);
            this.Jobgdview.Name = "Jobgdview";
            this.Jobgdview.RowHeadersWidth = 51;
            this.Jobgdview.RowTemplate.Height = 24;
            this.Jobgdview.Size = new System.Drawing.Size(1153, 220);
            this.Jobgdview.TabIndex = 58;
            this.Jobgdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Jobgdview_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updatebtn.Location = new System.Drawing.Point(1226, 495);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(80, 32);
            this.updatebtn.TabIndex = 57;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // declinebtn
            // 
            this.declinebtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.declinebtn.Location = new System.Drawing.Point(282, 495);
            this.declinebtn.Name = "declinebtn";
            this.declinebtn.Size = new System.Drawing.Size(89, 32);
            this.declinebtn.TabIndex = 56;
            this.declinebtn.Text = "Decline ";
            this.declinebtn.UseVisualStyleBackColor = true;
            this.declinebtn.Click += new System.EventHandler(this.declinebtn_Click);
            // 
            // Acceptbtn
            // 
            this.Acceptbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Acceptbtn.Location = new System.Drawing.Point(46, 495);
            this.Acceptbtn.Name = "Acceptbtn";
            this.Acceptbtn.Size = new System.Drawing.Size(86, 32);
            this.Acceptbtn.TabIndex = 55;
            this.Acceptbtn.Text = "Accept";
            this.Acceptbtn.UseVisualStyleBackColor = true;
            this.Acceptbtn.Click += new System.EventHandler(this.Acceptbtn_Click);
            // 
            // desttxt
            // 
            this.desttxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desttxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.desttxt.Location = new System.Drawing.Point(29, 212);
            this.desttxt.Name = "desttxt";
            this.desttxt.Size = new System.Drawing.Size(206, 30);
            this.desttxt.TabIndex = 54;
            // 
            // starttxt
            // 
            this.starttxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.starttxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.starttxt.Location = new System.Drawing.Point(29, 137);
            this.starttxt.Name = "starttxt";
            this.starttxt.Size = new System.Drawing.Size(206, 30);
            this.starttxt.TabIndex = 53;
            // 
            // IDlbl
            // 
            this.IDlbl.AutoSize = true;
            this.IDlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IDlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.IDlbl.Location = new System.Drawing.Point(27, 264);
            this.IDlbl.Name = "IDlbl";
            this.IDlbl.Size = new System.Drawing.Size(160, 23);
            this.IDlbl.TabIndex = 52;
            this.IDlbl.Text = "Transport Unit ID";
            // 
            // destlbl
            // 
            this.destlbl.AutoSize = true;
            this.destlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.destlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.destlbl.Location = new System.Drawing.Point(26, 186);
            this.destlbl.Name = "destlbl";
            this.destlbl.Size = new System.Drawing.Size(106, 23);
            this.destlbl.TabIndex = 51;
            this.destlbl.Text = "Destination";
            // 
            // Startlbl
            // 
            this.Startlbl.AutoSize = true;
            this.Startlbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Startlbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Startlbl.Location = new System.Drawing.Point(26, 111);
            this.Startlbl.Name = "Startlbl";
            this.Startlbl.Size = new System.Drawing.Size(132, 23);
            this.Startlbl.TabIndex = 50;
            this.Startlbl.Text = "Start Location";
            // 
            // Statuslbl
            // 
            this.Statuslbl.AutoSize = true;
            this.Statuslbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Statuslbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Statuslbl.Location = new System.Drawing.Point(27, 334);
            this.Statuslbl.Name = "Statuslbl";
            this.Statuslbl.Size = new System.Drawing.Size(63, 23);
            this.Statuslbl.TabIndex = 63;
            this.Statuslbl.Text = "Status";
            // 
            // Statustxt
            // 
            this.Statustxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Statustxt.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Statustxt.Location = new System.Drawing.Point(31, 376);
            this.Statustxt.Name = "Statustxt";
            this.Statustxt.Size = new System.Drawing.Size(206, 30);
            this.Statustxt.TabIndex = 64;
            this.Statustxt.TextChanged += new System.EventHandler(this.Statustxt_TextChanged);
            // 
            // backbtn
            // 
            this.backbtn.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbtn.Location = new System.Drawing.Point(1039, 495);
            this.backbtn.Name = "backbtn";
            this.backbtn.Size = new System.Drawing.Size(89, 32);
            this.backbtn.TabIndex = 65;
            this.backbtn.Text = "Back";
            this.backbtn.UseVisualStyleBackColor = true;
            // 
            // JobForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1509, 552);
            this.Controls.Add(this.backbtn);
            this.Controls.Add(this.Statustxt);
            this.Controls.Add(this.Statuslbl);
            this.Controls.Add(this.Joblbl);
            this.Controls.Add(this.transcbox);
            this.Controls.Add(this.jobtxt);
            this.Controls.Add(this.jobidlbl);
            this.Controls.Add(this.Jobgdview);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.declinebtn);
            this.Controls.Add(this.Acceptbtn);
            this.Controls.Add(this.desttxt);
            this.Controls.Add(this.starttxt);
            this.Controls.Add(this.IDlbl);
            this.Controls.Add(this.destlbl);
            this.Controls.Add(this.Startlbl);
            this.Name = "JobForm";
            this.Text = "JobForm";
            this.Load += new System.EventHandler(this.JobForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Jobgdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Joblbl;
        private System.Windows.Forms.ComboBox transcbox;
        private System.Windows.Forms.TextBox jobtxt;
        private System.Windows.Forms.Label jobidlbl;
        private System.Windows.Forms.DataGridView Jobgdview;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button declinebtn;
        private System.Windows.Forms.Button Acceptbtn;
        private System.Windows.Forms.TextBox desttxt;
        private System.Windows.Forms.TextBox starttxt;
        private System.Windows.Forms.Label IDlbl;
        private System.Windows.Forms.Label destlbl;
        private System.Windows.Forms.Label Startlbl;
        private System.Windows.Forms.Label Statuslbl;
        private System.Windows.Forms.TextBox Statustxt;
        private System.Windows.Forms.Button backbtn;
    }
}