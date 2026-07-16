using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.RolesPermissions;
using Szeits.Application.Features.RolesPermissions.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/roles-permissions")]
[Authorize(Policy = PermissionCodes.PermissionsManage)]
public class RolesPermissionsController(IRolesPermissionsService rolesPermissionsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RolesPermissionsMatrixDto>> Get(CancellationToken cancellationToken)
    {
        var matrix = await rolesPermissionsService.GetMatrixAsync(cancellationToken);
        return Ok(matrix);
    }
}
