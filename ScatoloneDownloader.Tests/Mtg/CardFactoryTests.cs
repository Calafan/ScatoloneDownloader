using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

/// <summary>
/// Coverage for the <see cref="ScatoloneDownloader.Mtg.Card"/> factory (<see cref="ScatoloneDownloader.Mtg.Card.CreateCard"/>),
/// the derived <see cref="SingleFaceCard"/> / <see cref="DoubleFaceCard"/>
/// constructors, and the <see cref="ScatoloneDownloader.Mtg.Card.IsBasicLand"/> derived fact. These
/// are the type-discrimination rules referenced across the filter,
/// downloader, and imaging paths.
/// </summary>
public sealed class CardFactoryTests
{
    [Fact]
    public void CreateCard_WithImageUris_ReturnsSingleFaceCard_AndCopiesPngUri()
    {
        JsonCard json = MakeCard(imageUris: MakePngUri("https://test/bolt.png"));

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        SingleFaceCard single = Assert.IsType<SingleFaceCard>(card);
        Assert.Equal("https://test/bolt.png", single.ImageUri);
        Assert.Equal("Lightning Bolt", single.Name);
        Assert.Equal("en", single.Language);
        Assert.Equal(new DateTime(1993, 8, 5), single.ReleasedAt);
        Assert.Equal("Instant", single.TypeLine);
        Assert.Equal("LEA", single.Set);
        Assert.False(single.IsBasicLand);
    }

