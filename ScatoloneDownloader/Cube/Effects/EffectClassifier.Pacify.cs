using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Pacify"/>: a creature of theirs stays on the board and
    /// stops mattering. The rulings are in docs/ontology/Pacify.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // What locks nobody down is blanked and the text asked again: reminder text (Primal Clay), a Wall, a
        // fog, a trick on your own turn. What stops an attacker for one turn is asked
        // apart, because those vetoes would take it for a trick.
        private static bool IsPacify(Card card, string text) =>
            (LocksSomebodyDown(card, text) || StopsAnAttacker(card, text)) && !OnlyLocksItself(text);

        private static bool LocksSomebodyDown(Card card, string text)
        {
            bool itsOwnWall = SelfCantAttack.IsMatch(text) && !OutwardCantAttack.IsMatch(text)
                && !GrantsAnUntapLock.IsMatch(text);
            bool preventionIsNoLock = PreventionAimedAtYourOwn.IsMatch(text) || TheyCanPayToIgnoreIt.IsMatch(text);

            return (Locks(text) || ExileEndsOnUntap.IsMatch(text))
                && !itsOwnWall
                && LocksWithout(Parenthetical, text)
                && LocksWithout(AFogForTheTurn, text)
                && LocksWithout(TapOnAnEnchantmentEntering, text)
                && (!preventionIsNoLock || LocksWithout(PreventsWhatACreatureDeals, text))
                && !OnlyRestrainsYourOwn(text)
                && !OnlyACombatTrickOrItsOwnPrice(card)
                && !OnlyATapAtSorcerySpeed(card);
        }

        private static bool Locks(string text) => PacifyPatterns.Any(p => p.IsMatch(text));

        private static bool LocksWithout(Regex clause, string text) =>
            !clause.IsMatch(text) || Locks(clause.Replace(text, " "));

        private static bool StopsAnAttacker(Card card, string text) =>
            (IsCastInResponse(card)
                && ((card.MacroType == MacroType.Spell && BigShrinkOnAnInstant.IsMatch(text))
                    || VariableShrinkAtFlashSpeed.IsMatch(text) || SmallBaseForTheTurn.IsMatch(text)))
            || (IsInstantSpeed(card) && BlinkBackTapped.IsMatch(text))
            || FlickersSomebodyAtInstantSpeed(card);

        // From -5 on one target (Shrink) or -4 on all of theirs (Hysterical Blindness); less is a trick.
        private static readonly Regex BigShrinkOnAnInstant = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -(?:[5-9]|[1-9]\d)/-0 until end of turn"
            + @"|creatures (?:you don't control|your opponents control) get -(?:[4-9]|[1-9]\d)/-0 until end of turn");

        // With flash it can be cast on their attack (Threnody Singer).
        private static readonly Regex VariableShrinkAtFlashSpeed = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -X/-0 until end of turn");

        // Turn to Frog.
        private static readonly Regex SmallBaseForTheTurn = Rx(
            @"target creature(?! you control)[^.\n]{0,60}(?:has|becomes an? [^.\n]{0,40}with) base power and toughness [0-2]/[0-2][^.\n]{0,40}until end of turn"
            + @"|until end of turn, (?:up to one )?target creature(?! you control)[^.\n]{0,80}base power and toughness [0-2]/[0-2]");

        // It comes back tapped, to its owner (Disorder in the Court): under your control it is a theft
        // (Vindictive Triumph).
        private static readonly Regex BlinkBackTapped = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another )?target "
            + @"(?![^.\n]{0,40}\byou control\b)[^\n]{0,160}?\breturn (?:it|them|that card|those cards|the exiled cards?) to the battlefield tapped "
            + @"under (?:its|their) owner(?:'s|s') control");

        // Out of the combat until the end step (Parting Gust). Your own is a save (Koya).
        private static readonly Regex FlickerOfAnyCreature = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another |other )?target "
            + @"(?![^.\n]{0,40}\b(?:you control|you own)\b)(?:[\w ,/-]{0,40})?\b(?:creatures?|permanents?)\b(?! cards?\b)[^.\n]{0,60}\."
            + @"(?: if [^,\n]{0,40},)? "
            + @"(?:at the beginning of the next end step, return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control"
            + @"|return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control[^.\n]{0,40} at the beginning of the next end step)");

        // There it only clears a blocker (Phelia). "Attacks you" is the other side's attack. A creature that
        // becomes tapped has usually attacked (Mistmeadow Vanisher).
        private static readonly Regex OwnAttackTrigger = Rx(
            @"(?:whenever|when)[^,\n]{0,60}\battacks?\b(?! you\b)|(?:whenever|when) this creature becomes tapped\b");

        // An enchantment enters at sorcery speed (Skybind).
        private static readonly Regex AnEnchantmentOfYoursEnters = Rx(
            @"^(?:[\w ]+ — )?whenever (?:this enchantment or )?(?:an|another) enchantment you control enters\b");

        // A tapper's lock (Tawnos's Coffin), not the exile of an O-ring.
        private static readonly Regex ExileEndsOnUntap = Rx(
            @"exile target [\w ,-]{0,30}creature[^\n]*?\bwhen [^.\n]*\bbecomes untapped\b[^.\n]*, return "
            + @"(?:it|that exiled card|that card)\b");

        private static readonly Regex ExileEndsWithTheSaga = Rx(
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature[^.\n]{0,40}until this saga leaves the battlefield|"
            + ExileReturnedAtALaterChapter);

        // Defender, also in its reminder text, and "can't attack unless": the card restrains only itself.
        private static readonly Regex SelfCantAttack = Rx(
            @"th(?:is|e) (?:creature|permanent)[\w ']{0,30}can'?t attack|\(this creature can'?t attack\.?\)");

        private static readonly Regex OutwardCantAttack = Rx(
            @"can'?t attack or block|tap target[\w ,]*creature|\bdetain\b|target creature can'?t attack"
            + @"|creatures? (?:your opponents control|they control)[\w ']{0,20}can'?t attack");

        // One target or several, with no controller named (March of Swirling Mist). "Until" the card leaves
        // is an exile, Removal's (Oubliette).
        private static readonly Regex PhasesSomethingOut = Rx(
            @"target [\w ,]{0,35}creature[\w ,]{0,25} phases out(?![^\n]{0,20}until)"
            + @"|\btarget (?:\w+s, )*creatures(?:,? (?:and/or|or|and) \w+)? phase out(?![^\n]{0,20}until)");

        // Only theirs, so it saves nothing of yours: Protection blanks it (Divine Smite).
        private static readonly Regex PhasesTheirsOut = Rx(
            @"target [\w ,]{0,35}creature(?: or planeswalker)? (?:an opponent controls|you don't control) phases out(?![^\n]{0,20}until)");

        // The one lock a card often puts on itself (Basalt Monolith), so OnlyLocksItself asks about it. In
        // the singular, in the plural (Meekstone) or as "can't become untapped" (Frozen in Ice).
        private static readonly Regex AnyUntapLock = Rx(@"do(?:es)?(n'?t| not) untap|can'?t become untapped");

        // A lock on lands alone denies mana (Choke). An Aura says "enchanted permanent", which counts as a
        // creature (Flood the Engine).
        private static readonly Regex UntapLockNamesALand = Rx(
            @"\b(?:lands?|islands?|swamps?|mountains?|forests?|plains)\b");

        private static readonly Regex UntapLockNamesAVictim = Rx(@"\b(?:creature|permanent)s?\b");

        // "Creature" on that line is the card itself or another sentence's target (Stensia Innkeeper).
        private static readonly Regex TapsALandThatStaysTapped = Rx(
            @"\btap target land\b[^.\n]*\. that land doesn't untap\b[^.\n]*");

        // Still on the board, and harmless, in the order of the lines below:
        // - a base power of 0 (Sorceress Queen), not on your own creature (Cycle of Life) nor on the card
        //   itself (Skinshifter);
        // - a small named body (Witness Protection); at 3/3 it still matters;
        // - an Aura with a condition (Burden of Proof, Awakened Awareness);
        // - an Aura that strips the abilities (Kasmina's Transmutation);
        // - the abilities lost until your next turn (Azure Beastbinder);
        // - no longer a creature while the Aura stays (Sugar Coat, Swift Reconfiguration), or by an
        //   activation (Soul Sculptor);
        // - the swing taxed (Weakstone);
        // - -N/-0 that lasts: with the abilities lost or by an Aura (Cryoshatter), not on a creature that
        //   becomes yours (Animate Dead);
        // - -N/-0 from an activation that comes again (Pradesh Gypsies), not one that sacrifices itself
        //   (Cabal Trainee);
        // - -N/-0 until your next turn, which lasts into theirs, on one (Fear of Falling, Blue Dragon) or on
        //   all of theirs (Mouth of the Storm);
        // - the abilities lost and a lock;
        // - a Cursed Role on somebody else's creature (Diminisher Witch): on your own it is a drawback;
        // - a creature that becomes a 1/1 (Hunted by The Family);
        // - gone until its controller's next end step (The Eternal Wanderer): "the next end step" is a
        //   flicker;
        // - an untap that costs a counter (Bewitching Leechcraft);
        // - phased out while the card stays tapped (The Pandorica) or for as long as you control its Saga.
        private static readonly Regex NeutralisesWithoutKilling = Rx(
            @"(?<!creatures? you (?:cast|control)[^.\n]{0,60})(?<!\bthis creature becomes [^.\n]{0,40})base power (?:and toughness )?0"
            + @"|is an? [\w ]{0,45}with base power and toughness [0-2]/"
            + @"|(?:otherwise|as long as enchanted permanent is a creature), it has base power and toughness [0-2]/"
            + @"|^enchanted creature loses all abilities and has base power and toughness [0-2]/"
            + @"|target (?![^.\n]{0,60}\byou control\b)[^.\n]{0,60}loses all abilities until your next turn"
            + @"|^enchanted (?:creature|permanent) is an? [^\n]{0,60}(?:artifact|enchantment)\b[^\n]{0,200}loses all other (?:card types|abilities)"
            + @"|target creature becomes an enchantment and loses all abilities"
            + @"|attacking creatures get -"
            + @"|(?<!(?:under your control|you control enchanted creature)[\s\S]*)"
            + @"(?:gets? -[\dX]+/-0 and loses all abilities|^enchanted creature gets -[\dX]+/-0)"
            + @"|^(?![^\n:]*sacrifice this)[^\n:]{0,40}: [^\n]{0,40}target creature(?! you control)[^\n]{0,40}gets? -[\dX]+/(?:-0|\+[\dX]+)"
            + @"|target creature(?! you control)[^.\n]{0,60}gets? -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|until your next turn, [^.\n]{0,40}target creature(?! you control)[^.\n]{0,40}gets? -[\dX]+/-0"
            + @"|creatures (?:you don't control|your opponents control) get -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|loses all abilities and (?:doesn'?t untap|can'?t attack)"
            + @"|cursed role token attached to (?:that creature|(?:up to one )?target creature(?! you control))"
            + @"|becomes an? [0-2]/[0-2] [^.\n]{0,40}creature[^.\n]{0,20}and loses all abilities"
            + @"|return (?:that card|it) to the battlefield under its owner's control at the beginning of that player's next end step"
            + @"|^enchanted creature has ""if this creature would untap during your untap step, remove"
            + @"|target [\w ]{0,30}permanent, then it phases out\. it can'?t phase in for as long as [^.\n]{0,40}remains tapped"
            + @"|target [\w ]{0,30}permanent phases out\. it can'?t phase in for as long as you control this saga",
            RegexOptions.Multiline);

        // An enchantment enters at sorcery speed, when a tap stops nobody (Rimefur Reindeer).
        private static readonly Regex TapOnAnEnchantmentEntering = Rx(
            @"^(?:[\w ]+ — )?whenever (?:an|another) enchantment you control enters, tap [^\n]*", RegexOptions.Multiline);

        // Stasis.
        private static readonly Regex NobodyUntaps = Rx(
            @"(?:players|each player) skips? their untap step");

        // The damage a creature deals, and "by" has to name whose (Maze of Ith). "By this creature" and "by
        // it" are the card's own price (Mtenda Lion, Goblin Snowman); a spell is no creature (Hidden
        // Retreat).
        private static readonly Regex PreventsWhatACreatureDeals = Rx(
            @"damage that would be dealt (?:to and dealt )?by (?:target|enchanted|that|all|each)(?! (?:instant|sorcery)\b)");

        // Vigilance for one of yours (Ebony Horse).
        private static readonly Regex PreventionAimedAtYourOwn = Rx(
            @"target [\w ]{0,20}creature you control");

        // Paid once, for one combat, so stopping it is their choice (Heroism). A tax that lasts is a lock
        // (Propaganda).
        private static readonly Regex TheyCanPayToIgnoreIt = Rx(
            @"unless (?:its|their) controller pays|unless that player pays"
            + @"|(?:may|doesn'?t|does) pay \{");

        // The quoted "this creature" is the victim (Mindbender Spores).
        private static readonly Regex GrantsAnUntapLock = Rx(
            @"(?:that|the) creature gains ""this creature does(?:n'?t| not) untap");

        // What names a victim, so OnlyLocksItself does not ask about it. The word boundary before "tap" keeps
        // out "untap target creature" (Jandor's Saddlebags).
        private static readonly Regex[] PacifyOutward =
        [
            // "Alone" is the price of a body (Mogg Flunkies).
            Rx(@"can'?t attack or block(?! alone)"),
            // "Attack you" only as a tax, "unless" (Propaganda, Sivitri, Dragon Master): without it, it is
            // the drawback of a pump (Vow of Torment). "Other creatures" forces the chosen ones in (Oracle
            // en-Vec).
            Rx(@"(?<!other creatures )can'?t attack(?: you)?(\.|,| unless)|can'?t attack you or planeswalkers you control unless"),
            // The Aura with no pump before it (Spectral Grasp).
            Rx(@"^enchanted creature can'?t attack you or planeswalkers you control\.", RegexOptions.Multiline),
            // One target (Change of Heart), not everybody's (Festival).
            Rx(@"target creature can'?t attack this turn"),
            // Asked again on each of their turns (Web of Inertia).
            Rx(@"creatures they control can'?t attack you this turn"),
            // A tap that can land on a creature: "tap target artifact" denies mana (Relic Barrier). Counted,
            // bare, of all, or tap-or-untap.
            Rx(@"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) target[\w ,'-]{0,35}"
                + @"(?:creature|permanent)"),
            // The tap is the price of the shot (Deadshot).
            Rx(@"\btaps? target[\w ,'-]{0,35}(?:creature|permanent)(?!\. it deals damage)"),
            // The creature just shot (Stun Sniper).
            Rx(@"damage to target creature\. tap that creature\b"),
            // Not the creatures that did not attack: at the end step it stops nobody (Angel's Trumpet).
            Rx(@"\btaps? all [\w ,'-]{0,35}creatures(?![^.\n]{0,50}\bdidn'?t attack this turn)"
                + @"|\btaps? all (?:untapped )?permanents\b"),
            Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent|land)"),
            Rx(@"detain"),
            // Labyrinth of Skophos.
            Rx(@"remove target (?:attacking|blocking)(?: or blocking)? creature from combat"),
            // Sent home after each attack (Contempt).
            Rx(@"when(?:ever)? enchanted creature attacks, return it and this aura to their owners'? hands"),
            NeutralisesWithoutKilling,
            PhasesSomethingOut,
            PhasesTheirsOut,
            // It can take a creature (Unite the Coalition). Here because Protection reads PhasesSomethingOut
            // too.
            Rx(@"\btarget (?:nonland )?permanent phases out(?!\. it can'?t phase in)(?![^\n]{0,20}until)"),
            NobodyUntaps,
            PreventsWhatACreatureDeals,
            // A stun counter, on somebody else.
            Rx(@"stun counters? on (?!it\b|this )"),
            // "On it" is the victim when the card named one before (Trap the Trespassers).
            Rx(@"(?:target creature(?! you control)|creature you don'?t control)[^\n]{0,120}stun counters? on it\b"),
            GrantsAnUntapLock,
            ExileEndsWithTheSaga,
            // An attacker made blocked (Dazzling Beauty), taken out of combat at each attack (Imprison), or
            // hit back for what it deals you (Mangara's Equity).
            Rx(@"target unblocked attacking creature becomes blocked"
                + @"|whenever enchanted creature attacks or blocks[^\n]{0,60}tap the creature, remove it from combat"
                + @"|deals damage to you\b[^.\n]{0,60}, this enchantment deals that much damage to that creature"),
        ];

        // The card stuns itself (Tonberry).
        private static readonly Regex StunsItselfAsADrawback = Rx(
            @"enters tapped with [\w ]{0,12}stun counter"
            + @"|attacks, put [\w ]{0,10}stun counters? on it\b");

        // Everybody stopped for the turn is a Fog (Inspire Awe, Peace Talks, Chronomantic Escape), and what
        // the card does besides is asked again (Tangle).
        private static readonly Regex AFogForTheTurn = Rx(
            @"\bprevent all combat damage that would be dealt this turn\b(?! by (?:target|that))[^.\n]*"
            + @"|\bthis turn and next turn, creatures can't attack\b"
            + @"|\buntil your next turn, creatures can't attack you\.");

        // It clears a blocker for its own swing (Seasoned Marshal), or all of them (Torrent Elemental), also
        // at the beginning of combat (Kimahri), said of the whole attack (Karazikar), or with the victim named
        // first (Vengeful Villagers). With a stun counter it outlasts the swing (Mjölnir). A twiddle on combat
        // damage comes later still (Derevi, Empyrial Tactician).
        private static readonly Regex TapsOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?(?: alone)?,[^\n]{0,40}tap (?:(?:up to \w+ )?target[\w ,'-]{0,40}creature|all [\w ,'-]{0,35}creatures)"
            + @"(?![^.\n]{0,40}\band put a stun counter on (?:it|each))"
            + @"|at the beginning of combat on your turn,[^\n]{0,90}tap target[\w ,'-]{0,40}creature"
            + @"|(?:whenever|when) you attack(?: a player| an opponent)?,[^\n]{0,40}tap (?:up to one )?target[\w ,'-]{0,40}creature"
            + @"|(?:whenever|when)[^\n]{0,60}attacks?, choose target[\w ,'-]{0,40}creature"
            + @"[^\n]{0,20}tap it\b"
            + @"|\battacks?(?: enchanted player[^,\n]{0,40})?,[^\n]{0,40}\btap or untap target permanent"
            + @"|\bdeals combat damage to a player,[^\n]{0,20}\btap or untap target permanent");

        // The same trick (Warkite Marauder).
        private static readonly Regex ShrinksOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?,[^\n]{0,80}base power and toughness [0-2]/[0-2] until end of turn");

        // A tap and nothing more: at sorcery speed it only clears a blocker (Harrier Strix).
        private static readonly Regex BareTap = Rx(
            @"\btaps? (?:(?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) )?target[\w ,'-]{0,35}(?:creature|permanent)"
            + @"|\btaps? all [\w ,'-]{0,35}creatures");

        // Asked of sorceries alone (Hidden Strings).
        private static readonly Regex TapOrUntapTarget = Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent)");

        private static readonly Regex TapWithALock = Rx(
            @"stun counters?|do(?:es)?(?:n'?t| not) untap|cursed role");

        private static readonly Regex LandOrChapterTrigger = Rx(
            @"^(?:[\w' ]+ — )?whenever (?:a|another|one or more) (?:[\w ]{1,20} )?lands? (?:you control )?enters?"
            + @"|^[ivx]+(?:, [ivx]+)* —");

        // A boast (Goldmaw Champion), or "only if this creature is attacking" (Gerrard Capashen).
        private static readonly Regex ActivatedOnlyOnItsOwnAttack = Rx(
            @"^boast — |\bactivate (?:this ability )?only if [^.\n]{0,40}\bis attacking\b");

        // What in practice comes on your own turn: a creature or an artifact of yours entering (Zhalfirin
        // Decoy, Lumengrid Sentinel), a creature spell cast (Onslaught) or a historic one, which is hardly
        // ever an instant (D'Avenant Trapper), your upkeep (Harrier Griffin). The
        // comma leaves "during an opponent's turn" alone (Breath of the Sleepless).
        private static readonly Regex OnlyOnYourTurn = Rx(
            @"\bactivate (?:this ability )?only if [^.\n]{0,40}\bcreatures? enter(?:ed)?\b[^.\n]{0,40}\bthis turn\b"
            + @"|^(?:[\w' ]+ — )?whenever you cast a (?:creature|historic) spell,"
            + @"|^(?:[\w' ]+ — )?at the beginning of your upkeep\b"
            + @"|^(?:[\w' ]+ — )?whenever (?:an?|another|one or more) (?:[\w-]+ ){0,2}"
            + @"(?:creatures?|artifacts?|(?-i:[A-Z][a-z]+)) you control enters?\b");

        private static readonly Regex OwnEntering = Rx(@"^(?:[\w' ]+ — )?when(?:ever)? (?<subject>[^,\n]{1,40}?) enters\b");

        // The price of the card's own body (Hazoret Godseeker, Gadrak, the Crown-Scourge).
        private static readonly Regex CantAttackOrBlockUnless = Rx(@"can'?t attack(?: or block)? (?:unless|if)\b");

        // The quoted "this creature" is the victim (Whipgrass Entangler).
        private static readonly Regex GrantsTheRestrictionToATarget = Rx(@"target creature gains ""[^""\n]*$");

        // A cost (Energy Tap), one or all of a tribe (Master of the Wild Hunt).
        private static readonly Regex TapsACreatureYouControl = Rx(
            @"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ )?target[\w ,'-]{0,30}"
            + @"(?:creature|permanent|artifact)s? you control"
            + @"|\btaps? all [\w '-]{0,35}creatures you control");

        // A drawback on your own (Akron Legionnaire), or on the creature just reanimated for you (Extraction
        // Specialist).
        private static readonly Regex YourOwnCreaturesCantAttack = Rx(
            @"\b[\w-]+s you control can'?t attack"
            + @"|from your graveyard to the battlefield\. that creature can'?t attack");

        // A save (Haystack).
        private static readonly Regex PhasesOutYourOwn = Rx(@"target creatures? you control phases? out");

        private static readonly Regex[] PacifyPatterns = [AnyUntapLock, .. PacifyOutward];

        // The lock on the card itself. A real one says "its controller's next untap step" (Frozen Solid). In
        // the order of the lines below:
        // - the card by its type (Mana Vault), or by the pronoun (Apes of Rath), unless the pronoun is a
        //   creature named before: enchanted or copied (Stunning Strike), just tapped (Scion of Stygia), or
        //   targeted (Code of Constraint), but not hit in combat (Matsu-Tribe Decoy);
        // - "during your untap step";
        // - your own lands, the price of a spell (Bontu's Last Reckoning);
        // - the creature your Equipment is on (T-45 Power Armor), or the one an Aura has put under your
        //   control (Dance of the Dead).
        private static readonly Regex SelfUntapClause = Rx(
            @"th(?:is|e) (?:artifact|creature|permanent|enchantment|land|vehicle)[\w ]{0,25}does(?:n'?t| not) untap"
            + @"|(?<!(?:enchanted|copied) creature[^.\n]{0,40})(?<!\btap that creature\. )"
            + @"(?<!\btarget creature\b[\s\S]{0,200}(?<!combat damage to a creature, )\btap that creature and )\bit does(?:n'?t| not) untap"
            + @"|does(?:n'?t| not) untap during your (?:next )?untap step"
            + @"|\blands you control do(?:n'?t| not) untap"
            + @"|(?m:^)equipped creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap"
            + @"|under your control[\s\S]*\nenchanted creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap");

        private static bool OnlyLocksItself(string text)
        {
            foreach (Regex outward in PacifyOutward)
            {
                if (outward.IsMatch(text))
                {
                    return false;
                }
            }

            return SelfUntapClause.IsMatch(text) || OnlyLocksLands(text);
        }

        // Line by line, so a card that also stops creatures keeps the tag on them.
        private static bool OnlyLocksLands(string text)
        {
            bool sawLock = false;

            foreach (string line in text.Split('\n'))
            {
                if (!AnyUntapLock.IsMatch(line))
                {
                    continue;
                }

                if (AnyUntapLock.IsMatch(TapsALandThatStaysTapped.Replace(line, " "))
                    && (UntapLockNamesAVictim.IsMatch(line) || !UntapLockNamesALand.IsMatch(line)))
                {
                    return false;
                }

                sawLock = true;
            }

            return sawLock;
        }

        // Whose restriction it is stands before it on the line, where older cards write their own name.
        private static bool CantAttackIsItsOwnPrice(Card card)
        {
            string text = card.OracleText ?? string.Empty;
            if (!CantAttackOrBlockUnless.IsMatch(text))
            {
                return false;
            }

            string name = ShortName(card);

            foreach (Match match in CantAttackOrBlockUnless.Matches(text))
            {
                int lineStart = text.LastIndexOf('\n', Math.Max(match.Index - 1, 0)) + 1;
                string before = text[lineStart..match.Index];

                if (GrantsTheRestrictionToATarget.IsMatch(before))
                {
                    return false;
                }

                if (!SelfReference.IsMatch(before)
                    && (name.Length == 0 || !before.Contains(name, StringComparison.OrdinalIgnoreCase)))
                {
                    return false;
                }
            }

            return true;
        }

        // Blanked together, so a card that also locks somebody down keeps the tag.
        private static bool OnlyACombatTrickOrItsOwnPrice(Card card)
        {
            string text = card.OracleText ?? string.Empty;
            bool ownPrice = CantAttackIsItsOwnPrice(card);

            if (!ownPrice && !TapsOnItsOwnAttack.IsMatch(text) && !StunsItselfAsADrawback.IsMatch(text)
                && !ShrinksOnItsOwnAttack.IsMatch(text))
            {
                return false;
            }

            string rest = ShrinksOnItsOwnAttack.Replace(
                StunsItselfAsADrawback.Replace(TapsOnItsOwnAttack.Replace(text, " "), " "), " ");
            if (ownPrice)
            {
                rest = CantAttackOrBlockUnless.Replace(rest, " ");
            }

            return !PacifyPatterns.Any(p => p.IsMatch(rest));
        }

        private static bool OnlyRestrainsYourOwn(string text)
        {
            if (!TapsACreatureYouControl.IsMatch(text) && !YourOwnCreaturesCantAttack.IsMatch(text)
                && !PhasesOutYourOwn.IsMatch(text))
            {
                return false;
            }

            string rest = PhasesOutYourOwn.Replace(
                YourOwnCreaturesCantAttack.Replace(TapsACreatureYouControl.Replace(text, " "), " "), " ");
            return !PacifyOutward.Any(p => p.IsMatch(rest)) && !AnyUntapLock.IsMatch(rest);
        }

        // Line by line. The bullet of a mode takes the timing of the line that opens it (Tiller Engine), and
        // a lock on the same line keeps the tag at any speed (Summon: Shiva).
        private static bool OnlyATapAtSorcerySpeed(Card card)
        {
            string original = card.OracleText ?? string.Empty;
            string text = Parenthetical.Replace(original, " ");
            bool sorceryFace = (card.TypeLine ?? string.Empty).Contains("Sorcery", StringComparison.Ordinal);
            if (!BareTap.IsMatch(text) && !(sorceryFace && TapOrUntapTarget.IsMatch(text)))
            {
                return false;
            }

            bool flash = IsCastInResponse(card);
            bool sorcery = sorceryFace && !flash;
            string name = ShortName(card);

            List<string> kept = [];
            string opener = string.Empty;
            bool blanked = false;

            foreach (string line in text.Split('\n'))
            {
                if (!line.StartsWith('•'))
                {
                    opener = line.Trim();
                }

                if ((BareTap.IsMatch(line) || (sorceryFace && TapOrUntapTarget.IsMatch(line)))
                    && !TapWithALock.IsMatch(line)
                    && AtSorcerySpeed(opener, sorcery, flash, name))
                {
                    blanked = true;
                    continue;
                }

                kept.Add(line);
            }

            string rest = string.Join('\n', kept);
            return blanked && !PacifyPatterns.Any(p => p.IsMatch(rest));
        }

        // Line by line, a bullet taking the timing of its opener, as in OnlyATapAtSorcerySpeed.
        private static bool FlickersSomebodyAtInstantSpeed(Card card)
        {
            string text = Parenthetical.Replace(card.OracleText ?? string.Empty, " ");
            if (!FlickerOfAnyCreature.IsMatch(text))
            {
                return false;
            }

            bool flash = IsCastInResponse(card);
            bool sorcery = (card.TypeLine ?? string.Empty).Contains("Sorcery", StringComparison.Ordinal) && !flash;
            string name = ShortName(card);
            string opener = string.Empty;

            foreach (string line in text.Split('\n'))
            {
                if (!line.StartsWith('•'))
                {
                    opener = line.Trim();
                }

                if (FlickerOfAnyCreature.IsMatch(line) && !AtSorcerySpeed(opener, sorcery, flash, name)
                    && !OwnAttackTrigger.IsMatch(opener) && !AnEnchantmentOfYoursEnters.IsMatch(opener))
                {
                    return true;
                }
            }

            return false;
        }

        // Whether what the line opens happens only on your own turn. Every line of a sorcery does, a forecast
        // too, which is for your upkeep (Piercing Rays).
        private static bool AtSorcerySpeed(string opener, bool sorcery, bool flash, string name)
        {
            if (sorcery || LandOrChapterTrigger.IsMatch(opener) || ActivatedOnlyOnItsOwnAttack.IsMatch(opener)
                || OnlyOnYourTurn.IsMatch(opener) || LoyaltyCost.IsMatch(opener))
            {
                return true;
            }

            Match entering = OwnEntering.Match(opener);
            if (entering.Success && !flash)
            {
                string subject = entering.Groups["subject"].Value;
                if (subject.StartsWith("this ", StringComparison.OrdinalIgnoreCase)
                    || (name.Length > 0 && subject.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
