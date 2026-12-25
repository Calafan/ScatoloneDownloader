using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Steal"/>. The rulings are in
    /// docs/ontology/Steal.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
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

        // Steal was REDEFINED 2026-11-08 (docs/ontology/Steal.md, in its head):
        // you take control of a PERMANENT somebody else controls, for a turn (Ray
        // of Command) or for good (Control Magic, the card). A CARD taken out of
        // their library, hand or graveyard and played is CardAdvantage at most,
        // never this tag ("Sì, solo permanenti"), so the family that stood here
        // went that day with its eleven members (TakesSomebodyElsesCard: their
        // zone and you playing out of it, their graveyard onto your side of the
        // board, "they may play" against a named zone, their spell exiled and
        // cast): 78 hand tags of the 234 were a card of theirs played. With it
        // went "exchange life totals" (Burn since that day), Word of Command's
        // "you control that player" (a card of theirs played, no tag), and the
        // Aura moved, "attach target Aura" (Enchantment Alteration, Crown of the
        // Ages: nobody's control changes, no tag). Reanimating out of THEIR
        // graveyard is Reanimate alone and Bribery is Cheat, ruled the same day.
        //
        // Hoisted out of the rule table: the donation guard below
        // strips the clause that gives a permanent AWAY and then re-runs these,
        // so a card that steals and donates in the same text keeps the tag.
        private static readonly Regex[] StealPatterns =
        [
            // …but not of a SPELL, which is Redirect's (Invert Polarity), nor of
            // what is already YOURS, read 2026-11-08 under the definition: "gain
            // control of target permanent you own but don't control" (Coveted
            // Falcon, CardAdvantage alone by hand) and "each player gains control
            // of all permanents they own" (The Fall of Lord Konda, Removal alone)
            // take nothing from anybody.
            Rx(@"gains? control of(?! (?:target|that) spell)(?![^.\n]{0,40}\b(?:you|they) own\b)"),
            // "AS LONG AS you control enchanted creature" is a condition on the
            // Aura's own creature, not a theft (Mishra's Domination, Buff alone
            // by hand, read 2026-11-03; the one card in the store worded so).
            // "You control target PLAYER during that player's next turn" is the
            // one thing kept that is no permanent, ruled 2026-11-08 ("Steal,
            // eccezione col perché"): for that turn every permanent of theirs is
            // yours to run (Mindslaver, Worst Fears, Secret of Bloodbending).
            Rx(@"(?<!as long as )you control (enchanted|target)"),
            // Removed 2026-11-24: every card "untap target creature … gain
            // control" read is read by the first pattern of this array
            // (measured: no proposal moves).
            // An exchange is a theft you paid for. Five cards, and the only way
            // any of them was ever going to be found.
            Rx(@"exchange control of"),
            // Desertion takes the spell it just countered, which is the only place
            // "under your control" appears without a zone to read it against.
            // Kept 2026-11-08 ("Desertion resta"): the spell ends as a permanent
            // of theirs on your side, where Smirking Spelljacker and Gale's
            // Redirection only cast it, a card of theirs played.
            Rx(@"counter target spell[\s\S]{0,180}onto the battlefield (?:tapped )?under your control"),
            // A permanent exiled and then CAST by you is taken twice over:
            // "Exile target nonland permanent. You may cast that card for as
            // long as it remains exiled" (Abstruse Appropriation, 2026-10-16).
            // A permanent CARD is your own graveyard's (Savvy Trader).
            Rx(@"exile target (?:nonland )?permanent\b(?! cards?\b)[^.\n]{0,30}\. you may (?:cast|play) that card\b"),
        ];

        /// <summary>The mirror image of Steal, and 12 of its 14 false positives:
        /// the card hands a permanent to somebody ELSE. It is the price Jinxed
        /// Idol, Rainbow Vale, Chaos Lord and Stiltzkin pay, or the drawback
        /// Rohgahh and Emberwilde Djinn suffer for not paying upkeep, and Guardian
        /// Beast is the negation ("other players CAN'T gain control").
        /// <para>
        /// The subject sits IMMEDIATELY in front of the verb — all twelve read
        /// "&lt;somebody&gt; gains control", with nothing between but an optional
        /// "may" or "can't". Letting any filler in cost Ray of Command and Magus
        /// of the Unseen, where "untap target creature AN OPPONENT CONTROLS and
        /// gain control of it" puts the victim in front of a verb that is yours.
        /// "An opponent OF YOUR CHOICE gains control of it" is the same subject,
        /// read 2026-11-08 (Khârn the Betrayer hands itself over and took
        /// nothing: CardAdvantage alone, its Steal handed back), and so is
        /// "another player of your choice" (Stardew Valley's permanent you
        /// control, 2026-12-20). "That source's controller gains control of
        /// this creature" hands the card itself to whoever damages it (Crag
        /// Saurian, 2026-12-20).
        /// </para></summary>
        private static readonly Regex GivesControlAway = Rx(
            @"(?:target opponent|an opponent(?: of your choice)?|each opponent|that opponent"
            + @"|another player(?: of your choice)?|target player"
            + @"|that player|other players|they|the player with the most life"
            + @"|that permanent's controller|that source's controller|the attacking player|the player to your right"
            // The controller of what the card answered or hit (Act of Authority, Shuriken), and
            // the attacker who draws before taking it (Coveted Jewel).
            + @"|its controller|that creature's controller|that player draws \w+ cards and)"
            // Turf War passes the players' LANDS around, not itself, and is a Steal.
            + @" (?:may |can't )?gains? control(?! of one of those lands)"
            // The ability that only the OPPONENTS may activate hands the card to
            // them, "{1}: Draw a card. Gain control of this creature and put a -1/-1
            // counter on it. Only your opponents may activate this ability"
            // (Oft-Nabbed Goat, CardAdvantage alone by hand 2026-12-09, a veto:
            // 0 of 1 reviewed tagged; the other two cards that say "gain control of
            // this creature", Emberwilde Djinn and Pumpkin Bombs, are untagged and
            // already read by the donation above).
            + @"|\bgain control of this (?:creature|permanent|artifact)\b[^\n]{0,80}\bonly your opponents may activate");

        /// <summary>An ability an Aura gives to its creature speaks for that
        /// creature's controller: Custody Battle goes on their creature, whose
        /// "target opponent gains control of this creature" hands it to you
        /// (Steal by hand, 2026-12-15). The donation guard does not read it.</summary>
        private static readonly Regex GrantedToEnchantedCreature = Rx(@"\benchanted creature has ""[^""\n]*""");

        /// <summary>A token that steals is the token's, not the card's: Wake the
        /// Dragon makes a Dragon whose combat damage takes an artifact, and was
        /// tagged Tokens alone. The same reading as a token's ping for Removal and
        /// Burn.</summary>
        private static readonly Regex TokenSteals = Rx(
            @"\btoken with [\w ,]{0,40}""[^""]*gains? control of[^""]*""");

        // A creature exiled off an opponent's BATTLEFIELD and then put onto the
        // battlefield under your control is a theft, RULED 2026-11-06 on Sothera,
        // the Supervoid ("-Reanimate, +Steal": "each opponent chooses a creature
        // they control and exiles it … put a creature card exiled with it onto
        // the battlefield under your control"), as Steal.md has Abstruse
        // Appropriation's permanent of theirs exiled and then cast. Not your own
        // permanent exiled (Cold Storage, Synod Sanctum, Northampton Farm).
        private static readonly Regex ExiledThenPutUnderYourControl = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield[^.\n]{0,40}\bunder your control");

        private static readonly Regex ExilesYourOwn = Rx(@"\bexiles? target (?:creature|permanent) you (?:control|own)\b");
    }
}
