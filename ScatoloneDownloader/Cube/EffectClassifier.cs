using System.Globalization;
using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Reads a card's rules text and proposes a set of <see cref="CardEffect"/> flags. Heuristic, and careful
    /// rather than complete: a human confirms every proposal in the tagger, so a miss costs less than a wrong
    /// tag. Each tag has its own file in the Effects folder, with an Is… method that decides it; the rulings
    /// are in docs/ontology.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static Regex Rx(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static Regex Rx(string pattern, RegexOptions extra) =>
            new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | extra);

        /// <summary>The line every ante card opens with.</summary>
        private static readonly Regex PlayedForAnte = Rx(@"if you're not playing for ante");

        /// <summary>A Lieutenant line, from the ability word to its end.</summary>
        private static readonly Regex LieutenantAbility = Rx(@"^lieutenant — [^\n]*", RegexOptions.Multiline);

        /// <summary>The keyword line of a cleave card.</summary>
        private static readonly Regex CleaveKeyword = Rx(@"^cleave\b", RegexOptions.Multiline);

        /// <summary>The words that paying the cleave cost takes away, with the space before
        /// them.</summary>
        private static readonly Regex CleaveWords = Rx(@" ?\[[^\]\n]*\]");

        private static readonly Regex CleaveBracket = Rx(@"[\[\]]");

        /// <summary>The type line of a card nobody casts: a token, a dungeon, an emblem or a designation
        /// ("Card").</summary>
        private static readonly Regex ReferenceCard = Rx(@"^(?:token|dungeon|emblem|card)\b");

        /// <summary>Proposes the flags for a card, or <see cref="CardEffect.None"/> when nothing
        /// matches.</summary>
        internal static CardEffect Classify(Card card)
        {
            CardEffect result = CardEffect.None;

            string text = card.OracleText ?? string.Empty;

            // An ante card is taken out of the deck before playing, so its effects never happen (Contract
            // from Below).
            if (PlayedForAnte.IsMatch(text))
            {
                return CardEffect.None;
            }

            // The same for a card that only explains another: what a token does belongs to the card that
            // makes it.
            if (ReferenceCard.IsMatch(card.TypeLine ?? string.Empty))
            {
                return CardEffect.None;
            }

            // A cube game has no commander, so the line is not on the card.
            if (LieutenantAbility.IsMatch(text))
            {
                return Classify(new OneAbility(card, LieutenantAbility.Replace(text, " ")));
            }

            // Read both ways, as printed and as cast for the cleave cost, and it keeps what either earns
            // (Alchemist's Retrieval). Neither reading has a bracket left, so neither comes back here.
            if (CleaveKeyword.IsMatch(text) && CleaveWords.IsMatch(text))
            {
                return Classify(new OneAbility(card, CleaveBracket.Replace(text, string.Empty)))
                    | Classify(new OneAbility(card, CleaveWords.Replace(text, string.Empty)));
            }

            // The creature dies of that damage, so its trigger fires once and reads as "When" (Innocent
            // Bystander).
            if (DiesOfTheDamageItTriggersOn(card, text))
            {
                return Classify(new OneAbility(card, DealtItsToughnessOrMore.Replace(text, "When $1")));
            }

            // The order matters: Ramp, Buff and Filter are judged by the tags found before them.
            if (IsRemovePermanent(text))
            {
                result |= CardEffect.RemovePermanent;
            }

            if (IsRedirect(text))
            {
                result |= CardEffect.Redirect;
            }

            if (IsCounter(card, text))
            {
                result |= CardEffect.Counter;
            }

            if (IsWipe(text))
            {
                result |= CardEffect.Wipe;
            }

            if (IsRegrowth(card, text))
            {
                result |= CardEffect.Regrowth;
            }

            if (IsSteal(text))
            {
                result |= CardEffect.Steal;
            }

            if (IsRemoval(card, text))
            {
                result |= CardEffect.Removal;
            }

            if (IsBurn(card, text))
            {
                result |= CardEffect.Burn;
            }

            if (IsRamp(card, text, result))
            {
                result |= CardEffect.Ramp;
            }

            if (IsManaFixing(card, text))
            {
                result |= CardEffect.ManaFixing;
            }

            if (IsPacify(card, text))
            {
                result |= CardEffect.Pacify;
            }

            if (IsBounce(text))
            {
                result |= CardEffect.Bounce;
            }

            if (IsDiscard(text))
            {
                result |= CardEffect.Discard;
            }

            if (IsTokens(card, text))
            {
                result |= CardEffect.Tokens;
            }

            if (IsReanimate(card, text))
            {
                result |= CardEffect.Reanimate;
            }

            if (IsCheat(text))
            {
                result |= CardEffect.Cheat;
            }

            if (IsFog(card, text))
            {
                result |= CardEffect.Fog;
            }

            if (IsMill(text))
            {
                result |= CardEffect.Mill;
            }

            if (IsSacrifice(text))
            {
                result |= CardEffect.Sacrifice;
            }

            if (IsProtection(card, text))
            {
                result |= CardEffect.Protection;
            }

            if (IsDisenchant(text))
            {
                result |= CardEffect.Disenchant;
            }

            if (IsLandDestruction(text))
            {
                result |= CardEffect.LandDestruction;
            }

            if (IsTutor(text))
            {
                result |= CardEffect.Tutor;
            }

            if (IsCardAdvantage(card, text))
            {
                result |= CardEffect.CardAdvantage;
            }

            if (IsBuff(card, text, result))
            {
                result |= CardEffect.Buff;
            }

            if (IsFilter(card, text, result))
            {
                result |= CardEffect.Filter;
            }

            if (IsGraveyardHate(text))
            {
                result |= CardEffect.GraveyardHate;
            }

            if (IsTax(text))
            {
                result |= CardEffect.Tax;
            }

            if (IsLifeGain(card, text))
            {
                result |= CardEffect.LifeGain;
            }

            if (IsLifeGainAffinity(text))
            {
                result |= CardEffect.LifeGainAffinity;
            }

            if (IsDeathAffinity(card, text))
            {
                result |= CardEffect.DeathAffinity;
            }

            if (IsExtraTurn(text))
            {
                result |= CardEffect.ExtraTurn;
            }

            if (IsClone(card, text))
            {
                result |= CardEffect.Clone;
            }

            if (IsDraft(card, text))
            {
                result |= CardEffect.Draft;
            }

            return WithoutWhatNeedsATribe(card, text, result);
        }

        private static readonly Regex DealtItsToughnessOrMore = Rx(
            @"\bwhenever (this creature is dealt (?<n>\d+) or more damage\b)");

        private static bool DiesOfTheDamageItTriggersOn(Card card, string text)
        {
            Match m = DealtItsToughnessOrMore.Match(text);
            return m.Success
                && int.TryParse(card.Toughness, NumberStyles.Integer, CultureInfo.InvariantCulture, out int toughness)
                && int.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) >= toughness;
        }
    }
}
