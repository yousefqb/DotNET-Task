using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MVC03.Models.Classes
{
    public class Department
    {
        public int Id { get; set; }

        [Display(Name = "Department Name")]
        [Required(ErrorMessage = "Please enter department name")]
        [MaxLength(30, ErrorMessage = "Department name must be less than 30 characters")]
        [MinLength(2, ErrorMessage = "Department name must be at least 2 characters")]
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF\s]+$", ErrorMessage = "Department name must contain letters only")]
        public string Name { get; set; } = string.Empty;

        [ValidateNever]
        public List<Student>? Students { get; set; }
    }
}
