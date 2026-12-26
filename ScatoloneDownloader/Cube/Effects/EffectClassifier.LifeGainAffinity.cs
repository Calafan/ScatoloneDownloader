using System.Text.RegularExpressions;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="Mtg.CardEffect.LifeGainAffinity"/>: the card pays you for gaining
    /// life. What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/LifeGainAffinity.md; the comments here say only how each rule reads the text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsLifeGainAffinity(string text)
        {
            string withoutReminders = Parenthetical.Replace(text, string.Empty);

            return LifeGainAffinityPatterns.Any(pattern => pattern.IsMatch(withoutReminders));
        }

        private static readonly Regex[] LifeGainAffinityPatterns =
        [
            // Each time you gain life, or if you did, or instead of it (Ajani's Pridemate, Resplendent Angel,
            // Boon Reflection).
            Rx(@"\b(?:whenever|when|each time|if|unless|as long as) (?:you|your team)(?:'ve|'d| would| have)? gain(?:ed)?"
                + @"(?: or (?:lose|lost))?(?: \w+ or more)? life\b(?! this way)"),
            Rx(@"\byou(?:'ve)? gained(?: \d+ or more)? life this turn\b"),
            Rx(@"\bcauses you to gain life\b"),
            // As much as you gained.
            Rx(@"\blife (?:you've |you |your team )gained\b"),
            // A life total nobody has without gaining some (Felidar Sovereign, Aetherflux Reservoir).
            Rx(@"\byou have (?:2[5-9]|[3-9]\d|\d{3}) or more life\b"),
            Rx(@"\blife more than your starting life total\b|\byour life total is greater than (?:or equal to )?your starting life total\b"),
            Rx(@"\bpay [5-9]\d life\b"),
        ];
    }
}
