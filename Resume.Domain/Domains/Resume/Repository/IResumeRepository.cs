 

namespace Resume.Domain.Domains.Resume.Repository;

public interface IResumeRepository
{
    
    Task AddAsync(Resume resume, CancellationToken cancellationToken);
    Task UpdateAsync(Resume resume, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Resume?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Resume?> GetByIdAsync(Guid resumeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Resume>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(Resume resume, CancellationToken cancellationToken = default);

}
