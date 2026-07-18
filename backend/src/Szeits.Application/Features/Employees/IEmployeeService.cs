using Szeits.Application.Features.Employees.DTOs;

namespace Szeits.Application.Features.Employees;

public interface IEmployeeService
{
    Task<EmployeeDto> DirectAddAsync(DirectAddEmployeeRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EmployeeDto> ConvertCandidateToEmployeeAsync(long candidateId, ConvertToEmployeeRequest request, CancellationToken cancellationToken = default);

    Task<EmployeeDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<EmployeeDto> UpdateAsync(long id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);

    Task<EmployeeDto> TerminateAsync(long id, TerminateEmployeeRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
