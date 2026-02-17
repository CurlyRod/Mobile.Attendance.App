using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile.Attendance.App.Data.Tables
{
    [Table("user_table")]
    public class Student
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }

        public string student_id { get; set; }
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
    }


    [Table("teacher_table")]
    public class Teacher
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public string teacher_id { get; set; }
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
        public string subject_code { get; set; }
    }

    [Table("subjects_table")]
    public class SubjectDetails
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public string subject_id { get; set; }
        public string subject_name { get; set; }
        public string subject_code { get; set; }
        public string subject_time { get; set; } 
        public string subject_desc { get; set; }
    }
}
