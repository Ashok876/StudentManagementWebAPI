using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Models.Entities;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public StudentController(ApplicationDbContext dbContext) { 
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var allStudents = dbContext.Student.ToList();

            return Ok(allStudents);
        }

        [HttpPost]
        public IActionResult AddStudent(AddStudentDto addStudentDto)
        {
            var addstudent = new Student()
            {
                Name = addStudentDto.Name,
                Email = addStudentDto.Email,
                College = addStudentDto.College,
                Department = addStudentDto.Department
            };
            dbContext.Student.Add(addstudent);
            dbContext.SaveChanges();

            return Ok(addstudent);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetStudentById(Guid id)
        {
            var student = dbContext.Student.Find(id);

            if(student is null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult updateStudent(Guid id,UpdateStudentDto updateStudentDto)
        {
            var student = dbContext.Student.Find(id);

            if(student is null)
            {
                return NotFound();
            }
            student.Name = updateStudentDto.Name;
            student.Email = updateStudentDto.Email;
            student.College = updateStudentDto.College;
            student.Department = updateStudentDto.Department;
            dbContext.SaveChanges();

            return Ok(student);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteStudent(Guid id)
        {
            var student = dbContext.Student.Find(id);
            if(student is null)
            {
                return NotFound();
            }

            dbContext.Student.Remove(student);

            dbContext.SaveChanges();
            return Ok(student);
        }

    }
}
