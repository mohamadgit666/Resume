using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Resume.Domain.Domains.Resume.ValueObjects;

namespace Resume.Infrastructure.Persistence.Sql.EF.Configurations;

public class ResumeConfiguration : IEntityTypeConfiguration<Resume.Domain.Domains.Resume.Resume>
{
    public void Configure(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        ConfigureResumeTable(builder);
        ConfigureResumeSkills(builder);
        ConfigureResumeJobExperiences(builder);
        ConfigureResumeExperiences(builder);
        ConfigureResumeEducations(builder);
        ConfigureResumeProjects(builder);
        ConfigureResumeLanguages(builder);
        ConfigureResumeSocialProfiles(builder);
    }

    private static void ConfigureResumeTable(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.ToTable("Resumes");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
               .ValueGeneratedNever()
               .HasConversion(id => id.Value, value => ResumeId.Create(value));

        builder.Property(r => r.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(r => r.LastName).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Email)
               .HasConversion(
                    e => e.Value,
                    v => Resume.Domain.Domains.Resume.ValueObjects.Email.Create(v).Value)
               .IsRequired()
               .HasMaxLength(200);

        builder.OwnsOne(r => r.Address, a =>
        {
            a.Property(x => x.City).HasMaxLength(100);
            a.Property(x => x.Country).HasMaxLength(100);
            a.Property(x => x.Street).HasMaxLength(200);
        }).Navigation(r => r.Address).IsRequired(false);


        builder.Property(r => r.Phone).HasMaxLength(20);
        builder.Property(r => r.Summary).HasMaxLength(1000);
        builder.Property(r => r.ImageProfile).HasMaxLength(500);
    }

    private static void ConfigureResumeSkills(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.Skills, s =>
        {
            s.ToTable("ResumeSkills");
            s.HasKey(x => x.Id);
            s.WithOwner().HasForeignKey("ResumeId");

            s.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => SkillId.Create(value));

            s.Property(x => x.Name).IsRequired().HasMaxLength(200);
        });
    }

    private static void ConfigureResumeJobExperiences(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.JobExperiences, j =>
        {
            j.ToTable("ResumeJobExperiences");
            j.HasKey(x => x.Id);
            j.WithOwner().HasForeignKey("ResumeId");

            j.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => JobExperienceId.Create(value));

            j.Property(x => x.Company).IsRequired().HasMaxLength(200);
            j.Property(x => x.StartDate).IsRequired();
            j.Property(x => x.EndDate);
        });
    }

    private static void ConfigureResumeExperiences(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.Experiences, e =>
        {
            e.ToTable("ResumeExperiences");
            e.HasKey(x => x.Id);
            e.WithOwner().HasForeignKey("ResumeId");

            e.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => ExperienceId.Create(value));

            e.Property(x => x.Description).IsRequired().HasMaxLength(1000);
            e.Property(x => x.StartDate).IsRequired();
            e.Property(x => x.EndDate);
        });
    }

    private static void ConfigureResumeEducations(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.Educations, edu =>
        {
            edu.ToTable("ResumeEducations");
            edu.HasKey(x => x.Id);
            edu.WithOwner().HasForeignKey("ResumeId");

            edu.Property(x => x.Id)
               .ValueGeneratedNever()
               .HasConversion(id => id.Value, value => EducationId.Create(value));

            edu.Property(x => x.Degree).IsRequired().HasMaxLength(200);
            edu.Property(x => x.Institution).IsRequired().HasMaxLength(200);
            edu.Property(x => x.StartDate).IsRequired();
            edu.Property(x => x.EndDate);
        });
    }

    private static void ConfigureResumeProjects(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.Projects, p =>
        {
            p.ToTable("ResumeProjects");
            p.HasKey(x => x.Id);
            p.WithOwner().HasForeignKey("ResumeId");

            p.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => ProjectId.Create(value));

            p.Property(x => x.Name).IsRequired().HasMaxLength(200);
            p.Property(x => x.Description).HasMaxLength(1000);
        });
    }

    private static void ConfigureResumeLanguages(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.Languages, l =>
        {
            l.ToTable("ResumeLanguages");
            l.HasKey(x => x.Id);
            l.WithOwner().HasForeignKey("ResumeId");

            l.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => LanguageId.Create(value));

            l.Property(x => x.Name).IsRequired().HasMaxLength(100);
            l.Property(x => x.Level).HasMaxLength(50);
        });
    }

    private static void ConfigureResumeSocialProfiles(EntityTypeBuilder<Resume.Domain.Domains.Resume.Resume> builder)
    {
        builder.OwnsMany(r => r.SocialProfiles, s =>
        {
            s.ToTable("ResumeSocialProfiles");
            s.HasKey(x => x.Id);
            s.WithOwner().HasForeignKey("ResumeId");

            s.Property(x => x.Id)
             .ValueGeneratedNever()
             .HasConversion(id => id.Value, value => SocialProfileId.Create(value));

            s.Property(x => x.Platform).IsRequired().HasMaxLength(100);
            s.Property(x => x.Url).IsRequired().HasMaxLength(500);
        });
    }
}
