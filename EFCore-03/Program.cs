using EFCore_03.Data;
using EFCore_03.Models;
using Microsoft.EntityFrameworkCore;


namespace EFCore_03;

internal class Program
{
    static void Main()
    {
        using var context = new AppDbContext();

        Console.WriteLine("=== CREATE ===");
        int instructorId = AddInstructor(context, "Eng. Kareem Adel", "kareem.adel@platform.com", "Backend Developer");
        AddCourse(context, "Microservices Basics", "Intro to microservices", 80m, CourseLevel.Intermediate, instructorId, categoryId: 2);
        AddCourse(context, "Bad Course", null, 20m, CourseLevel.Beginner, instructorId: 999, categoryId: 1);

        var studentIds = AddStudents(context);
        EnrollStudent(context, studentIds[0], courseId: 1);
        EnrollStudent(context, studentIds[0], courseId: 1);  
        EnrollStudent(context, studentIds[0], courseId: 3); 

        Console.WriteLine("\n=== READ ===");
        FindCourse(context, id: 1, title: "ASP.NET Core Web APIs");
        FindCourse(context, id: 999, title: "Unknown Course");
        FilterCourses(context, minPrice: 30m, maxPrice: 100m);
        PrintCategories(context, parentId: 1);
        PrintRoster(context, courseId: 1);

        Console.WriteLine("\n=== UPDATE ===");
        ChangePrice(context, courseId: 1, newPrice: 65m);
        UpdateProgress(context, studentIds[0], courseId: 1, progress: 150m); 
        UpdateProgress(context, studentIds[0], courseId: 1, progress: 100m);
        PublishCourse(context, courseId: 3);

        Console.WriteLine("\n=== DELETE ===");
        UnenrollStudent(context, studentIds[0], courseId: 1);
        DeleteCategoryTryCatch(context, categoryId: 1);
        DeleteCategorySafe(context, categoryId: 1);
        DeleteCourse(context, courseId: 1);
    }

    // ---------------- CREATE ----------------

    static int AddInstructor(AppDbContext db, string name, string email, string? bio)
    {
        var instructor = new Instructor
        {
            FullName = name,
            Email = email,
            Bio = bio,
            JoinedDate = DateTime.UtcNow
        };

        db.Instructors.Add(instructor); 
        db.SaveChanges();               

        Console.WriteLine($"Added Instructor '{instructor.FullName}' (Id = {instructor.Id})");
        return instructor.Id;
    }

    static void AddCourse(AppDbContext db, string title, string? desc, decimal price, CourseLevel level, int instructorId, int categoryId)
    {
        if (!db.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"Cannot add course '{title}': Instructor {instructorId} not found.");
            return;
        }

