using ErrorOr;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Domain.Domains.Resume.Errors;

namespace Resume.Domain.Domains.Resume.Service;

public sealed class ResumeDomainService
{
    private readonly IResumeRepository _resumeRepository;

    public ResumeDomainService(IResumeRepository resumeRepository)
    {
        _resumeRepository = resumeRepository;
    }
 
    public async Task<ErrorOr<bool>> ValidateEmailAsync(string? email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            return DomainErrors.Resume.EmailIsEmpty;

        var exists = await _resumeRepository.ExistsByEmailAsync(email, cancellationToken);

        if (exists)
            return DomainErrors.Resume.EmailAlreadyExists;

        return true;
    }
}
