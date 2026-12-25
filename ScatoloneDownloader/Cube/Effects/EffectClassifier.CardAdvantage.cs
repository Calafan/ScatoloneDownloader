using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.CardAdvantage"/>: more cards for you than you paid, the
    /// card itself included. The questions are asked here and answered in the Draws, Library, Casts and
    /// Wordings files beside this one; the rulings are in docs/ontology/CardAdvantage.md. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsCardAdvantage(Card card, string text) =>
            GainsACard(card, text) || GainsACardAndSelects(card, text);

        private static bool GainsACard(Card card, string text)
        {
            if (PhasingLoot.IsMatch(text) || DrawsForWhatItDiscarded.IsMatch(text))
            {
                return false;
            }

            return GainsOnSight(text) || GainsEachTime(card, text) || GainsOffTheTop(text) || GainsOnEveryCast(text)
                || (!KeepsOneOfSeveralExiled(text)
                    && (DrawsForYou(card, text) || LootComesOutAhead(card, text) || TakesTheTopFew(text)
                        || CastsAStream(card, text) || PlaysWhatItExiles(card, text)));
        }

        // It runs once. The line must be the one that draws: the card may be spent by another ability
        // (Cryogen Relic).
        private static readonly Regex DrawBySacrificingItself = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}:[^\n]{0,90}draw", RegexOptions.Multiline);

        // A second cast from the same card (Welcome the Dead); a cipher casts again on every hit (Arcane
        // Heist). An Omen goes back to the library, so it is not one.
        private static readonly Regex CastsItselfASecondTime = Rx(
            @"\b(?:flashback|harmonize|escape|jump-start|aftermath|buyback|rebound|retrace|encore|cipher)\b");

        // Once, from the graveyard. Reminders are left out: encore and flashback print the same cost
        // (Eumidian Wastewaker).
        private static bool SpendsItselfOutOfTheGraveyard(string text) =>
            DrawByExilingItselfFromGraveyard.IsMatch(Parenthetical.Replace(text, " "));

        private static readonly Regex DrawByExilingItselfFromGraveyard = Rx(
            @"exile this card from your graveyard[^\n:]{0,30}:");

        private static readonly Regex DiscardsItselfToPay = Rx(@"^[^\n:]{0,60}\bdiscard this card\b[^\n:]{0,20}:", RegexOptions.Multiline);

        // Repeats without spending the card, in any of the ways a card spends itself. The impulses do not ask
        // this: there the token made often pays (Junktown).
        private static bool AbilityRepeatsAtNoCostToItself(string ability) =>
            AbilityRepeats(ability)
            && !DiscardsItselfToPay.IsMatch(ability)
            && !DrawBySacrificingItself.IsMatch(ability)
            && !SacrificesItself.IsMatch(ability)
            && !TransformsItselfAway.IsMatch(ability)
            && !SpendsItselfOutOfTheGraveyard(ability);

        // Also as an effect, with no colon to find (Preferred Selection), or far from the draw.
        private static readonly Regex SacrificesItself = Rx(
            @"sacrifice this (?:creature|permanent|artifact|enchantment|land|token|card)\b");

        // The start of a cost that sacrifices the card by its short name, or null for a card without one
        // (Stone of Erech).
        private static string? CostSacrificingItsName(Card card)
        {
            string name = ShortName(card);
            return name.Length == 0 ? null : @"^[^\n:]{0,60}sacrifice " + Regex.Escape(name);
        }

        private const RegexOptions ByNameOptions =
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant;

        // Synthesis Pod.
        private static readonly Regex PaysACardToRepeat = Rx(
            @"^[^\n:]{0,80}\b(?:exile an? (?:[\w ]{0,20} )?(?:spell|card)|discard (?:a|an|\w+) cards?)\b[^\n:]{0,40}:",
            RegexOptions.Multiline);

        // Reminders and quotes are not the card's own cost (Rev, Tithe Extractor's Treasure).
        private static bool RepeatsWithoutPayingACard(string ability)
        {
            string own = Quoted.Replace(Parenthetical.Replace(ability, " "), " ");
            return AbilityRepeatsAtNoCostToItself(own) && !PaysACardToRepeat.IsMatch(own);
        }
    }
}
