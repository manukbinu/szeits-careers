using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Candidates;
using Szeits.Application.Features.Candidates.DTOs;
using Szeits.Application.Features.Employees;
using Szeits.Application.Features.Employees.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/candidates")]
[Authorize]
public class CandidatesController(ICandidateService candidateService, IEmployeeService employeeService) : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    [HttpGet("me/profile")]
    [Authorize(Policy = PermissionCodes.ProfileViewOwn)]
    public async Task<ActionResult<CandidateProfileDto>> GetMyProfile(CancellationToken cancellationToken)
    {
        var profile = await candidateService.GetMyProfileAsync(cancellationToken);
        return Ok(profile);
    }

    [HttpPut("me/profile")]
    [Authorize(Policy = PermissionCodes.ProfileEditOwn)]
    public async Task<ActionResult<CandidateProfileDto>> UpdateMyProfile(UpdateCandidateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await candidateService.UpdateMyProfileAsync(request, cancellationToken);
        return Ok(profile);
    }

    [HttpPost("me/resume")]
    [Authorize(Policy = PermissionCodes.ProfileEditOwn)]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<CandidateProfileDto>> UploadMyResume(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var profile = await candidateService.UploadMyResumeAsync(stream, file.FileName, file.ContentType, cancellationToken);
        return Ok(profile);
    }

    [HttpGet("me/resume")]
    [Authorize(Policy = PermissionCodes.ProfileViewOwn)]
    public async Task<IActionResult> GetMyResume(CancellationToken cancellationToken)
    {
        var (content, fileName) = await candidateService.GetMyResumeStreamAsync(cancellationToken);
        return File(content, ResolveContentType(fileName), fileName);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.CandidatesView)]
    public async Task<ActionResult<PagedResult<CandidateListItemDto>>> Search(
        [FromQuery] long? countryId, [FromQuery] long[]? skillIds, [FromQuery] decimal? minYearsExperience, [FromQuery] decimal? maxYearsExperience,
        [FromQuery] string? educationText, [FromQuery] int? maxNoticePeriodDays, [FromQuery] string? locationText, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var filter = new CandidateSearchFilter(countryId, skillIds, minYearsExperience, maxYearsExperience, educationText, maxNoticePeriodDays, locationText, search);
        var result = await candidateService.SearchAsync(filter, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = PermissionCodes.CandidatesView)]
    public async Task<ActionResult<CandidateProfileDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var profile = await candidateService.GetByIdAsync(id, cancellationToken);
        return Ok(profile);
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = PermissionCodes.CandidatesEdit)]
    public async Task<ActionResult<CandidateProfileDto>> Update(long id, UpdateCandidateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await candidateService.UpdateAsync(id, request, cancellationToken);
        return Ok(profile);
    }

    [HttpGet("{id:long}/resume")]
    [Authorize(Policy = PermissionCodes.CandidatesView)]
    public async Task<IActionResult> GetResume(long id, CancellationToken cancellationToken)
    {
        var (content, fileName) = await candidateService.GetResumeStreamAsync(id, cancellationToken);
        return File(content, ResolveContentType(fileName), fileName);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = PermissionCodes.CandidatesDelete)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await candidateService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:long}/convert-to-employee")]
    [Authorize(Policy = PermissionCodes.ApplicationsConvertToEmployee)]
    public async Task<ActionResult<EmployeeDto>> ConvertToEmployee(long id, ConvertToEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.ConvertCandidateToEmployeeAsync(id, request, cancellationToken);
        return Ok(employee);
    }

    private static string ResolveContentType(string fileName) =>
        ContentTypeProvider.TryGetContentType(fileName, out var contentType) ? contentType : "application/octet-stream";
}
