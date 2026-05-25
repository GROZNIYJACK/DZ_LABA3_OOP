using System.ComponentModel.DataAnnotations;

namespace LabOopApi.Models;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public List<Course> Courses { get; set; } = new();
}
