using System.Text.RegularExpressions;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="Mtg.CardEffect.ExtraTurn"/>: one more turn, or one more combat. What
    /// counts and what does not, with the cards that settled it, is in docs/ontology/ExtraTurn.md; the comments
    /// here say only how each rule reads the text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsExtraTurn(string text)
        {
            string withoutReminders = Parenthetical.Replace(text, string.Empty);

            return ExtraTurnPatterns.Any(pattern => pattern.IsMatch(withoutReminders));
        }

        private static readonly Regex[] ExtraTurnPatterns =
        [
            // Not the turn an opponent takes for it (Emrakul, the Promised End), nor one only a tribe earns.
            Rx(@"(?<!\b(?:opponent|that player|the player who exiled[^.\n]*) |\bcontrol a whale\b[^.\n]*)\btakes? (?:an|two|x) extra turns?\b"),
            // Not a combat that cannot hit whoever it is given against (Illusionist's Gambit, Take the Bait).
            Rx(@"(?<!\bgoad them\b[^\n]*)\badditional combat phases?\b(?![^\n]*\bcan't attack you\b)"),
        ];
    }
}
