using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Departments;
using Szeits.Application.Features.Departments.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/departments")]
[Authorize(Policy = PermissionCodes.DepartmentsManage)]
public class DepartmentsController(IDepartmentService departmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAll([FromQuery] bool includeInactive, CancellationToken cancellationToken)
    {
        var departments = await departmentService.GetAllAsync(includeInactive, cancellationToken);
        return Ok(departments);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<DepartmentDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var department = await departmentService.GetByIdAsync(id, cancellationToken);
        return Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> Create(CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = await departmentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<DepartmentDto>> Update(long id, UpdateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = await departmentService.UpdateAsync(id, request, cancellationToken);
        return Ok(department);
    }

    [HttpPut("{id:long}/deactivate")]
    public async Task<IActionResult> Deactivate(long id, CancellationToken cancellationToken)
    {
        await departmentService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:long}/reactivate")]
    public async Task<IActionResult> Reactivate(long id, CancellationToken cancellationToken)
    {
        await departmentService.ReactivateAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await departmentService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
