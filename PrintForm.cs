using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace GenerateReport
{
    public partial class PrintForm : Form
    {
        DBconnectNF connect = new DBconnectNF();

        public PrintForm()
        {
            InitializeComponent();
        }

        private void PrintForm_Load(object sender, EventArgs e)
        {

        }

        //to show grades in DGV
        private void showData()
        {
            if (textBox_stdNo.Text == "" && comboBox_sem.Text == "")
            {
                dataGridView_stdSubjects.DataSource = null;
            }
            else
            {
                dataGridView_stdSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView_stdSubjects.DataSource = getSubjects(new MySqlCommand("SELECT `Code`, `Description`, `Lec_Units`, `Lab_Units`, `PreQ`, `Total_Units` FROM `student_subjects` WHERE `Student_No`='" + textBox_stdNo.Text + "' && `Sem`='" + comboBox_sem.Text + "' && `Status`='Enrolled'"));
            }
        }

        public DataTable getSubjects(MySqlCommand command)
        {
            command.Connection = connect.GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        private void button_print_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Code", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("Lec_Units", typeof(Int32));
            dt.Columns.Add("Lab_Units", typeof(Int32));
            dt.Columns.Add("PreQ", typeof(string));
            dt.Columns.Add("Total_Units", typeof(Int32));

            foreach (DataGridViewRow dgv in dataGridView_stdSubjects.Rows)
            {
                dt.Rows.Add(
                    dgv.Cells[0].Value,
                    dgv.Cells[1].Value,
                    dgv.Cells[2].Value,
                    dgv.Cells[3].Value,
                    dgv.Cells[4].Value,
                    dgv.Cells[5].Value
                    );
            }

            ds.Tables.Add(dt);
            ds.WriteXmlSchema("stdSubjects.xml");
            StudentSubjects_ReportViewerForm sdtSubReportViewer = new StudentSubjects_ReportViewerForm();
            CrystalReport1 cr = new CrystalReport1();
            cr.SetDataSource(ds);
            sdtSubReportViewer.crystalReportViewer1.ReportSource = cr;
            sdtSubReportViewer.crystalReportViewer1.Refresh();
            sdtSubReportViewer.Show();
        }

        private void textBox_stdNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("SELECT `StdNumber`,`StdLastName`, `StdFirstName`, `StdMiddleName`,`Course`,`YearLevel`,`Sem`,`Block`,`SY`,`StdEmailAdd`, `Scholarship`, `ContactNumber`, `DateOfReg`, `CivilStatus`, `Age`, `Sex`, `DateOfBirth`, `HomeHouseNo`, `HomeStreet`, `HomeBarangay`, `HomeTown`, `HomeCity`, `GuardiansName`, `GuardiansContactNo` FROM `student` WHERE `StdNumber`='" + textBox_stdNo.Text + "'", connect.GetConnection);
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
                    comboBox_sem.Text = mdr.GetString("Sem");
                    textBox_block.Text = mdr.GetString("Block");
                    textBox_sy.Text = mdr.GetString("SY");
                    textBox_houseNo.Text = mdr.GetString("HomeHouseNo");
                    textBox_street.Text = mdr.GetString("HomeStreet");
                    textBox_barangay.Text = mdr.GetString("HomeBarangay");
                    textBox_town.Text = mdr.GetString("HomeTown");
                    textBox_city.Text = mdr.GetString("HomeCity");
                    textBox_contact.Text = mdr.GetString("ContactNumber");
                    textBox_email.Text = mdr.GetString("StdEmailAdd");
                    textBox_scholarship.Text = mdr.GetString("Scholarship");
                    textBox_guardian.Text = mdr.GetString("GuardiansName");
                    dateTimePicker_dor.Value = mdr.GetDateTime("DateOfReg");
                    textBox_sex.Text = mdr.GetString("Sex");
                    dateTimePicker_dob.Value = mdr.GetDateTime("DateOfBirth");
                    textBox_age.Text = mdr.GetString("Age");
                    textBox_civilStatus.Text = mdr.GetString("CivilStatus");
                    textBox_guardiansContact.Text = mdr.GetString("GuardiansContactNo");
                }
            }

            connect.closeConnect();

        }

        private void button_clear_Click(object sender, EventArgs e)
        {

        }

        private void button_showSubjects_Click(object sender, EventArgs e)
        {
            showData();

            int totalUnits = 0;
            int totalLecUnits = 0;
            int totalLabUnits = 0;
            for (int i = 0; i < dataGridView_stdSubjects.Rows.Count; ++i)
            {
                totalUnits += Convert.ToInt32(dataGridView_stdSubjects.Rows[i].Cells[5].Value);
                totalLecUnits += Convert.ToInt32(dataGridView_stdSubjects.Rows[i].Cells[2].Value);
                totalLabUnits += Convert.ToInt32(dataGridView_stdSubjects.Rows[i].Cells[3].Value);
            }
            textBox_totalLecUnits.Text = totalLecUnits.ToString();
            textBox_totalLabUnits.Text = totalLabUnits.ToString();
            textBox_totalUnits.Text = totalUnits.ToString();
        }

        private void button_print_Click_1(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("Code", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("Lec_Units", typeof(Int32));
            dt.Columns.Add("Lab_Units", typeof(Int32));
            dt.Columns.Add("PreQ", typeof(string));
            dt.Columns.Add("Total_Units", typeof(Int32));

            foreach (DataGridViewRow dgv in dataGridView_stdSubjects.Rows)
            {
                dt.Rows.Add(
                    dgv.Cells[0].Value,
                    dgv.Cells[1].Value,
                    dgv.Cells[2].Value,
                    dgv.Cells[3].Value,
                    dgv.Cells[4].Value,
                    dgv.Cells[5].Value
                    );
            }

            ds.Tables.Add(dt);
            ds.WriteXmlSchema("stdSubjects.xml");
            StudentSubjects_ReportViewerForm sdtSubReportViewer = new StudentSubjects_ReportViewerForm();
            CrystalReport1 cr = new CrystalReport1();

            TextObject stdNumber = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text1_stdNUmber"];
            stdNumber.Text = textBox_stdNo.Text;

            TextObject name = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_name"];
            name.Text = textBox_lname.Text + ", " + textBox_fname.Text + " " + textBox_mname.Text;

            TextObject course = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_course"];
            course.Text = textBox_course.Text;

            TextObject year = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_yearLevel"];
            year.Text = textBox_year.Text;

            TextObject address = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_address"];
            address.Text = textBox_houseNo.Text + " " + textBox_street.Text + " "+ textBox_barangay.Text + " "+ textBox_town.Text + " " + textBox_city.Text;

            TextObject sem = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_sem"];
            sem.Text = comboBox_sem.Text;

            TextObject block = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_block"];
            block.Text = textBox_block.Text;

            TextObject sy = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_sy"];
            sy.Text = textBox_sy.Text;

            TextObject contact = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_contactNo"];
            contact.Text = textBox_contact.Text;

            TextObject email = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_email"];
            email.Text = textBox_email.Text;

            TextObject scholarship = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_scholarship"];
            scholarship.Text = textBox_scholarship.Text;

            TextObject guardian = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_guardian"];
            guardian.Text = textBox_guardian.Text;

            TextObject dateEnrolled = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_dor"];
            dateEnrolled.Text = String.Format("{0:MMMM dd, yyyy}", Convert.ToDateTime(dateTimePicker_dor.Value));

            TextObject sex = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_sex"];
            sex.Text = textBox_sex.Text;

            TextObject dob = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_dob"];
            dob.Text = String.Format("{0:MMMM dd, yyyy}", Convert.ToDateTime(dateTimePicker_dob.Value));

            TextObject age = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_age"];
            age.Text = textBox_age.Text;

            TextObject civilStatus = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_civilStatus"];
            civilStatus.Text = textBox_civilStatus.Text;

            TextObject guardiansContactNo = (TextObject)cr.ReportDefinition.Sections["Section2"].ReportObjects["Text_guardiansContactNo"];
            guardiansContactNo.Text = textBox_guardiansContact.Text;

            TextObject totalLecUnits = (TextObject)cr.ReportDefinition.Sections["Section4"].ReportObjects["Text_totalLecUnits"];
            totalLecUnits.Text = textBox_totalLecUnits.Text;

            TextObject totalLabUnits = (TextObject)cr.ReportDefinition.Sections["Section4"].ReportObjects["Text_totalLabUnits"];
            totalLabUnits.Text = textBox_totalLabUnits.Text;

            TextObject totalUnits = (TextObject)cr.ReportDefinition.Sections["Section4"].ReportObjects["Text_totalUnits"];
            totalUnits.Text = textBox_totalUnits.Text;

            cr.SetDataSource(ds);
            sdtSubReportViewer.crystalReportViewer1.ReportSource = cr;
            sdtSubReportViewer.crystalReportViewer1.Refresh();
            sdtSubReportViewer.Show();
        }
    }
}
