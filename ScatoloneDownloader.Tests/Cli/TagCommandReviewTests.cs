using ScatoloneDownloader.Cli.Cube;
using ScatoloneDownloader.Metadata;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Cli;

/// <summary>
/// The tagger's saves when the file is not what the tagger remembers: a script changed the
/// card meanwhile, or the save failed and is tried again.
/// </summary>
public sealed class TagCommandReviewTests : IDisposable
{
    private const string OracleId = "oracle-bolt";

    private readonly string dir = Path.Combine(Path.GetTempPath(), "review-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(dir))
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static Card InTheTagger(int rating, CardEffect effects)
    {
        return TestCards.Make(name: "Lightning Bolt", oracleId: OracleId, rating: rating, effects: effects);
    }

    private void WriteToDisk(int rating, params string[] effects)
    {
        CubeMetadata metadata = new();
        metadata.Cards[OracleId] = new CardMetadataEntry { Name = "Lightning Bolt", Rating = rating, Status = "None", Effects = [.. effects] };
        CubeMetadataStore.Save(dir, metadata);
    }

    private CardMetadataEntry OnDisk() => CubeMetadataStore.Load(dir).Cards[OracleId];

    [Fact]
    public void ApplyReview_SavesWhatTheReviewerSetAndMarksTheCardReviewed()
    {
        WriteToDisk(0, "Burn");
        Card card = InTheTagger(0, CardEffect.Burn);

        Assert.True(TagCommand.ApplyReview(card, dir, 4, CardStatus.Jolly, CardEffect.Burn | CardEffect.Removal));

        Assert.Equal(4, OnDisk().Rating);
        Assert.Equal("Jolly", OnDisk().Status);
        Assert.Equal(CardEffect.Burn | CardEffect.Removal, OnDisk().EffectFlags);
        Assert.NotNull(OnDisk().ReviewedAt);
        Assert.True(card.Reviewed);
    }

    [Fact]
    public void ApplyReview_KeepsARatingChangedOnDisk_WhenTheReviewerOnlyChangedTheTags()
    {
        Card card = InTheTagger(3, CardEffect.Burn);
        WriteToDisk(1, "Burn");

        TagCommand.ApplyReview(card, dir, 3, CardStatus.None, CardEffect.Burn | CardEffect.Removal);

        Assert.Equal(1, OnDisk().Rating);
        Assert.Equal(CardEffect.Burn | CardEffect.Removal, OnDisk().EffectFlags);
        Assert.Equal(1, card.Rating);
        Assert.True(card.Reviewed);
    }

    [Fact]
    public void ApplyReview_TheReviewersRatingWinsOverTheOneChangedOnDisk()
    {
        Card card = InTheTagger(3, CardEffect.Burn);
        WriteToDisk(1, "Burn");

        TagCommand.ApplyReview(card, dir, 5, CardStatus.None, CardEffect.Burn);

        Assert.Equal(5, OnDisk().Rating);
    }

    [Fact]
    public void ApplyReview_TagsChangedOnDiskAndNeverShown_AreKeptAndStillToReview()
    {
        Card card = InTheTagger(3, CardEffect.Burn);
        WriteToDisk(3, "Burn", "Removal");

        TagCommand.ApplyReview(card, dir, 3, CardStatus.None, CardEffect.Burn);

        Assert.Equal(CardEffect.Burn | CardEffect.Removal, OnDisk().EffectFlags);
        Assert.Null(OnDisk().ReviewedAt);
        Assert.Equal(CardEffect.Burn | CardEffect.Removal, card.Effects);
        Assert.False(card.Reviewed);
    }

    [Fact]
    public void ApplyRating_KeepsTheTagsChangedOnDisk()
    {
        Card card = InTheTagger(3, CardEffect.Burn);
        WriteToDisk(3, "Burn", "Removal");

        TagCommand.ApplyRating(card, dir, 4);

        Assert.Equal(CardEffect.Burn | CardEffect.Removal, OnDisk().EffectFlags);
        Assert.Equal(CardEffect.Burn | CardEffect.Removal, card.Effects);
    }

    [Fact]
    public void ApplyReview_ThatFails_LeavesTheCardAsItWas_AndTheRetrySavesIt()
    {
        WriteToDisk(4, "Burn");
        Card card = InTheTagger(4, CardEffect.Burn);

        using (new FileStream(Path.Combine(dir, "fringe.json"), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.ThrowsAny<Exception>(() => TagCommand.ApplyReview(card, dir, 1, CardStatus.None, CardEffect.Burn));
        }

        Assert.Equal(4, card.Rating);
        Assert.False(card.Reviewed);

        TagCommand.ApplyReview(card, dir, 1, CardStatus.None, CardEffect.Burn);

        Assert.Equal(1, OnDisk().Rating);
        Assert.DoesNotContain(OracleId, File.ReadAllText(Path.Combine(dir, "pool.json")));
    }
}
