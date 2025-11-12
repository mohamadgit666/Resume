namespace Resume.Application.Contracts.DTOs;

public record LanguageDto
(
    string Name,
    string? Proficiency = null // Beginner, Intermediate, Advanced
);
