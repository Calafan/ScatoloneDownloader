using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.LandDestruction"/>: a land that may be somebody
    /// else's leaves the battlefield because of your card.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/LandDestruction.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked one line at a time, so a modal card is judged mode by mode.
        private static bool IsLandDestruction(string text) =>
            text.Split('\n').Any(AnswersALand);

        private static bool AnswersALand(string line) =>
            LandDestructionPatterns.Any(p => p.IsMatch(line))
            && !LandAlreadyInAGraveyard.IsMatch(line)
            && !AuraOnALand.IsMatch(line)
            && !DestroysYourOwnLand.IsMatch(line);

        // "\b" before "land" keeps out "islandwalk"; the basic land types are lands by another name.
        private static readonly Regex[] LandDestructionPatterns =
        [
            // A target, on its own or in a list of types (Creeping Mold). Not "exile this card from your
            // hand", a cost (Spara's Adjudicators), nor a land creature (Consuming Sinkhole).
            Rx(@"(?:destroy|exile)(?! this card)[^\n]{0,80}target [\w ,'\-]{0,30}\blands?\b(?! creature\b)"),
            // "Nonbasic land" at the end of a longer list (Ray of Ruin). The longer run is only for
            // this noun: with any land it reaches "the number of lands you control".
            Rx(@"(?:destroy|exile)[^\n]{0,80}target [\w ,'\-]{0,40}\bnonbasic lands?\b"),
            // The end of a list of "up to one" targets (Chaotic Transformation).
            Rx(@"(?:destroy|exile) [^.\n]{0,160}\bup to one target land\b"),
            // All of them (Armageddon). Not "except for lands" (Elspeth Tirel).
            Rx(@"(?:destroy|exile) (?:all|each)(?:(?!except\b)[\w ,'\-]){0,30}\blands?\b"),
            // By basic land type (Boil). Not your own (Return of the Nightstalkers).
            Rx(@"(?:destroy|exile) (?:up to \w+ |x |two |three |four |\d+ )?(?:all|each|target) "
                + @"[\w ,'\-]{0,20}" + BasicLandType + @"(?! you control)"),
            // All the permanents, though it never says "land" (Apocalypse, Upheaval). Not the ones
            // picked by a name, a colour or a mana value (Wash Out).
            Rx(@"(?:destroy|exile|return) all (?:other )?permanents\b"
                + @"(?! (?:you control|you own|of |with |named |attached |that ))"
                + @"(?![^.\n]{0,30}except for [^.\n]{0,40}\blands)"),
            // A pile kept and the rest sacrificed (Balance). Not a pile of nonland permanents
            // (Cataclysmic Gearhulk).
            Rx(@"\bchooses? (?![^.\n]*\bnonland\b)[^.\n]{0,100}?\b(?:lands?|permanents?)\b[^.\n]{0,120}?"
                + @"\bsacrifices? (?:the rest|all other permanents)"),
            // All of them back in hand (Sunder). One land back in hand is only tempo.
            Rx(@"return (?:all|each) (?:[\w-]+ )?(?:lands|" + BasicLandType + @")(?! you control)"
                + @"[^.\n]{0,30}to (?:their owners'|its owner's) hands?"),
            // "For each land, destroy that land unless…" (Cleansing).
            Rx(@"for each land[\w ,'\-]{0,20}destroy that land"),
            // An Aura that destroys the land it is on (Blight, Orcish Mine, Erosion).
            Rx(@"\bdestroy enchanted land\b|\benchanted land becomes tapped, destroy it\b"
                + @"|\benchanted land's controller, destroy that land\b"),
            // The same on every land (Price of Glory).
            Rx(@"\bwhenever a player taps a land for mana\b[^.\n]{0,60}, destroy that land\b"),
            // An edict, the clause that picks the victim in between (Desolation), or after a creature
            // edict (Smallpox), or one permanent of each type (Catch // Release). Not a land that closes a choice of types (Braids, Cabal Minion), nor a
            // comparison, "more cards than each opponent, you may sacrifice" (Akuta, Born of Ash).
            Rx(@"(?<!\bthan )(?:target (?:player|opponent)|each player|that player|each opponent)"
                + @"[\w ,'\-]{0,60}sacrifices? (?:[\w-]+,? ){0,7}(?<!\bor )(?:lands?\b|" + BasicLandType + @")"
                + @"|, then sacrifices (?:[\w-]+ ){0,3}(?:lands?\b|" + BasicLandType + @")"
                // Not "may sacrifice a land", the price of a copy (Chain of Vapor).
                + @"|\b(?:that creature's controller|defending player) sacrifices an? land\b"),
            // Put into the library or the graveyard (Plow Under). The place has to be named: Tato
            // Farmer puts a land onto the battlefield.
            Rx(@"put (?:\w+ )?target land[\w ,'\-]{0,40}(?:on top of|into)[\w ,'\-]{0,25}(?:library|libraries|graveyard)"),
            // Chosen without a target (Ultimate Magic: Meteor).
            Rx(@"choose an? [\w ,'\-]{0,30}\blands?\b[^\n]{0,40}destroy the chosen"),
            // Counted by its controller, without a target (Krenko's Buzzcrusher).
            Rx(@"(?:destroy|exile) (?:up to )?(?:a|an|one|two|three) (?:nonbasic |basic )?lands? "
                + @"(?:that player|target player|target opponent|an opponent|each opponent) controls"),
        ];

        // A land card in a graveyard is fuel (Steward of the Harvest); the number of them is only a
        // count, beside a land that is destroyed (Roiling Terrain).
        private static readonly Regex LandAlreadyInAGraveyard = Rx(
            @"(?<!\bnumber of )land cards? (?:from|in)[\w ,'\-]{0,25}graveyard");

        // Destroying an Aura attached to a land protects the land (Savaen Elves).
        private static readonly Regex AuraOnALand = Rx(@"auras? attached to");

        // Your own land denies nobody anything (Rats of Rath).
        private static readonly Regex DestroysYourOwnLand = Rx(
            @"(?:destroy|exile)[^\n]{0,60}target[\w ,'\-]{0,40}you control");
    }
}
