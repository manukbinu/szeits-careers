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
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.EmployeesView)]
    public async Task<ActionResult<IReadOnlyList<EmployeeListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var employees = await employeeService.GetAllAsync(cancellationToken);
        return Ok(employees);
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = PermissionCodes.EmployeesView)]
    public async Task<ActionResult<EmployeeDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var employee = await employeeService.GetByIdAsync(id, cancellationToken);
        return Ok(employee);
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = PermissionCodes.EmployeesEdit)]
    public async Task<ActionResult<EmployeeDto>> Update(long id, UpdateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.UpdateAsync(id, request, cancellationToken);
        return Ok(employee);
    }

    [HttpPut("{id:long}/terminate")]
    [Authorize(Policy = PermissionCodes.EmployeesTerminate)]
    public async Task<ActionResult<EmployeeDto>> Terminate(long id, TerminateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.TerminateAsync(id, request, cancellationToken);
        return Ok(employee);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = PermissionCodes.EmployeesDelete)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await employeeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
