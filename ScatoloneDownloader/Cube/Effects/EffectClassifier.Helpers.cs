using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The questions that a regex cannot ask on its own: who an effect lands on,
    /// whether a loot comes out ahead, whether every pump is a tribe's. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>The number a card-count word stands for, or 0 when it is not
        /// a number at all ("draws cards equal to", "discards their hand").</summary>
        private static int CardCount(string word) => word.ToLowerInvariant() switch
        {
            "a" or "an" or "one" => 1,
            "two" => 2,
            "three" => 3,
            "four" => 4,
            "five" => 5,
            "six" => 6,
            "seven" => 7,
            _ => int.TryParse(word, out int parsed) ? parsed : 0,
        };

        /// <summary>True when the card PROVABLY draws more cards than it hands
        /// back. Both counts have to parse, so an unreadable one stays parity.
        /// </summary>
        private static bool LootDrawsMoreThanItPays(string text)
        {
            // Counted LINE BY LINE, because repeatability and cost belong to
            // the ability that loots and not to the card as a whole. Uthros
            // Scanship draws two and discards one on an ENTERS trigger and
            // carries Station further down; reading the colon in "Station (Tap
            // another creature you control:" as this loot's activation cost
            // made a one-shot look repeatable and handed it a card it never got.
            foreach (string line in text.Split('\n'))
            {
                int net = int.MinValue;

                foreach (Match m in DrawsThenDiscards.Matches(line))
                {
                    int drew = CardCount(m.Groups[1].Value), paid = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                foreach (Match m in DiscardsThenDraws.Matches(line))
                {
                    int paid = CardCount(m.Groups[1].Value), drew = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                // The cards handed back from your hand ON TOP of the library are
                // counted the same, read 2026-10-16: Brainsurge draws four and
                // puts two back, -1 +4 -2 = +1, and is CardAdvantage by hand;
                // Brainstorm (-1 +3 -2), Hidetsugu and Kairi and Dream Cache
                // net nothing and stay Filter alone.
                foreach (Match m in DrawsThenPutsBack.Matches(line))
                {
                    int drew = CardCount(m.Groups[1].Value), paid = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                if (net == int.MinValue)
                {
                    continue;
                }

                // Everything else this line spends. See TheLootRepeats and
                // AdditionalCostDiscard for the ruling behind each subtraction.
                if (!TheLootRepeats(line) && !CastsItselfASecondTime.IsMatch(text)) { net -= 1; }

                if (AdditionalCostDiscard.IsMatch(text) || ActivationCostDiscard.IsMatch(line)) { net -= 1; }

                // A PERMANENT paid is not a card, ruled 2026-11-07 ("No, conta la
                // mano"): one on the battlefield is a card already played, so the
                // lands Soldevi Sage sacrifices cost nothing in the count, which
                // overturns the 2026-09-19 subtraction (-1 +3 -1 = +1, on a tap).
                if (net > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The name a card uses to refer to itself in its own rules text:
        /// the front face, cut at the comma ("Multani, Yavimaya's Avatar" writes
        /// "Multani gets +1/+1").</summary>
        private static string ShortName(Card card)
        {
            string name = card.Name ?? string.Empty;

            int slash = name.IndexOf(" //", StringComparison.Ordinal);
            if (slash > 0)
            {
                name = name.Substring(0, slash);
            }

            int comma = name.IndexOf(',');
            if (comma > 0)
            {
                name = name.Substring(0, comma);
            }

            return name.Trim();
        }

        /// <summary>Whether the card's effect can be deployed in response: an
        /// instant, a card with flash, or anything with an activated ability (a
        /// cost, then a colon — Mother of Runes' <c>{T}:</c>, a Circle of
        /// Protection's <c>{1}:</c>). Sorceries, static abilities and
        /// enter-the-battlefield triggers do not qualify.</summary>
        private static bool IsInstantSpeed(Card card)
        {
            if (IsCastInResponse(card))
            {
                return true;
            }

            string text = card.OracleText ?? string.Empty;

            foreach (Regex pattern in ActivatedAbility)
            {
                if (pattern.IsMatch(text))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether the CARD itself is cast in response: an instant, a
        /// card with flash, or one that "may cast this spell as though it had
        /// flash" — the old Auras' way of saying it (Mystic Veil, Relic Ward,
        /// Ward of Lights, all tagged Protection and none read before
        /// 2026-09-28).</summary>
        private static bool IsCastInResponse(Card card)
        {
            if ((card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (string keyword in card.Keywords ?? [])
            {
                if (string.Equals(keyword, "Flash", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            string text = card.OracleText ?? string.Empty;

            return FlashLine.IsMatch(text) || CastAsThoughItHadFlash.IsMatch(text) || AttachedAsItTurnsFaceUp.IsMatch(text);
        }

        // A MORPH Aura goes on the creature as it is turned face up, a special
        // action taken any time, so it lands at instant speed like a flash Aura:
        // Gift of Doom's "As this Aura is turned face up, you may attach it to a
        // creature" (1 of 1 reviewed, tagged). A reading of two 2026-09-28/29
        // lines in docs/ontology/Protection.md: a card "turned FACE UP (Essence
        // of Antiquity) ... counts as held up", and "A FLASH Aura still answers".
        private static readonly Regex AttachedAsItTurnsFaceUp = Rx(@"\bas this aura is turned face up, you may attach it\b");

        // The keyword as printed, for a card whose keyword list is missing.
        private static readonly Regex FlashLine = Rx(@"^flash\b", RegexOptions.Multiline);

        // …unless only for a COMMANDER, which a cube never has (Timely Ward).
        private static readonly Regex CastAsThoughItHadFlash = Rx(@"cast this spell as though it had flash(?! if it targets a commander)");

        // The two shapes an activated ability's cost takes before its colon. Both
        // are bounded to a single line so an unrelated symbol cannot pair with a
        // later colon.
        //
        // Loyalty abilities ("+1:", "-2:") are deliberately NOT here: a
        // planeswalker activates at sorcery speed, so it fails the gate the same
        // way a sorcery does. That is also why this cannot simply look for "any
        // short prefix then a colon".
        private static readonly Regex[] ActivatedAbility =
        [
            // 60, not 40, since 2026-10-14: Arwen, Mortal Queen's "{1}, Remove
            // an indestructible counter from Arwen:" is 45 characters past the
            // brace.
            Rx(@"\{[^}\n]+\}[^:\n]{0,60}:"),
            // "put" joined 2026-12-08: Hidden
            // Retreat's and Penance's "Put a card from your hand on top of your
            // library:" is held up like any cost (Protection by hand, 2 of 2).
            // Every line of the store that opens with it before a colon is a
            // cost: the five others put a -1/-1 counter (Wall of Roots, Devoted
            // Druid) or the card on top (Leashling).
            Rx(@"^(?:sacrifice|discard|pay|exile|tap|untap|remove|return|reveal|put)\b[^:\n]{0,50}:",
                RegexOptions.Multiline),
        ];
    }
}
