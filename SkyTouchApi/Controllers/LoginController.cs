using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;

namespace SkyTouchApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IJwtService _jwtService;

        public LoginController(ILoginRepository loginRepository, IJwtService jwtService)
        {
            _loginRepository = loginRepository;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _loginRepository.GetUserByUsername(request.Username);

            if (user == null)
                return Unauthorized("Invalid Username");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid)
                return Unauthorized("Invalid Password");

            var token = _jwtService.GenerateToken(user);

            return Ok(new { Token = token });
        }
        [HttpPost]
        public IActionResult CreateAdmin()
        {
            try
            {
                string username = "admin";
                string password = "Admin@123";
                string hash = BCrypt.Net.BCrypt.HashPassword(password);

                User obj = new User();
                obj.FullName = username;
                obj.Username = username;
                obj.PasswordHash = hash;
                obj.Email = "rdevkar30@gmail.com";
                obj.IsActive = 1;
                obj.IdRole = 1;

                var id = _loginRepository.AddUser(obj);

                return Ok(new { Id = id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpPost]
        public IActionResult CreateUser(User obj)
        {
            try
            {
               
                string hash = BCrypt.Net.BCrypt.HashPassword(obj.Password);              
                obj.PasswordHash = hash;               
                obj.IsActive = 1;
                obj.IdRole = 1;

                var id = _loginRepository.AddUser(obj);

                return Ok(new { Id = id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
