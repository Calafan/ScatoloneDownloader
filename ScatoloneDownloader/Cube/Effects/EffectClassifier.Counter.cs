using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Counter"/>. The rulings are in
    /// docs/ontology/Counter.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // An INSTANT that ends the turn takes their spell off the stack. See
        // EndsTheTurn. Before the ritual rider below, which asks for Counter.
        private static bool IsCounter(Card card, string text) =>
            CounterPatterns.Any(p => p.IsMatch(text))
            || (EndsTheTurn.IsMatch(text) && (card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase));

        // Defined 2026-11-08 from Counterspell (docs/ontology/Counter.md):
        // somebody else's spell or ability taken off the stack — countered,
        // exiled, back to hand or into the library — by an answer YOU
        // time, a target or a moment (flash, entering, turned face up).
        // A trigger that counters by itself whatever is cast is a rule of
        // the table, like ward, and no rule here reads one: Jin-Gitaxias's
        // "whenever an opponent casts …, counter that spell" lost its hand
        // tag, the one of 10 such cards reviewed that had it (Invoke
        // Prejudice, Swindler's Scheme, Nether Void, Void Mirror untagged).
        //
        // The stack answer, whatever it answers. Read 2026-10-13:
        // an ABILITY countered is the same
        // answer ("Sì, tutti Counter" — Tishana's Tidebinder, Emerald
        // Dragon, Brown Ouphe, Rust, Interdict, with Adric and Ayesha
        // Tanaka's "unless that ability's controller pays" among them);
        // "counter ALL other spells" is the mass one (Reverse the
        // Polarity); and "return TARGET spell to its owner's hand" takes
        // it off the stack as surely — 6 of 6 reviewed (Reprieve,
        // Spellscorn Coven, Obscura Interceptor, and beside the Bounce of
        // their permanent half Press the Enemy, Sink into Stupor, Jeskai
        // Revelation). Krark's "return THAT spell" is a coin flip on its
        // own and stays out. The same reading covers the other ways a
        // spell leaves the stack, every one tagged by hand: a spell CHOSEN
        // first and countered later in the text (Aether Spike, Swallowed
        // by Leviathan, Invert Polarity), EXILED (Smirking Spelljacker,
        // Ertai's Meddling), put into its owner's LIBRARY (Sudden
        // Setback), AIRBENT (Aang, Swift Savior); and the counter of
        // "artifact, creature, or planeswalker spell" across its commas
        // (Strix Serenade) and of "up to one" (Repulsive Mutation).
        //
        // Not a counter: one of YOUR OWN spells (Goblin Artisans) — the
        // definition says somebody else's; and one that targets THIS
        // creature, which only protects the card itself and is neither
        // Counter nor Protection ("È protezione per se stessi. Non conta
        // Counter nè Protection", 2026-11-08, the self rule every tag
        // keeps; Mistfolk, against Cerulean Drake's "targets you" and Avoid
        // Fate's "a permanent you control", both Counter). A counterspell
        // printed in a created TOKEN's quotes is the token's (Mage's
        // Attendant's Wizard), as its damage is (DamageFromSomethingItMade).
        //
        // Read 2026-11-08 under the definition, every one tagged by hand
        // or unreviewed: a counter of "up to FOUR" or "up to TWO" targets
        // (Katara's Reversal, Double Negative) and of "any number of"
        // (Mindbreak Trap's exile), "counter all ABILITIES your opponents
        // control" at the moment the card is turned face up (Kadena's
        // Silencer, Summary Dismissal), and an instant's "for each spell
        // and ability your opponents control, counter it" (Whirlwind
        // Denial). An instant that ENDS THE TURN is in Classify, because
        // it asks the type line.
        private static readonly Regex[] CounterPatterns =
        [
            Rx(@"(?<!\btokens? with ""[^""]{0,120})counter (?:up to \w+ |any number of )?target [\w ,]{0,60}?spell(?! you control| that targets this\b)"),
            // A LOYALTY ability is an activated one, read 2026-11-12 on
            // Verdant Command's "Counter target loyalty ability of a
            // planeswalker" (Tokens and Counter by hand, 1 of 1).
            Rx(@"counter (?:up to one )?target (?:activated|triggered|loyalty)\b"),
            Rx(@"counter all (?:other )?spells\b|\bcounter all abilities\b"
                + @"|\bfor each spell (?:and ability )?your opponents control, counter it\b"),
            Rx(@"return (?:up to one )?target spells?\b[^.\n]{0,60}?to its owner's hand"),
            // The spell may be chosen by naming its controller, read
            // 2026-12-20: Mages' Contest's "You and target spell's
            // controller bid life … If you win the bidding, counter that
            // spell".
            Rx(@"\b(?:choose target spell|target spell's controller)\b[\s\S]{0,250}?\bcounter (?:that|the chosen) spell\b"),
            // A trigger that lets ANOTHER player pay to counter is an
            // answer that player chooses, not a rule of the table, ruled
            // 2026-12-13: Ice Cave. A spell that offers its own counter
            // to a payer (Dash Hopes) stays out: it is your own spell.
            Rx(@"\bany other player may pay that spell's mana cost\. if a player does, counter the spell\b"),
            Rx(@"\bexile (?:up to one |any number of )?target spells?\b|\btarget spell's controller exiles it\b"),
            Rx(@"\bowner of target spell\b[^.\n]{0,60}\bputs it\b"
                // …chosen as "up to one target creature spell or planeswalker
                // spell", ruled Counter and not Bounce 2026-11-24 (Subtlety):
                // only spells are aimed at, which is a counter of them.
                + @"|\bchoose target spell\b[^.\n]{0,60}\.\s*its owner puts it\b"
                + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it\b"),
            Rx(@"(?<!\bto )\bairbend [^.\n]{0,40}\bspells?\b"),
        ];

        // "End the turn" exiles every spell and ability on the stack. It is
        // Counter on an INSTANT only, ruled 2026-11-08 ("Solo istantanei"):
        // Hurkyl's Final Meditation (tagged) is cast with their spell on the
        // stack; a sorcery never is (Ultima, Day's Undoing), and an ability
        // that ends the turn only on yours is a combo piece, not an answer
        // (Obeka, Sundial of the Infinite) — both untagged or unproposed.
        private static readonly Regex EndsTheTurn = Rx(@"\bend the turn\b");
    }
}
