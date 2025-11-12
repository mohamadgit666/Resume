

namespace Resume.Application.Contracts.DTOs;

public record EducationDto(
    string School,
    string Degree,
    string? FieldOfStudy = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Description = null
);