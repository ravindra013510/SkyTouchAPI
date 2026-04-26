using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SkyTouchApi.DAL
{
    public class DAL_AcademicYear: IAcademicYearRepository
    {
        private readonly DbHelper _dbHelper;
        public DAL_AcademicYear(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<AcademicYear> GetAcademicYear()
        {
            var list = new List<AcademicYear>();

            SqlParameter[] parameters = new SqlParameter[] { };

            var dt = _dbHelper.ExecuteStoredProcedure("sp_Get_Acadmic_year", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AcademicYear
                {
                    id_academic = Convert.ToInt32(row["id_acadmic"]),
                    academicyear = row["year"].ToString(),
                    institute_name = row["s_name"].ToString(),
                    institute_address = row["address"].ToString()
                });
            }

            return list;
        }


        public DataTable GetAcadmicYear()
        {

            SqlParameter[] parameters = new SqlParameter[]
           {

           };
            var dt = _dbHelper.ExecuteStoredProcedure("sp_Get_Acadmic_year", parameters);
            return dt;
        }

        
        public int AddAcadmicYear(AcademicYear Objjson)
        {
            SqlParameter[] parameters = new SqlParameter[]
           {
              new SqlParameter("@id_acadmic_year", Objjson.id_academic),
               new SqlParameter("@acadmic_year", Objjson.academicyear),
               new SqlParameter("@name", Objjson.institute_name),
               new SqlParameter("@address", Objjson.institute_address)
           };
            int result = _dbHelper.ExecuteScalarInt("sp_insert_update_acadmicyear", parameters);
            
           
            return result;
        }
    }
}
