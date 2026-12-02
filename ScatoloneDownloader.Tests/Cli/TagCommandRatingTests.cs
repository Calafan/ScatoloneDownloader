using System.Text.Json;

using ScatoloneDownloader.Cli.Cube;
using ScatoloneDownloader.Metadata;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Cli;

/// <summary>
/// The rating-only save behind the tagger's compare view (<c>POST /api/rate</c>):
/// it moves the card between tier files and touches nothing else a review would.
/// </summary>
public sealed class TagCommandRatingTests : IDisposable
{
    private const string OracleId = "oracle-bolt";
    private static readonly DateTimeOffset ReviewedAt = new(2026, 11, 20, 10, 0, 0, TimeSpan.Zero);

    private readonly string dir = Path.Combine(Path.GetTempPath(), "rating-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(dir))
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static Card BoltCard(int rating, bool reviewed)
    {
        return TestCards.Make(
            name: "Lightning Bolt", oracleId: OracleId, rating: rating, status: CardStatus.Banned,
            effects: CardEffect.Removal | CardEffect.Burn, reviewed: reviewed);
    }

    /// <summary>The store holding the card at <paramref name="rating"/>, already written to disk.</summary>
    private CubeMetadata StoredBolt(int rating, DateTimeOffset? reviewedAt)
    {
        CubeMetadata metadata = new();
        metadata.Cards[OracleId] = new CardMetadataEntry
        {
            Name = "Lightning Bolt",
            Rating = rating,
            Status = "Banned",
            Effects = ["Removal", "Burn"],
            ReviewedAt = reviewedAt,
        };
        CubeMetadataStore.Save(dir, metadata);
        return metadata;
    }

    private CardMetadataEntry OnDisk() => CubeMetadataStore.Load(dir).Cards[OracleId];

    private bool TierFileHoldsBolt(string tierFile)
    {
        string path = Path.Combine(dir, tierFile);
        return File.Exists(path) && File.ReadAllText(path).Contains(OracleId);
    }

    [Theory]
    [InlineData(0, 1, "fringe.json", "unrated.json")]
    [InlineData(1, 2, "bench.json", "fringe.json")]
    [InlineData(2, 4, "pool.json", "bench.json")]
    [InlineData(4, 0, "unrated.json", "pool.json")]
    public void ApplyRating_MovesTheEntryToTheTierOfTheNewRating(int before, int after, string newTier, string oldTier)
    {
        CubeMetadata metadata = StoredBolt(before, ReviewedAt);
        Card card = BoltCard(before, reviewed: true);

        bool ok = TagCommand.ApplyRating(card, metadata, dir, after);

        Assert.True(ok);
        Assert.Equal(after, card.Rating);
        Assert.Equal(after, OnDisk().Rating);
        Assert.True(TierFileHoldsBolt(newTier));
        Assert.False(TierFileHoldsBolt(oldTier));
    }

    [Fact]
    public void ApplyRating_LeavesEffectsStatusAndReviewStateAlone()
    {
        CubeMetadata metadata = StoredBolt(3, ReviewedAt);
        Card card = BoltCard(3, reviewed: true);

        TagCommand.ApplyRating(card, metadata, dir, 5);

        CardMetadataEntry stored = OnDisk();
        Assert.Equal(["Removal", "Burn"], stored.Effects);
        Assert.Equal("Banned", stored.Status);
        Assert.Equal(ReviewedAt, stored.ReviewedAt);
        Assert.Equal(CardEffect.Removal | CardEffect.Burn, card.Effects);
        Assert.Equal(CardStatus.Banned, card.Status);
        Assert.True(card.Reviewed);
    }

    [Fact]
    public void ApplyRating_DoesNotMarkAnUnreviewedCardAsReviewed()
    {
        // The compare view rates cards nobody has reviewed: that must not take
        // them out of the "to review" queue.
        CubeMetadata metadata = StoredBolt(0, reviewedAt: null);
        Card card = BoltCard(0, reviewed: false);

        TagCommand.ApplyRating(card, metadata, dir, 4);

        Assert.False(card.Reviewed);
        Assert.Null(OnDisk().ReviewedAt);
        Assert.Equal(4, OnDisk().Rating);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void ApplyRating_RejectsARatingOutsideZeroToFive(int rating)
    {
        CubeMetadata metadata = StoredBolt(2, ReviewedAt);
        Card card = BoltCard(2, reviewed: true);

        bool ok = TagCommand.ApplyRating(card, metadata, dir, rating);

        Assert.False(ok);
        Assert.Equal(2, card.Rating);
        Assert.Equal(2, OnDisk().Rating);
        Assert.False(File.Exists(Path.Combine(dir, ReviewLog.FileName)));
    }

    [Fact]
    public void ApplyRating_RejectsACardWithoutOracleId()
    {
        Card card = TestCards.Make(name: "Nameless", oracleId: "", rating: 1);

        Assert.False(TagCommand.ApplyRating(card, new CubeMetadata(), dir, 3));
        Assert.Equal(1, card.Rating);
    }

    [Fact]
    public void ApplyRating_AppendsARatingLineWithBothRatingsAndTheUnchangedEffects()
    {
        CubeMetadata metadata = StoredBolt(1, ReviewedAt);
        Card card = BoltCard(1, reviewed: true);

        TagCommand.ApplyRating(card, metadata, dir, 3);

        string line = Assert.Single(File.ReadAllLines(Path.Combine(dir, ReviewLog.FileName)));
        ReviewLog.Entry entry = JsonSerializer.Deserialize<ReviewLog.Entry>(line)!;
        Assert.Equal(ReviewLog.RatingKind, entry.Kind);
        Assert.Equal(OracleId, entry.OracleId);
        Assert.Equal(1, entry.RatingBefore);
        Assert.Equal(3, entry.RatingAfter);
        Assert.Equal(["Removal", "Burn"], entry.Before);
        Assert.Equal(["Removal", "Burn"], entry.After);
        Assert.False(entry.Changed);
        Assert.False(entry.FirstReview);
    }

    [Fact]
    public void ReviewLog_OmitsTheRatingFieldsOnARegularReview()
    {
        // Existing lines, and the readers of them, must look exactly as before.
        ReviewLog.Append(dir, new ReviewLog.Entry { OracleId = OracleId, Name = "Lightning Bolt", Before = ["Burn"], After = ["Burn"] });

        string line = File.ReadAllLines(Path.Combine(dir, ReviewLog.FileName))[0];

        Assert.DoesNotContain("kind", line);
        Assert.DoesNotContain("ratingBefore", line);
        Assert.DoesNotContain("ratingAfter", line);
    }
}
