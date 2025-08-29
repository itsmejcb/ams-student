
namespace GenerateReport
{
    partial class CourseListForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.albButton2 = new GenerateReport.ALBButton();
            this.albButton1 = new GenerateReport.ALBButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.albButton2);
            this.panel2.Controls.Add(this.albButton1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 66);
            this.panel2.TabIndex = 3;
            // 
            // albButton2
            // 
            this.albButton2.BackColor = System.Drawing.Color.Maroon;
            this.albButton2.BackgroundColor = System.Drawing.Color.Maroon;
            this.albButton2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.albButton2.BorderRadius = 8;
            this.albButton2.BorderSize = 0;
            this.albButton2.FlatAppearance.BorderSize = 0;
            this.albButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.albButton2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.albButton2.Location = new System.Drawing.Point(168, 14);
            this.albButton2.Name = "albButton2";
            this.albButton2.Size = new System.Drawing.Size(150, 40);
            this.albButton2.TabIndex = 1;
            this.albButton2.Text = "Delete";
            this.albButton2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.albButton2.UseVisualStyleBackColor = false;
            // 
            // albButton1
            // 
            this.albButton1.BackColor = System.Drawing.Color.Maroon;
            this.albButton1.BackgroundColor = System.Drawing.Color.Maroon;
            this.albButton1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.albButton1.BorderRadius = 8;
            this.albButton1.BorderSize = 0;
            this.albButton1.FlatAppearance.BorderSize = 0;
            this.albButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.albButton1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.albButton1.Location = new System.Drawing.Point(12, 14);
            this.albButton1.Name = "albButton1";
            this.albButton1.Size = new System.Drawing.Size(150, 40);
            this.albButton1.TabIndex = 0;
            this.albButton1.Text = "Add";
            this.albButton1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.albButton1.UseVisualStyleBackColor = false;
            this.albButton1.Click += new System.EventHandler(this.albButton1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 66);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(800, 384);
            this.dataGridView1.TabIndex = 2;
            // 
            // CourseListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "CourseListForm";
            this.Text = "CourseListForm";
            this.Load += new System.EventHandler(this.CourseListForm_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private ALBButton albButton2;
        private ALBButton albButton1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}