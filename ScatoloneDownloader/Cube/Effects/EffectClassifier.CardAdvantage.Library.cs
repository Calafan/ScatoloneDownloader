using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The part of <see cref="CardEffect.CardAdvantage"/> about the top of your library: cards put into your
    /// hand or onto the battlefield without a draw. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // One card out of the top few in place of the draw it skips is no card more (Taigam, Sidisi's Hand).
        private static readonly Regex SkipsTheDrawStep = Rx(@"^skip your draw step\b", RegexOptions.Multiline);

        private static bool TakesTheTopFew(string text) =>
            !SkipsTheDrawStep.IsMatch(text)
            && Abilities(ExploreReminder.Replace(text, " ")).Any(a =>
                (TopFewIntoYourHand.IsMatch(a) || SearchesSeveralIntoYourHand.IsMatch(a))
                && !TargetedByYourOwnSecondCard.IsMatch(a)
                && (AbilityRepeatsAtNoCostToItself(a) || EntersTwiceWithOffspring(text, a)));

        private static bool GainsOffTheTop(string text) =>
            (SeveralPutFromAmongThem.IsMatch(text) && !MassSwap.IsMatch(text))
            || Abilities(Parenthetical.Replace(text, " ")).Any(a =>
                (FreeCardOffTheTop.IsMatch(a) && AbilityRepeats(a))
                || (RepeatsWithoutPayingACard(a) && (FreeCastUntilAQualifiedNonland.IsMatch(a) || KeepsWhatItPutsIntoPlay(a))));

        private static bool KeepsWhatItPutsIntoPlay(string ability) =>
            (RevealedOntoTheBattlefield.IsMatch(ability) || OneChosenOffTheTop.IsMatch(ability)
                || (SeveralCappedFromAmongThem.IsMatch(ability) && !ability.TrimStart().StartsWith('−')))
            && !SwapsYourOwn.IsMatch(ability) && !SacrificedAtTheEndStep.IsMatch(ability);

        // With no opponent named, you have to aim at it yourself (Nadu, Winged Wisdom).
        private static readonly Regex TargetedByYourOwnSecondCard = Rx(
            @"\bbecomes? the target of a spell or ability,");

        // It may open with "To have this creature explore," (Deepfathom Echo).
        private static readonly Regex ExploreReminder = Rx(
            @"\((?:to have [^,)]{0,40}explore, )?reveal the top card of your library\. put that card into your hand if it's a land\.[^)]*\)");

        // Plargg, Dean of Chaos. Asked of what repeats: once it is a discover (Treasure Keeper).
        private static readonly Regex FreeCastUntilAQualifiedNonland = Rx(
            @"\b(?:reveal|exile)s? cards from the top of [^.\n]* until (?:you|they) (?:reveal|exile) a (?:nonlegendary, )?nonland card with mana value [^.\n]{0,20}\. "
            + @"(?:until end of turn, )?you may cast (?:that card|it) without paying its mana cost\b");

        // Temporal Aperture.
        private static readonly Regex FreeCardOffTheTop = Rx(
            @"\bshuffle your library, then (?:reveal|exile) the top card\b");

        // As many of yours go as come in (Mass Polymorph).
        private static readonly Regex MassSwap = Rx(
            @"\bexile all creatures you control\b|\bshuffle all permanents you own into your library\b");

        private static readonly Regex SeveralPutFromAmongThem = Rx(
            @"\bputs? (?:any number of|up to (?:two|three|four|five|x)|all) "
            + @"[^.\n]{0,40}\b(?:creature|permanent|artifact|enchantment|nonland|equipment|planeswalker|aura)s? cards? "
            + @"(?:from among (?:them|those cards|the (?:milled|revealed|exiled) cards)|(?:they |you )?(?:revealed|chosen) this way)"
            + @"[^.\n]{0,20} onto the battlefield");

        // A permanent off the top each time (Call of the Wild). A land is Ramp's.
        private static readonly Regex RevealedOntoTheBattlefield = Rx(
            @"\breveal the top card of your library\. if (?:it's a (?:creature|permanent|artifact) card|(?:a|an) (?:creature|permanent|artifact) card is revealed this way), put it onto the battlefield"
            + @"|\buntil you reveal an? (?:creature|permanent|nonland|artifact|planeswalker)[^.\n]{0,40}card(?: with [^.\n]{0,40})?\. put (?:that card|it) onto the battlefield"
            // Rohirrim Chargers.
            + @"|\buntil you reveal an equipment card\. put that card onto the battlefield attached to that creature"
            // Oath of Druids.
            + @"|\buntil they reveal a creature card\. if the first player does, that player puts that card onto the battlefield");

        private static readonly Regex SwapsYourOwn = Rx(
            @"\bsacrifice (?:a|an|another) |\bexile (?:another )?target [\w ]{0,40}you control\b");

        // One chosen, each time (Owlbear Cub). Once it is Filter, and a land is Ramp's. "You do the same" is
        // Guild Feud's half for you.
        private static readonly Regex OneChosenOffTheTop = Rx(
            @"\b(?:look at|reveal|mill) (?:the top )?(?:\w+ )?cards?\b[^\n]{0,120}?\bput (?:a|an|one) "
            + @"(?![\w ]{0,20}\bland cards?\b)[\w ,-]{0,40}?cards? from among (?:them|those cards|the milled cards|the revealed cards)"
            + @"[^.\n]{0,60}onto the battlefield"
            + @"|\bput (?:a|an) [\w ]{0,20}card from among them onto the battlefield[^\n]*\byou do the same with the top \w+ cards of your library");

        // Under a cap, each time (Ayesha Tanaka, Armorer). Once it is Filter.
        private static readonly Regex SeveralCappedFromAmongThem = Rx(
            @"\bputs? (?:any number of|up to (?:two|three|four|five|x)) [^.\n]{0,40}\bcards? with [^.\n]{0,60}?"
            + @"from among (?:them|those cards)[^.\n]{0,20} onto the battlefield");

        // It leaves no card behind (Killer Instinct).
        private static readonly Regex SacrificedAtTheEndStep = Rx(
            @"\bsacrifice (?:it|that creature|them|those creatures) at the beginning of the next end step");

        // The token copy enters too, so an enters trigger fires twice (Thundertrap Trainer).
        private static readonly Regex Offspring = Rx(@"^offspring\b", RegexOptions.Multiline);

        private static bool EntersTwiceWithOffspring(string text, string ability) =>
            Offspring.IsMatch(text) && EntersTrigger.IsMatch(ability);

        // One of the top few, or the top one, asked of what repeats (Browse): once it is a card for a card. A
        // mill is the same (Sludge Titan). The window is long because the card can be described at length
        // (Radagast the Brown).
        private static readonly Regex TopFewIntoYourHand = Rx(
            @"(?:(?:looks? at|reveals?) (?:the top (?:\w+ )?cards?|that many cards|twice \w+ cards) "
            + @"(?:of|from the top of) your library|\bmills? (?:(?:\w+|x|that many) cards?|a card))"
            + @"[^\n]{0,200}put (?:one of them|it|that card|[\w /,'-]{0,80}from among (?:them|those cards|the cards milled this way)|[\w /,'-]{0,60} milled this way"
            // Ashiok, Wicked Manipulator.
            + @"|\w+ of those cards|the other(?: one)?) into your hand");

        // Land Tax, again asked of what repeats (Gift of Estates comes once).
        private static readonly Regex SearchesSeveralIntoYourHand = Rx(
            @"search your library for (?:up to )?(?:two|three|four|five|six|seven|x|\d+) "
            + @"[\w -]{0,30}cards?[^\n]{0,60}put them into your hand");
    }
}
