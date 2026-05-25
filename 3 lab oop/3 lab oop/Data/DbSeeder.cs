using LabOopApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LabOopApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Departments.Any())
            return;

        var departments = new[]
        {
            new Department { Name = "Computer Science" },
            new Department { Name = "Mathematics" },
            new Department { Name = "Physics" }
        };

        db.Departments.AddRange(departments);
        db.SaveChanges();

        var courses = new[]
        {
            new Course { Title = "C# Basics", Description = "Intro to C# and OOP", DepartmentId = departments[0].Id },
            new Course { Title = "Algorithms", Description = "Basic algorithms and data structures", DepartmentId = departments[0].Id },
            new Course { Title = "Linear Algebra", Description = "Vectors and matrices", DepartmentId = departments[1].Id },
            new Course { Title = "Quantum Mechanics", Description = "Introduction to quantum theory", DepartmentId = departments[2].Id }
        };

        db.Courses.AddRange(courses);

        var students = new[]
        {
            new Student { FirstName = "Ivan", LastName = "Petrov", Email = "ivan.petrov@example.com" },
            new Student { FirstName = "Anna", LastName = "Sidorova", Email = "anna.sidorova@example.com" }
        };

        db.Students.AddRange(students);
        db.SaveChanges();

        db.Enrollments.AddRange(
            new Enrollment { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = 5 },
            new Enrollment { StudentId = students[0].Id, CourseId = courses[2].Id, Grade = 4 },
            new Enrollment { StudentId = students[1].Id, CourseId = courses[0].Id, Grade = 5 }
        );

        db.SaveChanges();
    }
}
