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
        // The subjects that make an effect land on something OTHER than the card
        // writing it. Looked for in the text preceding a Buff/Protection match on
        // the same line — see Beneficiary and AimsOnlyAtItself.
        //
        // "<noun> you control" has to stay open-ended: the beneficiary is any
        // type line the card cares to name (Wizards, Merfolk, creature tokens,
        // permanents). The stop-word list is what keeps that from swallowing the
        // subordinate clause in "As long as you control an artifact, this
        // creature gets +2/+0", where the card is still only pumping itself.
        // The card talking about itself. Modern oracle text says "this creature";
        // older printings repeat the card's name, which is handled separately
        // because it is per-card data rather than a pattern.
        private static readonly Regex SelfReference = Rx(
            @"\bthis (?:creature|permanent|card|artifact|enchantment|land|token|spell|planeswalker|vehicle|equipment)\b");

        // "X gains hexproof", "creatures with power 2 or less have shroud": a
        // grant verb means SOMETHING is being given the ability, which is enough
        // to keep the tag even when the subject is not vocabulary we recognise.
        private static readonly Regex GrantVerb = Rx(@"\b(?:gains?|have|has|becomes?)\b");

        // A triggered ability's condition, up to the comma that ends it. What
        // the trigger WATCHES is never what the effect lands on, however much
        // it reads like a beneficiary. See AimsOnlyAtItself for why this is
        // stripped for one of that method's two questions and not the other.
        //
        // "AS LONG AS" is such a condition too (read 2026-11-05, Hungry
        // Ridgewolf: "As long as you control ANOTHER Wolf or Werewolf, this
        // creature gets +1/+0" was read as a pump for somebody else, and the
        // reviewed card is untagged by the self-pump ruling of 2026-09-18, "a
        // creature that pumps only itself has a stat line, not an effect").
        // The condition is stripped for the BENEFICIARY question only, so
        // "as long as enchanted creature is red, it gets" has no self-reference
        // in front of it and keeps its tag.
        private static readonly Regex TriggerClause = Rx(
            @"(?:whenever|when|at the beginning of|as long as)\b[^,\n]{0,160},");

        // "Loses ALL ABILITIES" names nobody: Monument to Perfection "becomes a
        // 9/9 … loses all abilities, and gains indestructible" shields itself
        // (2026-10-16).
        // A type "of your choice" is the chosen type said the other way, no
        // tribe since 2026-10-30: Tribal Forcemage's "When this creature is
        // turned face up, creatures of the creature type of your choice get
        // +2/+2" pumps them, not itself (read 2026-12-20).
        private static readonly Regex Beneficiary = Rx(
            @"\b(?:target|another|other|each|all(?! abilities\b)|enchanted|equipped|chosen|type of your choice|"
            // "that creature" is the beneficiary a second sentence refers back to:
            // "Gain control of target creature ... that creature gets +2/+0".
            // …and the TYPE the card just named, which the four nouns above do
            // not cover: Reckless Velocitaur pumps "that Mount or Vehicle", and
            // its own trigger says "this creature", so without this the trigger
            // vouches for an effect that lands somewhere else. Added 2026-09-21.
            + @"that (?:creature|permanent|player|token|card|mount|vehicle|equipment|aura|land"
            + @"|artifact|enchantment|planeswalker|\w+ or \w+)|"
            // "attacking" has to MODIFY the beneficiary ("attacking red creatures
            // get +2/+0") — bare, it is just as often the card's own state, as in
            // "As long as this creature is attacking, it gets +2/+0".
            + @"(?:attacking|blocking) (?:[\w-]+ ){0,3}(?:creatures?|permanents?|tokens?)|"
            + @"(?!(?:as|if|unless|while|when|whenever|though|although|because|that|and|or|but|long)\b)\w+ you control)\b");

        private static readonly Regex ItOpensTheSentence = Rx(@"^\s*it\b");

        // The RECIPIENT of the damage the subject deals is not who the grant
        // after "and" goes to: in "Ellie deals 2 damage to target player and
        // gains indestructible until end of turn" Ellie gains it, and "target
        // player" vouched for a shield on somebody else (Ellie, Vengeful Hunter,
        // Burn and Sacrifice by hand; read 2026-11-10, the one Protection FP).
        private static readonly Regex DamageRecipientBeforeAGrant =
            Rx(@"\bdamage to (?:up to \w+ )?(?:target|any|each|another)\b[^.:;\n]*?(?=\band (?:gains?|gets?)\b)");

        private static readonly Regex HeOrSheOpensTheSentence = Rx(@"^\s*(?:he|she)\b");

        /// <summary>Whether every match of <paramref name="patterns"/> lands on the
        /// card itself, judged by the subject written in front of it. The window is
        /// the current LINE only (oracle text puts one ability per line), so a
        /// "target" in an unrelated ability cannot vouch for a self-buff two lines
        /// down. One match aimed elsewhere is enough to keep the tag.</summary>
        private static bool AimsOnlyAtItself(string text, Regex[] patterns, Card card, bool bareIsSelf)
        {
            string ownName = ShortName(card);
            bool sawSelf = false;

            foreach (Regex pattern in patterns)
            {
                foreach (Match match in pattern.Matches(text))
                {
                    int lineStart = text.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                    // The window was 80 characters and that truncated the trigger
                    // word itself on the longer abilities, which turned the strip
                    // below into a no-op exactly where it was needed: Angelic
                    // Protector's second pattern matched at "+0/+3" and looked
                    // back on "…ever this creature becomes the TARGET of a spell
                    // or ability, this creature gets". The clause cut and the
                    // trigger strip are the real bounds; 240 only stops a window
                    // running off into a neighbouring sentence that has neither.
                    int from = Math.Max(lineStart, match.Index - 240);
                    string before = text.Substring(from, match.Index - from);

                    // The subject of an effect is in its OWN clause, so cut the
                    // window back to the last colon or sentence end. Without this
                    // the ACTIVATION COST supplies a false beneficiary: "Tap an
                    // untapped creature you control: THIS CREATURE gets +1/+1"
                    // pumps nobody but itself, and so do Karplusan Giant, Vodalian
                    // War Machine and Comet Crawler's "sacrifice ANOTHER creature.
                    // If you do, this creature gets +2/+2". Added 2026-09-17.
                    int clause = Math.Max(before.LastIndexOf(':'), before.LastIndexOf(". ", StringComparison.Ordinal));
                    string previous = clause >= 0 ? before[..clause] : string.Empty;
                    if (clause >= 0)
                    {
                        before = before[(clause + 1)..];
                    }

                    // "IT" opening the sentence is whatever the sentence before it
                    // was about: Pristine Skywise's "untap THIS CREATURE. IT gains
                    // protection" shields itself, while Lightfoot Technique's "put
                    // a counter on TARGET CREATURE. IT gains indestructible"
                    // shields the target. Added 2026-09-29.
                    // The sentence before is cut at its COLON too, for the reason
                    // the clause above is: an activation cost is not what the
                    // sentence is about. Trench Behemoth's "Return a land YOU
                    // CONTROL to its owner's hand: Untap this creature. It gains
                    // hexproof" let the cost's "land you control" pass for a
                    // beneficiary and kept a self-shield tagged. A reading of the
                    // 2026-09-29 ruling ("IT opening a sentence after 'this
                    // creature' was read as the card itself"), 2026-10-24.
                    // The sentence before may name the card by its NAME instead,
                    // read 2026-11-29 under the same ruling: Silvar's "Sacrifice a
                    // Human: Put a +1/+1 counter on Silvar. It gains indestructible
                    // until end of turn" shields Silvar (a sacrifice-fed self-shield
                    // is untagged on 10 of 10 reviewed cards).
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

                    // "HE" or "SHE" is always the card: only a legendary
                    // character is written that way, and only about itself —
                    // Miles Morales's back face "put a counter on Ultimate
                    // Spider-Man. HE gains hexproof". Added 2026-09-29.
                    if (HeOrSheOpensTheSentence.IsMatch(before))
                    {
                        sawSelf = true;
                        continue;
                    }

                    // The TRIGGER supplies a false beneficiary the same way the
                    // cost does, and that was the single biggest source of wrong
                    // Buff tags (found 2026-09-21): "Landfall — Whenever A LAND
                    // YOU CONTROL enters, Ambrosia Whiteheart gets +1/+0" pumps
                    // nobody but Ambrosia, and a dozen more trigger off "ANOTHER
                    // creature you control" or off something happening "EACH
                    // turn".
                    //
                    // It is stripped for the BENEFICIARY question only, not for
                    // the SELF question, and that asymmetry is the whole point:
                    // "Whenever THIS CREATURE attacks, IT gets +1/+1" keeps its
                    // self-reference in the trigger and nowhere else, so cutting
                    // the window for both questions reads it as a gift to
                    // somebody. Measured both ways — cutting for both is 22
                    // false positives worse than doing nothing.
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

        /// <summary>The one wording that names its beneficiary AFTER the ability:
        /// "put an indestructible counter on target creature". Deliberately gated
        /// on the word "counter" rather than reading ahead in general — a general
        /// look-ahead reads "gets +1/+1 for each other creature you control" as a
        /// gift to those creatures, when it is a self-buff that merely counts
        /// them. Empty for every other shape, and stops at "." and "(" so
        /// reminder text ("Ward {2} (Whenever this creature becomes the target
        /// ...)") cannot vouch for itself.</summary>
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
