using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The part of <see cref="CardEffect.CardAdvantage"/> about drawing: the draws that leave you ahead, and
    /// the loots that keep more than they take. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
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
            // Éowyn, Shieldmaiden; Galadriel, Elven-Queen; Coercive Portal.
            Rx(@"^(?:will of the council — )?at the beginning of (?:combat on your turn|your upkeep),[^\n]*(?:\. then if you control [^,\n]{0,40}, draw (?:a|one) card\.$"
                + @"|(?:guidance|homage) gets more votes or the vote is tied, draw (?:a|one) card\.$)",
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

        // Handed to others, each time it is another permanent that is spent (Mnemonic Sliver).
        private static readonly Regex DrawGrantedToOtherPermanents = Rx(
            @"(?:(?:all|each) [\w' -]{0,20}|[\w' -]{0,20} you control) ha(?:s|ve) "
            + @"""[^""]{0,40}sacrifice this [\w]+[^""\n:]{0,20}: ?draw");

        // The card buys itself back (Esoteric Duplicator).
        private static readonly Regex SacrificeRefundedByACopy = Rx(
            @"whenever you sacrifice this [\w]+[^\n]{0,120}create a token that's a copy of that");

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

        private static bool DrawsOnlyForATribesSpell(Card card, string text) =>
            DrawForATribesSpell.IsMatch(text)
            && !Classify(new OneAbility(card, DrawForATribesSpell.Replace(text, " "))).HasFlag(CardEffect.CardAdvantage);

        private static bool DrawsOnceBySacrificingItsName(Card card, string text) =>
            CostSacrificingItsName(card) is string cost
            && Regex.IsMatch(text, cost + @"[^\n:]{0,30}:[^\n]{0,60}\bdraw a card\.?$", ByNameOptions);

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

        // Two players doing one thing each are not trading (Jecht, Reluctant Guardian), "that player" being
        // the one just hit (Dimir Cutpurse).
        private static readonly Regex TheirDiscardYourDraw = Rx(
            @"(?:each opponent|target opponent|an opponent|that player|each other player|each player other than you)"
            + @"[\w ,'-]{0,30}discards?[\w ,'-]{0,40}(?:and|then) you draw");
    }
}
