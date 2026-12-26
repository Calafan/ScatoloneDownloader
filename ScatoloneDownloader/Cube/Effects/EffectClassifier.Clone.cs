using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Clone"/>: a copy of another permanent or card, on the
    /// battlefield. What counts and what does not, with the cards that settled it, is in docs/ontology/Clone.md;
    /// the comments here say only how each rule reads the text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsClone(Card card, string text)
        {
            string rules = WithItselfNamed(card, Parenthetical.Replace(text, string.Empty));
            if (GivenToTheCommander.IsMatch(rules))
            {
                return false;
            }

            return ClonePatterns.Any(pattern => pattern.Matches(rules).Any(copy => !NamesATribe(copy.Groups["who"].Value + " " + copy.Groups["what"].Value, rules)))
                || rules.Split('\n').Any(line => MakesATokenCopyOfAnother(line, rules));
        }

        private static bool MakesATokenCopyOfAnother(string line, string rules) =>
            TokenCopy.Matches(line).Any(copy => !CopiesItself(line, copy) && !CopiesAToken(line, copy) && !CopiesATribe(line, copy, rules));

        // Named in the copy itself (Esika's Chariot), or before it (Ocelot Pride).
        private static bool CopiesAToken(string line, Match copy) =>
            JustAToken.IsMatch(copy.Groups["what"].Value) || EachToken.IsMatch(line.Substring(0, copy.Index));

        // "It" is the card when the card's own arrival or death makes the token (Vaultborn Tyrant), and
        // whatever was chosen or came in otherwise (Flameshadow Conjuring).
        private static bool CopiesItself(string line, Match copy)
        {
            string what = copy.Groups["what"].Value;

            return what.StartsWith(Itself, StringComparison.Ordinal)
                || (JustIt.IsMatch(what) && TriggeredByItself.IsMatch(line.Substring(0, copy.Index + copy.Length)));
        }

        private static bool CopiesATribe(string line, Match copy, string rules)
        {
            string what = copy.Groups["what"].Value;
            if (!JustIt.IsMatch(what))
            {
                return PossibleTribe.IsMatch(what);
            }

            string before = line.Substring(0, copy.Groups["what"].Index);
            return TribeCopied.Matches(before).Any(type => NamesATribe(type.Value, rules));
        }

        private static readonly Regex JustAToken = Rx(@"\btoken\b");

        private static readonly Regex EachToken = Rx(
            @"\b(?:for each|if that|whenever (?:a|one or more)|choose any number of) (?:\w+ )?tokens?\b");

        private static readonly Regex JustIt = Rx(@"^(?:it|them|that creature|the sacrificed creature)\b");

        private static readonly Regex TriggeredByItself = Rx(
            @"\bwhen(?:ever)? this permanent (?:dies|enters?|attacks|evolves)(?:,| and)(?![^\n]*\b(?:choose|exile|target|for each)\b)"
            + @"|\bwhen you cast this spell(?![^\n]*choose)|\bcast, target opponent creates\b");

        // Case-sensitive: the type is told by its capital letter.
        private static readonly Regex TribeCopied = new(
            @"(?<=\b(?:nontoken|target|[Ss]acrifice another) )" + ACreatureType, RegexOptions.CultureInvariant);

        private static readonly Regex TokenCopy = Rx(
            @"\bcreates? [^.\n]*\btokens?\b[^.\n]{0,90}?\b(?:a copy|copies) of (?<what>[^.,\n]*)");

        /// <summary>The "who" and the "what" of a pattern are checked for a creature type.</summary>
        private static readonly Regex[] ClonePatterns =
        [
            // Clone, Sculpting Steel, and what makes another card enter as a copy.
            Rx(@"\benters?\b[^.\n]{0,60}? as (?:a copy|copies) of (?!this permanent|the original)(?<what>[^.,\n]*)"),
            // Also for one turn (Mirrorweave). Not only the members of a tribe (Absorb Identity).
            Rx(@"(?:(?<who>(?-i:" + ACreatureType + @")) you control\b[^.\n]*?|\bfor a (?<who>(?-i:" + ACreatureType + @"))[^\n]*?)?(?<!\btokens? that )"
                + @"\b(?:becomes?|is|are) (?:a copy|copies) of (?!this permanent|that token\b|the original|it instead)(?<what>[^.,\n""]*)"),
            // The copying is lent to another creature (Blade of Selves, Mirage Phalanx).
            Rx(@"\b(?:has|have|gains?)\b(?<!\b(?:elemental you control|sliver creature card)\b[^.\n]*)"
                + @"[^.""\n]{0,30}\b(?:myriad|encore|embalm|eternalize|offspring)\b"),
            Rx(@"\b(?:enchanted|equipped|target|each of those) creatures?\b[^.""\n]*\b(?:has|have|gains?)\b[^""\n]*""[^""\n]*\bcop(?:y|ies) of this permanent\b"),
        ];
    }
}
