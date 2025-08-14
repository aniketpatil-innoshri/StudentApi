using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Models.Common;
using StudentApi.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.JsonPatch;



namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        // Constructor-based Dependency Injection
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> Get(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound(new ApiResponse<Student>(false, "Student not found"));
            }

            return Ok(new ApiResponse<Student>(true, "Student retrieved successfully", student));
        }


        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Student>>> Post(Student student)
        {
            var created = await _studentService.AddStudentAsync(student);
            return CreatedAtAction(nameof(Get), new { id = created.Id },
                new ApiResponse<Student>(true, "Student created successfully", created));
        }



        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> Put(int id, Student updatedStudent)
        {
            if (id != updatedStudent.Id)
            {
                return BadRequest(new ApiResponse<Student>(false, "ID mismatch between URL and body"));
            }

            var existingStudent = await _studentService.GetStudentByIdAsync(id);
            if (existingStudent == null)
            {
                return NotFound(new ApiResponse<Student>(false, "Student not found"));
            }

            existingStudent.Name = updatedStudent.Name;
            existingStudent.Course = updatedStudent.Course;

            await _studentService.UpdateStudentAsync(existingStudent);

            return Ok(new ApiResponse<Student>(true, "Student updated successfully", existingStudent));
        }


        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound(new ApiResponse<object>(false, "Student not found"));
            }

            await _studentService.DeleteStudentAsync(id);
            return Ok(new ApiResponse<object>(true, "Student deleted successfully"));
        }

        // PATCH: api/students/5
        // PATCH: api/students/5
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] JsonPatchDocument<Student> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest(new { message = "Patch document cannot be null." });
            }

            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            // Apply patch
            patchDoc.ApplyTo(student, ModelState);

            // Validate model after patch
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _studentService.UpdateStudentAsync(student);

            return Ok(new
            {
                message = "Student updated successfully.",
                student
            });
        }



    }
}
