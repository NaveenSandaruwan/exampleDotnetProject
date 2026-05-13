using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MyAPI.Models;

namespace MyAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private TeacherService teacherService;

        public TeacherController(TeacherService teacherService)
        {
            this.teacherService = teacherService;
        }
        [HttpGet]
        public IActionResult Get()  
        {

            return Ok(teacherService.GetTeachers());
        }

        [HttpPost]
        public IActionResult Create(Teacher teacher)
        {
            teacherService.CreateTeacher(teacher);
            return Ok("Teacher created");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            teacherService.DeleteTeacher(id);
            return NoContent();
        }
    }
}

