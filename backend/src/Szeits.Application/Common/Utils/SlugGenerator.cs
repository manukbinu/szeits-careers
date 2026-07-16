using System.Text.RegularExpressions;

namespace Szeits.Application.Common.Utils;

/// <summary>Pure slugify logic. Uniqueness (numeric-suffix retry against the DB) is the caller's
/// responsibility — VacancyService is the only consumer today.</summary>
public static partial class SlugGenerator
{
    public static string Slugify(string input)
    {
        var lowered = input.Trim().ToLowerInvariant();
        var withDashes = NonAlphaNumericPattern().Replace(lowered, "-");
        var collapsed = MultipleDashesPattern().Replace(withDashes, "-");
        return collapsed.Trim('-');
    }

    [GeneratedRegex(@"[^a-z0-9]+")]
    private static partial Regex NonAlphaNumericPattern();

    [GeneratedRegex(@"-{2,}")]
    private static partial Regex MultipleDashesPattern();
}
