using Microsoft.EntityFrameworkCore;
using Task02API.Entities;

namespace Task02API.Data.DbContexts
{
    public class Task02DbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }

        public Task02DbContext(DbContextOptions<Task02DbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { stID = 1, Name = "CS" },
                new Department { stID = 2, Name = "IS" },
                new Department { stID = 3, Name = "IT" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "C#", DepartmentId = 1 },
                new Course { Id = 2, Name = "ASP.NET Core Web API", DepartmentId = 1 },
                new Course { Id = 3, Name = "Data Structures", DepartmentId = 1 },
                new Course { Id = 4, Name = "Database Systems", DepartmentId = 2 },
                new Course { Id = 5, Name = "Systems Analysis", DepartmentId = 2 },
                new Course { Id = 6, Name = "Computer Networks", DepartmentId = 3 }
            );
        }
    }
}
