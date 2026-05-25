using LabOopApi.Data;
using LabOopApi.Dtos;
using LabOopApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabOopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var departments = await _db.Departments
            .Include(d => d.Courses)
            .Select(d => new
            {
                d.Id,
                d.Name,
                CoursesCount = d.Courses.Count
            })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var department = await _db.Departments
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
            return NotFound();

        return Ok(new
        {
            department.Id,
            department.Name,
            Courses = department.Courses.Select(c => new { c.Id, c.Title, c.Description, c.DepartmentId })
        });
    }

    [HttpPost]
    public async Task<ActionResult<Department>> Create(DepartmentCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        var department = new Department { Name = dto.Name.Trim() };
        _db.Departments.Add(department);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Department with this name already exists.");
        }

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DepartmentUpdateDto dto)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        department.Name = dto.Name.Trim();

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Department with this name already exists.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var department = await _db.Departments.Include(d => d.Courses).FirstOrDefaultAsync(d => d.Id == id);
        if (department is null)
            return NotFound();

        if (department.Courses.Any())
            return BadRequest("Cannot delete department while it still has courses.");

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
