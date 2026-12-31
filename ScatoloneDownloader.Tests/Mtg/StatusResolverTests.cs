using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

/// <summary>
/// Coverage for <see cref="StatusResolver"/>: single-valued (not flags) string
/// &lt;-&gt; <see cref="CardStatus"/> conversion and unknown-safe parsing.
/// </summary>
public sealed class StatusResolverTests
{
    [Theory]
    [InlineData("Banned", CardStatus.Banned)]
    [InlineData("banned", CardStatus.Banned)]
    [InlineData("REFERENCE", CardStatus.Reference)]
    [InlineData("Jolly", CardStatus.Jolly)]
    [InlineData("heirloom", CardStatus.Heirloom)]
    [InlineData("None", CardStatus.None)]
    public void Parse_RecognizedNames_CaseInsensitive(string raw, CardStatus expected)
    {
        Assert.Equal(expected, StatusResolver.Parse(raw));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Unknown")]
    [InlineData("Red")] // colour names are not status names
    public void Parse_BlankOrUnknown_ReturnsNone(string? raw)
    {
        Assert.Equal(CardStatus.None, StatusResolver.Parse(raw));
    }

    [Fact]
    public void ToName_None_ReturnsNull_SoJsonOmitsTheProperty()
    {
        Assert.Null(StatusResolver.ToName(CardStatus.None));
    }

    [Theory]
    [InlineData(CardStatus.Banned, "Banned")]
    [InlineData(CardStatus.Reference, "Reference")]
    [InlineData(CardStatus.Jolly, "Jolly")]
    [InlineData(CardStatus.Heirloom, "Heirloom")]
    public void ToName_NonNone_ReturnsCanonicalMemberName(CardStatus status, string expected)
    {
        Assert.Equal(expected, StatusResolver.ToName(status));
    }

    [Theory]
    [InlineData(CardStatus.Banned)]
    [InlineData(CardStatus.Reference)]
    [InlineData(CardStatus.Jolly)]
    [InlineData(CardStatus.Heirloom)]
    public void ParseToName_RoundTrips(CardStatus status)
    {
        string? name = StatusResolver.ToName(status);
        Assert.Equal(status, StatusResolver.Parse(name));
    }
}
