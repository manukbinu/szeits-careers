using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Accounts;
using Szeits.Application.Features.Accounts.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

/// <summary>Super Admin's staff (HR/Admin) account management — every action here is gated on
/// accounts.createStaff, the one permission SuperAdmin alone holds (see RolePermissionMatrix).</summary>
[ApiController]
[Route("api/v1/admin/accounts")]
[Authorize(Policy = PermissionCodes.AccountsCreateStaff)]
public class AccountsController(IAccountService accountService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<StaffAccountDto>> Create(CreateStaffAccountRequest request, CancellationToken cancellationToken)
    {
        var account = await accountService.CreateStaffAccountAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StaffAccountDto>>> GetAll(CancellationToken cancellationToken)
    {
        var accounts = await accountService.GetStaffAccountsAsync(cancellationToken);
        return Ok(accounts);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<StaffAccountDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var account = await accountService.GetStaffAccountByIdAsync(id, cancellationToken);
        return Ok(account);
    }

    [HttpPut("{id:long}/deactivate")]
    public async Task<IActionResult> Deactivate(long id, CancellationToken cancellationToken)
    {
        await accountService.DeactivateStaffAccountAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:long}/reactivate")]
    public async Task<IActionResult> Reactivate(long id, CancellationToken cancellationToken)
    {
        await accountService.ReactivateStaffAccountAsync(id, cancellationToken);
        return NoContent();
    }
}
