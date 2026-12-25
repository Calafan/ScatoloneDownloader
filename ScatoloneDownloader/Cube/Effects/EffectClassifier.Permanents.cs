using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Patterns for Tokens. Part of
    /// <see cref="EffectClassifier"/>; the pipeline that uses them is in
    /// EffectClassifier.cs and the rule table in EffectClassifier.Rules.cs.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A DELAYED trigger fires once: Rukh Egg dies and makes its Bird "at the
        // beginning of THE NEXT end step", which the repeat rule would read as
        // an upkeep engine.
        private static readonly Regex DelayedOnce = Rx(@"at the beginning of (?:the|your) next [\w ]{0,20}");

        private static bool FrontFaceIsACreature(Card card) =>
            (card.TypeLine ?? string.Empty).Split("//")[0]
                .Contains("Creature", StringComparison.OrdinalIgnoreCase);

        /// <summary>The type line of the card's second face when that face is an
        /// instant or a sorcery, else null.</summary>
        private static string? SpellFaceTypeLine(Card card)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            bool castOnItsOwn = faces.Length >= 2
                && (faces[1].Contains("Instant", StringComparison.Ordinal) || faces[1].Contains("Sorcery", StringComparison.Ordinal));

            return castOnItsOwn ? faces[1] : null;
        }

        // ENCORE and UNEARTH bring the creature back, and what it makes as it
        // enters is made again: the bodies of every entry are counted
        // together, and three or more is Tokens, ruled 2026-10-27 on Broodmate
        // Tyrant ("Sì, se le due entrate fanno 3+"). The cube is played 2vs2,
        // so encore makes a copy for EACH of two opponents ("encore vale
        // doppio"): the card enters three times, and dies three times, its
        // copies sacrificed at the end step — Exquisite Huntmaster's Elf on
        // death is "1 + 2 token", tagged by name. Unearth returns the card once
        // and exiles it, so only its entry counts: Royal Warden's two Necrons
        // are four. Warp casts it again once too, and no warp card makes two as
        // it enters (Knight Luminary makes one, untagged).
        // The copies ARE bodies, ruled 2026-11-10 ("Contano tutti": a temporary
        // body attacks and can be sacrificed), which overturns "le copie non
        // contano" of 2026-10-27. A card's own encore makes two, under three
        // alone, so no card of its own moves; ENCORE GRANTED to every card of a
        // kind in your graveyard repeats (GrantsEncore): Graywater's Fixer,
        // Wire Surgeons and Sliver Gravemother tagged by name.
        private static readonly Regex EncoreKeyword = Rx(@"^encore\b", RegexOptions.Multiline);

        private static readonly Regex UnearthKeyword = Rx(@"^unearth\b", RegexOptions.Multiline);

        // The same ruling for the other two tags, 2026-11-05 (Scrapwork Rager
        // against First-Sphere Gargantua, identical text and one tagged;
        // Simian Simulacrum, Kinsbaile Courier): UNEARTH and ENCORE SUM the
        // entries of the card for CardAdvantage and Buff as they do for
        // Tokens. The card enters once, +1 for unearth, +2 for encore (a copy
        // for each of two opponents, "encore vale doppio"); each copy is one
        // more entry of the card. Asked of the text WITHOUT its reminder, which
        // names both keywords again.
        private static int EntriesOf(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            return 1 + (UnearthKeyword.IsMatch(own) ? 1 : 0) + (EncoreKeyword.IsMatch(own) ? 2 : 0);
        }
    }
}
