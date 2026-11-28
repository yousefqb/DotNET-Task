using Assignment01API.Data.DbContexts;
using Assignment01API.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Assignment01API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext context;

        public CourseController(AppDbContext context)
        {
            this.context = context;
        }

        // GET /api/Course
        [HttpGet]
        public IActionResult get()
        {
            List<Course> courses = context.Courses.ToList();
            if (courses.Count > 0)
            {
                return Ok(courses);
            }
            return NotFound();
        }

        // DELETE /api/Course/{id}
        [HttpDelete("{id:int}")]
        public IActionResult deleteCourse(int id)
        {
            Course? course = context.Courses.FirstOrDefault(c => c.ID == id);
            if (course == null)
            {
                return NotFound();
            }

            context.Courses.Remove(course);
            context.SaveChanges();

            List<Course> courses = context.Courses.ToList();
            return Ok(courses);
        }

        // PUT /api/Course/{id}
        [HttpPut("{id:int}")]
        public IActionResult put(int id, Course course)
        {
            if (course == null || id != course.ID)
            {
                return BadRequest();
            }

            Course? oldCourse = context.Courses.FirstOrDefault(c => c.ID == id);
            if (oldCourse == null)
            {
                return NotFound();
            }

            oldCourse.Crs_name = course.Crs_name;
            oldCourse.crs_desc = course.crs_desc;
            oldCourse.Duration = course.Duration;
            context.SaveChanges();

            return NoContent();
        }

        // POST /api/Course
        [HttpPost]
        public IActionResult post(Course? course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            context.Courses.Add(course);
            context.SaveChanges();

            return CreatedAtAction(nameof(getById), new { id = course.ID }, course);
        }

        // GET /api/Course/{id}
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            Course? course = context.Courses.FirstOrDefault(c => c.ID == id);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        // GET /api/Course/{name}
        [HttpGet("{name}")]
        public IActionResult couseByName(string name)
        {
            Course? course = context.Courses.FirstOrDefault(c => c.Crs_name == name);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }
    }
}
