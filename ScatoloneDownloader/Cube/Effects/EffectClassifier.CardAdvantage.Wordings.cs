using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The part of <see cref="CardEffect.CardAdvantage"/> read off one wording at a time: the lists for what
    /// gains a card on sight, and for what does so only when it repeats. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool GainsOnSight(string text) =>
            CardsOnSight.Any(p => p.IsMatch(text))
            || (DrawThatMany.IsMatch(text) && !ADrawYouCannotCount.IsMatch(text) && !RummagesThatMany.IsMatch(text))
            || SeveralTokensThatDraw.IsMatch(BloodReminder.Replace(text, " "))
            || DrawAndInvestigate.IsMatch(Parenthetical.Replace(text, " "))
            || RepeatableClue.IsMatch(text) || SeveralClues.IsMatch(text)
            || (ImpulseDraw.IsMatch(text) && StormKeyword.IsMatch(text))
            || MilledCreaturesBackToHand.IsMatch(text)
            || (KeepsEveryCardOfATypeFromAMill.Match(text) is { Success: true } kept && !TribalCard.IsMatch(kept.Value))
            || Abilities(text).Any(a => RevealsAnyNumberIntoHand.IsMatch(a) && !TribalCard.IsMatch(a))
            || ExchangesHandAndGraveyard.IsMatch(text);

        private static bool GainsEachTime(Card card, string text) =>
            Abilities(text).Concat(GrantedAbilities(text)).Any(a => RepeatsWithoutPayingACard(a)
                && (CardsEachTime.Any(p => p.IsMatch(a)) || LandDugUpIntoHand.IsMatch(a)
                    || (RepeatedRevealUntilIntoHand.IsMatch(a) && RevealsUntilATypeIntoHand.IsMatch(a)
                        && !TribalCard.IsMatch(a))
                    || (card.MacroType != MacroType.Spell && CastsACopyOfTheExiledCard.IsMatch(a))))
            || Abilities(text).Any(a =>
                (Discovers.IsMatch(a) || LooksAndCastsOneFree.IsMatch(a)) && AbilityRepeatsAtNoCostToItself(a));

        private static readonly Regex AttackInvestigatesWhenNotCast = Rx(
            @"^whenever [\w ,]{0,40}\battacks,[^\n]*if you don't cast a spell this way, investigate",
            RegexOptions.Multiline);

        // Songbirds' Blessing.
        private static readonly Regex AttackRevealsUntilIntoHand = Rx(
            @"^whenever [\w ]{0,30}\battacks, reveal cards from the top of your library until you reveal [^.\n]{0,80}\.[^\n]{0,80}\bput (?:that card|it) into your hand",
            RegexOptions.Multiline);

        // A card every turn, with no draw written. "Target player" can be you (Denethor, Stone Seer).
        private static readonly Regex BecomesTheMonarch = Rx(@"\b(?:you|target player) becomes? the monarch");

        private static readonly Regex CantripThatReturnsToTheHand = Rx(
            @"\. draw (?:a|one) card\.\n[^\n]*return this card from your graveyard to your hand");

        // One cascade is one card; it must come again (Apex Devastator) or be handed to your spells
        // (Abaddon). Not on a Vehicle's attack (Smoldering Stagecoach).
        private static readonly Regex CascadeMoreThanOnce = Rx(
            @"^cascade, cascade\b"
            + @"|^(?!whenever this vehicle attacks\b)[^\n]*?(?<!\bthis spell )\b(?:has|have|gains?) cascade\b",
            RegexOptions.Multiline);

        // The Bath Song.
        private static readonly Regex ChaptersRepeatACard = Rx(
            @"^[ivx]+(?:, [ivx]+)+ — [^\n]*(?:put that card into your hand|you may play that card|draw two cards, then discard a card)",
            RegexOptions.Multiline);

        private static readonly Regex ControllerExilesThatManyAndPlays = Rx(
            @"its controller may exile that many cards from the top of their library\. they may play those cards");

        // The second copy is paid for once (Taigam). A copied permanent is a token, so permanent, historic
        // and colorless spells stay out, and so does an Adventure's (Lucky Clover).
        private static readonly Regex CopiesYourOwnSpell = Rx(
            @"whenever you cast (?:your |a |an )?(?![\w' ]{0,40}\b(?:(?:permanent|historic|colorless) spell|adventure\b))[\w' ]{0,40}, copy it");

        private static readonly Regex D20DrawOnARepeatingTrigger = Rx(
            @"^(?:whenever|at the beginning of)[^\n]*\broll a d20\.(?:\n[^\n]*)*?\n\d+(?:[–-]\d+)? \| (?:you )?draw (?:a|one) card",
            RegexOptions.Multiline);

        private static readonly Regex DeathDrawRepeatedByEncore = Rx(
            @"\bwhen this creature dies, draw (?:a|one) card\b[\s\S]*\bencore\b");

        // The hand paid can be empty (Case of the Crimson Pulse).
        private static readonly Regex DiscardYourHandThenDrawSeveral = Rx(
            @"discard your hand, then draws? (?:two|three|four|five|six|seven|x|\d+) cards"
            // As many as were discarded is a wheel.
            + @"|discard your hand, then draws? cards equal to(?! the number of cards discarded this way)"
            // Magus of the Wheel.
            + @"|\beach player discards their hand, then draws seven cards");

        // Only this guess at a card name is a card: the wider wording waits on luck (The Clone Saga).
        private static readonly Regex DivinersLockboxGuess = Rx(
            @"choose a card name, then reveal the top card of your library\. "
            + @"if that card has the chosen name, sacrifice this artifact and draw three cards");

        // Leader, Super-Genius.
        private static readonly Regex DrawBeforeEachConnive = Rx(
            @"\bwould connive, instead you draw a card, then that creature connives");

        // Black Panther, Wakandan King.
        private static readonly Regex DrawClosingAMoveThisWay = Rx(
            @"^[^\n:]{1,70}:[^\n]*\. if one or more [^.\n]{0,80} this way, [^.\n]{0,40}\band draw (?:a|one) card\.$",
            RegexOptions.Multiline);

        // Riveteers Confluence.
        private static readonly Regex DrawModeChosenAgain = Rx(
            @"you may choose the same mode more than once[\s\S]{0,200}(?:—|•)\s*(?:you |target player )?draws? a card");

        private static readonly Regex DrawModeEveryTurn = Rx(
            @"hasn't been chosen this turn[\s\S]{0,200}^\W*draw (?:a|one|two) cards?", RegexOptions.Multiline);

        // Glissa Sunslayer. Not bought with a permanent (Gorbag of Minas Morgul), nor when each mode runs
        // once a game, "hasn't been chosen" without "this turn" (Zuko, Conflicted).
        private static readonly Regex DrawModeOnARepeatingTrigger = Rx(
            @"^(?:[\w ]+ — )?(?:whenever|at the beginning)(?![^\n]*sacrifice)(?![^\n]*hasn't been chosen(?! this turn))"
            + @"[^\n]*choose one(?: or more)?[^\n]*—(?:\n•[^\n]*)*?\n•\s*(?:[\w ]+ — )?(?:you )?(?:scry \d+, then )?"
            + @"draw (?:a|one|two) cards?"
            // A loot is no draw mode (Pip-Boy 3000).
            + @"(?!, then discard)",
            RegexOptions.Multiline);

        // Cultivator Colossus.
        private static readonly Regex DrawThenRepeat = Rx(
            @"\byou draw (?:a|one) card\. then repeat this process\b"
            + @"|\bif you do, draw a card and repeat this process\b");

        // The card is already spent, so one would only be the card back (Seasoned Cryomancer).
        private static readonly Regex DrawsSeveralExilingItselfFromTheGraveyard = Rx(
            @"^[^\n:]{0,40}exile this card from your graveyard: draw (?:two|three|four) cards\.?$", RegexOptions.Multiline);

        private static readonly Regex DrawsTwoToTheX = Rx(@"\bdraws 2ˣ cards");

        private static readonly Regex EachDrawsHalfThatMany = Rx(@"\beach draw half that many cards");

        private static readonly Regex EachPlayerDrawsEveryTurn = Rx(
            @"^(?:whenever|at the beginning of)[^\n]*\byou and (?:that|each) player each draw (?:a|one) card",
            RegexOptions.Multiline);

        // Experimental Synthesizer.
        private static readonly Regex EntersOrLeavesImpulse = Rx(
            @"enters or leaves the battlefield, exile the top card of your library\. until end of turn, you may play that card");

        // Selfcraft Mechan.
        private static readonly Regex EntersSacrificeThenDraws = Rx(
            @"\bwhen this [\w]+ enters, you may sacrifice an? [\w ]{1,20}\. when you do,[^\n]{0,100}\bdraw (?:a|one) card");

        // Wall of Mourning; Kianne, Dean of Substance.
        private static readonly Regex ExiledPileIntoTheHandEachTurn = Rx(
            @"^(?:[\w ]+ — )?at the beginning of [^\n]{0,120}\bput a card exiled with this \w+ into (?:your|its owner's) hand"
            + @"|^[^\n:]{1,70}:[^\n]{0,160}\bput a card you own in exile with an? \w+ counter on it into your hand",
            RegexOptions.Multiline);

        private static readonly Regex ExilesOnePerTargetAndPlays = Rx(
            @"\bfor each of them, exile the top card of your library\b[^\n]{0,200}\byou may play the exiled cards");

        private static readonly Regex ExilesTheHandAndDrawsSeven = Rx(
            @"\bexiles all cards from their hand face down and draws seven cards");

        private static readonly Regex FaceDownCardDiesAndIsCast = Rx(
            @"\bwhenever a face-down creature you control dies, [^.\n]{0,60}\. you may cast that card");

        // Solstice Revelations. From an opponent's library too (Nicol Bolas, God-Pharaoh).
        private static readonly Regex FreeCastUntilANonland = Rx(
            @"\b(?:reveal|exile)s? cards from the top of [^.\n]* until (?:you|they) (?:reveal|exile) a nonland card\. "
            + @"(?:until end of turn, )?you may cast (?:that card|it) without paying its mana cost\b");

        // A pile cast free (Collected Conjuring). Cards from outside the game are a wish (Spawnsire of
        // Ulamog).
        private static readonly Regex FreePileOffTheTop = Rx(
            @"\bcast (?:any number of |up to \w+ )?(?:[\w/-]+ ){0,4}?spells (?:with mana value [^.\n]{0,20} )?from among "
            + @"(?![^.\n]{0,60}outside the game)[^.\n]{0,80}without paying their mana costs\b");

        // Jeleva, Nephalia's Scourge. The free cast tells it from your own spells held in exile (Kylox's
        // Voltstrider, Regrowth's).
        private static readonly Regex FreeSpellFromItsPileOnAttack = Rx(
            @"\battacks, you may cast an? [^.\n]{0,40}\bspell from among cards exiled with [^.\n]{1,40} without paying its mana cost");

        // Gates of Istfell. The end of the line keeps out a draw beside a bigger effect (Path to the World
        // Tree).
        private static readonly Regex GainsLifeAndDrawsBySacrificingItself = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}: you gain \d+ life and draws? (?:two|three|four|\d+) cards\.?$",
            RegexOptions.Multiline);

        private static readonly Regex GrantedTriggeredDraw = Rx(
            "\"[^\"\n]{0,80}(?:whenever|at the beginning of)[^\"\n]{0,140}"
            + "draws? (?:a|one) card(?![^\"\n]{0,30}discard)");

        // Ojer Pakpatiq.
        private static readonly Regex GrantsRebound = Rx(@"\bgains? rebound");

        private static readonly Regex GravestormAndAClue = Rx(
            @"\bgravestorm\b[\s\S]{0,300}\binvestigate\b");

        private static readonly Regex GraveyardCardOnEveryHit = Rx(
            @"^whenever [^\n]{0,60}deals combat damage to a player, choose up to one target card in a graveyard\b"
            + @"[^\n]{0,80}\. put that card into its owner's hand",
            RegexOptions.Multiline);

        // A window of one turn plays as many cards as the turn allows (Yawgmoth's Will). One card cast this
        // way is Regrowth alone, hence the plural "spells".
        private static readonly Regex GraveyardWindowForOneTurn = Rx(
            @"you may play lands and cast spells from other players' graveyards this turn"
            + @"|until end of turn, you may (?:play lands and )?cast (?:[\w ]{0,40} )?spells from (?:your|any) graveyards?"
            + @"|\beach [\w ]{0,40}cards? in your graveyard gains? flashback until end of turn"
            + @"|exile target card [^\n]{0,40}from your graveyard\. for each card exiled this way, copy it, "
            + @"and you may cast the copy[^\n]*\noverload\b");

        // Rose, Cutthroat Raider; Mister Gutsy. One Junk made once is a rider.
        private static readonly Regex JunkAgainOrSeveral = Rx(
            @"create x junk tokens"
            + @"|(?:whenever|at the beginning of|at end of combat)[^\n]{0,200}junk token");

        private static readonly Regex LifePaidForADraw = Rx(
            @"^[^\n:]{0,40}pay life equal to [^\n:]{0,80}: draw (?:a|one) card",
            RegexOptions.Multiline);

        // Make Your Own Luck; Allure of the Unknown.
        private static readonly Regex LooksAndKeepsTheRest = Rx(
            @"look at the top \w+ cards? of your library[^\n]{0,200}put the rest into your hand"
            + @"|reveal the top \w+ cards of your library\. an opponent exiles [^\n.]{0,40}from among them, then you put the rest into your hand");

        private static readonly Regex LoyaltyRevealsUntilIntoHand = Rx(
            @"^[+−-]?\d+: reveal cards from the top of your library until you reveal [^.\n]{0,80}\.[^\n]{0,80}\bput (?:that card|it) into your hand",
            RegexOptions.Multiline);

        private static readonly Regex MillHandedBack = Rx(
            @"^[^\n:]{1,70}:[^\n]{0,60}\byou mill (?:a|one) card, then return that card from your graveyard to your hand",
            RegexOptions.Multiline);

        // Milled by the card itself, off your library (Colossal Grave-Reaver) or theirs (Captain N'ghathrod).
        // What other cards milled is Reanimate's.
        private static readonly Regex MilledCardOntoTheBattlefield = Rx(
            @"\bcreature cards? (?:are put into your graveyard from your library, put one of them onto the battlefield"
            + @"|(?:in an opponent's|from that player's) graveyard that was put there from their library this turn"
            + @"(?:\. put it)? onto the battlefield)");

        // Greenhouse // Rickety Gazebo. One taken back is Filter.
        private static readonly Regex MillsAndTakesTwoBack = Rx(
            @"\bmills? \w+ cards?, then return up to (?:two|three|four|five) [\w -]{0,30}cards? from among them to your hand");

        // Sauron's Ransom. A pile out of the graveyard is Regrowth.
        private static readonly Regex PileFromTheTopIntoYourHand = Rx(
            @"(?:top|library)[^\n]{0,200}put (?:that|one) pile into your hand");

        private static readonly Regex PlayLandsAndCastSpellsFromTheGraveyard = Rx(
            @"^you may play lands and cast spells from your graveyard\.", RegexOptions.Multiline);

        private static readonly Regex RevealsTheLibraryAnOpponentChooses = Rx(
            @"\breveal the cards in your library\. an opponent chooses from among them a creature card, a land card, "
            + @"and a noncreature, nonland card\. you put the chosen cards into your hand");

        // Caesar, Legion's Emperor. "Choose one" is a card for a sacrifice.
        private static readonly Regex SacrificeBuysSeveralModes = Rx(
            @"^(?:[\w ]+ — )?whenever[^\n]*you may sacrifice[^\n.]*\. when you do, choose (?:two|three)[^\n]*—"
            + @"(?:\n•[^\n]*)*?\n•\s*(?:you )?draws? (?:a|one|two) cards?",
            RegexOptions.Multiline);

        private static readonly Regex SacrificesAPileForCards = Rx(
            @"sacrifice (?:any number of|x) [^.\n]{1,40}, then draw that many cards");

        // The card for two or more (Infernal Idol), unless one is handed back (Conch Horn).
        private static readonly Regex SelfSacrificeBuysSeveral = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}: ?(?:(?:scry|surveil) \d+, then )?"
            + @"(?:you )?draws? (?:two|three|four|five|six|seven|x|\d+) cards"
            + @"(?![^\n]{0,80}(?:discard|put (?:a|one|\w+) cards? from your hand))",
            RegexOptions.Multiline);

        // Atraxa, Grand Unifier; Niv-Mizzet Reborn. Not the second card a kicker buys "instead" (Consult the
        // Star Charts).
        private static readonly Regex SeveralKeptFromALook = Rx(
            @"put (?:two|three) of those cards into your hand(?![^.\n]{0,20}instead)"
            + @"|put up to (?:two|three) of them into your hand"
            // One in hand and one to play (Expressive Iteration).
            + @"|look at the top three cards of your library\. put one of them into your hand, put one of them on the bottom of your library, "
            + @"and exile one of them\. you may play the exiled card this turn"
            + @"|reveal up to two [\w ]{0,30}cards from among them and put them into your hand"
            + @"|for each card type[^,\n]{0,60}, (?:you may )?put a card of that type from among [^.\n]{0,40}into your hand"
            + @"|for each [\w ]{1,20}, choose a card [^.\n]{0,60}from among them\. put the chosen cards into your hand");

        // More of their cards than the one it costs (Shadow of the Enemy; Ensnared by the Mara).
        private static readonly Regex SeveralOfTheirCardsOnce = Rx(
            @"\bexile all [\w ]{0,30}cards from (?:target|that|an|each) (?:player|opponent)'?s graveyard\. "
            + @"you may cast spells from among (?:those|them|the exiled) cards"
            + @"|\byou may cast (?:a|an|one) [\w ]{0,30}spell from each opponent'?s graveyard"
            + @"|\beach opponent faces a villainous choice — [^\n]{0,120}\byou may (?:cast|play) (?:that card|it)\b");

        // Black Cat, Cunning Thief; Extract Power; Vulcan Mind-Meld.
        private static readonly Regex SeveralOffTheirTop = Rx(
            @"look at the top (?:\w+ )?cards of (?:that|target|each) (?:player|opponent)'?s library"
            + @"[^\n]{0,60}\bexile (?:those cards|them|(?:two|three|four|five|x|\d+) of them)\b"
            + @"[^\n]{0,200}\byou may (?:play|cast) (?:those|them|the exiled) cards"
            + @"|look at the top card of each player's library, then exile those cards face down\. you may play them"
            + @"|\byou look at the top (?:two|three|four|five|x|\d+) cards of their library, then exile them face down\."
            + @"[^\n]{0,160}\bmay play it for as long as it remains exiled");

        private static readonly Regex SliverDamageDraw = Rx(
            @"^whenever a sliver deals combat damage to a player, its controller may draw a card",
            RegexOptions.Multiline);

        private static readonly Regex SpellExiledToCastAgain = Rx(
            @"^whenever you cast [^\n]{0,80}, exile that spell instead of putting it into your graveyard as it resolves",
            RegexOptions.Multiline);

        private static readonly Regex SplicedCantrip = Rx(@"^draw (?:a|one) card\.\s*splice onto\b", RegexOptions.Multiline);

        private static readonly Regex SquadCopiesDraw = Rx(
            @"\bsquad\b[\s\S]*\bwhen [^,\n]{1,60}\benters\b[^,\n]{0,20}, draw (?:a|one) card");

        private static readonly Regex StormSearchesALandIntoTheHand = Rx(
            @"\bsearch your library for a basic land card, reveal (?:it|that card), put it into your hand, then shuffle\.\nstorm\b");

        // The Tenth Doctor.
        private static readonly Regex SuspendsACardOffTheTop = Rx(
            @"\b(?:reveal|exile)[^\n]{0,120}\btop\b[^\n]{0,200}gains suspend\b");

        // Tinybones, Bauble Burglar.
        private static readonly Regex TheirCardsFromExile = Rx(
            @"you may play cards you don't own with [\w ]{1,20} counters on them from exile");

        // Krang & Shredder: the pile grows on every attack. "Cast a card exiled with" alone would also take a
        // pile made once (Lobelia, Defender of Bag End).
        private static readonly Regex TheirDigCastByAnotherTrigger = Rx(
            @"^whenever [^\n]{0,80}\bexiles cards from the top of their library until they exile a nonland card\.\n"
            + @"[^\n]*\bat the beginning of [^\n]{0,120}\byou may cast a card exiled with\b",
            RegexOptions.Multiline);

        // Kheru Mind-Eater.
        private static readonly Regex TheirHandCardForYou = Rx(
            @"\bexiles a card from their hand(?: face down)?\.(?:[^\n]*\n)?[^\n]{0,60}"
            + @"\byou may play (?:that card|lands and cast spells from among those cards)");

        private static readonly Regex TheyDrawTwoYouDrawUpToFour = Rx(
            @"\btarget opponent draws two cards, then you draw up to four cards");

        private static readonly Regex TokenThatTapsToDraw = Rx(@"\btoken with [^\n]{0,100}""\{t\}: draw (?:a|one) card");

        private static readonly Regex UpkeepExilesSeveralIntoPlay = Rx(
            @"^at the beginning of your upkeep, exile the top (?:two|three|four|five|\d+) cards of your library\b"
            + @"[\s\S]{0,120}from among those cards onto the battlefield",
            RegexOptions.Multiline);

        // Warp casts it twice, so the draw on the way out comes twice (Anticausal Vestige).
        private static readonly Regex WarpPaysOnTheWayOutTwice = Rx(
            @"leaves the battlefield, draws?[\s\S]{0,300}\bwarp \{");

        private static readonly Regex[] CardsOnSight =
        [
            SelfSacrificeBuysSeveral, GainsLifeAndDrawsBySacrificingItself, DiscardYourHandThenDrawSeveral,
            EntersSacrificeThenDraws, MillsAndTakesTwoBack, AttackRevealsUntilIntoHand,
            AttackInvestigatesWhenNotCast, CascadeMoreThanOnce, GravestormAndAClue,
            ControllerExilesThatManyAndPlays, GrantedTriggeredDraw, BecomesTheMonarch, SacrificesAPileForCards,
            DrawModeEveryTurn, DrawModeOnARepeatingTrigger, SacrificeBuysSeveralModes, LooksAndKeepsTheRest,
            WarpPaysOnTheWayOutTwice, CopiesYourOwnSpell, PileFromTheTopIntoYourHand, SeveralKeptFromALook,
            ChaptersRepeatACard, JunkAgainOrSeveral, DrawModeChosenAgain, GrantsRebound,
            TheirDigCastByAnotherTrigger, SeveralOffTheirTop, TheirCardsFromExile, TheirHandCardForYou,
            SeveralOfTheirCardsOnce, EntersOrLeavesImpulse, GraveyardCardOnEveryHit, DrawThenRepeat,
            UpkeepExilesSeveralIntoPlay, EachPlayerDrawsEveryTurn, SquadCopiesDraw, MillHandedBack,
            ExilesOnePerTargetAndPlays, TokenThatTapsToDraw, DeathDrawRepeatedByEncore,
            LoyaltyRevealsUntilIntoHand, LifePaidForADraw, SplicedCantrip, DrawClosingAMoveThisWay,
            SpellExiledToCastAgain, D20DrawOnARepeatingTrigger, EachDrawsHalfThatMany, GraveyardWindowForOneTurn,
            ExiledPileIntoTheHandEachTurn, FaceDownCardDiesAndIsCast, DrawBeforeEachConnive, DivinersLockboxGuess,
            DrawsTwoToTheX, ExilesTheHandAndDrawsSeven, RevealsTheLibraryAnOpponentChooses,
            TheyDrawTwoYouDrawUpToFour, SliverDamageDraw, StormSearchesALandIntoTheHand,
            PlayLandsAndCastSpellsFromTheGraveyard, CantripThatReturnsToTheHand,
            DrawsSeveralExilingItselfFromTheGraveyard, MilledCardOntoTheBattlefield, FreePileOffTheTop,
            FreeSpellFromItsPileOnAttack, FreeCastUntilANonland, SuspendsACardOffTheTop,
        ];

        private static readonly Regex DigWhenYourCreatureDies = Rx(
            @"^whenever (?:another |a )?(?:nontoken )?creature you control dies, (?:you may pay \{1\}\. if you do, )?"
            + @"reveal cards from the top of your library until you reveal a creature card\. "
            + @"(?:put that card into your hand and the rest into your graveyard"
            + @"|if its mana value is less than or equal to the number of lands you control, put it onto the battlefield\. "
            + @"otherwise, put it into your hand)",
            RegexOptions.Multiline);

        // Keeper of the Mind.
        private static readonly Regex DrawBehindAHandCount = Rx(
            @"choose target opponent who has at least \w+ more cards in hand than you do as you activate this ability\. "
            + @"draw (?:a|one) card\b");

        private static readonly Regex GuessedDrawOfTheOpponentsHand = Rx(
            @"choose a number greater than 0 and a color\. target opponent reveals their hand\. "
            + @"if that opponent reveals exactly the chosen number of cards of the chosen color, you draw (?:a|one) card");

        private static readonly Regex LandSearchedIntoTheHandAgain = Rx(
            @"^whenever [^\n,]{1,40} (?:deals (?:combat )?damage to (?:a player|an opponent)|attacks(?: while saddled)?), "
            + @"(?:you may )?search your library for "
            + @"an? (?:basic )?(?:land|forest|plains|island|swamp|mountain) card, reveal (?:it|that card), put it into your hand"
            + @"|^[^\n:]{1,70}:\s*search your library for a land card, reveal it, put it into your hand",
            RegexOptions.Multiline);

        // Florian, Voldaren Scion.
        private static readonly Regex LooksExilesOneAndPlaysIt = Rx(
            @"\blook at the top [\w ]{1,20} cards of your library[^\n]{0,120}\bexile one of those cards"
            + @" and put the rest on the bottom of your library[^\n]{0,60}\byou may play the exiled card\b");

        // Ark of Hunger.
        private static readonly Regex MillsOneToPlay = Rx(@"\bmill a card\. you may play that card this turn");

        // River Song's Diary.
        private static readonly Regex OneOfThePileAtRandom = Rx(
            @"\bcards? exiled with this \w+, choose one of them at random\. you may cast it\b");

        // Liar's Pendulum.
        private static readonly Regex OpponentGuessesWhatIsInYourHand = Rx(
            @"\btarget opponent guesses whether a card with that name is in your hand\.[^\n]{0,80}\bdraw a card");

        private static readonly Regex OpponentsTopUntilAHistoricOne = Rx(
            @"\btarget opponent reveals cards from the top of their library until they reveal an? [\w ]{0,30}card\. "
            + @"you put that card onto the battlefield under your control");

        private static readonly Regex PermanentsOffTheTopEveryUpkeep = Rx(
            @"\bexile the top \w+ cards of your library\. put all permanent cards exiled this way onto the battlefield"
            + @"|^at the beginning of each player's upkeep, that player reveals the top card of their library\. "
            + @"if it's an artifact, creature, enchantment, or land card, the player may put it onto the battlefield",
            RegexOptions.Multiline);

        private static readonly Regex RevealsAsManyAsThePowerForOne = Rx(
            @"\breveal a number of cards from the top of your library equal to [^.\n]{0,60}\. put one into your hand and exile the rest");

        private static readonly Regex TheirCardAtRandomCastFree = Rx(
            @"\btarget opponent reveals a card at random from their hand\. if it's an? [\w ]{0,40}card, exile it\. "
            + @"you may cast it without paying its mana cost");

        // Theirs, cast by you (Saruman of Many Colors; Tinybones, the Pickpocket). One of them once is a card
        // for a card (Hama, the Bloodbender), so it is asked of what repeats.
        private static readonly Regex TheirGraveyardCardForYou = Rx(
            @"from (?:(?:an|that|target|each|defending) (?:opponent|player)'?s|their) graveyard\."
            + @"(?: (?:if you do, )?copy (?:the exiled card|that card|it)\.)? "
            + @"you may (?:cast|play) (?:the copy|that card|it|the exiled card)\b"
            + @"|\byou may cast target [^.\n]{0,60}\bcards? from (?:an|that|target|defending) (?:opponent|player)'?s graveyard"
            + @"|\byou may cast an? [\w ]{0,30}spell from (?:an|that|target|defending) (?:opponent|player)'?s graveyard"
            + @"|\beach player mills (?:a|one|two|three|\d+) cards?\.[^\n]{0,120}\byou may cast a spell from among (?:those|the milled) cards");

        // Off their library, for you to play, each time (Rev, Tithe Extractor; Thief of Sanity). The first
        // alternative looks before it exiles.
        private static readonly Regex TheirTopForYou = Rx(
            @"look at the top (?:\w+ )?cards? of (?:that|target|each|their) ?(?:player|opponent)?'?s? ?library"
            + @"[^\n]{0,60}\bexile (?:it|those cards|them|one of them)\b[^\n]{0,120}\byou may (?:play|cast)"
            // The permission may follow a sentence or a price (Reno and Rude). The bottom card is the same
            // (Arvinox, the Mind Flail).
            + @"|\bexile the (?:top|bottom) card of (?:(?:that|target|each) (?:player|opponent)'?s|their) library(?: face down)?\.[^\n]{0,160}\byou may (?:play|cast)"
            // That controller is you, or your teammate (Curse of Hospitality).
            + @"|\bexiles the top card of their library\. until end of turn, that creature's controller may play that card"
            // As many as what was sacrificed (Rakdos, the Muscle).
            + @"|\bexile cards equal to [^.\n]{0,40} from the top of (?:that|target|each) (?:player|opponent)'?s library\."
            + @"[^\n]{0,80}\byou may (?:play|cast) those cards"
            // They dig and you cast (Gríma). The cast is a sentence of its own, unlike a villainous choice's.
            + @"|\bexiles? cards from the top of their library until (?:they|that player) exile [^.\n]{0,80}\. "
            + @"you may (?:cast|play) (?:that card|it)\b"
            // Breeches, Brazen Plunderer.
            + @"|\bexile the top card of each of (?:those|your) opponents'? libraries\.[^\n]{0,40}\byou may play those cards"
            // A counter or the cast (Black Widow, Super Spy).
            + @"|\bexiles cards from the top of their library until they exile a nonland card\. "
            + @"you may put a \+1/\+1 counter on [^.\n]{0,30}\. if you don't, you may cast the exiled nonland card"
            // Xanathar, Guild Kingpin.
            + @"|\byou may play the top card of (?:their|that player's) library"
            // Gonti, Night Minister.
            + @"|\blooks? at the top card of (?:that|target|each) (?:player|opponent)'?s library and exiles? it face down\. "
            + @"(?:you|they) may play that card"
            // Fishing Gear.
            + @"|\bexile the top card of (?:that|target|each|defending) (?:player|opponent)'?s library\. "
            + @"if it'?s an? [\w ]{0,30}card, you may put it onto the battlefield under your control"
            // Dragon's Smile; The Madcap Jester.
            + @"|\bexiles? that many cards from the top of their library\. you may play those cards"
            + @"|\bcauses? one or more cards to be exiled from an opponent'?s library, you may play those cards");

        private static readonly Regex UpkeepExileThreeAndKeepOne = Rx(
            @"^at the beginning of your upkeep, exile the top \w+ cards of your library\.[^\n]{0,300}"
            + @"\byou put a card from among them that wasn't cast this way into your hand",
            RegexOptions.Multiline);

        private static readonly Regex[] CardsEachTime =
        [
            TheirTopForYou, TheirGraveyardCardForYou, OneOfThePileAtRandom, LooksExilesOneAndPlaysIt,
            DrawBehindAHandCount, GuessedDrawOfTheOpponentsHand, OpponentsTopUntilAHistoricOne,
            PermanentsOffTheTopEveryUpkeep, RevealsAsManyAsThePowerForOne, UpkeepExileThreeAndKeepOne,
            TheirCardAtRandomCastFree, LandSearchedIntoTheHandAgain, DigWhenYourCreatureDies, MillsOneToPlay,
            OpponentGuessesWhatIsInYourHand,
        ];

        // One card for each copy (Galvanic Relay). Read from the text, not from the card's keyword list.
        private static readonly Regex StormKeyword = Rx(@"^storm(?: \(|$)", RegexOptions.Multiline);

        private static readonly Regex MilledCreaturesBackToHand = Rx(
            @"\bput each (?:creature|nonland|permanent) card milled this way onto the battlefield\b"
            + @"[^\n]{0,120}\breturn (?:those|the) creatures to their owner's hand");

        // A Clue must be cashed and an impulse replaces its card, so one is a rider: it takes several, or one
        // that comes again.
        // The trigger is not anchored: it often sits mid-line (Obsessive Pursuit).
        private static readonly Regex RepeatableClue = Rx(
            @"^[^\n:]{1,70}:[^\n]{0,120}(?:investigate|clue token)"
            + @"|(?:whenever|at the beginning of)[^\n]{0,200}(?:investigate|clue token)",
            RegexOptions.Multiline);

        private static readonly Regex SeveralClues = Rx(
            @"create (?:two|three|four|five|x|\d+) clue tokens"
            + @"|investigates? (?:twice|(?:three|four|five|six|seven|eight|nine|ten|x|\d+) times)"
            + @"|clue tokens?,? where x|investigate for each|clue token for each");

        // Deduce.
        private static readonly Regex DrawAndInvestigate = Rx(@"\bdraw a card\. investigate\b");

        // Your draw only: "each player draws that many" pays everybody (Teferi's Puzzle Box).
        private static readonly Regex DrawThatMany = Rx(
            @"you (?:may )?draw that many cards|, draw that many cards");

        // One card off the top, so it counts when it comes again (Caparocti Sunborn).
        private static readonly Regex Discovers = Rx(@"\bdiscover (?:\d+|x)\b");

        // Velomachus Lorehold.
        private static readonly Regex LooksAndCastsOneFree = Rx(
            @"look at the top [^.\n]{0,60}cards? of your library[^.\n]{0,60}\. you may cast [^.\n]{0,120}from among them without paying");

        // Each one cashes for a card (Niko).
        private static readonly Regex SeveralTokensThatDraw = Rx(
            "create (?:two|three|four|five|x|\\d+) [\\w ]{0,25}tokens[^\n]{0,80}"
            + "\"[^\"\n]{0,90}draws? (?:a|one) card");

        // As many as you threw away (Fable of the Mirror-Breaker). "Plus one" is a gain (Brass's
        // Tunnel-Grinder).
        private static readonly Regex RummagesThatMany = Rx(
            @"discard (?:(?:up to \w+|any number of) cards|all the cards in your hand)\. if you do, draw that many(?! cards plus)");

        // The creature that is given the ability triggers it again (Blue Mage's Cane).
        private static IEnumerable<string> GrantedAbilities(string text) =>
            Quoted.Matches(text).Select(m => m.Value.Trim('"'));

        // Search for Blex; of a chosen type, which is no tribe (For the Ancestors).
        private static readonly Regex RevealsAnyNumberIntoHand = Rx(
            @"reveal any number of [\w ,/-]{0,40}cards (?:of the chosen (?:creature )?type )?from among them and put (?:them|the revealed cards) into your hand"
            + @"|\blook at the top \w+ cards of your library\. you may put any number of them into your hand\b");

        // Spinner of Souls. Only a trigger: an activation pays something (Sacred Guide).
        private static readonly Regex RepeatedRevealUntilIntoHand = Rx(
            @"^(?:[\w ]{1,20} — )?(?:whenever|at the beginning of)\b",
            RegexOptions.Multiline);

        // Isochron Scepter.
        private static readonly Regex CastsACopyOfTheExiledCard = Rx(
            @"\bcopy (?:the|each) exiled card[^.\n]{0,40}\. (?:if you do, )?you may cast the cop(?:y|ies)");

        // Glamdring, Foe-hammer's Adventure. Lands are out here, a tribe where it is asked.
        private static readonly Regex KeepsEveryCardOfATypeFromAMill = Rx(
            @"\bmill \w+ cards, then put all (?!land cards)([\w ,]{0,40}) cards from among them into your hand");
    }
}
