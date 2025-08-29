
namespace GenerateReport
{
    partial class AddStudentSubjectsForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_main = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.dataGridView_stdSubjects = new System.Windows.Forms.DataGridView();
            this.panel7 = new System.Windows.Forms.Panel();
            this.button_search = new System.Windows.Forms.Button();
            this.label_search = new System.Windows.Forms.Label();
            this.textBox_search = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_sy = new System.Windows.Forms.TextBox();
            this.textBox_block = new System.Windows.Forms.TextBox();
            this.textBox_year = new System.Windows.Forms.TextBox();
            this.textBox_course = new System.Windows.Forms.TextBox();
            this.textBox_mname = new System.Windows.Forms.TextBox();
            this.textBox_fname = new System.Windows.Forms.TextBox();
            this.textBox_desc = new System.Windows.Forms.TextBox();
            this.textBox_lname = new System.Windows.Forms.TextBox();
            this.textBox_totalUnits = new System.Windows.Forms.TextBox();
            this.textBox_preQ = new System.Windows.Forms.TextBox();
            this.textBox_labUnits = new System.Windows.Forms.TextBox();
            this.textBox_lecUnits = new System.Windows.Forms.TextBox();
            this.textBox_code = new System.Windows.Forms.TextBox();
            this.textBox_sem = new System.Windows.Forms.TextBox();
            this.textBox_stdNo = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.button_clear = new System.Windows.Forms.Button();
            this.button_add = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel_main.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_stdSubjects)).BeginInit();
            this.panel7.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(994, 36);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(539, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADD STUDENT SUBJECTS";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel_main
            // 
            this.panel_main.Controls.Add(this.panel3);
            this.panel_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_main.Location = new System.Drawing.Point(0, 36);
            this.panel_main.Name = "panel_main";
            this.panel_main.Padding = new System.Windows.Forms.Padding(10);
            this.panel_main.Size = new System.Drawing.Size(994, 480);
            this.panel_main.TabIndex = 3;
            this.panel_main.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_main_Paint);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(10, 10);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(974, 460);
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel8);
            this.panel2.Controls.Add(this.panel7);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.panel2.Size = new System.Drawing.Size(974, 137);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.dataGridView_stdSubjects);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(0, 29);
            this.panel8.Name = "panel8";
            this.panel8.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.panel8.Size = new System.Drawing.Size(974, 98);
            this.panel8.TabIndex = 2;
            this.panel8.Paint += new System.Windows.Forms.PaintEventHandler(this.panel8_Paint);
            // 
            // dataGridView_stdSubjects
            // 
            this.dataGridView_stdSubjects.AllowUserToAddRows = false;
            this.dataGridView_stdSubjects.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_stdSubjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_stdSubjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_stdSubjects.Location = new System.Drawing.Point(0, 5);
            this.dataGridView_stdSubjects.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView_stdSubjects.Name = "dataGridView_stdSubjects";
            this.dataGridView_stdSubjects.ReadOnly = true;
            this.dataGridView_stdSubjects.RowHeadersWidth = 51;
            this.dataGridView_stdSubjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_stdSubjects.Size = new System.Drawing.Size(974, 93);
            this.dataGridView_stdSubjects.TabIndex = 0;
            this.dataGridView_stdSubjects.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_stdSubjects_CellContentClick);
            this.dataGridView_stdSubjects.Click += new System.EventHandler(this.dataGridView_stdSubjects_Click);
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.button_search);
            this.panel7.Controls.Add(this.label_search);
            this.panel7.Controls.Add(this.textBox_search);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(974, 29);
            this.panel7.TabIndex = 1;
            this.panel7.Paint += new System.Windows.Forms.PaintEventHandler(this.panel7_Paint);
            // 
            // button_search
            // 
            this.button_search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.button_search.FlatAppearance.BorderSize = 0;
            this.button_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_search.Font = new System.Drawing.Font("Century Gothic", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_search.ForeColor = System.Drawing.Color.White;
            this.button_search.Location = new System.Drawing.Point(909, 1);
            this.button_search.Name = "button_search";
            this.button_search.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.button_search.Size = new System.Drawing.Size(63, 22);
            this.button_search.TabIndex = 6;
            this.button_search.Text = "Search";
            this.button_search.UseVisualStyleBackColor = false;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // label_search
            // 
            this.label_search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_search.AutoSize = true;
            this.label_search.BackColor = System.Drawing.Color.White;
            this.label_search.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_search.ForeColor = System.Drawing.Color.DimGray;
            this.label_search.Location = new System.Drawing.Point(700, 4);
            this.label_search.Name = "label_search";
            this.label_search.Size = new System.Drawing.Size(57, 19);
            this.label_search.TabIndex = 0;
            this.label_search.Text = "Search";
            this.label_search.Click += new System.EventHandler(this.label_search_Click);
            // 
            // textBox_search
            // 
            this.textBox_search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_search.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_search.Location = new System.Drawing.Point(688, 1);
            this.textBox_search.Name = "textBox_search";
            this.textBox_search.Size = new System.Drawing.Size(217, 26);
            this.textBox_search.TabIndex = 1;
            this.textBox_search.TextChanged += new System.EventHandler(this.textBox_search_TextChanged);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 137);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(974, 13);
            this.panel4.TabIndex = 0;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.label11);
            this.panel5.Controls.Add(this.label10);
            this.panel5.Controls.Add(this.label9);
            this.panel5.Controls.Add(this.label6);
            this.panel5.Controls.Add(this.label5);
            this.panel5.Controls.Add(this.label4);
            this.panel5.Controls.Add(this.label8);
            this.panel5.Controls.Add(this.label7);
            this.panel5.Controls.Add(this.label14);
            this.panel5.Controls.Add(this.label18);
            this.panel5.Controls.Add(this.label17);
            this.panel5.Controls.Add(this.label16);
            this.panel5.Controls.Add(this.label15);
            this.panel5.Controls.Add(this.label13);
            this.panel5.Controls.Add(this.label3);
            this.panel5.Controls.Add(this.textBox_sy);
            this.panel5.Controls.Add(this.textBox_block);
            this.panel5.Controls.Add(this.textBox_year);
            this.panel5.Controls.Add(this.textBox_course);
            this.panel5.Controls.Add(this.textBox_mname);
            this.panel5.Controls.Add(this.textBox_fname);
            this.panel5.Controls.Add(this.textBox_desc);
            this.panel5.Controls.Add(this.textBox_lname);
            this.panel5.Controls.Add(this.textBox_totalUnits);
            this.panel5.Controls.Add(this.textBox_preQ);
            this.panel5.Controls.Add(this.textBox_labUnits);
            this.panel5.Controls.Add(this.textBox_lecUnits);
            this.panel5.Controls.Add(this.textBox_code);
            this.panel5.Controls.Add(this.textBox_sem);
            this.panel5.Controls.Add(this.textBox_stdNo);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.label2);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(0, 150);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(974, 267);
            this.panel5.TabIndex = 3;
            this.panel5.Paint += new System.Windows.Forms.PaintEventHandler(this.panel5_Paint);
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.White;
            this.label11.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(445, 110);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(89, 19);
            this.label11.TabIndex = 0;
            this.label11.Text = "School Year";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(282, 110);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 19);
            this.label10.TabIndex = 0;
            this.label10.Text = "Block";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(157, 110);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(38, 19);
            this.label9.TabIndex = 0;
            this.label9.Text = "Sem";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(685, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 19);
            this.label6.TabIndex = 0;
            this.label6.Text = "Middle Name";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(445, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "First Name";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(282, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Last Name";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(685, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(39, 19);
            this.label8.TabIndex = 0;
            this.label8.Text = "Year";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.Location = new System.Drawing.Point(157, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 19);
            this.label7.TabIndex = 0;
            this.label7.Text = "Course";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.White;
            this.label14.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(282, 179);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(85, 19);
            this.label14.TabIndex = 0;
            this.label14.Text = "Description";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // label18
            // 
            this.label18.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.White;
            this.label18.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.DimGray;
            this.label18.Location = new System.Drawing.Point(534, 218);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(76, 19);
            this.label18.TabIndex = 0;
            this.label18.Text = "Total Units";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // label17
            // 
            this.label17.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.White;
            this.label17.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.DimGray;
            this.label17.Location = new System.Drawing.Point(408, 218);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(42, 19);
            this.label17.TabIndex = 0;
            this.label17.Text = "PreQ";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // label16
            // 
            this.label16.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.DimGray;
            this.label16.Location = new System.Drawing.Point(282, 218);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(70, 19);
            this.label16.TabIndex = 0;
            this.label16.Text = "Lab Units";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.DimGray;
            this.label15.Location = new System.Drawing.Point(158, 218);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(68, 19);
            this.label15.TabIndex = 0;
            this.label15.Text = "Lec Units";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.Location = new System.Drawing.Point(157, 179);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(48, 19);
            this.label13.TabIndex = 0;
            this.label13.Text = "Code";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(157, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 19);
            this.label3.TabIndex = 0;
            this.label3.Text = "Student ID No.";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // textBox_sy
            // 
            this.textBox_sy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_sy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_sy.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_sy.Location = new System.Drawing.Point(435, 121);
            this.textBox_sy.Name = "textBox_sy";
            this.textBox_sy.ReadOnly = true;
            this.textBox_sy.Size = new System.Drawing.Size(235, 26);
            this.textBox_sy.TabIndex = 1;
            this.textBox_sy.TextChanged += new System.EventHandler(this.textBox_sy_TextChanged);
            // 
            // textBox_block
            // 
            this.textBox_block.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_block.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_block.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_block.Location = new System.Drawing.Point(274, 121);
            this.textBox_block.Name = "textBox_block";
            this.textBox_block.ReadOnly = true;
            this.textBox_block.Size = new System.Drawing.Size(156, 26);
            this.textBox_block.TabIndex = 1;
            this.textBox_block.TextChanged += new System.EventHandler(this.textBox_block_TextChanged);
            // 
            // textBox_year
            // 
            this.textBox_year.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_year.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_year.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_year.Location = new System.Drawing.Point(676, 83);
            this.textBox_year.Name = "textBox_year";
            this.textBox_year.ReadOnly = true;
            this.textBox_year.Size = new System.Drawing.Size(156, 26);
            this.textBox_year.TabIndex = 1;
            this.textBox_year.TextChanged += new System.EventHandler(this.textBox_year_TextChanged);
            // 
            // textBox_course
            // 
            this.textBox_course.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_course.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_course.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_course.Location = new System.Drawing.Point(147, 83);
            this.textBox_course.Name = "textBox_course";
            this.textBox_course.ReadOnly = true;
            this.textBox_course.Size = new System.Drawing.Size(523, 26);
            this.textBox_course.TabIndex = 1;
            this.textBox_course.TextChanged += new System.EventHandler(this.textBox_course_TextChanged);
            // 
            // textBox_mname
            // 
            this.textBox_mname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_mname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_mname.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_mname.Location = new System.Drawing.Point(676, 43);
            this.textBox_mname.Name = "textBox_mname";
            this.textBox_mname.ReadOnly = true;
            this.textBox_mname.Size = new System.Drawing.Size(156, 26);
            this.textBox_mname.TabIndex = 1;
            this.textBox_mname.TextChanged += new System.EventHandler(this.textBox_mname_TextChanged);
            // 
            // textBox_fname
            // 
            this.textBox_fname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_fname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_fname.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_fname.Location = new System.Drawing.Point(435, 43);
            this.textBox_fname.Name = "textBox_fname";
            this.textBox_fname.ReadOnly = true;
            this.textBox_fname.Size = new System.Drawing.Size(235, 26);
            this.textBox_fname.TabIndex = 1;
            this.textBox_fname.TextChanged += new System.EventHandler(this.textBox_fname_TextChanged);
            // 
            // textBox_desc
            // 
            this.textBox_desc.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_desc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_desc.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_desc.Location = new System.Drawing.Point(272, 191);
            this.textBox_desc.Name = "textBox_desc";
            this.textBox_desc.Size = new System.Drawing.Size(560, 26);
            this.textBox_desc.TabIndex = 1;
            this.textBox_desc.TextChanged += new System.EventHandler(this.textBox_desc_TextChanged);
            // 
            // textBox_lname
            // 
            this.textBox_lname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_lname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_lname.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBox_lname.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_lname.Location = new System.Drawing.Point(273, 43);
            this.textBox_lname.Name = "textBox_lname";
            this.textBox_lname.ReadOnly = true;
            this.textBox_lname.Size = new System.Drawing.Size(156, 26);
            this.textBox_lname.TabIndex = 1;
            this.textBox_lname.TextChanged += new System.EventHandler(this.textBox_lname_TextChanged);
            // 
            // textBox_totalUnits
            // 
            this.textBox_totalUnits.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_totalUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_totalUnits.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_totalUnits.Location = new System.Drawing.Point(524, 230);
            this.textBox_totalUnits.Name = "textBox_totalUnits";
            this.textBox_totalUnits.ReadOnly = true;
            this.textBox_totalUnits.Size = new System.Drawing.Size(120, 26);
            this.textBox_totalUnits.TabIndex = 1;
            this.textBox_totalUnits.TextChanged += new System.EventHandler(this.textBox_totalUnits_TextChanged);
            // 
            // textBox_preQ
            // 
            this.textBox_preQ.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_preQ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_preQ.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_preQ.Location = new System.Drawing.Point(398, 230);
            this.textBox_preQ.Name = "textBox_preQ";
            this.textBox_preQ.ReadOnly = true;
            this.textBox_preQ.Size = new System.Drawing.Size(120, 26);
            this.textBox_preQ.TabIndex = 1;
            this.textBox_preQ.TextChanged += new System.EventHandler(this.textBox_preQ_TextChanged);
            // 
            // textBox_labUnits
            // 
            this.textBox_labUnits.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_labUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_labUnits.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_labUnits.Location = new System.Drawing.Point(272, 230);
            this.textBox_labUnits.Name = "textBox_labUnits";
            this.textBox_labUnits.ReadOnly = true;
            this.textBox_labUnits.Size = new System.Drawing.Size(120, 26);
            this.textBox_labUnits.TabIndex = 1;
            this.textBox_labUnits.TextChanged += new System.EventHandler(this.textBox_labUnits_TextChanged);
            // 
            // textBox_lecUnits
            // 
            this.textBox_lecUnits.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_lecUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_lecUnits.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_lecUnits.Location = new System.Drawing.Point(148, 230);
            this.textBox_lecUnits.Name = "textBox_lecUnits";
            this.textBox_lecUnits.ReadOnly = true;
            this.textBox_lecUnits.Size = new System.Drawing.Size(120, 26);
            this.textBox_lecUnits.TabIndex = 1;
            this.textBox_lecUnits.TextChanged += new System.EventHandler(this.textBox_lecUnits_TextChanged);
            // 
            // textBox_code
            // 
            this.textBox_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_code.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_code.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_code.Location = new System.Drawing.Point(147, 191);
            this.textBox_code.Name = "textBox_code";
            this.textBox_code.Size = new System.Drawing.Size(120, 26);
            this.textBox_code.TabIndex = 1;
            this.textBox_code.TextChanged += new System.EventHandler(this.textBox_code_TextChanged);
            this.textBox_code.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_code_KeyPress);
            // 
            // textBox_sem
            // 
            this.textBox_sem.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_sem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_sem.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_sem.Location = new System.Drawing.Point(148, 121);
            this.textBox_sem.Name = "textBox_sem";
            this.textBox_sem.ReadOnly = true;
            this.textBox_sem.Size = new System.Drawing.Size(120, 26);
            this.textBox_sem.TabIndex = 1;
            this.textBox_sem.TextChanged += new System.EventHandler(this.textBox_sem_TextChanged);
            this.textBox_sem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_stdNo_KeyPress);
            // 
            // textBox_stdNo
            // 
            this.textBox_stdNo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_stdNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox_stdNo.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_stdNo.Location = new System.Drawing.Point(147, 43);
            this.textBox_stdNo.Name = "textBox_stdNo";
            this.textBox_stdNo.Size = new System.Drawing.Size(120, 26);
            this.textBox_stdNo.TabIndex = 1;
            this.textBox_stdNo.TextChanged += new System.EventHandler(this.textBox_stdNo_TextChanged);
            this.textBox_stdNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_stdNo_KeyPress);
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.White;
            this.label12.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.label12.Location = new System.Drawing.Point(127, 161);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(93, 18);
            this.label12.TabIndex = 0;
            this.label12.Text = "Student Info";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.label2.Location = new System.Drawing.Point(126, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Student Info";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.button_clear);
            this.panel6.Controls.Add(this.button_add);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel6.Location = new System.Drawing.Point(0, 417);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(974, 43);
            this.panel6.TabIndex = 4;
            this.panel6.Paint += new System.Windows.Forms.PaintEventHandler(this.panel6_Paint);
            // 
            // button_clear
            // 
            this.button_clear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_clear.BackColor = System.Drawing.Color.White;
            this.button_clear.FlatAppearance.BorderSize = 0;
            this.button_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_clear.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_clear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.button_clear.Location = new System.Drawing.Point(795, 8);
            this.button_clear.Name = "button_clear";
            this.button_clear.Size = new System.Drawing.Size(85, 32);
            this.button_clear.TabIndex = 5;
            this.button_clear.Text = "Clear";
            this.button_clear.UseVisualStyleBackColor = false;
            this.button_clear.Click += new System.EventHandler(this.button_clear_Click);
            // 
            // button_add
            // 
            this.button_add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(19)))), ((int)(((byte)(14)))));
            this.button_add.FlatAppearance.BorderSize = 0;
            this.button_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_add.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_add.ForeColor = System.Drawing.Color.White;
            this.button_add.Location = new System.Drawing.Point(886, 8);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(85, 32);
            this.button_add.TabIndex = 6;
            this.button_add.Text = "Add";
            this.button_add.UseVisualStyleBackColor = false;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // AddStudentSubjectsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(994, 516);
            this.Controls.Add(this.panel_main);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "AddStudentSubjectsForm";
            this.Text = "AddStudentSubjectsForm";
            this.Load += new System.EventHandler(this.AddStudentSubjectsForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel_main.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_stdSubjects)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_main;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_sy;
        private System.Windows.Forms.TextBox textBox_block;
        private System.Windows.Forms.TextBox textBox_year;
        private System.Windows.Forms.TextBox textBox_course;
        private System.Windows.Forms.TextBox textBox_mname;
        private System.Windows.Forms.TextBox textBox_fname;
        private System.Windows.Forms.TextBox textBox_desc;
        private System.Windows.Forms.TextBox textBox_lname;
        private System.Windows.Forms.TextBox textBox_totalUnits;
        private System.Windows.Forms.TextBox textBox_preQ;
        private System.Windows.Forms.TextBox textBox_labUnits;
        private System.Windows.Forms.TextBox textBox_lecUnits;
        private System.Windows.Forms.TextBox textBox_code;
        private System.Windows.Forms.TextBox textBox_stdNo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button button_clear;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button button_search;
        private System.Windows.Forms.Label label_search;
        private System.Windows.Forms.TextBox textBox_search;
        private System.Windows.Forms.DataGridView dataGridView_stdSubjects;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.TextBox textBox_sem;
    }
}