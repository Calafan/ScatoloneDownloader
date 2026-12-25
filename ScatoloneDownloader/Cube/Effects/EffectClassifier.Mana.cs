using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The mana wordings that <see cref="CardEffect.Ramp"/> and <see cref="CardEffect.ManaFixing"/> both
    /// read. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The one land shape that IS Ramp, ruled 2026-09-15. A land tapping for
        // its own single mana is just a land, but Ancient Tomb and Mishra's
        // Workshop produce more than they cost EVERY turn. (The Karoo lands were
        // read here until 2026-10-13, when the 09-30 ruling was coded — see
        // LandThatDoesNotGainEveryTurn.) The "{T}, Sacrifice this land: Add
        // {R}{R}" family is deliberately NOT caught — it spends itself for
        // the extra mana once, which is why Dwarven Ruins and Ebon Stronghold
        // are hand-tagged as nothing while Crystal Vein is not.
        //
        // Three more shapes of the same land, read 2026-09-29, each a reviewed
        // land tagged Ramp and never proposed: the two-mana tap behind an
        // ability word (Muraganda Raceway's "Max speed —"); a STATION land
        // that pays one mana for one per creature or artifact (Evendo, Uthros
        // — "12+ | {G}, {T}: Add {G} for each …"); and a land that pays for an
        // AMOUNT counted by the board (Three Tree City). And, ruled 2026-10-13,
        // "X mana of any one color" counted on a land — Baldur's Gate for its
        // Gates, The Core for the permanents in your graveyard — which is Ramp
        // and ManaFixing both.
        private static readonly Regex LandTapsForMoreThanOne = Rx(
            @"^(?:[\w' ]+ — )?\{t\}: add \{[wubrgc]\}\{"
            + @"|^\d+\+ \| [^\n:]*: add \{[wubrgc]\} for each"
            + @"|^[^\n:]*\{t\}: (?:choose a colou?r\. )?add an amount of mana"
            + @"|^[^\n:]*\{t\}: add x mana of any one colou?r",
            RegexOptions.Multiline);

        // A transformed LAND FACE that taps for more than one is kept, as
        // well as one the rule above reads: Gold-Forge Garrison's "two mana
        // of any one color". Not asked of lands themselves — Lotus Vale gives
        // two lands for its three and is untagged (2026-10-15).
        private static readonly Regex LandFaceTapsForSeveral = Rx(
            @"^[^\n:]*\{t\}: add (?:two|three) mana of any one colou?r", RegexOptions.Multiline);

        // A card TYPED Treasure is a Treasure: its "{T}, Sacrifice this
        // artifact: Add one mana of any color" fixes once and ramps nothing.
        // Buried Treasure and Courier's Briefcase are ManaFixing alone by
        // hand, read 2026-10-15; Glittering Stockpile taps for {R} every turn
        // as well and stays Ramp, and the untyped Lotus Petal is Ramp alone.
        // A CREATURE typed Treasure too, ruled 2026-11-09 ("-Ramp +ManaFixing"):
        // Goldhound, the Treasure Dog, is one Treasure at a time, colour.
        private static readonly Regex TreasureItself = Rx(
            @"^\{t\}, sacrifice this (?:artifact|creature): add one mana of any colou?r\.?$", RegexOptions.Multiline);

        // The LAND FACE of a modal double-faced card is a land, whose mana is
        // just a land's: the four "you may pay 3 life, else it enters tapped"
        // backs the human reviewed on 2026-09-23/25 (Boggart Bog, Garden of
        // Freyalise, Hydroelectric Laboratory, Mystic Peak) were proposed Ramp
        // off the land's "{T}: Add" and none is tagged — 9 of the 10 reviewed
        // pay-3-life MDFCs are untagged, Witch Enchanter the one handed back.
        // The faces are joined by a newline with no marker, so the land face
        // is read from its first "this land enters" line down.
        // A TRANSFORMED land back is read from its "(Transforms from …)"
        // reminder down since 2026-10-15: the Ojer gods die into a Temple
        // that taps for one, and Ojer Axonil, Pakpatiq and Taq are untagged —
        // as every artifact or enchantment front with the same Temple back is
        // (Dowsing Device, The Everflowing Well, Twists and Turns).
        private static readonly Regex LandFaceStarts = Rx(
            @"^(?:as this land enters|this land enters tapped|\(transforms from)", RegexOptions.Multiline);

        // The lands a grant is handed to, and the one mana of a choice of
        // colours, shared by OneManaGrantedToLands (the whole quoted ability)
        // and ManaGrantedToLands (anywhere on the line).
        private const string LandsGranted =
            @"(?:\blands? you control have|\ball lands have|\benchanted land has|\btarget land gains)";

        private const string OneManaOfAChoice =
            @"(?:one mana of any colou?r|\{[wubrg]\}(?:, \{[wubrg]\})*,? or \{[wubrg]\})";

        // …but a Treasure a created TOKEN makes is the token's, ruled 2026-09-29
        // on There and Back Again ("non crea Treasure ma li crea il token che
        // viene creato solo quando muore"): Smaug's fourteen Treasures are
        // Smaug's, as a token's damage and a token's drain already were (Burn,
        // see DamageFromSomethingItMade). The quotes of a token created "with"
        // an ability are blanked before either Treasure question is asked.
        // Three cards in the store are written this way — There and Back
        // Again, Fable of the Mirror-Breaker, Diabolical Salvation — and none
        // makes a Treasure outside the token's quotes.
        private static readonly Regex TreasureATokenMakes = Rx(
            @"\btokens? with [^""\n]{0,60}""[^""]*\btreasure\b[^""]*""");

        // A Treasure handed to SOMEBODY ELSE is their mana, not yours: An
        // Offer You Can't Refuse ("Its controller creates two Treasure
        // tokens"), Erestor of the Council ("each opponent who voted … creates
        // a Treasure token") and Blooming Blast's gift, all three without
        // Ramp or ManaFixing by hand, read 2026-10-15 — the Lander's reading
        // (LandForSomebodyElse). "You and target opponent each create" is
        // yours too, and Gonti's "that player" is whoever casts your stolen
        // cards; neither is here. The reminder that follows goes with it.
        // "Target opponent creates X Treasure tokens, where X is …" too (Vazi,
        // Keen Negotiator, CardAdvantage and Buff by hand, read 2026-10-24).
        // "AN opponent creates two Treasure tokens" too (Ingenious Mastery,
        // CardAdvantage alone by hand, read 2026-11-12).
        private static readonly Regex TreasureForSomebodyElse = Rx(
            @"(?:\bits controller|\beach opponent [^.,\n]{0,50}?) creates? [^.\n]{0,20}\btreasure tokens?\.(?: \([^)\n]*\))?"
            + @"|\b(?:target|an) opponent creates [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?"
            + @"|\bgift an? treasure\b(?: \([^)\n]*\))?"
            // A sentence that opens "They create a Treasure token" hands it to the
            // opponent the sentence before it named (Vraska, the Cutting Glare:
            // "destroy target permanent an opponent controls. They create a
            // Treasure token.", RemovePermanent alone by hand 12-09, ruled
            // 2026-12-12). Only a sentence of its own: Pain Distributor's ", they
            // create" is the player who cast the spell, each player's, and is
            // ManaFixing by hand.
            + @"|(?<=\. )they create [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?");

        // Mana that costs mana converts colour, it does not add any — unless it
        // hands back more than it took. See EveryManaAbilityIsPaidAndPoor.
        //
        // The cost is any MANA symbol, generic or coloured: Fire Sprites asks
        // {G} for its {R} and is the plainest card in the family, so a pattern
        // that only read {2} would have missed the whole point. {X} is mana
        // too, read 2026-10-13: Wizard's Rockets pays X for X in any
        // combination of colours, and is ManaFixing alone by hand.
        // Two for {2} is not more: Guild Globe's "{2}, {T}, Sacrifice this
        // artifact: Add two mana of different colors" is ManaFixing alone by
        // hand (read 2026-10-30, the only reviewed card paying {2} for two).
        // "{B} for each" is X written another way, read 2026-12-08 with
        // LandCountsTheBoard: Cabal Coffers and Magus of the Coffers, whose one
        // mana ability is "{2}, {T}: Add {B} for each Swamp you control"
        // (unreviewed); the paid station lines of Evendo and Uthros are Ramp by
        // hand.
        private static readonly Regex PaidManaAbility = Rx(
            @"^[^\n:]*\{[\dwubrgx]\}[^\n:]*: add ", RegexOptions.Multiline);

        // Swapping ONE land for ONE land moves no mana: Renewal sacrifices a
        // land to fetch a land and was hand-tagged ManaFixing alone. The count
        // is the whole test — Harrow pays one land for TWO and is Ramp, so a
        // veto that only read the cost would have thrown it out.
        //
        // The Lander token is NOT in this family and is deliberately left alone:
        // it fetches a real land onto the battlefield, and the 17 reviewed cards
        // that make one are all hand-tagged Ramp. Blanking the token's reminder
        // text was tried on 2026-09-18 and lost every one of them.
        //
        // The swap is the colour, though: Renewal's one land for one is
        // ManaFixing, read as such 2026-10-15.
        // …and a land sacrificed by an ACTIVATION for one land (Elvish Reclaimer,
        // Tutor and ManaFixing by hand, read 2026-10-24).
        // Any land card, by a spell as by an activation (Crop Rotation, keeping
        // Tutor; 2026-12-20), and five lands for one of each basic type
        // (Gaea's Balance, 2026-12-13) fix the same way.
        private static readonly Regex PaysALandForTheLand = Rx(
            @"as an additional cost to cast this spell, sacrifice a land"
            + @"[\s\S]{0,140}search your library for an? (?:basic )?land card"
            + @"|\bsacrifice an? land: search your library for an? (?:basic )?land card, put it onto the battlefield"
            + @"|\bsacrifice five lands\.\s*search your library for a land card of each basic land type");

        /// <summary>True when the card is TYPED Treasure. See TreasureItself.</summary>
        private static bool IsATreasure(Card card) =>
            (card.TypeLine ?? string.Empty).Contains("Treasure", StringComparison.OrdinalIgnoreCase);

        /// <summary>The card's text without the LAND FACE of a double-faced
        /// card whose back is a land and whose front is not — modal, or since
        /// 2026-10-15 transformed. See LandFaceStarts.</summary>
        private static string WithoutALandFace(Card card, string text)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            if (faces.Length < 2 || !faces[1].Contains("Land", StringComparison.Ordinal)
                || faces[0].Contains("Land", StringComparison.Ordinal))
            {
                return text;
            }

            // A land face that taps for MORE than one stays: The Core, Ramp and
            // ManaFixing by the 2026-10-13 ruling, and Gold-Forge Garrison.
            Match land = LandFaceStarts.Match(text);
            if (!land.Success)
            {
                return text;
            }

            string face = text[land.Index..];
            return LandTapsForMoreThanOne.IsMatch(face) || LandFaceTapsForSeveral.IsMatch(face) ? text : text[..land.Index];
        }
    }
}
