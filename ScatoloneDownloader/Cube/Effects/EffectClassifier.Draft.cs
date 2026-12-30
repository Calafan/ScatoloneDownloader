using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Draft"/>: a card that works during the draft, or on what
    /// happened in it. What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Draft.md; the comments here say only how each rule reads the card. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A conspiracy is drafted and then starts the game in the command zone, so its type is enough: most
        // never write the word (Backup Plan).
        private static bool IsDraft(Card card, string text) =>
            ConspiracyType.IsMatch(card.TypeLine ?? string.Empty) || NamesTheDraft.IsMatch(text);

        /// <summary>The type, not the word in a name (Conspiracy Theorist).</summary>
        private static readonly Regex ConspiracyType = Rx(@"^conspiracy\b");

        /// <summary>Any form of the verb: drafted face up, noted as it is drafted, or exiled from the cards
        /// drafted (Cogwork Librarian, Garbage Fire, Arcane Savant).</summary>
        private static readonly Regex NamesTheDraft = Rx(@"\bdraft(?:s|ed|ing)?\b");
    }
}
