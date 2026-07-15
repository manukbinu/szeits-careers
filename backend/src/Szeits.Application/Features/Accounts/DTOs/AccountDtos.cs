namespace Szeits.Application.Features.Accounts.DTOs;

/// <summary>Role must be HR or Admin — SuperAdmin accounts are never created through the UI.</summary>
public record CreateStaffAccountRequest(string Email, string FirstName, string LastName, string Role);

public record StaffAccountDto(
    long Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    bool IsActive,
    bool IsEmailVerified,
    DateTime CreatedAt);
