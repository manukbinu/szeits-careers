using Szeits.Application.Features.Accounts.DTOs;

namespace Szeits.Application.Features.Accounts;

public interface IAccountService
{
    Task<StaffAccountDto> CreateStaffAccountAsync(CreateStaffAccountRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StaffAccountDto>> GetStaffAccountsAsync(CancellationToken cancellationToken = default);

    Task<StaffAccountDto> GetStaffAccountByIdAsync(long id, CancellationToken cancellationToken = default);

    Task DeactivateStaffAccountAsync(long id, CancellationToken cancellationToken = default);

    Task ReactivateStaffAccountAsync(long id, CancellationToken cancellationToken = default);
}
