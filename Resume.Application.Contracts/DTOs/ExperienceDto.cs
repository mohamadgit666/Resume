namespace Resume.Application.Contracts.DTOs;

public record ExperienceDto
(
    string Title,
    string Company,
    DateTime StartDate,
    DateTime? EndDate = null,
    string? Description = null
);
