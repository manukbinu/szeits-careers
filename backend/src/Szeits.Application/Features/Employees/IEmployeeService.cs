using Szeits.Application.Features.Employees.DTOs;

namespace Szeits.Application.Features.Employees;

public interface IEmployeeService
{
    Task<EmployeeDto> DirectAddAsync(DirectAddEmployeeRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EmployeeDto> ConvertCandidateToEmployeeAsync(long candidateId, ConvertToEmployeeRequest request, CancellationToken cancellationToken = default);
}
