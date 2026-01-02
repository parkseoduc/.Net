using AsmStudent.DBContext;
using AsmStudent.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AsmStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly StudentDbContext studentDbContext;

        public CoursesController(StudentDbContext studentDbContext)
        {
            this.studentDbContext = studentDbContext;
        }
        // GET: api/<CoursesController>
        [HttpGet]
        public IEnumerable<Courses> Get()
        {
            var courses = studentDbContext.Courses.ToList();
            return courses;
        }

        // GET api/<CoursesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var course = studentDbContext.Courses.FirstOrDefault(x => x.CourseId == id);
            if (course == null)
                return NotFound();
            return Ok(course);
        }

        // POST api/<CoursesController>
        [HttpPost]
        public IActionResult Post([FromBody] Courses model)
        {
            studentDbContext.Courses.Add(model);
            studentDbContext.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = model.CourseId }, model);
        }

        // PUT api/<CoursesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Courses model)
        {
            var course = studentDbContext.Courses.FirstOrDefault(x => x.CourseId == id);
            if (course == null)
                return NotFound();
            course.CourseName = model.CourseName;
            course.Credit = model.Credit;
            studentDbContext.SaveChanges();
            return Ok(course);
        }

        // DELETE api/<CoursesController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = studentDbContext.Courses.FirstOrDefault(x => x.CourseId == id);
            if (course == null)
                return NotFound();
            studentDbContext.Courses.Remove(course);
            studentDbContext.SaveChanges();
            return NoContent();
        }
    }
}
