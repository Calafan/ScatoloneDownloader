using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.LandDestruction"/>. The rulings are in
    /// docs/ontology/LandDestruction.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>Whether some ONE line of the card really takes a land off the
        /// battlefield. Read line by line for the same reason Disenchant is. See
        /// <see cref="LandAlreadyInAGraveyard"/>, <see cref="AuraOnALand"/> and
        /// <see cref="DestroysYourOwnLand"/> for the card behind each veto.</summary>
        private static bool IsLandDestruction(string text) =>
            text.Split('\n').Any(AnswersALand);

        private static bool AnswersALand(string line) =>
            LandDestructionPatterns.Any(p => p.IsMatch(line))
            && !LandAlreadyInAGraveyard.IsMatch(line)
            && !AuraOnALand.IsMatch(line)
            && !DestroysYourOwnLand.IsMatch(line);

        // Three deliberate tightenings, each from a card that fooled a looser
        // version of these rules:
        //   \b before "land"   — "islandwalk" and "an Island" contain the
        //                        letters but not the word.
        //   {0,2} filler words — "destroy target Aura attached to a land"
        //                        (Pyramids) puts four words in between, and
        //                        it PROTECTS lands rather than killing them.
        //   a named victim     — "at the beginning of your upkeep, sacrifice
        //                        a land" (Serendib Djinn) is a drawback you
        //                        pay, not an effect you aim at someone.
        //
        // Widened 2026-09-19, where all 23 of the misses were: the land is
        // almost never alone in the sentence. It sits in a TYPE LIST
        // ("destroy target artifact, creature, or land" — Aftershock, Creeping
        // Mold, Amulet of Unmaking), or behind a count ("destroy UP TO ONE
        // target artifact, up to one target creature, and up to one target
        // land" — Boom Box), or beside a second target ("destroy target
        // creature AND target land" — Fumarole), and the {0,2} filler words
        // could not cross a comma to reach any of them. The mass form has the
        // same problem: "destroy all CREATURES AND lands" (Devastation).
        //
        // A BASIC LAND TYPE is a land by another name, and the only wording
        // Boil, Boiling Seas, Acid Rain and Reign of Chaos ever use. The \b
        // that keeps "islandwalk" out is still doing its job — the letters of
        // "land" inside "Island" have a word character in front of them.
        // Three shapes match the words and are not this tag; they are read line
        // by line in AnswersALand below.
        // them one line at a time, so a modal card is judged mode by mode.
        private static readonly Regex[] LandDestructionPatterns =
        [
            // Not "EXILE THIS CARD from your hand: target land gains …", a cost
            // paid with the card itself (Spara's Adjudicators, 2026-10-16).
            // Nor a "land CREATURE", which is a creature answered (Consuming Sinkhole).
            Rx(@"(?:destroy|exile)(?! this card)[^\n]{0,80}target [\w ,'\-]{0,30}\blands?\b(?! creature\b)"),
            // A NONBASIC land closes a longer list, "exile target creature,
            // Vehicle, or nonbasic land" (Ray of Ruin, 2026-10-15). Widening the
            // run above to 40 for every land was measured the same day and
            // reaches "the number of lands you control" (Lasyd Prowler) and
            // "other than basic land cards" (Haunting Echoes).
            Rx(@"(?:destroy|exile)[^\n]{0,80}target [\w ,'\-]{0,40}\bnonbasic lands?\b"),
            // …and a land at the end of a list of "up to one" targets too long
            // for the run of 80 (Chaotic Transformation's five, after
            // "and/or"; LandDestruction by hand, read 2026-10-30, 2 of 2 with
            // Boom Box).
            Rx(@"(?:destroy|exile) [^.\n]{0,160}\bup to one target land\b"),
            // Not "all other permanents EXCEPT FOR LANDS" (Elspeth Tirel) nor
            // "all Swamps YOU CONTROL" (Return of the Nightstalkers), 2026-10-16.
            // "All lands you control" was guarded the same way and moved no card
            // (Desolation Angel destroys them all when kicked), so it is not.
            Rx(@"(?:destroy|exile) (?:all|each)(?:(?!except\b)[\w ,'\-]){0,30}\blands?\b"),
            Rx(@"(?:destroy|exile) (?:up to \w+ |x |two |three |four |\d+ )?(?:all|each|target) "
                + @"[\w ,'\-]{0,20}" + BasicLandType + @"(?! you control)"),
            // Every sweep that takes the opponents' lands is this tag, whether or
            // not it says "land", ruled 2026-10-16 ("sì, sempre") on Balance
            // against Planetary Annihilation and Apocalypse against Jokulhaups:
            // all the PERMANENTS taken (Apocalypse, Upheaval, Worldfire, Urza's
            // Sylex), and a pile kept that may hold lands or IS lands, the rest
            // sacrificed (Balance, Cataclysm, Global Ruin, Balancing Act). Not
            // what a NAME, a COLOUR, a mana value or a chosen type picks (Wirefly
            // Hive, Wash Out, Celestial Kirin, Season of Gathering), and not a
            // pile of NONLAND permanents (Cataclysmic Gearhulk).
            Rx(@"(?:destroy|exile|return) all (?:other )?permanents\b"
                + @"(?! (?:you control|you own|of |with |named |attached |that ))"
                + @"(?![^.\n]{0,30}except for [^.\n]{0,40}\blands)"),
            Rx(@"\bchooses? (?![^.\n]*\bnonland\b)[^.\n]{0,100}?\b(?:lands?|permanents?)\b[^.\n]{0,120}?"
                + @"\bsacrifices? (?:the rest|all other permanents)"),
            // Lands handed back to their owners are as gone as destroyed ones:
            // Sunder, and Omen of Fire's Islands.
            Rx(@"return (?:all|each) (?:[\w-]+ )?(?:lands|" + BasicLandType + @")(?! you control)"
                + @"[^.\n]{0,30}to (?:their owners'|its owner's) hands?"),
            // "FOR EACH LAND, destroy that land unless any player pays 1 life"
            // (Cleansing) names its victim with a pronoun, anchored on the "each
            // land" in front of it; Erosion's "that land" is the Aura's, below.
            Rx(@"for each land[\w ,'\-]{0,20}destroy that land"),
            // An AURA that destroys the land it enchants is a Stone Rain on a
            // delay, ruled 2026-11-24 ("LandDestruction a tutte", Orcish Mine,
            // tagged, against Blight, Kudzu and Erosion, untagged on 09-04): when
            // the land is tapped (Blight, Kudzu), when the counters run out
            // (Orcish Mine), at your command (Pooling Venom), or unless its
            // controller pays every upkeep (Erosion, as Cleansing). All eight
            // cards in the store that say it enchant a land anybody may control,
            // so no "enchant land you control" guard stands beside it.
            Rx(@"\bdestroy enchanted land\b|\benchanted land becomes tapped, destroy it\b"
                + @"|\benchanted land's controller, destroy that land\b"),
            // The land tapped OUT OF TURN, destroyed: Price of Glory's "Whenever a
            // player taps a land for mana, if it's not that player's turn, destroy
            // that land" is a Blight on every land, LandDestruction by hand
            // 2026-12-10 (read 2026-12-12, 1 of 1 reviewed with this wording, as
            // 3 of 3 reviewed "destroy that land" are tagged: Cleansing, Erosion).
            Rx(@"\bwhenever a player taps a land for mana\b[^.\n]{0,60}, destroy that land\b"),
            // A land edict, with the clause that picks the victim in between:
            // "each player WHO TAPPED A LAND FOR MANA THIS TURN sacrifices a land
            // of their choice" (Desolation). Nature's Wrath names a basic type
            // where Desolation says "land".
            // The victim may close a TYPE LIST, "sacrifices all artifacts,
            // enchantments, and nonbasic lands" (Wave of Vitriol), but not as the
            // last of a CHOICE, "an artifact, creature, or land of their choice"
            // (Braids, Cabal Minion), which never has to be a land. And it may
            // follow a creature edict, "…, then sacrifices a land of their
            // choice" (Din of the Fireherd, Smallpox), 2026-10-16.
            // A COMPARISON names nobody as the victim, ruled 2026-11-03 on the
            // principle of 2026-09-15 (a tag is what the card aims at somebody,
            // never what it pays): Akuta, Born of Ash's "if you have more cards
            // in hand THAN each opponent, you may sacrifice a Swamp" pays its own
            // land. Own-land sacrifice is untagged on 66 of the 69 reviewed
            // cards that make it; the lookbehind keeps "than" off the subject.
            Rx(@"(?<!\bthan )(?:target (?:player|opponent)|each player|that player|each opponent)"
                + @"[\w ,'\-]{0,60}sacrifices? (?:[\w-]+,? ){0,5}(?<!\bor )(?:lands?\b|" + BasicLandType + @")"
                + @"|, then sacrifices (?:[\w-]+ ){0,3}(?:lands?\b|" + BasicLandType + @")"
                // The edict on whoever controls the creature that died, or on the
                // DEFENDING player, ruled 2026-12-23 (Burning Sands, Thresher
                // Beast). "MAY sacrifice a land" is the price of a copy (Chain of
                // Vapor) and does not fit.
                + @"|\b(?:that creature's controller|defending player) sacrifices an? land\b"),
            // Fallow Earth answers a land without destroying it — but the
            // destination has to be a library or a graveyard, because Tato Farmer
            // puts one ONTO THE BATTLEFIELD with almost the same words. Several
            // lands at once are the same answer, ruled 2026-12-23 (Plow Under).
            Rx(@"put (?:\w+ )?target land[\w ,'\-]{0,40}(?:on top of|into)[\w ,'\-]{0,25}(?:library|libraries|graveyard)"),
            // Ultimate Magic: Meteor names no target at all — "for each opponent,
            // choose an artifact or land that player controls. Destroy the chosen
            // permanents." The same clause is the last Disenchant miss.
            Rx(@"choose an? [\w ,'\-]{0,30}\blands?\b[^\n]{0,40}destroy the chosen"),
            // A land named by its CONTROLLER and no target: "for each player,
            // destroy up to one nonbasic land that player controls" (Krenko's
            // Buzzcrusher, 2026-10-16).
            Rx(@"(?:destroy|exile) (?:up to )?(?:a|an|one|two|three) (?:nonbasic |basic )?lands? "
                + @"(?:that player|target player|target opponent|an opponent|each opponent) controls"),
        ];

        /// <summary>A land card in a GRAVEYARD is fuel, not a target: Steward of
        /// the Harvest exiles three of them out of yours. The NUMBER of them is
        /// only a count, beside a land that is destroyed (Roiling Terrain).</summary>
        private static readonly Regex LandAlreadyInAGraveyard = Rx(
            @"(?<!\bnumber of )land cards? (?:from|in)[\w ,'\-]{0,25}graveyard");

        /// <summary>"Destroy target Aura attached to a land" PROTECTS the land —
        /// Savaen Elves and Pyramids, the same pair that fooled Disenchant.</summary>
        private static readonly Regex AuraOnALand = Rx(@"auras? attached to");

        /// <summary>Rats of Rath destroys "target artifact, creature, or land YOU
        /// CONTROL", which denies nobody anything.</summary>
        private static readonly Regex DestroysYourOwnLand = Rx(
            @"(?:destroy|exile)[^\n]{0,60}target[\w ,'\-]{0,40}you control");

        // A rebalance that hands basics back was excused here until 2026-10-16
        // (Natural Balance, on a line that destroys nothing). Overturned with the
        // sweeps: every sweep that takes the opponents' lands is this tag, and a
        // basic offered back is consolation (Wave of Vitriol, From the Ashes).
    }
}
