using LabOopApi.Data;
using LabOopApi.Dtos;
using LabOopApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabOopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EnrollmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var enrollments = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Select(e => new
            {
                e.Id,
                e.StudentId,
                StudentName = e.Student == null ? null : $"{e.Student.FirstName} {e.Student.LastName}",
                e.CourseId,
                CourseTitle = e.Course == null ? null : e.Course.Title,
                e.Grade,
                e.EnrolledAt
            })
            .ToListAsync();

        return Ok(enrollments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment is null)
            return NotFound();

        return Ok(new
        {
            enrollment.Id,
            enrollment.StudentId,
            Student = enrollment.Student is null ? null : new { enrollment.Student.Id, enrollment.Student.FirstName, enrollment.Student.LastName, enrollment.Student.Email },
            enrollment.CourseId,
            Course = enrollment.Course is null ? null : new { enrollment.Course.Id, enrollment.Course.Title },
            enrollment.Grade,
            enrollment.EnrolledAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<Enrollment>> Create(EnrollmentCreateDto dto)
    {
        var studentExists = await _db.Students.AnyAsync(s => s.Id == dto.StudentId);
        if (!studentExists)
            return BadRequest("Student does not exist.");

        var courseExists = await _db.Courses.AnyAsync(c => c.Id == dto.CourseId);
        if (!courseExists)
            return BadRequest("Course does not exist.");

        var duplicate = await _db.Enrollments.AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId);
        if (duplicate)
            return BadRequest("This student is already enrolled in this course.");

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            CourseId = dto.CourseId,
            Grade = dto.Grade,
            EnrolledAt = DateTime.UtcNow
        };

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EnrollmentUpdateDto dto)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null)
            return NotFound();

        var studentExists = await _db.Students.AnyAsync(s => s.Id == dto.StudentId);
        if (!studentExists)
            return BadRequest("Student does not exist.");

        var courseExists = await _db.Courses.AnyAsync(c => c.Id == dto.CourseId);
        if (!courseExists)
            return BadRequest("Course does not exist.");

        var duplicate = await _db.Enrollments.AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId && e.Id != id);
        if (duplicate)
            return BadRequest("This student is already enrolled in this course.");

        enrollment.StudentId = dto.StudentId;
        enrollment.CourseId = dto.CourseId;
        enrollment.Grade = dto.Grade;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null)
            return NotFound();

        _db.Enrollments.Remove(enrollment);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
