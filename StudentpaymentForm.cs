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
    public partial class StudentpaymentForm : Form
    {
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        StudentClass subject = new StudentClass();
        public StudentpaymentForm()
        {
            InitializeComponent();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void customTextBox3__TextChanged(object sender, EventArgs e)
        {

        }

        private void albButton1_Click(object sender, EventArgs e)
        {
            /*dataGridView_stdSubjects.DataSource = getSubjects(new MySqlCommand("SELECT `StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`,`Sem`,`Block`,`SY` FROM `student` WHERE `Status`='Enrolled' && CONCAT(`StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`) LIKE'%" + textBox_search.Text + "%'"));
            //dataGridView_grades.Columns[0].Visible = false;
            this.dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;*/
        }

        private void customTextBox1__TextChanged(object sender, EventArgs e)
        {
/*            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `student` WHERE `StdNumber`='" + customTextBox1.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e. == '\r')
                {

                    customTextBox2.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                    customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");
                    customTextBox4.Texts = mdr.GetString("SY") + " " + mdr.GetString("Sem") + " Semester";
                    customTextBox_payment.Texts = mdr.GetInt32("payment").ToString();
                    comboBox1.ValueMember = "type";
                    comboBox1.DataSource = loadpayment();
                    //customTextBox4.Texts = ;
                }
            }

            connect.closeConnect();*/
        }

        private void customTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {//SELECT `Code`, `Description` FROM `student_subjects` WHERE `Status`='Enrolled' && `Student_No`='" + customTextBox1.Texts + "' && `Sem`='" + albComboBox_sem.Texts + "' && `Course`='" + albComboBox_course.Texts + "' && `Code`='" + customTextBox_code.Texts + "'
            //string paymentVal = customTextBox_payment.Texts;
/*            ' && `CourseId`= '" + paymentVal + "'" +
                "left join `student`" +
                "ON `student`.`payment`= `payment_list`.`CourseId`" +
                "ORDER BY `payment_list`.`CourseId`;*/

            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `student` WHERE `StdNumber`='" + customTextBox1.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {
                    //for user visible
                    customTextBox2.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                    customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");
                    customTextBox4.Texts = mdr.GetString("SY") + " " + mdr.GetString("Sem") + " Semester";
                    customTextBox_payment.Texts = mdr.GetInt32("payment").ToString();
                    comboBox1.ValueMember = "type";
                    comboBox1.DataSource = loadpayment();
                    //for backend

                    customTextBox_std.Texts = mdr.GetString("StdNumber");
                    customTextBox_name1.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName");
                    customTextBox_sem.Texts = mdr.GetString("Course");
                    //year level ex 4th year
                    customTextBox_yearlvl.Texts = mdr.GetString("YearLevel");
                    customTextBox_year.Texts = mdr.GetString("SY");
                    customTextBox_sem.Texts = mdr.GetString("Sem");




                    connect.openConnect();
                    MySqlCommand commandw = new MySqlCommand("SELECT * FROM `payment_list` WHERE `CourseId`='" + customTextBox_payment.Texts + "'", connect.GetConnection);
                    MySqlDataAdapter adapterw = new MySqlDataAdapter(commandw);
                    MySqlDataReader mdrw = commandw.ExecuteReader();
                    //customTextBox4.Texts = ;

                    if (mdrw.Read())
                    {
                        /*if (e.KeyChar == '\r')
                        {*/

                        /*customTextBox5.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                        customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*/
                        customTextBox5.Texts = mdrw.GetInt32("amount").ToString();/*+ " " + mdr.GetString("Sem") + " Semester"*/
                           




                        /*}*/
                    }
                }
            }

            connect.closeConnect();
        }

        private void StudentpaymentForm_Load(object sender, EventArgs e)
        {
            /*comboBox1.ValueMember = "course";
            comboBox1.DataSource = subject.loadComboBox1();*/
        }
        //test guide
        /*        public DataTable loadpayment()
                {//+"ORDER BY `payment_list`.`CourseId`;
        string paymentVal = customTextBox_payment.Texts;
                    connect.closeConnect();
                    MySqlCommand command = new MySqlCommand("SELECT `payment_list`.`CourseName`,`payment_list`.`CourseId`,`student`.`payment` FROM `payment_list`" +
                        "left join `student`" +
                        "ON `student`.`payment`= `payment_list`.`CourseId`" +
                        "ORDER BY `payment_list`.`CourseId`;", connect.GetConnection);
                    // MySqlCommand command = new MySqlCommand("SELECT * FROM `student`", connect.GetConnection);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    DataTable table = new DataTable();
                    table.Columns.Add("CourseName", typeof(string));
                    adapter.Fill(table);
                    return table;
                }*/

        public DataTable loadpayment()
        {
/*            if (comboBox1.SelectedIndex == -1)
            {
                customTextBox_payment.Texts = string.Empty;
            }
            else
            {
                customTextBox_payment.Text = comboBox1.SelectedItem.ToString();
            }*/
                connect.closeConnect();
            string paymentVal = customTextBox_payment.Texts;
            string semVal = customTextBox_sem.Texts;
            string yearVal= customTextBox_year.Texts;
            MySqlCommand command = new MySqlCommand("SELECT * FROM `payment_list` WHERE `CourseId`= '"+ paymentVal + "' && `YearLevel`= '" + yearVal + "'&& `sem`= '" + semVal + "'  ", connect.GetConnection);
            // MySqlCommand command = new MySqlCommand("SELECT * FROM `student`", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();



            table.Columns.Add("type", typeof(string));
            
            adapter.Fill(table);
            return table;
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void albButton2_Click(object sender, EventArgs e)
        {
            connect.openConnect();
            MySqlCommand commandw = new MySqlCommand("SELECT rep FROM `payment_list` WHERE `CourseId`='" + customTextBox_payment.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapterw = new MySqlDataAdapter(commandw);
            MySqlDataReader mdrw = commandw.ExecuteReader();
            //customTextBox4.Texts = ;

            if (mdrw.Read())
            {
                string std = customTextBox_std.Texts;
                string name = customTextBox_name1.Texts;
                string courses = customTextBox_course.Texts;
                string yearlvl = customTextBox_yearlvl.Texts;
                string sem = customTextBox_sem.Texts;
                string year = customTextBox_year.Texts;
                string amount = customTextBox5.Texts;

                int rep = 1;


                /*customTextBox5.Texts = mdrw.GetInt32("amount").ToString();*/
            }







            /*feeForm w = new feeForm();
            w.Show();*/
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
