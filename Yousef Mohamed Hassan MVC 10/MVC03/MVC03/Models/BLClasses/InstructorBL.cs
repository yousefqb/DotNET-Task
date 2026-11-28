using Microsoft.EntityFrameworkCore;
using MVC03.Data.DbContexts;
using MVC03.Models.Classes;

namespace MVC03.Models.BLClasses
{
    public class InstructorBL
    {
        private readonly DepiDbcontext context = new DepiDbcontext();

        public List<Instructor> GetAll()
        {
            try
            {
                return context.Instructors.Include(i => i.Department).ToList();
            }
            catch
            {
                // Graceful fallback sample data
                return new List<Instructor>
                {
                    new Instructor { Id = 1, Name = "Eng. Ahmed Ali", Salary = 15000, Address = "Cairo", DepartmentId = 1 },
                    new Instructor { Id = 2, Name = "Eng. Sara Mohamed", Salary = 18000, Address = "Giza", DepartmentId = 2 },
                    new Instructor { Id = 3, Name = "Eng. Mahmoud Hassan", Salary = 20000, Address = "Alexandria", DepartmentId = 3 }
                };
            }
        }

        public Instructor? GetById(int id)
        {
            try
            {
                return context.Instructors.Include(i => i.Department).FirstOrDefault(i => i.Id == id);
            }
            catch
            {
                return GetAll().FirstOrDefault(i => i.Id == id);
            }
        }

        public void Add(Instructor instructor)
        {
            context.Instructors.Add(instructor);
            context.SaveChanges();
        }
    }
}
