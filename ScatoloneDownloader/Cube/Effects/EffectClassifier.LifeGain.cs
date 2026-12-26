using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.LifeGain"/>: you gain life again and again, or a lot of
    /// it at once. What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/LifeGain.md; the comments here say only how each rule reads the text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Less than this, once, is the rider of a card played for something else.
        private const int LifeGainedOnce = 4;

        private static bool IsLifeGain(Card card, string text)
        {
            string withoutReminders = Parenthetical.Replace(text, string.Empty);

            return LastingLifelink.IsMatch(withoutReminders)
                || OtherLifeGain.IsMatch(withoutReminders)
                || withoutReminders.Split('\n').Any(line => GainsEnoughLife(card, line));
        }

        private static bool GainsEnoughLife(Card card, string line)
        {
            MatchCollection gains = YouGainLife.Matches(line);
            if (gains.Count == 0)
            {
                return false;
            }

            // The death of the card itself comes once, so it has to read as "this creature".
            string shortName = ShortName(card);
            string ownLine = shortName.Length == 0 ? line : line.Replace(shortName, "this creature", StringComparison.Ordinal);
            if (HappensAgain.IsMatch(ownLine) && !UsedUpByTheGain.IsMatch(ownLine))
            {
                return true;
            }

            return gains.Any(IsALotOfLife);
        }

        // An amount that grows with the game is taken for a lot (Congregate).
        private static bool IsALotOfLife(Match gain) =>
            !gain.Groups["amount"].Success
            || gain.Groups["each"].Success
            || int.Parse(gain.Groups["amount"].Value) >= LifeGainedOnce;

        // Not what an opponent gains for what they lost (Swords to Plowshares).
        private static readonly Regex YouGainLife = Rx(
            @"\b(?:you|target player)\b(?:(?!\b(?:opponent|controller) gains?\b)[^.\n]){0,110}?\bgains? "
            + @"(?:(?<amount>\d+) life|(?:x|twice x|half x|that much|three times x|x plus \d+) life|life equal)\b(?<each> for each)?");

        // A trigger that comes back, a loyalty ability that adds, an activation. The death of the card comes
        // once.
        private static readonly Regex HappensAgain = Rx(
            @"\bwhenever\b(?! this creature dies)|\bat the beginning of (?!the next|your next)|^\[?[+0]\d*\]?: "
            + @"|^[^\n."":]*(?:\{[^}\n]+\}|tap an untapped|discard|pay \d)[^\n."":]*: ");

        private static readonly Regex UsedUpByTheGain = Rx(
            @"^[^\n:""]*\b(?:sacrifice|exile) this\b[^\n:]*:|\bactivate only once\b|\bthis turn\b[^\n]*\bwhenever\b|\bwhenever\b[^\n]*\bthis turn, you gain\b");

        // Printed or given for good (Vampire Nighthawk, Basilisk Collar). Not for a turn, and not a small
        // token's (Queen's Commission).
        private static readonly Regex LastingLifelink = Rx(
            @"^(?:[\w ,—-]*, )?lifelink\b"
            + @"|(?<!\b(?:until end of turn|create|blocked by this creature)\b[^.\n]*)\b(?:has|have|gains?|and) (?:[\w ,]*, |[\w ]* and )?lifelink\b"
            + @"(?![^.\n]*\b(?:until end of turn|this turn)\b)", RegexOptions.Multiline);

        private static readonly Regex OtherLifeGain = Rx(
            // The drain of extort is written in its reminder text alone.
            @"\bextort\b"
            // The lifelink of a big token counts like a creature's, if it stays (Mechtitan Core).
            + @"|\bcreate\b[^.\n]*\b(?:[3-9]|\d\d+)/\d+\b[^./\n]*\blifelink\b(?![^\n]*\bnext end step\b)"
            + @"|\bdouble (?:your|target player's) life total\b"
            + @"|\bany number of target players each gain\b"
            + @"|\byou gain life and draw cards equal to\b"
            // The gain goes to whoever controls the source, which is yours (Essence Sliver).
            + @"|\bwhenever (?:this creature|a sliver) deals damage, its controller gains that much life\b");
    }
}
