
using ErrorOr;


namespace Resume.Application.Errors.Resume;


public static partial class ApplicationErrors
{
    public static class Resume
    {
        public static Error ResumeNotFound => Error.NotFound(
            code: "Resume.NotFound",
            description: "Resume not found.");
         

    }
}


