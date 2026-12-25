using System.Globalization;
using System.Text.RegularExpressions;

using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// How the text splits into abilities, and which of them come again. Several tags read these. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // /// <summary>The card with other text, to ask the tags of one ability, of its spell face (with that
        // face's /// type line) or of the text without a part.</summary>
        private sealed class OneAbility(Card card, string ability, string? typeLine = null) : Card(new JsonCard
        {
            Name = card.Name,
            Layout = card.Layout,
            ReleasedAt = card.ReleasedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            TypeLine = typeLine ?? card.TypeLine,
            OracleText = ability,
            Keywords = card.Keywords,
            ManaCost = card.ManaCost,
        });

        // An ability is a line, but a modal bullet belongs to the trigger that opens it (Parapet Thrasher),
        // and a die's table row to the roll (Delina, Wild Mage).
        private static readonly Regex DieRollRow = Rx(@"^\s*\d+(?:—\d+)? \|");

        private static IEnumerable<string> Abilities(string text)
        {
            List<string> abilities = [];
            foreach (string line in text.Split('\n'))
            {
                if ((line.TrimStart().StartsWith('•') || DieRollRow.IsMatch(line)) && abilities.Count > 0)
                {
                    abilities[^1] += "\n" + line;
                }
                else
                {
                    abilities.Add(line);
                }
            }

            return abilities;
        }

        // Reminder text explains a keyword; it is not an effect of the card.
        private static readonly Regex Parenthetical = Rx(@"\([^)\n]*\)");

        // An ability printed in quotes belongs to whoever is given it.
        private static readonly Regex Quoted = Rx("\"[^\"\\n]*\"");

        // Read loosely on purpose: the trigger word may follow an ability word or sit in a modal bullet.
        // Asked of one ability, never of the whole card, whose trigger word may belong to another line
        // (Equilibrium Adept).
        private static readonly Regex RepeatableWording = Rx(
            @"\bwhenever\b|at the beginning of|^[^\n:]{1,70}:", RegexOptions.Multiline);

        private static readonly Regex RecurringTrigger = Rx(@"\bwhenever\b|\bat the beginning of\b");

        private static readonly Regex SeveralChapters = Rx(@"^[ivx]+(?:, [ivx]+)+ —", RegexOptions.Multiline);

        // It fires once (Rukh Egg).
        private static readonly Regex DelayedOnce = Rx(@"at the beginning of (?:the|your) next [\w ]{0,20}");

        // A chapter with several numbers comes again (Rediscover the Way).
        private static bool AbilityRepeats(string ability)
        {
            string asked = DelayedOnce.Replace(ability, " ");

            return RepeatableWording.IsMatch(asked) || SeveralChapters.IsMatch(asked);
        }

        // Once it succeeds the permanent is something else, so it runs once (Sidequest: Catch a Fish).
        private static readonly Regex TransformsItselfAway = Rx(
            @"transforms? this (?:enchantment|artifact|creature|permanent|land)");

        private static readonly Regex EntersTrigger = Rx(@"^when [^,\n]{1,60}\benters\b");

        private static readonly Regex LoyaltyCost = Rx(@"^\[?[+−-]?[\dx]+\]?:");

        private static readonly Regex EncoreKeyword = Rx(@"^encore\b", RegexOptions.Multiline);

        private static readonly Regex UnearthKeyword = Rx(@"^unearth\b", RegexOptions.Multiline);

        // Times the card enters. Encore makes a copy for each opponent, two in 2v2. The reminders name both
        // keywords again.
        private static int EntriesOf(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            return 1 + (UnearthKeyword.IsMatch(own) ? 1 : 0) + (EncoreKeyword.IsMatch(own) ? 2 : 0);
        }
    }
}
