using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.CardAdvantage"/>: more cards for you than you paid, the
    /// card itself included. The rulings are in docs/ontology/CardAdvantage.md. Part of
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

        private static bool DrawsForYou(Card card, string text) =>
            CardAdvantagePatterns.Any(p => p.IsMatch(text))
            && !HandsBackWhatItDraws(card, text) && !DrawsOnlyOnce(card, text) && !DrawsOnlyForATribesSpell(card, text)
            && !ADrawYouCannotCount.IsMatch(text) && !OnlySomebodyElseDraws(text);

        private static bool HandsBackWhatItDraws(Card card, string text) =>
            Loots(CyclingReminder.Replace(text, " "))
            || (Cycling.IsMatch(text) && !DrawsBesidesItsCycling(card, text))
            || ReplacesTheDraw.IsMatch(text) || EachPlayerMayLoot.IsMatch(text)
            || AdditionalCostDiscard.IsMatch(text) || PaysACardPerActivation(text) || DrawPaidForWithACard.IsMatch(text)
            || (BloodReminder.IsMatch(text) && !YouDraw.IsMatch(BloodReminder.Replace(text, " ")));

        private static bool Loots(string text) => Loot.IsMatch(TheirDiscardYourDraw.Replace(text, " "));

        private static bool DrawsOnlyOnce(Card card, string text) =>
            (DrawBySacrificingItself.IsMatch(text) && !DrawGrantedToOtherPermanents.IsMatch(text)
                && !SacrificeRefundedByACopy.IsMatch(text) && !AnotherAbilityDrawsAgain(text))
            || SpendsItselfOutOfTheGraveyard(text) || SpendsItselfWithoutAColon.IsMatch(text)
            || DrawByExilingItself.IsMatch(text) || DrawsOnceBySacrificingItsName(card, text)
            || DrawOnceOnly.IsMatch(text) || DrawsOnceThenTransforms.IsMatch(text);

        private static bool OnlySomebodyElseDraws(string text)
        {
            string yours = TriggersOffDrawing.Replace(TheirDraw.Replace(text, " "), " ");
            return yours != text && !YouDraw.IsMatch(OneDrawOnce.Replace(yours, " "));
        }

        private static bool LootComesOutAhead(Card card, string text) =>
            text.Split('\n').Any(line => CardsLeftByTheLoot(line, text) > 0)
            || (Loots(Parenthetical.Replace(text, " ")) && AnotherAbilityDrawsOnItsOwn(card, text));

        private static int CardsLeftByTheLoot(string line, string text)
        {
            int left = DrawsThenDiscards.Matches(line).Select(m => DrawnMinusPaid(m.Groups[1].Value, m.Groups[2].Value))
                .Concat(DiscardsThenDraws.Matches(line).Select(m => DrawnMinusPaid(m.Groups[2].Value, m.Groups[1].Value)))
                .Concat(DrawsThenPutsBack.Matches(line).Select(m => DrawnMinusPaid(m.Groups[1].Value, m.Groups[2].Value)))
                .DefaultIfEmpty().Max();

            if (!TheLootRepeats(line) && !CastsItselfASecondTime.IsMatch(text))
            {
                left--;
            }

            if (AdditionalCostDiscard.IsMatch(text) || ActivationCostDiscard.IsMatch(line))
            {
                left--;
            }

            return left;
        }

        private static int DrawnMinusPaid(string drawnWord, string paidWord)
        {
            int drawn = CardCount(drawnWord), paid = CardCount(paidWord);
            return drawn > 0 && paid > 0 ? drawn - paid : 0;
        }

        private static bool TakesTheTopFew(string text) =>
            Abilities(ExploreReminder.Replace(text, " ")).Any(a =>
                (TopFewIntoYourHand.IsMatch(a) || SearchesSeveralIntoYourHand.IsMatch(a))
                && !TargetedByYourOwnSecondCard.IsMatch(a)
                && (AbilityRepeatsAtNoCostToItself(a) || EntersTwiceWithOffspring(text, a)));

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

        private static bool GainsOnEveryCast(string text) =>
            ((OneDrawButTwoCasts.IsMatch(text) || OneRegrowthButTwoCasts.IsMatch(text))
                && CastsItselfASecondTime.IsMatch(text) && !PaysACardForTheSecondCast.IsMatch(text))
            || (OwnCascade.IsMatch(text) && CastsItselfASecondTime.IsMatch(Parenthetical.Replace(text, " ")))
            || (TheirGraveyardCardForYou.IsMatch(text) && CastsItselfASecondTime.IsMatch(text))
            || OneDrawOnceIsSeveral(text);

        private static bool GainsOffTheTop(string text) =>
            (SeveralPutFromAmongThem.IsMatch(text) && !MassSwap.IsMatch(text))
            || Abilities(Parenthetical.Replace(text, " ")).Any(a =>
                (FreeCardOffTheTop.IsMatch(a) && AbilityRepeats(a))
                || (RepeatsWithoutPayingACard(a) && (FreeCastUntilAQualifiedNonland.IsMatch(a) || KeepsWhatItPutsIntoPlay(a))));

        private static bool KeepsWhatItPutsIntoPlay(string ability) =>
            (RevealedOntoTheBattlefield.IsMatch(ability) || OneChosenOffTheTop.IsMatch(ability)
                || (SeveralCappedFromAmongThem.IsMatch(ability) && !ability.TrimStart().StartsWith('−')))
            && !SwapsYourOwn.IsMatch(ability) && !SacrificedAtTheEndStep.IsMatch(ability);

        private static bool GainsACardAndSelects(Card card, string text) =>
            DrawThenDiscardUnlessGainsWhenMet(card, text) || LootInsteadDrawsMore.IsMatch(text)
            || SurveilsEveryTimeKeepsWhatFits(text) || PaysAPermanentOrACardForTheDraw(card, text)
            || OneOfEachKeywordFromTheTop.IsMatch(text);

        // The top of the library played as a second hand (Glarb). Not cascade's reminder, nor a dig on the
        // cast of "this spell" (Old Stickfingers), which come once, nor when only a tribe may be cast
        // (Hakoda, Selfless Commander).
        private static readonly Regex SecondHandOnTop = Rx(
            @"(?:play|cast|plot)(?! this spell, (?:exile|reveal) cards from the top of your library until)" + NotOnlyATribesSpells
            + @"[\w ,'\d]{0,60}from the top of your library"
            // The look alone is no second hand (Vesuvan Drifter): the card must also play from there, or
            // explore (Glowcap Lantern).
            + @"|look at the top card of your library any time(?=[\s\S]*(?:\b(?:play|cast)\b" + NotOnlyATribesSpells
            + @"[^\n]{0,60}\b(?:top card|from the top)\b|\bexplores\b))"
            // The bracket keeps out mill's reminder (Tablet of Discovery).
            + @"|you may (?:play|cast)[^\n(]{0,60}top card of your library"
            // Looked at first and cast after (Planetarium of Wan Shi Tong). Not "exile the top card", which
            // is a one-card impulse.
            + @"|(?:looks? at|reveals?) the top card of your library"
            + @"[^\n]{0,60}you may (?:cast|play) (?:that card|it)\b");

        // One card once replaces the card that drew it. It takes two or more, or a draw you can go back to:
        // an activated ability or a recurring trigger, not an enters trigger. The windows are short because
        // further on the draw is often somebody else's.
        private static readonly Regex[] CardAdvantagePatterns =
        [
            Rx(@"draws? (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards"),
            Rx(@"^[^\n:]{1,70}:[^\n]{0,100}draws? (?:a|one) card", RegexOptions.Multiline),
            // Paid with another permanent the draw may sit further on (Priest of Forgotten Gods).
            Rx(@"^[^\n:]{0,60}\bsacrifice [^\n:]{0,60}\b(?:another|other)\b[^\n:]{0,60}:[^\n]*\bdraws? (?:a|one) card",
                RegexOptions.Multiline),
            // A Spacecraft prints "3+ | " in front (Uthros Research Craft).
            Rx(@"^(?:\d+\+ \| )?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card", RegexOptions.Multiline),
            // Yours, past the window (Gandalf, Westward Voyager; Davros).
            Rx(@"^(?:whenever|at the beginning of)[^\n]*(?:\botherwise, you draw a card|villainous choice — you draw a card)",
                RegexOptions.Multiline),
            // The opponent chooses, and either way you are paid (Cmdr. Troi, Outgoing Empath).
            Rx(@"^[^\n:]{1,70}:[^\n]*\bif they don't, you draw (?:a|one) card", RegexOptions.Multiline),
            // One sentence in front of the trigger (Rowen), no more.
            Rx(@"^[^\n]{0,70}\. (?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                RegexOptions.Multiline),
            // A window opened once draws on every event (Warhost's Frenzy).
            Rx(@"[.,] whenever\b[^.\n]{0,120}\bthis turn, (?:you )?draws? (?:a|one) card"
                + @"|\buntil (?:end of turn|your next turn), whenever\b[^.\n]{0,120}, (?:you )?draws? (?:a|one) card"),
            // Every draw of the turn is moved to you (Plagiarize).
            Rx(@"\buntil end of turn, if target player would draw a card, instead that player skips that draw and you draw a card"),
            // An enters trigger joined to one that repeats (Up the Beanstalk), or a draw closing a long
            // trigger (Erestor of the Council), also behind a condition (Aradesh, the Founder).
            Rx(@"^when [^\n,]{0,60} and (?:whenever|at the beginning of)[^\n]{0,160}\bdraw (?:a|one) card"
                + @"|^(?:whenever|at the beginning of)[^\n]*(?:\band you draw (?:a|one) card|\. (?:then )?draw (?:a|one) card\.$"
                + @"|\. (?:then )?if [^.\n]{0,80}, (?:you )?draw (?:a|one) card\.(?: \([^)\n]*\))?$)",
                RegexOptions.Multiline),
            // Éowyn, Shieldmaiden; Galadriel, Elven-Queen.
            Rx(@"^(?:will of the council — )?at the beginning of combat on your turn,[^\n]*(?:\. then if you control [^,\n]{0,40}, draw (?:a|one) card\.$"
                + @"|guidance gets more votes or the vote is tied, draw (?:a|one) card\.$)",
                RegexOptions.Multiline),
            // Arcane Bombardment.
            Rx(@"then copy each card exiled with this \w+\. you may cast any number of the copies"),
            // Shadow of the Second Sun.
            Rx(@"there is an additional beginning phase"),
            // "May draw up to" is an offer to everybody (Truce).
            Rx(@"draws? (?:an|\w+) additional cards?|(?<!may )draws? up to \w+ cards"),
            // As many as were discarded is a wheel, which is Filter (Change of Fortune, Borrowed Knowledge).
            Rx(@"(?<!\bthey )draws? a card for each(?! card you've discarded)"
                + @"|draws? cards equal to(?! the number of cards discarded this way)"),
            // All of a kind can be more than one (Beluna Grandsquall).
            Rx(@"\bmills? (?:\w+|x) cards\.? (?:then )?put all [^.\n]{0,100}from among the milled cards into your hand"),
            // Not for each opponent who can't discard (Refurbished Familiar). A mana symbol can be counted
            // too (Bladecoil Serpent).
            Rx(@"for each (?![\w '{}]{0,40}\bcan't, )[\w '{}]{0,40}, (?:you )?draws? (?:a|one) card"),
            // Two events (Cryogen Relic).
            Rx(@"enters or leaves the battlefield, draws? (?:a|one) card"),
            // Psychic Vortex.
            Rx(@"cumulative upkeep—draws? "),
            // Everybody gains, you too (Parker Luck, Keen Duelist).
            Rx(@"each reveal the top card of their library"
                + @"[^\n]{0,140}each put the card they revealed into their hand"
                + @"|each reveal the top card of your library"
                + @"[^\n]{0,140}you each put the card you revealed into your hand"),
            // The trigger behind an ability word or a Siege's bullet.
            Rx(@"^(?:• )?[\w' ]{1,28}— ?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                RegexOptions.Multiline),
            // A chapter with two numbers fires twice (Summon: Anima). A condition makes it a rider (The Tale
            // of Tamiyo), hence no "if".
            Rx(@"^[ivx]+(?:, [ivx]+)+ (?:(?!\bif\b)[^\n]){0,140}\b(?:you )?draws? (?:a|one) card",
                RegexOptions.Multiline),
            // More than one kept out of a look (Stargaze); one alone is Filter.
            Rx(@"look at (?:the top \w+ cards?|twice \w+ cards?) (?:of|from the top of) your library"
                + @"[^\n]{0,60}put (?:up to )?(?:two|three|four|five|x|\d+) "
                + @"(?:of them|of those cards|cards? from among them) into your hand"),
            // All of a kind (Marina Vendrell), of a card type or of a type chosen first (Winding Way). Not
            // lands alone, nor a printed tribe.
            Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}"
                + @"put all [\w ]{1,30}cards from among them into your hand"),
            Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}put all "
                + @"(?:(?:nonland |noncreature )?(?:artifact|creature|enchantment|instant|sorcery|planeswalker|permanent)"
                + @"[\w ]{0,30}? )?cards (?:of the chosen type )?revealed this way into your hand"),
            Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,80}"
                + @"put (?:up to (?:two|three|four|five|x|\d+)|any number of) [\w /,'-]{0,60}cards? "
                + @"from among them into your hand"),
            // Counted one at a time (Memories Returning).
            Rx(@"into your hand[^\n]{0,120}then you put one into your hand"),
            SecondHandOnTop,
        ];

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

        // Draw and discard in one breath is a card for a card, which is Filter. The halves may sit in two
        // sentences (Rook Turret), be joined by "then" (Ill-Timed Explosion), or take a land in place of the
        // card (Highway Robbery).
        private static readonly Regex Loot = Rx(
            @"draws? [\w]+ (?:additional )?cards?, then discards?"
            + @"|discards? [\w]+ cards?[^\n.]{0,20}(?:if you do, )?draws? [\w]+ cards?"
            + @"|you may discard a card\. if you do, draw"
            + @"|draws? \w+ cards?\. if you do, discards?"
            + @"|discards? \w+ cards?\. if you do, draws?"
            + @"|draws? \w+ cards?\. then you may discards? \w+ cards?"
            + @"|discards? a card or sacrifice (?:a|an) \w+\. if you do, draws?"
            + "|" + DrawThatManyHandedBack);

        private static readonly Regex Cycling = Rx(@"discard this card: draw a card");

        // The reminder is the cycling's own draw: a card that also draws by itself keeps that draw (Boon of
        // the Wish-Giver).
        private static readonly Regex CyclingReminder = Rx(@"\([^)\n]*discard this card: draw a card[^)\n]*\)");

        private static bool DrawsBesidesItsCycling(Card card, string text) =>
            Classify(new OneAbility(card, CyclingReminder.Replace(text, " "))).HasFlag(CardEffect.CardAdvantage);

        // It spends a draw you were having anyway (Aladdin's Lamp).
        private static readonly Regex ReplacesTheDraw = Rx(
            @"the next time you would draw a card");

        // A draw the card cannot make happen is not in the count: it waits on chance (Goblin Artisans), on a
        // second card of yours (Fugitive Druid), or on what the opponent chooses (Altanak).
        private static readonly Regex ADrawYouCannotCount = Rx(
            @"flip a coin[^\n]{0,80}draws? (?:a|one) card"
            // Only if the swap leaves you worse off (Mister Negative).
            + @"|exchange life totals[^\n]{0,80}draws? that many cards"
            + @"|becomes? the target of an (?:aura spell|activated ability)[^\n]{0,80}draws? (?:a|one) card"
            + @"|become the target of an activated ability, draws? (?:a|one) card"
            // The creature must have changed hands (The Beast, Deathless Prince).
            + @"|combat damage to its owner,[^\n]{0,40}draws? (?:a|one) card"
            // Their choice, whether it touches the card or your board (Battle Mammoth).
            + @"|\bbecomes? the target of a spell or ability an opponent controls, (?:you may )?draws? (?:(?:a|one) card|(?:two|three) cards)"
            // It needs a spell of yours aimed at it (Stormchaser Drake).
            + @"|\bbecomes? the target of a spell you control, (?:you may )?draws? (?:a|one) card"
            // The card makes no token itself (Curiosity Crafter).
            + @"|\bwhenever a creature token you control deals combat damage to a player, (?:you may )?draws? (?:a|one) card"
            // You name a card and then have to meet it (The Clone Saga).
            + @"|choose a card name\.[^\n]{0,120}with the chosen name"
            // In 2v2 the opponents are a team (Karazikar, the Eye Tyrant).
            + @"|whenever an opponent attacks another one of your opponents"
            // The opponent buys it (Hold for Ransom).
            + @"|'s controller sacrifices it and draws (?:a|one) card");

        // A loot for each player, you too (Mog, Moogle Warrior).
        private static readonly Regex EachPlayerMayLoot = Rx(
            @"each player[\w ,'-]{0,30}discards?[^\n]{0,60}"
            + @"each player who discarded[^\n]{0,40}draws?");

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

        // It runs once. The line must be the one that draws: the card may be spent by another ability
        // (Cryogen Relic).
        private static readonly Regex DrawBySacrificingItself = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}:[^\n]{0,90}draw", RegexOptions.Multiline);

        // Handed to others, each time it is another permanent that is spent (Mnemonic Sliver).
        private static readonly Regex DrawGrantedToOtherPermanents = Rx(
            @"(?:(?:all|each) [\w' -]{0,20}|[\w' -]{0,20} you control) ha(?:s|ve) "
            + @"""[^""]{0,40}sacrifice this [\w]+[^""\n:]{0,20}: ?draw");

        // The card buys itself back (Esoteric Duplicator).
        private static readonly Regex SacrificeRefundedByACopy = Rx(
            @"whenever you sacrifice this [\w]+[^\n]{0,120}create a token that's a copy of that");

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

        // One card for each copy (Galvanic Relay). Read from the text, not from the card's keyword list.
        private static readonly Regex StormKeyword = Rx(@"^storm(?: \(|$)", RegexOptions.Multiline);

        private static readonly Regex MilledCreaturesBackToHand = Rx(
            @"\bput each (?:creature|nonland|permanent) card milled this way onto the battlefield\b"
            + @"[^\n]{0,120}\breturn (?:those|the) creatures to their owner's hand");

        private static readonly Regex DrawsOnceThenTransforms = Rx(
            @"^[^\n:]{0,80}:[^\n]{0,20}\bdraws? (?:a|one) card, then transforms? this ", RegexOptions.Multiline);

        // A self-sacrifice takes away only the draw it pays for (Investigator's Journal).
        private static bool AnotherAbilityDrawsAgain(string text) =>
            Abilities(text).Any(a =>
            {
                string own = Quoted.Replace(Parenthetical.Replace(a, " "), " ");
                return !DrawBySacrificingItself.IsMatch(own) && YouDraw.IsMatch(own)
                    && AbilityRepeatsAtNoCostToItself(own);
            });

        // A loot is counted only when both numbers can be read; any other is level. "One of them" does not
        // repeat the word "card" (Casting of Bones).
        private static readonly Regex DrawsThenDiscards = Rx(
            @"draws? (\w+) cards?[.,]? (?:then |and |if you do, )?(?:you may )?discards? (\w+)(?: of them| cards?)");

        private static readonly Regex DrawsThenPutsBack = Rx(
            @"draws? (\w+) cards?, then put (\w+) cards? from your hand on (?:top|the bottom) of your library");

        private static readonly Regex DiscardsThenDraws = Rx(
            @"discards? (\w+) cards?[.,]?(?: if you do,)?[^\n.]{0,30}draws? (\w+) cards?");

        // Rundvelt Hordemaster. Not TribalCard, which also reads a tribe in the trigger (Harnesser of
        // Storms).
        private static readonly Regex ImpulseOnlyForATribe = new(
            @"\b[Ii]f it's an? " + ACreatureType + @" (?:creature )?card, you may (?:cast|play)\b",
            RegexOptions.CultureInvariant);

        // Case-sensitive on the type, inside a pattern that is not.
        private const string NotOnlyATribesSpells =
            @"(?! (?-i:" + ACreatureType + @") (?:creature )?spells from the top)";

        // Tyvar Kell. The sentence is blanked, so the card keeps a draw it has elsewhere. An Adventure or an
        // Aura is no tribe.
        private static readonly Regex DrawForATribesSpell = new(
            @"[Ww]henever you cast (?:an? |your first )?(?!(?:Adventure|Lesson|Arcane|Trap|Omen)s?\b)"
            + ACreatureType + @"(?:(?:,(?: or| and)?| or| and) [A-Z][\w'-]+)* (?:creature )?spells?\b[^\n]*?\bdraws?\b[^\n]*",
            RegexOptions.CultureInvariant);

        // The card itself is a card: what runs once must draw two more than it pays, what repeats only one
        // (Emmessi Tome).
        private static bool TheLootRepeats(string text) =>
            (AnyAbilityWithACost.IsMatch(text) && !DrawBySacrificingItself.IsMatch(text))
            || RecurringTrigger.IsMatch(text);

        // A second cast from the same card (Welcome the Dead); a cipher casts again on every hit (Arcane
        // Heist). An Omen goes back to the library, so it is not one.
        private static readonly Regex CastsItselfASecondTime = Rx(
            @"\b(?:flashback|harmonize|escape|jump-start|aftermath|buyback|rebound|retrace|encore|cipher)\b");

        private static readonly Regex AnyAbilityWithACost = Rx(@"^[^\n:]{1,70}:", RegexOptions.Multiline);

        // A card paid in another sentence than the draw.
        private static readonly Regex AdditionalCostDiscard = Rx(
            @"as an additional cost to cast this spell,[^\n.]{0,60}discard");

        // The same in the cost of an ability that draws (Krovikan Sorcerer). Not a cycling cost, nor a land
        // (Soul of Windgrace).
        private static readonly Regex ActivationCostDiscard = Rx(
            @"^[^\n:]{0,50}discard (?!this card|a land card\b)(?:a|one|two|three|\w+) (?:\w+ )?cards?[^\n:]{0,30}:(?=[^\n]{0,100}\bdraw)",
            RegexOptions.Multiline);

        // One for two each time is a gain (Niambi, Esteemed Speaker), and a permanent paid beside it costs no
        // card (Falkenrath Pit Fighter).
        private static readonly Regex OneCardForTwoEachTime = Rx(
            @"^(?:\{[^{}]+\},? ?)*discard (?:a|one) (?:\w+ )?cards?"
            + @"(?:, sacrifice (?:a|an|another) (?!this\b)[\w ]{1,30}?)?(?: ?,? ?\{[^{}]+\})*: draw two cards(?!, then)",
            RegexOptions.Multiline);

        private static bool PaysACardPerActivation(string text) =>
            ActivationCostDiscard.IsMatch(OneCardForTwoEachTime.Replace(text, " "));

        // Drawn by somebody else. "Target player" and "each player" include you. The subject stands right
        // before the verb: further back it is only a possessive (Surrak, Elusive Hunter). "That player" after
        // "each player's" step is you too (Howling Mine).
        private static readonly Regex TheirDraw = Rx(
            @"(?:(?:defending player|its controller|an opponent|each opponent|target opponent"
            + @"|another player)(?: may)?|(?<!\beach player'?s [\w ]{0,20}, )that player may) draws? "
            + @"(?:a|one|two|three|four|five|x|\d+|that many|cards)"
            + @"|at the beginning of each opponent'?s [\w ]{0,20}step, that player draws"
            // For what was exiled (The End) or shuffled away (Oblation).
            + @"|that player shuffles, then draws"
            + @"|\bowner of target [^.\n]{0,60} shuffles it into their library, then draws"
            // "That player" is the opponent just named (Red Death, Shipwrecker).
            + @"|an opponent controls\. that player draws (?:a|one) card"
            // They, after a discard (Skullknocker Ogre). Without the discard anyone may pay, you too
            // (Unifying Theory).
            + @"|\bdiscards? [^.\n]{0,30}\. if the player does, they draw (?:a|one) card"
            // Miss Highwater.
            + @"|\bthey may discard their hand\. if they do, they draw");

        // Asked once the draws of others are blanked: a lookbehind would trip on "may draw".
        private static readonly Regex YouDraw = Rx(
            @"\bdraws? (?:a|one|two|three|four|five|six|seven|x|\d+|that many|cards)");

        // It waits for a draw and makes none (Underworld Dreams).
        private static readonly Regex TriggersOffDrawing = Rx(
            @"whenever (?:you|an opponent|a player|another player|one or more players|enchanted player) draws?");

        // Once a game (Thought Shucker). The line must draw (Duggan, Private Detective), and "only once each
        // turn" does not end it.
        private static readonly Regex DrawOnceOnly = Rx(
            @"^[^\n:]{1,70}:[^\n]*\bdraws? (?:a|one) card[^\n]*\bonly once\.?$", RegexOptions.Multiline);

        // With no opponent named, you have to aim at it yourself (Nadu, Winged Wisdom).
        private static readonly Regex TargetedByYourOwnSecondCard = Rx(
            @"\bbecomes? the target of a spell or ability,");

        // Once, from the graveyard. Reminders are left out: encore and flashback print the same cost
        // (Eumidian Wastewaker).
        private static bool SpendsItselfOutOfTheGraveyard(string text) =>
            DrawByExilingItselfFromGraveyard.IsMatch(Parenthetical.Replace(text, " "));

        private static readonly Regex DrawByExilingItselfFromGraveyard = Rx(
            @"exile this card from your graveyard[^\n:]{0,30}:");

        // Several off the top, yours or theirs (Three Wishes, Outrageous Robbery). One is the impulse, a
        // rider.
        private static readonly Regex ExileSeveralAndPlayThem = Rx(
            @"exiles? the top (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards?"
            + @"[^\n]{0,160}(?:you may (?:play|cast)|may play|may cast)"
            + @"|exiles? the top \w+ cards? of (?:target |that )?(?:opponent|player)"
            // Virtue of Courage.
            + @"|exiles? that many cards from the top of your library[^\n]{0,60}you may play"
            // Neriv, Crackling Vanguard.
            + @"|exiles? a number of cards from the top of your library[^\n]{0,160}you may play those cards");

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

        private static readonly Regex ImpulseDraw = Rx(
            @"exiles? the top [\w ]{0,20}(?:card|cards) of your library"
            + @"[^\n]{0,90}(?:you may (?:look at and )?(?:play|cast)|may play (?:it|them|that card))");

        // One card off the top, so it counts when it comes again (Caparocti Sunborn).
        private static readonly Regex Discovers = Rx(@"\bdiscover (?:\d+|x)\b");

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

        // Parity when the condition fails and a card when it holds, so both tags (Tainted Indulgence).
        private static readonly Regex DrawThenDiscardUnless = Rx(
            @"\b(draws? (?:a|one|two|three|four|x) cards?)[.,] then (discards? (?:a|one|two|three|x) cards?)"
            + @"(?: at random)? unless ([^.\n]*)\.?");

        // The same said with "instead" (Rix Maadi Reveler), on a spell (Compulsive Research), or on a loyalty
        // ability (Lord Windgrace).
        private static readonly Regex LootInsteadDrawsMore = Rx(
            @"(?:draw a card, then discard a card|discard a card, then draw a card)\. if [^.\n]{1,80}, instead "
            + @"(?:discard your hand, then )?draw (?:two|three|four|x|\d+) cards"
            + @"|\bdraws three cards\. then that player discards two cards unless they discard a land card"
            + @"|\bdraw a card\. if an? \w+ card (?:is|was) discarded this way, draw (?:an additional card|two cards instead)"
            + @"|\bdraws four cards, then discards three cards\. if [^.\n]{1,60}, instead that player draws four cards, then discards two cards");

        private static bool DrawThenDiscardUnlessGainsWhenMet(Card card, string text) =>
            Abilities(text).Any(a =>
            {
                Match m = DrawThenDiscardUnless.Match(a);
                if (!m.Success)
                {
                    return false;
                }

                // "Unless you discard an artifact card" still discards that one; any other condition discards
                // nothing. Written with a comma, as a loot is printed, or the loot patterns would not read
                // it.
                string met = m.Groups[3].Value.StartsWith("you discard ", StringComparison.OrdinalIgnoreCase)
                    ? m.Groups[1].Value + ", then discard a card."
                    : m.Groups[1].Value + ".";
                string failed = m.Groups[1].Value + ", then " + m.Groups[2].Value + ".";

                return Classify(new OneAbility(card, a.Remove(m.Index, m.Length).Insert(m.Index, met)))
                           .HasFlag(CardEffect.CardAdvantage)
                    && !Classify(new OneAbility(card, a.Remove(m.Index, m.Length).Insert(m.Index, failed)))
                           .HasFlag(CardEffect.CardAdvantage);
            });

        // A permanent paid is no card, a card is: a gain only one way, so both tags (Demand Answers). The
        // card is classified once for each payment.
        private static readonly Regex PermanentOrACard = Rx(
            @"\bsacrifice (?<permanent>an? (?!card\b)[\w ]{1,25}?) or discard (?:a|one) card\b"
            + @"|\bdiscard (?:a|one) card or sacrifice (?<permanent>an? [\w ]{1,25}?)\b");

        // Selective Adaptation: how many it takes depends on what is revealed.
        private static readonly Regex OneOfEachKeywordFromTheTop = Rx(
            @"reveal the top seven cards of your library\. choose from among them a card with flying, a card with first strike, and so on for\b");

        private static bool PaysAPermanentOrACardForTheDraw(Card card, string text)
        {
            Match m = PermanentOrACard.Match(text);
            if (!m.Success)
            {
                return false;
            }

            string permanent = text.Remove(m.Index, m.Length).Insert(m.Index, "sacrifice " + m.Groups["permanent"].Value);
            string aCard = text.Remove(m.Index, m.Length).Insert(m.Index, "discard a card");

            return Classify(new OneAbility(card, permanent)).HasFlag(CardEffect.CardAdvantage)
                && !Classify(new OneAbility(card, aCard)).HasFlag(CardEffect.CardAdvantage);
        }

        // Enlightened Confidant.
        private static readonly Regex SurveilKeepsWhatFits = Rx(
            @"\bsurveil (?:\d+|x)\. if you put [^.\n]{0,120} into your graveyard this way, (?:you may )?put (?:that card|it) into your hand");

        private static bool SurveilsEveryTimeKeepsWhatFits(string text) =>
            Abilities(text).Any(a => SurveilKeepsWhatFits.IsMatch(a) && RepeatsWithoutPayingACard(a));

        // A loot on one ability does not take away the draw of another (The Royal Scions). An ability that
        // discards is not asked, which also keeps the question from calling itself.
        private static bool AnotherAbilityDrawsOnItsOwn(Card card, string text)
        {
            List<string> abilities = [.. Abilities(text).Where(a => a.Trim().Length > 0)];

            return abilities.Count >= 2
                && abilities.Any(a => !Loot.IsMatch(Parenthetical.Replace(a, " "))
                    && !a.Contains("discard", StringComparison.OrdinalIgnoreCase) && AbilityRepeatsAtNoCostToItself(a)
                    && Classify(new OneAbility(card, a)).HasFlag(CardEffect.CardAdvantage));
        }

        private static readonly Regex BloodReminder = Rx(
            @"\((?:it's an artifact|they're artifacts) with ""\{1\}, \{t\}, discard a card, sacrifice this token: draw a card\.""\)");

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

        // Also as an effect, with no colon to find (Preferred Selection), or far from the draw.
        private static readonly Regex SacrificesItself = Rx(
            @"sacrifice this (?:creature|permanent|artifact|enchantment|land|token|card)\b");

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

        // Velomachus Lorehold.
        private static readonly Regex LooksAndCastsOneFree = Rx(
            @"look at the top [^.\n]{0,60}cards? of your library[^.\n]{0,60}\. you may cast [^.\n]{0,120}from among them without paying");

        private static readonly Regex OwnCascade = Rx(@"^cascade\b", RegexOptions.Multiline);

        // Each one cashes for a card (Niko).
        private static readonly Regex SeveralTokensThatDraw = Rx(
            "create (?:two|three|four|five|x|\\d+) [\\w ]{0,25}tokens[^\n]{0,80}"
            + "\"[^\"\n]{0,90}draws? (?:a|one) card");

        // Lim-Dûl's Paladin; Curse of Silence. "This" only: another permanent sacrificed is a gain.
        private static readonly Regex SpendsItselfWithoutAColon = Rx(
            @"sacrifice this \w+ and (?:pay|draw)|sacrifice this \w+\. if you do, (?:you )?draws? (?:a|one) card\b");

        // Lantern of the Lost. "For each" can be more than one (Lost Isle Calling).
        private static readonly Regex DrawByExilingItself = Rx(
            @"^[^\n:]{0,60}exile this (?:artifact|creature|permanent|enchantment|land|vehicle|equipment)\b[^\n:]{0,30}:"
            + @"[^\n]{0,120}\bdraws? (?:a|one) card\b(?! for each)",
            RegexOptions.Multiline);

        // One card drawn once is level, but two of them add up: on two abilities (Spare Supplies) or over two
        // entries, with unearth or encore (Scrapwork Rager).
        private static readonly Regex OneDrawOnce = Rx(
            @"^(?:[^—\n]{1,40}— )?(?:when [^,\n]{1,60}\benters, (?:you )?draw (?:a|one) card\b"
            + @"|[^\n:]{0,60}sacrifice this \w+[^\n:]{0,30}: ?(?:you )?draw (?:a|one) card\b)(?! for each)(?!, then)",
            RegexOptions.Multiline);

        private static bool OneDrawOnceIsSeveral(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            int oneShotDraws = Abilities(own).Count(a => OneDrawOnce.IsMatch(a)
                && !a.Contains("discard", StringComparison.OrdinalIgnoreCase));
            return oneShotDraws >= 2 || (oneShotDraws == 1 && EntriesOf(text) >= 2);
        }

        // As many as you threw away (Fable of the Mirror-Breaker). "Plus one" is a gain (Brass's
        // Tunnel-Grinder).
        private static readonly Regex RummagesThatMany = Rx(
            @"discard (?:(?:up to \w+|any number of) cards|all the cards in your hand)\. if you do, draw that many(?! cards plus)");

        private static bool DrawsOnlyForATribesSpell(Card card, string text) =>
            DrawForATribesSpell.IsMatch(text)
            && !Classify(new OneAbility(card, DrawForATribesSpell.Replace(text, " "))).HasFlag(CardEffect.CardAdvantage);

        private static bool DrawsOnceBySacrificingItsName(Card card, string text) =>
            CostSacrificingItsName(card) is string cost
            && Regex.IsMatch(text, cost + @"[^\n:]{0,30}:[^\n]{0,60}\bdraw a card\.?$", ByNameOptions);

        // The start of a cost that sacrifices the card by its short name, or null for a card without one
        // (Stone of Erech).
        private static string? CostSacrificingItsName(Card card)
        {
            string name = ShortName(card);
            return name.Length == 0 ? null : @"^[^\n:]{0,60}sacrifice " + Regex.Escape(name);
        }

        private const RegexOptions ByNameOptions =
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant;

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

        // The creature that is given the ability triggers it again (Blue Mage's Cane).
        private static IEnumerable<string> GrantedAbilities(string text) =>
            Quoted.Matches(text).Select(m => m.Value.Trim('"'));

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

        // The one card of the tutor (Beseech the Mirror).
        private static readonly Regex TutoredIntoExile = Rx(
            @"search your library for [^.\n]{0,40}exile it"
            + @"|search your library for [^.\n]{0,120}\. exile that card, then shuffle\. you may cast the exiled card");

        // The spell for the card it finds (Creative Technique).
        private static readonly Regex RevealsANonlandAndCastsItOnce = Rx(
            @"reveal cards from the top of (?:it|your library) until you reveal a nonland card\. exile that card"
            + @"[^\n]{0,80}\. you may cast the exiled card without paying");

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

        // Zero for what is not a number ("draws cards equal to").
        private static int CardCount(string word) => word.ToLowerInvariant() switch
        {
            "a" or "an" or "one" => 1,
            "two" => 2,
            "three" => 3,
            "four" => 4,
            "five" => 5,
            "six" => 6,
            "seven" => 7,
            _ => int.TryParse(word, out int parsed) ? parsed : 0,
        };

        // Two players doing one thing each are not trading (Jecht, Reluctant Guardian).
        private static readonly Regex TheirDiscardYourDraw = Rx(
            @"(?:each opponent|target opponent|an opponent|each other player|each player other than you)"
            + @"[\w ,'-]{0,30}discards?[\w ,'-]{0,40}(?:and|then) you draw");
    }
}
