using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Counter"/>: somebody else's spell or
    /// ability taken off the stack by an answer you time. What counts and what does not, with
    /// the cards that settled it, is in docs/ontology/Counter.md; the comments here say only
    /// how each rule reads the text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // "End the turn" exiles the whole stack, and only an instant can do it with their spell
        // there (Time Stop). A trigger that counters whatever is cast is a rule of the table, like
        // ward, and no pattern reads it (Nether Void).
        private static bool IsCounter(Card card, string text) =>
            CounterPatterns.Any(p => p.IsMatch(text))
            || EndsTheTurnOnAnInstant(card, text);

        // Cast on their turn it ends the attack as well, which is Fog's.
        private static bool EndsTheTurnOnAnInstant(Card card, string text) =>
            EndsTheTurn.IsMatch(text) && (card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase);

        private static readonly Regex[] CounterPatterns =
        [
            // "Counter target spell", past the commas of a list of types too (Strix Serenade). Not
            // one of your own (Goblin Artisans), not one that targets only the card itself (Mistfolk),
            // not the one in the quotes of a token (Mage's Attendant).
            Rx(@"(?<!\btokens? with ""[^""]{0,120})counter (?:up to \w+ |any number of )?target [\w ,]{0,60}?spell(?! you control| that targets this\b)"),
            // An ability; a loyalty ability is an activated one (Verdant Command).
            Rx(@"counter (?:up to one )?target (?:activated|triggered|loyalty)\b"),
            // All of them, at a moment you choose (Reverse the Polarity, Whirlwind Denial).
            Rx(@"counter all (?:other )?spells\b|\bcounter all abilities\b"
                + @"|\bfor each spell (?:and ability )?your opponents control, counter it\b"),
            // Back to its owner's hand (Reprieve). "Return that spell" is a coin flip on your own
            // (Krark, the Thumbless), so "target" is required.
            Rx(@"return (?:up to one )?target spells?\b[^.\n]{0,60}?to its owner's hand"),
            // Chosen first and countered further on (Aether Spike), by naming its controller too
            // (Mages' Contest).
            Rx(@"\b(?:choose target spell|target spell's controller)\b[\s\S]{0,250}?\bcounter (?:that|the chosen) spell\b"),
            // Another player pays to counter it: that player's answer, chosen and paid (Ice Cave).
            Rx(@"\bany other player may pay that spell's mana cost\. if a player does, counter the spell\b"),
            // Exiled (Mindbreak Trap).
            Rx(@"\bexile (?:up to one |any number of )?target spells?\b|\btarget spell's controller exiles it\b"),
            // Put into its owner's library (Sudden Setback).
            Rx(@"\bowner of target spell\b[^.\n]{0,60}\bputs it\b"
                // …chosen first, only among spells (Subtlety).
                + @"|\bchoose target spell\b[^.\n]{0,60}\.\s*its owner puts it\b"
                + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it\b"),
            // Airbent (Aang, Swift Savior).
            Rx(@"(?<!\bto )\bairbend [^.\n]{0,40}\bspells?\b"),
        ];

        private static readonly Regex EndsTheTurn = Rx(@"\bend the turn\b");
    }
}