    [Fact]
    public void CreateCard_WithoutImageUris_ReturnsDoubleFaceCard_AndReadsFacesFromCardFaces()
    {
        JsonCard json = MakeCard(imageUris: null);
        json.CardFaces =
        [
            new JsonCardFace
            {
                Name = "Delver of Secrets",
                ImageUris = MakePngUri("https://test/front.png"),
            },
            new JsonCardFace
            {
                Name = "Insectile Aberration",
                ImageUris = MakePngUri("https://test/rear.png"),
            },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        DoubleFaceCard doubleFace = Assert.IsType<DoubleFaceCard>(card);
        Assert.Equal("https://test/front.png", doubleFace.FrontImageUri);
        Assert.Equal("https://test/rear.png", doubleFace.RearImageUri);
    }

    [Fact]
    public void CreateCard_DoubleFaceFaceWithoutImageUris_LeavesImageUriNull()
    {
        // Some Scryfall double-face entries omit image_uris on one face (e.g.
        // adventure, split with art only on one side). The ctor guards with null
        // checks so absence must not throw.
        JsonCard json = MakeCard(imageUris: null);
        json.CardFaces =
        [
            new JsonCardFace { Name = "Front", ImageUris = MakePngUri("https://test/front.png") },
            new JsonCardFace { Name = "Rear", ImageUris = null! },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        DoubleFaceCard doubleFace = Assert.IsType<DoubleFaceCard>(card);
        Assert.Equal("https://test/front.png", doubleFace.FrontImageUri);
        Assert.Null(doubleFace.RearImageUri);
    }

    [Theory]
    [InlineData("Basic Land — Plains", true)]
    [InlineData("Basic Land — Island", true)]
    [InlineData("Basic Snow Land — Forest", true)]
    [InlineData("Land — Plains", false)]
    [InlineData("Creature — Goblin", false)]
    [InlineData("Basic // Creature", false)]
    [InlineData("Basic Creature", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsBasicLand_DetectsBasicLandTypeLine(string? typeLine, bool expected)
    {
        JsonCard json = MakeCard(typeLine: typeLine ?? string.Empty, imageUris: MakePngUri("https://test/x.png"));

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal(expected, card.IsBasicLand);
    }

    [Fact]
    public void CreateCard_PreservesAllBaseFields_FromJsonCard()
    {
        JsonCard json = TestCards.Json(
            "Wrath of God", "Sorcery", cmc: 2.5, set: "2ED", setName: "Unlimited Edition", setType: "core",
            releasedAt: "1993-08-05", borderColor: "white", reprint: true, variation: true, textless: true,
            games: ["paper", "mtgo"], frameEffects: ["extendedart"], png: "https://test/wog.png");

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("Wrath of God", card.Name);
        Assert.Equal("en", card.Language);
        Assert.Equal("normal", card.Layout);
        Assert.Equal(new DateTime(1993, 8, 5), card.ReleasedAt);
        Assert.Equal("Sorcery", card.TypeLine);
        Assert.Equal(["paper", "mtgo"], card.Games);
        Assert.Equal(["extendedart"], card.FrameEffects);
        Assert.True(card.Reprint);
        Assert.True(card.Variation);
        Assert.True(card.Textless);
        Assert.Equal("2ED", card.Set);
        Assert.Equal("Unlimited Edition", card.SetName);
        Assert.Equal("core", card.SetType);
        Assert.Equal("white", card.BorderColor);
        Assert.Equal(2.5, card.Cmc);
    }

    [Fact]
    public void CreateCard_MapsOracleTextAndKeywords_FromTopLevel()
    {
        JsonCard json = MakeCard(imageUris: MakePngUri("https://test/x.png"));
        json.OracleText = "Deal 3 damage to any target.";
        json.Keywords = ["Flash"];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("Deal 3 damage to any target.", card.OracleText);
        Assert.Equal(["Flash"], card.Keywords);
    }

    [Fact]
    public void CreateCard_DoubleFace_AggregatesFaceOracleText_WhenTopLevelEmpty()
    {
        // DFC entries carry rules text on the faces, not the top level.
        JsonCard json = MakeCard(imageUris: null);
        json.OracleText = null;
        json.CardFaces =
        [
            new JsonCardFace { Name = "Front", OracleText = "Front text.", ImageUris = MakePngUri("https://test/f.png") },
            new JsonCardFace { Name = "Rear", OracleText = "Rear text.", ImageUris = MakePngUri("https://test/r.png") },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("Front text.\nRear text.", card.OracleText);
    }

    [Fact]
    public void CreateCard_Reversible_JoinsFaceTypeLines_WhenTopLevelMissing()
    {
        // Reversible cards (the Jurassic World double basics) carry type_line only on the faces.
        JsonCard json = MakeCard(imageUris: null);
        json.TypeLine = null;
        json.CardFaces =
        [
            new JsonCardFace { Name = "Forest", TypeLine = "Basic Land — Forest", ImageUris = MakePngUri("https://test/f.png") },
            new JsonCardFace { Name = "Forest", TypeLine = "Basic Land — Forest", ImageUris = MakePngUri("https://test/r.png") },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("Basic Land — Forest // Basic Land — Forest", card.TypeLine);
        Assert.True(card.IsBasicLand);
    }

    [Fact]
    public void SeparateCards_ReversibleBasicLand_IsOneSingleFacedLandPerSide()
    {
        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(TwoFaced("reversible_card", "Basic Land — Forest"));

        Assert.Collection(
            card.SeparateCards,
            front => AssertForest(front, "https://test/front.png", "front-art"),
            rear => AssertForest(rear, "https://test/rear.png", "rear-art"));

        static void AssertForest(ScatoloneDownloader.Mtg.Card land, string png, string illustration)
        {
            Assert.Equal(png, Assert.IsType<SingleFaceCard>(land).ImageUri);
            Assert.Equal("Forest", land.Name);
            Assert.Equal("Basic Land — Forest", land.TypeLine);
            Assert.Equal("forest-oracle", land.OracleId);
            Assert.Equal(illustration, land.IllustrationId);
            Assert.Equal("REX", land.Set);
            Assert.True(land.IsBasicLand);
        }
    }

    [Theory]
    [InlineData("transform", "Creature — Human")]
    [InlineData("reversible_card", "Artifact")]
    public void SeparateCards_AnyOtherDoubleFacedCard_StaysWhole(string layout, string typeLine)
    {
        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(TwoFaced(layout, typeLine));

        Assert.IsType<DoubleFaceCard>(card);
        Assert.Same(card, Assert.Single(card.SeparateCards));
    }

    [Fact]
    public void SeparateCards_SingleFacedCard_IsItself()
    {
        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(MakeCard(imageUris: MakePngUri("https://test/x.png")));

        Assert.Same(card, Assert.Single(card.SeparateCards));
    }

    [Fact]
    public void CreateCard_Transform_TakesTheFrontFacesCost_WhenTopLevelMissing()
    {
        // A transform card carries mana_cost only on its faces, and the back's is empty.
        JsonCard json = MakeCard(name: "Delver of Secrets // Insectile Aberration", imageUris: null);
        json.ManaCost = null;
        json.CardFaces =
        [
            new JsonCardFace { Name = "Delver of Secrets", ManaCost = "{U}", ImageUris = MakePngUri("https://test/f.png") },
            new JsonCardFace { Name = "Insectile Aberration", ManaCost = "", ImageUris = MakePngUri("https://test/r.png") },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("{U}", card.ManaCost);
        Assert.Equal(1, card.ManaPips);
    }

    [Fact]
    public void CreateCard_ModalDoubleFaced_JoinsBothFaceCosts_WhenTopLevelMissing()
    {
        JsonCard json = MakeCard(name: "Valki, God of Lies // Tibalt, Cosmic Impostor", imageUris: null);
        json.ManaCost = null;
        json.CardFaces =
        [
            new JsonCardFace { Name = "Valki, God of Lies", ManaCost = "{1}{B}", ImageUris = MakePngUri("https://test/f.png") },
            new JsonCardFace { Name = "Tibalt, Cosmic Impostor", ManaCost = "{5}{B}{R}", ImageUris = MakePngUri("https://test/r.png") },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("{1}{B} // {5}{B}{R}", card.ManaCost);
    }

    [Fact]
    public void CreateCard_TopLevelCost_WinsOverTheFaces()
    {
        // Split cards already carry the joined cost at the top level.
        JsonCard json = MakeCard(name: "Assault // Battery", imageUris: null);
        json.ManaCost = "{R} // {3}{G}";
        json.CardFaces =
        [
            new JsonCardFace { Name = "Assault", ManaCost = "{R}" },
            new JsonCardFace { Name = "Battery", ManaCost = "{3}{G}" },
        ];

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal("{R} // {3}{G}", card.ManaCost);
    }

    [Fact]
    public void CreateCard_NoOracleTextOrKeywords_DefaultToEmpty()
    {
        JsonCard json = MakeCard(imageUris: MakePngUri("https://test/x.png"));
        // OracleText and Keywords intentionally left null on the JSON.

        ScatoloneDownloader.Mtg.Card card = ScatoloneDownloader.Mtg.Card.CreateCard(json);

        Assert.Equal(string.Empty, card.OracleText);
        Assert.Empty(card.Keywords);
    }

    // --- factory -----------------------------------------------------------

    private static JsonCard MakeCard(
        string name = "Lightning Bolt",
        string set = "LEA",
        string releasedAt = "1993-08-05",
        string typeLine = "Instant",
        JsonImageUris? imageUris = null)
    {
        JsonCard json = TestCards.Json(
            name, typeLine, set: set, setName: "Limited Edition Alpha", setType: "core", releasedAt: releasedAt, png: null);
        json.ImageUris = imageUris;
        return json;
    }

    private static JsonCard TwoFaced(string layout, string typeLine)
    {
        JsonCard json = MakeCard(name: "Forest // Forest", set: "REX", imageUris: null);
        json.Layout = layout;
        json.TypeLine = null;
        json.CardFaces =
        [
            new JsonCardFace { Name = "Forest", OracleId = "forest-oracle", TypeLine = typeLine, ImageUris = MakePngUri("https://test/front.png"), IllustrationId = "front-art" },
            new JsonCardFace { Name = "Forest", OracleId = "forest-oracle", TypeLine = typeLine, ImageUris = MakePngUri("https://test/rear.png"), IllustrationId = "rear-art" },
        ];
        return json;
    }

    private static JsonImageUris MakePngUri(string png) => new() { Png = png };
}