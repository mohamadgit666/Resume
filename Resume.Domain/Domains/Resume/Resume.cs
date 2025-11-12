using ErrorOr;
using Resume.Domain.Common.AggregateRoot;
using Resume.Domain.Domains.Resume.Errors;
using Resume.Domain.Domains.Resume.ValueObjects;
using Resume.Domain.Domains.Resume.Entities;
using Resume.Domain.Entities;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Domain.Domains.Resume;

public sealed class Resume : AggregateRoot<ResumeId>
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public string? Phone { get; private set; }
    public Address? Address { get; private set; }
    public string? Summary { get; private set; }
    public string? ImageProfile { get; private set; }

    private readonly List<Skill> _skills = new();
    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();

    private readonly List<JobExperience> _jobExperiences = new();
    public IReadOnlyCollection<JobExperience> JobExperiences => _jobExperiences.AsReadOnly();

    private readonly List<Experience> _experiences = new();
    public IReadOnlyCollection<Experience> Experiences => _experiences.AsReadOnly();

    private readonly List<Education> _educations = new();
    public IReadOnlyCollection<Education> Educations => _educations.AsReadOnly();

    private readonly List<Project> _projects = new();
    public IReadOnlyCollection<Project> Projects => _projects.AsReadOnly();

    private readonly List<Language> _languages = new();
    public IReadOnlyCollection<Language> Languages => _languages.AsReadOnly();

    private readonly List<SocialProfile> _socialProfiles = new();
    public IReadOnlyCollection<SocialProfile> SocialProfiles => _socialProfiles.AsReadOnly();


    private Resume() : base(default!) { }

    private Resume(
        ResumeId id,
        string firstName,
        string lastName,
        Email email,
        string? phone,
        Address? address,
        string? summary,
        string? imageProfile) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        Summary = summary;
        ImageProfile = imageProfile;
    }


    public static ErrorOr<Resume> Create(
        string firstName,
        string lastName,
        Email email,
        IGuidProvider guidProvider,
        string? phone = null,
        Address? address = null,
        string? summary = null,
        string? imageProfile = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return DomainErrors.Resume.FirstNameIsEmpty;

        if (string.IsNullOrWhiteSpace(lastName))
            return DomainErrors.Resume.LastNameIsEmpty;

        if (email is null)
            return DomainErrors.Resume.EmailIsEmpty;

        var resumeId = ResumeId.Create(guidProvider.NewGuid());
        var resume = new Resume(resumeId, firstName.Trim(), lastName.Trim(), email, phone, address, summary, imageProfile);

        return resume;
    }

    public void SetSkills(IEnumerable<Skill> skills)
    {
        _skills.Clear();
        _skills.AddRange(skills);
    }

    public void SetJobExperiences(IEnumerable<JobExperience> jobs)
    {
        _jobExperiences.Clear();
        _jobExperiences.AddRange(jobs);
    }

    public void SetExperiences(IEnumerable<Experience> experiences)
    {
        _experiences.Clear();
        _experiences.AddRange(experiences);
    }

    public void SetEducations(IEnumerable<Education> educations)
    {
        _educations.Clear();
        _educations.AddRange(educations);
    }

    public void SetProjects(IEnumerable<Project> projects)
    {
        _projects.Clear();
        _projects.AddRange(projects);
    }

    public void SetLanguages(IEnumerable<Language> languages)
    {
        _languages.Clear();
        _languages.AddRange(languages);
    }

    public void SetSocialProfiles(IEnumerable<SocialProfile> profiles)
    {
        _socialProfiles.Clear();
        _socialProfiles.AddRange(profiles);
    }

    public void UpdateContactInfo(string firstName, string lastName, Email email, string? phone, Address? address, string? summary, string? imageProfile = null)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        Summary = summary;
        ImageProfile = imageProfile;
    }
}
