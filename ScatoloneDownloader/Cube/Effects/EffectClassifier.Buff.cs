using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Buff"/>. The rulings are in
    /// docs/ontology/Buff.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Late, because B2 asks whether the card does anything else:
        // a small pump at instant speed is Buff only when it IS the card.
        // Ruled 2026-09-25; see EveryPumpIsBesideThePoint.
        // B2 holds for a cantrip that comes back to the hand too, ruled
        // 2026-12-13 ("perde Buff, B2 vale"): Killian's Confidence's
        // +1/+1 is a rider of its CardAdvantage, and the exemption of
        // 2026-12-12 that kept its Buff is gone.
        private static bool IsBuff(Card card, string text, CardEffect otherTags) =>
            (PumpsSomebodyElse(card, text) && !EveryPumpIsBesideThePoint(card, otherTags))
            || GivesABigBase(card, text, otherTags)
            || MovesCountersItRefills.IsMatch(text);

        // Buff and Protection need a beneficiary that is not the card itself.
        // A creature that pumps or shields ONLY itself has a stat line, not an
        // effect: it answers nothing for the rest of the board and changes no
        // deck's plan, whereas Giant Growth and Mother of Runes are cards you
        // hold up for whatever needs them. Same reading as the Mill guard —
        // ask what the text does for someone else.
        // The two differ in what SILENCE means, which is a fact about how the
        // two are written rather than a hedge. A P/T change always names who
        // gets it, so an unrecognised subject ("Nonartifact creatures get
        // +2/+2") is somebody else and the tag stands. Protection words are
        // keyword abilities a card can simply HAVE: a line reading "Ward {2}"
        // or "Protection from red" has no subject precisely because the
        // subject is the card itself.
        // Added AFTER that gate, not folded into BuffPatterns: the gate reads
        // the text BEFORE a match for its subject, and a counter names its
        // beneficiary after ("put a +1/+1 counter ON target creature"), so it
        // would be stripped every time. See CounterOnSomebodyElse (Combat.cs).
        // A Role and a quoted pump handed to an equipped creature join them
        // for the same reason. See HandsSomebodyElseAPump.
        // Late, so it can take the tag back off whichever rule granted it:
        // a card whose ONLY pump is restricted to one creature type. See
        // TribalPump (Combat.cs); the "only" is why the tribal phrases are blanked and
        // the question asked again rather than tested in place.
        // The counters that size what the card animated (2026-11-12, see
        // CountersOnWhatItAnimated): asked again without them.
        // Three more ways a pump belongs to something other than this tag,
        // all ruled 2026-09-21. Each is asked by BLANKING the shape and
        // seeing whether any pump is left standing, so a card that explains
        // rampage on one line and pumps on another keeps the tag.
        // A new BASE for one creature of yours is a pump when it is the whole
        // card, the same B2 asked the other way round: Scale Up's 6/4 Wurm
        // (tagged 2026-10-20) is the card, Secret Identity's 3/4 Hero is one
        // mode of a Protection spell (untagged). Read 2026-10-27, and for ANY
        // target creature when the base power is three or more, 2026-11-05.
        // A FUSED card is two cards in one, so Double Jump's pump keeps the Buff
        // beside the bite of its other half, read 2026-12-12; see
        // BaseItHasForOneOfYours. A big base in a MODE needs no whole card
        // (BigBaseInAMode), and the counters a creature refills and
        // moves are asked here too (MovesCountersItRefills), both 2026-12-20.
        private static bool PumpsSomebodyElse(Card card, string text)
        {
            bool pumps = HandsSomebodyElseAPump(text)
                || (BuffPatterns.Any(p => p.IsMatch(text)) && !AimsOnlyAtItself(text, BuffPatterns, card, bareIsSelf: false));

            return pumps
                && !OnlyPumpsATribe(text) && !OnlyPumpsInsideQuotes(text) && !OnlyPumpsItsOwnCopies(card, text)
                && !OnlyPumpsWhatItPacifies(text) && !ControlPassesEveryUpkeep.IsMatch(text)
                && StillPumps(CountersOnWhatItAnimated.Replace(text, " "))
                && StillPumps(WithoutPumpsOfAnotherEffect(text));
        }

        private static bool StillPumps(string text) =>
            BuffPatterns.Any(p => p.IsMatch(text)) || HandsSomebodyElseAPump(text);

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

        private static bool GivesABigBase(Card card, string text, CardEffect otherTags)
        {
            bool baseIsTheCard = (BaseForOneOfYours.IsMatch(text) || BigBaseForAnyCreature.IsMatch(text))
                && (otherTags & ~CardEffect.Filter) == CardEffect.None
                && !(card.MacroType == MacroType.Creature && BaseHandedByActivation.IsMatch(text));
            return baseIsTheCard
                || (BaseItHasForOneOfYours.IsMatch(text) && FusedCard.IsMatch(text))
                || BigBaseInAMode(text, otherTags);
        }

        // Declared before BuffPatterns, which holds it, and also read by
        // EveryPumpIsBesideThePoint below.
        private static readonly Regex PumpDoubles = Rx(
            @"double (?:target creature's|that creature's|the) power|double the number of \+1/\+1 counters");

        // Declared before BuffPatterns, which holds it, and also read by
        // OnlyPumpsATribe.
        private static readonly Regex CreaturesYouControlGet = Rx(@"creatures you control get \+");

        // Hoisted out of the rule table: the beneficiary guard
        // re-walks their matches to see WHO the effect lands on.
        private static readonly Regex[] BuffPatterns =
        [
            Rx(@"gets? \+\d+/\+\d+"),
            CreaturesYouControlGet,
            // Removed 2026-11-24: every card "+N/+N until end of turn" read is
            // read by the first pattern of this array (measured: no proposal
            // moves).
            // A pump sized by X or by a count is still a pump; the rules only
            // read digits. Added to THIS array rather than OR'd in later, which
            // matters: half the cards it reaches are self-pumps ("this creature
            // gets +1/+0 for each artifact you control") and only the beneficiary
            // guard below can tell those apart. Added 2026-09-18.
            Rx(@"gets? \+[xX]/\+[xX\d]|gets? \+\d+/\+[xX]|gets? \+[xX]/\+\d|gets? \+\d+/\+\d+ for each"),
            // DOUBLE STRIKE is the one keyword that is a pump: it doubles the
            // damage, which is doubling power by another name. Ruled 2026-09-18,
            // and it is the ONLY exception — granting flying, deathtouch,
            // lifelink or even first strike is not Buff, because none of them
            // changes what the numbers are. Measured: any double-strike grant
            // scores 117, this one 107 before the five cards it disagreed with
            // were realigned to match.
            Rx(@"target [\w -]{0,25}creature[\w ' -]{0,25}gains? [\w ,]{0,30}double strike"
                // The beneficiary is a LOOKBEHIND so the subject guard reads it in
                // front of the match: "When this creature enters, creatures you
                // control gain double strike" (Terror of Mount Velus, Buff by hand)
                // matched from "creatures you control" and left the guard only the
                // trigger's "this creature", which it read as a self-pump. Ruled
                // 2026-11-24 ("doppio attacco a squadra / più creature", family 3 of
                // 3: Terror of Mount Velus, Sigarda's Vanguard, both Buff by hand).
                + @"|(?<=(?:creatures you control|equipped creature|enchanted creature))[\w ,]{0,30}(?:gains?|have|has) [\w ,]{0,30}double strike"
                // SEVERAL creatures chosen first (Sigarda's Vanguard's "choose any
                // number of creatures with different powers. Those creatures gain
                // double strike").
                + @"|\b(?:those|these) creatures gain [\w ,]{0,30}double strike"),
            // SETTING base power and toughness is the third vocabulary for
            // raising them, ruled 2026-09-21. Written narrowly: an Aura or an
            // Equipment setting the body of the thing it is attached to, or a
            // card setting somebody's base to X/X. The BARE phrase is not here
            // and was measured — of the 30 reviewed cards that say "base power
            // and toughness", only 6 are tagged, because most of them SHRINK
            // (Turn to Frog, Sorceress Queen, Humility) or animate a land. The
            // two halves split on the NUMBER, and a threshold on the number is
            // exactly the shape this project has refused before, so Sephiroth
            // and Atomic Microsizer stay misses rather than get a guessed rule.
            // NB the second alternative is written as a LOOKBEHIND so the match
            // starts after the beneficiary. The guard below reads the text in
            // FRONT of a match for its subject, and "the base power and
            // toughness OF ANOTHER TARGET CREATURE YOU CONTROL become X/X" puts
            // that subject in the middle — matching from the start of the phrase
            // leaves the guard looking at the trigger and calling it a self-buff.
            // A base that comes with DEFENDER or the loss of every ability is the
            // creature locked away, not raised: Stasis Field's 0/2 is Pacify
            // alone (2026-10-14).
            Rx(@"(?:enchanted|equipped) creature has base power and toughness(?![^.\n]*\b(?:has defender|loses all))"
                + @"|(?<=base power and toughness of [\w ,'-]{0,60})becomes? [xX]/[xX]"),
            // DOUBLING is multiplication where the rest of this tag is addition,
            // and it lands in the same place. Ruled 2026-09-21: Bulk Up doubles
            // a creature's power, Double Trouble doubles everyone's, and Seismic
            // Tutelage doubles the counters already on the enchanted creature.
            PumpDoubles,
        ];

        // The one base the bare phrase's split leaves readable: a creature YOU
        // control made bigger for the turn. Asked in Classify, only when it is
        // the whole card.
        private static readonly Regex BaseForOneOfYours = Rx(
            @"target creature you control becomes [^.\n]{0,60}with base power and toughness \d+/\d+");

        // Scale Up's form again, spelled "it has": Double Jump's "Put a flying
        // counter on target creature you control. Until end of turn, it has base
        // power and toughness 5/5." (Buff and Removal by hand, 2026-12-12). Not a
        // broad rule on "base power and toughness 5/5": the family is 4 tagged /
        // 5 untagged (Allosaurus Shepherd, Brokers Initiate, Risen Riptide, Timber
        // Paladin, Tenth District Hero are self-animations or the Elves, none of them "target creature you
        // control … until end of turn"). Double Jump is a FUSED card, whose other
        // half is a bite (Flying Kick, Removal), so the whole-card question of
        // BaseForOneOfYours is asked of the half and not of the card: see
        // FusedCard. Counted: this form is written by 1 reviewed card, tagged.
        private static readonly Regex BaseItHasForOneOfYours = Rx(
            @"target creature you control[^.\n]{0,60}\. until end of turn, it has base power and toughness \d+/\d+");

        private static readonly Regex FusedCard = Rx(@"^fuse\b", RegexOptions.Multiline);

        // …and the same for ANY target creature when the new base is BIG: a base
        // POWER of three or more is a pump for whoever it lands on, ruled
        // 2026-11-05 ("Buff se forza >= 3") on Serpentine Ambush (tagged), with
        // Suit Up (untagged 2026-10-23, its cantrip no other effect) reached.
        // A shrink stays out (Metamorphic Blast's 0/1, Eccentric Apprentice's
        // 1/1): a power under three is the creature taken down, not raised.
        // The base may be HAD rather than become, read 2026-11-12 under the same
        // ruling: Square Up's instant "Target creature has base power and
        // toughness 4/4 until end of turn" (Buff by hand), which reaches
        // Dreadful as the Storm's 5/5 and Zhalfirin Shapecraft's 4/3 (untagged
        // 2026-10-08/09, before the ruling, and handed back).
        private static readonly Regex BigBaseForAnyCreature = Rx(
            @"target creature(?: or vehicle)? becomes [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+"
            + @"|\btarget creature has base power and toughness (?:[3-9]|\d{2,})/\d+");

        // …but not when a CREATURE hands it every turn, ruled 2026-12-13 (Bases,
        // Buff.md): Omnibian's "{T}: Target creature becomes a Frog with base
        // power and toughness 3/3 until end of turn" is an extra of the body,
        // like its small repeated pump. Read as an activation cost in front of
        // the base on a creature card. Counted: 0 reviewed cards say it, and
        // Omnibian (unreviewed) is the only card in the store that does; the
        // other reviewed big bases (11 tagged) are all spells or one-shot
        // triggers.
        private static readonly Regex BaseHandedByActivation = Rx(
            @"^[^\n""]{0,60}:\s*(?:until end of turn, )?(?:up to one )?target creature(?: or vehicle)? (?:becomes|has) [^.\n]{0,60}?base power and toughness");

        // The big base said in one MODE, asked in BigBaseInAMode.
        private static readonly Regex BigBaseSaidInAMode = Rx(
            @"^\s*•[^\n]*\btarget creature(?: you control)? (?:has|becomes [^.\n]{0,60}with) base power and toughness (?:[3-9]|\d{2,})/\d+",
            RegexOptions.Multiline);

        // A creature that fills itself with +1/+1 counters again and again and
        // moves them onto other creatures hands out counters every turn, ruled
        // Buff 2026-12-20: Forgotten Ancient's counter at every spell, moved at
        // upkeep, and Tester of the Tangential's increment, moved at combat. A
        // fixed stock moved away stays out (Steel Dromedary's two counters,
        // Scrounging Bandar's). Asked late in Classify, because the pump
        // reading blanks the refill as a pump on itself.
        private static readonly Regex MovesCountersItRefills = Rx(
            @"(?:^increment\b|whenever [^\n]*put an? \+1/\+1 counter on this creature)[\s\S]*"
            + @"\bmove (?:any number of|x) \+1/\+1 counters from this creature onto (?:other|another target) creatures?",
            RegexOptions.Multiline);

        // The counters a card puts on what it has just ANIMATED are that body's
        // size, not a pump, read 2026-11-12: Rise and Shine's "becomes a 0/0
        // artifact creature. Put four +1/+1 counters on each artifact that
        // became a creature this way" is Tokens alone by hand, as are the three
        // other reviewed cards that animate a 0/0 and fill it with counters
        // (Animating Faerie, Emergent Sequence, Workshop Elders; 0 of 4 Buff).
        private static readonly Regex CountersOnWhatItAnimated = Rx(
            @"becomes? an? 0/0 [\w ]{0,30}creature[^\n]{0,80}?\bput \w+ \+1/\+1 counters? on (?:each [\w ]{0,30}that became a creature this way|it|that \w+)");

        private static readonly Regex PumpInsideQuotes = Rx("\"[^\"\\n]{0,120}gets? \\+[\\dXx]");

        // A pump in quotes HANDED TO the creature you equip or enchant, or to
        // your team, is the card's own pump with one step in between: the
        // creature carries it and pumps itself (2026-10-14, four reviewed cards
        // to one — Idolized, Well Rested, Conformer Shuriken and Astrologian's
        // Planisphere tagged, Red Mage's Rapier handed back to agree; Tale of
        // Katara and Toph is the team form). A token's quoted pump stays the
        // token's: no token is equipped or enchanted as it is made.
        // An enchanted LAND's "{T}: Target creature gets +2/+2 until end of
        // turn" is Buff as well, ruled 2026-10-16 ("Buff a entrambe") on Mystic
        // Might and Forbidden Lore. That OVERTURNS the 2026-09-21 reading, which
        // took Forbidden Lore as the quoted-target case and kept it untagged:
        // the land is yours and pumps every turn, like the Aura's own pump.
        // Read 2026-11-05, the same ruling for two more hands the team's pump
        // comes through: a BACKGROUND's "Commander creatures you own have
        // \"This creature gets +X/+0…\"" (Criminal Past, tagged by hand
        // 2026-11-03 beside Hardy Outlander and Master Chef, which were
        // already read through their own pumps) and an EMBLEM that pumps the
        // team (Ellywick Tumblestrum's −7, tagged 2026-11-05): the emblem is
        // the permanent anthem, the player carrying it what the equipped
        // creature is above. A tribe's emblem is no part of it (Kaito's
        // Ninjas, Invasion of New Phyrexia's Knights): "creatures you
        // control" is what the emblem has to say.
        private static readonly Regex GrantsAQuotedPump = Rx(
            // A keyword may stand between the verb and the quote (Eternal
            // Thirst's "has lifelink and", read 2026-12-23).
            @"(?:(?:enchanted|equipped) creature|creatures you control) (?:[^.""\n]{0,60}\band )?(?:has|have|gains?) (?:[^.""\n]{0,60}\band )?"
            + @"""[^""\n]*(?:gets? \+[\dXx]|\+1/\+1 counters? on (?:this creature|it)\b)"
            + @"|enchanted land (?:has|gains?) ""[^""\n]*\btarget creature gets? \+[\dXx]"
            // A Background hands the commander ONE pump that counts: the static
            // "This creature gets +X/+0" (Criminal Past). Its other quoted hands
            // stay the commander's own business: a counter on itself (Agent of
            // the Shadow Thieves, Clan Crafter) and a pump that begins with a
            // trigger (Tavern Brawler's upkeep, Haunted One's tap) are no anthem.
            + @"|commander creatures you own (?:has|have|gains?) (?:[^.""\n]{0,60}\band )?""this creature gets? \+[\dXx]"
            + @"|emblem with ""creatures you control [^.""\n]{0,80}?\bgets? \+[\dXx]");

        // An AURA that pumps the creature it just stole or reanimated is paying
        // for that creature, not buffing one of yours: Dance of the Dead gives
        // +1/+1 and takes the untap step away, Binding Grasp gives +0/+1 and
        // takes the creature. The pump is the contour of the effect.
        // A new BASE on the creature it took is the same contour, and usually a
        // shrink: Coerced to Kill steals and makes it a 1/1 deathtouch Assassin.
        private static readonly Regex PumpsWhatItTook = Rx(
            @"enchanted creature gets \+[\dXx]+/\+[\dXx]+|enchanted creature has base power and toughness");

        private static readonly Regex TookThatCreature = Rx(
            @"you control enchanted creature|put enchanted creature card onto the battlefield"
            + @"|enchant creature card in a graveyard|gain control of enchanted creature");

        // And a pump bundled with an ANSWER or a SHIELD is a rider on that, not
        // a Buff of its own. Ruled 2026-09-21, the same reading the damage rider
        // on a removal spell got the day before: Gurmag Rakshasa shrinks one of
        // theirs and pumps one of yours, Magic Damper and Octopus Form pump and
        // grant hexproof, Rhino's Rampage pumps and fights. Asked of the LINE,
        // so a card that pumps on one ability and kills on another keeps both.
        private static readonly Regex AnswerOrShieldOnTheSameLine = Rx(
            // "OTHERWISE, IT GETS -1/-2" is the same creature under a condition,
            // not a second victim: Phyrexian Boon and Tahngarth's Rage pump or
            // shrink the one thing they enchant and are hand-tagged both Removal
            // and Buff, so the shrink must not blank the pump beside it.
            @"(?<!otherwise, it )gets? -[\dXx]+/-[\dXx]|\bfights?\b|prevent all (?:combat )?damage");

        private static readonly Regex CounterOnSomebodyElse = Rx(
            // Widened 2026-09-21 under the human's ruling on counters — "i put
            // se il target non è se stesso sì". Four wordings were unreadable:
            // the count can be spelled out between the counter and its
            // destination ("put a number of +1/+1 counters EQUAL TO JENOVA'S
            // POWER on up to one other target creature"), the counter need not
            // be a +1/+1 (Living Armor puts +0/+1), the destination can be the
            // enchanted or the just-named creature (Sadistic Glee, Sphere Grid),
            // and a card can hand the counter over at ENTRY rather than put it
            // (Thunderous Velocipede, Tromell). The last is restricted to OTHER
            // creatures, because "this creature enters with an additional +1/+1
            // counter" is the self-pump this tag has always refused.
            // The keyword counters beside it can be joined by "and" alone (Guide
            // of Souls' "two +1/+1 counters and a flying counter on target",
            // 2026-10-16).
            // Not the counters a TRIGGER waits for: Omarthis's "whenever you put
            // one or more +1/+1 counters on another colorless creature" pays
            // Omarthis, and the human took Buff off it on 2026-10-29 (read
            // 10-30; 0 of 4 reviewed with Earth Kingdom General, Stocking the
            // Pantry and Terrasymbiosis).
            @"(?<!\bwhenever you put (?:one or more|a|an) )"
            + @"\+[\dX]+/\+[\dX]+ counters?(?:,? (?:and )?an? [\w ]{0,20}counter,?(?: and an? [\w ]{0,20}counter)?)?"
            + @" ?(?:equal to [\w' ]{0,30} )?on "
            + @"(?:target|another|each|up to|one or more|enchanted)"
            // "That creature" when it is the one just CAST (Communal Brewing,
            // Yuna) — not the one a reanimation spell brought back (Necromantic
            // Summons), which is the contour of the reanimation.
            + @"|(?:(?:each other|other|another) [\w ,'-]{0,40}|\bcast\b[^\n]{0,120}that creature )enters? with "
            + @"(?:an additional|\w+ additional) \+1/\+1 counter"
            // The Aura's counter on the creature it enchants (Ordeal of Erebos).
            + @"|\benchanted creature attacks, put an? \+1/\+1 counter on it\b"
            + @"|distribute [\w ]{0,20}\+1/\+1 counters"
            // "Support X" as readily as "support 2" — Blitzball Stadium says the
            // X form, and once reminder text stopped vouching for a pump
            // (2026-09-21) the keyword itself is all that is left to read.
            + @"|\bsupport [\dxX]"
            // SCAVENGE handed to a whole graveyard (Young Deathclaws) is a
            // counter engine the human tagged Buff on 2026-09-25; only the
            // GRANT is here, because a creature's own scavenge is one use.
            + @"|\b(?:has|have) scavenge\b"
            // "On A creature you control" is the same counter without a target
            // (Season of Gathering), written as an effect and not a trigger.
            + @"|\bput (?:a|an|one|two|three) \+1/\+1 counters? on a creature you control"
            // An ACTIVATION that names its target and then puts the counter
            // "on it", read 2026-11-12 on Tyrite Sanctum ("{2}, {T}: Target
            // legendary creature becomes a God in addition to its other types.
            // Put a +1/+1 counter on it", Buff by hand, the one reviewed card
            // written so): the repeated counter of 2026-09-25.
            + @"|(?m:^)[^\n:]{1,40}: target [\w ]{0,30}creature[^.\n]{0,60}\. put an? \+1/\+1 counter on it\b"
            // Seven more wordings read 2026-10-14, every one a counter the
            // human had tagged: a count spelled as a NUMBER OF (Arwen, Weaver of
            // Hope), a player CHOSEN to put them (Gluntch), the creature that
            // just entered called "it" (Tribute to the World Tree), each of two
            // targets called "it" (Jared Carthalion), BOLSTER (Sandsteppe War
            // Riders), RIOT handed to the team (Uncivil Unrest) and MENTOR,
            // whose counter is only ever written in its reminder (Iroh, Dragon
            // of the West; Ordruun Mentor). Mentor is the repeated small counter
            // ruled Buff the same day; Danny Pink and Tributary Instructor were
            // handed back with it.
            + @"|\ba number of additional \+1/\+1 counters"
            + @"|choose a player\. they put (?:a|an|one|two|three) \+1/\+1 counters? on a creature they control"
            // Widened 2026-10-16 from "enters" to any trigger of the creature
            // and to "that creature" (Sphere Grid and Experimental Lab count the
            // creature that connected, both tagged by hand), and joined by the
            // creature named in the sentence before (The Aetherspark's "target
            // creature you control. Put a +1/+1 counter on that creature").
            // "You control" may be missing: Anointer of Valor pays {3} for a
            // counter on ANY attacking creature (tagged 2026-10-20). A token is
            // still a tribe (Securitron Squadron, untagged). "Either of those
            // creatures" is the pair the trigger before named (Love on the
            // Battlefield's two attackers, read 2026-12-20).
            + @"|whenever (?:(?:a|another) (?:nontoken )?creature(?! token)(?: you control)?|either of those creatures) [^\n]{0,80}put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            // The creature CHOSEN in the sentence before, mill or keyword
            // counters in between (Dig Deep, Elspeth Resplendent's +1, both
            // tagged 2026-10-16/23).
            + @"|\bchoose (?:up to one )?target creature(?: you control)?\. [^\n]{0,60}?\+1/\+1 counters?[^.\n]{0,100} on (?:it|that creature)\b"
            // The EQUIPPED creature, like the enchanted one, and "it" after its
            // own trigger (Lost Jitte's mode, Greatsword of Tyr's attack).
            + @"|\+1/\+1 counters? on equipped creature\b"
            + @"|\bequipped creature [^.\n]{0,40}, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            // Not the creature an opponent has just been handed (Jon Irenicus).
            + @"|(?<!control of (?:up to one )?)target creature you control\. put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            + @"|for each of them, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            + @"|\bbolster (?:\d|x)\b"
            + @"|\b(?:have|has) riot\b"
            + @"|(?:^|\n|, )mentor\b"
            // MOVING a counter off an artifact or an enchantment onto a creature
            // is the counter arriving, ruled Buff 2026-10-14 (Explorer's Cache,
            // Agent's Toolkit; Costume Closet and Afiya Grove handed back). Only
            // off THIS card: Tidus moves one between two of your creatures,
            // which adds nothing to the board.
            + @"|\bmove (?:a|an|one) (?:\+1/\+1 )?counters? from this (?:artifact|enchantment) onto"
            // REINFORCE, whose counters are only ever written in its reminder
            // like mentor's (Fowl Strike, tagged 2026-09-23).
            + @"|\breinforce (?:[2-9]|x)\b"
            // Its own counters COPIED onto the creature that enters (Denry Klin,
            // tagged 2026-10-27, read 10-30; the only card that says it).
            + @"|\bput the same number of each kind of counter on (?:that creature|it)\b");

        // DOUBLE STRIKE handed to another creature in three wordings the
        // subject gate cannot read, all tagged by hand (2026-10-16): the
        // creature named in the sentence before and then called "it" (Kayla's
        // Command), a mode of the equipped creature's attack trigger (The Spear
        // of Leonidas's "• Bull Rush — It gains double strike"), and the team's
        // list of keywords (Bleeding Effect's "The same is true for first
        // strike, double strike, …").
        private static readonly Regex DoubleStrikeForAnother = Rx(
            @"(?:target|a|another) creature you control\. (?:it|that creature) gains [\w ,]{0,30}double strike"
            + @"|(?:equipped|enchanted) creature attacks\b[^\n]*(?:\n•[^\n]*){0,4}?(?:\n• (?:[^—\n]{1,30}— )?|, )it gains [\w ,]{0,30}double strike"
            + @"|creatures you control gain [^.\n]{0,80}\. the same is true for [\w ,]{0,80}double strike");

        // A +N/-M is Buff only on YOUR creatures, ruled 2026-10-16 ("Solo sulle
        // tue creature"): Ashnod's Battle Gear's "target creature you control
        // gets +2/-2" is tagged, an Aura's +N/-M is not (Grave Servitude, which
        // can kill an X/1 of theirs, is Removal). Tourach's Gate's attackers
        // already were. An EQUIPMENT goes only on your creatures, so its +N/-M
        // is Buff, ruled 2026-11-13 (Barbed Batterfist's +1/-1, named).
        private static readonly Regex PlusMinusOnYours = Rx(@"\b(?:creatures? you control|equipped creature) gets? \+[1-9]\d*/-[1-9]\d*");

        // Same question Buff always asks, in the one place this wording can point
        // the wrong way: a counter on THEIR creatures helps them, not you.
        // Read 2026-12-12: the creature the
        // DEFENDING PLAYER chooses is theirs, not yours (Erithizon's "put a +1/+1
        // counter on target creature of defending player's choice", untagged by
        // hand after a Buff proposal, 0 of 1; the only card written so).
        private static readonly Regex CounterForAnOpponent = Rx(
            @"\+1/\+1 counters? on [\w ]{0,30}(?:each |an |target )?opponent"
            + @"|\+1/\+1 counters? on target creature of defending player's choice");

        // The Aura that pumps its creature either way, read 2026-12-12:
        // Pemmin's Aura's "{1}: Enchanted creature gets +1/-1 or -1/+1 until end of
        // turn" (Buff and Removal by hand, the one card written so). The Aura's
        // +N/-M alone stays out (Grave Servitude, Removal alone, 2026-10-16): it
        // can only kill; this one's controller picks the direction every time,
        // like the Equipment's +1/-1 of 2026-11-13. Endling's own "{1}: This
        // creature gets +1/-1 or -1/+1" is a self-pump, untagged, and is not read
        // here (the subject is the enchanted creature).
        private static readonly Regex PlusMinusEitherWayOnTheEnchanted = Rx(
            @"enchanted creature gets \+[1-9]\d*/-[1-9]\d* or -[1-9]\d*/\+[1-9]\d*");

        // A counter that MAKES another creature a big base, read 2026-12-12:
        // Sauron, Dino Devotee's "Put a saurian counter on another target
        // creature. It's a green Dinosaur with base power and toughness 5/5 for as
        // long as it has a saurian counter on it" (Buff by hand, the one card
        // written so, on enters and attacks). A base of three or more is the
        // 2026-11-05 ruling's, here written as the counter's.
        private static readonly Regex CounterMakesABigBase = Rx(
            @"put an? [\w-]+ counter on (?:another )?target creature\. it's an? [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+");

        private static readonly Regex TribalPump = new(
            ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? (?:you control )?(?:get|have)\b"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? (?:you control )?(?:get|have)\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+ creature gets"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? get \+"
            // More ways a card names a tribe, found 2026-09-21 when the human
            // ruled that a lord is never this tag: several types can be listed
            // (The Swarmweaver's "Insects and Spiders", Spider-Ham's eighteen),
            // or the "tribe" can be one card NAME (Rohgahh's Kobolds of Kher
            // Keep, Gary Clone's other Gary Clones). A type CHOSEN as the card
            // enters (Patchwork Banner) was one of them until 2026-10-30, when
            // the human ruled a chosen type no tribe in any tag ("Se scegli tu
            // il tipo quando gioco la carta è diverso da un tribale fisso"): its
            // anthem is Buff like any other, as Lifecraft Engine and Shared
            // Triumph already were.
            // NB every letter of these is case-SENSITIVE like the rest of this
            // pattern, so the leading noun needs both spellings: the phrase is
            // capitalised when it opens a line and lower-case mid-sentence.
            + @"|[Cc]reatures? you control named [\w' ,-]{1,40} gets? \+"
            + @"|each creature you control named [\w' ,-]{1,40} gets? \+"
            // …and the tribe as a clause after the noun (Skeleton Crew's "each
            // other creature you control that's a Skeleton or Pirate gets
            // +1/+1"), which the human took off Buff on 2026-10-06.
            + @"|[Cc]reatures? you control that's an? " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)* gets? \+"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe
            + @"[A-Z][\w']+s?(?:, [A-Z][\w']+s?){0,20},? and [A-Z][\w']+s?(?: creatures?)? you control (?:get|have)\b"
            // Three more read 2026-10-14: the list with "creatures" after it
            // (Silver-Fur Master's "Ninja and Rogue creatures"), "each Rat you
            // control gets" mid-sentence (Ogre Chitterlord), and the counter on
            // a tribe written without "you control" or with "or" (Treebeard's
            // "target Halfling or Treefolk", The War Games' "each Warrior
            // creature").
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ you control gets\b"
            // …and the counter a tribe's SPELL enters with (Torgal's first
            // Human each turn, Jade Orb's Dragons).
            + @"|cast (?:a|an|your first) " + NotATribe + @"[A-Z][\w']+ creature spell[^.\n]{0,60}enters with\b"
            // …and the counter only a creature OF the tribe gets (Aunt May's
            // "if it's a Spider, put a +1/+1 counter on it"), and the bigger
            // count only the tribe gets INSTEAD (Wakandan Royal Guard's "If that
            // creature is another Hero, put two +1/+1 counters on it instead",
            // read 2026-11-13: its one counter on entry is what is judged).
            + @"|[Ii]f (?:it's|(?:that creature|it) is) (?:an?|another) " + NotATribe + @"[A-Z][\w']+, put [\w ]{0,20}\+1/\+1 counters? on it\b(?: instead)?"
            // …and the pump only (Goatnap's "if that creature is a Goat, it also
            // gets +3/+0"), read 2026-10-27.
            + @"|[Ii]f (?:that creature|it) is an? " + NotATribe + @"[A-Z][\w']+, it (?:also )?gets \+"
            // The same lord in the two other vocabularies, ruled not Buff when
            // the human re-reviewed 2024 on 2026-09-25: COUNTERS on a tribe
            // (Camellia's "a +1/+1 counter on each other Squirrel you control",
            // Kastral's Birds, Sophia's Dogs, Good King Mog's "two … on each
            // other Moogle"), a counter the tribe ENTERS with (Slinza's Beasts,
            // Dragonstorm Globe's Dragons), and a TARGET that must belong to
            // the tribe (Inside Source's "target Detective you control gets",
            // Rockface Village's "target Lizard, Mouse, Otter, or Raccoon").
            // A hyphen may stand in the type (Autonomous Assembler's "target
            // Assembly-Worker you control"), and two more shapes were read
            // 2026-10-27: the tribe as a clause after "each creature you
            // control" (Kibo's "that's an Ape or a Monkey") and the counters
            // distributed among a plural tribe (Numa's "target Elves").
            // A count may follow the tribe (Go-Shintai of Boundless Vigor's
            // "target Shrine for each Shrine you control", untagged 2026-10-29,
            // read 10-30; a counter on "target" and a capitalised type is 0 of
            // 11 reviewed Buff).
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?" + NotATribe
            + @"[A-Z][\w'-]+s?(?: or [A-Z][\w'-]+s?)?(?: creatures?)?(?: you control\b|(?=[.,])|(?= for each\b))"
            + @"|\+1/\+1 counters? on each (?:other )?creature you control that's an? " + NotATribe
            + @"[A-Z][\w']+(?:,? or (?:an? )?[A-Z][\w']+)*"
            + @"|\+1/\+1 counters among (?:any number of |up to \w+ )?target " + NotATribe + @"[A-Z][\w']+\b"
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ (?:creature )?you control enters? with\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+(?:, [A-Z][\w']+)*,?(?: or [A-Z][\w']+)? you control gets\b"
            // And TOKENS are a tribe by another name, ruled the same day: a
            // pump only tokens get is a payoff for the go-wide deck, already
            // named by Tokens (Hildibrand's "creature tokens you control get
            // +1/+1", Sandstorm Salvager's counter "on each creature token you
            // control").
            + @"|[Cc]reature tokens you control (?:get|have)\b"
            + @"|\+1/\+1 counters? on each (?:creature )?token you control\b"
            // DOUBLING a tribe's power is a pump restricted to one creature
            // type like any other (2026-09-15, Buff.md): Thrakkus the
            // Butcher's "double the power of each Dragon you control" is
            // untagged by hand (2026-11-03), where Double Trouble's "each
            // creature you control" stays Buff. Read 2026-11-05; the type is
            // printed on Thrakkus, so the 2026-10-30 chosen-type exception
            // does not apply.
            + @"|\bdouble the power of each " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)? you control\b"
            // COLORLESS is the one colour that IS a tribe — the Eldrazi deck's
            // word for itself. Ruled 2026-09-25 on Kozilek, the Broken Reality
            // ("other colorless creatures you control get +3/+2"), which took
            // It That Heralds the End's older Buff with it. Crusade and Bad
            // Moon's colours still are not.
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?(?:other )?[Cc]olorless creatures? (?:you control )?(?:gets?|have|has|enters? with)\b"
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?colorless creatures?\b"
            + @"|[Tt]arget colorless creature (?:you control )?gets\b",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // ---- Buff: how big, how often, and whether it is the point ----------
        //
        // Ruled 2026-09-25, from the human's own rule of the day before: "Buff
        // only if repeated, or static/permanent (not tribal), or at instant
        // speed, or over an area, or +5/+5 or more; a single one has to be
        // bigger than +1/+1 or have more than one target." The last clause
        // meant ONE-SHOT, not one target — the human's re-review of Buff that
        // day kept Expanding Ooze and Sample Collector (one counter, one target,
        // every attack) and Fae Flight (+1/+0, permanent). Three rulings then
        // settled what "small" covers, all of them asking what the card is FOR:
        //
        //   B1  a one-shot at sorcery speed, +1/+1 or one counter, is not Buff
        //       when the card does anything else. "La carta non ha quello
        //       scopo" — most are creatures entering. A spell that is only the
        //       pump keeps it (Honor; see the end of PumpCounts).
        //   B2  at instant speed it is Buff only when the pump IS the card:
        //       Gift of the Viper and Guided Strike, but not Magic Damper or
        //       Lightfoot Technique, which are Protection with a rider. Read as
        //       "the card carries no other effect tag".
        //   B3  a small REPEATED pump on a CREATURE is not Buff either — "an
        //       extra of a creature you judge as a whole". On a noncreature the
        //       pump is the card (Firebreathing, Innkeeper's Talent) and stays.
        //
        // And a BITE is Removal alone at any size: the pump in Felling Blow and
        // Bite Down on Crime is how the removal is aimed, not a Buff of its own.
        //
        // 105 hand tags moved with the ruling (64 B3, 27 B1, 8 B2, 5 bites, and
        // one self-pump found on the way).
        // Asked per ability, with modal bullets read on their own when they
        // carry their own trigger (Hollowmurk Siege's "Abzan — Whenever you
        // attack"). Only the pumps THIS reading recognises are judged: a double
        // strike grant or a base P/T is left standing, and the strip-and-re-ask
        // at the end lets it keep the tag.
        private static readonly Regex PumpNumbers = Rx(
            @"\bgets? \+(?<a>\d+|x)/\+(?<b>\d+|x)|\bgets? \+(?<a>\d+|x)/[-+]0\b|\bgets? [-+]0/\+(?<b>\d+|x)");

        // "Until end of turn" can stand between the pump and its count: Hunger
        // of the Nim's "gets +1/+0 until end of turn for each artifact you
        // control" read as a lone +1/+0 until 2026-09-25. No reviewed card moved
        // with it; five unreviewed proposals did.
        private static readonly Regex PumpForEach = Rx(@"\bgets? \+\d+/\+(?:\d+|0)(?: until end of turn)? for each");

        // BOLSTER is the same counters with the target chosen for you
        // (Sandsteppe War Riders, 2026-10-14).
        private static readonly Regex PumpCounters = Rx(
            @"\b(?:put|puts|distribute|with)(?: an additional| additional)? "
            + @"(?<n>a|an|one|two|three|four|five|six|seven|x|that many|\d+)(?: additional)? \+1/\+1 counters?"
            + @"|\bbolster (?<n>\d+|x)\b");

        // A ROLE is an Aura that pumps, made already attached: Monster, Royal,
        // Sorcerer, Virtuous, Wicked and Young Hero all give +1/+1 or better.
        // The CURSED Role sets a 1/1 base and is Pacify's. Read like a small
        // permanent pump on whatever it is attached to (2026-10-14): Become
        // Brutes, Gylwain, Ellivere and Spellbook Vendor tagged, the one-shots
        // on a creature entering (Charmed Clothier, Redtooth Genealogist) not.
        private static readonly Regex GivesARole = Rx(
            @"create (?:a|an) (?:monster|royal|sorcerer|virtuous|wicked|young hero) role tokens? attached to");

        // "Enters with" is bare on purpose: the card's own counters are written
        // "Ghave enters with five +1/+1 counters on it" as often as "this
        // creature enters with", and the area form ("each other creature …
        // enters with") never reaches here as a single-target pump. The one
        // subject it must refuse is the creature just CAST: Communal Brewing's
        // "whenever you cast a creature spell, THAT CREATURE enters with X
        // additional +1/+1 counters" is the whole card, and was blanked as a
        // self-pump until 2026-09-25.
        private static readonly Regex PumpOnItself = Rx(
            @"\bthis (?:creature|permanent|vehicle|spacecraft) gets\b|\+1/\+1 counters? on this\b|(?<!\bthat creature )\benters with");

        // "It gets" is the card only when the CLAUSE in front of it is about the
        // card: Slimy Piper's "whenever THIS CREATURE attacks, it gets +1/+1",
        // Leonin Den-Guard's "as long as this creature is equipped, it gets",
        // valiant's "whenever this creature becomes the target …, put a +1/+1
        // counter on it", and exert's "when you do, it gets". The same pronoun
        // is somebody else in "whenever ENCHANTED CREATURE becomes blocked, it
        // gets +4/+0" (Bestial Fury), "whenever A CREATURE you control attacks
        // alone" (Team Avatar) and "target creature gets +3/+3 … It gets an
        // additional +2/+2" (Growth Cycle). Read by clause because two looser
        // tries each broke a different set: the bare pronoun took the tag off
        // seven reviewed cards, and "the card is mentioned and nobody else is"
        // gave it to every equipped-only self-pump in the store.
        // Also "… you may pay {E}. IF YOU DO, it gets +2/+2" (Riparian Tiger)
        // and a cost paid out of the card itself: "Remove two +1/+1 counters
        // FROM THIS CREATURE: It gets +4/+4" (Sawtooth Thresher). The same cost
        // written with the card's NAME is asked in EveryPumpIsBesideThePoint.
        private static readonly Regex PronounIsTheCard = Rx(
            @"(?:whenever|when|as long as|if) this (?:creature|permanent|vehicle|spacecraft)(?! or )[^.,]{0,120},\s*"
            + @"(?:you may [^.]{0,60}\.\s*if you do,\s*)?(?:it gets|put [^.]{0,40}counters? on it\b)"
            + @"|exert this (?:creature|vehicle)[^.]{0,60}\.\s*when you do, it gets"
            + @"|from this (?:creature|permanent|vehicle|spacecraft)[^:\n]{0,20}:\s*it gets");

        // The area has to be what GETS the pump. A bare "creatures you control"
        // was in here and read Hundred-Battle Veteran's condition ("three kinds
        // of counters among creatures you control") as the beneficiary of the
        // +2/+4 it gives itself.
        private static readonly Regex PumpOverAnArea = Rx(
            @"\b(?:[\w-]+ )?creatures(?: [\w' ,-]{0,40})? get\b|\beach (?:other )?[\w -]{0,25}creature\b|\bon each\b"
            + @"|\ball creatures\b");

        private static readonly Regex PumpOnSeveral = Rx(
            @"\b(?:two|three|one or two|up to two|up to three|up to x|any number of|x|each of up to \w+) (?:other )?target|\ba third target"
            + @"|\beach of up to\b|\bdistribute\b");

        private static readonly Regex PumpIsPermanent = Rx(@"\b(?:enchanted|equipped) (?:creature|permanent)s? (?:gets?|has)\b");

        // Whole words: "Otherwise" is not "other" (Lily Bowen's upkeep doubles
        // its own counters, 2026-10-16).
        private static readonly Regex PumpNamesSomebody = Rx(@"\b(?:target|another|other)\b");

        // The pump that aims a removal spell: "it deals damage equal to its power
        // to target creature", "then it fights".
        private static readonly Regex Bite = Rx(@"deals? damage equal to (?:its|their|that creature's) power|\bfights?\b");

        // The NAME of a mode is no fight: You're Ambushed on the Road's
        // "• Stand and Fight — Target creature gets +1/+3 until end of turn"
        // read as a bite and lost its pump (Buff and Protection by hand,
        // 2026-11-05; the two other cards with the word in a mode label are
        // unmoved: Summon: Magus Sisters, whose "Fight!" bullet IS a fight and
        // whose Buff comes from another, and School Daze, which has no pump).
        // Blanked for Bite and for AnswerOrShieldOnTheSameLine, which share
        // the word.
        private static readonly Regex ModeLabel = Rx(@"^\s*•[^—\n]{1,40} — ");

        // Counters that ARE a body rather than a pump on one, ruled Tokens and
        // not Buff on 2026-09-25: Case of the Filched Falcon puts four on a
        // noncreature artifact that "becomes a 0/0 Bird creature", and
        // Valgavoth's Onslaught puts X on the bodies it has just manifested.
        // "Those creatures" has to be bodies the same sentence MADE: the bare
        // phrase also ends Biogenic Upgrade and Omnivorous Flytrap ("distribute
        // … then double the counters on those creatures") and Smile at Death,
        // which returns two creatures and pumps them — all three Buff.
        private static readonly Regex CountersMakeTheBody = Rx(
            @"(?:manifest dread|\bcloak|\bcreate)[^.\n]{0,80}counters? on (?:each of )?(?:those|these) (?:creatures|tokens)\b"
            + @"|counters? on target noncreature [\w ]{0,20}\. it becomes an? 0/0\b"
            // …and on a LAND that the next sentence turns into the body
            // (Rootwise Survivor, 2026-09-25).
            + @"|counters? on (?:up to one )?target land you control\. (?:it|that land) becomes an? 0/0\b");

        private static readonly Regex ModeChosenAgain = Rx(@"choose the same mode more than once");

        private static readonly Regex TemporaryAtSorcerySpeed = Rx(@"until end of turn[^\n]{0,40}activate only as a sorcery");

        private static readonly Regex WarpKeyword = Rx(@"^warp \{", RegexOptions.Multiline);

        // "A creature WITH a +1/+1 counter on it" names who triggers, not a
        // counter being put: Rayblade Trooper's death trigger and Urdnan's
        // first strike are not a second pump.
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
            // The return may come from EXILE too, as SavesFromDeathOrDamage
            // reads it (Ashnod's Intervention, Protection alone, 2026-10-27).
            @"\bgets? \+[\dx]+/[-+][\dx]+ and gains? (?:indestructible|hexproof|shroud|protection from"
            + @"|""when this creature dies(?: or is put into exile from the battlefield)?, return)");

        private static readonly Regex PumpWithLifelink = Rx(@"\bgets? \+[\dx]+/[-+][\dx]+ and gains? lifelink\b");

        // The keyword counters may be a list without "and" in front of the
        // first (Scavenged Brawler's four +1/+1, flying, vigilance, trample
        // and lifelink, untagged; 2026-10-27).
        private static readonly Regex CounterWithAKeywordCounter = Rx(@"\+1/\+1 counters?,? (?:and )?an? [\w ]{1,20}counter\b");

        private enum PumpTiming { Once, Instant, Repeat, Static }

        private static PumpTiming TimingOfPump(Card card, string head, string? bullet)
        {
            foreach (string raw in bullet != null ? [bullet, head] : new[] { head })
            {
                string line = raw.Trim().TrimStart('•').Trim().ToLowerInvariant();

                // Read BEFORE the ability word is stripped, because "I, II, III —"
                // has the same shape as one: Long List of the Ents counted as a
                // single chapter until 2026-10-14.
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
                    // The card can be sacrificed by NAME as well (Hajar's
                    // "Sacrifice Hajar:", 2026-10-16).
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

        /// <summary>Does this one pump earn Buff under the 2026-09-25 rule? See
        /// the block comment above for B1, B2, B3 and the bite.</summary>
        private static bool PumpCounts(Card card, string head, string piece, string line, PumpTiming timing, CardEffect otherTags)
        {
            bool single = !PumpOverAnArea.IsMatch(piece) && !PumpOnSeveral.IsMatch(piece);
            bool creature = FrontFaceIsACreature(card);

            // A creature's one-shot "for each" is judged by the number it
            // prints, not counted as an engine: Eastfarthing Farmer's +1/+1 per
            // Food lasts the turn it enters (2026-10-14).
            bool entersOnce = creature && timing == PumpTiming.Once && EntersTrigger.IsMatch(head.Trim());

            // The size is the pump everybody gets: what only a tribe gets is
            // judged below, on its own (Wakandan Royal Guard, 2026-11-13).
            int size = SizeOfPump(TribalPump.Replace(piece, " "), countsEach: !entersOnce);

            if (Bite.IsMatch(ModeLabel.Replace(piece, " ")) && timing is PumpTiming.Once or PumpTiming.Instant)
            {
                return false;
            }

            // The tribe is judged on its own: Take to the Streets pumps the
            // whole team and then Citizens a little more, and the team is Buff.
            // A tribe the card makes itself is none (Beorn, PumpsATribeItMakes).
            if ((TribalPump.IsMatch(piece) && !PumpsATribeItMakes(card.OracleText ?? string.Empty)
                    && !PumpNumbers.IsMatch(TribalPump.Replace(piece, " "))
                    && !PumpCounters.IsMatch(TribalPump.Replace(piece, " ")))
                || CountersMakeTheBody.IsMatch(piece))
            {
                return false;
            }

            // A one-shot pump said in the same breath as a SHIELD is the
            // shield's rider when the card is Protection already. Ruled
            // 2026-10-16 ("Solo Protection", Presumed Dead against Fake Your Own
            // Death): Dark Endurance's +2/+0 beside indestructible, Hajar's
            // +1/+0 beside the team's. Read on the line WITH its quotes, because
            // "When this creature dies, return it" is a shield in quotes. A
            // +5/+5 is a pump of its own (Stonewood Invocation), a repeated one
            // an engine (Endurance Bobblehead), and a creature's entry trigger
            // that is not Protection keeps it (Rampaging Spiketail).
            // Only when no other pump is on the line: Flare of Faith's +2/+2
            // stands alone, and the shield is for Humans.
            if (timing is PumpTiming.Once or PumpTiming.Instant && otherTags.HasFlag(CardEffect.Protection)
                && PumpBesideAShield.IsMatch(line) && !PumpNumbers.IsMatch(PumpBesideAShield.Replace(line, " "))
                && size < 5)
            {
                return false;
            }

            // A ONE-SHOT counter that comes with a keyword counter is the
            // keyword handed out, measured 2026-10-16: the three reviewed cards
            // whose only pump it is are untagged (Sagu Pummeler, Kheru
            // Goldkeeper, Champion of Dusan), while Agent of Kotis's renew,
            // the same without the reach counter, was tagged the same day as
            // Sagu Pummeler. Repeated it is an engine (Guide of Souls).
            // A SPELL that is only the counters is B2's own example and keeps
            // the tag (Gift of the Viper, 2026-09-25); the three above and
            // Scavenged Brawler are creatures.
            // Filter does not count as "something else": a scry or a surveil is
            // the rider the human called saturating, and Storm Strike is Guided
            // Strike with a scry 1 on it — the pump is still the card.
            // Nor does the shield a pump grants WITH LIFELINK: Return to Action's
            // "+1/+0 and gains lifelink and \"When this creature dies, return
            // it…\"" is Buff and Protection by hand (2026-10-27, read 10-30), as
            // Scales of Shale's +2/+0, lifelink and indestructible is, while
            // the same shield beside a bare pump is Protection alone (Presumed
            // Dead, Ashnod's Intervention; see PumpBesideAShield).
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

            // A mode the card lets you pick again is a pump at least twice over:
            // Season of Gathering's "{P} — put a +1/+1 counter" can be bought
            // five times. Put back by the human on 2026-09-25.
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

                // B3 narrowed 2026-10-14: a creature that hands ANOTHER creature
                // a counter or a Role every turn is Buff after all — "tutti
                // Buff" for Galadriel, Gift-Giver, the Role makers, Haliya and
                // Haazda Vigilante. What stays out is the small pump that wears
                // off at end of turn. Prowler and Scurry of Squirrels, which
                // grow another when they connect, were the first two of these.
                if (creature)
                {
                    return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " ")) || GivesARole.IsMatch(piece);
                }

                // "+1/+1 a velocità sorcery è irrilevante come effetto": a
                // noncreature engine whose small pump lasts one turn and can
                // only be made at sorcery speed is not Buff when the card does
                // anything else — Starnheim Memento is Ramp (2026-09-25).
                return !TemporaryAtSorcerySpeed.IsMatch(piece) || pumpIsTheCard;
            }

            // COUNTERS a creature hands out as it ENTERS meet the same bar as a
            // temporary pump on entry, ruled 2026-11-13 ("Basta 2 per
            // entrambi"): Apothecary Stomper's two counters against
            // Toucan-Puffin's +2/+0 (10 of 10 tagged). This OVERTURNS the bar
            // of three of 2026-09-25 ("come se fosse un 6/6"), under which a
            // permanent +2/+2 counted for less than a temporary +2/+0.
            bool countersOnEntry = creature && PutsCounters.IsMatch(piece)
                && EntersTrigger.IsMatch(head.Trim());

            // Unearth and encore SUM the entries, ruled 2026-11-05 (see
            // EntriesOf): Simian Simulacrum's two counters are four with its
            // unearth, Kinsbaile Courier's one is three with its encore
            // ("x 3 entrate in 2vs2"). Counters only. Hypothesis measured and
            // not shipped: the entries multiplied for EVERY pump an enters
            // trigger makes, the temporary ones too, moved no card at all
            // (11356 exact either way, the same moves line for line), so it is
            // a rule with nothing to read and is left out.
            // WARP sums them too, ruled 2026-11-13 ("Warp somma le entrate"):
            // the card enters for its warp cost and again when it is cast from
            // exile, as Tokens and CardAdvantage already read it. Drix Fatemaker's
            // one counter is two (tagged 2026-09-10), and so is Rayblade
            // Trooper's (untagged 09-25, named). Asked here and not in
            // EntriesOf, which CardAdvantage reads with its own warp rule
            // (WarpPaysOnTheWayOutTwice).
            if (countersOnEntry)
            {
                size *= EntriesOf(card.OracleText ?? string.Empty) + (WarpKeyword.IsMatch(card.OracleText ?? string.Empty) ? 1 : 0);
            }

            if (size >= 2)
            {
                return true;
            }

            // A creature PREPARED again on every trigger casts its spell face
            // again each time, so a counter there is the repeated one B3 counts
            // for a creature (Galadriel). Read 2026-11-29 (1 of 1):
            // Abigale, Poet Laureate's "Whenever you cast a creature spell,
            // Abigale becomes prepared" with Heroic Stanza's one counter, Buff
            // by hand. Prepared once as it enters, the same counter stays a
            // creature's small rider: Adventurous Eater, Emergency Phytomedic
            // and Vigorbloom Vanguard (3 of 3 untagged, 11-28/29).
            if (creature && PreparedOnEveryTrigger.IsMatch(card.OracleText ?? string.Empty))
            {
                return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " "));
            }

            // B2 at either speed: a SPELL that is only the pump is Buff however
            // small — "se la carta fa solo quello … che diventi Buff anche se fa
            // schifo" (Honor, 2026-09-25).
            return spell && pumpIsTheCard;
        }

        /// <summary>True when every pump this reading recognises fails the rule,
        /// and nothing else on the card still reads as one once they are gone.
        /// </summary>
        private static bool EveryPumpIsBesideThePoint(Card card, CardEffect otherTags)
        {
            string withQuotes = Parenthetical.Replace(card.OracleText ?? string.Empty, " ");
            string own = Quoted.Replace(withQuotes, " ");
            string rest = own;

            // Line for line the same text with its quotes kept: neither pattern
            // crosses a line break, so the two split alike.
            string[] ownLines = own.Split('\n');
            string[] quotedLines = withQuotes.Split('\n');
            bool judged = false;
            bool sawItself = false;

            // Older printings call the card by NAME where newer ones say "this
            // creature": "Rashka gets +1/+2", "counters on Lily Bowen".
            string shortName = (card.Name ?? string.Empty).Split(" //")[0].Split(',')[0].Trim();

            // …and a legendary goes by its FIRST name as often as its full one:
            // Rashka the Slayer says "Rashka gets +1/+2".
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
                    // A counter WITH which a creature is named is a condition,
                    // not a pump: Duskshell Crawler's "Each creature you control
                    // with a +1/+1 counter on it has trample" (untagged 2026-11-11)
                    // read as a pump over an area.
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

                        // A double strike handed out in the same piece is a Buff
                        // of its own, whatever the size of the counter beside it
                        // (Kayla's Command, 2026-10-16).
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

            // A pump on ITSELF was refused long before this rule (2026-09-18);
            // the gate that asks it earlier reads the subject in front of the
            // numbers and misses "it gets", a name, and "counters on this
            // creature". Blanked here with the rest, so a card whose only pumps
            // were on itself is left with nothing that reads as one.
            return (judged || sawItself)
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        /// <summary>True when every pump on the card is written INSIDE QUOTES —
        /// an ability the card hands to a token it creates (Chocobo Racetrack's
        /// Bird, Gysahl Greens') or to somebody else's creature (Armor Sliver's
        /// Slivers). What the card does is make the token or grant the ability;
        /// the pump belongs to whatever received it.
        /// <para>
        /// A quoted ability that pumps a TARGET used to be the exception and keep
        /// the tag. That exception was REMOVED on 2026-09-21, by the same ruling
        /// Burn got the day before: what a token does is the token's, whoever it
        /// points at. Seven reviewed cards hand a Mercenary or an Equipment a
        /// "{T}: Target creature you control gets +1/+0" and not one of them is
        /// tagged Buff — Mabel, At Knifepoint, Rakish Crew, Nezumi Linkbreaker,
        /// Wanted Griffin and two more.
        /// </para>
        /// <para>
        /// "Every pump" means every Buff wording, not only a +N/+N: Blacksmith's
        /// Talent hands its Sword token "+1/+1" in quotes and grants double
        /// strike outside them, and the double strike is the Buff (2026-09-25).
        /// </para></summary>
        private static bool OnlyPumpsInsideQuotes(string text) =>
            PumpInsideQuotes.IsMatch(text) && !PumpNumbers.IsMatch(Quoted.Replace(text, " "))
            && !BuffPatterns.Any(p => p.IsMatch(Quoted.Replace(text, " ")))
            && !GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "));

        /// <summary>True when the card hands somebody else a pump in a wording
        /// the subject gate cannot read: a counter names its beneficiary AFTER
        /// the numbers, a Role has no numbers at all, and a quoted pump handed
        /// to the equipped creature calls it "this creature". Asked wherever the
        /// classifier blanks a shape and checks whether a pump is left.</summary>
        private static bool HandsSomebodyElseAPump(string text) =>
            (CounterOnSomebodyElse.IsMatch(text) && !CounterForAnOpponent.IsMatch(text))
            || GivesARole.IsMatch(Quoted.Replace(text, " "))
            || GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "))
            || DoubleStrikeForAnother.IsMatch(text)
            || PlusMinusOnYours.IsMatch(text)
            || PlusMinusEitherWayOnTheEnchanted.IsMatch(text)
            || CounterMakesABigBase.IsMatch(text);

        /// <summary>True when the card's only pump goes to the creatures that
        /// share ITS NAME — its own copies, which is the card pumping itself.
        /// Ruled 2026-09-29 when the human took Buff off Gruff Triplets ("put
        /// +1/+1 counters equal to its power on each creature you control named
        /// Gruff Triplets", the two tokens it made of itself). Blanked and asked
        /// again, like the tribe, so a card that also pumps somebody else keeps
        /// the tag.</summary>
        private static bool OnlyPumpsItsOwnCopies(Card card, string text)
        {
            Regex itsCopies = new(@"[^.\n]*\beach (?:other )?creatures? you control named "
                + Regex.Escape(ShortName(card)) + @"\b[^.\n]*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            string rest = itsCopies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        /// <summary>True when the card's only pump is an Aura's said together
        /// with "can't attack": the pump is how the Aura pacifies, ruled
        /// 2026-12-20 on Cagemail's "+2/+2 and can't attack" (Pacify alone), as
        /// Stasis Field's base with defender is. "Can't attack you", "can't
        /// attack alone" and "can't block" leave the creature attacking and keep
        /// Buff (Vow of Lightning, Sightless Brawler, Maniacal Rage).</summary>
        private static bool OnlyPumpsWhatItPacifies(string text)
        {
            string rest = AuraPumpThatPacifies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !HandsSomebodyElseAPump(rest);
        }

        /// <summary>A big base in one MODE of a spell is a big pump, Buff beside
        /// the other modes' tags, ruled 2026-12-20: Quandrix Charm's 5/5 beside
        /// its counter and its Disenchant, Perfected Theory's 4/5 beside its 1/1.
        /// A mode of a Protection spell stays the shield's (Secret Identity,
        /// 2026-10-27).</summary>
        private static bool BigBaseInAMode(string text, CardEffect otherTags) =>
            !otherTags.HasFlag(CardEffect.Protection) && BigBaseSaidInAMode.IsMatch(text);

        private static readonly Regex AuraPumpThatPacifies = Rx(
            @"enchanted creature gets \+\d+/\+\d+ and can't attack\.");

        // A creature that changes hands at every upkeep pumps for whoever holds
        // it that turn, often an opponent: Karona, False God's +3/+3 on its
        // attack is no Buff, ruled 2026-12-20 (Steal alone).
        private static readonly Regex ControlPassesEveryUpkeep = Rx(
            @"each player's upkeep, that player [^.\n]*gains control of");

        /// <summary>True when every Buff wording on the card sits inside a pump
        /// restricted to one creature type. Blank the tribal phrases out and ask
        /// again, so a lord that also pumps something unrestricted keeps the tag.
        /// </summary>
        private static bool OnlyPumpsATribe(string text)
        {
            if (!TribalPump.IsMatch(text) || PumpsATribeItMakes(text))
            {
                return false;
            }

            // Asked with PumpNumbers rather than BuffPatterns on purpose: the tribal
            // phrase stops at the verb, so the numbers it was about ("+2/+0 until
            // end of turn") survive the blanking and the bare "+N/+N until end of
            // turn" pattern would see them and vouch for a pump that is not there.
            string rest = TribalPump.Replace(text, " ");
            return !PumpNumbers.IsMatch(rest)
                && !CreaturesYouControlGet.IsMatch(rest)
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        /// <summary>A lord whose tribe the card itself hands to any creature, again
        /// and again, is no tribe: ruled 2026-11-29 ("Buff: la tribù se la fa",
        /// 1 of 1 reviewed) for Beorn the Fierce, whose "Other Bears you control
        /// get +2/+2" pumps whatever creature its combat trigger made "a Bear in
        /// addition to its other types". The grant must repeat (a trigger or an
        /// activated ability, Chainer's reanimated Nightmares follow, unreviewed)
        /// and must not need the tribe first: Captivating Vampire steals by
        /// tapping five Vampires, so its Vampires stay a tribe.</summary>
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

        // Case-SENSITIVE like TribalPump: the type is the capitalised word.
        private static readonly Regex RepeatedGrantOfAType = new(
            @"^(?:(?i:at the beginning of|whenever)|[^\n:]{1,80}:)[^\n]*?\b(?:becomes|is) an? (?<tribe>[A-Z][\w']+) in addition to its other (?:creature )?types",
            RegexOptions.Multiline | RegexOptions.CultureInvariant);
    }
}
