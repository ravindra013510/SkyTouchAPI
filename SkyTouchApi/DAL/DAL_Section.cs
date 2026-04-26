using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SkyTouchApi.DAL
{
    public class DAL_Section: ISectionRepository
    {
        private readonly DbHelper _dbHelper;
        public DAL_Section(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public DataTable AddSection(Section obj)
        {
            SqlParameter[] parameters = new SqlParameter[]
           {

           //test 

           };
            var dt = _dbHelper.ExecuteStoredProcedure("sp_insert_studentdata", parameters);
            return dt;


        }

        public List<Section> GetSection(int IdAcadmicYear)
        {
            var list = new List<Section>();
            var list1 = new List<Section>();
            SqlParameter[] parameters = new SqlParameter[]
          {
              new SqlParameter("@id_acadmic_year", IdAcadmicYear)
          };

            var dt = _dbHelper.ExecuteStoredProcedure("sp_Get_Section", parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Section
                {
                    //IdAcadmicYear = Convert.ToInt32(row["id_acadmic"]),
                    Id_Section = Convert.ToInt32(row["id_section"]),
                    SectionName = row["section"].ToString(),
                    AcadmicYear = row["year"].ToString()

                });
            }

            //test  2
            return list;
        }
    }
}
