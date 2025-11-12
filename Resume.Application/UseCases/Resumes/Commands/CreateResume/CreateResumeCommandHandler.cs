using ErrorOr;
using Resume.Application.Contracts.Commands.Create;
using Resume.Application.Mappings;
using Resume.Domain.Contract.Commands.Resume.Create;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Domain.Domains.Resume.Service;
using Resume.Shared.Abstractions.Interfaces.Bus;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Application.UseCases.Resumes.Commands.CreateResume;

public class CreateResumeCommandHandler : ICommandHandler<CreateResumeCommand, CreateResumeCommandResult>
{
    private readonly IResumeRepository _resumeRepository;
    private readonly IGuidProvider _guidProvider;
    private readonly ResumeDomainService _resumeDomainService;

    public CreateResumeCommandHandler(IResumeRepository resumeRepository, ResumeDomainService resumeDomainService, IGuidProvider guidProvider)
    {
        _resumeRepository = resumeRepository;
        _resumeDomainService = resumeDomainService;
        _guidProvider = guidProvider;
    }

    public async Task<ErrorOr<CreateResumeCommandResult>> HandleAsync(CreateResumeCommand command, CancellationToken cancellationToken)
    {
        var resumeResult = ResumeMapper.ToDomain(command, _guidProvider);
        if (resumeResult.IsError)
            return resumeResult.FirstError;

        var validateEmail = await _resumeDomainService.ValidateEmailAsync(command.Email);
        if (validateEmail.IsError)
            return validateEmail.FirstError;

        await _resumeRepository.AddAsync(resumeResult.Value, cancellationToken);

        return new CreateResumeCommandResult("success", "Resume created successfully.");
    }
}
