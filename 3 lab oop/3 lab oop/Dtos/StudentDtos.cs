namespace LabOopApi.Dtos;

public record StudentCreateDto(string FirstName, string LastName, string Email);
public record StudentUpdateDto(string FirstName, string LastName, string Email);
