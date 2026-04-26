using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using Microsoft.Data.SqlClient;
namespace SkyTouchApi.DAL
{
    public class DAL_Student: IStudentRepository
    {
        private readonly DbHelper _dbHelper;
        public DAL_Student(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public DataTable AddStudent(Student obj)
        {
            SqlParameter[] parameters = new SqlParameter[]
           {
              
              new SqlParameter("@Studentname", obj.Name),
               new SqlParameter("@Fathername", obj.FatherName),
               new SqlParameter("@Mothername", obj.MotherName),
               new SqlParameter("@Surname", obj.SurName),
               new SqlParameter("@email", obj.Email),
               new SqlParameter("@adharcard", obj.Adharcard),
               new SqlParameter("@address", obj.Address),
               new SqlParameter("@student_contact", obj.Contact),
               new SqlParameter("@birthdate", obj.dob),
               new SqlParameter("@id_acadmic_year", obj.IdAcadmicYear)

           };
            var dt = _dbHelper.ExecuteStoredProcedure("sp_insert_studentdata", parameters);
            return dt;

           
    }

        public List<Student> GetStudentList()
        {
            var list = new List<Student>();

            SqlParameter[] parameters = new SqlParameter[] { };

            var dt = _dbHelper.ExecuteStoredProcedure("sp_Get_Student", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Student
                {
                    //IdAcadmicYear = Convert.ToInt32(row["id_acadmic"]),
                    Id_student = Convert.ToInt32(row["id_student"]),
                    Name = row["student_name"].ToString(),
                    FatherName = row["student_fathername"].ToString(),
                    MotherName = row["student_mothername"].ToString(),
                    SurName = row["student_surname"].ToString(),
                    Email = row["email"].ToString(),
                    Address = row["address"].ToString(),
                    Contact = row["student_contact"].ToString(),
                    dob = row["birthdate"].ToString(),
                    AcadmicYear = row["year"].ToString(),
                    Adharcard = row["adharcard"].ToString()

                });
            }

            return list;
        }

        
    }


}
