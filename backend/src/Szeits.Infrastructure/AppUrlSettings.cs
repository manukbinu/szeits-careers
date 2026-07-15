namespace Szeits.Infrastructure;

/// <summary>Base URL of the Angular app, used to build links embedded in emails
/// (verify-email, reset-password, set-password).</summary>
public class AppUrlSettings
{
    public const string SectionName = "AppUrls";

    public string FrontendBaseUrl { get; set; } = "http://localhost:4200";
}
