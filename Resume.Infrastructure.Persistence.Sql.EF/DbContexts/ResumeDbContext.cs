
using Microsoft.EntityFrameworkCore;
 

namespace Resume.Infrastructure.Persistence.Sql.EF;

public class ResumeDbContext : DbContext
{
    public ResumeDbContext(DbContextOptions<ResumeDbContext> options) : base(options) { }
     
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ResumeDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }


    public DbSet<Resume.Domain.Domains.Resume.Resume> Resumes { get; set; }
 


}
