using EFCore_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EFCore_03.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=OnlineLearningPlatformDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        //------------- gbt el data bmosa3dt ai--------------------------//
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, FullName = "Dr. Ahmed Hassan", Email = "ahmed.hassan@platform.com", Bio = "Senior Backend Architect", JoinedDate = new DateTime(2024, 1, 15) },
                new Instructor { Id = 2, FullName = "Eng. Sara Mahmoud", Email = "sara.mahmoud@platform.com", Bio = "Cloud & DevOps Specialist", JoinedDate = new DateTime(2024, 3, 10) }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming", Description = "Software development topics", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = "ASP.NET Core & EF Core", ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Data Science", Description = "AI, ML, and Analytics", ParentCategoryId = null }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "EF Core Mastery", Description = "Deep dive into Entity Framework Core", Price = 49.99m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2025, 2, 1), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 2, Title = "ASP.NET Core Web APIs", Description = "Build RESTful services", Price = 79.99m, Level = CourseLevel.Advanced, IsPublished = true, PublishedDate = new DateTime(2025, 3, 15), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 3, Title = "C# Fundamentals", Description = "Learn C# from scratch", Price = 29.99m, Level = CourseLevel.Beginner, IsPublished = false, PublishedDate = null, InstructorId = 2, CategoryId = 1 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Omar Khaled", Email = "omar@student.com", DateOfBirth = new DateOnly(2003, 5, 12) },
                new Student { Id = 2, FullName = "Nourhan Ali", Email = "nourhan@student.com", DateOfBirth = new DateOnly(2004, 8, 22) }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2025, 4, 1), ProgressPercentage = 40m, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2025, 4, 2), ProgressPercentage = 100m, Status = EnrollmentStatus.Completed, FinalGrade = 95.5m }
            );
        }
    }
}
