using CrystalDecisions.CrystalReports.Engine;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
//using System.Data;

namespace GenerateReport
{
    public partial class PaymentListForm : Form
    {
        public PaymentListForm()
        {
            InitializeComponent();
        }

        StudentClass student = new StudentClass();



        MySqlConnection connect = new MySqlConnection("datasource=localhost;port=3306;username=root;password=;database=studentdb;sslMode=none");
        //MySqlConnection connect = new MySqlConnection("Server=thesis-mysql-server.mysql.database.azure.com; UserID = aleck12123; Password=Thesisdatabase12123; Database=studentdb; SslMode=none");
        //Get Connection
        public MySqlConnection GetConnection
        {
            get
            {
                return connect;
            }
        }

        //Create a function to open connection
        public void openConnect()
        {

            if (connect.State == System.Data.ConnectionState.Closed)
                connect.Open();
        }

        //Create a function to close connection
        public void closeConnect()
        {
            if (connect.State == System.Data.ConnectionState.Open)
                connect.Close();
        }


        private void PaymentListForm_Load(object sender, EventArgs e)
        {

            comboBox2.ValueMember = "Department";
            comboBox2.DataSource = student.loadComboBox1();
            comboBox1.ValueMember = "Department";
            comboBox1.DataSource = student.loadComboBox1();

            showdata();


        }


        private void showstudentpayment()
        {
            openConnect();
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.DataSource = getstud(new MySqlCommand("SELECT `date`,`receipt`,`debit`,`credit`,`balance`  FROM `student_payment" + '_' + comboBox2.Text + "`  WHERE `stdid`='" + customTextBox_stdid.Texts + "' ORDER BY date ASC;"));
            closeConnect();
            //`stdid`,`name`,
        }
        public DataTable getstud(MySqlCommand command)
        {
            closeConnect();
            command.Connection = GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }


        private void showData()
        {
            openConnect();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = getPay(new MySqlCommand("SELECT sp.stdid 'Student ID No.', concat(s.StdLastName,s.StdFirstName,s.StdMiddleName)'Student Name',  sp.balance 'Current', sp.debit FROM `student_payment` sp inner join student s on sp.stdid = s.StdNumber order by s.StdLastName asc"));
            closeConnect();
 
        }

        public DataTable getPay(MySqlCommand command)
        {
            closeConnect();
            command.Connection = GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }






        private void customTextBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
 

            openConnect();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `student_payment" + '_' + comboBox2.Text + "`  WHERE `stdid`='" + customTextBox_stdid.Texts + "' ORDER BY id DESC;", GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {

