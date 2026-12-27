using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The part of <see cref="CardEffect.CardAdvantage"/> about casting: cards played from exile, from the
    /// library or from the graveyard, and spells that pay you every time. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool CastsAStream(Card card, string text)
        {
            string rest = WithoutSelfSacrificeByName(card, text);
            string open = TribeOrACardType.IsMatch(rest) ? rest : WithoutTribalRecursion(rest);
            return CastsAStreamFromElsewhere.IsMatch(open)
                && !ExilesYourOwnAndPlaysItBack.IsMatch(rest) && !PaysAClueForTheCast.IsMatch(rest)
                && (RepeatableWording.IsMatch(rest) || StandingPermission.IsMatch(rest));
        }

        private static bool PlaysWhatItExiles(Card card, string text)
        {
            bool spell = card.MacroType == MacroType.Spell;
            bool impulse = Abilities(text).Any(a => ImpulseDraw.IsMatch(a) && !ImpulseOnlyForATribe.IsMatch(a)
                && AbilityRepeats(spell ? ForOneTurnOnly.Replace(a, "") : a));

            return impulse || ExileSeveralAndPlayThem.IsMatch(text)
                || (ExileAndPlayFromThere.IsMatch(Parenthetical.Replace(text, " "))
                    && !ThePileIsTheirsAlready.IsMatch(text) && !TutoredIntoExile.IsMatch(text)
                    && !(spell && RevealsANonlandAndCastsItOnce.IsMatch(text)));
        }

        private static bool GainsOnEveryCast(string text) =>
            ((OneDrawButTwoCasts.IsMatch(text) || OneRegrowthButTwoCasts.IsMatch(text))
                && CastsItselfASecondTime.IsMatch(text) && !PaysACardForTheSecondCast.IsMatch(text))
            || (OwnCascade.IsMatch(text) && CastsItselfASecondTime.IsMatch(Parenthetical.Replace(text, " ")))
            || (TheirGraveyardCardForYou.IsMatch(text) && CastsItselfASecondTime.IsMatch(text))
            || OneDrawOnceIsSeveral(text);

        // Exiled and played from there: a dig, a pile that grows (Evendo Brushrazer), a pile taken into the
        // hand (Necropotence), one cast free (Etrata), the top of somebody else's library (Vaan).
        private static readonly Regex ExileAndPlayFromThere = Rx(
            // Not exiled only to count its mana value (Undying Flames).
            @"exiles? cards? from the top of your library until you exile a nonland card"
            + @"(?!\. [^.\n]{0,40}\bdeals damage [^.\n]*\bequal to that card's mana value)"
            + @"|(?:play|cast) (?:any number of |all |the )?(?:cards?|spells?|them)"
            + @"[\w ,'-]{0,30}exiled (?:with|this way|by)"
            + @"|you may cast the exiled cards?"
            + @"|exiles? the top card of your library face down[^\n]{0,90}(?:put )?that card into your hand"
            // "Exiled with it" needs "all": Toluz, Clever Conductor only gives back what it discarded.
            + @"|cards?[\w ]{0,12}exiled with this [\w]+ into (?:your|their owners?'?s?'?) hands?"
            + @"|all cards exiled with it into (?:your|their owners?'?s?'?) hands?"
            + @"|(?:cast|play) (?:a |any number of )?(?:spells?|cards?)[\w ,'-]{0,40}"
            + @"from among (?:the |cards )?exiled"
            // The pile named by its counter (Grolnok, the Omnivore). A line of its own: behind a trigger it
            // is one cast per event (The Dragon-Kami Reborn).
            + @"|(?<=\n|^)you may (?:play lands and )?cast spells from among cards (?:you own |your opponents own )?in exile "
            + @"(?:you own |your opponents own )?with \w+ counters on them"
            // The window is short so as not to run past a price (Reno and Rude); "one of those" is a choice
            // (Fire Lord Ozai).
            + @"|exiles? the top (?:\w+ )?cards? of (?:that|target|each|their) ?(?:player|opponent)?'?s? ?library"
            + @"[^\n]{0,40}(?:you )?may [\w ]{0,25}(?:cast|play)(?! one of those)");

        // One card on a spell cast twice is two (Unending Whisper), also after a selection (Scour All
        // Possibilities), of a type (Tapping at the Window), or on a condition (Cling to Dust).
        private static readonly Regex OneDrawButTwoCasts = Rx(
            @"^(?:(?:scry|surveil) \d+, then )?draw a card\."
            + @"|^look at the top (?:two|three|four|five|x|\d+) cards of your library\. "
            + @"put one of them into your hand and the (?:rest|other)\b"
            + @"|^look at the top (?:two|three|four|five|six|seven|x|\d+) cards of your library\. "
            + @"you may reveal an? [\w ]{1,30} card from among them and put it into your hand\b"
            + @"|^exile target card from a graveyard\. if it was a creature card, you gain 3 life\. otherwise, you draw a card\.",
            RegexOptions.Multiline);

        // The second cast pays a card too (Radical Idea).
        private static readonly Regex PaysACardForTheSecondCast = Rx(@"^jump-start\b", RegexOptions.Multiline);

        // Inspiration from Beyond. A card type or none, not a tribe.
        private static readonly Regex OneRegrowthButTwoCasts = Rx(
            @"\breturn (?:target|an?|up to one target) "
            + @"(?:(?:instant or sorcery|creature|artifact|enchantment|land|permanent|nonland) )?"
            + @"card from your graveyard to your hand\b");

        // A pile taken from what they already had (Azula, Hama, Null Summoner, Smirking Spelljacker) is one
        // card for one. The top of their library is a card nobody had yet.
        private static readonly Regex ThePileIsTheirsAlready = Rx(
            @"exiles? an? [\w ]{0,20}(?:creature|permanent) they control"
            // Three zones in one sentence (Crabomination).
            + @"|exiles? [\w ,]{0,60}card at random from their (?:graveyard|hand)"
            + @"|cards? from (?:that|target|an) (?:player|opponent)'?s graveyard"
            + @"|reveals their hand\. you choose an? [\w ]{0,20}card from it\. exile that card"
            + @"|exile target spell\b");

        // Out of the graveyard or exile, asked only of what you can go back to. "This card" is the reminder
        // of flashback and warp.
        private static readonly Regex CastsAStreamFromElsewhere = Rx(
            // The land may come first (Kagha, Shadow Archdruid) and have a zone of its own (Serra Paragon).
            @"you may (?:play a (?:\w+ )?land(?: from your graveyard)? or )?cast (?!this card|it\b)[\w ,'-]{0,40}(?:spells?|cards?)[\w ,'-]{0,40} "
            + @"from (?:among )?(?:cards in )?your graveyard"
            // Iroh, Grand Lotus.
            + @"|cards? in your graveyard ha(?:s|ve) flashback"
            + @"|you may (?:cast|play) (?!this card|it\b)[\w ,'-]{0,40}(?:spells?|cards?) from exile"
            + @"|(?:spells?|cards?)[\w ,'-]{0,20}(?:can be cast|may be cast) from your graveyard"
            // Tersa Lightshatter. Narrow, because escape and delve exile from the graveyard as a cost.
            + @"|exiles? [\w ,'-]{0,30}cards? [\w ,'-]{0,20}from your graveyard"
            + @"[^\n]{0,60}you may play (?:that card|it)\b"
            // Conspiracy Theorist.
            + @"|exiles? one of them from your graveyard[^\n]{0,60}you may (?:cast|play) (?:that card|it)\b"
            // Conduit of Worlds.
            + @"|choose target [\w ]{0,30}card in your graveyard[^\n]{0,80}you may cast that card"
            // Coram, the Undertaker.
            + @"|you may (?:play|cast) [\w ,'-]{0,40}(?:spells?|cards?) from among cards in graveyards");

        // These stand every turn with no trigger word to show it.
        private static readonly Regex StandingPermission = Rx(
            @"once during each of your turns|during your turn,|each of your turns");

        // Rundvelt Hordemaster. Not TribalCard, which also reads a tribe in the trigger (Harnesser of
        // Storms).
        private static readonly Regex ImpulseOnlyForATribe = new(
            @"\b[Ii]f it's an? " + ACreatureType + @" (?:creature )?card, you may (?:cast|play)\b",
            RegexOptions.CultureInvariant);

        // Several off the top, yours or theirs (Three Wishes, Outrageous Robbery). One is the impulse, a
        // rider. Theirs only if the card then plays them or puts them onto the battlefield (Lord of the
        // Void): exiled to name a spell to counter, they never reach you (Grimoire Thief).
        private static readonly Regex ExileSeveralAndPlayThem = Rx(
            @"exiles? the top (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards?"
            + @"[^\n]{0,160}(?:you may (?:play|cast)|may play|may cast)"
            + @"|exiles? the top \w+ cards? of (?:target |that )?(?:opponent|player)(?=[\s\S]*\b(?:play|cast|onto the battlefield)\b)"
            // Virtue of Courage.
            + @"|exiles? that many cards from the top of your library[^\n]{0,60}you may play"
            // Neriv, Crackling Vanguard.
            + @"|exiles? a number of cards from the top of your library[^\n]{0,160}you may play those cards");

        private static readonly Regex ImpulseDraw = Rx(
            @"exiles? the top [\w ]{0,20}(?:card|cards) of your library"
            + @"[^\n]{0,90}(?:you may (?:look at and )?(?:play|cast)|may play (?:it|them|that card))");

        private static readonly Regex OwnCascade = Rx(@"^cascade\b", RegexOptions.Multiline);

        private static bool OneDrawOnceIsSeveral(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            int oneShotDraws = Abilities(own).Count(a => OneDrawOnce.IsMatch(a)
                && !a.Contains("discard", StringComparison.OrdinalIgnoreCase));
            return oneShotDraws >= 2 || (oneShotDraws == 1 && EntriesOf(text) >= 2);
        }

        // On an instant or a sorcery this window lasts one turn, so it does not repeat (Waltz of Rage).
        private static readonly Regex ForOneTurnOnly = Rx(@"(?<=until end of turn, )whenever ");

        // A type joined to a tribe is open to others (Arcade Gannon). Case-sensitive on the type.
        private static readonly Regex TribeOrACardType = new(
            @"\b(?:artifact|enchantment|instant|sorcery|planeswalker|land|permanent) (?:or|and/or) [A-Z]",
            RegexOptions.CultureInvariant);

        // The same card coming back (Norin, Swift Survivalist).
        private static readonly Regex ExilesYourOwnAndPlaysItBack = Rx(
            @"\byou control\b[^.\n]{0,60}, you may exile it\. you may (?:play|cast) that card from exile");

        // A card for a card (The Fugitive Doctor).
        private static readonly Regex PaysAClueForTheCast = Rx(
            @"you may sacrifice a clue\. when you do,[^\n]{0,120}\b(?:flashback|cast)\b");

        // Spent by its name the ability runs once (Vohar, Vodalian Desecrator). The line is blanked, so a
        // cast on another line still counts.
        private static string WithoutSelfSacrificeByName(Card card, string text) =>
            CostSacrificingItsName(card) is string cost
                ? Regex.Replace(text, cost + @"\b[^\n:]{0,30}:[^\n]*$", " ", ByNameOptions)
                : text;

        // The one card of the tutor (Beseech the Mirror).
        private static readonly Regex TutoredIntoExile = Rx(
            @"search your library for [^.\n]{0,40}exile it"
            + @"|search your library for [^.\n]{0,120}\. exile that card, then shuffle\. you may cast the exiled card");

        // The spell for the card it finds (Creative Technique).
        private static readonly Regex RevealsANonlandAndCastsItOnce = Rx(
            @"reveal cards from the top of (?:it|your library) until you reveal a nonland card\. exile that card"
            + @"[^\n]{0,80}\. you may cast the exiled card without paying");
    }
}
