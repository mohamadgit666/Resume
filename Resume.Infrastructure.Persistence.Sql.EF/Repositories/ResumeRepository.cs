using Microsoft.EntityFrameworkCore;
using Resume.Domain.Domains.Resume.Repository;

namespace Resume.Infrastructure.Persistence.Sql.EF;

public class ResumeRepository : IResumeRepository
{
    private readonly ResumeDbContext _dbContext;

    public ResumeRepository(ResumeDbContext context)
    {
        _dbContext = context;
    }

    public async Task AddAsync(Domain.Domains.Resume.Resume resume, CancellationToken cancellationToken)
    {
        await _dbContext.Resumes.AddAsync(resume, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Domain.Domains.Resume.Resume resume, CancellationToken cancellationToken = default)
    {
        _dbContext.Resumes.Remove(resume);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Resumes.AnyAsync(r => r.Email.Value == email, cancellationToken);
    }

    public async Task<IReadOnlyList<Domain.Domains.Resume.Resume>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Resumes.ToListAsync(cancellationToken);
    }

    public async Task<Domain.Domains.Resume.Resume?> GetByIdAsync(Guid resumeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Resumes
            .FirstOrDefaultAsync(r => r.Id == resumeId, cancellationToken);
    }

    public async Task<Domain.Domains.Resume.Resume?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Resumes
            .FirstOrDefaultAsync(r => r.Email.Value == email, cancellationToken);
    }

    public async Task UpdateAsync(Domain.Domains.Resume.Resume resume, CancellationToken cancellationToken)
    {
        _dbContext.Resumes.Update(resume);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
