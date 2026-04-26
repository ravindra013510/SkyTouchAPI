using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkyTouchApi.Interfaces;

namespace SkyTouchApi.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SectionController : Controller
    {
        private readonly ISectionRepository _sectionRepository;
        public SectionController(ISectionRepository sectionRepository)
        {
            _sectionRepository = sectionRepository;
        }
        [HttpGet]
        public IActionResult GetSection(int id)
        {

            var result = _sectionRepository.GetSection(id);
            return Ok(result);
        }
       
    }
}
