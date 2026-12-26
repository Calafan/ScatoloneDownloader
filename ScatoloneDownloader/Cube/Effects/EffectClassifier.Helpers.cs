using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// What several tags ask of the card itself, and the clauses that more than one of them reads. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>The name a card uses for itself in its text: the front face, cut at the comma ("Multani,
        /// Yavimaya's Avatar" writes "Multani gets +1/+1").</summary>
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

            return LegendWithNoComma.Replace(name, "${first}").Trim();
        }

        // "Kefnet the Mindful" calls itself "Kefnet". One word only before "the", or it would cut "Heart of
        // the ...".
        private static readonly Regex LegendWithNoComma = new(
            @"^(?<first>[\w'-]+) the [A-Z].*$", RegexOptions.CultureInvariant);

        private static bool FrontFaceIsACreature(Card card) =>
            (card.TypeLine ?? string.Empty).Split("//")[0]
                .Contains("Creature", StringComparison.OrdinalIgnoreCase);

        // /// <summary>The type line of the second face when that is an instant or a sorcery, else
        // null.</summary>
        private static string? SpellFaceTypeLine(Card card)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            bool castOnItsOwn = faces.Length >= 2
                && (faces[1].Contains("Instant", StringComparison.Ordinal) || faces[1].Contains("Sorcery", StringComparison.Ordinal));

            return castOnItsOwn ? faces[1] : null;
        }

        /// <summary>Whether the effect can come in response: a card cast at that speed, or an activated
        /// ability.</summary>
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

        /// <summary>Whether the card itself can be cast, or attached, in response.</summary>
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

        // Turning it face up is a special action, taken at any time (Gift of Doom).
        private static readonly Regex AttachedAsItTurnsFaceUp = Rx(@"\bas this aura is turned face up, you may attach it\b");

        // The keyword as printed, for a card whose keyword list is missing.
        private static readonly Regex FlashLine = Rx(@"^flash\b", RegexOptions.Multiline);

        // Not for a commander, which a cube never has (Timely Ward).
        private static readonly Regex CastAsThoughItHadFlash = Rx(@"cast this spell as though it had flash(?! if it targets a commander)");

        // The two shapes of a cost before its colon, on one line. Loyalty abilities are left out: they are
        // activated at sorcery speed.
        private static readonly Regex[] ActivatedAbility =
        [
            Rx(@"\{[^}\n]+\}[^:\n]{0,60}:"),
            Rx(@"^(?:sacrifice|discard|pay|exile|tap|untap|remove|return|reveal|put)\b[^:\n]{0,50}:",
                RegexOptions.Multiline),
        ];

        // Whoever may be somebody else. Naming them is what tells an attack on a library from filling your
        // own graveyard (Millikin).
        private const string OtherPlayer =
            @"(?:target player|target opponent|each opponent|an opponent|that player|each player"
            + @"|defending player|its controller|opponents?)";

        private const string BasicLandType = @"\b(?:plains|islands?|swamps?|mountains?|forests?)\b";

        private static readonly Regex BuybackSpell = Rx(@"^buyback\b", RegexOptions.Multiline);

        // Damage kept off the player alone saves nothing of yours, which is why it is Fog's and not
        // Protection's. "This" source is the card's own damage (Mercenaries).
        private const string PreventsDamageToYouText =
            // "And permanents you control" is not you alone (Safe Passage, Divine Deflection).
            @"(?:prevent (?:all|the next)[\w \d]{0,25}damage that would be dealt to you(?! and(?:/or)? (?:creatures|permanents) you control)"
            + @"|\bthe next time (?!(?:this|it)\b)[^.\n]{0,60}would deal (?:combat )?damage to you this turn, prevent (?:that|all))";

        // The Saga gives the creature back at a later chapter (The Princess Takes Flight). Only the exile is
        // matched, so the chapters between keep what they earn.
        private const string ExileReturnedAtALaterChapter =
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature\.(?=[^\n]*(?:\n[^\n]*){0,2}\n[IV, ]+ — return the exiled card to the battlefield)";

        // What can only touch a creature already fighting the card is a combat trick, not an answer (Abu
        // Ja'far, Knight of Dusk), whichever side of the block the sentence names (Goblin Snowman).
        private static readonly Regex OnlyWhatIsInCombatWithIt = Rx(
            @"blocking or blocked by|blocking (?:this creature|it)\b|blocked by (?:this creature|it)\b"
            + @"|it'?s blocking\b|this creature is blocking\b"
            + @"|whenever this creature blocks\b|whenever this creature becomes blocked\b"
            // Looking back at the block, once the card is dead (Cathedral Membrane).
            + @"|\bit blocked this combat\b");

        // The land kept is mana, not a choice of cards (Ainok Wayfarer), so it is ManaFixing's.
        private static readonly Regex LandFromAmongThemToHand = Rx(
            @"(?:\bmill|reveal the top|look at the top) (?:\w+|x) cards?[^\n]{0,120}?"
            + @"(?:put|reveal) (?:a|up to \w+|any number of) (?:basic )?land cards? from among (?:them|the cards milled this way|the milled cards)"
            + @"(?: and put (?:it|them))? into your hand"
            + @"|\bput (?:all|a) (?:basic )?(?:land|plains|island|swamp|mountain|forest) cards? (?:revealed|milled) this way into your hand");
    }
}
