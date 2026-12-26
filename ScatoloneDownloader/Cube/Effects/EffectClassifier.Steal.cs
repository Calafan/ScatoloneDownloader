using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Steal"/>: a permanent somebody else controls
    /// becomes yours, for a turn or for good.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Steal.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The clause that gives a permanent away is blanked and the card asked again, so a card that
        // steals and donates keeps the tag. A token that steals does it for itself (Wake the Dragon);
        // no card makes one and steals in its own words too, so it is not asked again.
        private static bool IsSteal(string text)
        {
            if (TokenSteals.IsMatch(text) || !(TakesAPermanent(text) || TakesWhatItExiled(text)))
            {
                return false;
            }

            return !GivesControlAway.IsMatch(GrantedToEnchantedCreature.Replace(text, " "))
                || TakesAPermanent(GivesControlAway.Replace(text, " "));
        }

        private static bool TakesAPermanent(string text) => StealPatterns.Any(p => p.IsMatch(text));

        private static bool TakesWhatItExiled(string text) =>
            ExiledThenPutUnderYourControl.IsMatch(text) && !ExiledFromTheDead.IsMatch(text) && !ExilesYourOwn.IsMatch(text);

        private static readonly Regex[] StealPatterns =
        [
            // Not of a spell, which is Redirect (Invert Polarity), nor of what is already yours
            // (Coveted Falcon).
            Rx(@"gains? control of(?! (?:target|that) spell)(?![^.\n]{0,40}\b(?:you|they) own\b)"),
            // Control Magic, and a player controlled for a turn, whose permanents are all yours to run
            // (Mindslaver). "As long as you control" is a condition (Mishra's Domination).
            Rx(@"(?<!as long as )you control (enchanted|target)"),
            // A theft you paid for (Juxtapose).
            Rx(@"exchange control of"),
            // Their spell ends as a permanent on your side (Desertion). Only cast by you, it is a card
            // of theirs played (Gale's Redirection).
            Rx(@"counter target spell[\s\S]{0,180}onto the battlefield (?:tapped )?under your control"),
            // A permanent exiled and then cast by you (Abstruse Appropriation). A permanent CARD is in a
            // graveyard (Savvy Trader).
            Rx(@"exile target (?:nonland )?permanent\b(?! cards?\b)[^.\n]{0,30}\. you may (?:cast|play) that card\b"),
        ];

        // Somebody else gains control: a price (Jinxed Idol), a drawback (Emberwilde Djinn) or a
        // negation (Guardian Beast). The subject stands right before the verb, because "untap target
        // creature an opponent controls and gain control of it" is yours (Ray of Command).
        private static readonly Regex GivesControlAway = Rx(
            @"(?:target opponent(?: chosen at random)?|an opponent(?: of your choice)?|each opponent|that opponent"
            + @"|another player(?: of your choice)?|target player"
            + @"|that player|other players|they|the player with the most life"
            + @"|that permanent's controller|that source's controller|the attacking player|the player to your right"
            // The controller of what the card answered or hit (Act of Authority, Shuriken), and the
            // attacker who draws before taking it (Coveted Jewel).
            + @"|its controller|that creature's controller|that player draws \w+ cards and)"
            // Turf War passes the players' lands around, not itself, and is a Steal.
            + @" (?:may |can't )?gains? control(?! of one of those lands)"
            // An ability only the opponents may activate hands them the card (Oft-Nabbed Goat).
            + @"|\bgain control of this (?:creature|permanent|artifact)\b[^\n]{0,80}\bonly your opponents may activate");

        // An ability given to the enchanted creature speaks for its controller, so what it gives
        // away comes to you (Custody Battle).
        private static readonly Regex GrantedToEnchantedCreature = Rx(@"\benchanted creature has ""[^""\n]*""");

        private static readonly Regex TokenSteals = Rx(
            @"\btoken with [\w ,]{0,40}""[^""]*gains? control of[^""]*""");

        // A creature exiled off their battlefield and put onto yours (Sothera, the Supervoid). Not
        // one that was dead, which is Reanimate, nor a permanent of yours (Cold Storage).
        private static readonly Regex ExiledThenPutUnderYourControl = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield[^.\n]{0,40}\bunder your control");

        private static readonly Regex ExilesYourOwn = Rx(@"\bexiles? target (?:creature|permanent) you (?:control|own)\b");
    }
}
