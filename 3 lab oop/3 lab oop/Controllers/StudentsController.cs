using LabOopApi.Data;
using LabOopApi.Dtos;
using LabOopApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabOopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StudentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var students = await _db.Students
            .Include(s => s.Enrollments)
            .Select(s => new
            {
                s.Id,
                s.FirstName,
                s.LastName,
                s.Email,
                EnrollmentsCount = s.Enrollments.Count
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var student = await _db.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
            return NotFound();

        return Ok(new
        {
            student.Id,
            student.FirstName,
            student.LastName,
            student.Email,
            Enrollments = student.Enrollments.Select(e => new
            {
                e.Id,
                e.CourseId,
                CourseTitle = e.Course == null ? null : e.Course.Title,
                e.Grade,
                e.EnrolledAt
            })
        });
    }

    [HttpPost]
    public async Task<ActionResult<Student>> Create(StudentCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest("FirstName, LastName and Email are required.");

        var student = new Student
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim()
        };

        _db.Students.Add(student);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Student with this email already exists.");
        }

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentUpdateDto dto)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest("FirstName, LastName and Email are required.");

        student.FirstName = dto.FirstName.Trim();
        student.LastName = dto.LastName.Trim();
        student.Email = dto.Email.Trim();

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Student with this email already exists.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null)
            return NotFound();

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
