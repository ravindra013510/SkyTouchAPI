using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkyTouchApi.DAL;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data.SqlClient;

namespace SkyTouchApi.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AcadmicYearController : ControllerBase
    {
       // private readonly DbHelper _dbHelper;
        private readonly IAcademicYearRepository _academicYearRepo;
        public AcadmicYearController(IAcademicYearRepository academicYearRepo)
        {
            _academicYearRepo = academicYearRepo;
        }

        [HttpGet]
        public IActionResult GetAcademicYearList()
        {

           /* var dt = _academicYearRepo.GetAcadmicYear();
            string json = JsonConvert.SerializeObject(dt);
            return Ok(json);*/

            var result = _academicYearRepo.GetAcademicYear();
            return Ok(result);



            /* DAL_AcademicYear objDL = new DAL_AcademicYear();
             var dt=objDL.GetAcadmicYear();          
             string json = JsonConvert.SerializeObject(dt);
             return Ok(json);*/
        }

         [HttpPost]
         public IActionResult AddAcadmicYear([FromBody] AcademicYear Objjson)
         {

            var id = _academicYearRepo.AddAcadmicYear(Objjson);
             /*  SqlParameter[] parameters = new SqlParameter[]
             {
               new SqlParameter("@id_acadmic_year", Objjson.id_academic),
                new SqlParameter("@acadmic_year", Objjson.academicyear),
                new SqlParameter("@name", Objjson.institute_name),
                new SqlParameter("@address", Objjson.institute_address)
             };            
             int id = _dbHelper.ExecuteScalarInt("sp_insert_update_acadmicyear]", parameters);

             //string json = JsonConvert.SerializeObject(dt);*/

             return Ok(new { Id = id });

         }
    }
}
