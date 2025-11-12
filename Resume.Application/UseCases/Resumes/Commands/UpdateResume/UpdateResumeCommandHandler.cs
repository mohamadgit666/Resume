using ErrorOr;
using Resume.Application.Contracts.Commands.Update;
using Resume.Application.Mappings;
using Resume.Domain.Contract.Commands.Resume.Update;
using Resume.Domain.Domains.Resume.Repository;
using Resume.Domain.Domains.Resume.Service;
using Resume.Shared.Abstractions.Interfaces.Bus;
using Resume.Shared.Abstractions.Interfaces.Common;

namespace Resume.Application.UseCases.Resumes.Commands.UpdateResume;

public class UpdateResumeCommandHandler : ICommandHandler<UpdateResumeCommand, UpdateResumeCommandResult>
{
    private readonly IResumeRepository _resumeRepository;
    private readonly IGuidProvider _guidProvider;
    private readonly ResumeDomainService _resumeDomainService;

    public UpdateResumeCommandHandler(IResumeRepository resumeRepository,ResumeDomainService resumeDomainService,IGuidProvider guidProvider)
    {
        _resumeRepository = resumeRepository;
        _resumeDomainService = resumeDomainService;
        _guidProvider = guidProvider;
    }

    public async Task<ErrorOr<UpdateResumeCommandResult>> HandleAsync(UpdateResumeCommand command, CancellationToken cancellationToken)
    {
        var existingResume = await _resumeRepository.GetByIdAsync(command.ResumeId, cancellationToken);
        if (existingResume is null)
            return Error.NotFound(code: "Resume.NotFound", description: "Resume not found.");

        if (!string.Equals(existingResume.Email.Value, command.Email, StringComparison.OrdinalIgnoreCase))
        {
            var validateEmail = await _resumeDomainService.ValidateEmailAsync(command.Email, cancellationToken);
            if (validateEmail.IsError)
                return validateEmail.FirstError;
        }

        var updatedResult = ResumeUpdateMapper.ApplyUpdates(existingResume, command, _guidProvider);
        if (updatedResult.IsError)
            return updatedResult.FirstError;

       await  _resumeRepository.UpdateAsync(updatedResult.Value,cancellationToken);

        return new UpdateResumeCommandResult("success", "Resume updated successfully.");
    }
}
