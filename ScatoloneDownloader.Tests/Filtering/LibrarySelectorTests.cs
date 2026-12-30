using System.Text.Json;

using ScatoloneDownloader.Filtering;
using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Filtering;

/// <summary>
/// Pure-logic coverage for the library rules: the new card fields, the dungeon
/// token-layout exemption, <see cref="LibrarySelector"/> exclusions, ranking,
/// fallback and the rules-off <see cref="LibrarySelector.WithFallback"/>.
/// One test per rule so each can be neutralised on its own.
/// </summary>
public sealed class LibrarySelectorTests
{
    // --- JSON + Card fields ---------------------------------------------------

    [Fact]
    public void Json_PopulatesLegalitiesCollectorNumberAndFaceOracleId()
    {
        const string json = """
            {
              "id": "abc", "name": "Test", "released_at": "2020-01-01",
              "collector_number": "12a",
              "legalities": { "standard": "not_legal", "modern": "not_legal" },
              "card_faces": [ { "name": "Front", "oracle_id": "face-oracle" }, { "name": "Back" } ],
              "image_uris": { "png": "https://test/img.png" }
            }
            """;

        JsonCard jsonCard = JsonSerializer.Deserialize<JsonCard>(json)!;
        Card card = Card.CreateCard(jsonCard);

        Assert.Equal("12a", jsonCard.CollectorNumber);
        Assert.Equal(2, jsonCard.Legalities!.Count);
        Assert.Equal("face-oracle", jsonCard.CardFaces![0].OracleId);
        Assert.Equal("12a", card.CollectorNumber);
        Assert.Equal("face-oracle", card.FirstFaceOracleId);
        Assert.True(card.NeverLegal);
    }

    [Fact]
    public void NeverLegal_TrueWhenEveryFormatIsNotLegal()
    {
        Assert.True(Make("A", legalities: new() { ["standard"] = "not_legal", ["modern"] = "not_legal" }).NeverLegal);
    }

    [Theory]
    [InlineData("legal")]
    [InlineData("banned")]
    public void NeverLegal_FalseWhenAnyFormatIsLegalOrBanned(string other)
    {
        Assert.False(Make("A", legalities: new() { ["standard"] = "not_legal", ["modern"] = other }).NeverLegal);
    }

    [Fact]
    public void NeverLegal_FalseForEmptyOrMissingLegalities()
    {
        Assert.False(Make("A", legalities: []).NeverLegal);
        Assert.False(Make("A").NeverLegal);
    }

    [Fact]
    public void FirstFaceOracleId_EmptyWithoutFaces()
    {
        Assert.Equal(string.Empty, Make("A").FirstFaceOracleId);
    }

    [Theory]
    [InlineData("Dungeon — Undercity // Card", true)]
    [InlineData("Dungeon", true)]
    [InlineData("Legendary Creature — Human Dungeon Master", false)]
    [InlineData("Creature — Elf", false)]
    [InlineData("Sorcery // Dungeon — Undercity", false)]
    public void IsDungeon_ReadsOnlyTheFrontTypeBeforeTheSubtypeDash(string typeLine, bool expected)
    {
        Assert.Equal(expected, Make("A", typeLine: typeLine).IsDungeon);
    }

    [Theory]
    [InlineData("Token Enchantment — Role", true)]
    [InlineData("Enchantment", false)]
    public void IsTokenType_StartsWithToken(string typeLine, bool expected)
    {
        Assert.Equal(expected, Make("A", typeLine: typeLine).IsTokenType);
    }

    [Theory]
    [InlineData("Token Enchantment Creature — Spirit Sorcerer", true)]
    [InlineData("Token Artifact — Incubator // Token Artifact Creature — Phyrexian", false)]
    [InlineData("Creature — Elf", false)]
    [InlineData("Token Artifact — Treasure", false)]
    public void IsCreatureToken_ReadsOnlyTheFrontTokenType(string typeLine, bool expected)
    {
        Assert.Equal(expected, Make("A", typeLine: typeLine).IsCreatureToken);
    }

    [Theory]
    [InlineData("Token Planeswalker — Jace", true)]
    [InlineData("Legendary Planeswalker — Jace", false)]
    [InlineData("Token Artifact — Treasure", false)]
    public void IsPlaneswalkerToken_ReadsOnlyTheFrontTokenType(string typeLine, bool expected)
    {
        Assert.Equal(expected, Make("A", typeLine: typeLine).IsPlaneswalkerToken);
    }

    // --- HasValidLayout -------------------------------------------------------

    [Fact]
    public void HasValidLayout_DungeonOnTokenLayout_PassesWithTokensOff()
    {
        Assert.True(CardFilter.HasValidLayout(Make("Undercity", layout: "token", typeLine: "Dungeon"), downloadTokens: false));
    }

