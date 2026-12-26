using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// How a card's own name is told from the creature types it mentions, and an ability only a commander
    /// gets. Several tags read these. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // No cube game has a commander.
        private static readonly Regex GivenToTheCommander = Rx(@"\bcommander creatures you own have\b");

        private const string Itself = "this permanent";

        private static readonly Regex OwnKindReference = Rx(
            @"\bthis (?:creature|artifact|enchantment|land|token|vehicle|equipment|aura|card|saga|spacecraft)\b");

        /// <summary>The text with every way the card calls itself, on either face, written as
        /// <see cref="Itself"/>.</summary>
        private static string WithItselfNamed(Card card, string text)
        {
            foreach (string face in (card.Name ?? string.Empty).Split(" // ", StringSplitOptions.RemoveEmptyEntries))
            {
                string beforeComma = face.Split(',')[0];
                text = text.Replace(face, Itself, StringComparison.Ordinal).Replace(beforeComma, Itself, StringComparison.Ordinal);
                text = text.Replace(LegendWithNoComma.Replace(beforeComma, "${first}"), Itself, StringComparison.Ordinal);
            }

            return OwnKindReference.Replace(text, Itself);
        }

        // Case-sensitive: a creature type is told by its capital letter. The words left out are the subtypes
        // and the resource tokens that are no tribe, and what can open a sentence.
        private static readonly Regex PossibleTribe = new(
            @"(?<![\w-])(?!(?:Clue|Food|Treasure|Blood|Junk|Map|Powerstone|Equipment|Aura|Vehicle|Curse|Saga"
            + @"|Desert|If|When|Whenever|Then|Each|The|Draw|Create|For)s?\b)(?<type>[A-Z][\w']+)",
            RegexOptions.CultureInvariant);

        /// <summary>Whether the words ask for a creature type the card does not make itself. The tokens it
        /// makes are no help to a nontoken member (Siege Veteran).</summary>
        private static bool NamesATribe(string words, string text)
        {
            MatchCollection types = PossibleTribe.Matches(words);

            return types.Count > 0
                && (words.Contains("nontoken", StringComparison.Ordinal) || !types.Any(type => MakesTheTribe(text, type.Groups["type"].Value)));
        }

        // By a token, a copy that is one (Preston, the Vanisher) or one more beside another (Chatterfang,
        // Squirrel General), or by turning a creature into one (Jenova, Ancient Calamity). To incubate is to
        // make a Phyrexian (Gift of Compleation).
        private static bool MakesTheTribe(string text, string type)
        {
            string one = OneOrMore(type);

            return Regex.IsMatch(text, @"\b[Cc]reates?\b[^.\n]*\b" + one + @"\b[^.\n]*\btokens?\b|\bbecomes an? " + one + @" in addition\b"
                + @"|\b[Cc]reates? [^.\n]*\btokens? that's a copy\b[^.\n]*\bexcept\b[^.\n]*\b" + one + @"\b"
                + @"|\b" + one + @"\b[^.\n]*\btokens are created\b")
                || (type == "Phyrexian" && Incubates.IsMatch(text));
        }

        // Elf and Elves.
        private static string OneOrMore(string type) =>
            type.EndsWith("ves", StringComparison.Ordinal)
                ? Regex.Escape(type[..^3]) + "(?:f|ves)"
                : Regex.Escape(type.TrimEnd('s')) + "s?";
    }
}
