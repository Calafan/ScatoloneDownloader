using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Tutor"/>. The rulings are in
    /// docs/ontology/Tutor.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>Whether some ONE line of the card searches for something other
        /// than a land. See <see cref="SearchesOnlyForALand"/> and
        /// <see cref="SearchesForSomethingElseToo"/> for what the veto costs and
        /// what keeps a mixed search in.</summary>
        private static bool IsTutor(string text) =>
            text.Split('\n').Any(FetchesSomethingWorthFetching);

        private static bool FetchesSomethingWorthFetching(string line) =>
            TutorPatterns.Any(p => p.IsMatch(line))
            && (!SearchesOnlyForALand.IsMatch(line) || SearchesForSomethingElseToo.IsMatch(line) || SearchesForANonbasicLand.IsMatch(line));

        // Widened 2026-09-19. The old pair read "search your library for a
        // card" and a list of five card TYPES, and the game names what it
        // fetches in every other way there is: a SUBTYPE (Equipment, Demon,
        // Vehicle, Dragon), a COLOUR ("a black card, a green card, and a blue
        // card"), a COUNT ("three cards", "five cards"), a NEGATION ("a
        // nonland permanent card"), a second ZONE ("your library and/or
        // graveyard"), and every one of those behind an optional "up to two".
        // Twenty-one of the 48 hand-tagged cards went untouched.
        //
        // Still deliberately NOT a land search, which is Ramp or ManaFixing —
        // ANY land since the redefinition of 2026-11-08 (Demonic Tutor: a
        // card the searcher chooses), when Elemental Teachings, the one card
        // that had held out against the family, was untagged by name.
        // them one line at a time, so a card that fetches a land on one mode and a
        // creature on another is judged mode by mode.
        // Redefined 2026-11-08 (Tutor.md): the player who searches CHOOSES one card
        // out of their whole library, or out of the sideboard, and takes it out to
        // wherever the card says. Demonic Tutor is the card. Not what turns up at
        // random, not the top N, not a basic land, a basic land type or a land
        // subtype (a land that may be nonbasic is chosen, since 2026-11-10).
        private static readonly Regex[] TutorPatterns =
        [
            // The zones may be LISTED with commas — "search your library,
            // graveyard, and/or outside the game for" (Invasion of Arcavios,
            // tagged by the human on 2026-09-29) — hence the comma and the 40.
            // "SEARCHES their library" is the same search said of another player
            // (read 2026-11-08: Scheming Symmetry's "each of them searches", and
            // Varragoth's "target player searches", 2 of 2 tagged by hand), as
            // Noble Benefactor's "each player may search" already was.
            // A search only the OTHER players make is a gift, not a tutor, ruled
            // 2026-12-13 (Tutor.md): "a search only the OTHER players make is a
            // gift, not a tutor, 'each other player may search their library for a
            // land card' (Hired Giant), 'each opponent may search their library for
            // a creature card' (Boldwyr Heavyweights), as the same gift is no Cheat
            // and no Reanimate". Read as Cheat reads Hunted Wumpus's "each other
            // player may put" (a lookbehind on the verb) and Reanimate reads Enslaved
            // Horror's "each other player may return" (ReanimatedForSomebodyElse).
            // "Each player" stays (Noble Benefactor, Weird Harvest), and so does a
            // search of your own on the same line (Tempt with Discovery's first
            // sentence). Counted before the code, from the store's text: the two
            // cards are the only ones that say it with "each other player" or "each
            // opponent" before the search, and both were proposed Tutor and
            // unreviewed (Hired Giant keeps its Ramp, Boldwyr Heavyweights loses its
            // only tag).
            Rx(@"(?<!\beach (?:other player|opponent) (?:may )?)search(?:es)? (?:your|their) library[\w ,/]{0,40}for (?:up to \w+ |two |three |four |five |\d+ )?"
                // Not a card found, SHOWN and shuffled back: nobody ever has it
                // (Grim Reminder, read 2026-12-23).
                + @"[\w ,'\-/]{0,50}cards?\b(?! and reveal it\.(?![^\n]*\bput (?:it|that card)\b))"),
            // Demonic Consultation never searches: it names a card and then digs
            // until the NAME turns up. The name is the whole point — "reveal cards
            // until you reveal a LAND card" (The Regalia, House Cartographer) or
            // "a creature card" (Yuna's Whistle) or "a white card" (Sacred Guide)
            // hands you whichever one happened to be nearest the top, and the
            // human tags none of those five.
            // "A card WITH THAT NAME" is the chosen name again (Spoils of the
            // Vault, read 2026-12-23).
            Rx(@"reveal cards? from the top of your library until you reveal[^\n]{0,30}(?:chosen name|with that name)"),
            // Ring of Ma'ruf fetches from the sideboard, which is a library the
            // rules text has no other word for. NOT the LESSON card of LEARN's
            // reminder text ("You may reveal a Lesson card you own from outside
            // the game and put it into your hand, or discard a card to draw a
            // card"): ruled 2026-11-05 ("learn is not Tutor": Tutor searches a
            // LIBRARY, and learn reveals a Lesson from outside the game or
            // rummages). Gnarled Professor was untagged by hand (reviewed 11-05),
            // Igneous Inspiration is reached and handed back without the tag; the
            // classifier proposed Tutor on 19 of the 20 unreviewed learn cards. The
            // veto is the one word "Lesson": the other outside-the-game cards (the
            // wishes, Vivien, Arkbow Ranger, The Raven's Warning) never name a
            // Lesson and stay, as Tutor.md records the sideboard. Measured as a
            // family on 2026-11-05: learn 1 tagged of 2 reviewed, and the Lesson
            // reminder is on exactly the cards that say learn.
            // Kept on 2026-11-08 as the one exception to the redefinition ("learn
            // fuori, eccezione"), with a new reason, since the Wishes
            // search no library either: learn is a rider with a fallback, the
            // rummage, and it fetches only a Lesson, a pool the cube has only
            // if somebody drafted it on purpose.
            Rx(@"(?<!\blesson )card you own from outside the game"),
            // A TARGET player's library searched and the cards put into THEIR
            // graveyard, "Search target player's library for up to three cards with
            // flashback and put them into that player's graveyard" (Quiet
            // Speculation, Tutor by hand 2026-12-10, read 2026-12-12): the target
            // is yourself, as Tutor.md counts "a player you target" (Varragoth). Not
            // any "search target player's library": counted broad, 1 reviewed tagged
            // and 7 untagged (Jester's Cap, Haunting Echoes, Grinning Totem and the
            // like search an OPPONENT's, which the definition leaves out).
            Rx(@"search target player's library for up to three cards with flashback and put them into that player's graveyard"),
        ];

        /// <summary>A land search is Ramp or ManaFixing — the ruling this tag was
        /// written around, and the only reason the wide rule above is safe. The
        /// word boundary is what keeps "a NONLAND permanent card" out, and
        /// <see cref="SearchesForSomethingElseToo"/> is what keeps Starfield
        /// Shepherd's "a basic Plains card OR a creature card" in.
        /// <para>ANY land was ruled out on 2026-11-08 ("terra mai Tutor") and
        /// is OVERTURNED for a land that may be nonbasic on 2026-11-10: see
        /// <see cref="SearchesForANonbasicLand"/>, which takes a line back from
        /// this veto. What stays here is the basic land, the basic land TYPE and
        /// (narrowed the same day) the nonbasic subtype and the exiled land.
        /// The subtype has to be followed by "card", or "a card named Command
        /// Tower" would read as one; Tower Winder is Tutor through the name
        /// either way.</para></summary>
        private static readonly Regex SearchesOnlyForALand = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,25}(?:basic |snow |nonbasic )*(?:\blands?\b|" + BasicLandType
            + "|" + NonbasicLandType + ")");

        // Only the subtypes some card in the store searches for: Desert, Cave and
        // Gate (Maze's End, unreviewed). Lair, Locus, Sphere, Urza's and the rest
        // were in the first draft and moved no card, so they are not here.
        private const string NonbasicLandType = @"\b(?:caves?|deserts?|gates?) cards?\b";

        /// <summary>A land that MAY BE NONBASIC is chosen, and is Tutor: ruled
        /// 2026-11-10 ("versione stretta"), overturning "terra mai Tutor" of
        /// 11-08 for these lands. "A land card" not qualified as basic (Elvish
        /// Reclaimer, Golos, Expedition Map, Primeval Titan, Elemental Teachings)
        /// finds a land with something of its own, so the player who searches
        /// chooses one. A BASIC land, a basic land TYPE ("an Island or Swamp
        /// card", the fetch wording, which also finds the typed duals) and "a land
        /// card WITH / OF EACH basic land type" (Boseiju's consolation, Gaea's
        /// Balance) stay Ramp or ManaFixing: they fix, and the choice is the
        /// colour. Measured before the code: 69 cards say it, 65 of them without
        /// the tag, 32 reviewed.
        /// <para>Narrowed the same day. A nonbasic
        /// SUBTYPE ("a Desert / Cave / Gate card") is OUT, ruled "escludere i tipi
        /// di terra definiti": the subtype is a pool as narrow as a basic type
        /// (4 reviewed untagged, Map the Frontier, Sand Scout; The
        /// Cave of Two Lovers, confirmed before the ruling, realigned). And a land
        /// the search EXILES is gained by nobody (Mana Severance, untagged;
        /// Strata Scythe and Trench Gorger say the same). Only for a
        /// land: a card tutored into exile stays Tutor (Beseech the Mirror,
        /// Foresight: 6 reviewed searches of your own library, all 6 tagged).</para>
        /// <para>Read 2026-11-10: "land cards THAT EACH HAVE a
        /// basic land type" is the same pool as "with a basic land type"
        /// (Slimefoot's Survey, Ramp and Filter by hand; the one card that says
        /// it).</para></summary>
        private static readonly Regex SearchesForANonbasicLand = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,60}?(?<!basic )(?<!snow )\blands? cards?\b"
            + @"(?! (?:with|of each|that each have) (?:a )?basic land type)(?!,? (?:and )?exile\b)");

        // "A creature OR LAND card" too: Analyze the Pollen searches for a basic
        // land, and "instead" for either once evidence is collected (2026-10-16).
        // Only what the SEARCH asks for, after "library … for": Nissa's
        // Pilgrimage's Spell mastery counts "instant and/or sorcery cards in
        // your graveyard" and searches for basic Forests alone (read 2026-11-25;
        // the one card the narrowing moved).
        private static readonly Regex SearchesForSomethingElseToo = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,80}?\b(?:creature|artifact|enchantment|instant|sorcery|planeswalker|equipment|battle"
            + @"|legendary|nonland permanent)(?: or land)? cards?\b");

        // "Search your library for a card NAMED Llanowar Sentinel" was vetoed for
        // half a day, on the evidence that five reviewed cards said it and none
        // was tagged. Ruled the other way on 2026-09-19: naming the card you want
        // is the purest form of this tag, whether it finds another copy of itself
        // (Llanowar Sentinel, Magitek Infantry, Tempest Hawk), a combo piece
        // (Kyscu Drake, Urborg Panther) or one of two payoffs (Dragonstorm
        // Forecaster, which was tagged and which the veto was costing). The five
        // were slips, and the veto is gone.
    }
}
