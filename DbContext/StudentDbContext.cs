using Microsoft.EntityFrameworkCore;
using AsmStudent.Models;

namespace AsmStudent.DBContext
{
    public class StudentDbContext : DbContext 
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Students>();
            modelBuilder.Entity<Courses>();
            modelBuilder.Entity<Enrollments>();
        }

        public DbSet<Students> Students { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Enrollments> Enrollments { get; set; }
    }
}
