using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MVC03.Models.Classes
{
    public class Student
    {
        [HiddenInput(DisplayValue = false)]
        public int Id { get; set; }

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Please enter student name")]
        [MaxLength(30, ErrorMessage = "Name must be less than 30 characters")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF\s]+$", ErrorMessage = "Name must contain letters only (Arabic or English)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter salary")]
        [Range(7000, 20000, ErrorMessage = "Salary must be between 7000 and 20000")]
        public int Salary { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Please select a department")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid department")]
        public int DepartmentId { get; set; }

        [ValidateNever]
        public Department? Department { get; set; }
    }
}
