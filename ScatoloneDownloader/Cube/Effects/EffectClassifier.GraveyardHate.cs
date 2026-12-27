using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.GraveyardHate"/>: a graveyard that can be another
    /// player's emptied, never filled or made useless. What counts and what does not, with the cards that
    /// settled it, is in docs/ontology/GraveyardHate.md; the comments here say only how each rule reads the
    /// text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsGraveyardHate(string text)
        {
            string withoutReminders = Parenthetical.Replace(text, string.Empty);

            return GraveyardHatePatterns.Any(p => p.IsMatch(withoutReminders));
        }

        private static readonly Regex[] GraveyardHatePatterns =
        [
            // Cards out of a graveyard that is not only yours (Scavenging Ooze). Not as a price the others may
            // pay (Carrion Rats), nor on the way back to the battlefield (Living Death).
            Rx(@"(?<!\binto )(?<!\b(?:any|each) player may )(?<!\bcontroller may )(?<!\bunless its controller )"
                + @"\bexiles? (?!it\b|[^.\n]{0,80}\binto\b)(?:(?!\bfrom (?:your|graveyards and)|\bwith that name\b)[^.\n:—]){0,160}?"
                + @"\b(?:from|in) (?:(?!your\b|instead)[\w',/ ]){0,60}\bgraveyards?\b(?!, then sacrifices)"),
            // The whole of it (Tormod's Crypt, Farewell).
            Rx(@"(?<!unless its controller )\bexiles? (?!it\b|[^.\n]{0,60}\b(?:from|into|in|instead)\b)"
                + @"(?:[\w',/ ]{0,60}\b(?:and|player's|players'|opponent's|opponents'|controller's|owner's|their|all|each)) graveyards?\b"),
            // The card is chosen first and leaves in the next sentence (Surgical Extraction, Agonizing Remorse,
            // Turn the Earth, Dreams of Steel and Oil).
            Rx(@"\bchoose (?:up to \w+ |any number of )?(?:target )?[\w ,]{0,40}cards? (?:from|in) (?:a|that player's|each) graveyards?\b(?: or hand)?[^\n]{0,60}\bexile (?:it|them)\b"),
            Rx(@"\bchoose target card in a graveyard other than a basic land card\b"),
            Rx(@"\bcard from it or a card from their graveyard\. exile\b|\bfrom their graveyard\. exile the chosen cards\b"),
            Rx(@"\bchoose (?:up to )?\w+ (?:target )?cards in (?:each graveyard|graveyards)\b"),
            Rx(@"\bcopy of any creature card in a graveyard\b[^\n]*\bexile that card\b"),
            // Exiled before it gets there, always (Leyline of the Void, Kalitas). Not one creature's death, nor
            // the deaths of one turn (Anger of the Gods).
            Rx(@"\bif (?:a nontoken|a|an|another|one or more) (?!spell cast this way)(?:(?!dealt damage|you control|this way|token)[^.\n]){0,100}"
                + @"\bwould (?:be put into (?:a|an opponent's|enchanted player's) graveyard(?: from anywhere)?|die)(?! this turn)"
                + @"[^.\n]{0,60}\b(?:exile (?:it|that card)|put on the bottom)\b"),
            // The same as a trigger (Planar Void, Patron of the Vein, Tinybones, Bauble Burglar). Not when the
            // cards exiled before go back there (Mimic Vat).
            Rx(@"\bwhenever (?:another|a creature) card is put into (?:a|an opponent's) graveyard from (?:anywhere|their library), exile that card\b"),
            Rx(@"\bwhenever (?:a|another) (?:nontoken )?creature (?:an opponent controls )?dies, (?:if [^,.\n]*, )?(?:you may )?exile (?:it|that card)\b"
                + @"(?![^\n]*\breturn each other card exiled with\b)"),
            Rx(@"\bwhenever an opponent discards a card, exile it from their graveyard\b"),
            Rx(@"\bcreature enchanted player controls dies, exile it\b"),
            Rx(@"\btarget [\w ]+ card from an opponent's graveyard\. copy\b"),
            Rx(@"\beach opponent chooses \w+ cards in their graveyard and exiles the rest\b"),
            // There and useless (Ground Seal, Yixlid Jailer, Ashes of the Abhorrent, Grafdigger's Cage).
            Rx(@"\bcards in graveyards (?:can't|lose all)\b"),
            Rx(@"\bcan't (?:cast spells|play lands or cast spells) from (?:their )?graveyards\b"),
            // Back into the library (Gaea's Blessing, Junktroller, Endless Detour). Not with the hands, which is
            // a new hand for everybody (Timetwister).
            Rx(@"\b(?:target|each) player (?:shuffles|puts) (?!their hand)[^.\n]{0,60}\bgraveyard\b[^.\n]{0,30}\blibrary\b"),
            Rx(@"\b(?:put|shuffle) [^.\n]{0,60}\b(?:from|in) (?:a|an opponent's|target player's|a single) graveyard (?!on top)"
                + @"[^.\n]{0,45}\b(?:bottom of|into)\b[^.\n]{0,25}\blibrar"),
            Rx(@"\bcard in a graveyard puts it on their choice of the top or bottom\b"),
        ];
    }
}
