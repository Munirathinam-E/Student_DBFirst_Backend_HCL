using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudHCLDBFirst.Data;
using StudHCLDBFirst.Models;
namespace StudHCLDBFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        StudentDbContext dbContext;
        public StudentsController(StudentDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(dbContext.Students);
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            dbContext.Students.Add(student);
            dbContext.SaveChanges();
            return Ok("Student Added Successfully");
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            if (student != null)
                dbContext.Students.Update(student);
            dbContext.SaveChanges();
            return Ok("Student Updated Successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = dbContext.Students.Find(id);
            if (student != null)
            {
                dbContext.Students.Remove(student);
            }
            dbContext.SaveChanges();
            return Ok("Student Deleted Successfully");

        }
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = dbContext.Students.Find(id);
            return Ok(student);
        }
        [HttpGet("GetByDepartment/{department}")]
         public IActionResult GetByDepartment(string department)
        {
            var students = dbContext.Students.Where(s => s.Department == department).ToList();
            return Ok(students);
        }
    }
}
