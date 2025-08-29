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
    public partial class feelistForm : Form
    {
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        public feelistForm()
        {
            InitializeComponent();
        }

        private void albButton1_Click(object sender, EventArgs e)
        {
            feeForm fee1 = new feeForm();
            fee1.Show();
        }
        //start dgv
        private void feelistForm_Load(object sender, EventArgs e)
        {
            showData();
        }
        private void showData()
        {
            connect.openConnect();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = getFees(new MySqlCommand("SELECT `CourseName`'Course', `YearLevel`'Year Level', `sem`'Semester', `type`'Fees', `amount`'Amount' FROM `payment_list`"));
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

        //end dgv
    }
}
