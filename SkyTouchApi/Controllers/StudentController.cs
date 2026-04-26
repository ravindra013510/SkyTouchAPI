using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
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
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        [HttpPost]
        public IActionResult AddStudent([FromBody] Student Objjson)
        {
           var id = _studentRepository.AddStudent(Objjson);
            return Ok(new { Id = id });
        }

        [HttpGet]
        public IActionResult GetStudentList()
        {
            
            var result = _studentRepository.GetStudentList();
            return Ok(result);
        }
    }
}
