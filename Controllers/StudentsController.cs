using AsmStudent.DBContext;
using AsmStudent.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AsmStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentDbContext studentDbContext;

        public StudentsController(StudentDbContext studentDbContext)
        {
            this.studentDbContext = studentDbContext;
        }
        // GET: api/<StudentsController>
        [HttpGet]
        public IEnumerable<Students> Get()
        {
            var students = studentDbContext.Students.ToList();
            return students;
        }

        // GET api/<StudentsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = studentDbContext.Students.FirstOrDefault(x => x.StudentId == id);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST api/<StudentsController>
        [HttpPost]
        public IActionResult Post([FromBody] Students model)
        {
            studentDbContext.Students.Add(model);
            studentDbContext.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = model.StudentId }, model);
        }

        // PUT api/<StudentsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Students model)
        {
            var students = studentDbContext.Students.FirstOrDefault(x => x.StudentId == id);
            if (students == null)
                return NotFound();

            students.FullName = model.FullName;
            students.Email = model.Email;
            studentDbContext.SaveChanges();

            return Ok(students);
        }

        // DELETE api/<StudentsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var students = studentDbContext.Students.FirstOrDefault(x => x.StudentId == id);
            if (students == null)
                return NotFound();

            studentDbContext.Students.Remove(students);
            studentDbContext.SaveChanges();
            return NoContent();
        }
    }
}
