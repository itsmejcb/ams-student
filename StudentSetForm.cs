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
    public partial class StudentSetForm : Form
    {
        public StudentSetForm()
        {
            InitializeComponent();
        }
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        StudentClass subject = new StudentClass();

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void customTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `student` WHERE `StdNumber`='" + customTextBox1.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {


                    //for user visible
                    customTextBox2.Texts = mdr.GetString("StdLastName") + ", " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                    //customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");
                    customTextBox3.Texts = mdr.GetString("SY") + " " + mdr.GetString("Sem") + " Semester";
                    
                    //customTextBox_payment.Texts = mdr.GetInt32("payment").ToString();
                    


                    //for backend
                    //id
                    customTextBox_stdid.Texts = mdr.GetString("StdNumber");
                    //full name
                    customTextBox_name.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName");
                    //Course
                    customTextBox_course.Texts = mdr.GetString("Course");
                    course1.Texts = mdr.GetString("Course");
                    //year level ex: 4th year
                    customTextBox_yearlvl.Texts = mdr.GetString("YearLevel");
                    //year ex 2021-2022
                    customTextBox_year.Texts = mdr.GetString("SY");
                    //sem
                    customTextBox_sem.Texts = mdr.GetString("Sem");
                    //date
                    comboBox1.ValueMember = "Name";
                    comboBox1.DataSource = loadpayment();


                    /*                    customTextBox_stdid.Texts = mdr.GetString("StdNumber");
                                        customTextBox2.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                                        *//*customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*//*
                                        customTextBox3.Texts = mdr.GetString("SY") + " " + mdr.GetString("Sem") + " Semester";
                                        customTextBox_payment.Texts = mdr.GetString("Course");
                                        customTextBox_year.Texts = mdr.GetString("YearLevel");
                                        customTextBox_sem.Texts = mdr.GetString("Sem");
                                        comboBox1.ValueMember = "CourseName";
                                        comboBox1.DataSource = loadcourse();*/



                }
                connect.openConnect();
                MySqlCommand commandw = new MySqlCommand("SELECT * FROM `payment_list` WHERE `CourseName`='" + customTextBox_course.Texts + "' and `sem`='" + customTextBox_sem.Texts + "'  and `YearLevel`= '" + customTextBox_yearlvl.Texts + "'  ", connect.GetConnection);
                MySqlDataAdapter adapterw = new MySqlDataAdapter(commandw);
                MySqlDataReader mdrw = commandw.ExecuteReader();
                //customTextBox4.Texts = ;

                if (mdrw.Read())
                {
                    /*if (e.KeyChar == '\r')
                    {*/

                    /*customTextBox5.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                    customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*/
                    customTextBox_bal.Texts = mdrw.GetInt32("amount").ToString();
                    customTextBox_type.Texts = mdrw.GetString("type");
                    /*+ " " + mdr.GetString("Sem") + " Semester"*/
                    /*}*/
                }

                connect.closeConnect();
                getcourse();
            }


            connect.closeConnect();
        }

        public void getcourse()
        {
            connect.openConnect();
            MySqlCommand commands = new MySqlCommand("SELECT department FROM `course_accounting` WHERE `CourseName`='" + course1.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(commands);
            MySqlDataReader mdre = commands.ExecuteReader();
            if (mdre.Read())
            {
                dept.Texts = mdre.GetString("Department");
            }

            connect.closeConnect();
        }

        private void customTextBox1__TextChanged(object sender, EventArgs e)
        {

        }

        /*public void test()
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `student` WHERE `StdNumber`='" + customTextBox1.Texts + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {

                    customTextBox2.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
                    *//*customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*//*
                    customTextBox3.Texts = mdr.GetString("SY") + " " + mdr.GetString("Sem") + " Semester";
                    customTextBox_payment.Texts = mdr.GetString("Course");
                    customTextBox_year.Texts = mdr.GetString("YearLevel");
                    customTextBox_sem.Texts = mdr.GetString("Sem");
                    comboBox1.ValueMember = "CourseName";
                    comboBox1.DataSource = loadcourse();


                    connect.openConnect();
                    MySqlCommand commandw = new MySqlCommand("SELECT * FROM `payment_list` WHERE `CourseId`='" + customTextBox_payment.Texts + "'", connect.GetConnection);
                    MySqlDataAdapter adapterw = new MySqlDataAdapter(commandw);
                    MySqlDataReader mdrw = commandw.ExecuteReader();
                    //customTextBox4.Texts = ;

                    if (mdrw.Read())
                    {
                        *//*if (e.KeyChar == '\r')
                        {*/

        /*customTextBox5.Texts = mdr.GetString("StdLastName") + " " + mdr.GetString("StdFirstName") + " " + mdr.GetString("StdMiddleName") + " | " + mdr.GetString("StdNumber");
        customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*//*
        customTextBox_payment.Texts = mdrw.GetInt32("amount").ToString();*//*+ " " + mdr.GetString("Sem") + " Semester"*/





        /*}*//*
    }
}
}

connect.closeConnect();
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
             && `YearLevel`= '" + yearVal + "'&& `sem`= '" + semVal + "'  
                        }*/
            connect.closeConnect();
            /*string paymentVal = customTextBox_course.Texts;
            string semVal = customTextBox_sem.Texts;
            string yearVal = customTextBox_year.Texts;*/
            MySqlCommand command = new MySqlCommand("SELECT concat(Coursename,' || ', YearLevel,' || ', sem  ) AS 'Name' FROM `payment_list` WHERE `CourseName`= '" + customTextBox_course.Texts + "' and `sem`= '" + customTextBox_sem.Texts + "' and `YearLevel`= '" + customTextBox_yearlvl.Texts + "'", connect.GetConnection);
            // MySqlCommand command = new MySqlCommand("SELECT * FROM `student`", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();



            table.Columns.Add("Name", typeof(string));

            adapter.Fill(table);
            return table;
        }
        public DataTable loadcourse()
        {
            /*            if (comboBox1.SelectedIndex == -1)
                        {
                            customTextBox_payment.Texts = string.Empty;
                        }
                        else
                        {
                            customTextBox_payment.Text = comboBox1.SelectedItem.ToString();
            && `YearLevel`= '" + yearVal + "'&& `sem`= '" + semVal + "' 
                        }*/
            connect.closeConnect();
            string courseVal = customTextBox_course.Texts;
            string semVal = customTextBox_sem.Texts;
            string yearVal = customTextBox_year.Texts;
            MySqlCommand command = new MySqlCommand("SELECT * FROM `payment_list` WHERE `CourseName`= '" + courseVal + "' ", connect.GetConnection);
            // MySqlCommand command = new MySqlCommand("SELECT * FROM `student`", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();



            table.Columns.Add("type", typeof(string));

            adapter.Fill(table);
            return table;
        }

        private void StudentSetForm_Load(object sender, EventArgs e)
        {
    
        }

        private void albButton1_Click(object sender, EventArgs e)
        {
            //studentSubject info
            string name = customTextBox_name.Texts;
            string id1 = customTextBox_stdid.Texts;
            string course = customTextBox_course.Texts;
            string sem2 = customTextBox_sem.Texts;
            string year = customTextBox_year.Texts;
            string yearlvl = customTextBox_yearlvl.Texts;
            DateTime date = dateTimePicker1.Value;
            //reciept will show in another form same as debit credit
            string balance1 = customTextBox_bal.Texts;

            if (customTextBox1.Texts == "" || customTextBox2.Texts == "" || customTextBox3.Texts == "" || comboBox1.Text == "" || customTextBox_type.Texts == ""  || customTextBox_bal.Texts == "")
            {

            }
            else { 
            if (insertstudentpayment(id1, name, course, sem2, year, yearlvl, date, balance1))
            {
                MessageBox.Show("New Course Added", "Add Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
                customTextBox1.Texts = "";
                customTextBox_stdid.Texts = "";
                customTextBox2.Texts = "";
                /*customTextBox3.Texts = mdr.GetString("Course") + " | " + mdr.GetString("YearLevel");*/
                customTextBox3.Texts = "";
                customTextBox_course.Texts = "";
                customTextBox_year.Texts = "";
                customTextBox_sem.Texts = "";
                comboBox1.Text = "";
                customTextBox_bal.Texts = "";
                customTextBox_type.Texts = "";

            }
        }

        }
        public bool insertstudentpayment(string id1, string name, string course, string sem2, string year, string yearlvl, DateTime date, string balance1)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `student_payment" + '_' + dept.Texts + "`( `stdid`, `name`, `course`, `sem`, `year`, `yearlevel`,`date`, `balance`) VALUES (@1,@2,@3,@4,@5,@6,@7,@8)", connect.GetConnection);
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = id1;
            command.Parameters.Add("@2", MySqlDbType.VarChar).Value = name;
            command.Parameters.Add("@3", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@4", MySqlDbType.VarChar).Value = sem2;
            command.Parameters.Add("@5", MySqlDbType.VarChar).Value = year;
            command.Parameters.Add("@6", MySqlDbType.VarChar).Value = yearlvl;
            command.Parameters.Add("@7", MySqlDbType.DateTime).Value = date;
            command.Parameters.Add("@8", MySqlDbType.VarChar).Value = balance1;

            if (command.ExecuteNonQuery() == 1)
            {
                connect.closeConnect();
                return true;
            }
            else
            {
                connect.closeConnect();
                return false;
            }
        }
    }
}
