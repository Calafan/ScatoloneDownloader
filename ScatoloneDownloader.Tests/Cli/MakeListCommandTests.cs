using ScatoloneDownloader.Cli.Cube;
using ScatoloneDownloader.Download;
using ScatoloneDownloader.Metadata;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Cli;

/// <summary>
/// Covers which cards <see cref="MakeListCommand.IsListed"/> lets in and
/// <see cref="MakeListCommand.BuildListText"/>: the flat alphabetical
/// pool body, the per-status sections written as <c>Name -- Status</c>, section
/// ordering, and — critically — that a generated status line splits back to the
/// right name and tag through the SAME logic the download reader uses.
/// </summary>
public sealed class MakeListCommandTests
{
    [Fact]
    public void BuildListText_PlainPoolCards_FlatAlphabetical_NoInlineTag()
    {
        CardMetadataEntry[] entries =
        [
            Entry("Wrath of God", 5),
            Entry("Counterspell", 4),
            Entry("Ancestral Recall", 5),
        ];

        string text = MakeListCommand.BuildListText(entries, "metadata");
        string[] lines = Lines(text);

        Assert.Contains("-- Cube download list: pool (rating 3-5) plus Jolly and Heirloom at any rating, 3 cards", lines);

        int first = Array.FindIndex(lines, l => l.Length > 0 && !l.StartsWith("--"));
        Assert.Equal("Ancestral Recall", lines[first]);
        Assert.Equal("Counterspell", lines[first + 1]);
        Assert.Equal("Wrath of God", lines[first + 2]);

        // No plain card carries an inline " -- " tag.
        Assert.DoesNotContain(" -- ", text);
    }

    [Fact]
    public void BuildListText_StatusCards_GoToOwnSections_TaggedInline_AndNotInFlatBody()
    {
        CardMetadataEntry[] entries =
        [
            Entry("Sol Ring", 5, CardStatus.Banned),
            Entry("Krenko, Mob Boss", 5, CardStatus.Reference),
            Entry("Plain Card", 4),
        ];

        string text = MakeListCommand.BuildListText(entries, "m");

        Assert.Contains("\nPlain Card\n", text);                       // plain, bare
        Assert.Contains("\n-- Banned\nSol Ring -- Banned\n", text);    // own section, tagged
        Assert.Contains("\n-- Reference\nKrenko, Mob Boss -- Reference\n", text);
        Assert.DoesNotContain("-- Jolly", text);                      // empty section skipped

        // The banned card must NOT also appear as a bare "Sol Ring" line.
        Assert.DoesNotContain("\nSol Ring\n", text);
    }

    [Fact]
    public void BuildListText_StatusSections_InFixedOrder_BannedReferenceJollyHeirloom()
    {
        CardMetadataEntry[] entries =
        [
            Entry("H Card", 5, CardStatus.Heirloom),
            Entry("J Card", 5, CardStatus.Jolly),
            Entry("B Card", 5, CardStatus.Banned),
            Entry("R Card", 5, CardStatus.Reference),
        ];

        string text = MakeListCommand.BuildListText(entries, "m");

        int banned = text.IndexOf("-- Banned", StringComparison.Ordinal);
        int reference = text.IndexOf("-- Reference", StringComparison.Ordinal);
        int jolly = text.IndexOf("-- Jolly", StringComparison.Ordinal);
        int heirloom = text.IndexOf("-- Heirloom", StringComparison.Ordinal);

        Assert.True(banned >= 0 && banned < reference && reference < jolly && jolly < heirloom);
    }

    [Theory]
    [InlineData(1, CardStatus.Heirloom, true)]
    [InlineData(0, CardStatus.Heirloom, true)]
    [InlineData(1, CardStatus.Jolly, true)]
    [InlineData(2, CardStatus.None, false)]
    [InlineData(2, CardStatus.Banned, false)]
    [InlineData(2, CardStatus.Reference, false)]
    [InlineData(3, CardStatus.None, true)]
    public void IsListed_PoolRatings_AndJollyOrHeirloomAtAnyRating(int rating, CardStatus status, bool expected)
    {
        Assert.Equal(expected, MakeListCommand.IsListed(Entry("Card", rating, status)));
    }

    [Fact]
    public async Task GeneratedStatusLine_SplitsBackToNameAndTag_LikeTheDownloadReader()
    {
        // Write the generated list to disk and read it back through CardListFile,
        // the reader the download commands use: name before "--", tag after.
        string text = MakeListCommand.BuildListText([Entry("Sol Ring", 5, CardStatus.Banned)], "m");
        string path = Path.Combine(Path.GetTempPath(), "makelist_" + Guid.NewGuid().ToString("N") + ".txt");

        try
        {
            await File.WriteAllTextAsync(path, text);

            CardListEntry entry = Assert.Single(await CardListFile.ReadAsync(path));

            Assert.Equal("Sol Ring", entry.Name);
            Assert.Equal("Banned", entry.Tag);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static CardMetadataEntry Entry(string name, int rating, CardStatus status = CardStatus.None)
    {
        return new CardMetadataEntry { Name = name, Rating = rating, StatusValue = status };
    }

    private static string[] Lines(string text)
    {
        return text.Replace("\r\n", "\n").Split('\n');
    }
}
