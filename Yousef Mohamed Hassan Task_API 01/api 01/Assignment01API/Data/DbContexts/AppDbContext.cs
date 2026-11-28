using Assignment01API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Assignment01API.Data.DbContexts
{
    public class AppDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Crs_name = "CSharp", crs_desc = "C# Programming Fundamentals and OOP", Duration = 60 },
                new Course { ID = 2, Crs_name = "SQL", crs_desc = "Database Design and T-SQL", Duration = 40 },
                new Course { ID = 3, Crs_name = "WebAPI", crs_desc = "RESTful Services with ASP.NET Core", Duration = 50 }
            );
        }
    }
}
