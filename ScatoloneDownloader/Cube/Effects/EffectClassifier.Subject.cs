using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Whom an effect lands on: the card itself, or somebody else. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Older cards write their name instead, which AimsOnlyAtItself asks apart.
        private static readonly Regex SelfReference = Rx(
            @"\bthis (?:creature|permanent|card|artifact|enchantment|land|token|spell|planeswalker|vehicle|equipment)\b");

        // Something is being given the ability, even when the subject is no word we know.
        private static readonly Regex GrantVerb = Rx(@"\b(?:gains?|have|has|becomes?)\b");

        // What a trigger watches, or an "as long as" asks, is not what the effect lands on (Hungry
        // Ridgewolf).
        private static readonly Regex TriggerClause = Rx(
            @"(?:whenever|when|at the beginning of|as long as)\b[^,\n]{0,160},");

        // "All abilities" names nobody (Monument to Perfection). "That creature" and the like point back at
        // the sentence before (Reckless Velocitaur). "Attacking" has to modify a noun: alone it is often
        // the card's own state.
        private static readonly Regex Beneficiary = Rx(
            @"\b(?:target|another|other|each|all(?! abilities\b)|enchanted|equipped|chosen|type of your choice|"
            + @"that (?:creature|permanent|player|token|card|mount|vehicle|equipment|aura|land"
            + @"|artifact|enchantment|planeswalker|\w+ or \w+)|"
            + @"(?:attacking|blocking) (?:[\w-]+ ){0,3}(?:creatures?|permanents?|tokens?)|"
            + @"(?!(?:as|if|unless|while|when|whenever|though|although|because|that|and|or|but|long)\b)\w+ you control)\b");

        private static readonly Regex ItOpensTheSentence = Rx(@"^\s*it\b");

        // In "deals 2 damage to target player and gains indestructible" the target gains nothing (Ellie,
        // Vengeful Hunter).
        private static readonly Regex DamageRecipientBeforeAGrant =
            Rx(@"\bdamage to (?:up to \w+ )?(?:target|any|each|another)\b[^.:;\n]*?(?=\band (?:gains?|gets?)\b)");

        private static readonly Regex HeOrSheOpensTheSentence = Rx(@"^\s*(?:he|she)\b");

        // Every match lands on the card, judged by the subject written in front of it on the same line. When
        // no subject is found, bareIsSelf decides: "Ward {2}" is the card's own, while a pump always names
        // who gets it.
        private static bool AimsOnlyAtItself(string text, Regex[] patterns, Card card, bool bareIsSelf)
        {
            string ownName = ShortName(card);
            bool sawSelf = false;

            foreach (Regex pattern in patterns)
            {
                foreach (Match match in pattern.Matches(text))
                {
                    int lineStart = text.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                    int from = Math.Max(lineStart, match.Index - 240);
                    string before = text.Substring(from, match.Index - from);

                    // Only the effect's own clause: a cost names creatures too ("Tap an untapped creature you
                    // control: This creature gets +1/+1").
                    int clause = Math.Max(before.LastIndexOf(':'), before.LastIndexOf(". ", StringComparison.Ordinal));
                    string previous = clause >= 0 ? before[..clause] : string.Empty;
                    if (clause >= 0)
                    {
                        before = before[(clause + 1)..];
                    }

                    // "It" opening the sentence is what the sentence before was about, without its cost
                    // (Pristine Skywise, Trench Behemoth).
                    string sentenceBefore = previous[(Math.Max(previous.LastIndexOf(". ", StringComparison.Ordinal),
                        previous.LastIndexOf(':')) + 1)..];
                    bool sentenceBeforeIsAboutItself = SelfReference.IsMatch(sentenceBefore)
                        || (ownName.Length > 0 && sentenceBefore.Contains(ownName, StringComparison.OrdinalIgnoreCase));

                    if (ItOpensTheSentence.IsMatch(before)
                        && sentenceBeforeIsAboutItself
                        && !Beneficiary.IsMatch(sentenceBefore))
                    {
                        sawSelf = true;
                        continue;
                    }

                    // Only a legendary character is written so, about itself (Miles Morales).
                    if (HeOrSheOpensTheSentence.IsMatch(before))
                    {
                        sawSelf = true;
                        continue;
                    }

                    // The trigger is cut for the beneficiary and kept for the self-reference: "Whenever this
                    // creature attacks, it gets +1/+1" names the card only there.
                    string effectOnly = DamageRecipientBeforeAGrant.Replace(TriggerClause.Replace(before, " "), " ");

                    if (Beneficiary.IsMatch(effectOnly)
                        || Beneficiary.IsMatch(AfterCounterClause(text, match)))
                    {
                        return false;
                    }

                    if (SelfReference.IsMatch(before)
                        || (ownName.Length > 0 && before.Contains(ownName, StringComparison.OrdinalIgnoreCase)))
                    {
                        sawSelf = true;
                        continue;
                    }

                    if (GrantVerb.IsMatch(effectOnly) || !bareIsSelf)
                    {
                        return false;
                    }

                    sawSelf = true;
                }
            }

            return sawSelf;
        }

        // "An indestructible counter on target creature" names its beneficiary after the match. Only for a
        // counter: "for each other creature you control" is counted, not given anything.
        private static string AfterCounterClause(string text, Match match)
        {
            int start = match.Index + match.Length;
            int end = Math.Min(text.Length, start + 50);

            if (!text.AsSpan(start, end - start).StartsWith(" counter", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            for (int i = start; i < end; i++)
            {
                if (text[i] is '\n' or '(' or '.')
                {
                    return text.Substring(start, i - start);
                }
            }

            return text.Substring(start, end - start);
        }
    }
}
