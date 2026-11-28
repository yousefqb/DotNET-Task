using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC03.Models.VMcalsses;

namespace MVC03.Controllers
{
    // Requirement: make endpoint of Add Role Authorized for authenticated user with role admin
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }

        // Requirement: make endpoint of Add Role Authorized for authenticated user with role admin
        [HttpGet]
        public IActionResult AddRole()
        {
            return View(new RoleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await _roleManager.RoleExistsAsync(model.RoleName))
                {
                    ModelState.AddModelError("RoleName", "This role already exists!");
                    return View(model);
                }

                var result = await _roleManager.CreateAsync(new IdentityRole(model.RoleName.Trim()));
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Role '{model.RoleName}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }
    }
}
