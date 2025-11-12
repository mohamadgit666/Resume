using ErrorOr;
using Resume.Domain.Contract.Commands.Resume.Create;
using Resume.Domain.Domains.Resume.Entities;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Domain.Entities;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Application.Mappings;

public static class ResumeMapper
{
    public static ErrorOr<Domain.Domains.Resume.Resume> ToDomain(CreateResumeCommand command, IGuidProvider guidProvider)
    {
        var email = Email.Create(command.Email);
        if (email.IsError)
            return email.FirstError;

        Address? address = null;
        if (!string.IsNullOrWhiteSpace(command.City) || !string.IsNullOrWhiteSpace(command.Country))
        {
            var addressResult = Address.Create(command.Street ?? "", command.City ?? "", command.Country ?? "");
            if (addressResult.IsError)
                return addressResult.FirstError;
            address = addressResult.Value;
        }

        var resumeResult = Domain.Domains.Resume.Resume.Create(
            command.FirstName,
            command.LastName,
            email.Value,
            guidProvider,
            command.Phone,
            address,
            command.Summary,
            command.ImageProfile
        );

        if (resumeResult.IsError)
            return resumeResult.FirstError;

        var resume = resumeResult.Value;

        if (command.Skills is not null)
        {
            var skillResults = command.Skills.Select(x => Skill.Create(x.Name, x.Level.ToString(), guidProvider)).ToList();
            if (skillResults.Any(r => r.IsError))
                return skillResults.First(r => r.IsError).FirstError;

            resume.SetSkills(skillResults.Select(r => r.Value));
        }

        if (command.JobExperiences is not null)
        {
            var jobResults = command.JobExperiences.Select(x =>
                JobExperience.Create(x.Title, x.Company, x.StartDate, x.EndDate, guidProvider)).ToList();

            if (jobResults.Any(r => r.IsError))
                return jobResults.First(r => r.IsError).FirstError;

            resume.SetJobExperiences(jobResults.Select(r => r.Value));
        }

        if (command.Experiences is not null)
        {
            var expResults = command.Experiences.Select(x =>
                Experience.Create(x.Title, x.Company, x.StartDate, x.EndDate, x.Description, guidProvider)).ToList();

            if (expResults.Any(r => r.IsError))
                return expResults.First(r => r.IsError).FirstError;

            resume.SetExperiences(expResults.Select(r => r.Value));
        }

        if (command.Educations is not null)
        {
            var eduResults = command.Educations.Select(x =>
                Education.Create(x.School, x.Degree, x.FieldOfStudy, x.StartDate!.Value, x.EndDate, guidProvider)).ToList();

            if (eduResults.Any(r => r.IsError))
                return eduResults.First(r => r.IsError).FirstError;

            resume.SetEducations(eduResults.Select(r => r.Value));
        }

        if (command.Projects is not null)
        {
            var projectResults = command.Projects.Select(x =>
                Project.Create(x.Name, x.Description, x.Link, x.EndDate, x.StartDate, guidProvider)).ToList();

            if (projectResults.Any(r => r.IsError))
                return projectResults.First(r => r.IsError).FirstError;

            resume.SetProjects(projectResults.Select(r => r.Value));
        }

        if (command.Languages is not null)
        {
            var langResults = command.Languages.Select(x =>
                Language.Create(x.Name, x.Proficiency, guidProvider)).ToList();

            if (langResults.Any(r => r.IsError))
                return langResults.First(r => r.IsError).FirstError;

            resume.SetLanguages(langResults.Select(r => r.Value));
        }

         
        if (command.SocialProfiles is not null)
        {
            var socialResults = command.SocialProfiles.Select(x =>
                SocialProfile.Create(x.Platform, x.Url, guidProvider)).ToList();

            if (socialResults.Any(r => r.IsError))
                return socialResults.First(r => r.IsError).FirstError;

            resume.SetSocialProfiles(socialResults.Select(r => r.Value));
        }

        return resume;
    }
}