                    int hehe = 1;
                    customTextBox_name.Texts = mdr.GetString("name") + " | " + mdr.GetString("stdid");
                    customTextBox_course.Texts = mdr.GetString("Course") + " | " + mdr.GetString("yearlevel");
                    customTextBox_sem.Texts = mdr.GetString("Sem") + " Semester" + " | " + mdr.GetString("year");
                    customTextBox_balance.Texts = mdr.GetInt32("balance").ToString();
                    id1.Texts = mdr.GetString("stdid");
                    name1.Texts = mdr.GetString("name");
                    course1.Texts = mdr.GetString("course");
                    sem1.Texts = mdr.GetString("sem");
                    year1.Texts = mdr.GetString("year");
                    yearlevel1.Texts = mdr.GetString("yearlevel");
                    albButton8.Visible = true;
                if (hehe > 0 )
                {
                        albButton8.Visible = true;
                    }
                    else
                    {
                        albButton8.Visible = false;
                    }


                }


            }


            closeConnect();
            getcourse();
            showstudentpayment();
        }

        public void getcourse()
        {
            openConnect();
            MySqlCommand commands = new MySqlCommand("SELECT department FROM `course_accounting` WHERE `CourseName`='" + course1.Texts + "'", GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(commands);
            MySqlDataReader mdre = commands.ExecuteReader();
            if (mdre.Read())
            {
                dept.Texts = mdre.GetString("Department");
            }

            closeConnect();
        }


        public bool insertstudentpay(string id, string name, string course, string year, string yearlevel, string sem, DateTime date1, string receipt, string debit, string credit, string balance)
        {
            openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `student_payment"+ "_" + dept.Texts + "`  (`stdid`, `name`, `course`,`yearlevel`,  `sem`, `date`, `receipt`, `debit`, `credit`, `balance`) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9,@10)", GetConnection);
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = id;
            command.Parameters.Add("@2", MySqlDbType.VarChar).Value = name;
            command.Parameters.Add("@3", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@4", MySqlDbType.VarChar).Value = yearlevel;
            command.Parameters.Add("@5", MySqlDbType.VarChar).Value = sem;
            command.Parameters.Add("@6", MySqlDbType.VarChar).Value = date1;
            command.Parameters.Add("@7", MySqlDbType.VarChar).Value = receipt;
            command.Parameters.Add("@8", MySqlDbType.VarChar).Value = debit;
            command.Parameters.Add("@9", MySqlDbType.VarChar).Value = credit;
            command.Parameters.Add("@10", MySqlDbType.VarChar).Value = balance;
            //command.Parameters.Add("@11", MySqlDbType.VarChar).Value = sem;
            if (command.ExecuteNonQuery() == 1)
            {
                closeConnect();
                return true;
            }
            else
            {
                closeConnect();
                return false;
            }
        }

        private void customTextBox_stdid__TextChanged(object sender, EventArgs e)
        {

        }

        private void albButton2_Click_1(object sender, EventArgs e)
        {

        }

        private void albButton4_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = null;

            customTextBox_stdid.Texts = "";
            customTextBox_name.Texts = "";
            customTextBox_course.Texts = "";
            customTextBox_sem.Texts = "";
            customTextBox_receipt.Texts = "";
            customTextBox_debit.Texts = "";
            customTextBox_credit.Texts = "0";
            customTextBox_balance.Texts = "0";


        }

        private void albButton3_Click_1(object sender, EventArgs e)
        {

        }

        private void albButton5_Click(object sender, EventArgs e)
        {
            //student info
            string id = id1.Texts;
            string name = name1.Texts;
            string course = course1.Texts;
            string year = year1.Texts;
            string yearlevel = yearlevel1.Texts;
            string sem = sem1.Texts;

            //payment
            int val1 = Convert.ToInt32(customTextBox_debit.Texts);
            int val2 = Convert.ToInt32(customTextBox_balance.Texts);
            int val = val2 - val1;
            DateTime date = dateTimePicker1.Value;
            string receipt = customTextBox_receipt.Texts;
            string debit = customTextBox_debit.Texts;
            string credit = customTextBox_credit.Texts;
            string balance = Convert.ToInt32(val).ToString();



            if (insertstudentpay(id, name, course, year, yearlevel, sem, date, receipt, debit, credit, balance))
            {
                MessageBox.Show("Update Student Account", "Add payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                showstudentpayment();

            }

        }

        private void albButton6_Click(object sender, EventArgs e)
        {

        }

        public bool insertcourse1(string std, string name, string course, string sem2, string year, string yearlvl, DateTime date, string receipt, string debit, string credit, string balance)
        {
            openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `student_payment" + '_' + dept.Texts + "`(`stdid`, `name`, `course`, `sem`, `year`, `yearlevel`, `date`, `receipt`, `debit`, `credit`, `balance`) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11)", GetConnection);
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = std;
            command.Parameters.Add("@2", MySqlDbType.VarChar).Value = name;
            command.Parameters.Add("@3", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@4", MySqlDbType.VarChar).Value = sem2;
            command.Parameters.Add("@5", MySqlDbType.VarChar).Value = year;
            command.Parameters.Add("@6", MySqlDbType.VarChar).Value = yearlvl;
            command.Parameters.Add("@7", MySqlDbType.VarChar).Value = date;
            command.Parameters.Add("@8", MySqlDbType.VarChar).Value = receipt;
            command.Parameters.Add("@9", MySqlDbType.VarChar).Value = debit;
            command.Parameters.Add("@10", MySqlDbType.VarChar).Value = credit;
            command.Parameters.Add("@11", MySqlDbType.VarChar).Value = balance;
            if (command.ExecuteNonQuery() == 1)
            {
                closeConnect();
                return true;
            }
            else
            {
                closeConnect();
                return false;
            }
        }

        private void customTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            showdata();
            
        }
        //" + '_' + comboBox1.Text + "
        private void showdata()
        {
            openConnect();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = getFees1(new MySqlCommand("SELECT `stdid`, `name`, `course`, `sem`, `year`, `yearlevel`, `date`, `receipt`, `debit`, `credit`, `balance` FROM `student_payment" + '_' + comboBox1.Text + "` ORDER BY date DESC;"));
            closeConnect();
        }
        public DataTable getFees1(MySqlCommand command)
        {
            closeConnect();
            command.Connection = GetConnection;
            MySqlDataAdapter adaptery = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adaptery.Fill(table);
            return table;
        }

        private void albButton7_Click(object sender, EventArgs e)
        {
            //student info
            if (customTextBox_receipt.Texts.Length == 0 || customTextBox_debit.Texts.Length == 0)
            {

            
            string id = id1.Texts;
            string name = name1.Texts;
            string course = course1.Texts;
            string year = year1.Texts;
            string yearlevel = yearlevel1.Texts;
            string sem = sem1.Texts;


            //payment
            int val1 = Convert.ToInt32(customTextBox_debit.Texts);
            int val2 = Convert.ToInt32(customTextBox_balance.Texts);
            int val = val2 - val1;
            DateTime date = dateTimePicker1.Value;
            string receipt = customTextBox_receipt.Texts;
            string debit = customTextBox_debit.Texts;
            string credit = customTextBox_credit.Texts;
            string balance = Convert.ToInt32(val).ToString();

            if (insertstudentpay(id, name, course, year, yearlevel, sem, date, receipt, debit, credit, balance))
            {
                MessageBox.Show("Update Student Account", "Add payment", MessageBoxButtons.OK, MessageBoxIcon.Information);


                customTextBox_balance.Texts = Convert.ToInt32(val).ToString();
                customTextBox_receipt.Texts = "0";
                customTextBox_debit.Texts = "0";
                customTextBox_credit.Texts = "0";


                //showstudentpayment();
            }
            }


        }

        private void albButton8_Click(object sender, EventArgs e)
        {

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Receipt_Number", typeof(string));
            dt.Columns.Add("Debit", typeof(string));
            dt.Columns.Add("Credit", typeof(string));
            dt.Columns.Add("Balance", typeof(string));

            foreach (DataGridViewRow dgv in dataGridView2.Rows)
            {
                dt.Rows.Add(
                    dgv.Cells[0].Value,
                    dgv.Cells[1].Value,
                    dgv.Cells[2].Value,
                    dgv.Cells[3].Value,
                    dgv.Cells[4].Value
                    );
            }

            ds.Tables.Add(dt);
            ds.WriteXmlSchema("receipt.xml");
            pcontact hai = new pcontact();

            CrystalReport1 cr = new CrystalReport1();

            cr.SetDataSource(ds);
            hai.crystalReportViewer1.ReportSource = cr;
            hai.crystalReportViewer1.Refresh();
            hai.Show();




        }

        private void customTextBox_receipt__TextChanged(object sender, EventArgs e)
        {
            if (customTextBox_receipt.Texts.Length == 0 )
            {
                albButton7.Visible = false;
                
                albButton2.Visible = false;
            }
            else
            {
                albButton7.Visible = true;
                
                albButton2.Visible = true;
            }
        }

        private void customTextBox_debit__TextChanged(object sender, EventArgs e)
        {
            if (customTextBox_receipt.Texts.Length == 0)
            {
                customTextBox_debit.Visible = false;
                
                albButton2.Visible = false;
            }
            else
            {
                customTextBox_debit.Visible = true;
                
                albButton2.Visible = true;
            }
        }

        private void customTextBox_credit__TextChanged(object sender, EventArgs e)
        {
            if (customTextBox_credit.Texts.Length == 0)
            {
                customTextBox_debit.Visible = false;
                
                albButton2.Visible = false;
            }
            else
            {
                customTextBox_debit.Visible = true;
               
                albButton2.Visible = true;
            }
        }
    }
}
