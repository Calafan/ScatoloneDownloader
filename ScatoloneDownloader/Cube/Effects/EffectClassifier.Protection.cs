using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Protection"/>: a permanent other than the card
    /// itself is saved from an answer, held up in response or shielded always. The rulings are in
    /// docs/ontology/Protection.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Prevention, phasing and the other saves name their beneficiary inside the match, so only the
        // keywords are asked whom they land on.
        private static bool IsProtection(Card card, string text)
        {
            string protectable = ShieldForTheDoomed.Replace(WithoutAWornShield(card, text), " ");
            return GrantsAShield(card, protectable)
                || (PreventsDamageForSomebodyElse(card, PreventsForATribe.Replace(protectable, " ")) && IsInstantSpeed(card))
                || PhasesSomethingOut.IsMatch(PhasesTheirsOut.Replace(text, " "))
                || PhasesAnArtifactOut.IsMatch(text) || PhasesOthersOut.IsMatch(text)
                || SavesWithoutAShield(card, protectable);
        }

        // Shields that count for nothing are blanked and the card asked again, so one that also shields
        // anybody on another line keeps the tag.
        private static bool GrantsAShield(Card card, string protectable)
        {
            string shields = ShieldOnWhatItPutsIn.Replace(ShieldForThePlayerAlone.Replace(
                TakesAShieldAway.Replace(ShieldForATribe.Replace(protectable, " "), " "), " "), " ");
            return ProtectionPatterns.Any(p => HeldUp(card, shields, p))
                && !AimsOnlyAtItself(protectable, ProtectionPatterns, card, bareIsSelf: true);
        }

        private static bool SavesWithoutAShield(Card card, string protectable) =>
            HeldUp(card, RegeneratesATribe.Replace(protectable, " "), RegeneratesSomebody)
            || HeldUp(card, protectable, BlinksToSave)
            || HeldUp(card, protectable, ShieldCounterOnSomebody)
            || HeldUp(card, protectable, SavesFromDeathOrDamage)
            || HeldUp(card, protectable, UmbraArmor)
            || HeldUp(card, protectable, PhasesYourPermanentsOut)
            || HeldUp(card, protectable, BackupGrantsAShield)
            || HeldUp(card, protectable, ChosenShieldForYourCreatures)
            || HeldUp(card, protectable, EnchantedCreatureComesBack)
            || HeldUp(card, protectable, ReturnsWhatDiedThisTurn)
            || ShieldsAnAreaStatically(protectable)
            || AreaReturnsFromDeath.IsMatch(protectable)
            || AreaDamageReduced.IsMatch(protectable);

        // No bare "regenerate", because of "can't be regenerated" (Wrath of God), and no "can't be
        // countered", because a spell is no permanent.
        private static readonly Regex[] ProtectionPatterns =
        [
            Rx(@"hexproof|indestructible|shroud|protection from"),
            Rx(@"can'?t be the target"),
            Rx(@"\bward\b"),
        ];

        // "This turn" may come before the recipient (Remedy).
        private static readonly Regex PreventDamageTo = Rx(
            @"prevent (?:the next|all)[\w ]{0,30}damage that would be dealt (?:this turn )?to");

        // The source comes first, in the order of the lines below:
        // - with the recipient, also after a slash or as "a source TO deal damage" (Shadowbane);
        // - in the passive, for a creature that is not the card (Gatta and Luzzu);
        // - so much damage from it, to you and/or yours (Refraction Trap);
        // - with no recipient at all, so yours are covered (Penance);
        // - a target spell, whatever it was aimed at (Hidden Retreat);
        // - the damage named before the source or its colour (Prismatic Strands).
        private static readonly Regex PreventFromChosenSource = Rx(
            @"\b(?:would|to) deal damage to [\w ,/]{0,50}prevent (?:that|all)"
            + @"|damage would be dealt to (?:that|target) creature[\w ,/]{0,25}prevent (?:that|all)"
            + @"|\bprevent the next [\dx]+ damage that a source of your choice would deal to you and/or (?:creatures|permanents) you control\b"
            + @"|\bthe next time an? [\w ]{0,20}source of your choice would deal damage this turn, prevent that damage"
            + @"|\bprevent all damage that would be dealt by target instant or sorcery spell\b"
            + @"|\bprevent all damage (?:an? (?:[\w ]{1,20} )?source of your choice|that sources of the color of your choice) would deal this turn");

        // "It" is the card only when nothing was targeted before on the line (Fleeting Flight shields its
        // target).
        private static readonly Regex PreventForItself = Rx(
            @"dealt to (?:this creature|this permanent|enchanted creature)\b|(?<!\btarget\b[^\n]{0,160})dealt to it ");

        // Somebody else regenerated (Death Ward), by an ability granted in quotes (Life Matrix), or each
        // creature you control at once (Wrap in Vigor).
        private static readonly Regex RegeneratesSomebody = Rx(
            @"regenerate (?:another |each |all |up to \w+ )?(?:other )?target\b|regenerate (?:enchanted|equipped) creature\b"
            + @"|gains? [^""\n.]{0,40}""[^""\n]*regenerate this creature"
            + @"|\bregenerate (?:each|all) (?:other )?creatures? you control\b");

        // Case-sensitive: only the capital tells a creature type (Baron Sengir).
        private static readonly Regex RegeneratesATribe = new(
            @"[Rr]egenerate (?:another )?target " + NotATribe + @"[A-Z][\w']+", RegexOptions.CultureInvariant);

        private const string NotOnlyTheirs =
            @"(?![^.\n]{0,40}\b(?:an opponent controls|you don't control)\b)";

        // Yours taken away from an answer, in the order of the lines below. A return paid as a cost saves
        // nothing (Familiar's Ruse).
        // - your own exiled and brought back, face down too (Salvation Swan, Become Anonymous);
        // - anybody's, straight back (Planar Incision);
        // - many of yours, with a d20 table in between (Lae'zel's Acrobatics);
        // - one of yours held until the card leaves (Phantom Steed);
        // - anybody's until the next end step, the clock last or first (Getaway Glamer, Phelia, Exuberant
        //   Shepherd), unless only an opponent's can be taken;
        // - yours returned to the hand (Narrow Escape), with one of theirs (Aether Tradewinds), by each
        //   player (Curfew), by the owner (The Eagles Are Coming!, Saving Grasp), or when it becomes the
        //   target (Cloud Cover);
        // - the whole board until the next end step (Planar Guide);
        // - an exile its controller accepts, undone by a second ability (Livio, Oathsworn Sentinel);
        // - your own airbent (Monk Gyatso, Airbender's Reversal);
        // - anybody's exiled and cast again for free (Release to the Wind). At a price it is an answer alone
        //   (Soul Partition).
        private static readonly Regex BlinksToSave = Rx(
            @"exile (?:up to \w+ |x |any number of |another |(?:one|two|three|four|five) )?(?:other )?target [\w ,-]{0,30}?(?:creatures?|permanents?)(?:,? [\w /]{0,20})? you (?:control|own)\b[\s\S]{0,120}?\b(?:return|cloak)"
            + @"|exile (?:up to \w+ |another )?(?:other )?target [\w ]{0,40}?(?:creature|artifact|enchantment|permanent), then return (?:it|that card) to the battlefield"
            + @"|exile (?:any number of|each|all) [\w ,-]{0,30}creatures? you control[^\n]{0,120}(?:\n\d+[—–-]\d+ \| )?\b(?:return|cloak)"
            + @"|exile another target creature you control until this \w+ leaves the battlefield"
            + @"|exile (?:up to \w+ |x |another )?(?:other )?target " + NotOnlyTheirs + @"[\w ,/]{0,40}\.[^.\n]{0,60}\breturn (?:it|that card|the exiled cards?|those cards)"
            + @"[^.\n]{0,80}at the beginning of the next end step"
            + @"|exile (?:up to \w+ |x |another )?(?:other )?target " + NotOnlyTheirs + @"[\w ,/]{0,40}\. at the beginning of the next end step, return (?:it|that card|the exiled cards?|those cards)"
            + @"|(?<!additional cost to cast this spell, )\breturn (?:up to one |another |an? |all |any number of |this creature and )?(?:other )?(?:target )?(?:\w+ (?:or|and/or) (?:\w+ )?)?(?:nonland )?(?:permanent|creature)s? you control to (?:its|their) owner'?s? hands?(?!:)"
            + @"|\breturn target (?:nonland )?(?:permanent|creature) you control and target (?:nonland )?(?:permanent|creature) you don't control to their owners' hands"
            + @"|\beach player returns a creature they control to its owner's hand"
            + @"|\btarget creatures? you own\.\s*return each chosen creature to your hand"
            + @"|\breturn target creature you own to your hand\b"
            + @"|\bwhenever (?:another |a )?(?:permanent|creature) you control becomes the target of a spell or ability an opponent controls, you may return that (?:permanent|creature) to its owner's hand"
            + @"|\bexile all creatures\.\s*at the beginning of the next end step, return those cards to the battlefield"
            + @"|\bits controller may exile it with an? [\w-]+ counters? on it\b[\s\S]{0,80}?\breturn all exiled cards with"
            + @"|you may airbend that creature"
            + @"|\bexile target (?:nonland )?permanent\. for as long as that card remains exiled, its owner may cast it without paying its mana cost"
            + @"|(?<!\bto )\bairbend [^.\n]{0,50}\byou control\b");

        private static readonly Regex ShieldCounterOnSomebody = Rx(
            @"shield counters? on (?:each of )?(?:up to \w+ )?(?:another |other )?(?:target|each|a creature|any number)");

        // A return from death handed to a creature, in quotes, left on the target or as persist and undying
        // (Presumed Dead, Rhys, the Evermore), and its damage sent elsewhere: to you, to the controller of
        // the source, to a martyr or to another target (Blood of the Martyr, Reflect Damage, Martyrdom, Kor
        // Chant). Damage to THIS creature sent away is a self-shield (the en-Kor).
        private static readonly Regex SavesFromDeathOrDamage = Rx(
            @"gains? (?:[\w ,]{1,40} and )?""when this creature dies(?: or is put into exile from the battlefield)?, return it to (?:the battlefield|its owner's hand)"
            + @"|\btarget creature\. when it dies this turn, return that card to the battlefield"
            + @"|damage would be dealt to (?:any|target|each) creature[^.\n]{0,40}dealt to you instead"
            + @"|that damage is dealt to (?:that source's|that spell's) controller instead"
            + @"|is dealt to that spell's controller instead"
            + @"|damage that would be dealt to target creature[^.\n]{0,60}is dealt to this creature instead"
            + @"|damage that would be dealt (?:this turn )?to target creature(?: you control)?[^.\n]{0,40}is dealt to (?:you|another target creature) instead"
            + @"|damage that would be dealt to target creature, planeswalker, or player this turn is dealt to another target creature, planeswalker, or player instead"
            // A creature narrowed by one word, "legendary" or "white", is no tribe (Vassal's Duty).
            + @"|damage that would be dealt to target (?!creature\b)\w+ creature(?: you control)? this turn is dealt to (?!another\b)[\w ,'-]{1,40}? instead"
            // The inline group is case-sensitive, to refuse a tribe.
            + @"|\btarget (?-i:(?![A-Z]))(?:[\w-]+ ){0,2}creatures?(?: you control)? gains? (?:persist|undying)\b"
            + @"|\beach of those creatures gains? (?:persist|undying)\b");

        private static readonly Regex UmbraArmor = Rx(@"\b(?:umbra|totem) armor\b");

        // Protection alone, where phasing a creature out is Pacify too (Vision Charm).
        private static readonly Regex PhasesAnArtifactOut = Rx(@"target [\w ,]{0,35}artifact[\w ,]{0,25} phases out(?![^\n]{0,20}until)");

        // Creatures in the plural, a permanent (Unite the Coalition), and "it" after a target creature
        // (Slip Out the Back). Not until something leaves, nor while it "can't phase in" (The Pandorica).
        private static readonly Regex PhasesOthersOut = Rx(
            @"target [\w ,]{0,35}(?:creatures|permanents?)[\w ,]{0,25} phases? out(?![^\n]{0,20}until)(?![^\n]{0,25}\bcan'?t phase in)"
            + @"|target [\w ,]{0,35}creature[^.\n]{0,60}\. it phases out(?![^\n]{0,20}until)(?![^\n]{0,25}\bcan'?t phase in)");

        private static readonly Regex ShieldForATribe = new(
            ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + NotATribe + NotACardType
            + @"[A-Z][\w']+s?(?: and [A-Z][\w']+s?)? (?:you control )?gains?\b[^.\n]*"
            + @"|[Cc]reature tokens you control gains?\b[^.\n]*"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+ gains?\b[^.\n]*"
            // A tribe's creature spell that enters with a shield, the reminder with it (Jade Orb of
            // Dragonkind).
            + @"|\bcast an? " + NotATribe + @"[A-Z][\w']+ creature spell, it\b[^.\n]*\.?(?:\s*\([^)\n]*\))?",
            RegexOptions.CultureInvariant);

        // Case-sensitive: only the capital tells a creature type (Rescue Retriever).
        private static readonly Regex PreventsForATribe = new(
            @"[Pp]revent [^.\n]{0,40}damage that would be dealt (?:this turn )?to (?:other |each |target )?"
            + StateBeforeATribe + @"(?:other )?" + NotATribe + NotACardType
            + @"[A-Z][\w']+s?(?: creatures?)? you control\b[^.\n]*",
            RegexOptions.CultureInvariant);

        // A shield switched off (Nowhere to Run, Rebel Salvo).
        private static readonly Regex TakesAShieldAway = Rx(
            @"[^.\n]*\b(?:loses? (?:all abilities and )?(?:hexproof|indestructible|protection|shroud)"
            + @"|as though (?:they|it) didn'?t have (?:hexproof|shroud)|ward abilities of)[^.\n]*");

        // A static shield over a group of your permanents, in the order of the lines below:
        // - a keyword for a group named by card type or colour (Restricted Office), or for each creature;
        // - for all creatures, yours among them (Absolute Grace), or a ban on targeting any (Dense Foliage);
        // - for a type chosen as the card enters, which is no tribe (Steely Resolve, Deification);
        // - prevention for the group (Inner Sanctum), or damage redirected to this creature (Ancient
        //   Adamantoise);
        // - prevention for you and them (Blessed Sanctuary), but not "this turn", which is a fog;
        // - ward written out (Parnesse, the Subtle Brush), or as a tax, granted (Callaphe, Beloved of the
        //   Sea) or plain (Kasmina, Enigmatic Mentor), also in a mode (Monastery Siege).
        private static readonly Regex AreaShield = Rx(
            @"^(?:[^.\n]{0,60}\b)?(?:(?:non\w+|white|blue|black|red|green|colorless|multicolored|artifact|enchantment|legendary|other) )*"
            + @"(?:creatures|permanents|artifacts|lands|enchantments|planeswalkers) you control (?:have|has)\b[^.\n]{0,60}"
            + @"\b(?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^each (?:other )?creature you control has\b[^.\n]{0,40}\b(?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^(?:all )?creatures (?:have|has)\b[^.\n]{0,60}\b(?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^(?:creatures|permanents) can'?t be the targets? of"
            + @"|^creatures of the chosen type (?:have|gain) (?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^planeswalkers you control of the chosen type have (?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^prevent all (?:noncombat |combat )?damage that would be dealt to (?:other )?(?:creatures|permanents)\b"
            + @"|damage that would be dealt to you and other permanents you control is dealt to this creature instead"
            + @"|^prevent all (?:noncombat |combat )?damage that would be dealt to you and (?:other )?(?:creatures|permanents) you control\b(?![^.\n]*\bthis turn\b)"
            + @"|^whenever (?:you or )?(?:a|another) (?:permanent|creature) you control becomes the target of a spell or ability an opponent controls, counter that spell or ability"
            + @"|^(?:(?:creatures|permanents|artifacts|enchantments)(?: and )?)+ you control(?: with \w+)? have ""spells your opponents cast that target this (?:creature|permanent) cost \{\d+\} more to cast"
            + @"|^(?:• \w+ — )?spells your opponents cast that target (?:you or a permanent|a creature or planeswalker) you control cost \{\d+\} more to cast",
            RegexOptions.Multiline);

        // The area sits in the trigger (Valkyrie's Call), or has persist or undying (Mikaeus, the
        // Unhallowed). A condition keeps a card out by not fitting: a counter, a tribe, an attack (Marchesa,
        // the Black Rose). So does a return face down, which brings back something else (Yedora, Grave
        // Gardener).
        private static readonly Regex AreaReturnsFromDeath = Rx(
            @"^whenever (?:[^,.\n]{1,40} or )?(?:a|another) (?:(?:nontoken|non-[\w']+),? )*creature you control (?:without \w+ )?dies, (?:you may )?return (?:it|that card) to the battlefield(?! face down)"
            + @"|^(?:each )?(?:other )?(?:(?:nontoken|non-[\w']+) )*creatures? you control (?:get [^.\n]{1,20} and )?(?:have|has) (?:persist|undying)\b"
            // Everybody's creatures, back to their owners (Lifeline).
            + @"|^whenever a creature dies, (?:if another creature is on the battlefield, )?return (?:it|that card|the first card) to the battlefield under its owner's control"
            // Back to the hand, also for a price (Enduring Renewal, Sigil of the New Dawn, Decaying Soil).
            + @"|^(?:threshold — as long as there are seven or more cards in your graveyard, this enchantment has "")?whenever a (?:nontoken )?creature is put into your graveyard from the battlefield, (?:you may pay (?:\{[^}]+\})+\. if you do, )?return (?:it|that card) to your hand"
            + @"|^whenever (?:a|another) (?:nontoken )?creature you control dies, return (?:it|that card) to (?:your|its owner's) hand(?: at the beginning of the next end step)?",
            RegexOptions.Multiline);

        // Apart from AreaShield, whose ShieldCondition would read this "if" as a condition (Lashknife
        // Barrier, Benevolent Unicorn).
        private static readonly Regex AreaDamageReduced = Rx(
            @"^if a source would deal damage to a creature you control, it deals that much damage minus \d+ to that creature instead"
            + @"|^if a spell would deal damage to a permanent or player, it deals that much damage minus \d+ to that permanent or player instead",
            RegexOptions.Multiline);

        // "Human creatures you control" is a tribe (Riders of Gavony). Case-sensitive: only the capital
        // tells the type.
        private static readonly Regex TribeInFrontOfTheArea = new(
            @"\b" + NotATribe + NotACardType + @"[A-Z][\w']+ creatures you control\b", RegexOptions.CultureInvariant);

        // A shield over an area counts only without a condition (Bedrock Tortoise's "during your turn"),
        // unless the card makes it true as it enters (Dawnglade Regent).
        private static readonly Regex ShieldCondition = Rx(
            @"\b(?:untapped|tapped|with (?:a|an|one or more) [\w+/-]+ counters? on|counters on them|during (?:your|each)"
            + @"|as long as|while|if)\b");

        private static readonly Regex CrownsYouOnEntering = Rx(
            @"\bwhen [^.\n]{0,40}\benters\b[^.\n]{0,40}, you (?:become the monarch|take the initiative)\b");

        private static readonly Regex TheCardsOwnCondition = Rx(
            @"\bas long as you(?:'re| are) the monarch\b|\bas long as you have the initiative\b");

        // Protection from a creature type is a tribe seen from the other side (Gor Muldrak). Case-sensitive:
        // "protection from red" is a colour.
        private static readonly Regex ProtectionFromAType = new(
            @"\bprotection from [A-Z][\w'-]+", RegexOptions.CultureInvariant);

        // The keyword right after "you" (Absolute Virtue): "you and permanents you control gain hexproof"
        // shields the permanents. The reminder goes with it, since shroud's says "you can't be the targets".
        private static readonly Regex ShieldForThePlayerAlone = Rx(
            @"[^.\n]*\byou (?:have|gain|get) (?:hexproof|shroud|protection)\b[^.\n]*\.?(?:\s*\([^)\n]*\))?");

        // The body the card has just put onto the battlefield was in no danger (Fated Return).
        private static readonly Regex ShieldOnWhatItPutsIn = Rx(
            @"(?<=\bput target [\w ]{0,20}cards? from a graveyard onto the battlefield[^.\n]{0,40}\. )"
            + @"it gains (?:hexproof|indestructible|shroud)\b[^.\n]*\.?");

        // All of yours (Teferi's Protection), the ones just named (Ripples of Potential, Change of Plans), or
        // the card with a creature of yours (U.S.S. Defiant). Asked through HeldUp, unlike PhasesOthersOut.
        private static readonly Regex PhasesYourPermanentsOut = Rx(
            @"\ball (?:nonland )?(?:permanents|creatures) you control phase out"
            + @"|\bpermanents you control\b[^.\n]{0,80}\. those permanents phase out"
            + @"|\btarget creatures you control\b[^.\n]{0,40}\. you may have (?:any number of |up to \w+ of )?them phase out"
            + @"|\b(?:it|this \w+) and (?:up to \w+ )?(?:other )?target creatures? you control phase out");

        // Backup hands on the abilities printed below it (Saiba Cryptomancer).
        private static readonly Regex BackupGrantsAShield = Rx(
            @"\bbackup \d+\b[^\n]*\n(?:hexproof|indestructible|shroud|ward\b|protection from)");

        // The keyword and its beneficiary are in two sentences (Linvala, Shield of Sea Gate).
        private static readonly Regex ChosenShieldForYourCreatures = Rx(
            @"\bchoose (?:hexproof|indestructible|shroud)(?:,? (?:or )?(?:hexproof|indestructible|shroud))+\.\s*creatures you control gain that ability");

        // Only an Aura with flash gets here, since WithoutAWornShield blanks the others (Minion's Return).
        private static readonly Regex EnchantedCreatureComesBack = Rx(
            @"when enchanted creature dies, return (?:that card|it) to the battlefield(?: tapped)? under (?:your|its owner's) control");

        // A save after the fact (Samwise the Stouthearted), also from the graveyards of all (Sudden
        // Salvation, Second Sunrise), or through exile (Cosmic Intervention).
        private static readonly Regex ReturnsWhatDiedThisTurn = Rx(
            @"\bin your graveyard that (?:was|were) put there from the battlefield this turn\b"
            + @"|\bcards? in graveyards that (?:was|were) put there from the battlefield this turn\b"
            + @"|\bpermanents? you control would be put into a graveyard from the battlefield this turn, exile it instead\b"
            + @"|\bwhen (?:that|target) creature(?: other than this creature)? dies this turn, return (?:it|that card) to (?:the battlefield|its owner's hand)"
            + @"|\beach player returns to the battlefield all [\w ,]{0,60}cards in their graveyard that (?:was|were) put there from the battlefield this turn\b");

        // Triggers you set off in response: turning face up, becoming the target, cycling, casting a
        // noncreature spell (Forum Familiar, Monk Gyatso, Agonasaur Rex, Kykar, Zephyr Awakener).
        private static readonly Regex ReactiveTrigger = Rx(
            @"\bwhen(?:ever)? [^,\n]{0,40}is turned face up|\bwhenever [^,\n]{0,60}becomes the target of"
            + @"|\bwhen(?:ever)? you cycle\b"
            + @"|\bwhenever you cast (?:or copy )?(?:a|an|your first|your second) (?:noncreature|instant)\b[^,\n]{0,40}spell");

        // Damage a creature deals is Pacify's; a spell's is not (Hidden Retreat).
        private static readonly Regex PreventDealtBy = Rx(
            @"damage that would be dealt (?:to and dealt )?by(?! target instant or sorcery spell\b)");

        // The card's own drawback undone (Mercenaries).
        private static readonly Regex PreventsItsOwnDamage = Rx(
            @"th(?:is|e) (?:creature|permanent|artifact|enchantment|land) would deal damage");

        private static readonly Regex PreventsDamageToYouAlone = Rx(PreventsDamageToYouText);

        // Not a fog, which names no recipient, nor a self-shield, nor damage dealt BY a creature.
        private static bool PreventsDamageForSomebodyElse(Card card, string text)
        {
            if (!PreventDamageTo.IsMatch(text) && !PreventFromChosenSource.IsMatch(text))
            {
                return false;
            }

            // To the player alone it saves no permanent.
            if (PreventsDamageToYouAlone.IsMatch(text))
            {
                string rest = PreventsDamageToYouAlone.Replace(text, " ");

                if (!PreventDamageTo.IsMatch(rest) && !PreventFromChosenSource.IsMatch(rest)
                    && !ProtectionPatterns.Any(p => p.IsMatch(rest)))
                {
                    return false;
                }
            }

            return !PreventForItself.IsMatch(text)
                && !PreventDealtBy.IsMatch(text)
                && !PreventsItsOwnDamage.IsMatch(text)
                && !PreventsForItselfByName(card);
        }

        // Older cards name themselves, by the first word too (Rasputin Dreamweaver).
        private static bool PreventsForItselfByName(Card card)
        {
            string name = ShortName(card);
            if (name.Length == 0)
            {
                return false;
            }

            int space = name.IndexOf(' ');
            string shortest = space > 0 ? name[..space] : name;

            string text = card.OracleText ?? string.Empty;
            int at = text.IndexOf("dealt to ", StringComparison.OrdinalIgnoreCase);
            return at >= 0 && text.AsSpan(at + 9).StartsWith(shortest, StringComparison.OrdinalIgnoreCase);
        }

        // A condition counts only in the sentence that shields.
        private static bool ShieldsAnAreaStatically(string text)
        {
            string plain = ProtectionFromAType.Replace(Parenthetical.Replace(text, " "), " ");

            foreach (Match match in AreaShield.Matches(plain))
            {
                int start = plain.LastIndexOf(". ", match.Index, StringComparison.Ordinal);
                int lineStart = plain.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                start = Math.Max(start < 0 ? 0 : start + 2, lineStart);
                int end = plain.IndexOfAny(['.', '\n'], match.Index + match.Length);
                string sentence = plain[start..(end < 0 ? plain.Length : end)];

                if (CrownsYouOnEntering.IsMatch(plain))
                {
                    sentence = TheCardsOwnCondition.Replace(sentence, " ");
                }

                if (!ShieldCondition.IsMatch(sentence) && !TribeInFrontOfTheArea.IsMatch(sentence))
                {
                    return true;
                }
            }

            return false;
        }

        // The card is cast in response, or the line the match is on is an activated ability or a reactive
        // trigger. An activation elsewhere on the card vouches for nothing (Flickering Ward). Reminder text
        // is blanked, because ward's own says "becomes the target".
        private static bool HeldUp(Card card, string text, Regex pattern)
        {
            if (IsCastInResponse(card))
            {
                return pattern.IsMatch(text);
            }

            foreach (Match match in pattern.Matches(text))
            {
                int start = text.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                int end = text.IndexOf('\n', match.Index);

                // A modal bullet belongs to the trigger or activation above it (Kykar, Zephyr Awakener).
                while (start > 0 && text.AsSpan(start).TrimStart().StartsWith("•"))
                {
                    start = text.LastIndexOf('\n', Math.Max(0, start - 2)) + 1;
                }

                string line = Parenthetical.Replace(text[start..(end < 0 ? text.Length : end)], " ");

                if ((ActivatedAbility.Any(a => a.IsMatch(line)) && !OnlyAsASorcery.IsMatch(line))
                    || ReactiveTrigger.IsMatch(line))
                {
                    return true;
                }
            }

            return false;
        }

        // The text without what an Aura or an Equipment gives the creature it is on, chosen at sorcery speed
        // when it was attached.
        private static string WithoutAWornShield(Card card, string text)
        {
            string type = card.TypeLine ?? string.Empty;

            bool worn = type.Contains("Aura", StringComparison.Ordinal)
                || type.Contains("Equipment", StringComparison.Ordinal)
                || BecomesAnAura.IsMatch(text);

            return worn && !IsCastInResponse(card) ? ItsOwnCreature.Replace(text, " ") : text;
        }

        // Stopped at a quote, so that an ability granted in quotes is left standing (Samite Blessing).
        private static readonly Regex ItsOwnCreature = Rx(@"[^.\n""]*\b(?:enchanted|equipped) creature\b[^.\n""]*");

        // A Licid, or a creature that comes back as an Aura (Nurturing Licid, Bronzehide Lion).
        private static readonly Regex BecomesAnAura = Rx(@"\bbecomes an aura\b|\bit's an aura enchantment with enchant\b");

        // The same line destroys the creature at the next end step (Glyph of Destruction).
        private static readonly Regex ShieldForTheDoomed =
            Rx(@"^[^\n]*\b(?:destroy|sacrifice) (?:it|that creature) at the beginning of the next end step\b[^\n]*",
                RegexOptions.Multiline);

        // A recipient chosen at sorcery speed answers nothing (Endurance Bobblehead).
        private static readonly Regex OnlyAsASorcery =
            Rx(@"activate (?:this ability )?only (?:as a sorcery|any time you could cast a sorcery)");
    }
}
