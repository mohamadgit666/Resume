using ErrorOr;

namespace Resume.Domain.Domains.Resume.Errors;

public static partial class DomainErrors
{
    public static class Resume
    {

        public static Error ResumeIdIsEmpty => Error.Validation(
            code: "ResumeIdIsEmpty.Empty",
            description: "ResumeId cannot be empty.");

        public static Error EmailAlreadyExists => Error.Validation(
          code: "Email.AlreadyExists",
          description: "Email Already Exists.");

        public static Error FirstNameIsEmpty => Error.Validation(
           code: "FirstNameIsEmpty.Empty",
           description: "FirstName  cannot be empty.");

        public static Error LastNameIsEmpty => Error.Validation(
           code: "LastNameIsEmpty.Empty",
           description: "LastName  cannot be empty.");

        public static Error SkillIdIsEmpty => Error.Validation(
            code: "SkillIdIsEmpty.Empty",
            description: "SkillId cannot be empty.");

        public static Error JobExperienceIdIsEmpty => Error.Validation(
            code: "JobExperienceIdIsEmpty.Empty",
            description: "JobExperienceId cannot be empty.");

        public static Error ExperienceIdIsEmpty => Error.Validation(
            code: "ExperienceIdIsEmpty.Empty",
            description: "ExperienceId cannot be empty.");

        public static Error EducationIdIsEmpty => Error.Validation(
            code: "EducationIdIsEmpty.Empty",
            description: "EducationId cannot be empty.");

        public static Error ProjectIdIsEmpty => Error.Validation(
            code: "ProjectIdIsEmpty.Empty",
            description: "ProjectId cannot be empty.");

        public static Error LanguageIdIsEmpty => Error.Validation(
            code: "LanguageIdIsEmpty.Empty",
            description: "LanguageId cannot be empty.");

        public static Error SocialProfileIdIsEmpty => Error.Validation(
            code: "SocialProfileIdIsEmpty.Empty",
            description: "SocialProfileId cannot be empty.");


        public static Error EmailIsEmpty => Error.Validation(
            code: "Email.Empty",
            description: "Email cannot be empty.");

        public static Error EmailInvalidFormat => Error.Validation(
            code: "Email.InvalidFormat",
            description: "Email format is invalid.");


        public static Error AddressStreetIsEmpty => Error.Validation(
            code: "Address.Street.Empty",
            description: "Street cannot be empty.");

        public static Error AddressCityIsEmpty => Error.Validation(
            code: "Address.City.Empty",
            description: "City cannot be empty.");

        public static Error AddressCountryIsEmpty => Error.Validation(
            code: "Address.Country.Empty",
            description: "Country cannot be empty.");
    }
}
