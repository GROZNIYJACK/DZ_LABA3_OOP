namespace LabOopApi.Dtos;

public record EnrollmentCreateDto(int StudentId, int CourseId, decimal? Grade);
public record EnrollmentUpdateDto(int StudentId, int CourseId, decimal? Grade);
