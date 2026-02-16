namespace School_Management_System_Design
{
    partial class Marks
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.SubjectCb = new System.Windows.Forms.ComboBox();
            this.MResetBtn = new System.Windows.Forms.Button();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.AddBtn = new System.Windows.Forms.Button();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.MMaarksLbl = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.MCourseLbl = new System.Windows.Forms.Button();
            this.StudentLbl = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.LogoutBtn = new System.Windows.Forms.Button();
            this.StudCb = new System.Windows.Forms.ComboBox();
            this.RemarksTb = new System.Windows.Forms.TextBox();
            this.ScoreTb = new System.Windows.Forms.TextBox();
            this.MarksDGV = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CSearchTb = new System.Windows.Forms.TextBox();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MarksDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Violet;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(362, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(516, 40);
            this.label1.TabIndex = 42;
            this.label1.Text = "Student Management System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Red;
            this.panel1.Location = new System.Drawing.Point(200, 427);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(988, 10);
            this.panel1.TabIndex = 41;
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.Color.Violet;
            this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox5.ForeColor = System.Drawing.Color.Black;
            this.textBox5.Location = new System.Drawing.Point(904, 63);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(116, 28);
            this.textBox5.TabIndex = 39;
            this.textBox5.Text = " Search";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // SubjectCb
            // 
            this.SubjectCb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectCb.FormattingEnabled = true;
            this.SubjectCb.Items.AddRange(new object[] {
            "Male ",
            "Female"});
            this.SubjectCb.Location = new System.Drawing.Point(538, 499);
            this.SubjectCb.Name = "SubjectCb";
            this.SubjectCb.Size = new System.Drawing.Size(175, 33);
            this.SubjectCb.TabIndex = 37;
            // 
            // MResetBtn
            // 
            this.MResetBtn.BackColor = System.Drawing.Color.Yellow;
            this.MResetBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MResetBtn.Location = new System.Drawing.Point(1058, 637);
            this.MResetBtn.Name = "MResetBtn";
            this.MResetBtn.Size = new System.Drawing.Size(130, 56);
            this.MResetBtn.TabIndex = 35;
            this.MResetBtn.Text = "Reset Fields";
            this.MResetBtn.UseVisualStyleBackColor = false;
            this.MResetBtn.Click += new System.EventHandler(this.MResetBtn_Click);
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.BackColor = System.Drawing.Color.Green;
            this.UpdateBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateBtn.Location = new System.Drawing.Point(528, 620);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(175, 73);
            this.UpdateBtn.TabIndex = 34;
            this.UpdateBtn.Text = "Update Student";
            this.UpdateBtn.UseVisualStyleBackColor = false;
            this.UpdateBtn.Click += new System.EventHandler(this.UpdateBtn_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.BackColor = System.Drawing.Color.Red;
            this.DeleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.Location = new System.Drawing.Point(752, 620);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(175, 73);
            this.DeleteBtn.TabIndex = 33;
            this.DeleteBtn.Text = "Delete Student";
            this.DeleteBtn.UseVisualStyleBackColor = false;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // AddBtn
            // 
            this.AddBtn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.AddBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddBtn.Location = new System.Drawing.Point(301, 620);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(175, 73);
            this.AddBtn.TabIndex = 32;
            this.AddBtn.Text = "Add Student";
            this.AddBtn.UseVisualStyleBackColor = false;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(200, 0);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(1149, 48);
            this.flowLayoutPanel2.TabIndex = 27;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Teal;
            this.flowLayoutPanel1.Controls.Add(this.panel2);
            this.flowLayoutPanel1.Controls.Add(this.panel3);
            this.flowLayoutPanel1.Controls.Add(this.panel4);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 776);
            this.flowLayoutPanel1.TabIndex = 26;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.linkLabel1);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(191, 69);
            this.panel2.TabIndex = 0;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.Black;
            this.linkLabel1.Location = new System.Drawing.Point(3, 25);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(175, 29);
            this.linkLabel1.TabIndex = 0;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Student MS 2.0";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.MMaarksLbl);
            this.panel3.Controls.Add(this.button8);
            this.panel3.Controls.Add(this.MCourseLbl);
            this.panel3.Controls.Add(this.StudentLbl);
            this.panel3.Location = new System.Drawing.Point(3, 78);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 293);
            this.panel3.TabIndex = 1;
            // 
            // MMaarksLbl
            // 
            this.MMaarksLbl.BackColor = System.Drawing.Color.Violet;
            this.MMaarksLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MMaarksLbl.Location = new System.Drawing.Point(35, 138);
            this.MMaarksLbl.Name = "MMaarksLbl";
            this.MMaarksLbl.Size = new System.Drawing.Size(111, 63);
            this.MMaarksLbl.TabIndex = 3;
            this.MMaarksLbl.Text = "Marks";
            this.MMaarksLbl.UseVisualStyleBackColor = false;
            this.MMaarksLbl.Click += new System.EventHandler(this.MMaarksLbl_Click);
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.Location = new System.Drawing.Point(22, 207);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(134, 70);
            this.button8.TabIndex = 2;
            this.button8.Text = "Dashboard";
            this.button8.UseVisualStyleBackColor = true;
            // 
            // MCourseLbl
            // 
            this.MCourseLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MCourseLbl.Location = new System.Drawing.Point(35, 70);
            this.MCourseLbl.Name = "MCourseLbl";
            this.MCourseLbl.Size = new System.Drawing.Size(111, 62);
            this.MCourseLbl.TabIndex = 1;
            this.MCourseLbl.Text = "Courses";
            this.MCourseLbl.UseVisualStyleBackColor = true;
            this.MCourseLbl.Click += new System.EventHandler(this.MCourseLbl_Click);
            // 
            // StudentLbl
            // 
            this.StudentLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentLbl.Location = new System.Drawing.Point(35, 10);
            this.StudentLbl.Name = "StudentLbl";
            this.StudentLbl.Size = new System.Drawing.Size(111, 54);
            this.StudentLbl.TabIndex = 0;
            this.StudentLbl.Text = "Student";
            this.StudentLbl.UseVisualStyleBackColor = true;
            this.StudentLbl.Click += new System.EventHandler(this.StudentLbl_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.LogoutBtn);
            this.panel4.Location = new System.Drawing.Point(3, 377);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(191, 290);
            this.panel4.TabIndex = 26;
            // 
            // LogoutBtn
            // 
            this.LogoutBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogoutBtn.Location = new System.Drawing.Point(22, 223);
            this.LogoutBtn.Name = "LogoutBtn";
            this.LogoutBtn.Size = new System.Drawing.Size(134, 64);
            this.LogoutBtn.TabIndex = 4;
            this.LogoutBtn.Text = "Log Out";
            this.LogoutBtn.UseVisualStyleBackColor = true;
            this.LogoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);
            // 
            // StudCb
            // 
            this.StudCb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudCb.FormattingEnabled = true;
            this.StudCb.Items.AddRange(new object[] {
            "Male ",
            "Female"});
            this.StudCb.Location = new System.Drawing.Point(301, 499);
            this.StudCb.Name = "StudCb";
            this.StudCb.Size = new System.Drawing.Size(175, 33);
            this.StudCb.TabIndex = 43;
            // 
            // RemarksTb
            // 
            this.RemarksTb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.RemarksTb.Location = new System.Drawing.Point(774, 490);
            this.RemarksTb.Multiline = true;
            this.RemarksTb.Name = "RemarksTb";
            this.RemarksTb.Size = new System.Drawing.Size(414, 64);
            this.RemarksTb.TabIndex = 44;
            // 
            // ScoreTb
            // 
            this.ScoreTb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ScoreTb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreTb.ForeColor = System.Drawing.Color.Black;
            this.ScoreTb.Location = new System.Drawing.Point(301, 578);
            this.ScoreTb.Name = "ScoreTb";
            this.ScoreTb.Size = new System.Drawing.Size(179, 28);
            this.ScoreTb.TabIndex = 45;
            this.ScoreTb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // MarksDGV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.MediumTurquoise;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.ForestGreen;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.MarksDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.MarksDGV.BackgroundColor = System.Drawing.Color.White;
            this.MarksDGV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.MarksDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.MarksDGV.Location = new System.Drawing.Point(209, 102);
            this.MarksDGV.Name = "MarksDGV";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MediumTurquoise;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.MarksDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.MarksDGV.RowHeadersWidth = 62;
            this.MarksDGV.RowTemplate.Height = 28;
            this.MarksDGV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.MarksDGV.Size = new System.Drawing.Size(979, 319);
            this.MarksDGV.TabIndex = 46;
            this.MarksDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.MarksDGV_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Cyan;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(306, 460);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 27);
            this.label2.TabIndex = 47;
            this.label2.Text = "Student F Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Cyan;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(538, 460);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 27);
            this.label3.TabIndex = 48;
            this.label3.Text = "Subject Select";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Cyan;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(306, 545);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 27);
            this.label4.TabIndex = 49;
            this.label4.Text = "Score";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Cyan;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(774, 460);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 27);
            this.label5.TabIndex = 50;
            this.label5.Text = "Remarks";
            // 
            // CSearchTb
            // 
            this.CSearchTb.BackColor = System.Drawing.Color.Khaki;
            this.CSearchTb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CSearchTb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CSearchTb.ForeColor = System.Drawing.Color.Black;
            this.CSearchTb.Location = new System.Drawing.Point(1026, 63);
            this.CSearchTb.Name = "CSearchTb";
            this.CSearchTb.Size = new System.Drawing.Size(162, 28);
            this.CSearchTb.TabIndex = 51;
            this.CSearchTb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Marks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Violet;
            this.ClientSize = new System.Drawing.Size(1349, 776);
            this.Controls.Add(this.CSearchTb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.MarksDGV);
            this.Controls.Add(this.ScoreTb);
            this.Controls.Add(this.RemarksTb);
            this.Controls.Add(this.StudCb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.SubjectCb);
            this.Controls.Add(this.MResetBtn);
            this.Controls.Add(this.UpdateBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.AddBtn);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Marks";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MarksDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.ComboBox SubjectCb;
        private System.Windows.Forms.Button MResetBtn;
        private System.Windows.Forms.Button UpdateBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button MMaarksLbl;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button MCourseLbl;
        private System.Windows.Forms.Button StudentLbl;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button LogoutBtn;
        private System.Windows.Forms.ComboBox StudCb;
        private System.Windows.Forms.TextBox RemarksTb;
        private System.Windows.Forms.TextBox ScoreTb;
        private System.Windows.Forms.DataGridView MarksDGV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox CSearchTb;
    }
}
