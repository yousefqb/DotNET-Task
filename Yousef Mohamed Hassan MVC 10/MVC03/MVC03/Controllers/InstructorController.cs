using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC03.Models.BLClasses;
using MVC03.Models.Classes;

namespace MVC03.Controllers
{
    public class InstructorController : Controller
    {
        private readonly InstructorBL instructorBL = new InstructorBL();
        private readonly DepartmentBL departmentBL = new DepartmentBL();

        // Requirement: make endpoint of Instructor/Index authorized for Authenticated Users only
        [Authorize]
        [HttpGet]
        public IActionResult Index()
        {
            var instructors = instructorBL.GetAll();
            return View("Index", instructors);
        }

        [Authorize]
        [HttpGet]
        public IActionResult byid(int id)
        {
            var instructor = instructorBL.GetById(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return View("byid", instructor);
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet]
        public IActionResult Add()
        {
            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name");
            return View("Add", new Instructor());
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                instructorBL.Add(instructor);
                return RedirectToAction(nameof(Index));
            }
            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name", instructor.DepartmentId);
            return View("Add", instructor);
        }
    }
}
