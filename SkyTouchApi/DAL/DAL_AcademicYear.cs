using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using System.Data.SqlClient;

namespace SkyTouchApi.DAL
{
    public class DAL_AcademicYear: IAcademicYearRepository
    {
        private readonly DbHelper _dbHelper;
        public DAL_AcademicYear(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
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
