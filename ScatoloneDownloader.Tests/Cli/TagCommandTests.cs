using ScatoloneDownloader.Cli.Cube;
using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Cli;

/// <summary>
/// Covers the tagger command's pure helpers: the page moved to an embedded
/// resource (#21), whose <c>__EFFECT_KEYS__</c> placeholder is substituted, and
/// the hotkey string, which covers every <see cref="CardEffect"/> so a newly added
/// effect can never silently lose its keyboard shortcut; plus the folder a card
/// is tagged under (<c>RelativeFolder</c>), the listener prefixes
/// (<c>BuildPrefixes</c>) and the reading turns of a double-faced card.
/// </summary>
public sealed class TagCommandTests
{
    [Fact]
    public void EffectHotkeys_HasAKeyForEveryEffect()
    {
        int effectCount = EffectResolver.ToNames((CardEffect)~0).Count;

        Assert.True(
            TagCommand.EffectHotkeys.Length >= effectCount,
            $"EffectHotkeys must have at least {effectCount} keys (one per CardEffect); has {TagCommand.EffectHotkeys.Length}.");
    }

    [Fact]
    public void EffectHotkeys_AvoidReservedKeys()
    {
        // Reserved: 0-5 (rating), c (confirm), "/" (card list).
        // Deliberately SHORT: every filter is mouse-only, which is what freed "f"
        // and the punctuation for the effects. "-", "8" and "9" ARE effect keys.
        const string reserved = "012345c/";
        foreach (char key in TagCommand.EffectHotkeys)
        {
            Assert.DoesNotContain(key, reserved);
        }
    }

    [Fact]
    public void EffectHotkeys_AreAllDifferent()
    {
        Assert.Equal(TagCommand.EffectHotkeys.Length, TagCommand.EffectHotkeys.Distinct().Count());
    }

    [Fact]
    public void GetPageHtml_LoadsEmbeddedResource_AndSubstitutesHotkeys()
    {
        string html = TagCommand.GetPageHtml();

        Assert.Contains("<!doctype html>", html);
        Assert.DoesNotContain("__EFFECT_KEYS__", html);                 // placeholder replaced
        Assert.Contains($"\"{TagCommand.EffectHotkeys}\".split", html); // keys injected
    }

