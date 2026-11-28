using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC03.Models.Classes;
using MVC03.Models.Configclasses;

namespace MVC03.Data.DbContexts
{
    public class DepiDbcontext : IdentityDbContext<IdentityUser>
    {
        public DepiDbcontext() { }

        public DepiDbcontext(DbContextOptions<DepiDbcontext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Depi;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            }
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // CRITICAL: Call base.OnModelCreating for Identity tables configuration!
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new DepartmentConfig());
            modelBuilder.ApplyConfiguration(new StudentConfig());
        }
    }
}
