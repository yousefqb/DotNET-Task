using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task02API.Entities
{
    [Table("Department")]
    public class Department
    {
        [Key]
        public int stID { get; set; }
        public string Name { get; set; }

        public List<Course>? Courses { get; set; }
    }
}
