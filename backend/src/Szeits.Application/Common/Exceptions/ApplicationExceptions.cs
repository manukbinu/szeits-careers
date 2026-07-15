namespace Szeits.Application.Common.Exceptions;

/// <summary>Mapped to 404 by GlobalExceptionHandler.</summary>
public class NotFoundException(string entityName, object key)
    : Exception($"{entityName} with id '{key}' was not found.");

/// <summary>Mapped to 403 by GlobalExceptionHandler — used for ownership-scoping checks in the
/// Service layer (e.g. an Employee updating a task that isn't theirs).</summary>
public class ForbiddenAccessException(string message = "You do not have permission to perform this action.")
    : Exception(message);

/// <summary>Mapped to 409 by GlobalExceptionHandler — e.g. duplicate application to the same vacancy.</summary>
public class ConflictException(string message) : Exception(message);

/// <summary>Mapped to 401 by GlobalExceptionHandler. ErrorCode lets the Angular client
/// distinguish "wrong password" from "email not verified" (show a resend-verification link)
/// from "account deactivated" without parsing the message text.</summary>
public class AuthenticationException(string errorCode, string message) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;

    public static class Codes
    {
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
        public const string EmailNotVerified = "EMAIL_NOT_VERIFIED";
        public const string AccountInactive = "ACCOUNT_INACTIVE";
        public const string InvalidToken = "INVALID_TOKEN";
    }
}
