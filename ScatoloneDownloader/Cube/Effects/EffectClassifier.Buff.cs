using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Buff"/>: another creature of yours, or the team,
    /// gets bigger, and that is what the card is for. The rulings are in docs/ontology/Buff.md. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked after every other tag, because a small pump counts only when the card does nothing else.
        private static bool IsBuff(Card card, string text, CardEffect otherTags) =>
            (PumpsSomebodyElse(card, text) && !EveryPumpIsBesideThePoint(card, otherTags))
            || GivesABigBase(card, text, otherTags)
            || MovesCountersItRefills.IsMatch(text);

        // A counter, a Role and a quoted pump name their beneficiary after the match, where
        // AimsOnlyAtItself does not look, so they are asked apart. Each veto blanks its own shape and asks
        // whether a pump is left.
        private static bool PumpsSomebodyElse(Card card, string text)
        {
            bool pumps = HandsSomebodyElseAPump(text)
                || (BuffPatterns.Any(p => p.IsMatch(text)) && !AimsOnlyAtItself(text, BuffPatterns, card, bareIsSelf: false));

            return pumps
                && !OnlyPumpsATribe(text) && !OnlyPumpsInsideQuotes(text) && !OnlyPumpsItsOwnCopies(card, text)
                && !OnlyPumpsWhatItPacifies(text) && !ControlPassesEveryUpkeep.IsMatch(text)
                && StillPumps(CountersOnWhatItAnimated.Replace(text, " "))
                && StillPumps(PumpOnTheTokenItMade.Replace(text, " "))
                && StillPumps(WithoutPumpsOfAnotherEffect(text));
        }

        // The token made by the same spell, larger when it is kicked (Elemental Appeal).
        private static readonly Regex PumpOnTheTokenItMade = Rx(
            @"(?<=\bcreate an? [^.\n]{0,80}\bcreature token\b[^\n]*)\bif this spell was kicked, that creature gets \+[^.\n]*");

        private static bool StillPumps(string text) =>
            BuffPatterns.Any(p => p.IsMatch(text)) || HandsSomebodyElseAPump(text);

        // The text without its reminders, without the pump of an Aura on the creature it took, and without
        // the lines whose pump rides on a kill or a shield. A permanent pump beside a shield stays
        // (Caduceus, Staff of Hermes).
        private static string WithoutPumpsOfAnotherEffect(string text)
        {
            string realPump = Parenthetical.Replace(text, " ");
            if (TookThatCreature.IsMatch(text))
            {
                realPump = PumpsWhatItTook.Replace(realPump, " ");
            }

            return string.Join('\n', realPump.Split('\n').Select(line =>
                AnswerOrShieldOnTheSameLine.IsMatch(ModeLabel.Replace(line, " ")) && !PumpIsPermanent.IsMatch(line) ? " " : line));
        }

        // A new base for one creature is a pump when it is the whole card (Scale Up), when it is half of a
        // fused card, which is two cards (Double Jump), or as a mode.
        private static bool GivesABigBase(Card card, string text, CardEffect otherTags)
        {
            bool baseIsTheCard = (BaseForOneOfYours.IsMatch(text) || BigBaseForAnyCreature.IsMatch(text))
                && (otherTags & ~CardEffect.Filter) == CardEffect.None
                && !(card.MacroType == MacroType.Creature && BaseHandedByActivation.IsMatch(text));
            return baseIsTheCard
                || (BaseItHasForOneOfYours.IsMatch(text) && FusedCard.IsMatch(text))
                || BigBaseInAMode(text, otherTags);
        }

        private static readonly Regex PumpDoubles = Rx(
            @"double (?:target creature's|that creature's|the) power|double the number of \+1/\+1 counters");

        private static readonly Regex CreaturesYouControlGet = Rx(@"creatures you control get \+");

        private static readonly Regex[] BuffPatterns =
        [
            Rx(@"gets? \+\d+/\+\d+"),
            CreaturesYouControlGet,
            Rx(@"gets? \+[xX]/\+[xX\d]|gets? \+\d+/\+[xX]|gets? \+[xX]/\+\d|gets? \+\d+/\+\d+ for each"),
            // Double strike is the one keyword that is a pump, because it doubles the damage. The beneficiary
            // is a lookbehind so that AimsOnlyAtItself finds it in front of the match (Terror of Mount
            // Velus).
            Rx(@"target [\w -]{0,25}creature[\w ' -]{0,25}gains? [\w ,]{0,30}double strike"
                + @"|(?<=(?:creatures you control|equipped creature|enchanted creature))[\w ,]{0,30}(?:gains?|have|has) [\w ,]{0,30}double strike"
                + @"|\b(?:those|these) creatures gain [\w ,]{0,30}double strike"),
            // A new base for what the card is attached to, or X/X for somebody, with the beneficiary in a
            // lookbehind again. The bare phrase mostly shrinks or animates. With defender or the loss of
            // every ability the creature is locked away (Stasis Field), and a base power under three takes it
            // down (Reduce in Stature).
            Rx(@"(?:enchanted|equipped) creature has base power and toughness(?! [0-2]/)(?![^.\n]*\b(?:has defender|loses all))"
                + @"|(?<=base power and toughness of [\w ,'-]{0,60})becomes? [xX]/[xX]"),
            PumpDoubles,
        ];

        private static readonly Regex BaseForOneOfYours = Rx(
            @"target creature you control becomes [^.\n]{0,60}with base power and toughness \d+/\d+");

        private static readonly Regex BaseItHasForOneOfYours = Rx(
            @"target creature you control[^.\n]{0,60}\. until end of turn, it has base power and toughness \d+/\d+");

        private static readonly Regex FusedCard = Rx(@"^fuse\b", RegexOptions.Multiline);

        // Anybody's creature, when the base power is three or more: under that it is taken down, not raised
        // (Serpentine Ambush against Metamorphic Blast).
        private static readonly Regex BigBaseForAnyCreature = Rx(
            @"target creature(?: or vehicle)? becomes [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+"
            + @"|\btarget creature has base power and toughness (?:[3-9]|\d{2,})/\d+");

        // Handed out by a creature every turn, it is an extra of the body (Omnibian).
        private static readonly Regex BaseHandedByActivation = Rx(
            @"^[^\n""]{0,60}:\s*(?:until end of turn, )?(?:up to one )?target creature(?: or vehicle)? (?:becomes|has) [^.\n]{0,60}?base power and toughness");

        private static readonly Regex BigBaseSaidInAMode = Rx(
            @"^\s*•[^\n]*\btarget creature(?: you control)? (?:has|becomes [^.\n]{0,60}with) base power and toughness (?:[3-9]|\d{2,})/\d+",
            RegexOptions.Multiline);

        // Counters it refills and moves are handed out every turn (Forgotten Ancient). A fixed stock is not
        // (Steel Dromedary).
        private static readonly Regex MovesCountersItRefills = Rx(
            @"(?:^increment\b|whenever [^\n]*put an? \+1/\+1 counter on this creature)[\s\S]*"
            + @"\bmove (?:any number of|x) \+1/\+1 counters from this creature onto (?:other|another target) creatures?",
            RegexOptions.Multiline);

        // The size of the body it has just animated (Rise and Shine).
        private static readonly Regex CountersOnWhatItAnimated = Rx(
            @"becomes? an? 0/0 [\w ]{0,30}creature[^\n]{0,80}?\bput \w+ \+1/\+1 counters? on (?:each [\w ]{0,30}that became a creature this way|it|that \w+)");

        private static readonly Regex PumpInsideQuotes = Rx("\"[^\"\\n]{0,120}gets? \\+[\\dXx]");

        // The quoted pump of an equipped or enchanted creature, of the team, of an enchanted land, of a
        // Background's commander or of an emblem is the card's own, one step removed (Idolized, Mystic Might,
        // Criminal Past, Ellywick Tumblestrum). A token's stays the token's.
        private static readonly Regex GrantsAQuotedPump = Rx(
            @"(?:(?:enchanted|equipped) creature|creatures you control) (?:[^.""\n]{0,60}\band )?(?:has|have|gains?) (?:[^.""\n]{0,60}\band )?"
            + @"""[^""\n]*(?:gets? \+[\dXx]|\+1/\+1 counters? on (?:this creature|it)\b)"
            + @"|enchanted land (?:has|gains?) ""[^""\n]*\btarget creature gets? \+[\dXx]"
            // Only the static pump: a counter or a trigger is the commander's business (Clan Crafter).
            + @"|commander creatures you own (?:has|have|gains?) (?:[^.""\n]{0,60}\band )?""this creature gets? \+[\dXx]"
            + @"|emblem with ""creatures you control [^.""\n]{0,80}?\bgets? \+[\dXx]");

        // A pump or a new base on the creature the Aura stole or reanimated (Dance of the Dead, Coerced to
        // Kill).
        private static readonly Regex PumpsWhatItTook = Rx(
            @"enchanted creature gets \+[\dXx]+/\+[\dXx]+|enchanted creature has base power and toughness");

        private static readonly Regex TookThatCreature = Rx(
            @"you control enchanted creature|put enchanted creature card onto the battlefield"
            + @"|enchant creature card in a graveyard|gain control of enchanted creature");

        // "Otherwise, it gets -1/-2" is the same creature under a condition, not a victim (Phyrexian Boon).
        private static readonly Regex AnswerOrShieldOnTheSameLine = Rx(
            @"(?<!otherwise, it )gets? -[\dXx]+/-[\dXx]|\bfights?\b|prevent all (?:combat )?damage");

        private static readonly Regex CounterOnSomebodyElse = Rx(
            // The wordings of a counter on somebody else. Not the counter a trigger waits for (Omarthis,
            // Ghostfire Initiate).
            @"(?<!\bwhenever you put (?:one or more|a|an) )"
            + @"\+[\dX]+/\+[\dX]+ counters?(?:,? (?:and )?an? [\w ]{0,20}counter,?(?: and an? [\w ]{0,20}counter)?)?"
            + @" ?(?:equal to [\w' ]{0,30} )?on "
            + @"(?:target|another|each|up to|one or more|enchanted)"
            // Entering with it: another creature, or the one just cast (Communal Brewing).
            + @"|(?:(?:each other|other|another) [\w ,'-]{0,40}|\bcast\b[^\n]{0,120}that creature )enters? with "
            + @"(?:an additional|\w+ additional) \+1/\+1 counter"
            + @"|\benchanted creature attacks, put an? \+1/\+1 counter on it\b"
            + @"|distribute [\w ]{0,20}\+1/\+1 counters"
            + @"|\bsupport [\dxX]"
            // Scavenge for a whole graveyard (Young Deathclaws).
            + @"|\b(?:has|have) scavenge\b"
            + @"|\bput (?:a|an|one|two|three) \+1/\+1 counters? on a creature you control"
            // "It" after an activation that named its target (Tyrite Sanctum).
            + @"|(?m:^)[^\n:]{1,40}: target [\w ]{0,30}creature[^.\n]{0,60}\. put an? \+1/\+1 counter on it\b"
            + @"|\ba number of additional \+1/\+1 counters"
            + @"|choose a player\. they put (?:a|an|one|two|three) \+1/\+1 counters? on a creature they control"
            // "It" after a trigger on a creature (Tribute to the World Tree). Not a token, which is a tribe
            // (Securitron Squadron).
            + @"|whenever (?:(?:a|another) (?:nontoken )?creature(?! token)(?: you control)?|either of those creatures) [^\n]{0,80}put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            // "It" after a creature chosen in the sentence before (Elspeth Resplendent).
            + @"|\bchoose (?:up to one )?target creature(?: you control)?\. [^\n]{0,60}?\+1/\+1 counters?[^.\n]{0,100} on (?:it|that creature)\b"
            + @"|\+1/\+1 counters? on equipped creature\b"
            + @"|\bequipped creature [^.\n]{0,40}, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            // Not the creature just handed to an opponent (Jon Irenicus, Shattered One).
            + @"|(?<!control of (?:up to one )?)target creature you control\. put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            + @"|for each of them, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            + @"|\bbolster (?:\d|x)\b"
            + @"|\b(?:have|has) riot\b"
            + @"|(?:^|\n|, )mentor\b"
            // Off this card only: one moved between two of your creatures adds nothing.
            + @"|\bmove (?:a|an|one) (?:\+1/\+1 )?counters? from this (?:artifact|enchantment) onto"
            + @"|\breinforce (?:[2-9]|x)\b"
            + @"|\bput the same number of each kind of counter on (?:that creature|it)\b");

        // Double strike for "it" (Kayla's Command), in a mode of the equipped creature's attack (The Spear of
        // Leonidas), or in the team's list of keywords (Bleeding Effect).
        private static readonly Regex DoubleStrikeForAnother = Rx(
            @"(?:target|a|another) creature you control\. (?:it|that creature) gains [\w ,]{0,30}double strike"
            + @"|(?:equipped|enchanted) creature attacks\b[^\n]*(?:\n•[^\n]*){0,4}?(?:\n• (?:[^—\n]{1,30}— )?|, )it gains [\w ,]{0,30}double strike"
            + @"|creatures you control gain [^.\n]{0,80}\. the same is true for [\w ,]{0,80}double strike");

        // On your creatures only, an Equipment's included: an Aura's can kill one of theirs (Grave
        // Servitude).
        private static readonly Regex PlusMinusOnYours = Rx(@"\b(?:creatures? you control|equipped creature) gets? \+[1-9]\d*/-[1-9]\d*");

        private static readonly Regex CounterForAnOpponent = Rx(
            @"\+1/\+1 counters? on [\w ]{0,30}(?:each |an |target )?opponent"
            + @"|\+1/\+1 counters? on target creature of defending player's choice");

        // Its controller picks the direction each time (Pemmin's Aura).
        private static readonly Regex PlusMinusEitherWayOnTheEnchanted = Rx(
            @"enchanted creature gets \+[1-9]\d*/-[1-9]\d* or -[1-9]\d*/\+[1-9]\d*");

        // The base comes with a counter (Sauron, Dino Devotee).
        private static readonly Regex CounterMakesABigBase = Rx(
            @"put an? [\w-]+ counter on (?:another )?target creature\. it's an? [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+");

        // "You get an emblem" names no tribe (Domri Rade).
        private static readonly Regex TribalPump = new(
            ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? (?:you control )?(?:get|have)\b"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"(?!You\b)[A-Z][\w']+s? (?:you control )?(?:get|have)\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+ creature gets"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? get \+"
            // The other names of a tribe: a card name (Rohgahh of Kher Keep), a clause after the noun
            // (Skeleton Crew), a list (The Swarmweaver).
            + @"|[Cc]reatures? you control named [\w' ,-]{1,40} gets? \+"
            + @"|each creature you control named [\w' ,-]{1,40} gets? \+"
            + @"|[Cc]reatures? you control that's an? " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)* gets? \+"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe
            + @"[A-Z][\w']+s?(?:, [A-Z][\w']+s?){0,20},? and [A-Z][\w']+s?(?: creatures?)? you control (?:get|have)\b"
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ you control gets\b"
            // The counter a tribe's spell enters with (Torgal), or only a creature of the tribe gets (Aunt
            // May, Wakandan Royal Guard).
            + @"|cast (?:a|an|your first) " + NotATribe + @"[A-Z][\w']+ creature spell[^.\n]{0,60}enters with\b"
            + @"|[Ii]f (?:it's|(?:that creature|it) is) (?:an?|another) " + NotATribe + @"[A-Z][\w']+, put [\w ]{0,20}\+1/\+1 counters? on it\b(?: instead)?"
            + @"|[Ii]f (?:that creature|it) is an? " + NotATribe + @"[A-Z][\w']+, it (?:also )?gets \+"
            // Counters on a tribe: each or a target, a clause, distributed, or as they enter (Camellia, the
            // Seedmiser, Kibo, Uktabi Prince, Numa, Joraga Chieftain, Slinza).
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?" + NotATribe
            + @"[A-Z][\w'-]+s?(?: or [A-Z][\w'-]+s?)?(?: creatures?)?(?: you control\b|(?=[.,])|(?= for each\b))"
            + @"|\+1/\+1 counters? on each (?:other )?creature you control that's an? " + NotATribe
            + @"[A-Z][\w']+(?:,? or (?:an? )?[A-Z][\w']+)*"
            + @"|\+1/\+1 counters among (?:any number of |up to \w+ )?target " + NotATribe + @"[A-Z][\w']+\b"
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ (?:creature )?you control enters? with\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+(?:, [A-Z][\w']+)*,?(?: or [A-Z][\w']+)? you control gets\b"
            // Tokens are a tribe by another name (Hildibrand Manderville).
            + @"|[Cc]reature tokens you control (?:get|have)\b"
            + @"|\+1/\+1 counters? on each (?:creature )?token you control\b"
            + @"|\bdouble the power of each " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)? you control\b"
            // Colorless is the one colour that is a tribe (Kozilek, the Broken Reality).
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?(?:other )?[Cc]olorless creatures? (?:you control )?(?:gets?|have|has|enters? with)\b"
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?colorless creatures?\b"
            + @"|[Tt]arget colorless creature (?:you control )?gets\b",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // From here on: how big a pump is, how often it comes, and whether it is the point of the card. A
        // double strike or a base is left standing, and keeps the tag.
        private static readonly Regex PumpNumbers = Rx(
            @"\bgets? \+(?<a>\d+|x)/\+(?<b>\d+|x)|\bgets? \+(?<a>\d+|x)/[-+]0\b|\bgets? [-+]0/\+(?<b>\d+|x)");

        private static readonly Regex PumpForEach = Rx(@"\bgets? \+\d+/\+(?:\d+|0)(?: until end of turn)? for each");

        private static readonly Regex PumpCounters = Rx(
            @"\b(?:put|puts|distribute|with)(?: an additional| additional)? "
            + @"(?<n>a|an|one|two|three|four|five|six|seven|x|that many|\d+)(?: additional)? \+1/\+1 counters?"
            + @"|\bbolster (?<n>\d+|x)\b");

        // Every Role but the Cursed one gives +1/+1 or better.
        private static readonly Regex GivesARole = Rx(
            @"create (?:a|an) (?:monster|royal|sorcerer|virtuous|wicked|young hero) role tokens? attached to");

        // "That creature enters with" is the one just cast, not the card (Communal Brewing).
        private static readonly Regex PumpOnItself = Rx(
            @"\bthis (?:creature|permanent|vehicle|spacecraft) gets\b|\+1/\+1 counters? on this\b|(?<!\bthat creature )\benters with");

        // "It gets" is the card only when the clause in front is about the card: its own trigger or
        // condition, also with a payment (Riparian Tiger), its exert, or a cost taken off itself (Sawtooth
        // Thresher). In "whenever enchanted creature becomes blocked, it gets" it is somebody else.
        private static readonly Regex PronounIsTheCard = Rx(
            @"(?:whenever|when|as long as|if) this (?:creature|permanent|vehicle|spacecraft)(?! or )[^.,]{0,120},\s*"
            + @"(?:you may [^.]{0,60}\.\s*if you do,\s*)?(?:it gets|put [^.]{0,40}counters? on it\b)"
            + @"|exert this (?:creature|vehicle)[^.]{0,60}\.\s*when you do, it gets"
            + @"|from this (?:creature|permanent|vehicle|spacecraft)[^:\n]{0,20}:\s*it gets");

        // The area has to be what gets the pump, not what a condition counts (Hundred-Battle Veteran).
        private static readonly Regex PumpOverAnArea = Rx(
            @"\b(?:[\w-]+ )?creatures(?: [\w' ,-]{0,40})? get\b|\beach (?:other )?[\w -]{0,25}creature\b|\bon each\b"
            + @"|\ball creatures\b");

        private static readonly Regex PumpOnSeveral = Rx(
            @"\b(?:two|three|one or two|up to two|up to three|up to x|any number of|x|each of up to \w+) (?:other )?target|\ba third target"
            + @"|\beach of up to\b|\bdistribute\b");

        private static readonly Regex PumpIsPermanent = Rx(@"\b(?:enchanted|equipped) (?:creature|permanent)s? (?:gets?|has)\b");

        // Whole words: "otherwise" is not "other" (Lily Bowen).
        private static readonly Regex PumpNamesSomebody = Rx(@"\b(?:target|another|other)\b");

        // The pump only aims the removal (Felling Blow).
        private static readonly Regex Bite = Rx(@"deals? damage equal to (?:its|their|that creature's) power|\bfights?\b");

        // The name of a mode is no fight: "Stand and Fight" (You're Ambushed on the Road).
        private static readonly Regex ModeLabel = Rx(@"^\s*•[^—\n]{1,40} — ");

        // Counters on bodies the same sentence made (Valgavoth's Onslaught), or on what they turn into a
        // creature (Case of the Filched Falcon, Rootwise Survivor).
        private static readonly Regex CountersMakeTheBody = Rx(
            @"(?:manifest dread|\bcloak|\bcreate)[^.\n]{0,80}counters? on (?:each of )?(?:those|these) (?:creatures|tokens)\b"
            + @"|counters? on target noncreature [\w ]{0,20}\. it becomes an? 0/0\b"
            + @"|counters? on (?:up to one )?target land you control\. (?:it|that land) becomes an? 0/0\b");

        private static readonly Regex ModeChosenAgain = Rx(@"choose the same mode more than once");

        private static readonly Regex TemporaryAtSorcerySpeed = Rx(@"until end of turn[^\n]{0,40}activate only as a sorcery");

        private static readonly Regex WarpKeyword = Rx(@"^warp \{", RegexOptions.Multiline);

        // It names who triggers, not a counter being put (Rayblade Trooper).
        private static readonly Regex CounterAsACondition = Rx(@"\bwith (?:a|one or more) \+1/\+1 counters? on (?:it|them)\b");

        private static readonly Regex AbilityWordPrefix = Rx(@"^[^—\n]{1,40}— ");

        private static readonly Regex OwnTrigger = Rx(@"^(?:when|whenever|at the beginning|at end of combat)|^[^:\n]{1,60}:");

        private static readonly Regex OneChapter = Rx(@"^[ivx]+ —");

        private static readonly Regex PaidCost = Rx(@"\{|\btap\b|sacrifice|discard|pay|exile|remove|equip");

        private static readonly Regex CostSpendsTheCard = Rx(@"sacrifice this|exile this card from your graveyard");

        private static readonly Regex RepeatingTrigger = Rx(@"^(?:whenever|at the beginning|at end of combat)|\band whenever\b|\benters or attacks\b");

        private static readonly Regex UntilEndOfTurn = Rx(@"until end of turn");

        private static readonly Regex PutsCounters = Rx(@"\bput\b|\bdistribute\b|\bbolster\b");

        private static readonly Regex GetsPlus = Rx(@"\bgets? \+|\bget \+");

        private static readonly Regex PumpBesideAShield = Rx(
            @"\bgets? \+[\dx]+/[-+][\dx]+ and gains? (?:indestructible|hexproof|shroud|protection from"
            + @"|""when this creature dies(?: or is put into exile from the battlefield)?, return)");

        private static readonly Regex PumpWithLifelink = Rx(@"\bgets? \+[\dx]+/[-+][\dx]+ and gains? lifelink\b");

        private static readonly Regex CounterWithAKeywordCounter = Rx(@"\+1/\+1 counters?,? (?:and )?an? [\w ]{1,20}counter\b");

        private enum PumpTiming { Once, Instant, Repeat, Static }

        private static PumpTiming TimingOfPump(Card card, string head, string? bullet)
        {
            foreach (string raw in bullet != null ? [bullet, head] : new[] { head })
            {
                string line = raw.Trim().TrimStart('•').Trim().ToLowerInvariant();

                // Before the ability word is stripped, because "I, II, III —" has the same shape.
                if (SeveralChapters.IsMatch(line)) { return PumpTiming.Repeat; }

                if (!line.StartsWith("when") && !line.StartsWith("at "))
                {
                    line = AbilityWordPrefix.Replace(line, string.Empty);
                }

                // A bullet without a trigger of its own takes its head's.
                if (ReferenceEquals(raw, bullet) && !OwnTrigger.IsMatch(line))
                {
                    continue;
                }

                if (LoyaltyCost.IsMatch(line)) { return PumpTiming.Repeat; }
                if (OneChapter.IsMatch(line)) { return PumpTiming.Once; }

                int colon = line.IndexOf(':');
                if (colon > 0 && !line.StartsWith("when") && !line.StartsWith("at the")
                    && PaidCost.IsMatch(line[..colon]))
                {
                    // The card can be sacrificed by name too (Hajar, Loyal Bodyguard).
                    string cost = line[..colon];
                    string name = ShortName(card).ToLowerInvariant();
                    bool spendsTheCard = CostSpendsTheCard.IsMatch(cost)
                        || (name.Length >= 3 && cost.Contains("sacrifice " + name, StringComparison.Ordinal));
                    return spendsTheCard ? PumpTiming.Once : PumpTiming.Repeat;
                }

                if (RepeatingTrigger.IsMatch(line)) { return PumpTiming.Repeat; }
                if (line.StartsWith("when")) { return PumpTiming.Once; }

                string whole = (head + " " + bullet).ToLowerInvariant();
                if (!UntilEndOfTurn.IsMatch(whole) && !PutsCounters.IsMatch(whole) && GetsPlus.IsMatch(whole))
                {
                    return PumpTiming.Static;
                }

                string front = (card.TypeLine ?? string.Empty).Split("//")[0];
                bool flash = card.Keywords?.Contains("Flash", StringComparer.OrdinalIgnoreCase) == true;
                return front.Contains("Instant", StringComparison.OrdinalIgnoreCase) || (flash && !FrontFaceIsACreature(card))
                    ? PumpTiming.Instant
                    : PumpTiming.Once;
            }

            return PumpTiming.Once;
        }

        private static int SizeOfPump(string piece, bool countsEach)
        {
            int best = 0;
            foreach (Match m in PumpNumbers.Matches(piece))
            {
                foreach (Group g in new[] { m.Groups["a"], m.Groups["b"] })
                {
                    if (g.Success)
                    {
                        best = Math.Max(best, int.TryParse(g.Value, out int v) ? v : 9);
                    }
                }
            }

            foreach (Match m in PumpCounters.Matches(piece))
            {
                best = Math.Max(best, m.Groups["n"].Value.ToLowerInvariant() switch
                {
                    "a" or "an" or "one" => 1,
                    "two" => 2,
                    "three" => 3,
                    "four" => 4,
                    "five" => 5,
                    "six" => 6,
                    "seven" => 7,
                    string d when int.TryParse(d, out int v) => v,
                    _ => 9,
                });
            }

            if ((PumpForEach.IsMatch(piece) && countsEach) || PumpDoubles.IsMatch(piece))
            {
                best = Math.Max(best, 9);
            }

            return best;
        }

        private static readonly Regex PreparedOnEveryTrigger = Rx(
            @"^(?:whenever|at the beginning of)[^\n]{0,80}\bbecomes prepared\b", RegexOptions.Multiline);

        // A bite never counts, nor a tribe, nor counters that make a body, nor what rides on a shield. The
        // rest counts when it is static, over an area, on several creatures, or two or more. A small one
        // counts when it repeats on a noncreature, or when it is all the spell does.
        private static bool PumpCounts(Card card, string head, string piece, string line, PumpTiming timing, CardEffect otherTags)
        {
            bool single = !PumpOverAnArea.IsMatch(piece) && !PumpOnSeveral.IsMatch(piece);
            bool creature = FrontFaceIsACreature(card);

            // A creature's "for each" on entry is worth the number it prints (Eastfarthing Farmer).
            bool entersOnce = creature && timing == PumpTiming.Once && EntersTrigger.IsMatch(head.Trim());

            // What everybody gets: the tribe's bigger count is judged apart (Wakandan Royal Guard).
            int size = SizeOfPump(TribalPump.Replace(piece, " "), countsEach: !entersOnce);

            if (Bite.IsMatch(ModeLabel.Replace(piece, " ")) && timing is PumpTiming.Once or PumpTiming.Instant)
            {
                return false;
            }

            // A piece that pumps the team and then a tribe is the team's (Take to the Streets).
            if ((TribalPump.IsMatch(piece) && !PumpsATribeItMakes(card.OracleText ?? string.Empty)
                    && !PumpNumbers.IsMatch(TribalPump.Replace(piece, " "))
                    && !PumpCounters.IsMatch(TribalPump.Replace(piece, " ")))
                || CountersMakeTheBody.IsMatch(piece))
            {
                return false;
            }

            // Said in the same breath as a shield it is the shield's rider (Dark Endurance), unless it is
            // +5/+5 or more (Stonewood Invocation) or another pump is on the line (Flare of Faith). The line
            // keeps its quotes, because "When this creature dies, return it" is a quoted shield.
            if (timing is PumpTiming.Once or PumpTiming.Instant && otherTags.HasFlag(CardEffect.Protection)
                && PumpBesideAShield.IsMatch(line) && !PumpNumbers.IsMatch(PumpBesideAShield.Replace(line, " "))
                && size < 5)
            {
                return false;
            }

            // Filter is no other effect: a scry 1 beside the pump changes nothing (Storm Strike). Nor is a
            // shield granted with lifelink (Return to Action). A one-shot counter that comes with a keyword
            // counter hands out the keyword (Sagu Pummeler), unless it is the whole spell (Gift of the
            // Viper).
            CardEffect riders = CardEffect.Filter | (PumpWithLifelink.IsMatch(line) ? CardEffect.Protection : CardEffect.None);
            bool pumpIsTheCard = (otherTags & ~riders) == CardEffect.None;
            bool spell = timing == PumpTiming.Instant
                || (card.TypeLine ?? string.Empty).Split("//")[0].Contains("Sorcery", StringComparison.OrdinalIgnoreCase);

            if (timing is PumpTiming.Once or PumpTiming.Instant && CounterWithAKeywordCounter.IsMatch(piece)
                && !(spell && pumpIsTheCard))
            {
                return false;
            }

            if (!single || timing == PumpTiming.Static)
            {
                return true;
            }

            // Bought at least twice (Season of Gathering).
            if (ModeChosenAgain.IsMatch(card.OracleText ?? string.Empty))
            {
                size *= 2;
            }

            if (timing == PumpTiming.Repeat)
            {
                if (size >= 2)
                {
                    return true;
                }

                // A creature that hands out a counter or a Role every turn pumps; a small pump that wears off
                // is an extra of its body (Galadriel, Gift-Giver).
                if (creature)
                {
                    return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " ")) || GivesARole.IsMatch(piece);
                }

                // +1/+1 for the turn at sorcery speed is nothing beside another effect (Starnheim Memento).
                return !TemporaryAtSorcerySpeed.IsMatch(piece) || pumpIsTheCard;
            }

            // Counters put on entry add up over the entries: unearth, encore, warp (Simian Simulacrum, Drix
            // Fatemaker).
            bool countersOnEntry = creature && PutsCounters.IsMatch(piece)
                && EntersTrigger.IsMatch(head.Trim());

            if (countersOnEntry)
            {
                size *= EntriesOf(card.OracleText ?? string.Empty) + (WarpKeyword.IsMatch(card.OracleText ?? string.Empty) ? 1 : 0);
            }

            if (size >= 2)
            {
                return true;
            }

            // Its spell face is cast again each time (Abigale, Poet Laureate).
            if (creature && PreparedOnEveryTrigger.IsMatch(card.OracleText ?? string.Empty))
            {
                return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " "));
            }

            return spell && pumpIsTheCard;
        }

        // Every pump that PumpCounts judges fails, or is on the card itself, and nothing that reads as one
        // is left once they are blanked.
        private static bool EveryPumpIsBesideThePoint(Card card, CardEffect otherTags)
        {
            string withQuotes = Parenthetical.Replace(card.OracleText ?? string.Empty, " ");
            string own = Quoted.Replace(withQuotes, " ");
            string rest = own;

            // Neither pattern crosses a line break, so the two texts split alike.
            string[] ownLines = own.Split('\n');
            string[] quotedLines = withQuotes.Split('\n');
            bool judged = false;
            bool sawItself = false;

            // Older cards name themselves, and a legendary goes by its first name (Rashka the Slayer).
            string shortName = (card.Name ?? string.Empty).Split(" //")[0].Split(',')[0].Trim();

            List<string> ownNames = [shortName];
            if ((card.TypeLine ?? string.Empty).Contains("Legendary", StringComparison.OrdinalIgnoreCase)
                && shortName.Split(' ')[0] is { Length: >= 3 } firstName && firstName != shortName)
            {
                ownNames.Add(firstName);
            }

            List<(string Head, List<string> Bullets)> blocks = [];
            foreach (string line in own.Split('\n'))
            {
                if (line.TrimStart().StartsWith('•') && blocks.Count > 0)
                {
                    blocks[^1].Bullets.Add(line);
                }
                else
                {
                    blocks.Add((line, []));
                }
            }

            foreach ((string head, List<string> bullets) in blocks)
            {
                foreach ((string piece, string? bullet) in bullets.Select(b => (b, (string?)b)).Prepend((head, null)))
                {
                    if (!PumpNumbers.IsMatch(piece) && !PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " "))
                        && !PumpDoubles.IsMatch(piece) && !GivesARole.IsMatch(piece))
                    {
                        continue;
                    }

                    bool single = !PumpOverAnArea.IsMatch(piece) && !PumpOnSeveral.IsMatch(piece);
                    bool namesItself = ownNames.Any(n => n.Length > 2
                        && (piece.Contains(n + " gets", StringComparison.OrdinalIgnoreCase)
                            || piece.Contains("counters on " + n, StringComparison.OrdinalIgnoreCase)
                            || piece.Contains(n + ": it gets", StringComparison.OrdinalIgnoreCase)));
                    bool pronounIsItself = PronounIsTheCard.IsMatch(piece);
                    bool onItself = single && !PumpIsPermanent.IsMatch(piece)
                        && (((PumpOnItself.IsMatch(piece) || namesItself) && !PumpNamesSomebody.IsMatch(piece))
                            || pronounIsItself);

                    sawItself |= onItself;

                    if (!onItself)
                    {
                        PumpTiming timing = TimingOfPump(card, head, bullet);
                        if (PumpIsPermanent.IsMatch(piece) && timing != PumpTiming.Repeat)
                        {
                            timing = PumpTiming.Static;
                        }

                        // A Buff of its own, whatever the counter beside it (Kayla's Command).
                        if (DoubleStrikeForAnother.IsMatch(piece))
                        {
                            return false;
                        }

                        int at = Array.IndexOf(ownLines, piece);
                        string line = at >= 0 ? quotedLines[at] : piece;
                        if (PumpCounts(card, head, piece, line, timing, otherTags))
                        {
                            return false;
                        }

                        judged = true;
                    }

                    rest = rest.Replace(piece, " ");
                }
            }

            return (judged || sawItself)
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        // The pump belongs to the token or creature that receives the ability, whoever it points at (Mabel,
        // Heir to Cragflame). Any other Buff wording outside the quotes keeps the tag (Blacksmith's
        // Talent).
        private static bool OnlyPumpsInsideQuotes(string text) =>
            PumpInsideQuotes.IsMatch(text) && !PumpNumbers.IsMatch(Quoted.Replace(text, " "))
            && !BuffPatterns.Any(p => p.IsMatch(Quoted.Replace(text, " ")))
            && !GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "));

        // The wordings that name their beneficiary where AimsOnlyAtItself does not look.
        private static bool HandsSomebodyElseAPump(string text) =>
            (CounterOnSomebodyElse.IsMatch(text) && !CounterForAnOpponent.IsMatch(text))
            || GivesARole.IsMatch(Quoted.Replace(text, " "))
            || GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "))
            || DoubleStrikeForAnother.IsMatch(text)
            || PlusMinusOnYours.IsMatch(text)
            || PlusMinusEitherWayOnTheEnchanted.IsMatch(text)
            || CounterMakesABigBase.IsMatch(text);

        // The creatures that share its name are the card itself (Gruff Triplets).
        private static bool OnlyPumpsItsOwnCopies(Card card, string text)
        {
            Regex itsCopies = new(@"[^.\n]*\beach (?:other )?creatures? you control named "
                + Regex.Escape(ShortName(card)) + @"\b[^.\n]*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            string rest = itsCopies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        // The pump of an Aura that says "can't attack" is how it pacifies (Cagemail). "Can't attack you" and
        // "can't block" leave the creature attacking (Vow of Lightning).
        private static bool OnlyPumpsWhatItPacifies(string text)
        {
            string rest = AuraPumpThatPacifies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !HandsSomebodyElseAPump(rest);
        }

        // Beside the other modes' tags (Quandrix Charm), but a mode of a Protection spell is the shield's
        // (Secret Identity).
        private static bool BigBaseInAMode(string text, CardEffect otherTags) =>
            !otherTags.HasFlag(CardEffect.Protection) && BigBaseSaidInAMode.IsMatch(text);

        private static readonly Regex AuraPumpThatPacifies = Rx(
            @"enchanted creature gets \+\d+/\+\d+ and can't attack\.");

        // It pumps for whoever holds it that turn (Karona, False God).
        private static readonly Regex ControlPassesEveryUpkeep = Rx(
            @"each player's upkeep, that player [^.\n]*gains control of");

        private static bool OnlyPumpsATribe(string text)
        {
            if (!TribalPump.IsMatch(text) || PumpsATribeItMakes(text))
            {
                return false;
            }

            // Asked with PumpNumbers and not BuffPatterns: the tribal phrase stops at the verb and leaves its
            // numbers behind.
            string rest = TribalPump.Replace(text, " ");
            return !PumpNumbers.IsMatch(rest)
                && !CreaturesYouControlGet.IsMatch(rest)
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        // The card hands the type to any creature again and again, so it is no tribe (Beorn the Fierce),
        // unless it needs the tribe first (Captivating Vampire).
        private static bool PumpsATribeItMakes(string text)
        {
            foreach (Match grant in RepeatedGrantOfAType.Matches(text))
            {
                string tribe = grant.Groups["tribe"].Value;
                string beforeTheType = grant.Value[..(grant.Groups["tribe"].Index - grant.Index)];
                Regex namesTheTribe = new(@"\b" + Regex.Escape(tribe) + @"s?\b", RegexOptions.CultureInvariant);
                if (namesTheTribe.IsMatch(beforeTheType))
                {
                    continue;
                }

                if (TribalPump.Matches(text).Any(pump => namesTheTribe.IsMatch(pump.Value)))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly Regex RepeatedGrantOfAType = new(
            @"^(?:(?i:at the beginning of|whenever)|[^\n:]{1,80}:)[^\n]*?\b(?:becomes|is) an? (?<tribe>[A-Z][\w']+) in addition to its other (?:creature )?types",
            RegexOptions.Multiline | RegexOptions.CultureInvariant);
    }
}
