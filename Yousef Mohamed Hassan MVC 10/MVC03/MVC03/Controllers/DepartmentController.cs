using Microsoft.AspNetCore.Mvc;
using MVC03.Models.BLClasses;
using MVC03.Models.Classes;
using MVC03.Models.VMcalsses;

namespace MVC03.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DepartmentBL departmentBL = new DepartmentBL();

        // Department/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View("Index", departmentBL.Getall());
        }

        // Department/byid?id=1
        [HttpGet]
        public IActionResult byid(int id)
        {
            Department department = departmentBL.GetbyId(id);
            if (department == null)
            {
                return NotFound();
            }
            return View("byid", department);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View("Add", new Department());
        }

        // 1-2 Protect yourself from CSRF attacks in Post actions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Department department)
        {
            if (ModelState.IsValid)
            {
                departmentBL.AddDept(department);
                return RedirectToAction(nameof(Index));
            }
            return View("Add", department);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Department department = departmentBL.GetbyId(id);
            if (department == null)
            {
                return NotFound();
            }
            return View("Edit", department);
        }

        // 1-2 Protect yourself from CSRF attacks in Post actions
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Department department, int id)
        {
            int targetId = id != 0 ? id : department.Id;
            if (ModelState.IsValid)
            {
                Department oldDept = departmentBL.GetbyId(targetId);
                if (oldDept != null)
                {
                    oldDept.Name = department.Name;
                    departmentBL.SaveInDB();
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            return View("Edit", department);
        }

        //  /Department/deptwithstudent
        public IActionResult deptwithstudent()
        {
            List<Department> departments = departmentBL.Getall();
            List<deptwithstudentVM> dwsList = new List<deptwithstudentVM>();

            foreach (Department item in departments)
            {
                deptwithstudentVM dws = new deptwithstudentVM();
                dws.deptname = item.Name;
                if (item.Students != null)
                {
                    foreach (Student it in item.Students)
                    {
                        dws.stunames.Add(it.Name);
                    }
                }
                dwsList.Add(dws);
            }
            return View("deptwithstudent", dwsList);
        }
    }
}