        if (!db.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"Cannot add course '{title}': Category {categoryId} not found.");
            return;
        }

        var course = new Course
        {
            Title = title,
            Description = desc,
            Price = price,
            Level = level,
            IsPublished = false,
            PublishedDate = null,
            InstructorId = instructorId,
            CategoryId = categoryId
        };

        db.Courses.Add(course);
        db.SaveChanges();

        Console.WriteLine($"Added Course '{course.Title}' (Id = {course.Id})");
    }

    static List<int> AddStudents(AppDbContext db)
    {
        var students = new List<Student>
        {
            new() { FullName = "Youssef Tarek", Email = "youssef@student.com", DateOfBirth = new DateOnly(2004, 1, 10) },
            new() { FullName = "Mariam Hany", Email = "mariam@student.com", DateOfBirth = new DateOnly(2003, 11, 5) },
            new() { FullName = "Ziad Mostafa", Email = "ziad@student.com", DateOfBirth = new DateOnly(2005, 4, 18) }
        };

        db.Students.AddRange(students);
        db.SaveChanges();

        var ids = students.Select(s => s.Id).ToList();
        Console.WriteLine($"Added 3 students with Ids: {string.Join(", ", ids)}");
        return ids;
    }

    static void EnrollStudent(AppDbContext db, int studentId, int courseId)
    {
        if (db.Students.Find(studentId) is null)
        {
            Console.WriteLine($"Enrollment refused: Student {studentId} does not exist.");
            return;
        }

        var course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Enrollment refused: Course {courseId} does not exist.");
            return;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine($"Enrollment refused: Course '{course.Title}' is not published.");
            return;
        }

        if (db.Enrollments.Find(studentId, courseId) is not null)
        {
            Console.WriteLine($"Enrollment refused: Student {studentId} is already enrolled in Course {courseId}.");
            return;
        }

        db.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow,
            ProgressPercentage = 0m,
            Status = EnrollmentStatus.Active
        });
        db.SaveChanges();

        Console.WriteLine($"Enrolled Student {studentId} in '{course.Title}'.");
    }

    // ---------------- READ ----------------

    static void FindCourse(AppDbContext db, int id, string title)
    {
        var byId = db.Courses.Find(id);
        Console.WriteLine(byId is null ? $"Course Id={id}: not found" : $"Course Id={id}: {byId.Title} (${byId.Price})");

        var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);
        Console.WriteLine(byTitle is null ? $"Course Title='{title}': not found" : $"Course Title='{title}': Id={byTitle.Id}, {byTitle.Level}");
    }

    static void FilterCourses(AppDbContext db, decimal minPrice, decimal maxPrice)
    {
        var list = db.Courses
            .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })
            .ToList();

        Console.WriteLine($"Courses between ${minPrice} and ${maxPrice}:");
        foreach (var item in list)
            Console.WriteLine($"- {item.Title} | {item.Level} | ${item.Price}");
    }

    static void PrintCategories(AppDbContext db, int parentId)
    {
        var subs = db.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
        Console.WriteLine($"Sub-categories of Category {parentId}:");
        foreach (var c in subs) Console.WriteLine($"- {c.Name}");

        var roots = db.Categories.Where(c => c.ParentCategoryId == null).ToList();
        Console.WriteLine("Top-level categories:");
        foreach (var c in roots) Console.WriteLine($"- {c.Name}");
    }

    static void PrintRoster(AppDbContext db, int courseId)
    {
        var studentIds = db.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();

        var names = db.Students
            .Where(s => studentIds.Contains(s.Id))
            .Select(s => s.FullName)
            .ToList();

        Console.WriteLine($"Course {courseId} enrolled students count: {names.Count}");
        foreach (var name in names)
            Console.WriteLine($"- {name}");
    }

    // ---------------- UPDATE ----------------

    static void ChangePrice(AppDbContext db, int courseId, decimal newPrice)
    {
        var course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        course.Price = newPrice;
        db.SaveChanges();
        Console.WriteLine($"Updated '{course.Title}' price to ${newPrice}.");
    }

    static void UpdateProgress(AppDbContext db, int studentId, int courseId, decimal progress)
    {
        if (progress is < 0m or > 100m)
        {
            Console.WriteLine($"Invalid progress ({progress}%). Must be between 0 and 100.");
            return;
        }

        var enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine($"Enrollment ({studentId}, {courseId}) not found.");
            return;
        }

        enrollment.ProgressPercentage = progress;
        if (progress == 100m)
            enrollment.Status = EnrollmentStatus.Completed;

        db.SaveChanges();
        Console.WriteLine($"Updated progress for Student {studentId} in Course {courseId} -> {progress}% ({enrollment.Status}).");
    }

    static void PublishCourse(AppDbContext db, int courseId)
    {
        var course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.UtcNow;
        db.SaveChanges();
        Console.WriteLine($"Published '{course.Title}' on {course.PublishedDate:yyyy-MM-dd}.");
    }

    // ---------------- DELETE ----------------

    static void UnenrollStudent(AppDbContext db, int studentId, int courseId)
    {
        var enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine($"Enrollment ({studentId}, {courseId}) not found.");
            return;
        }

        db.Enrollments.Remove(enrollment);
        db.SaveChanges();
        Console.WriteLine($"Unenrolled Student {studentId} from Course {courseId}.");
    }

    static void DeleteCategoryTryCatch(AppDbContext db, int categoryId)
    {
        var category = db.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        try
        {
            db.Categories.Remove(category);
            db.SaveChanges();
            Console.WriteLine($"Deleted Category {categoryId}.");
        }
        catch (DbUpdateException ex)
        {
            db.Entry(category).State = EntityState.Unchanged;
            Console.WriteLine($"Delete failed (DbUpdateException): {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    static void DeleteCategorySafe(AppDbContext db, int categoryId)
    {
        var category = db.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        if (db.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"Cannot delete '{category.Name}' because it has sub-categories.");
            return;
        }

        db.Categories.Remove(category);
        db.SaveChanges();
        Console.WriteLine($"Safely deleted '{category.Name}'.");
    }

    static void DeleteCourse(AppDbContext db, int courseId)
    {
        var course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        int before = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments before deleting Course {courseId}: {before}");

        db.Courses.Remove(course);
        db.SaveChanges();

        int after = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments after deleting Course {courseId}: {after}");

      
    }
}