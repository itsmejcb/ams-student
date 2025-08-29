using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace GenerateReport
{
    public partial class CourseListForm : Form
    {
        public CourseListForm()
        {
            InitializeComponent();
        }
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();  

        private void albButton1_Click(object sender, EventArgs e)
        {
            CourseForm cf = new CourseForm();
            cf.Show();

        }

        private void CourseListForm_Load(object sender, EventArgs e)
        {
            showData();
        }
        private void showData()
        {
            connect.openConnect();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = getFees(new MySqlCommand("SELECT `CourseName`'Course' FROM `course_accounting`"));
            connect.closeConnect();
        }
        public DataTable getFees(MySqlCommand command)
        {
            connect.closeConnect();
            command.Connection = connect.GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
