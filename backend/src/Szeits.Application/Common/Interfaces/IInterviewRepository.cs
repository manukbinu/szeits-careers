using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — interview screens need JobApplication/Vacancy/
/// Candidate.User and PrimaryInterviewerEmployee.User eager-loaded.</summary>
public interface IInterviewRepository : IRepository<Interview>
{
    Task<Interview?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<Interview>> GetForApplicationAsync(long jobApplicationId, CancellationToken cancellationToken = default);

    Task<List<Interview>> GetForInterviewerAsync(long employeeId, CancellationToken cancellationToken = default);

    Task<List<Interview>> GetForCandidateAsync(long candidateId, CancellationToken cancellationToken = default);
}