    [Theory]
    // The library is laid out as <year>\<set>\<card>.png, which is what the
    // page's two folder pickers split on.
    [InlineData(@"C:\Master", @"C:\Master\2000\Invasion\Rogue Kavu.png", "2000/Invasion")]
    [InlineData(@"C:\Master\", @"C:\Master\1993\Limited Edition Alpha\Fastbond.png", "1993/Limited Edition Alpha")]
    // A file sitting straight in the root has no folder to filter by.
    [InlineData(@"C:\Master", @"C:\Master\Loose.png", "")]
    // Deeper or shallower layouts still yield whatever levels exist, so a
    // library organised differently keeps working.
    [InlineData(@"C:\Master", @"C:\Master\2020\Zendikar Rising\Promos\Card.png", "2020/Zendikar Rising/Promos")]
    [InlineData(@"C:\Master", @"C:\Master\Unsorted\Card.png", "Unsorted")]
    public void RelativeFolder_ReturnsForwardSlashedPathBelowTheMaster(string master, string file, string expected)
    {
        Assert.Equal(expected, TagCommand.RelativeFolder(master, file));
    }

    [Fact]
    public void RelativeFolder_IsEmpty_WhenTheMasterIsUnknown()
    {
        // The DTO is built before the master directory is known only if something
        // went wrong; return "" rather than a path relative to nothing.
        Assert.Equal(string.Empty, TagCommand.RelativeFolder(string.Empty, @"C:\Master\2000\Invasion\Card.png"));
    }

    [Fact]
    public void BuildPrefixes_WithNoExtraHosts_IsLocalhostOnly()
    {
        Assert.Equal(["http://localhost:8765/"], TagCommand.BuildPrefixes(8765, null));
        Assert.Equal(["http://localhost:8765/"], TagCommand.BuildPrefixes(8765, []));
    }

    [Fact]
    public void BuildPrefixes_KeepsLocalhostFirst_SoTheLocalTaggerSurvivesABadHost()
    {
        // localhost is the only prefix Windows registers without a reservation.
        string[] prefixes = TagCommand.BuildPrefixes(8765, ["cala.tail6de9de.ts.net"]);

        Assert.Equal("http://localhost:8765/", prefixes[0]);
        Assert.Equal("http://cala.tail6de9de.ts.net:8765/", prefixes[1]);
    }

    [Fact]
    public void BuildPrefixes_UsesTheListenerPort_NotTheProxysPort()
    {
        // `tailscale serve --http=8080 http://localhost:8765` forwards to 8765 while
        // preserving "Host: cala...:8080". http.sys ignores that port and matches on
        // the name plus the port the connection arrived on, so 8765 is what belongs
        // in the prefix — publishing on another tailnet port needs nothing here.
        Assert.Equal(
            ["http://localhost:8765/", "http://cala.tail6de9de.ts.net:8765/"],
            TagCommand.BuildPrefixes(8765, ["cala.tail6de9de.ts.net"]));
    }

    [Theory]
    [InlineData("cala")]
    [InlineData("CALA")]
    [InlineData("  cala  ")] // shells and copy-paste leave whitespace
    public void BuildPrefixes_DoesNotRepeatAHost(string second)
    {
        // HttpListener throws on a duplicate prefix, so a repeated (or differently
        // cased, or padded) --host must collapse rather than crash the tagger.
        Assert.Equal(
            ["http://localhost:8765/", "http://cala:8765/"],
            TagCommand.BuildPrefixes(8765, ["cala", second]));
    }

    [Theory]
    [InlineData("localhost")]
    [InlineData("LocalHost")]
    public void BuildPrefixes_IgnoresLocalhostAsAnExtraHost(string host)
    {
        Assert.Equal(["http://localhost:8765/"], TagCommand.BuildPrefixes(8765, [host]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BuildPrefixes_SkipsBlankHosts(string host)
    {
        Assert.Equal(["http://localhost:8765/"], TagCommand.BuildPrefixes(8765, [host]));
    }

    [Theory]
    // Each of these parses into a prefix that never matches anything, which would
    // start the tagger clean and still answer the phone 400 — so fail at startup.
    [InlineData("http://cala.tail6de9de.ts.net")] // scheme
    [InlineData("cala.tail6de9de.ts.net:8080")]   // port
    [InlineData("cala.tail6de9de.ts.net/tagger")] // path
    [InlineData("cala tail6de9de")]               // unquoted, split by the shell
    [InlineData(@"CALA\Cala")]                    // a user, not a host
    public void BuildPrefixes_RejectsAnythingThatIsNotABareHostname(string host)
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => TagCommand.BuildPrefixes(8765, [host]));

        Assert.Contains("bare hostname", ex.Message);
    }

    [Theory]
    [InlineData("gzip, deflate, br, zstd", true)] // what Chrome sends
    [InlineData("GZIP", true)]
    [InlineData("identity", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void AcceptsGzip_OnlyWhenTheClientListsIt(string? acceptEncoding, bool expected)
    {
        Assert.Equal(expected, TagCommand.AcceptsGzip(acceptEncoding));
    }

    [Fact]
    public void ReadingTurns_StandsADoubleUp_WithAQuarterTurnClockwise()
    {
        // The composer stacks both faces turned 90° anticlockwise.
        Card card = Card.CreateCard(MakeJson("Creature — Human Wizard // Creature — Human Insect", faces: true));

        Assert.Equal([90, 0], TagCommand.ReadingTurns(card));
    }

    [Fact]
    public void ReadingTurns_OpensASiegeAsStored_AndTurnsTheOtherWay()
    {
        // The composer flips a Siege master 180°: the battle face already reads
        // straight, and the creature on the back needs the turn the other way.
        Card card = Card.CreateCard(MakeJson("Battle — Siege // Creature — Elemental", faces: true));

        Assert.Equal([0, 270], TagCommand.ReadingTurns(card));
    }

    [Fact]
    public void ReadingTurns_TurnsASplitCard_ButNotAnAftermath()
    {
        Card split = Card.CreateCard(MakeJson("Instant // Instant", layout: "split"));
        Card aftermath = Card.CreateCard(MakeJson("Sorcery // Sorcery", layout: "split", keywords: ["Aftermath"]));

        Assert.Equal([90, 0], TagCommand.ReadingTurns(split));
        Assert.Equal([0], TagCommand.ReadingTurns(aftermath));
    }

    [Fact]
    public void ReadingTurns_LeavesAnOrdinaryCardAlone()
    {
        Card card = Card.CreateCard(MakeJson("Instant"));

        Assert.Equal([0], TagCommand.ReadingTurns(card));
    }

    private static JsonCard MakeJson(string typeLine, string layout = "normal", bool faces = false, List<string>? keywords = null)
    {
        JsonImageUris png = new() { Png = "https://test/card.png" };

        // A double carries its art on the faces and none at the top level,
        // which is what makes CreateCard build a DoubleFaceCard.
        return TestCards.Json(
            typeLine: typeLine, keywords: keywords, set: "TST", setName: "Test Set", releasedAt: "2011-09-30",
            layout: faces ? "transform" : layout,
            png: faces ? null : "https://test/card.png",
            faces: faces
                ? [new JsonCardFace { Name = "Front", ImageUris = png }, new JsonCardFace { Name = "Back", ImageUris = png }]
                : null);
    }
}
