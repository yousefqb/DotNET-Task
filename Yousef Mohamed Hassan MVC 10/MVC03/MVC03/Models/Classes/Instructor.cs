using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MVC03.Models.Classes
{
    public class Instructor
    {
        [HiddenInput(DisplayValue = false)]
        public int Id { get; set; }

        [Display(Name = "Instructor Name")]
        [Required(ErrorMessage = "Please enter instructor name")]
        [MaxLength(50)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter salary")]
        [Range(5000, 50000, ErrorMessage = "Salary must be between 5000 and 50000")]
        public decimal Salary { get; set; }

        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Please select a department")]
        public int DepartmentId { get; set; }

        [ValidateNever]
        public Department? Department { get; set; }
    }
}
