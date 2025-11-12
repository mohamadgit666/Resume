 

namespace Resume.Application.Contracts.DTOs;

public record ResumeDto
(
    string FirstName,
    string LastName,
    string Email,
    string? Phone = null,
    string? Street = null,
    string? City = null,
    string? Country = null,
    string? Summary = null,
    string? ImageProfile = null,
    IEnumerable<SkillDto>? Skills = null,
    IEnumerable<JobExperienceDto>? JobExperiences = null,
    IEnumerable<ExperienceDto>? Experiences = null,
    IEnumerable<EducationDto>? Educations = null,
    IEnumerable<ProjectDto>? Projects = null,
    IEnumerable<LanguageDto>? Languages = null,
    IEnumerable<SocialProfileDto>? SocialProfiles = null
);

