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
    public partial class CourseForm : Form
    {
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        StudentClass subject = new StudentClass();
        public CourseForm()
        {
            InitializeComponent();
        }

        private void albButton1_Click(object sender, EventArgs e)
        {
            string course = textBox1.Text;
            string acronym = textBox2.Text;
            if (studentSubject.insertCourse(course, acronym))
            {
                MessageBox.Show("New Course Added", "Add Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
