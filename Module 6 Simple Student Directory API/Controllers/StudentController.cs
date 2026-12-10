using Microsoft.AspNetCore.Mvc;
using Module_6_Simple_Student_Directory_API.Models;

namespace Module_6_Simple_Student_Directory_API
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // In-memory storage
        private static List<Student> students = new List<Student>();

        // CREATE - POST
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (students.Any(s => s.Id == student.Id))
            {
                return BadRequest("Student ID already exists");
            }

            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // READ - GET ALL
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        // READ - GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        // UPDATE - PUT
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            student.Name = updatedStudent.Name;
            student.Department = updatedStudent.Department;

            return Ok(student);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            students.Remove(student);

            return Ok("Student deleted successfully");
        }
    }
}
