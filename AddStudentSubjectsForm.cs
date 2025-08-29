using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace GenerateReport
{
    public partial class AddStudentSubjectsForm : Form
    {
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        public AddStudentSubjectsForm()
        {
            InitializeComponent();
        }

        private void AddStudentSubjectsForm_Load(object sender, EventArgs e)
        {
            showData();
        }

        //to show students in DGV
        private void showData()
        {
            connect.openConnect();
            dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_stdSubjects.DataSource = getSubjects(new MySqlCommand("SELECT `StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`,`Sem`,`Block`,`SY` FROM `student` WHERE `Status`='Enrolled'"));
            connect.closeConnect();
        }

        public DataTable getSubjects(MySqlCommand command)
        {
            connect.closeConnect();
            command.Connection = connect.GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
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

        private void textBox_stdNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT `StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`,`Sem`,`Block`,`SY` FROM `student` WHERE `StdNumber`='" + textBox_stdNo.Text + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {
                    textBox_stdNo.Text = mdr.GetString("StdNumber");
                    textBox_lname.Text = mdr.GetString("StdLastName");
                    textBox_fname.Text = mdr.GetString("StdFirstName");
                    textBox_mname.Text = mdr.GetString("StdMiddleName");
                    textBox_course.Text = mdr.GetString("Course");
                    textBox_year.Text = mdr.GetString("YearLevel");
                    textBox_sem.Text = mdr.GetString("Sem");
                    textBox_block.Text = mdr.GetString("Block");
                    textBox_sy.Text = mdr.GetString("SY");
                }
            }
            connect.closeConnect();
        }

        private void textBox_code_KeyPress(object sender, KeyPressEventArgs e)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT `Year_Level`, `Sem`, `Code`, `Description`, `Lec_Units`, `Lab_Units`, `Total_Units`, `Prerequisite` FROM `subjects` WHERE `Code`='" + textBox_code.Text + "'", connect.GetConnection);
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            MySqlDataReader mdr = command.ExecuteReader();

            if (mdr.Read())
            {
                if (e.KeyChar == '\r')
                {
                    textBox_code.Text = mdr.GetString("Code");
                    textBox_desc.Text = mdr.GetString("Description");
                    textBox_lecUnits.Text = mdr.GetInt32("Lec_Units").ToString();
                    textBox_labUnits.Text = mdr.GetInt32("Lab_Units").ToString();
                    textBox_preQ.Text = mdr.GetString("Prerequisite");
                    textBox_totalUnits.Text = mdr.GetInt32("Total_Units").ToString();
                }
            }
            connect.closeConnect();
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {

            if (textBox_search.Text == "")
            {
                label_search.Visible = true;
                button_search.PerformClick();
            }
            else
            {
                label_search.Visible = false;
            }
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            dataGridView_stdSubjects.DataSource = getSubjects(new MySqlCommand("SELECT `StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`,`Sem`,`Block`,`SY` FROM `student` WHERE `Status`='Enrolled' && CONCAT(`StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`) LIKE'%" + textBox_search.Text + "%'"));
            //dataGridView_grades.Columns[0].Visible = false;
            this.dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void dataGridView_stdSubjects_Click(object sender, EventArgs e)
        {
            textBox_stdNo.Text = dataGridView_stdSubjects.CurrentRow.Cells[0].Value.ToString();
            textBox_lname.Text = dataGridView_stdSubjects.CurrentRow.Cells[1].Value.ToString();
            textBox_fname.Text = dataGridView_stdSubjects.CurrentRow.Cells[2].Value.ToString();
            textBox_mname.Text = dataGridView_stdSubjects.CurrentRow.Cells[3].Value.ToString();
            textBox_course.Text = dataGridView_stdSubjects.CurrentRow.Cells[4].Value.ToString();
            textBox_year.Text = dataGridView_stdSubjects.CurrentRow.Cells[5].Value.ToString();
            textBox_sem.Text = dataGridView_stdSubjects.CurrentRow.Cells[6].Value.ToString();
            textBox_block.Text = dataGridView_stdSubjects.CurrentRow.Cells[7].Value.ToString();
            textBox_sy.Text = dataGridView_stdSubjects.CurrentRow.Cells[8].Value.ToString();
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_stdNo.Text = "";
            textBox_lname.Text = "";
            textBox_fname.Text = "";
            textBox_mname.Text = "";
            textBox_course.Text = "";
            textBox_year.Text = "";
            textBox_sem.Text = "";
            textBox_block.Text = "";
            textBox_sy.Text = "";

            textBox_code.Text = "";
            textBox_desc.Text = "";
            textBox_lecUnits.Text = "";
            textBox_labUnits.Text = "";
            textBox_preQ.Text = "";
            textBox_totalUnits.Text = "";
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            //command for checking existing data
            MySqlCommand checkRowCommand = new MySqlCommand("SELECT `Student_No`, `Last_Name`, `First_Name`, `Middle_Name`, `Course`, `Year`, `Sem`, `Block`, `School_Year`, `Code`, `Description`, `Lec_Units`, `Lab_Units`, `PreQ`, `Total_Units`, `Status` FROM `student_subjects` WHERE `Student_No`=@stdNo && `Course`=@course && `Year`=@year && `Sem`=@sem && `School_Year`=@sy && `Code`=@code && `Status`= 'Enrolled'", connect.GetConnection);
            checkRowCommand.Parameters.Add("@stdno", MySqlDbType.VarChar).Value = textBox_stdNo.Text;
            checkRowCommand.Parameters.Add("@course", MySqlDbType.VarChar).Value = textBox_course.Text;
            checkRowCommand.Parameters.Add("@year", MySqlDbType.VarChar).Value = textBox_year.Text;
            checkRowCommand.Parameters.Add("@sem", MySqlDbType.VarChar).Value = textBox_sem.Text;
            checkRowCommand.Parameters.Add("@sy", MySqlDbType.VarChar).Value = textBox_sy.Text;
            checkRowCommand.Parameters.Add("@code", MySqlDbType.VarChar).Value = textBox_code.Text;
            connect.openConnect();
            MySqlDataReader dr = checkRowCommand.ExecuteReader();

            //Add Grade
            if (textBox_stdNo.Text == ""
                || textBox_fname.Text == ""
                || textBox_lname.Text == ""
                || textBox_mname.Text == ""
                || textBox_course.Text == ""
                || textBox_year.Text == ""
                || textBox_block.Text == ""
                || textBox_sem.Text == ""
                || textBox_sy.Text == ""
                || textBox_code.Text == ""
                || textBox_desc.Text == ""
                || textBox_lecUnits.Equals("")
                || textBox_labUnits.Equals("")
                || textBox_totalUnits.Equals("")
                || textBox_preQ.Text == "")
            {
                MessageBox.Show("Emty Field", "Add Student's Subject", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //to check if the already data exists
            else if (dr.HasRows)
            {
                MessageBox.Show("Record Already Exist", "Add Student Subject", MessageBoxButtons.OK, MessageBoxIcon.Error);
                connect.closeConnect();
            }

            //to insert grades
            else
            {
                string std_no = textBox_stdNo.Text;
                string lname = textBox_lname.Text;
                string fname = textBox_fname.Text;
                string mname = textBox_mname.Text;
                string course = textBox_course.Text;
                string year = textBox_year.Text;
                string sem = textBox_sem.Text;
                string block = textBox_block.Text;
                string sy = textBox_sy.Text;
                string code = textBox_code.Text;
                string desc = textBox_desc.Text;
                int lec_units = Convert.ToInt32(textBox_lecUnits.Text);
                int lab_units = Convert.ToInt32(textBox_labUnits.Text);
                int total_units = Convert.ToInt32(textBox_totalUnits.Text);
                string pre_q = textBox_preQ.Text;

                if (studentSubject.insertStudentSubject(std_no,
                                                        lname,
                                                        fname,
                                                        mname,
                                                        course,
                                                        year,
                                                        sem,
                                                        block,
                                                        sy,
                                                        code,
                                                        desc,
                                                        lec_units,
                                                        lab_units,
                                                        pre_q,
                                                        total_units
                                                        ))
                {
                    //to show courses into DGV 
                    showSubjects();
                    //albButton_clearGrade.PerformClick();
                    MessageBox.Show("New Student's Subject Added", "Add Student's Subject", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox_code.Text = "";
                    textBox_desc.Text = "";
                    textBox_lecUnits.Text = "";
                    textBox_labUnits.Text = "";
                    textBox_totalUnits.Text = "";
                    textBox_preQ.Text = "";
                }

            }
            connect.closeConnect();
        }

        //to show students subjects in DGV
        private void showSubjects()
        {
            dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_stdSubjects.DataSource = getSubjects(new MySqlCommand("SELECT `Code`, `Description`, `Lec_Units`, `Lab_Units`, `PreQ`, `Total_Units` FROM `student_subjects` WHERE `Student_No`='"+ textBox_stdNo.Text + "'"));
        }

        private void textBox_lecUnits_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox_lecUnits.Text) && !string.IsNullOrEmpty(textBox_labUnits.Text))
                textBox_totalUnits.Text = (Convert.ToInt32(textBox_lecUnits.Text) + Convert.ToInt32(textBox_labUnits.Text)).ToString();
        }

        private void textBox_labUnits_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox_lecUnits.Text) && !string.IsNullOrEmpty(textBox_labUnits.Text))
                textBox_totalUnits.Text = (Convert.ToInt32(textBox_lecUnits.Text) + Convert.ToInt32(textBox_labUnits.Text)).ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel_main_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView_stdSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label_search_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox_sy_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_block_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_year_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_course_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_mname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_fname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_desc_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_lname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_totalUnits_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_preQ_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_code_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_sem_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_stdNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
