namespace Szeits.Application.Features.Auth.DTOs;

/// <summary>Minimal technical registration to prove the auth pipe works end-to-end. Phase 2
/// replaces/extends the Candidate-facing registration UI with the spec's real "resume-first"
/// flow (CV upload as the mandatory first step, AI parse, review/edit) built on top of this.</summary>
public record RegisterRequest(string Email, string Password, string FirstName, string LastName);

public record LoginRequest(string Email, string Password);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(string Email, string Token, string NewPassword);

public record VerifyEmailRequest(string Email, string Token);

public record ResendVerificationEmailRequest(string Email);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record UpdateProfileRequest(string FirstName, string LastName);
