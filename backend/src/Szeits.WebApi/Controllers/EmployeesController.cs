using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Employees;
using Szeits.Application.Features.Employees.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/employees")]
[Authorize]
public class EmployeesController(IEmployeeService employeeService) : ControllerBase
{
    [HttpPost("direct-add")]
    [Authorize(Policy = PermissionCodes.EmployeesCreate)]
    public async Task<ActionResult<EmployeeDto>> DirectAdd(DirectAddEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.DirectAddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), employee);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.EmployeesView)]
    public async Task<ActionResult<IReadOnlyList<EmployeeListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var employees = await employeeService.GetAllAsync(cancellationToken);
        return Ok(employees);
    }
}
