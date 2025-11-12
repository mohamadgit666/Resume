namespace Resume.Application.Contracts.DTOs;

public record ProjectDto
(
    string Name,
    string? Description = null,
    string? Link = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null
);
