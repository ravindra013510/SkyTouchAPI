using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using System.Data.SqlClient;

namespace SkyTouchApi.Controllers
{
    [Authorize]
    [ApiController]   // ✅ marks this as API
    [Route("api/[controller]/[action]")]
    public class MenuController : ControllerBase
    {
       // private readonly DbHelper _dbHelper;
        private readonly IMenuRepository _repo;
        public MenuController(IMenuRepository repo)
        {
            _repo = repo;
        }


        //
        [HttpDelete("{id_menu}")]
        public IActionResult DeleteMenu(int id_menu)
        {
            int result = _repo.DeleteMenu(id_menu); 
            return Ok(new { Result = result });
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetMenuList()
        {
            var dt = _repo.GetMenuList();
            string json = JsonConvert.SerializeObject(dt);
            return Ok(json);
        }
        [Authorize]
        [HttpPost]
        public IActionResult GetMenu([FromBody] menu menuObj)
        {
            var dt = _repo.GetMenu(menuObj);             
            var result = new Dictionary<string, List<string>>();

       

            foreach (DataColumn col in dt.Columns)
            {
                var list = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    if (row[col] != DBNull.Value && !string.IsNullOrWhiteSpace(row[col].ToString()))
                    {
                        list.Add(row[col].ToString());
                    }
                }
                result[col.ColumnName] = list; // column name = key, values = array
            }
            // ASP.NET Core automatically serializes to JSON
            return Ok(result);

            /*
            SqlParameter[] parameters = new SqlParameter[]
           {

                new SqlParameter("@Id_role", menuObj.Id_role)
           };

            var dt = _dbHelper.ExecuteStoredProcedure("sp_GetMenu_test", parameters);

            var result = new Dictionary<string, List<string>>();

            foreach (DataColumn col in dt.Columns)
            {
                var list = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    if (row[col] != DBNull.Value && !string.IsNullOrWhiteSpace(row[col].ToString()))
                    {
                        list.Add(row[col].ToString());
                    }
                }
                result[col.ColumnName] = list; // column name = key, values = array
            }
            // ASP.NET Core automatically serializes to JSON
            return Ok(result);*/


        }
        [Authorize]
        [HttpPost]
        public IActionResult TestAPI()
        {
            
           
            return Ok(new { Id = "working!!" });


        }
        [Authorize]
        [HttpPost]
        public IActionResult GetParentMenu([FromBody] menu menuObj)
        { 
            var dt = _repo.GetParentMenu(menuObj);           
            string json = JsonConvert.SerializeObject(dt);
            return Ok(json);
        }
        [Authorize]
        [HttpPost]
        public IActionResult AddMenu([FromBody] menu menuObj)
        { 
            var dt = _repo.AddMenu(menuObj);// ExecuteStoredProcedure("add_menu", parameters);
            /*// Convert DataTable → JSON string*/
            string json = JsonConvert.SerializeObject(dt);
            return Ok(json);
        }
    }
}
