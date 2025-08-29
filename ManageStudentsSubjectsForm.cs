using MySqlConnector;
using System;
using System.Windows.Forms;

namespace GenerateReport
{
    public partial class ManageStudentsSubjectsForm : Form
    {
        DBconnectNF connect = new DBconnectNF();
        StudentSubjectsClass studentSubject = new StudentSubjectsClass();
        StudentClass subject = new StudentClass();
        public ManageStudentsSubjectsForm()
        {
            InitializeComponent();
        }

        //to show grades in DGV
        private void showData()
        {
            /*dataGridView_stdSubjects.DataSource = studentSubject.getstudentpayment(new MySqlCommand("SELECT `stdid`, `balance`, `debit`, FROM `student_payment`"));
            //dataGridView_grades.Columns[0].Visible = false;
            dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;*/
        }

        private void ManageStudentsSubjectsForm_Load(object sender, EventArgs e)
        {
            showData();
            comboBox_course.ValueMember = "CourseName";
            comboBox_course.DataSource = subject.loadComboBox();
        }

        private void dataGridView_stdSubjects_Click(object sender, EventArgs e)
        {
            textBox_idNo.Text = dataGridView_stdSubjects.CurrentRow.Cells[0].Value.ToString();
            textBox_stdNo.Text = dataGridView_stdSubjects.CurrentRow.Cells[1].Value.ToString();
            textBox_lname.Text = dataGridView_stdSubjects.CurrentRow.Cells[2].Value.ToString();/*
            textBox_fname.Text = dataGridView_stdSubjects.CurrentRow.Cells[3].Value.ToString();
            textBox_mname.Text = dataGridView_stdSubjects.CurrentRow.Cells[4].Value.ToString();
            textBox_course.Text = dataGridView_stdSubjects.CurrentRow.Cells[5].Value.ToString();
            textBox_year.Text = dataGridView_stdSubjects.CurrentRow.Cells[6].Value.ToString();
            textBox_sem.Text = dataGridView_stdSubjects.CurrentRow.Cells[7].Value.ToString();
            textBox_block.Text = dataGridView_stdSubjects.CurrentRow.Cells[8].Value.ToString();
            textBox_sy.Text = dataGridView_stdSubjects.CurrentRow.Cells[9].Value.ToString();
            textBox_code.Text = dataGridView_stdSubjects.CurrentRow.Cells[10].Value.ToString();
            textBox_desc.Text = dataGridView_stdSubjects.CurrentRow.Cells[11].Value.ToString();
            textBox_lecUnits.Text = dataGridView_stdSubjects.CurrentRow.Cells[12].Value.ToString();
            textBox_labUnits.Text = dataGridView_stdSubjects.CurrentRow.Cells[13].Value.ToString();
            textBox_preQ.Text = dataGridView_stdSubjects.CurrentRow.Cells[14].Value.ToString();
            textBox_totalUnits.Text = dataGridView_stdSubjects.CurrentRow.Cells[15].Value.ToString();*/
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (textBox_idNo.Text == "")
            {
                MessageBox.Show("Need Student ID", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {

                    int id = Convert.ToInt32(textBox_idNo.Text);
                    if (studentSubject.deleteStudentSubject(id))
                    {
                        //to show courses into DGV 

                        //albButton_reset.PerformClick();
                        button_clear.PerformClick();
                        showData();
                        MessageBox.Show("Student Deleted", "Removed Student", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ex.Message", "Removed Student", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_idNo.Text = "";
            textBox_stdNo.Text = "";
            textBox_fname.Text = "";
            textBox_lname.Text = "";
            textBox_mname.Text = "";
            textBox_course.Text = "";
            textBox_year.Text = "";
            textBox_block.Text = "";
            textBox_sem.Text = "";
            textBox_sy.Text = "";
            textBox_code.Text = "";
            textBox_desc.Text = "";
            textBox_lecUnits.Text = "";
            textBox_labUnits.Text = "";
            textBox_totalUnits.Text = "";
            textBox_preQ.Text = "";
        }

        private void showDataOnSearch()
        {
            dataGridView_stdSubjects.DataSource = studentSubject.getStudentSubject(new MySqlCommand("SELECT `Subject_ID`, `Student_No`, `Last_Name`, `First_Name`, `Middle_Name`, `Course`, `Year`, `Sem`, `Block`, `School_Year`, `Code`, `Description`, `Lec_Units`, `Lab_Units`, `PreQ`, `Total_Units`, `Status` FROM `student_subjects` WHERE `Student_No`='" + textBox_searchStdNo.Text + "' && `Course`='" + comboBox_course.Text + "' && `Year`='" + comboBox_sy.Text + "' && `Sem`='" + comboBox_sem.Text + "' && `Code`='"+ textBox_searchCode.Text +"' ORDER BY `Subject_ID` DESC"));
            //dataGridView_grades.Columns[0].Visible = false;
            this.dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            showDataOnSearch();
        }

        private void comboBox_sem_SelectedIndexChanged(object sender, EventArgs e)
        {
            //showDataOnSearch();
        }
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            //showDataOnSearch();
        }

        private void textBox_name_KeyPress(object sender, KeyPressEventArgs e)
        {
            //showDataOnSearch();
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
    }
}
