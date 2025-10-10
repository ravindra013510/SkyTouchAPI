using Microsoft.AspNetCore.Mvc;
using SkyTouchApi.Models;
using System.Data.SqlClient;

namespace SkyTouchApi.Controllers
{
    [ApiController]   // ✅ marks this as API
    [Route("api/[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly DbHelper _dbHelper;
        
        public AuthController(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }


        [HttpPost("login")] 
        public IActionResult Login([FromBody] user request)
        {

            // Hash the entered password
            var passwordHash = PasswordHelper.HashPassword(request.Password);

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@Email", request.Email),
            new SqlParameter("@Password", passwordHash)
            };

            var dt = _dbHelper.ExecuteStoredProcedure("sp_CheckLogin", parameters);

            if (dt.Rows.Count > 0)
            {
                return Ok(new { message = "Login Successful", user = dt });
            }
            else
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
        }
    }
}
