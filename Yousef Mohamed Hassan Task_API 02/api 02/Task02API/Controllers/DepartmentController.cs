using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task02API.Data.DbContexts;
using Task02API.Dtos;
using Task02API.Entities;
using Task02API.Serialization;

namespace Task02API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly Task02DbContext context;

        public DepartmentController(Task02DbContext context)
        {
            this.context = context;
        }

        // Way 1: Customize serialization options
        // GET /api/Department/CountBySerialization
        [HttpGet("CountBySerialization")]
        public IActionResult GetDeptDetailsBySerialization()
        {
            List<Department> depts = context.Departments.Include(d => d.Courses).ToList();

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };
            options.Converters.Add(new DepartmentCoursesCountConverter());

            return new JsonResult(depts, options);
        }

        // Way 2: Using DTO
        // GET /api/Department/CountByDTO
        [HttpGet("CountByDTO")]
        public IActionResult GetDeptDetailsByDTO()
        {
            List<Department> depts = context.Departments.Include(d => d.Courses).ToList();
            List<DeptDetailsDTO> res = new List<DeptDetailsDTO>();

            foreach (var item in depts)
            {
                DeptDetailsDTO deptCourse = new DeptDetailsDTO()
                {
                    DeptName = item.Name,
                    CoursesCount = item.Courses?.Count ?? 0
                };
                res.Add(deptCourse);
            }

            return Ok(res);
        }
    }
}
