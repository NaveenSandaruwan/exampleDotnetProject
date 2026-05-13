using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MyAPI.Models;

namespace MyAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private StudentService studentService;

        public StudentController(StudentService studentService)
        {
            this.studentService = studentService;
        }

        [HttpGet]
        public IActionResult Get()
        {

            return Ok(studentService.GetStudents());
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            Console.WriteLine(student.Name);
            studentService.CreateStudent(student);
            return Ok("Student created");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            studentService.DeleteStudent(id);
            return NoContent();
            }
            
        }
}


