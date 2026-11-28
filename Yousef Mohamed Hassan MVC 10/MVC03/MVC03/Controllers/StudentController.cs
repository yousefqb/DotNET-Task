using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC03.Models.BLClasses;
using MVC03.Models.Classes;

namespace MVC03.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentBL studentBL = new StudentBL();
        private readonly DepartmentBL departmentBL = new DepartmentBL();

        [HttpGet]
        public IActionResult Index()
        {
            return View("Index", studentBL.Getall());
        }

        [HttpGet]
        public IActionResult byid(int id)
        {
            Student student = studentBL.GetbyId(id);
            if (student == null)
            {
                return NotFound();
            }
            return View("byid", student);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name");
            return View("Add", new Student());
        }

        // 1-2 Protect yourself from CSRF attacks in Post actions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Student student)
        {
            if (ModelState.IsValid)
            {
                studentBL.AddStu(student);
                return RedirectToAction(nameof(Index));
            }
            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name", student.DepartmentId);
            return View("Add", student);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student stu = studentBL.GetbyId(id);
            if (stu == null)
            {
                return NotFound();
            }

            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name", stu.DepartmentId);
            return View("Edit", stu);
        }

        // 1-2 Protect yourself from CSRF attacks in Post actions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Student student, int Id)
        {
            int targetId = Id != 0 ? Id : student.Id;
            if (ModelState.IsValid)
            {
                Student oldstudent = studentBL.GetbyId(targetId);
                if (oldstudent != null)
                {
                    oldstudent.Name = student.Name;
                    oldstudent.Salary = student.Salary;
                    oldstudent.DepartmentId = student.DepartmentId;
                    studentBL.SaveInDB();
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }

            ViewData["DeptList"] = new SelectList(departmentBL.Getall(), "Id", "Name", student.DepartmentId);
            return View("Edit", student);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student student = studentBL.GetbyId(id);
            if (student == null)
            {
                return NotFound();
            }
            return View("Delete", student);
        }

        // 1-2 Protect yourself from CSRF attacks in Post actions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            Student del = studentBL.GetbyId(id);
            if (del != null)
            {
                studentBL.Delete(del);
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }
    }
}
