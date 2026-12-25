using System.Globalization;
using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// First-pass, rule-based auto-classifier: reads a card's rules text (plus its
    /// keyword abilities) and PROPOSES a set of <see cref="CardEffect"/> flags. It
    /// is deliberately heuristic and precision-leaning — a card can match several
    /// rules (the flags are OR-combined), and a miss is fine because a human
    /// confirms every suggestion in the tagger (the classifier never stamps
    /// <c>reviewedAt</c>). The rule table is a plain list of
    /// <c>(effect, regex...)</c> so it is easy to extend as gaps surface; each
    /// pattern is matched against the oracle text as printed; most patterns are built
    /// with <c>Rx</c> (which adds IgnoreCase), a few with <c>new Regex</c> are case-sensitive on purpose.
    /// Not an oracle of truth — a starting point that turns "tag 30k from scratch"
    /// into "review suggestions".
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static Regex Rx(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static Regex Rx(string pattern, RegexOptions extra) =>
            new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | extra);

        /// <summary>The line every ante card opens with. See the veto at the top
        /// of <see cref="Classify"/> for why it answers for the whole card.</summary>
        private static readonly Regex PlayedForAnte = Rx(@"if you're not playing for ante");

        /// <summary>A Lieutenant line, ability word to end of line. See the
        /// veto at the top of <see cref="Classify"/>.</summary>
        private static readonly Regex LieutenantAbility = Rx(@"^lieutenant — [^\n]*", RegexOptions.Multiline);

        /// <summary>A CLEAVE card, by its keyword line, and the words in square
        /// brackets that paying the cleave cost removes, with the space before
        /// them. See the reading at the top of <see cref="Classify"/>.</summary>
        private static readonly Regex CleaveKeyword = Rx(@"^cleave\b", RegexOptions.Multiline);

        private static readonly Regex CleaveWords = Rx(@" ?\[[^\]\n]*\]");

        private static readonly Regex CleaveBracket = Rx(@"[\[\]]");

        /// <summary>The front type line of a card nobody casts: a token, a
        /// dungeon, an emblem or a designation ("Card"). See the veto at the
        /// top of <see cref="Classify"/>.</summary>
        private static readonly Regex ReferenceCard = Rx(@"^(?:token|dungeon|emblem|card)\b");

        /// <summary>Proposes the effect flags for a card from its
        /// <see cref="Card.OracleText"/> and <see cref="Card.Keywords"/>. Returns
        /// <see cref="CardEffect.None"/> when nothing matches (leave it untagged).</summary>
        internal static CardEffect Classify(Card card)
        {
            CardEffect result = CardEffect.None;

            string text = card.OracleText ?? string.Empty;

            // An ANTE card carries no tags at all. This is not a reading of what
            // the card does — Contract from Below really does draw seven — but of
            // what the cube is: the first line of every one of them says to take
            // it out of the deck before playing, so none of them is ever cast and
            // none of their effects ever happens. Measured 2026-09-21 and it is
            // unanimous: nine of them are reviewed, and all nine are untagged.
            if (PlayedForAnte.IsMatch(text))
            {
                return CardEffect.None;
            }

            // A printed ROLE token is the same: the reference card for a token
            // another card makes, never cast. Its +1/+1 is the Buff of the card
            // that makes it (GivesARole). Five reviewed, all five untagged
            // (Monster // Sorcerer, Wicked // Cursed, …; 2026-10-14).
            // So is every other reference card the library keeps, measured
            // 2026-10-23: the tokens (Treasure, Blood, Map), the dungeons, the
            // emblem of The Ring and the designations (The Monarch, City's
            // Blessing). 29 reviewed, all 29 untagged, and 16 of them had
            // proposals — Treasure's Ramp is the Ramp of the card that makes it.
            // The CardAdvantage rule for a printed Token card that draws as it
            // enters (2026-10-16) went with this veto: it read the token
            // printing of Sicarian Infiltrator, which the store held until the
            // set-aware re-key of 2026-10-20 put the card itself in its place.
            if (ReferenceCard.IsMatch(card.TypeLine ?? string.Empty))
            {
                return CardEffect.None;
            }

            // A LIEUTENANT ability works only while you control your commander,
            // and a cube game has none, so for this cube the line is not on the
            // card at all. Ruled 2026-10-15 for every tag ("mai conta, per nessun
            // tag"), after Ironwill Forger was found tagged Tokens by hand for
            // its Lieutenant myriad and Siege-Gang Lieutenant untagged for its
            // Lieutenant Goblins. The card is asked again without the line.
            if (LieutenantAbility.IsMatch(text))
            {
                return Classify(new OneAbility(card, LieutenantAbility.Replace(text, " ")));
            }

            // A CLEAVE card is read both ways, ruled 2026-11-08 for every tag
            // ("cleave pagato, ogni tag"): with the words in square brackets, as
            // printed, and without them, as cast for the cleave cost; it keeps
            // what either reading earns. Alchemist's Retrieval's "Return target
            // nonland permanent [you control]" is an Unsummon cleaved, and Wash
            // Away, the one reviewed cleave card with a tag, was already Counter
            // by hand for "Counter target spell" whoever cast it. Neither reading
            // has a bracket left, so neither comes back here.
            if (CleaveKeyword.IsMatch(text) && CleaveWords.IsMatch(text))
            {
                return Classify(new OneAbility(card, CleaveBracket.Replace(text, string.Empty)))
                    | Classify(new OneAbility(card, CleaveWords.Replace(text, string.Empty)));
            }

            // A creature dealt at least its toughness dies of it, so the
            // trigger fires once: read as "When" (DiesOfTheDamageItTriggersOn,
            // Innocent Bystander, 2026-11-10).
            if (DiesOfTheDamageItTriggersOn(card, text))
            {
                return Classify(new OneAbility(card, DealtItsToughnessOrMore.Replace(text, "When $1")));
            }

            // Counter and Steal come before the ritual rider below, which asks for them.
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

            return result;
        }

        // A trigger on DAMAGE AT LEAST THE CARD'S TOUGHNESS fires once, because
        // the creature dies of it. Ruled 2026-11-10 ("La tua analisi è corretta,
        // correggi"): Innocent Bystander, a 2/1 that investigates when it is
        // dealt 3 or more, makes one Clue, a rider, untagged by hand on 09-23.
        // Classify reads it as "When". A bare "is dealt damage" (Ripjaw Raptor,
        // Body of Knowledge) and a threshold under the toughness stay as they
        // are, and so does a toughness that is not a number.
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
