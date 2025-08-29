using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySqlConnector;

namespace GenerateReport
{
    class StudentSubjectsClass
    {
        DBconnectNF connect = new DBconnectNF();
        public bool insertStudentSubject(string std_no, 
                                string lname, 
                                string fname, 
                                string mname, 
                                string course, 
                                string year, 
                                string sem, 
                                string block, 
                                string sy,                   
                                string code,                  
                                string desc,                   
                                int lec_units,                   
                                int lab_units,                   
                                string pre_q,                  
                                int total_units                   
                                )
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `student_subjects`(`Student_No`, `Last_Name`, `First_Name`, `Middle_Name`, `Course`, `Year`, `Sem`, `Block`, `School_Year`, `Code`, `Description`, `Lec_Units`, `Lab_Units`, `PreQ`, `Total_Units`) VALUES (@stdno,@lname,@fname,@mname,@course,@year,@sem,@block,@sy,@code,@desc,@lecunits,@labunits,@preq,@totalunits)", connect.GetConnection);
            // MySqlDataAdapter adapter = new MySqlDataAdapter(command);

            //@,@,@,@,@,@,@,@,@,@,@,@,@,@,@,@
            command.Parameters.Add("@stdno", MySqlDbType.VarChar).Value = std_no;
            command.Parameters.Add("@lname", MySqlDbType.VarChar).Value = lname;
            command.Parameters.Add("@fname", MySqlDbType.VarChar).Value = fname;
            command.Parameters.Add("@mname", MySqlDbType.VarChar).Value = mname;
            command.Parameters.Add("@course", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@year", MySqlDbType.VarChar).Value = year;
            command.Parameters.Add("@sem", MySqlDbType.VarChar).Value = sem;
            command.Parameters.Add("@block", MySqlDbType.VarChar).Value = block;
            command.Parameters.Add("@sy", MySqlDbType.VarChar).Value = sy;
            command.Parameters.Add("@code", MySqlDbType.VarChar).Value = code;
            command.Parameters.Add("@desc", MySqlDbType.VarChar).Value = desc;
            command.Parameters.Add("@lecunits", MySqlDbType.Int32).Value = lec_units;
            command.Parameters.Add("@labunits", MySqlDbType.Int32).Value = lab_units;
            command.Parameters.Add("@preq", MySqlDbType.VarChar).Value = pre_q;
            command.Parameters.Add("@totalunits", MySqlDbType.Int32).Value = total_units;
           
            //command.ExecuteNonQuery();

            // connect.openConnect();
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

        internal bool insertCourse(string course, string acronym)
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `course_accounting`(`CourseName`,`Department`) VALUES (@1,@2)", connect.GetConnection);
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = acronym;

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

        public bool insertFee(string course, string level, string sem, string type, string amount)
        {
            //connect.openConnect();
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("INSERT INTO `payment_list`(`CourseName`, `YearLevel`, `sem`, `type`, `amount`) VALUES (@1,@2,@3,@4,@5)", connect.GetConnection);
            command.Parameters.Add("@1", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@2", MySqlDbType.VarChar).Value = level;
            command.Parameters.Add("@3", MySqlDbType.VarChar).Value = sem;
            command.Parameters.Add("@4", MySqlDbType.VarChar).Value = type;
            command.Parameters.Add("@5", MySqlDbType.VarChar).Value = amount;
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

        //Update Student Subject
        public bool updateStudentSubject(
                                int id_no,
                                string std_no,
                                string lname,
                                string fname,
                                string mname,
                                string course,
                                string year,
                                string sem,
                                string block,
                                string sy,
                                string code,
                                string desc,
                                int lec_units,
                                int lab_units,
                                string pre_q,
                                int total_units
                                )
        {
            connect.openConnect();
            MySqlCommand command = new MySqlCommand("UPDATE `student_subjects` SET `Student_No`=@stdno, `Last_Name`=@lname, `First_Name`=@fname, `Middle_Name`=@mname, `Course`=@course, `Year`=@year, `Sem`=@sem, `Block`=@block, `School_Year`=@sy, `Code`=@code, `Description`=@desc, `Lec_Units`=@lecunits, `Lab_Units`=@labunits, `PreQ`=@preq, `Total_Units`=@totalunits WHERE `Subject_ID`=@idno", connect.GetConnection);
            // MySqlDataAdapter adapter = new MySqlDataAdapter(command);                                                                                                                                                                                                                                                                            
            command.Parameters.Add("@idno", MySqlDbType.Int32).Value = id_no;
            command.Parameters.Add("@stdno", MySqlDbType.VarChar).Value = std_no;
            command.Parameters.Add("@lname", MySqlDbType.VarChar).Value = lname;
            command.Parameters.Add("@fname", MySqlDbType.VarChar).Value = fname;
            command.Parameters.Add("@mname", MySqlDbType.VarChar).Value = mname;
            command.Parameters.Add("@course", MySqlDbType.VarChar).Value = course;
            command.Parameters.Add("@year", MySqlDbType.VarChar).Value = year;
            command.Parameters.Add("@sem", MySqlDbType.VarChar).Value = sem;
            command.Parameters.Add("@block", MySqlDbType.VarChar).Value = block;
            command.Parameters.Add("@sy", MySqlDbType.VarChar).Value = sy;
            command.Parameters.Add("@code", MySqlDbType.VarChar).Value = code;
            command.Parameters.Add("@desc", MySqlDbType.VarChar).Value = desc;
            command.Parameters.Add("@lecunits", MySqlDbType.Int32).Value = lec_units;
            command.Parameters.Add("@labunits", MySqlDbType.Int32).Value = lab_units;
            command.Parameters.Add("@preq", MySqlDbType.VarChar).Value = pre_q;
            command.Parameters.Add("@totalunits", MySqlDbType.Int32).Value = total_units;

            //command.ExecuteNonQuery();

            // connect.openConnect();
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
        //create a function to get course list
        public DataTable getStudentSubject(MySqlCommand command)
        {
            command.Connection = connect.GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable getstudentpayment(MySqlCommand command)
        {
            command.Connection = connect.GetConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

/*        internal bool insertstudentpayment(string id1, string balance1, string sem2, string year, string year1)
        {
            
        }*/

        //create a function to delete subject
        public bool deleteStudentSubject(int id)
        {
            MySqlCommand command = new MySqlCommand("DELETE FROM `student_subjects` WHERE `Subject_ID`=@id", connect.GetConnection);

            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            connect.openConnect();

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
