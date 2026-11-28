using System.ComponentModel.DataAnnotations;

namespace MVC03.Models.VMcalsses
{
    public class RoleViewModel
    {
        [Required(ErrorMessage = "Role name is required")]
        [Display(Name = "Role Name")]
        [MinLength(3, ErrorMessage = "Role name must be at least 3 characters")]
        public string RoleName { get; set; } = string.Empty;
    }
}