    [Fact]
    public void HasValidLayout_NonDungeonOnTokenLayout_FailsWithTokensOff()
    {
        Assert.False(CardFilter.HasValidLayout(Make("Goblin", layout: "token", typeLine: "Token Creature — Goblin"), downloadTokens: false));
    }

    // --- IsExcluded -----------------------------------------------------------

    [Fact]
    public void IsExcluded_FunnySetType()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", setType: "funny")));
    }

    [Fact]
    public void IsExcluded_VanguardSetType()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", setType: "vanguard")));
    }

    [Fact]
    public void IsExcluded_PlanarLayout()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", layout: "planar")));
    }

    [Fact]
    public void IsExcluded_VanguardLayout()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", layout: "vanguard")));
    }

    [Fact]
    public void IsExcluded_AlchemyPrinting()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", setType: "masters", promoTypes: ["alchemy"])));
    }

    [Fact]
    public void IsExcluded_NeverLegalPlainCard()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("A", legalities: NotLegal())));
    }

    [Fact]
    public void IsExcluded_KeepsNeverLegalDungeon()
    {
        Assert.False(LibrarySelector.IsExcluded(Make("A", typeLine: "Dungeon", legalities: NotLegal())));
    }

    [Fact]
    public void IsExcluded_KeepsNeverLegalTokenType()
    {
        Assert.False(LibrarySelector.IsExcluded(Make("A", typeLine: "Token Creature — Goblin", legalities: NotLegal())));
    }

    [Fact]
    public void IsExcluded_KeepsNeverLegalKeptToken()
    {
        Assert.False(LibrarySelector.IsExcluded(Make("The Monarch", typeLine: "Card", legalities: NotLegal())));
    }

    [Fact]
    public void IsExcluded_DropsNeverLegalUnlistedReminder()
    {
        Assert.True(LibrarySelector.IsExcluded(Make("Energy Reserve", typeLine: "Card", legalities: NotLegal())));
    }

    [Fact]
    public void IsExcluded_KeepsLegalCard()
    {
        Assert.False(LibrarySelector.IsExcluded(Make("A", legalities: new() { ["modern"] = "legal" })));
    }

    // --- Select: strict ranking -----------------------------------------------

    [Fact]
    public void Select_PrefersNonPromoSetOverEarlierPromoSet()
    {
        Card promo = Make("Bolt", id: "1", oracle: "o", setType: "promo", released: "2000-01-01");
        Card plain = Make("Bolt", id: "2", oracle: "o", setType: "core", released: "2010-01-01");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([promo, plain], false, false, false)));
    }

    [Fact]
    public void Select_PrefersPlainOverPromoTreatment()
    {
        Card treated = Make("Bolt", id: "1", oracle: "o", promoTypes: ["surgefoil"], released: "2000-01-01");
        Card plain = Make("Bolt", id: "2", oracle: "o", released: "2010-01-01");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([treated, plain], false, false, false)));
    }

    [Fact]
    public void Select_PrefersEarliestRelease()
    {
        Card late = Make("Bolt", id: "1", oracle: "o", released: "2012-01-01");
        Card early = Make("Bolt", id: "2", oracle: "o", released: "2005-01-01");

        Assert.Same(early, Assert.Single(LibrarySelector.Select([late, early], false, false, false)));
    }

    [Fact]
    public void Select_CollectorNumberComparesDigitsNotStrings()
    {
        Card ten = Make("Bolt", id: "1", oracle: "o", collector: "10");
        Card nine = Make("Bolt", id: "2", oracle: "o", collector: "9");

        Assert.Same(nine, Assert.Single(LibrarySelector.Select([ten, nine], false, false, false)));
    }

    [Fact]
    public void Select_EqualDigitsBrokenByCollectorString()
    {
        Card b = Make("Bolt", id: "1", oracle: "o", collector: "12b");
        Card a = Make("Bolt", id: "2", oracle: "o", collector: "12a");

        Assert.Same(a, Assert.Single(LibrarySelector.Select([b, a], false, false, false)));
    }

    [Fact]
    public void Select_FinalTieBrokenById()
    {
        Card second = Make("Bolt", id: "b", oracle: "o", collector: "1");
        Card first = Make("Bolt", id: "a", oracle: "o", collector: "1");

        Assert.Same(first, Assert.Single(LibrarySelector.Select([second, first], false, false, false)));
    }

    // --- Select: fallback -----------------------------------------------------

    [Fact]
    public void Select_Fallback_PrefersNonReprintVariant()
    {
        Card variant = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless", released: "2020-01-01");
        Card reprintVariant = Make("Bolt", id: "2", oracle: "o", borderColor: "borderless", reprint: true, released: "2015-01-01");

        Assert.Same(variant, Assert.Single(LibrarySelector.Select([reprintVariant, variant], false, false, false)));
    }

    [Fact]
    public void Select_Fallback_PrefersEarliestReleaseEvenInPromoSet()
    {
        Card lateOther = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless", released: "2020-01-01");
        Card earlyPromo = Make("Bolt", id: "2", oracle: "o", borderColor: "borderless", setType: "promo", released: "2018-01-01");

        Assert.Same(earlyPromo, Assert.Single(LibrarySelector.Select([lateOther, earlyPromo], false, false, false)));
    }

    [Fact]
    public void Select_Fallback_SameDayPrefersNonPromoSet()
    {
        Card promo = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless", setType: "promo", collector: "1", released: "2020-01-01");
        Card other = Make("Bolt", id: "2", oracle: "o", borderColor: "borderless", collector: "2", released: "2020-01-01");

        Assert.Same(other, Assert.Single(LibrarySelector.Select([promo, other], false, false, false)));
    }

    [Fact]
    public void Select_Fallback_SameDayPrefersPlainOverPromoTreatment()
    {
        Card treated = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless", promoTypes: ["surgefoil"], collector: "1", released: "2020-01-01");
        Card plain = Make("Bolt", id: "2", oracle: "o", borderColor: "borderless", collector: "2", released: "2020-01-01");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([treated, plain], false, false, false)));
    }

    [Fact]
    public void Select_Fallback_NoCandidateYieldsNothing()
    {
        Card token = Make("Goblin", oracle: "o", layout: "token", typeLine: "Token Creature — Goblin");

        Assert.Empty(LibrarySelector.Select([token], false, false, false));
    }

    // --- Select: plain-looking stand-in ----------------------------------------

    [Fact]
    public void Select_StandIn_PlainReprintBeatsEarlierBorderlessVariant()
    {
        // Elesh Norn, Mother of Machines: the Concept Praetor (#416) is dated a week
        // before the set, so Scryfall flags the set's own #10 a reprint.
        Card variant = Make("Norn", id: "1", oracle: "o", borderColor: "borderless", setType: "expansion", released: "2023-02-03");
        Card plain = Make("Norn", id: "2", oracle: "o", setType: "expansion", reprint: true, released: "2023-02-10");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([variant, plain], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_ComesFromAnExcludedSetTypeAndSkipsAnInvertedFrame()
    {
        // The Secret Lair crossovers: a black-bordered inverted frame, the in-universe
        // art only in Universes Within (a masters set).
        Card crossover = Make("Greymond", id: "1", oracle: "o", setType: "box", frameEffects: ["inverted"], released: "2020-10-13");
        Card inUniverse = Make("Greymond", id: "2", oracle: "o", setType: "masters", reprint: true, released: "2023-09-08");

        Assert.Same(inUniverse, Assert.Single(LibrarySelector.Select([crossover, inUniverse], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_SkipsAVariation()
    {
        Card variation = Make("Bolt", id: "1", oracle: "o", variation: true, released: "2020-01-01");
        Card plain = Make("Bolt", id: "2", oracle: "o", reprint: true, released: "2022-01-01");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([variation, plain], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_KeepsATextlessOriginal()
    {
        // Scryfall flags the vanilla Future Sight originals textless.
        Card original = Make("Courser", id: "1", oracle: "o", textless: true, released: "2007-05-04");
        Card later = Make("Courser", id: "2", oracle: "o", reprint: true, released: "2013-09-27");

        Assert.Same(original, Assert.Single(LibrarySelector.Select([original, later], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_RanksLikeStrict_NonPromoSetFirst()
    {
        Card variant = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless", released: "2018-01-01");
        Card promo = Make("Bolt", id: "2", oracle: "o", setType: "promo", reprint: true, released: "2019-01-01");
        Card other = Make("Bolt", id: "3", oracle: "o", reprint: true, released: "2020-01-01");

        Assert.Same(other, Assert.Single(LibrarySelector.Select([variant, promo, other], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_PicksACardPrintedOnlyInAnExcludedSetType()
    {
        // The Commander Masters newcomers exist only in a masters set.
        Card mastersOnly = Make("Guff", oracle: "o", setType: "masters", released: "2023-08-04");

        Assert.Same(mastersOnly, Assert.Single(LibrarySelector.Select([mastersOnly], false, false, false)));
    }

    [Fact]
    public void Select_StandIn_SkipsANeverLegalPrinting()
    {
        // The Jumpstart 2022 front card named Treasure passes IsExcluded on its name.
        Card frontCard = Make("Treasure", oracle: "o", setType: "memorabilia", typeLine: "Card", reprint: true, legalities: NotLegal());

        Assert.Empty(LibrarySelector.Select([frontCard], false, false, false));
    }

    [Fact]
    public void Select_StandIn_SkipsANonPaperPrinting() =>
        AssertStandInSkips(Make("Bolt", id: "f", oracle: "o", reprint: true, games: ["arena"], released: "2021-01-01"));

    [Fact]
    public void Select_StandIn_SkipsAnEtchedPrinting() =>
        AssertStandInSkips(Make("Bolt", id: "f", oracle: "o", reprint: true, frameEffects: ["etched"], released: "2021-01-01"));

    [Fact]
    public void Select_StandIn_SkipsAnInvalidBorder() =>
        AssertStandInSkips(Make("Bolt", id: "f", oracle: "o", reprint: true, borderColor: "gold", released: "2021-01-01"));

    [Fact]
    public void Select_StandIn_SkipsANonEnglishPrinting() =>
        AssertStandInSkips(Make("Bolt", id: "f", oracle: "o", reprint: true, language: "ja", released: "2021-01-01"));

    [Fact]
    public void Select_StandIn_SkipsATokenLayout() =>
        AssertStandInSkips(Make("Bolt", id: "f", oracle: "o", reprint: true, layout: "token", released: "2021-01-01"));

    // --- Select: nonfoil twin of a foil-only pick --------------------------------

    [Fact]
    public void Select_FoilOnlyPick_GivesWayToTheEarliestNonfoilPrintingOfTheArtwork()
    {
        // Kynaios and Tiro of Meletis: foil-only in Commander 2016, nonfoil in The List.
        Card foil = MakeFoil("Kynaios", id: "foil");
        Card late = Make("Kynaios", id: "late", oracle: "o", reprint: true, illustration: "art", frame: "2015", released: "2022-01-01");
        Card list = Make("Kynaios", id: "list", oracle: "o", setType: "masters", reprint: true, illustration: "art", frame: "2015", finishes: ["nonfoil"], released: "2020-01-01");

        Assert.Same(list, Assert.Single(LibrarySelector.Select([foil, late, list], false, false, false)));
    }

    [Fact]
    public void Select_FoilOnlyPick_AcceptsATwinWithTheLegendaryCrown()
    {
        Card foil = MakeFoil("Kess", id: "foil");
        Card crowned = Make("Kess", id: "crowned", oracle: "o", reprint: true, illustration: "art", frame: "2015", frameEffects: ["legendary"], released: "2019-01-01");

        Assert.Same(crowned, Assert.Single(LibrarySelector.Select([foil, crowned], false, false, false)));
    }

    [Fact]
    public void Select_FoilOnlyPick_StaysWhenTheNonfoilHasAnotherFrame() =>
        // Silas Renn, Seeker Adept: the nonfoil printing of the artwork has the 1997 frame.
        AssertFoilStays(Make("Bolt", id: "n", oracle: "o", reprint: true, illustration: "art", frame: "1997", released: "2024-01-01"));

    [Fact]
    public void Select_FoilOnlyPick_StaysWhenTheNonfoilHasAnotherArtwork() =>
        AssertFoilStays(Make("Bolt", id: "n", oracle: "o", reprint: true, illustration: "other", frame: "2015", released: "2024-01-01"));

    [Fact]
    public void Select_FoilOnlyPick_StaysWhenTheTwinIsFoilOnlyToo() =>
        AssertFoilStays(Make("Bolt", id: "n", oracle: "o", setType: "masters", reprint: true, illustration: "art", frame: "2015", finishes: ["foil", "etched"], released: "1999-01-01"));

    [Fact]
    public void Select_FoilOnlyPick_StaysWhenTheNonfoilDoesNotLookPlain() =>
        AssertFoilStays(Make("Bolt", id: "n", oracle: "o", reprint: true, illustration: "art", frame: "2015", frameEffects: ["showcase"], released: "2024-01-01"));

    [Fact]
    public void Select_FoilOnlyPick_StaysWhenTheNonfoilHasALowResolutionScan() =>
        // Nogi, Draco-Zealot: the first nonfoil printing has only a low-resolution scan.
        AssertFoilStays(Make("Bolt", id: "n", oracle: "o", reprint: true, illustration: "art", frame: "2015", imageStatus: "lowres", released: "2024-01-01"));

    [Fact]
    public void Select_FoilOnlyPick_WithNoIllustrationId_Stays()
    {
        Card foil = Make("Bolt", id: "foil", oracle: "o", finishes: ["foil"]);
        Card nonfoil = Make("Bolt", id: "n", oracle: "o", reprint: true, released: "2024-01-01");

        Assert.Same(foil, Assert.Single(LibrarySelector.Select([foil, nonfoil], false, false, false)));
    }

    [Theory]
    [InlineData("foil", "nonfoil")]
    [InlineData]
    public void Select_PickNotPrintedOnlyInFoil_Stays(params string[] finishes)
    {
        // The masters printing would win the strict rank among the twins.
        Card pick = Make("Bolt", id: "pick", oracle: "o", illustration: "art", finishes: [.. finishes], released: "2016-01-01");
        Card older = Make("Bolt", id: "older", oracle: "o", setType: "masters", reprint: true, illustration: "art", released: "2015-01-01");

        Assert.Same(pick, Assert.Single(LibrarySelector.Select([pick, older], false, false, false)));
    }

    [Fact]
    public void Json_PopulatesFinishesFrameAndImageStatus()
    {
        const string json = """
            {
              "id": "abc", "name": "Test", "released_at": "2020-01-01", "frame": "2015", "finishes": ["foil"], "image_status": "lowres",
              "image_uris": { "png": "https://test/img.png" }
            }
            """;

        Card card = Card.CreateCard(JsonSerializer.Deserialize<JsonCard>(json)!);

        Assert.Equal("2015", card.Frame);
        Assert.True(card.IsFoilOnly);
        Assert.True(card.IsLowResolution);
    }

    // --- GroupKey -------------------------------------------------------------

    [Fact]
    public void GroupKey_FirstFaceOracleIdJoinsTheOracleGroup()
    {
        Card top = Make("Front // Back", id: "1", oracle: "same", released: "2010-01-01");
        Card faceOnly = Make("Front // Back", id: "2", firstFaceOracle: "same", released: "2005-01-01");

        Assert.Equal(LibrarySelector.GroupKey(top), LibrarySelector.GroupKey(faceOnly));
        Assert.Single(LibrarySelector.Select([top, faceOnly], false, false, false));
    }

    [Fact]
    public void GroupKey_FallsBackToName()
    {
        Card a = Make("Same Name", id: "1");
        Card b = Make("Same Name", id: "2");

        Assert.Equal("Same Name", LibrarySelector.GroupKey(a));
        Assert.Single(LibrarySelector.Select([a, b], false, false, false));
    }

    // --- Select: lands, reprints, exclusions, global --------------------------

    [Fact]
    public void Select_BasicLands_AllPrintingsKeptWithLandsOn()
    {
        Card one = Make("Plains", id: "1", oracle: "p", typeLine: "Basic Land — Plains");
        Card two = Make("Plains", id: "2", oracle: "p", typeLine: "Basic Land — Plains");

        Assert.Equal(2, LibrarySelector.Select([one, two], false, false, true).Count);
    }

    [Fact]
    public void Select_BasicLands_NoneWithLandsOff()
    {
        Card one = Make("Plains", id: "1", oracle: "p", typeLine: "Basic Land — Plains");

        Assert.Empty(LibrarySelector.Select([one], false, false, false));
    }

    [Fact]
    public void Select_WithReprints_KeepsEveryEligiblePrinting()
    {
        Card one = Make("Bolt", id: "1", oracle: "o");
        Card two = Make("Bolt", id: "2", oracle: "o", reprint: true);

        Assert.Equal(2, LibrarySelector.Select([one, two], true, false, false).Count);
    }

    [Fact]
    public void Select_NeverReturnsExcludedCards()
    {
        Card funny = Make("Silly", oracle: "o", setType: "funny");

        Assert.Empty(LibrarySelector.Select([funny], false, false, false));
    }

    [Fact]
    public void Select_DropsCreatureTokenOnANormalLayout()
    {
        Card spirit = Make("Spirit Sorcerer Token", oracle: "o", typeLine: "Token Enchantment Creature — Spirit Sorcerer", legalities: NotLegal());

        Assert.Empty(LibrarySelector.Select([spirit], false, false, false));
    }

    [Fact]
    public void Select_KeepsCreatureTokenWhenTokensAreRequested()
    {
        Card spirit = Make("Spirit Sorcerer Token", oracle: "o", typeLine: "Token Enchantment Creature — Spirit Sorcerer", legalities: NotLegal());

        Assert.Single(LibrarySelector.Select([spirit], false, true, false));
    }

    [Theory]
    [InlineData("The Monarch")]
    [InlineData("Radiation")]
    public void Select_KeepsListedTokenOnATokenLayout(string name)
    {
        Card reminder = Make(name, oracle: "o", layout: "token", typeLine: "Card", legalities: NotLegal());

        Assert.Single(LibrarySelector.Select([reminder], false, false, false));
    }

    [Fact]
    public void Select_ListedTokenTakesTheStrictPick()
    {
        // Through the fallback alone the earlier promo-set printing would win.
        Card promo = Make("Treasure", id: "1", oracle: "o", layout: "token", typeLine: "Token Artifact — Treasure", released: "2015-01-01", setType: "promo");
        Card plain = Make("Treasure", id: "2", oracle: "o", layout: "token", typeLine: "Token Artifact — Treasure", released: "2017-09-29", setType: "token");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([promo, plain], false, false, false)));
    }

    [Fact]
    public void Select_KeepsListedTokenThatExistsOnlyAsAVariant()
    {
        Card treasure = Make("Treasure", oracle: "o", layout: "token", typeLine: "Token Artifact — Treasure", borderColor: "borderless");

        Assert.Single(LibrarySelector.Select([treasure], false, false, false));
    }

    [Theory]
    [InlineData("Treasure", "Token Artifact — Treasure")]
    [InlineData("Shard", "Token Enchantment — Shard")]
    [InlineData("Incubator // Phyrexian", "Token Artifact — Incubator // Token Artifact Creature — Phyrexian")]
    public void Select_KeepsAPredefinedToken(string name, string typeLine)
    {
        Card token = Make(name, oracle: "o", layout: "token", typeLine: typeLine, legalities: NotLegal());

        Assert.Single(LibrarySelector.Select([token], false, false, false));
    }

    [Theory]
    [InlineData("Etherium Cell", "Token Artifact")]
    [InlineData("Axe", "Token Artifact — Equipment")]
    [InlineData("Vehicle", "Token Artifact — Vehicle")]
    [InlineData("Goblin", "Token Creature — Goblin")]
    [InlineData("Clue // Clue", "Token Artifact — Clue // Token Artifact — Clue")]
    public void Select_DropsATokenThatIsNotPredefined(string name, string typeLine)
    {
        Card token = Make(name, oracle: "o", layout: "token", typeLine: typeLine, legalities: NotLegal());

        Assert.Empty(LibrarySelector.Select([token], false, false, false));
    }

    [Fact]
    public void Select_KeepsAnUnlistedPlaneswalkerToken()
    {
        Card jace = Make("Jace", oracle: "o", layout: "token", typeLine: "Token Planeswalker — Jace", legalities: NotLegal());

        Assert.Single(LibrarySelector.Select([jace], false, false, false));
    }

    [Fact]
    public void Select_DropsAPrintingNotYetReleased()
    {
        Card preview = Make("Bolt", oracle: "o", released: "2027-04-09");

        Assert.Empty(LibrarySelector.Select([preview], false, false, false, new DateTime(2026, 10, 20)));
        Assert.Single(LibrarySelector.Select([preview], false, false, false));
    }

    [Fact]
    public void Select_PreviewNeverDisplacesAReleasedPrinting()
    {
        // The strict rank prefers a non-promo set, so without the cut-off the
        // unreleased plain printing would win and then be missing on disk.
        Card promo = Make("Bolt", id: "1", oracle: "o", released: "2025-01-01", setType: "promo");
        Card preview = Make("Bolt", id: "2", oracle: "o", released: "2027-04-09");

        Assert.Same(promo, Assert.Single(LibrarySelector.Select([promo, preview], false, false, false, new DateTime(2026, 10, 20))));
    }

    [Fact]
    public void Select_IsGlobal_ThenYearFilterDropsTheLaterReprintYear()
    {
        Card first = Make("Bolt", id: "1", oracle: "o", released: "2010-01-01");
        Card later = Make("Bolt", id: "2", oracle: "o", released: "2024-01-01");

        List<Card> selected = LibrarySelector.Select([first, later], false, false, false);

        Assert.Empty(GetManager.FilterByYear(selected, [2024]));
        Assert.Single(GetManager.FilterByYear(selected, [2010]));
    }

    [Fact]
    public void Select_OutputOrderIsDeterministic()
    {
        Card late = Make("Aaa", id: "1", oracle: "a", released: "2020-01-01");
        Card early = Make("Zzz", id: "2", oracle: "z", released: "2001-01-01");

        List<Card> selected = LibrarySelector.Select([late, early], false, false, false);

        Assert.Same(early, selected[0]);
        Assert.Same(late, selected[1]);
    }

    // --- WithFallback ---------------------------------------------------------

    [Fact]
    public void WithFallback_KeepsFunnySetCardThatPassesValidate()
    {
        Card funny = Make("Silly", oracle: "o", setType: "funny");

        Assert.Same(funny, Assert.Single(LibrarySelector.WithFallback([funny], false, false, false)));
    }

    [Fact]
    public void WithFallback_KeepsTwoValidPrintingsOfTheSameCard()
    {
        Card one = Make("Bolt", id: "1", oracle: "o");
        Card two = Make("Bolt", id: "2", oracle: "o");

        Assert.Equal(2, LibrarySelector.WithFallback([one, two], false, false, false).Count);
    }

    [Fact]
    public void WithFallback_AddsFallbackPickForVariantOnlyCard()
    {
        Card variant = Make("Bolt", id: "1", oracle: "o", borderColor: "borderless");

        Assert.Same(variant, Assert.Single(LibrarySelector.WithFallback([variant], false, false, false)));
    }

    [Fact]
    public void WithFallback_NoFallbackWhenGroupAlreadyHasValidMember()
    {
        Card valid = Make("Bolt", id: "1", oracle: "o");
        Card variant = Make("Bolt", id: "2", oracle: "o", borderColor: "borderless");

        Assert.Same(valid, Assert.Single(LibrarySelector.WithFallback([valid, variant], false, false, false)));
    }

    [Fact]
    public void WithFallback_PrefersAPlainLookingReprintOverTheVariant()
    {
        Card variant = Make("Norn", id: "1", oracle: "o", borderColor: "borderless", released: "2023-02-03");
        Card plain = Make("Norn", id: "2", oracle: "o", reprint: true, released: "2023-02-10");

        Assert.Same(plain, Assert.Single(LibrarySelector.WithFallback([variant, plain], false, false, false)));
    }

    [Fact]
    public void WithFallback_DoesNotAddAPlainReprintAlone()
    {
        // One set's printings: a plain reprint is the normal case, not a card to add.
        Card reprint = Make("Bolt", oracle: "o", reprint: true);

        Assert.Empty(LibrarySelector.WithFallback([reprint], false, false, false));
    }

    // --- CollectorDigits ------------------------------------------------------

    [Theory]
    [InlineData("123", 123)]
    [InlineData("12a", 12)]
    [InlineData("A-12", 12)]
    [InlineData("★", 0)]
    [InlineData("", 0)]
    public void CollectorDigits_ReadsTheFirstDigitRun(string collector, long expected)
    {
        Assert.Equal(expected, LibrarySelector.CollectorDigits(collector));
    }

    // --- helpers --------------------------------------------------------------

    private static Dictionary<string, string> NotLegal() => new() { ["standard"] = "not_legal", ["modern"] = "not_legal" };

    /// <summary>The foil-only printing the strict rank picks, with the artwork "art" in the 2015 frame.</summary>
    private static Card MakeFoil(string name, string id)
    {
        return Make(name, id: id, oracle: "o", illustration: "art", frame: "2015", finishes: ["foil"], released: "2016-01-01");
    }

    /// <summary>The foil-only pick keeps its place beside <paramref name="other"/>.</summary>
    private static void AssertFoilStays(Card other)
    {
        Card foil = MakeFoil("Bolt", id: "foil");

        Assert.Same(foil, Assert.Single(LibrarySelector.Select([foil, other], false, false, false)));
    }

    /// <summary>A plain-looking reprint that fails one stand-in gate, dated between a
    /// borderless variant and a plain reprint that passes them all: the passing one wins.</summary>
    private static void AssertStandInSkips(Card failing)
    {
        Card variant = Make("Bolt", id: "v", oracle: "o", borderColor: "borderless", released: "2020-01-01");
        Card plain = Make("Bolt", id: "p", oracle: "o", reprint: true, released: "2022-01-01");

        Assert.Same(plain, Assert.Single(LibrarySelector.Select([variant, failing, plain], false, false, false)));
    }

    [Fact]
    public void BasicLandArtworks_AnArtworkStoodForByADigitalPrinting_KeepsItsPaperPrinting()
    {
        Card digital = Make("Forest", id: "mtgo", typeLine: BasicForest, illustration: "a", games: ["mtgo"]);
        Card foreign = Make("Forest", id: "ja", typeLine: BasicForest, illustration: "b", language: "ja");
        Card paper = Make("Forest", id: "paper", typeLine: BasicForest, illustration: "a");
        Card english = Make("Forest", id: "en", typeLine: BasicForest, illustration: "b");

        List<Card> picked = LibrarySelector.BasicLandArtworks([digital, foreign], [digital, foreign, paper, english]);

        Assert.Equal(["en", "paper"], picked.Select(c => c.Id).Order());
    }

    [Fact]
    public void BasicLandArtworks_AnArtworkWithNoEnglishPrinting_KeepsTheForeignOneAfterTheEnglish()
    {
        Card digital = Make("Forest", id: "arena", typeLine: BasicForest, illustration: "a", games: ["arena"]);
        Card foreign = Make("Forest", id: "ja", typeLine: BasicForest, illustration: "a", language: "ja", released: "1995-01-01");
        Card english = Make("Forest", id: "en", typeLine: BasicForest, illustration: "b");

        List<Card> picked = LibrarySelector.BasicLandArtworks([foreign], [foreign, digital, english]);

        Assert.Equal(["en", "ja"], picked.Select(c => c.Id));
    }

    [Fact]
    public void BasicLandArtworks_AForeignPrintingOlderThanTheEnglishOne_KeepsTheEnglish()
    {
        Card foreign = Make("Forest", id: "ja", typeLine: BasicForest, illustration: "a", language: "ja", released: "1995-01-01");
        Card english = Make("Forest", id: "en", typeLine: BasicForest, illustration: "a");

        List<Card> picked = LibrarySelector.BasicLandArtworks([foreign], [foreign, english]);

        Assert.Equal("en", Assert.Single(picked).Id);
    }

    [Fact]
    public void BasicLandArtworks_TheSameArtworkInSeveralPrintings_KeepsTheOneOfTheUniqueArtworkFile()
    {
        Card chosen = Make("Forest", id: "chosen", typeLine: BasicForest, illustration: "a", released: "2020-01-01");
        Card twin = Make("Forest", id: "twin", typeLine: BasicForest, illustration: "a", released: "2021-01-01");
        Card older = Make("Forest", id: "older", typeLine: BasicForest, illustration: "a", released: "1995-01-01");

        List<Card> picked = LibrarySelector.BasicLandArtworks([chosen, twin], [older, twin, chosen]);

        Assert.Equal("chosen", Assert.Single(picked).Id);
    }

    [Fact]
    public void BasicLandArtworks_AnArtworkRepeatedInTheUniqueArtworkFile_KeepsThePlainPrinting()
    {
        Card foil = Make("Plains", id: "foil", typeLine: "Basic Land — Plains", illustration: "a", promoTypes: ["surgefoil"]);
        Card plain = Make("Plains", id: "plain", typeLine: "Basic Land — Plains", illustration: "a");

        List<Card> picked = LibrarySelector.BasicLandArtworks([foil, plain], [foil, plain]);

        Assert.Equal("plain", Assert.Single(picked).Id);
    }

    [Fact]
    public void BasicLandArtworks_AMissingArtworkWithSeveralPrintings_TakesTheEarliestPlainOne()
    {
        Card foil = Make("Forest", id: "foil", typeLine: BasicForest, illustration: "a", released: "1995-01-01", promoTypes: ["surgefoil"]);
        Card late = Make("Forest", id: "late", typeLine: BasicForest, illustration: "a", released: "2020-01-01");
        Card early = Make("Forest", id: "early", typeLine: BasicForest, illustration: "a", released: "1999-01-01");

        List<Card> picked = LibrarySelector.BasicLandArtworks([], [late, foil, early]);

        Assert.Equal("early", Assert.Single(picked).Id);
    }

    [Fact]
    public void BasicLandArtworks_ArtworksWithNoIllustrationId_AreAllKept()
    {
        Card first = Make("Forest", id: "1", typeLine: BasicForest);
        Card second = Make("Forest", id: "2", typeLine: BasicForest);

        Assert.Equal(2, LibrarySelector.BasicLandArtworks([first, second], [first, second]).Count);
    }

    private const string BasicForest = "Basic Land — Forest";

    private static Card Make(
        string name,
        string id = "id",
        string oracle = "",
        string firstFaceOracle = "",
        string released = "2000-01-01",
        string collector = "1",
        string setName = "Set",
        string layout = "normal",
        string typeLine = "Instant",
        string setType = "core",
        string borderColor = "black",
        bool reprint = false,
        List<string>? promoTypes = null,
        Dictionary<string, string>? legalities = null,
        List<string>? frameEffects = null,
        bool variation = false,
        bool textless = false,
        List<string>? games = null,
        string language = "en",
        string? illustration = null,
        string? frame = null,
        List<string>? finishes = null,
        string? imageStatus = null)
    {
        JsonCard json = TestCards.Json(
            name, typeLine, cmc: 0, id: id, oracleId: oracle, set: "set", setName: setName, setType: setType,
            releasedAt: released, layout: layout, language: language, borderColor: borderColor,
            collectorNumber: collector, reprint: reprint, variation: variation, textless: textless,
            games: games, frameEffects: frameEffects, promoTypes: promoTypes, legalities: legalities,
            faces: firstFaceOracle.Length > 0 ? [new JsonCardFace { OracleId = firstFaceOracle }] : null);
        json.IllustrationId = illustration;
        json.Frame = frame;
        json.Finishes = finishes;
        json.ImageStatus = imageStatus;

        return Card.CreateCard(json);
    }
}
