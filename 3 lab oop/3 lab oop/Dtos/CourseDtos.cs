namespace LabOopApi.Dtos;

public record CourseCreateDto(string Title, string? Description, int DepartmentId);
public record CourseUpdateDto(string Title, string? Description, int DepartmentId);
