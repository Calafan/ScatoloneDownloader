using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Reanimate"/>: another nonland
    /// permanent comes back from the dead onto the battlefield under your control.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Reanimate.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The exile of the dead is asked on its own because its two halves stand on different lines, and
        // the blanking of the first question would take one of them.
        private static bool IsReanimate(Card card, string text) =>
            (ReanimatePatterns.Any(p => p.IsMatch(text)) && ReanimatesSomethingElse(card, text))
            || (ExiledCardOntoTheBattlefield.IsMatch(text) && ExiledFromTheDead.IsMatch(text));

        // Asked again without the returns that are not this tag, so a card with another one keeps it.
        private static bool ReanimatesSomethingElse(Card card, string text)
        {
            string ownRecursion = WithoutHeldUpUndo(WithoutItsOwnRecursion(card, text));
            string forYou = WithoutTribalRecursion(ReanimatedForSomebodyElse.Replace(ownRecursion, " "));
            return ReanimatePatterns.Any(p => p.IsMatch(forYou));
        }

        // Any nonland permanent card, by the type names a card writes it with.
        private const string APermanentCardType =
            @"(?:creature|permanent|artifact|enchantment|planeswalker|battle|aura|equipment|vehicle|saga)";

        // The runs allow commas and slashes, where a card lists its types and targets, but no full stop.
        private static readonly Regex[] ReanimatePatterns =
        [
            // The room before "from" is for the longest lists of targets (Relive the Past). "Of your
            // graveyard" is the top creature card (Shallow Grave).
            Rx(@"return[\w ,'\-/]{0,130}(?:from|of)[\w ,'\-/]{0,30}graveyards?(?: that [\w ']{0,40})? to the battlefield"),
            // The targets first, "put them" two sentences on (Command the Dreadhorde).
            Rx(@"target [\w ,'\-/]{0,60}cards? in (?:a |your |their )?graveyards?\.[^\n]{0,160}\bput them onto the battlefield under your control"),
            // PUT instead of RETURN, the graveyard named in any way (Fire Nation Salvagers, Bone Dancer).
            // Whole words, or the "in" of "defending" would stand for the zone.
            Rx(@"put[\w ,'\-/]{0,60}\b" + APermanentCardType + @"\b[\w ,'\-/]{0,40}?\bcards?\b[\w ,'\-/]{0,50}?\b(?:from|in|of)\b"
                + @"[\w ,'\-/]{0,40}graveyards?[\w ,'\-/]{0,40}onto the battlefield"),
            // Picked at random there (Tariel, Reckoner of Souls).
            Rx(@"\bcreature card at random from (?:target|an) opponent's graveyard\. put that card onto the battlefield"),
            // A token copy of the card, which enters as the card would (Anikthea, Hand of Erebos). Not a copy
            // of this creature (Uchuulon) or of a token you control (Selesnya Eulogist).
            Rx(@"\b" + APermanentCardType + @" cards?\b[\w ,'\-/]{0,60}?(?:from|in)[\w ,'\-/]{0,40}graveyard"
                + @"[\s\S]{0,140}(?:token that's a copy(?! of (?:this \w+|a creature token you control))|token cop|tokens that are copies)"
                + @"|graveyards?\b[\s\S]{0,80}creature cards? exiled this way[\s\S]{0,60}token that's a copy"),
            // The Aura that brings back the card it enchants (Animate Dead).
            Rx(@"(?:return|put) enchanted creature card (?:on)?to the battlefield"),
            // The verb before the card, in the order of the lines below:
            // - a target (Squirming Emergence), or all the cards of a kind (Faith's Reward);
            // - several chosen, returned "each of them" or some at random (Sinister Waltz);
            // - a permanent card from among those exiled from your graveyard (Winter, Cynical Opportunist);
            // - "put onto the battlefield" (Myojin of Grim Betrayal), except cards that come back as Food
            //   artifacts, since no creature returns (Supper for Spiders).
            Rx(@"return to the battlefield (?:up to \w+ )?(?:another )?target[\w ,'\-/]{0,60}cards? (?:in|from)[\w ' ]{0,25}graveyard"
                + @"|return to the battlefield all [\w ,'\-/]{0,60}cards? in your graveyard"
                + @"|choose [^.\n]{0,80}creature cards?[^.\n]{0,60}graveyard\. return (?:each of them|\w+ of them(?: at random)?) to the battlefield"
                + @"|exile [^.\n]{0,60}cards? from your graveyard[^.\n]*\. if you do, put (?:a|an|one) [^.\n]{0,30}(?:card|permanent)[^.\n]{0,20}from among them onto the battlefield"
                + @"|put onto the battlefield[\w ,'\-/]{0,40}creature cards? (?:in|from)[\w ,'\-/]{0,20}graveyards?(?![^\n]*\bthey are food artifacts\b)"),
            // To the hand, or onto the battlefield instead (Zuko's Conviction).
            Rx(@"(?:target|up to \w+ target) [\w ,'\-/]{0,40}cards? (?:from|in) your graveyard\b[^\n]{0,160}?"
                + @"\bput (?:it|that card|one of those cards)\b[^.\n]{0,60}onto the battlefield"),
            // The mass swap (Living Death).
            Rx(@"exiles? all creature cards from their graveyards?[^.\n]{0,100}puts? all cards they exiled this way onto the battlefield"),
            // A card chosen there and put or returned in the next sentence (Breach the Multiverse; Drana, the
            // Last Bloodchief). Not one put there from a library, which was milled and never died (Captain
            // N'ghathrod), and not a return that hangs on an "if" (Bortuk Bonerattle).
            Rx(@"\b" + APermanentCardType + @"\b[\w ,']{0,30}?cards? in [\w ']{0,30}graveyard(?! that was put there from (?:their|your|that player's) library)(?: that [\w ']{0,60})?\. "
                + @"(?:put (?:those cards|that card|them|it) onto the battlefield|(?:you )?return (?:those cards|that card|them|it) to the battlefield(?! if\b))"
                // Chosen, and returned after something else is paid (Victimize).
                + @"|creature cards? (?:in|from) your graveyard[^\n]{0,160}\breturn (?:each card chosen this way|the other|the chosen cards) to the battlefield"),
            // Taken as it reaches the graveyard "from anywhere" (Lorcan, Warlock Collector). A milled one
            // says "this way" or "from their library", and is not read.
            Rx(@"creature cards? (?:is|are|were) put into [\w ']{0,30}graveyard(?! this way\b| from (?:your|their|that player's) library\b)"
                + @"[^\n]{0,120}?\bput (?:it|one of them|that card) onto the battlefield"),
            // A library or a graveyard searched for it (Invasion of Ikoria).
            Rx(@"search your library and/or graveyard for[^.\n]{0,60}creature card[^.\n]{0,80}put it onto the battlefield"),
            // Each creature of yours that dies (Valkyrie's Call).
            Rx(@"whenever (?:a|another) [^.\n]{0,40}creature you control dies, return that card to the battlefield"),
            // The creature an Aura is on (False Demise), or any of yours with the enchantment as the price
            // (Angelic Renewal). "Under your control", because Abduction hands it back to its owner.
            Rx(@"when(?:ever)? enchanted creature dies, return (?:that card|it) to the battlefield under your control"
                + @"|whenever a creature is put into your graveyard from the battlefield[^\n]{0,80}return that card to the battlefield"),
            // A free cast that can land a permanent (Counterpoint; Shiko, Paragon of the Way's copy). A real
            // alternative cost skips the mana cost too (Anrakyr the Traveller). Never "cast this", the card
            // casting itself (Scourge of Nel Toth).
            Rx(@"cast (?!this\b)(?:a |an |target )?[\w ,'\-/]{0,40}\b(?:creature|permanent|nonland|artifact|enchantment|planeswalker)\b[\w ,'\-/]{0,60}"
                + @"from your (?:hand or )?graveyard[^.\n]{0,80}(?:without paying|rather than paying (?:its|their) mana costs?)"
                + @"|\b(?:creature|permanent|nonland) card[\w ,'\-/]{0,40}from your graveyard\. copy it, then you may cast the copy without paying"),
            // The zone after the battlefield, with the hand as the other choice (Nissa of Shadowed Boughs).
            Rx(@"\bput (?:a |an |up to \w+ )?(?:creature|permanent) cards?[\w ,'\-/]{0,80}onto the battlefield from your hand or (?:your )?graveyard"),
        ];

        // The return half: a card this card exiled is put onto the battlefield (Ghost Vacuum).
        private static readonly Regex ExiledCardOntoTheBattlefield = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield"
            + @"|put the exiled cards onto the battlefield");

        // The exile half, which says the card was dead: exiled from a graveyard, as it died or instead of
        // dying (The Darkness Crystal). A blink of your own fails here (Safe Haven), and so does the top
        // of a library (Journey to the Lost City). Steal reads it too.
        private static readonly Regex ExiledFromTheDead = Rx(
            @"\bexiles? [^.\n]{0,100}\bfrom\b[^.\n]{0,40}\bgraveyards?\b"
            + @"|\bexiles? (?:target player's|their|your|each opponent's|each player's|its controller's|that player's|all) graveyards?"
            + @"|(?:\bdies|is put into (?:a|your|an opponent's|its owner's) graveyard(?: from the battlefield)?"
            + @"|you sacrifice (?:another|a) (?:nontoken )?creature)[^.\n]{0,40}\bexile (?:it|that card|that creature|them)\b"
            + @"|\bwould die, (?:instead )?exile it");

        // Put back for its owner or an opponent (Reincarnation), by each OTHER player for themselves
        // (Enslaved Horror), or unless any player pays to stop it (Aether Rift).
        private static readonly Regex ReanimatedForSomebodyElse = Rx(
            @"[^.\n]*(?:an opponent's|its owner's|that player's) graveyard to the battlefield under "
            + @"(?:their|its owner's|the control of)[^.\n]*"
            + @"|[^.\n]*\beach other player (?:may )?returns?[^.\n]{0,60}graveyard to the battlefield[^.\n]*"
            + @"|[^.\n]*\breturn it from your graveyard to the battlefield unless any player pays[^.\n]*");

        // What died this turn brought back by a card you hold up is a save, which is Protection (Brought
        // Back). A line that starts with a trigger is not held up and stays (Gerrard, Weatherlight Hero).
        private static readonly Regex HeldUpUndoOfThisTurn = Rx(
            @"^(?!(?:when|whenever|at)\b)[^\n]*\bin your graveyard that (?:was|were) put there from the battlefield this turn\b[^\n]*",
            RegexOptions.Multiline);

        // The same return on another line of such a card (Revivify's d20 rows).
        private static readonly Regex ThoseCardsBackToTheBattlefield = Rx(
            @"^[^\n]*\breturn (?:those cards|them|it|that card)\b[^\n]*\bto the battlefield\b[^\n]*",
            RegexOptions.Multiline);

        private static string WithoutHeldUpUndo(string text) =>
            HeldUpUndoOfThisTurn.IsMatch(text)
                ? ThoseCardsBackToTheBattlefield.Replace(HeldUpUndoOfThisTurn.Replace(text, " "), " ")
                : text;
    }
}
