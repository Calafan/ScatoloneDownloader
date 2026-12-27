using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.DeathAffinity"/>: the card pays you when other
    /// permanents die or are sacrificed. What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/DeathAffinity.md; the comments here say only how each rule reads the text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsDeathAffinity(Card card, string text)
        {
            string rules = OnlyForATribe.Replace(WithItselfNamed(card, Parenthetical.Replace(text, string.Empty)), " ");
            rules = LossOfOneType.Replace(rules, " ");

            return !GivenToTheCommander.IsMatch(rules)
                && DeathAffinityPatterns.Any(pattern => pattern.Matches(rules).Any(death => !NamesATribe(death.Groups["who"].Value, rules)));
        }

        // The tribe is asked beside the death: of the dead creature (Avacyn's Collar, Oathkeeper), or as a
        // condition of the whole ability (Relic Vial). Case-sensitive: the type is told by its capital letter.
        private static readonly Regex OnlyForATribe = new(
            @"\b[Ww]hen(?:ever)? [^,\n]* dies, (?:[^.\n]* )?if it(?: was|'s) an? " + ACreatureType + @"[^\n]*"
            + @"|\bAs long as you control an? " + ACreatureType + @", [^\n]*", RegexOptions.CultureInvariant);

        // A Clue, a Treasure, a Desert, or a type the card makes itself (Writhing Chrysalis), also as an
        // artifact of yours that goes to the graveyard (Teysa, Opulent Oligarch). Case-sensitive: the type is
        // told by its capital letter.
        private static readonly Regex LossOfOneType = new(
            @"\b[Ss]acrificed? (?:an?|another|(?:one|three) or more) [A-Z][\w'-]+"
            + @"|\b[Ww]henever an? [A-Z][\w'-]+ you control is put into a graveyard\b", RegexOptions.CultureInvariant);

        // "This or another" included. The card's own death, or that of the creature it enchants, is not here.
        private const string AnotherPermanent =
            @"(?:(?:this permanent|enchanted creature|equipped creature)(?: enters)? or )?(?:an?|another|one or more|two or more|equipped)\b(?: nontoken,)?";

        // Not a creature this card killed, or marked.
        private const string NotItsOwnKill = @"(?:(?!\b(?:dealt damage|fought|blocking this|put onto)\b)[^.,\n:""])*?";

        private const string PutIntoAGraveyard =
            @"(?:is|are) put into (?:an?|a player's|your|an opponent's|its owner's|their owner's|the|their|their owners') graveyards? from (?:the battlefield|play)";

        /// <summary>The "who" of a pattern is checked for a creature type.</summary>
        private static readonly Regex[] DeathAffinityPatterns =
        [
            // Blood Artist, Grave Pact, Skullclamp.
            Rx(@"\b(?:whenever|when|each time) (?:this permanent enters or )?(?<who>" + AnotherPermanent + NotItsOwnKill + @") (?:(?:enters|attacks) or )?(?:dies?\b|"
                + PutIntoAGraveyard + ")"),
            // Mayhem Devil, Mazirek.
            Rx(@"\b(?:whenever|when|each time) (?:you create or|you|an opponent|another player|a player|one or more players) sacrifices? "
                + @"(?<who>(?:this permanent or )?(?:an?|another|one or more)\b(?![^.,\n]*\b(?:this way|while casting)\b)[^.,\n]*)"),
            Rx(@"\bis sacrificed\b(?! this way)"),
            // Morbid, and a count of the dead.
            Rx(@"(?<who>(?:[\w-]+ ){0,2}(?<!\b(?:no|that|the) )(?:creatures?|permanents?|artifacts?)(?: not named this permanent)?)"
                + @"(?: you controlled)?(?: that)? died\b(?! this way)"),
            Rx(@"\b(?:you(?:'ve| each|'ve each)? sacrificed|were sacrificed|(?<!can't be )sacrificed this turn)\b(?![^.,\n]*\bthis (?:way|cost)\b)"),
            // The dead of this turn come back (Faith's Reward). Not only exiled (Cry of the Carnarium).
            Rx(@"\bgravestorm\b|(?<!\bwould be |\bexile all creature cards in all graveyards that were )\bput (?:there|into (?:a|your|their) graveyard) from the battlefield this turn\b"),
            // A whole team worth more dead than alive (Mikaeus, the Unhallowed).
            Rx(@"\b(?:creatures you control|each (?:other )?(?:nontoken )?creature(?: you control)?|other creatures you control)\b[^.\n""]{0,40}"
                + @"\b(?:have|has|gains?) (?:undying|persist|afterlife|""when(?:ever)? this permanent dies)"),
        ];
    }
}
