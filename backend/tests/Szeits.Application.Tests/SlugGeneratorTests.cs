using FluentAssertions;
using Szeits.Application.Common.Utils;

namespace Szeits.Application.Tests;

public class SlugGeneratorTests
{
    [Theory]
    [InlineData("Senior Backend Engineer", "senior-backend-engineer")]
    [InlineData("  Leading/Trailing  Spaces  ", "leading-trailing-spaces")]
    [InlineData("C# .NET Developer!!", "c-net-developer")]
    [InlineData("UPPER CASE", "upper-case")]
    [InlineData("Already-Hyphenated", "already-hyphenated")]
    public void Slugify_ProducesExpectedSlug(string input, string expected)
    {
        SlugGenerator.Slugify(input).Should().Be(expected);
    }

    [Fact]
    public void Slugify_CollapsesMultipleSeparatorsIntoOne()
    {
        SlugGenerator.Slugify("A   B---C").Should().Be("a-b-c");
    }

    [Fact]
    public void Slugify_NeverProducesLeadingOrTrailingHyphen()
    {
        SlugGenerator.Slugify("!!! Wrapped in punctuation !!!").Should().NotStartWith("-").And.NotEndWith("-");
    }
}
