using LabOopApi.Data;
using LabOopApi.Dtos;
using LabOopApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabOopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var courses = await _db.Courses
            .Include(c => c.Department)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .Select(c => new
            {
                c.Id,
                c.Title,
                c.Description,
                c.DepartmentId,
                DepartmentName = c.Department != null ? c.Department.Name : null,
                StudentsCount = c.Enrollments.Count
            })
            .ToListAsync();

        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var course = await _db.Courses
            .Include(c => c.Department)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null)
            return NotFound();

        return Ok(new
        {
            course.Id,
            course.Title,
            course.Description,
            course.DepartmentId,
            Department = course.Department is null ? null : new { course.Department.Id, course.Department.Name },
            Students = course.Enrollments.Select(e => new
            {
                e.StudentId,
                StudentName = e.Student == null ? null : $"{e.Student.FirstName} {e.Student.LastName}",
                e.Grade,
                e.EnrolledAt
            })
        });
    }

    [HttpPost]
    public async Task<ActionResult<Course>> Create(CourseCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required.");

        var departmentExists = await _db.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
        if (!departmentExists)
            return BadRequest("Department does not exist.");

        var course = new Course
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            DepartmentId = dto.DepartmentId
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CourseUpdateDto dto)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null)
            return NotFound();

        var departmentExists = await _db.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
        if (!departmentExists)
            return BadRequest("Department does not exist.");

        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required.");

        course.Title = dto.Title.Trim();
        course.Description = dto.Description?.Trim();
        course.DepartmentId = dto.DepartmentId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _db.Courses.Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
        if (course is null)
            return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
