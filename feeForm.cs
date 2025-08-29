using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GenerateReport
{
    public partial class feeForm : Form
    {
        int V = 0;
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        StudentClass subject = new StudentClass();
        public feeForm()
        {
            InitializeComponent();
        }

        private void save_Click(object sender, EventArgs e)
        {
            string course = comboBox1.Text;
            string level = comboBox2.Text;

            
            string type = comboBox4.Text;
            string amount = textBox1.Text;

            if (comboBox3.Text == "1st Sem")
            {
                string sem = "1st";
                if (studentSubject.insertFee(course, level, sem, type, amount))
                {
                    MessageBox.Show("New Fee Added", "Add Fee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (comboBox3.Text == "2nd Sem")
            {
                string sem = "2nd";
                if (studentSubject.insertFee(course, level, sem, type, amount))
                {
                    MessageBox.Show("New Fee Added", "Add Fee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            
        }

        private void feeForm_Load(object sender, EventArgs e)
        {
            //showData();
            comboBox1.ValueMember = "Department";
            comboBox1.DataSource = subject.loadComboBox1();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
