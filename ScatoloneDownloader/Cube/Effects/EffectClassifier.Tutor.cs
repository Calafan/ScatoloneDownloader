using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Tutor"/>: the player who searches chooses
    /// a card out of a whole library, or out of the sideboard.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Tutor.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked one line at a time, so a card that fetches a land on one mode and a creature on
        // another is judged mode by mode.
        private static bool IsTutor(string text) =>
            text.Split('\n').Any(FetchesSomethingWorthFetching);

        private static bool FetchesSomethingWorthFetching(string line) =>
            TutorPatterns.Any(p => p.IsMatch(line))
            && (!SearchesOnlyForALand.IsMatch(line) || SearchesForSomethingElseToo.IsMatch(line) || SearchesForANonbasicLand.IsMatch(line));

        private static readonly Regex[] TutorPatterns =
        [
            // "Search your library for" anything: a type, a colour, a count, a name, more zones
            // listed (Invasion of Arcavios). "Searches their library" is a player you target or every
            // player (Scheming Symmetry); a search only the others make is a gift (Hired Giant).
            Rx(@"(?<!\beach (?:other player|opponent) (?:may )?)search(?:es)? (?:your|their) library[\w ,/]{0,40}for (?:up to \w+ |two |three |four |five |\d+ )?"
                // Not a card revealed and shuffled back, which nobody ever has (Grim Reminder).
                + @"[\w ,'\-/]{0,50}cards?\b(?! and reveal it\.(?![^\n]*\bput (?:it|that card)\b))"),
            // Dug for by a name you picked (Demonic Consultation). A type instead of the name gives
            // whichever card was nearest the top (The Regalia).
            Rx(@"reveal cards? from the top of your library until you reveal[^\n]{0,30}(?:chosen name|with that name)"),
            // The sideboard (Burning Wish), without learn: its Lesson is a rider that may be a
            // rummage instead (Igneous Inspiration).
            Rx(@"(?<!\blesson )card you own from outside the game"),
            // The target player is yourself (Quiet Speculation). Any other search of a target
            // player's library is an opponent's (Jester's Cap).
            Rx(@"search target player's library for up to three cards with flashback and put them into that player's graveyard"),
        ];

        // A basic land, a basic land type or a land subtype is Ramp or ManaFixing. The word boundary
        // keeps "a nonland permanent card" out of here.
        private static readonly Regex SearchesOnlyForALand = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,25}(?:basic |snow |nonbasic )*(?:\blands?\b|" + BasicLandType
            + "|" + NonbasicLandType + ")");

        // Only the subtypes some card searches for. "Card" is required, or a name would read as one.
        private const string NonbasicLandType = @"\b(?:caves?|deserts?|gates?) cards?\b";

        // "A land card" may be nonbasic, so it is chosen (Expedition Map). Not "with a basic land
        // type", which only fixes (Gaea's Balance), nor a land exiled, which nobody gains (Mana
        // Severance).
        private static readonly Regex SearchesForANonbasicLand = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,60}?(?<!basic )(?<!snow )\blands? cards?\b"
            + @"(?! (?:with|of each|that each have) (?:a )?basic land type)(?!,? (?:and )?exile\b)");

        // "A basic Plains card or a creature card" (Starfield Shepherd). Read after "library … for":
        // a condition elsewhere on the line is not searched for (Nissa's Pilgrimage).
        private static readonly Regex SearchesForSomethingElseToo = Rx(
            @"library[^.\n]{0,40}for [^.\n]{0,80}?\b(?:creature|artifact|enchantment|instant|sorcery|planeswalker|equipment|battle"
            + @"|legendary|nonland permanent)(?: or land)? cards?\b");
    }
}
