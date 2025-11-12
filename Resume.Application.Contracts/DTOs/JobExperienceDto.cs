 

namespace Resume.Application.Contracts.DTOs;

public record JobExperienceDto(
    string Title,
    string Company,
    DateTime StartDate,
    DateTime? EndDate = null,
    string? Description = null
);