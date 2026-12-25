using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Filter"/>: cards chosen at no net gain. The rulings are
    /// in docs/ontology/Filter.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked last, because what a card gains takes this tag away unless a different ability selects, and
        // because a selection made in passing is judged by the other tags. A dig and a clash are asked after
        // that veto, which only knows a scry, a loot and a learn.
        private static bool IsFilter(Card card, string text, CardEffect otherTags)
        {
            bool gains = otherTags.HasFlag(CardEffect.CardAdvantage);
            if (GainsACardAndSelects(card, text) || (gains && SelectsEveryTimeGainsSometimes(text)))
            {
                return true;
            }

            bool selects = (Selects(text) && !SelectsOnlyInPassing(card, text, otherTags & ~CardEffect.CardAdvantage))
                || TakesTheFirstOfAType(text) || ClashesAgainAndAgain(text);

            return selects
                && (!gains || Hideaway.IsMatch(text)
                    || SelectsAndGainsOnDifferentAbilities(card, text) || SelectsAndGainsOnDifferentModes(card, text));
        }

        private static bool Selects(string text)
        {
            string selecting = WithoutFalseSelection(text);
            return FilterPatterns.Any(p => p.IsMatch(selecting)) || KeepsOneOfSeveralExiled(text)
                || OneChosenFromAMillOrReveal.IsMatch(text) || PhasingLoot.IsMatch(text)
                || DrawsForWhatItDiscarded.IsMatch(text) || MakesBloodAgainAndAgain(text)
                || MakesMapsAgainAndAgain(text) || Explores.IsMatch(Parenthetical.Replace(text, " "));
        }

        private static bool TakesTheFirstOfAType(string text) =>
            Abilities(text).Any(a => (RevealsUntilATypeIntoHand.IsMatch(a) || ExilesUntilATypeAndTakesIt.IsMatch(a))
                && !AbilityRepeats(MutateTrigger.Replace(Quoted.Replace(Parenthetical.Replace(a, " "), " "), " ")));

        private static bool ClashesAgainAndAgain(string text) =>
            Abilities(text).Any(a => ClashesWith.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // One played out of several is a choice (Heroes' Hangout), unless it comes round again: then it is a
        // card each time (Fireglass Mentor). The trigger must open the ability, because a cost or a granted
        // "whenever" further in is not one (Case of the Burning Masks, Feral Encounter).
        private static bool KeepsOneOfSeveralExiled(string text) =>
            Abilities(text).Any(a => ExileSeveralAndChooseOne.IsMatch(a)
                && !((a.StartsWith("At the beginning of", StringComparison.OrdinalIgnoreCase)
                        || a.StartsWith("Whenever", StringComparison.OrdinalIgnoreCase))
                    && !a.Contains("discard", StringComparison.OrdinalIgnoreCase)));

        // The card handed back by another verb than "discard": put on top (Dream Cache), at the bottom after
        // the draw (Sawtooth Loon), shuffled in (Lat-Nam's Legacy), the one just drawn (Jandor's Ring), or
        // discarded unless something else is paid. Not as the cost of an activation (Hidden Retreat).
        private static readonly Regex DrawPaidForWithACard = Rx(
            // After the whole library one card back is nothing (Enter the Infinite).
            @"(?<!\bnumber of cards in your library, then )put \w+ cards? from your hand[^\n]{0,30}on top(?! of your library:)"
            + @"|draws? \w+ cards?, then put \w+ cards? from your hand on the bottom of your library"
            + @"|shuffle (?:a|\w+) cards? from your hand into your library\. if you do, draw"
            + @"|discard the last card you drew"
            + @"|then discard \w+ cards? unless"
            + @"|discards? a card\. then draws? a card");

        // Sadistic Simulation: many exiled, one played.
        private static readonly Regex ExileThatManyAndPlayOne = Rx(
            @"exile that many cards from the top\. you may play one of those cards without paying its mana cost");

        private static readonly Regex LearnWord = Rx(OneLearn, RegexOptions.Multiline);

        // The keyword makes a Jace that surveils, and some cards print no reminder. The count after "scry"
        // keeps out a trigger that only watches one ("whenever you scry or surveil").
        private static readonly Regex[] FilterPatterns =
        [
            Rx(@"\bempowers? jace\b"),
            Rx(@"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b"),
            LearnWord,
            Rx(@"look at the top \w+ cards? of your library"),
            // An explore in its own words (Kianne, Dean of Substance).
            Rx(@"exile the top card of your library\. if it's a land card, put it into your hand\. otherwise, put an? \w+ counter on it"),
            // Several under a cap, once (Aurora Awakener). The dig that puts them all in chooses nothing
            // (Auspicious Starrix).
            Rx(@"reveal cards from the top of your library until you reveal (?:x|two|three|\d+) permanent cards\b[^.\n]{0,80}\. "
                + @"put any number of those permanent cards onto the battlefield"),
            // A dig paid with a permanent is level, wherever the card and the rest go (Audacious Reshapers),
            // also with the card itself (Sacred Guide).
            Rx(@"\bsacrifice (?:a|an|another|one of|this \w+|it)\b[^\n]{0,150}?\breveal cards from the top of your library until you reveal [^.\n]{0,100}[.,]"
                + @"[^\n.]{0,40}\b(?:onto the battlefield|into your hand)\b"),
            // Paid with the Saga that ends (Tom Bombadil).
            Rx(@"whenever the final chapter ability of a saga you control resolves, reveal cards from the top of your library until you reveal a saga card\. put that card onto the battlefield"),
            // The artifact is almost always your own (Shape Anew); a creature's polymorph is Removal.
            Rx(@"the controller of target artifact sacrifices it, then reveals cards from the top of their library until they reveal an artifact card"),
            // Once, a creature for a card (Crypt Lurker, Stitched Assistant). The scry may already be
            // blanked, hence the loose gap. "Another creature" would be a gain: it cannot be the card itself.
            Rx(@"^when this creature enters, you may sacrifice a creature(?: or discard a creature card)?\. if you do, draw a card\."
                + @"|^when this creature exploits a creature,\s*(?:scry \d+)?,?\s*(?:then\s+)?draw a card\.", RegexOptions.Multiline),
            // In place of the draw of the cycled card (Unpredictable Cyclone).
            Rx(@"exile cards from the top of your library until you exile a card that shares a card type with the cycled card\."
                + @"[^\n]{0,80}\bthen put the exiled cards that weren't cast this way on the bottom of your library"),
            Rx(@"draws? [\w ]{0,20}cards?[.,] ?(?:then |and )?(?:you may )?discards?"),
            // Discard first (Romantic Rendezvous), not a cycling cost, nor the player just hit, who is never
            // you (Memory Worm).
            Rx(@"(?<!\bthat player )discards? (?!this card)(?:a|one|two|three|four|five|x|\d+) cards?,? (?:then |and )(?:you )?draws?"),
            Rx(@"you may discard (?:a|one|up to \w+|any number of) cards?\.? ?(?:if you do, )?draws?"),
            Rx(@"discards? (?:a|one|up to \w+|any number of|that many) cards?, then draws? that many"),
            // The card may be named by a word (Chandra's Regulator). One only: two cards for four are a gain
            // (Sphinx of the Chimes).
            Rx(@"^[^\n:]{0,50}discard (?!this card)(?:(?:a|an|one) [\w-]+ card|(?:a|one|\w+) cards?)[^\n:]{0,30}: ?draw",
                RegexOptions.Multiline),
            // Oblivious Bookworm.
            Rx(@"(?:you may )?draws? (?:a|one|\w+) cards?\. if you do, discard"),
            // Or a land in its place (Highway Robbery).
            Rx(@"(?:sacrifice[\w ]{0,25}or )?discard (?:a|one|\w+) cards?(?: or sacrifice (?:a|an) \w+)?\. if you do, draw"),
            // Each player's, you too (Mog, Moogle Warrior).
            Rx(EachPlayerLoots),
            // Horrid Shadowspinner.
            Rx(DrawThatManyHandedBack),
            // One more, for the spell itself (Valakut Awakening).
            Rx(@"put any number of cards from your hand on the bottom of your library, then draw that many cards plus one"),
            // A card back for each discarded (Change of Fortune), or counted "equal to" (Borrowed Knowledge).
            Rx(@"\bdiscard (?:your hand|up to \w+ cards)[.,] then (?:they |you )?draws? a card for each card "
                + @"(?:you've |they've )?discarded"
                + @"|\bdiscard your hand, then draw cards equal to the number of cards discarded this way"),
            DrawPaidForWithACard,
            // A discard moved into the cost (Grab the Prize).
            Rx(@"as an additional cost to cast this spell,[^\n.]{0,60}discard"
                + @"[\s\S]{0,120}draws? (?:a|one|two|three|four|five|x|\d+) cards?"),
            // Somebody's top, but only one that can be yours: "target player's", not an opponent's. Something
            // must be done to the cards (Natural Selection), looking is not enough (Visions). Casting from
            // that pile is CardAdvantage's. The bracket is manifest dread's reminder.
            Rx(@"(?<!\([^()\n]*)looks? at the top (?:\w+ )?cards? of "
                + @"(?:target player's|their|that player's) library"
                + @"(?![^\n]{0,300}\byou may (?:play|cast))[^\n]{0,200}"
                + @"(?:in any order|into (?:their|that player's) graveyard|on the bottom of (?:their|that player's) library"
                + @"|exile (?:one|any number) of (?:them|those cards)|puts? one of them back)"),
            // One of a kind taken, then the card transforms (Sidequest: Catch a Fish).
            Rx(@"look at the top card of your library\. if it's an? [\w ]{0,30}card, you may reveal it and put it "
                + @"into your hand\. if you put a card into your hand this way, [^.\n]{0,60}\btransform"),
            // One kept out of a mill or a reveal (Cache Grab). A land kept is ManaFixing's: it is blanked.
            Rx(@"(?:\bmill|reveal the top) (?:\w+|x) cards?[^\n]{0,120}?"
                + @"(?:put [^\n]{0,60}from among (?:them|the cards milled this way|the milled cards) into your hand"
                + @"|put all of them with that name into your hand"
                + @"|put (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way into your hand"
                + @"|return (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way to your hand)"),
            // The one kept is cast (Summons of Saruman) or put into play (Bramble Familiar, Knickknack
            // Ouphe). Not a land alone, which is Ramp's, nor all of a kind (Animist's Awakening) or a random
            // one (Getaway Barrel), which is no choice.
            Rx(@"\bmill (?:\w+|x) cards?\. you may cast [^.\n]{0,80}from among them without paying"
                + @"|\bmill (?:\w+|x) cards?\. then put [^.\n]{0,60}from among the milled cards onto the battlefield"
                + @"|reveal the top (?:\w+|x) cards? of your library\. (?:you may )?put (?!all\b|a random\b|(?:a|up to one) (?:basic )?land cards?\b)"
                + @"[^.\n]{0,120}from among them onto the battlefield"),
            // Green Sun's Twilight.
            Rx(@"reveal the top (?:\w+|x)(?: plus one)? cards? of your library\. choose [^.\n]{0,60}from among them\. "
                + @"put (?:it|that card|those cards) into your hand"),
            // Reviving Vapors.
            Rx(@"reveal the top (?:\w+|x) cards? of your library and put one of them into your hand"),
            // Each card offered in turn until one is kept (Tainted Pact).
            Rx(@"exile the top card of your library\. you may put that card into your hand unless[^.\n]{0,80}\. "
                + @"repeat this process until you put a card into your hand"),
            // A wheel that gives back what it took (Winds of Change), or as many as you like (Credit
            // Voucher).
            Rx(@"shuffles? (?:the cards from )?(?:their|your) hand into (?:their|your) library, then draws? that many cards"),
            Rx(@"shuffle any number of cards from your hand into your library, then draw that many cards"),
            // Through the graveyard (Decaying Time Loop, Forgotten Creation), your own hand.
            Rx(@"discard all the cards in your hand[^\n]{0,60}(?:then|if you do,) draw that many"),
            // "Target player" can be you (Collective Defiance), "that player" cannot (Shocker); "minus one"
            // is a loss (Dark Deal).
            Rx(@"\b(?:target|each) player discards all the cards in their hand, then draws that many cards(?! minus)"),
            // Thins the library (Mana Severance), one land too (Strata Scythe). Not cards exiled to be cast
            // (Ugin, Eye of the Storms).
            Rx(@"search your library for [^.\n]{0,40}cards?, exile them, then shuffle"
                + @"(?!\.[^\n]{0,30}you may (?:cast|play) (?:those cards|them))"
                + @"|search your library for [^.\n]{0,40}\bland card, exile it, then shuffle"),
            Rx(@"put that many cards from the top of your library into your hand"),
            ExileThatManyAndPlayOne,
        ];

        private const string DrawThatManyHandedBack =
            @"(?:draw cards equal to [^.\n]{1,40}\. if you do, discard that many cards"
            + @"|draws? cards equal to [^.\n]{1,60}, then discards? that many cards)";

        // Several exiled and one of them played (Riverwheel Sweep), or looked at and one exiled to be cast
        // (Feral Encounter). The start of the line keeps out a look that comes again (Djeru and Hazoret).
        private static readonly Regex ExileSeveralAndChooseOne = Rx(
            @"exiles? the top \w+ cards? of your library[^\n]{0,60}choose one of them"
            + @"|^look at the top \w+ cards? of your library\. (?:you may exile [^.\n]{0,40}\bcard from among them|exile one of them)"
            + @"[^\n]{0,160}you may cast the exiled card",
            RegexOptions.Multiline);

        // What is noise when made once beside what the card is for, with its reminder, which is a look of its
        // own: a scry or a surveil, an explore (not X times, Jadelight Spelunker), a learn.
        private const string OneScryOrSurveil =
            @"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b\.?(?: ?\((?:to (?:scry|surveil) \w+, )?look at the top[^()]*\))?"
            + @"|(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b(?! x times)(?:, then it explores again)?\.?(?: ?\((?:to have it explore, )?reveal the top card[^()]*\))?"
            + @"|" + OneLearn;

        // "Learn Their Secrets" is the name of a mode.
        private const string OneLearn =
            @"(?<=^|[.,:] )learn\b(?! their)\.?(?: ?\(you may reveal a lesson[^()]*\))?";

        private static readonly Regex JustACantrip = Rx(@"^draw a card\.?\s*$", RegexOptions.Multiline);

        // A learn sits beside effects that no tag names (Cram Session's life), so for it any other text
        // counts, a bare cantrip apart (Pop Quiz).
        private static bool LearnBesideAnotherEffect(string text)
        {
            if (!LearnWord.IsMatch(text))
            {
                return false;
            }

            string rest = JustACantrip.Replace(LearnWord.Replace(Parenthetical.Replace(text, " "), " "), " ");

            return rest.Any(char.IsLetterOrDigit);
        }

        // On a spell, a rider (Refute).
        private const string OneLoot =
            @"draw (?:a|one) card,? then discard a card\.?|discard a card, then draw a card\.?";

        // Fires once. A trigger on two events loots twice (Oracle of Tragedy).
        private static readonly Regex OnceTrigger = Rx(
            @"^\s*(?:(?:[\w' ]+ — )?when\b(?![^,\n]* or (?:dies|leaves|attacks|is put into)\b)|[ivx]+ —)");

        // The discard may stop the sentence, and the players be those of your team (Azra Bladeseeker).
        private const string EachPlayerLoots =
            @"\beach player (?:on your team )?may discard a card[.,] (?:then )?each player who discarded a card this way draws a card\.?";

        // On a permanent any count is a rider (Kiora, the Rising Tide), also with a full stop between the
        // halves (Steamcore Scholar), whichever half comes first (Salvage Drone). A connive goes with its reminder, which is a loot.
        private const string OneLootOnAPermanent =
            @"\bdraws? (?:a|one|two|three|x|\d+) cards?[.,]? then discards? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\bdiscards? (?:a|one|two|x|\d+) cards?, then draws? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\byou may discard a card\. if you do, draw a card\.?"
            + @"|\byou may draw a card\. if you do, discard a card\.?"
            + @"|" + EachPlayerLoots;

        // What sits in quotes belongs to something else (Transpose's token), so it is matched first and
        // handed back untouched.
        private static readonly Regex QuotedOrOneScry = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil);

        private static readonly Regex QuotedOrOneScryOrPermanentLoot = Rx(
            "\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLootOnAPermanent);

        private static readonly Regex QuotedOrOneScryOrLoot = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLoot);

        private static string BlankOutsideQuotes(Regex quotedOrPhrase, string text) =>
            quotedOrPhrase.Replace(text, m => m.Value.StartsWith('"') ? m.Value : " ");

        // Here the connive is the whole spell (Change of Plans).
        private static readonly Regex ConniveAimedAtTargets = Rx(
            @"\beach of x target creatures you control connive\b");

        // An Adventure or an Omen is cast on its own, so a face that only selects is what that spell is for
        // (Bilbo Baggins, Burglar).
        private static string? SelectingSpellFace(Card card, string text)
        {
            string? faceTypeLine = SpellFaceTypeLine(card);
            if (card.MacroType == MacroType.Spell || faceTypeLine is null)
            {
                return null;
            }

            string face = text[(text.LastIndexOf('\n') + 1)..];
            CardEffect alone = Classify(new OneAbility(card, face, faceTypeLine));

            return alone.HasFlag(CardEffect.Filter) && (alone & ~CardEffect.Filter & ~CardEffect.CardAdvantage) == CardEffect.None
                ? face
                : null;
        }

        // Cast for its evoke cost the creature is a spell, and what it does on entering is the point
        // (Wistfulness).
        private static readonly Regex EvokeKeyword = Rx(@"^evoke\b", RegexOptions.Multiline);

        private static bool SelectsOnlyInPassing(Card card, string text, CardEffect others)
        {
            bool spell = card.MacroType == MacroType.Spell;

            if (card.MacroType == MacroType.Land || (spell && others == CardEffect.None && !LearnBesideAnotherEffect(text))
                || (spell && ConniveAimedAtTargets.IsMatch(text)))
            {
                return false;
            }

            // A land keeps its scry, which tells the dual lands that select from the others; a spell that
            // does nothing else keeps it too (Opt). A mode of a spell is an effect of its own (Kozilek's
            // Command). What comes again is never in passing.
            string? selectingFace = SelectingSpellFace(card, text);
            bool evoke = EvokeKeyword.IsMatch(text);

            bool IsWhatTheCardIsFor(string a) =>
                AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " "))
                || a == selectingFace
                || (evoke && EntersTrigger.IsMatch(a));

            string repeating = string.Join('\n', Abilities(text).Select(a =>
                IsWhatTheCardIsFor(a) ? a
                : spell ? string.Join('\n', a.Split('\n').Select(line =>
                    line.TrimStart().StartsWith('•') ? line : BlankOutsideQuotes(QuotedOrOneScryOrLoot, line)))
                : BlankOutsideQuotes(OnceTrigger.IsMatch(a) ? QuotedOrOneScryOrPermanentLoot : QuotedOrOneScry, a)));

            if (repeating == text)
            {
                return false;
            }

            string selecting = WithoutFalseSelection(repeating);

            return !FilterPatterns.Any(p => p.IsMatch(selecting))
                && !ExileSeveralAndChooseOne.IsMatch(selecting)
                && !PhasingLoot.IsMatch(selecting)
                && !Explores.IsMatch(Parenthetical.Replace(selecting, " "));
        }

        // The top card kept only if it is a kind, or else put away by choice (Kellan, Daring Traveler).
        // Without the "may" there is none (Bloodline Shaman).
        private static readonly Regex TopCardKeptOnlyIfAKind = Rx(
            @"\b(?:look at|reveal) the top card of your library\.[^\n]*?\binto your hand\. "
            + @"(?:otherwise|if you don't put [^.\n,]{0,20} into your hand), (?:you may )?put "
            + @"(?:it|that card|the card) (?:into your graveyard|on the bottom of your library)");

        // A scry each time, and a card on a condition (Rumor Gatherer, Sword of Once and Future).
        private static readonly Regex SelectionWithACardOnACondition = Rx(
            @"\b(?:scry|surveil) (?:\d+|x)\.[^\n]*?\b(?:draw a card instead|if you do, draw|may have you draw"
            + @"|then you may cast [^.\n]* from your graveyard)"
            + @"|\bdraw a card if [^.\n]*\. if (?:it|you) (?:doesn't|don't), (?:scry|surveil) (?:\d+|x)\b");

        private static bool SelectsEveryTimeGainsSometimes(string text) =>
            Abilities(Parenthetical.Replace(text, " ")).Any(a =>
                TopCardKeptOnlyIfAKind.Match(a) is { Success: true } m && m.Value.Contains(" may ", StringComparison.OrdinalIgnoreCase)
                || SelectionWithACardOnACondition.IsMatch(a));

        private static bool SelectsAndGainsOnDifferentAbilities(Card card, string text)
        {
            List<string> abilities = [.. Abilities(text).Where(a => a.Trim().Length > 0)];

            if (abilities.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. abilities.Select(a => Classify(new OneAbility(card, a)))];

            return abilities.Where((a, i) => each[i].HasFlag(CardEffect.Filter) && !each[i].HasFlag(CardEffect.CardAdvantage))
                       .Any(a => AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " ")))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        // Abilities keeps the bullets on the line that opens them, so the modes are read here one by one
        // (Borrowed Knowledge).
        private static bool SelectsAndGainsOnDifferentModes(Card card, string text)
        {
            if (card.MacroType != MacroType.Spell)
            {
                return false;
            }

            // Two at least, which also keeps a mode read alone from asking itself.
            List<string> modes = [.. text.Split('\n').Where(line => line.TrimStart().StartsWith('•'))];
            if (modes.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. modes.Select(mode => Classify(new OneAbility(card, mode)))];

            return each.Any(e => e.HasFlag(CardEffect.Filter) && !e.HasFlag(CardEffect.CardAdvantage))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        // A rummage in a token: one is a rider, a stream of them selects (Jaws, Relentless Predator).
        private static readonly Regex MakesBlood = Rx(@"\bcreate (?:a|one|two|three|x|that many|\d+) blood tokens?");

        // Outside the brackets, where it is a Map token's, and not in a payoff's trigger (Wildgrowth Walker).
        private static readonly Regex Explores = Rx(@"(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b");

        private static bool MakesBloodAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesBlood.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // An explore in a token, as for Blood (Restless Anchorage).
        private static readonly Regex MakesMap = Rx(@"\bcreate (?:a|one) map token");

        private static bool MakesMapsAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesMap.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // One chosen from a mill (Vastlands Scavenger) or from what was exiled (Anzrag's Rampage). A random
        // card is no choice.
        private static readonly Regex OneChosenFromAMillOrReveal = Rx(
            @"\b(?:mill|reveals?) (?:the top )?\w+ cards[^.\n]{0,40}[.,] (?:then |you may |may )*put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker)[\w ]{0,20} card from among (?:them|those cards|the milled cards)"
            + @"[^.\n]{0,40}onto the battlefield"
            + @"|\bexile the top (?:x|\w+) cards of your library[^.\n]{0,120}\. you may put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker) card exiled this way onto the battlefield");

        // It hides the card you mean to play, so it is no rider beside a draw (Wiretapping).
        private static readonly Regex Hideaway = Rx(@"^hideaway \d", RegexOptions.Multiline);

        // A scry of your own top card (Sentry Oak).
        private static readonly Regex ClashesWith = Rx(@"\bclash with\b");

        // A loot split over two triggers (Teferi's Imp).
        private static readonly Regex PhasingLoot = Rx(
            @"phases (?:out|in), discards? a card[\s\S]{0,120}phases (?:in|out), draws? a card");

        // The first of a type off the top, once: a card for a card (Yuna's Whistle), also of a kind chosen
        // first (Abundant Harvest), or put into play by choice (Hei Bai, Forest Guardian). Again, it is a
        // card each time.
        private static readonly Regex RevealsUntilATypeIntoHand = Rx(
            @"reveal cards from the top of your library until you reveal "
            + @"(?:an? [\w ]{0,30}card|a card of the chosen kind)\. (?:put (?:that|the revealed) card into your hand and "
            + @"(?:the rest|put all other cards revealed this way) on the bottom of your library"
            + @"|you may put that card onto the battlefield)");

        // The same with an exile (Illuna, Apex of Wishes). A mutate trigger comes again only for another
        // card, so it does not count as one that repeats.
        private static readonly Regex ExilesUntilATypeAndTakesIt = Rx(
            @"exile cards from the top of your library until you exile an? [\w ]{0,30}card\. "
            + @"put that card (?:onto the battlefield or )?into your hand");

        private static readonly Regex MutateTrigger = Rx(@"^whenever this creature mutates\b");

        // A draw counted by what you discarded: by the counters it gave (Indominus Rex, Alpha), by an X
        // (Balin, Loremaster), or through counters that become cards again (Thought Gorger).
        private static readonly Regex DrawsForWhatItDiscarded = Rx(
            @"discard any number of [^.\n]{0,40}cards\b[\s\S]{0,400}\bdraw a card for each counter on it"
            + @"|\bdiscard your hand\. draw x cards, where x is the number of cards discarded this way"
            + @"|\bput a \+1/\+1 counter on it for each card in your hand\. if you do, discard your hand\."
            + @"[\s\S]{0,200}\bdraw a card for each \+1/\+1 counter on it");

        // What is picked becomes a face-down body (Curator Beastie), unless the line also puts a card into
        // your hand (Planar Genesis).
        private static readonly Regex LooksAtTopAndMakesBodies = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"(?:\bcloaks?\b|onto the battlefield face down)"
            + @"|manifest dread\.? \(look at the top");

        // A land out of the top few is Ramp's (Famished Worldsire).
        private static readonly Regex LooksAtTopForALand = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"put (?:a|any number of|up to \w+|\w+) (?:basic |snow )*land cards? from among them");

        // A connive beside a counter is a rider: the whole line goes (Obscura Interceptor).
        private static readonly Regex ConniveBesideACounter = Rx(
            @"^[^\n]*\bconnives\b[^\n]*\breturn up to one target spell\b[^\n]*", RegexOptions.Multiline);

        // An opponent's loot (Balor).
        private static readonly Regex TheirLoot = Rx(
            @"\b(?:target|each) opponent draws [^.\n]{0,20}cards?, then discards [^.\n]*");

        // Only a tribe's spell pays it out (Lapis Orb of Dragonkind). Case-sensitive on the type.
        private static readonly Regex ScryForATribe = new(
            @"\b[Ww]hen you spend this mana to cast an? " + ACreatureType
            + @" (?:creature )?spell, (?:scry|surveil) \d+\.?(?: ?\([^()]*\))?",
            RegexOptions.CultureInvariant);

        private static string WithoutFalseSelection(string text) =>
            ScryForATribe.Replace(TheirLoot.Replace(
            ConniveBesideACounter.Replace(LandFromAmongThemToHand.Replace(TheirDiscardYourDraw.Replace(
                LooksAtTopForALand.Replace(LooksAtTopAndMakesBodies.Replace(text, " "), " "), " "), " "), " "), " "), " ");
    }
}
