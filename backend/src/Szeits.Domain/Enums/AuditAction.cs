namespace Szeits.Domain.Enums;

public enum AuditAction
{
    Created,
    Updated,
    Deleted,
    LoginSucceeded,
    LoginFailed,
    PasswordChanged,
    PasswordReset,
    RoleChanged
}
