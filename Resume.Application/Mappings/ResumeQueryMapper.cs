using Resume.Application.Contracts.DTOs;
 

namespace Resume.Application.Mappings;

public static class ResumeQueryMapper
{
    public static ResumeDto ToDto(Domain.Domains.Resume.Resume resume)
    {
        return new ResumeDto(
            FirstName: resume.FirstName,
            LastName: resume.LastName,
            Email: resume.Email.Value,
            Phone: resume.Phone,
            Street: resume.Address?.Street,
            City: resume.Address?.City,
            Country: resume.Address?.Country,
            Summary: resume.Summary,
            ImageProfile: resume.ImageProfile,
            Skills: resume.Skills.Select(s => new SkillDto(s.Name, Convert.ToInt32(s.Level))).ToList(),
            JobExperiences: resume.JobExperiences.Select(j =>
                new JobExperienceDto(j.Title, j.Company, j.StartDate, j.EndDate)).ToList(),
            Experiences: resume.Experiences.Select(e =>
                new ExperienceDto(e.Title, e.Company, e.StartDate, e.EndDate, e.Description)).ToList(),
            Educations: resume.Educations.Select(ed =>
                new EducationDto(ed.School, ed.Degree, ed.Institution, ed.StartDate, ed.EndDate)).ToList(),
            Projects: resume.Projects.Select(p =>
                new ProjectDto(p.Name, p.Description, p.Url, p.StartDate, p.EndDate)).ToList(),
            Languages: resume.Languages.Select(l =>
                new LanguageDto(l.Name, l.Level)).ToList(),
            SocialProfiles: resume.SocialProfiles.Select(sp =>
                new SocialProfileDto(sp.Platform, sp.Url)).ToList()
        );
    }
}
