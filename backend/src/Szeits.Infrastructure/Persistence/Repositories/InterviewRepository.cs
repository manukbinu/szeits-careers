using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class InterviewRepository(SzeitsDbContext context) : Repository<Interview>(context), IInterviewRepository
{
    public Task<Interview?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public Task<List<Interview>> GetForApplicationAsync(long jobApplicationId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(i => i.JobApplicationId == jobApplicationId).OrderBy(i => i.Round).ToListAsync(cancellationToken);

    public Task<List<Interview>> GetForInterviewerAsync(long employeeId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(i => i.PrimaryInterviewerEmployeeId == employeeId).OrderByDescending(i => i.ScheduledAtUtc).ToListAsync(cancellationToken);

    public Task<List<Interview>> GetForCandidateAsync(long candidateId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(i => i.JobApplication.CandidateId == candidateId).OrderByDescending(i => i.ScheduledAtUtc).ToListAsync(cancellationToken);

    private IQueryable<Interview> WithDetailsQuery() =>
        Set
            .Include(i => i.JobApplication).ThenInclude(a => a.Vacancy)
            .Include(i => i.JobApplication).ThenInclude(a => a.Candidate).ThenInclude(c => c.User)
            .Include(i => i.PrimaryInterviewerEmployee).ThenInclude(e => e.User);
}
