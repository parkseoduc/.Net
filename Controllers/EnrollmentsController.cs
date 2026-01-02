using AsmStudent.DBContext;
using AsmStudent.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AsmStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly StudentDbContext studentDbContext;

        public EnrollmentsController(StudentDbContext studentDbContext)
        {
            this.studentDbContext = studentDbContext;
        }
        // GET: api/<EnrollmentsController>
        [HttpGet]
        public IEnumerable<Enrollments> Get()
        {
           var enrollments = studentDbContext.Enrollments.ToList();
            return enrollments;
        }

        // GET api/<EnrollmentsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var enrollment = studentDbContext.Enrollments.FirstOrDefault(x => x.EnrollmentId == id);
            if (enrollment == null)
                return NotFound();
            return Ok(enrollment);
        }

        // POST api/<EnrollmentsController>
        [HttpPost]
        public IActionResult Post([FromBody] Enrollments model)
        {
            if(model == null)
                return BadRequest();

            if (!studentDbContext.Students.Any(s => s.StudentId == model.StudentId))
                return BadRequest("Invalid StudentId");

            if (!studentDbContext.Courses.Any(c => c.CourseId == model.CourseId))
                return BadRequest("Invalid CourseId");

            studentDbContext.Enrollments.Add(model);
            studentDbContext.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = model.EnrollmentId }, model);
        }

        // PUT api/<EnrollmentsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Enrollments model)
        {
            var enrollment = studentDbContext.Enrollments.FirstOrDefault(x => x.EnrollmentId == id);
            if (enrollment == null)
                return NotFound();
            
            if (!studentDbContext.Students.Any(s => s.StudentId == model.StudentId))
                return BadRequest("Invalid StudentId");

            if (!studentDbContext.Courses.Any(c => c.CourseId == model.CourseId))
                return BadRequest("Invalid CourseId");

            enrollment.StudentId = model.StudentId;
            enrollment.CourseId = model.CourseId;
            enrollment.EnrollDate = model.EnrollDate;
            
            studentDbContext.SaveChanges();
            return Ok(enrollment);
        }

        // DELETE api/<EnrollmentsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var enrollment = studentDbContext.Enrollments.FirstOrDefault(x => x.EnrollmentId == id);
            if (enrollment == null)
                return NotFound();
            studentDbContext.Enrollments.Remove(enrollment);
            studentDbContext.SaveChanges();
            return NoContent();
        }
    }
}
