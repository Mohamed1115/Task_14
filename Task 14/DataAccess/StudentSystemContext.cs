using Microsoft.EntityFrameworkCore;
using Task_14.Models;

namespace Task_14.DataAccess;

public class StudentSystemContext:DbContext
{
    string connectionString = "Server=localhost;Database=test2;User Id=sa;Password=M0h@med!S3cure#2025;Encrypt=yes;TrustServerCertificate=true;";
    public DbSet<Course>Courses { get; set; }
    public DbSet<Homework>Homeworks { get; set; }
    public DbSet<Resource>Resources { get; set; }
    public DbSet<Student>Students { get; set; }
    public DbSet<StudentCourse>StudentCourses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(connectionString);
        
    }
    
}