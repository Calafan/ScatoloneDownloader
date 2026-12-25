using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Protection"/>. The rulings are in
    /// docs/ontology/Protection.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Protection is an INTERACTION you hold up, not a property a card
        // happens to have. A creature printed with hexproof protects only
        // itself, passively, and answers nothing; Mother of Runes protects
        // whatever needs it, in response, on the turn it matters. Only the
        // second is what the tag is for, so the vocabulary above has to clear
        // a timing gate before it counts.
        // Asked of the LINE the shield sits on since 2026-09-28; see HeldUp.
        // An Aura's or an Equipment's shield for its own creature is not
        // asked at all, see WithoutAWornShield, and nor is one on a creature
        // the card destroys at the next end step (ShieldForTheDoomed); every
        // Protection reading below reads the same text.
        private static bool IsProtection(Card card, string text)
        {
            string protectable = ShieldForTheDoomed.Replace(WithoutAWornShield(card, text), " ");
            return GrantsAShield(card, protectable)
                || (PreventsDamageForSomebodyElse(card, PreventsForATribe.Replace(protectable, " ")) && IsInstantSpeed(card))
                || PhasesSomethingOut.IsMatch(PhasesTheirsOut.Replace(text, " "))
                || PhasesAnArtifactOut.IsMatch(text) || PhasesOthersOut.IsMatch(text)
                || SavesWithoutAShield(card, protectable);
        }

        // …and not a shield for one TRIBE, nor one being TAKEN AWAY. Blanked
        // and asked again, so a card that shields a tribe on one line and
        // anybody on another keeps the tag. See the two patterns.
        // Prevention is added AFTER the two gates above rather than joining
        // ProtectionPatterns, because it answers the self-versus-other
        // question with its own vocabulary — there is no subject in front of
        // "prevent" to inspect. It still clears the same timing gate: a
        // static "prevent all damage that would be dealt to creatures"
        // (Bubble Matrix) sits on the board rather than being held up, and
        // requiring an instant, flash or an activated ability withdrew five
        // false positives at no cost in recall.
        // A tribe's prevention is blanked first, like a tribe's keyword
        // shield above (PreventsForATribe).
        // PHASING OUT earns BOTH tags, ruled 2026-09-22 — "puoi usarlo sia
        // sull'opponent per prendere tempo che su di te per salvare
        // qualcosa". This block adds Protection (the Pacify half comes from
        // PhasesSomethingOut in the Pacify table). Added here for the same
        // reason prevention is: the clause names its victim INSIDE the match
        // ("TARGET creature phases out"), so there is nothing in front of it
        // for the self-versus-other gate to inspect and that gate was
        // stripping it.
        // Not a creature only an opponent controls (PhasesTheirsOut, read
        // 2026-11-12): that one saves nothing of yours.
        // The families ruled 2026-09-28 — regeneration, a blink that saves,
        // a shield counter — and the shapes read the same day or after
        // (SavesFromDeathOrDamage, UmbraArmor, PhasesYourPermanentsOut,
        // BackupGrantsAShield, ReturnsWhatDiedThisTurn, ShieldsAnAreaStatically).
        // Each names its beneficiary inside the match, so, like prevention,
        // they are added here after the self gate; each must be held up.
        private static bool GrantsAShield(Card card, string protectable)
        {
            string shields = ShieldForThePlayerAlone.Replace(
                TakesAShieldAway.Replace(ShieldForATribe.Replace(protectable, " "), " "), " ");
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

        // NB: no bare "regenerate" — "can't be regenerated" (Wrath) would false-positive.
        private static readonly Regex[] ProtectionPatterns =
        [
            Rx(@"hexproof|indestructible|shroud|protection from"),
            // "can't be COUNTERED" is not here since 2026-11-10: a spell is not a
            // permanent (the definition in Protection.md), and the reviewed cards
            // that keep somebody else's spell from a counter are untagged, 0 of
            // 7 (Mistrise Village's held-up "{U}, {T}: The next spell you cast
            // this turn can't be countered", Frenzied Baloth, Rhythm of the
            // Wild). This spell's own was always a self-shield.
            Rx(@"can'?t be the target"),
            Rx(@"\bward\b"),
        ];

        // Damage prevention is the OTHER half of Protection, ruled 2026-09-15: a
        // Healing Salve and Mother of Runes do the same job — you hold
        // them up and something survives — and the user's own tagging splits
        // almost evenly between the two vocabularies (47 keyword, 44 prevention
        // out of 115). Two wordings: the effect first ("prevent the next 3
        // damage that would be dealt to target creature") and the source first
        // ("the next time a source of your choice would deal damage to target
        // creature this turn, prevent that damage"); to you alone it is Pacify
        // or a Fog since 2026-12-06.
        // Widened 2026-09-28 for the word order "dealt THIS TURN to" (Remedy,
        // Samite Alchemist), which puts the clock before the recipient.
        private static readonly Regex PreventDamageTo = Rx(
            @"prevent (?:the next|all)[\w ]{0,30}damage that would be dealt (?:this turn )?to");

        // …and the source-first wording, which the same day was found to name
        // "you AND/OR creatures you control" with a slash (Shadowbane), to say
        // "would cause a source TO deal damage" (Silhouette), or to put the
        // damage in the passive, "damage WOULD BE DEALT to that creature"
        // (Gatta and Luzzu).
        private static readonly Regex PreventFromChosenSource = Rx(
            @"\b(?:would|to) deal damage to [\w ,/]{0,50}prevent (?:that|all)"
            // The passive must name a CREATURE that is not the card: "if damage
            // would be dealt to YOU, prevent that damage" is player-only (Immortal
            // Coil) and "to THIS creature" a self-shield (Phantom Nantuko).
            + @"|damage would be dealt to (?:that|target) creature[\w ,/]{0,25}prevent (?:that|all)"
            // …and with NO recipient at all, so to anything, yours included,
            // read 2026-12-08: Penance's "The next time a black or red source of
            // your choice would deal damage this turn, prevent that damage"
            // (Protection alone by hand, 1 of 1; the player alone with "to you" is
            // Pacify, 12-06). Desperate Gambit's "the next time IT would deal
            // damage", a source of your own, is no shield and does not fit. Pilgrim of Justice and
            // Pilgrim of Virtue, unreviewed, follow.
            + @"|\bthe next time an? [\w ]{0,20}source of your choice would deal damage this turn, prevent that damage"
            // …and the damage of a target SPELL, read the same day: Hidden
            // Retreat's "Prevent all damage that would be dealt by target
            // instant or sorcery spell this turn" saves whatever the burn was
            // aimed at (Protection alone by hand, the one card written so).
            // PreventDealtBy, the creature that deals it, lets it through.
            + @"|\bprevent all damage that would be dealt by target instant or sorcery spell\b"
            // …and the damage of a source or a COLOUR you choose, said with the
            // damage first, read 2026-12-12 under the same ruling (Protection by
            // hand, each the one reviewed card that says it): Prismatic Strands'
            // "Prevent all damage that sources of the color of your choice would
            // deal this turn" and Rith's Charm's mode "Prevent all damage a source
            // of your choice would deal this turn". "To you" after the verb is
            // the player alone and does not fit (Auriok Replica). Unreviewed, it
            // reaches Pay No Heed and Prahv, Spires of Order. Burrenton
            // Forge-Tender's "a red source of your choice" was ruled the same
            // shield on 2026-12-13 (Protection.md, Prevention and redirection:
            // "with a colour already printed too"), and is read with the
            // others: 1 of 1 card says it, Burrenton Forge-Tender, unreviewed.
            + @"|\bprevent all damage (?:an? (?:[\w ]{1,20} )?source of your choice|that sources of the color of your choice) would deal this turn");

        // Three exclusions, each drawn from how the user already tags:
        //   - a shield the card puts on ITSELF is a stat line, as with Buff.
        //     Modern wording says "this creature"; older cards write their name.
        //   - a fog names no recipient at all ("prevent all combat damage that
        //     would be dealt this turn"), and fogs are deliberately untagged.
        //   - preventing what a creature DEALS neutralises it, which is Pacify:
        //     Maze of Ith, Gaseous Form and Demonic Torment are hand-tagged that
        //     way. The "dealt to and dealt by" wording is the same act.
        // "IT" is the card itself only when nothing was TARGETED before it on
        // the line: Fleeting Flight's "put a +1/+1 counter on target creature …
        // prevent all combat damage that would be dealt to it" shields the
        // target, and is tagged. Found 2026-09-28.
        // The self-shield may END the sentence, read 2026-11-05: Guardian Naga's
        // "During your turn, prevent all damage that would be dealt to this
        // creature." (the trailing space of the old pattern never met a full
        // stop; Disenchant alone by hand — 0 of 5 reviewed cards written so
        // carry Protection). Glittering Lion and Glittering Lynx, unreviewed
        // with Protection in the store, lose the old proposal with it.
        private static readonly Regex PreventForItself = Rx(
            @"dealt to (?:this creature|this permanent|enchanted creature)\b|(?<!\btarget\b[^\n]{0,160})dealt to it ");

        // ---- Protection, the families ruled 2026-09-28 --------------------
        // Asked of the card the way prevention is — added after the self gate,
        // because each names its beneficiary inside the match — and held to the
        // same test of being usable in response, asked of the LINE that carries
        // it (see HeldUp). "Sì, sì e sì" to the three shapes left open since
        // 2026-09-11:
        //
        // REGENERATION of somebody else is Protection, which OVERTURNS the
        // 2026-09-05 measurement that kept it out ("regenerate target" then cost
        // 12 wrong for 4 right, against hand tags the ruling now realigns).
        // Death Ward, Village Elder, Broken Fall, Life Matrix's granted
        // "regenerate this creature". A creature regenerating ITSELF is a stat
        // line and stays out — nothing here says "this creature" except inside
        // a quoted grant.
        // The granted regeneration may follow a keyword, read 2026-12-19 under the
        // same ruling (Protection.md, Shields): Run Wild's "target creature gains
        // trample and "{G}: Regenerate this creature."" (Protection by hand, 4 of
        // 4 reviewed cards that grant it in quotes are tagged: Life Matrix,
        // Defiling Tears, Resuscitate, Run Wild; no unreviewed card says it).
        // …and EACH or ALL of your creatures regenerated, "Regenerate each
        // creature you control" (Wrap in Vigor, an instant, Protection by hand
        // 12-18): the regeneration of somebody else spread over a group at a
        // moment of yours. 1 tagged and 1 untagged among the reviewed cards:
        // Wail of the Nim's mode of the same words (12-10, Wipe and Burn by
        // hand) is a question, see the report. A tribe's ("all Werewolf creatures
        // you control", Full Moon's Rise) does not fit: the type stands between
        // "all" and "creatures". Reaches Golgari Charm and Loxodon Hierarch.
        private static readonly Regex RegeneratesSomebody = Rx(
            @"regenerate (?:another |each |all |up to \w+ )?(?:other )?target\b|regenerate (?:enchanted|equipped) creature\b"
            + @"|gains? [^""\n.]{0,40}""[^""\n]*regenerate this creature"
            + @"|\bregenerate (?:each|all) (?:other )?creatures? you control\b");

        // …but not a TRIBE's (Baron Sengir's Vampires, Elephant Graveyard), for
        // the reason a tribal shield below is not. Case-SENSITIVE: the type is
        // what is capitalised.
        private static readonly Regex RegeneratesATribe = new(
            @"[Rr]egenerate (?:another )?target " + NotATribe + @"[A-Z][\w']+", RegexOptions.CultureInvariant);

        private const string NotOnlyTheirs =
            @"(?![^.\n]{0,40}\b(?:an opponent controls|you don't control)\b)";

        // A BLINK that saves is Protection: exiling your own and bringing it
        // back (Salvation Swan, Waterbender's Restoration, Safe Haven, and
        // Expose the Culprit's cloak), exiling anybody's until the next end step
        // (Getaway Glamer, Hide on the Ceiling, Parting Gust), returning your own
        // permanent to hand in response (Ambrosia Whiteheart, Sunpearl Kirin,
        // Forum Familiar, Dour Port-Mage, Narrow Escape) and airbending your own
        // creature when it is targeted (Monk Gyatso). A return to hand paid as a
        // COST is not — the colon of an activation, or the ADDITIONAL COST of a
        // counterspell (Familiar's Ruse, Disappearing Act) — and nor is one at
        // sorcery speed (Chulane), which HeldUp keeps out (OnlyAsASorcery).
        //
        // The UNSUMMON of your own was taken out on 2026-09-29 ("Unsummon su se
        // stessi non è protection") and put back the same day: "una creatura
        // flash che entra e rimbalza qualcosa di tuo conta protection -> anche
        // Dour Port-Mage può tornare Protection", and every instant-speed form
        // with it, the instant included. The human had already put Protection
        // back on the three cards the first ruling handed back. It is still not
        // Bounce, since it answers nobody (see NotAnAnswerToHand).
        // The comma before "you control" joined 2026-10-14 for a list of types
        // (Scrollshift's "artifact, creature, or enchantment you control").
        // The type list may close with "and/or" (Semester's End's "any number
        // of target creatures and/or planeswalkers you control", Protection
        // alone by hand, read 2026-11-05).
        private static readonly Regex BlinksToSave = Rx(
            // A CLOAK brings it back too, face down, as the d20 table's form
            // below already reads: Become Anonymous's "Exile target nontoken
            // creature you own and the top two cards of your library in a
            // face-down pile, shuffle that pile, then cloak those cards" (an
            // instant, Tokens and Protection by hand; read 2026-11-10, 1 of 1).
            // A NUMBER may stand before "target", read 2026-11-29 (2
            // of 2 reviewed tagged): Temporal Tribulation's "Exile two target
            // permanents you control. Return those cards … at the beginning of
            // the next end step" and Gone Fishing's "Exile two target creatures
            // and/or lands you control, then return them" (Ghostly Flicker
            // follows, unreviewed).
            // The type may be hyphenated, "target non-Pilot creature you control"
            // (Skycoach Conductor's All Aboard, Restoration Angel; read 2026-12-23).
            @"exile (?:up to \w+ |x |any number of |another |(?:one|two|three|four|five) )?(?:other )?target [\w ,-]{0,30}?(?:creatures?|permanents?)(?:,? [\w /]{0,20})? you (?:control|own)\b[\s\S]{0,120}?\b(?:return|cloak)"
            // …and ANYBODY'S, returned on the spot (Planar Incision's "Exile
            // target artifact or creature, then return it to the battlefield
            // under its owner's control", read 2026-11-05): the same save as
            // the until-the-next-end-step blink of anybody's creature above
            // (Twining Twins, Parting Gust), at the same instant speed that
            // HeldUp asks of it. 1 of 1 reviewed tagged; Eldrazi Confluence's
            // mode (an instant tagged Tokens and Removal on 2026-09-12, before
            // the blink ruling of 09-28) is the one reviewed card it moves
            // against its hand tag.
            + @"|exile (?:up to \w+ |another )?(?:other )?target [\w ]{0,40}?(?:creature|artifact|enchantment|permanent), then return (?:it|that card) to the battlefield"
            // The return may open the first row of a d20 TABLE on the next line
            // (Lae'zel's Acrobatics' "Exile all nontoken creatures you control,
            // then roll a d20. / 1—9 | Return those cards", 2026-10-24, 1 of 1
            // reviewed tagged). A reading of the 2026-09-28 blink ruling.
            + @"|exile (?:any number of|each|all) [\w ,-]{0,30}creatures? you control[^\n]{0,120}(?:\n\d+[—–-]\d+ \| )?\b(?:return|cloak)"
            // …and your own held "until this creature leaves the battlefield",
            // the return left to the card's own death, read 2026-11-12: Phantom
            // Steed's flash entry (Tokens and Protection by hand, 1 of 1 with
            // flash; Mardu Siegebreaker, the same entry at sorcery speed, is
            // untagged, which HeldUp keeps).
            + @"|exile another target creature you control until this \w+ leaves the battlefield"
            // Not a target only an OPPONENT controls: nothing of yours is saved (Mystifying Maze).
            + @"|exile (?:up to \w+ |x |another )?(?:other )?target " + NotOnlyTheirs + @"[\w ,/]{0,40}\.[^.\n]{0,60}\breturn (?:it|that card|the exiled cards?|those cards)"
            + @"[^.\n]{0,80}at the beginning of the next end step"
            // …and the same with the clock first: "At the beginning of the next
            // end step, return that card" (Phelia, ruled 2026-09-29).
            + @"|exile (?:up to \w+ |x |another )?(?:other )?target " + NotOnlyTheirs + @"[\w ,/]{0,40}\. at the beginning of the next end step, return (?:it|that card|the exiled cards?|those cards)"
            // The type may come as a pair, read 2026-11-29 under the flash-unsummon
            // ruling of 2026-09-29: Rescue, Pepper Potts's flash "return up to one
            // other target artifact or creature you control to its owner's hand"
            // (Protection by hand; a flash creature returning your own creature or
            // artifact is tagged on 6 of 6 reviewed cards). The pair may be two
            // colours too, Fleetfoot Panther's flash "return a green or white
            // creature you control" (unreviewed), the shape of Whitemane Lion's.
            // ANY NUMBER of them, and this creature WITH one, read 2026-12-08
            // (Protection alone by hand, 1 of 1
            // each, no unreviewed card): Scapegoat's instant "Return any number
            // of target creatures you control to their owner's hand" and Wizard
            // Mentor's "{T}: Return this creature and target creature you
            // control to their owner's hand".
            // ALL of them too, read 2026-12-19 under the same instant-speed
            // unsummon (Part the Veil, an instant: "Return all creatures you
            // control to their owner's hand", Protection by hand 12-18; 1 of 1
            // reviewed, and no other card of the store returns "all"/"each"/
            // "every" creature or permanent you control to the hand).
            + @"|(?<!additional cost to cast this spell, )\breturn (?:up to one |another |an? |all |any number of |this creature and )?(?:other )?(?:target )?(?:\w+ (?:or|and/or) (?:\w+ )?)?(?:nonland )?(?:permanent|creature)s? you control to (?:its|their) owner'?s? hands?(?!:)"
            // …and one of YOURS together with one of THEIRS, ruled 2026-12-24 (Aether Tradewinds,
            // Rite of Undoing): Bounce for theirs, a save for yours.
            + @"|\breturn target (?:nonland )?(?:permanent|creature) you control and target (?:nonland )?(?:permanent|creature) you don't control to their owners' hands"
            // …and EACH PLAYER returning one, yours chosen by you, read the same
            // day: Curfew's instant "Each player returns a creature they control
            // to its owner's hand" (Bounce and Protection by hand, 1 of 1). A
            // PERMANENT so is not read (Words of Wind, unreviewed, on a draw).
            + @"|\beach player returns a creature they control to its owner's hand"
            // …and the creatures you OWN chosen as targets and returned to your hand,
            // read 2026-12-12 (The Eagles Are Coming!, an instant: "Choose target
            // creature you own. If this spell was kicked, instead choose any number
            // of target creatures you own. Return each chosen creature to your
            // hand", Tokens and Protection by hand, 1 of 1; no other card words it
            // so). The unsummon of your own at instant speed of 2026-09-29.
            + @"|\btarget creatures? you own\.\s*return each chosen creature to your hand"
            // …and the plain one, read 2026-12-19 under the same ruling (Saving
            // Grasp, an instant: "Return target creature you own to your hand",
            // Protection by hand 12-17; 1 of 1 reviewed, no other card says it).
            + @"|\breturn target creature you own to your hand\b"
            // …and an unsummon of your own set off by the permanent BECOMING
            // THE TARGET of an opponent's spell or ability, a response by
            // construction (ReactiveTrigger): Cloud Cover's "Whenever another
            // permanent you control becomes the target of a spell or ability an
            // opponent controls, you may return that permanent to its owner's
            // hand" (Protection by hand 12-17, 1 of 1). Cowardice's "Whenever a
            // creature becomes the target of a spell or ability, return that
            // creature" (untagged 12-09) names no "you control" and is anybody's,
            // so it does not fit.
            + @"|\bwhenever (?:another |a )?(?:permanent|creature) you control becomes the target of a spell or ability an opponent controls, you may return that (?:permanent|creature) to its owner's hand"
            // …and a BOARD exiled and brought back at the next end step by an
            // activation, "anybody's until the next end step" of the blink
            // ruling (Planar Guide's "{3}{W}, Exile this creature: Exile all
            // creatures. At the beginning of the next end step, return those
            // cards to the battlefield under their owners' control", Protection
            // by hand 12-15, 1 of 1; Wipe.md reads the same board as no sweep).
            + @"|\bexile all creatures\.\s*at the beginning of the next end step, return those cards to the battlefield"
            // …and an exile its CONTROLLER may accept, marked with a counter and
            // brought back by a second activation, the way Safe Haven's is
            // (Livio, Oathsworn Sentinel's aegis counters, 2026-10-24, 1 of 1
            // reviewed tagged; the six other cards that "exile it with a …
            // counter", all unreviewed, exile from a graveyard or by suspend,
            // and none is read).
            + @"|\bits controller may exile it with an? [\w-]+ counters? on it\b[\s\S]{0,80}?\breturn all exiled cards with"
            + @"|you may airbend that creature"
            // …and airbending YOUR OWN outright, ruled 2026-09-29 ("su di te è
            // protection"): Airbender's Reversal, Appa, Steadfast Guardian.
            + @"|(?<!\bto )\bairbend [^.\n]{0,50}\byou control\b");

        // A SHIELD COUNTER put on something is Protection (Protection Magic).
        private static readonly Regex ShieldCounterOnSomebody = Rx(
            @"shield counters? on (?:each of )?(?:up to \w+ )?(?:another |other )?(?:target|each|a creature|any number)");

        // Two shapes the hand tags were already giving the tag, read the same
        // day: a creature handed "when this creature dies, RETURN IT to the
        // battlefield" (Presumed Dead, Vincent's Limit Break), and damage bound
        // for a creature REDIRECTED — to you (Blood of the Martyr), to its
        // source's controller (Reflect Damage, Reverberation) or to a martyr
        // (Martyrdom). Redirection that only spares YOU is Pacify's, like the
        // player-only prevention above (Kjeldoran Royal Guard).
        // The return from death may also come back from EXILE and go to the
        // HAND, read 2026-10-24 under the same ruling: Ashnod's Intervention, an
        // instant, hands target creature "When this creature dies or is put into
        // exile from the battlefield, return it to its owner's hand" (1 of 1
        // reviewed tagged; a granted "when this creature dies, return it" is
        // tagged on 5 of 6 reviewed cards, the sixth Perigee Beckoner's, on an
        // enters trigger that is not held up).
        // A keyword may be granted beside it (Return to Action's "gains
        // lifelink and \"When this creature dies, return it …\"", Protection by
        // hand, read 2026-10-30; 6 of 7 with Perigee Beckoner).
        private static readonly Regex SavesFromDeathOrDamage = Rx(
            @"gains? (?:[\w ,]{1,40} and )?""when this creature dies(?: or is put into exile from the battlefield)?, return it to (?:the battlefield|its owner's hand)"
            // …and the same return left on a TARGET without quotes, read
            // 2026-12-23 (Dr. Leonard "Bones" McCoy's flash entry).
            + @"|\btarget creature\. when it dies this turn, return that card to the battlefield"
            + @"|damage would be dealt to (?:any|target|each) creature[^.\n]{0,40}dealt to you instead"
            + @"|that damage is dealt to (?:that source's|that spell's) controller instead"
            + @"|is dealt to that spell's controller instead"
            + @"|damage that would be dealt to target creature[^.\n]{0,60}is dealt to this creature instead"
            // …and to ANOTHER TARGET creature, or to you, said "damage THAT would
            // be dealt", read 2026-12-08: Kor
            // Chant's "All damage that would be dealt this turn to target
            // creature you control by a source of your choice is dealt to another
            // target creature instead" (Removal and Protection by hand, 1 of 1).
            // Unreviewed, reached: Kor Dirge, Razia, Boros Archangel, Carom, and
            // Sivvi's Valor's "is dealt to you instead", Blood of the Martyr's
            // save in the other word order. Not the en-Kor's "dealt to THIS
            // creature … is dealt to target creature you control", a self-shield
            // (0 of 5 reviewed tagged), which says "this creature" first.
            + @"|damage that would be dealt (?:this turn )?to target creature(?: you control)?[^.\n]{0,40}is dealt to (?:you|another target creature) instead"
            // …the target and the new recipient both a creature, a planeswalker
            // or a player, read 2026-12-19 under the same ruling: Captain's
            // Maneuver's "The next X damage that would be dealt to target
            // creature, planeswalker, or player this turn is dealt to another
            // target creature, planeswalker, or player instead" (Removal,
            // Protection and Burn by hand 12-15, 1 of 1; the other cards that
            // say "another target" are all tagged already).
            + @"|damage that would be dealt to target creature, planeswalker, or player this turn is dealt to another target creature, planeswalker, or player instead"
            // …and a creature NARROWED by one word, sent to you or to the card,
            // ruled 2026-12-19: Vassal's Duty's "target legendary creature you
            // control … is dealt to you instead" (untagged 12-18, "leggendaria non è
            // una tribù") and Daughter of Autumn's "target white creature … is dealt
            // to Daughter of Autumn instead" (untagged 09-05, before the 2026-09-28
            // redirection to a martyr, handed back). The only 2 cards written so.
            + @"|damage that would be dealt to target (?!creature\b)\w+ creature(?: you control)? this turn is dealt to (?!another\b)[\w ,'-]{1,40}? instead"
            // PERSIST and UNDYING handed to a creature are the return from death
            // of Presumed Dead, read 2026-12-19 under that ruling (Protection.md,
            // Returns from death: "A RETURN FROM DEATH handed to a creature";
            // "persist or undying handed to the area" is already read): Rhys, the
            // Evermore's "another target creature you control gains persist until
            // end of turn" on a flash creature and Cauldron of Souls' "each of
            // those creatures gains persist" on an activation, Protection by hand
            // (2 of 2 reviewed). The 3 untagged reviewed cards that grant it
            // say none of this: Endling's "this creature gains undying" is a
            // self-shield, Dusk Legion Sergeant's "each nontoken Vampire creature
            // you control gains persist" is a tribe, and Haunted One's quoted
            // trigger gives it to creatures that share a type. The type of the
            // target may not be capitalised (a tribe is), which the inline
            // case-sensitive group asks. Reaches Antler Skulkin, Cauldron Haze
            // and Undying Evil, unreviewed. HeldUp asks the rest.
            + @"|\btarget (?-i:(?![A-Z]))(?:[\w-]+ ){0,2}creatures?(?: you control)? gains? (?:persist|undying)\b"
            + @"|\beach of those creatures gains? (?:persist|undying)\b");

        // UMBRA ARMOR (and its older name) on an Aura cast in response is a
        // shield for the enchanted creature: Dog Umbra has flash and is tagged,
        // Lion Umbra has none and is not.
        private static readonly Regex UmbraArmor = Rx(@"\b(?:umbra|totem) armor\b");

        // An ARTIFACT phased out is saved like a creature is (Vision Charm), but
        // is not the Pacify that phasing out a creature also is.
        private static readonly Regex PhasesAnArtifactOut = Rx(@"target [\w ,]{0,35}artifact[\w ,]{0,25} phases out(?![^\n]{0,20}until)");

        // Two more wordings of the 2026-09-22 phasing ruling, read 2026-10-24
        // for Protection alone: target creatures in the PLURAL (March of
        // Swirling Mist's "Up to X target creatures phase out"), and a target
        // PERMANENT, which is a creature or an artifact (Unite the Coalition's
        // "Target permanent phases out"); 2 of 2 reviewed cards tagged each. It
        // also reads the plural targets YOU CONTROL (Clever Concealment,
        // Guardian of Faith), which PhasesYourPermanentsOut used to.
        // Kept out of PhasesSomethingOut, which Pacify also reads: Gallifrey
        // Falls' plural YOU CONTROL is not Pacify, and the whole plural folded
        // in took Pacify from 6 wrong to 10 (2026-10-24). March, ruled Pacify
        // on 2026-10-25, is read there by a narrower alternative of its own,
        // and Unite the Coalition's target permanent, Pacify since 2026-11-24,
        // by one in the Pacify table. A permanent that "can't phase
        // in" for as long as something holds it is the O-ring shape the
        // "until" guard keeps out (The Pandorica, The Phasing of Zhalfir — 0
        // of 2 tagged Protection).
        //
        // …and the creature named in the sentence before, called "it": Slip Out
        // the Back's "Put a +1/+1 counter on target creature. It phases out."
        // (Protection alone by hand, 2026-11-03; the one card in the store
        // written this way, 1 of 1). Read for Protection only, as the plural
        // is: nobody puts a counter on a creature to take it out of the game,
        // so it is yours (a Pacify would need a use on theirs). The "until" and
        // "can't phase in" guards are the same, so The Moment's "It phases out
        // until The Moment leaves" (Wipe) and The Pandorica stay out.
        private static readonly Regex PhasesOthersOut = Rx(
            @"target [\w ,]{0,35}(?:creatures|permanents?)[\w ,]{0,25} phases? out(?![^\n]{0,20}until)(?![^\n]{0,25}\bcan'?t phase in)"
            + @"|target [\w ,]{0,35}creature[^.\n]{0,60}\. it phases out(?![^\n]{0,20}until)(?![^\n]{0,25}\bcan'?t phase in)");

        private static readonly Regex ShieldForATribe = new(
            ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + NotATribe + NotACardType
            + @"[A-Z][\w']+s?(?: and [A-Z][\w']+s?)? (?:you control )?gains?\b[^.\n]*"
            + @"|[Cc]reature tokens you control gains?\b[^.\n]*"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+ gains?\b[^.\n]*"
            // …and the creature SPELL of one tribe that "enters with … and gains
            // hexproof" (Jade Orb of Dragonkind's Dragon, 2026-10-14), the shield
            // Torgal's counter is to Buff. Hexproof's reminder goes with it,
            // since it says "can't be the target".
            + @"|\bcast an? " + NotATribe + @"[A-Z][\w']+ creature spell, it\b[^.\n]*\.?(?:\s*\([^)\n]*\))?",
            RegexOptions.CultureInvariant);

        // …and the same tribe in the PREVENTION vocabulary, which the two-
        // vocabularies ruling of 2026-09-15 made equal to the keyword one, so the
        // tribal ruling above reaches it unchanged: Rescue Retriever's flash
        // "prevent all damage that would be dealt to other attacking Soldiers you
        // control" and Goldbug's attacking Humans, 0 of 2 reviewed cards tagged
        // (2026-10-24). Blanked from what PreventsDamageForSomebodyElse reads.
        // Case-SENSITIVE: the type is what is capitalised.
        private static readonly Regex PreventsForATribe = new(
            @"[Pp]revent [^.\n]{0,40}damage that would be dealt (?:this turn )?to (?:other |each |target )?"
            + StateBeforeATribe + @"(?:other )?" + NotATribe + NotACardType
            + @"[A-Z][\w']+s?(?: creatures?)? you control\b[^.\n]*",
            RegexOptions.CultureInvariant);

        // …and TAKING a shield away is the opposite of this tag: Nowhere to Run,
        // Spectacular Pileup and Autumn Willow name hexproof, indestructible and
        // shroud only to switch them off. 0 of 5 reviewed cards tagged. The
        // singular verb joined on 2026-09-29, when the human took Protection off
        // Rebel Salvo ("That permanent LOSES indestructible until end of turn").
        private static readonly Regex TakesAShieldAway = Rx(
            @"[^.\n]*\b(?:loses? (?:all abilities and )?(?:hexproof|indestructible|protection|shroud)"
            + @"|as though (?:they|it) didn'?t have (?:hexproof|shroud)|ward abilities of)[^.\n]*");

        // A STATIC shield over an AREA is Protection even though nothing is held
        // up, ruled 2026-09-29: "le protezioni statiche ad area (es. incantesimi
        // che proteggono gli altri permanenti) mettiamole Protection, quelle
        // condizionate no". An area is a group of your permanents named by card
        // type or colour — Restricted Office's "other permanents you control have
        // hexproof", The Walls of Ba Sing Se's indestructible, Righteous War's
        // white creatures — a targeting ban on everybody (Dense Foliage), static
        // prevention for creatures (Inner Sanctum, Crystal Barricade, Bubble
        // Matrix), and damage to you and your permanents redirected to one
        // (Ancient Adamantoise). NOT an Aura's or an Equipment's creature, which
        // is one creature and not an area (0 of 18 tagged), nor a creature TYPE
        // (the tribal reading above), nor a CONDITION — tapped or untapped, with
        // a counter on it, during your turn, as long as (Innkeeper's Talent,
        // Cathedral Acolyte, Saryth, The Seriema).
        // Protection from a creature TYPE over the area is not this tag either,
        // ruled 2026-10-25 ("veto"): Gor Muldrak's "You and permanents you
        // control have protection from Salamanders", the very tokens it hands
        // its opponents, like Lord of the Nazgûl's Ring-bearers and Haytham
        // Kenway's Assassins — 0 of 3 reviewed cards tagged, and no unreviewed
        // one proposed. Blanked first (ProtectionFromAType).
        private static readonly Regex AreaShield = Rx(
            @"^(?:[^.\n]{0,60}\b)?(?:(?:non\w+|white|blue|black|red|green|colorless|multicolored|artifact|enchantment|legendary|other) )*"
            + @"(?:creatures|permanents|artifacts|lands|enchantments|planeswalkers) you control (?:have|has)\b[^.\n]{0,60}"
            + @"\b(?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^each (?:other )?creature you control has\b[^.\n]{0,40}\b(?:hexproof|shroud|indestructible|protection from|ward)"
            // …and ALL creatures, yours among them, read 2026-12-08: Absolute
            // Grace's "All creatures have protection from black" and Absolute
            // Law's red, Protection alone by hand, the area of everybody that Dense Foliage's targeting ban
            // already is. 4 of 4 reviewed cards that hand all creatures a
            // shield are tagged (Smoke Bomb and Everybody Lives!, held up, were
            // already read); no unreviewed card says it.
            + @"|^(?:all )?creatures (?:have|has)\b[^.\n]{0,60}\b(?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^(?:creatures|permanents) can'?t be the targets? of"
            // …and the creatures of a type CHOSEN as the card enters, anybody's:
            // Steely Resolve's "As this enchantment enters, choose a creature
            // type. Creatures of the chosen type have shroud" (Protection by hand
            // 12-17, 1 of 1). Read 2026-12-19 under two rulings: a type chosen as
            // the card enters is no tribe, for every tag (Buff.md, 2026-10-30), and
            // all creatures shielded, yours among them, is an area
            // (Protection.md, Areas, 2026-12-08). Counted broad, "of the chosen
            // type" followed by a shield: 2 tagged (this one and And They Shall
            // Know No Fear's indestructible, read already) and Deification's
            // "Planeswalkers you control of the chosen type have hexproof",
            // untagged 10-06 and ruled Protection 2026-12-19 (a planeswalker type
            // is no tribe either). Cover of Darkness's chosen type carries fear,
            // no shield.
            + @"|^creatures of the chosen type (?:have|gain) (?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^planeswalkers you control of the chosen type have (?:hexproof|shroud|indestructible|protection from|ward)"
            + @"|^prevent all (?:noncombat |combat )?damage that would be dealt to (?:other )?(?:creatures|permanents)\b"
            + @"|damage that would be dealt to you and other permanents you control is dealt to this creature instead"
            // …and the static prevention with you BESIDE your permanents, read
            // 2026-12-13 under the area ruling ("with you beside your permanents
            // too", Protection.md, Areas): Blessed Sanctuary's "Prevent all
            // noncombat damage that would be dealt to you and creatures you
            // control" and The Wanderer's "…you and other permanents you
            // control", both untagged by hand before the ruling; Gideon's
            // Intervention, unreviewed, says it for sources with a chosen name.
            // "This turn" anywhere in the sentence keeps it out: that is a fog
            // cast once, which Protection.md leaves for a ruling (Eerie
            // Interference, reviewed untagged; Safe Passage, Endure and
            // Channel Harm unreviewed; You Look Upon the Tarrasque's mode is
            // held up and tagged already).
            + @"|^prevent all (?:noncombat |combat )?damage that would be dealt to you and (?:other )?(?:creatures|permanents) you control\b(?![^.\n]*\bthis turn\b)"
            // …and WARD over the same area written out in full, read 2026-10-24
            // under the same ruling: Parnesse, the Subtle Brush's "Whenever you
            // or a permanent you control becomes the target of a spell or
            // ability an opponent controls, counter that spell or ability unless
            // that player pays 4 life" (1 of 1 reviewed, tagged).
            + @"|^whenever (?:you or )?(?:a|another) (?:permanent|creature) you control becomes the target of a spell or ability an opponent controls, counter that spell or ability"
            // …and a TAX on the spells that target them, ward by another name,
            // ruled 2026-11-24 (Callaphe, Beloved of the Sea: "Creatures and
            // enchantments you control have 'Spells your opponents cast that
            // target this permanent cost {1} more to cast'", Protection by
            // hand). Only over a GROUP of yours: the one creature taxing spells
            // aimed at ITSELF (Charix, Boreal Elemental, Pursued Whale, 0 of 3
            // reviewed tagged) and the tax on "one or more commanders" (Esior)
            // stay out. Jubilant Skybonder, flyers only, is reached.
            + @"|^(?:(?:creatures|permanents|artifacts|enchantments)(?: and )?)+ you control(?: with \w+)? have ""spells your opponents cast that target this (?:creature|permanent) cost \{\d+\} more to cast",
            RegexOptions.Multiline);

        // A RETURN FROM DEATH over an area of your creatures is the static shield
        // above, RULED 2026-11-10 (Protection.md, Returns from death; "ci sta e così
        // rimuoviamo eccezioni alla regola"), overturning 2026-10-25's "a death trigger that
        // returns your creature is no save": Valkyrie's Call's "Whenever a
        // nontoken, non-Angel creature you control dies, return that card to the
        // battlefield", named; and persist or undying handed to the same area
        // (Isilu's "Each other nontoken creature you control has persist",
        // Mikaeus). Its own shape because the area sits in the TRIGGER, and the
        // return's rider ("with a +1/+1 counter on it") is no condition. A
        // condition keeps it out by not fitting, as it does an area shield: a
        // counter on the creature (Marchesa), a budget the card spends
        // (Magnanimous Magistrate's "if its mana value was 1 or greater, you may
        // remove that many reprieve counters"), one TRIBE (Thunderbolts
        // Conspiracy's Villains), a creature you do not own (Edea), or the one an
        // Equipment is on (Resurrection Orb).
        // RULED the same evening ("Yarus non è protection. Yedora, Grave Gardener
        // neanche"): only FACE-DOWN creatures is a condition (Yarus, named, out
        // again), and a return FACE DOWN brings back something else, not the
        // creature (Yedora's "face down … It's a Forest land", Missy's 2/2).
        private static readonly Regex AreaReturnsFromDeath = Rx(
            @"^whenever (?:[^,.\n]{1,40} or )?(?:a|another) (?:(?:nontoken|non-[\w']+),? )*creature you control (?:without \w+ )?dies, (?:you may )?return (?:it|that card) to the battlefield(?! face down)"
            + @"|^(?:each )?(?:other )?(?:(?:nontoken|non-[\w']+) )*creatures? you control (?:get [^.\n]{1,20} and )?(?:have|has) (?:persist|undying)\b"
            // …and EVERY creature returned to its OWNER, yours among them, read
            // 2026-12-08: Lifeline's "Whenever a creature dies, if another
            // creature is on the battlefield, return the first card to the
            // battlefield under its owner's control at the beginning of the next
            // end step" (Protection alone by hand, 1 of 1; no unreviewed card), the
            // area of everybody read for Absolute Grace the same day. Its board
            // check is the card's one condition and is read by name. Not Missy's,
            // which takes anybody's under YOUR control and face down (2026-11-10),
            // nor Dawn Evangel's Regrowth.
            + @"|^whenever a creature dies, (?:if another creature is on the battlefield, )?return (?:it|that card|the first card) to the battlefield under its owner's control"
            // …and a return to the HAND that costs mana, read 2026-12-12 (Sigil of the
            // New Dawn, "Whenever a creature is put into your graveyard from the
            // battlefield, you may pay {1}{W}. If you do, return that card to your
            // hand", Protection by hand, 1 of 1). The payment is a price and no
            // condition. Without the payment it is the same shield, ruled
            // 2026-12-13 ("Enduring Renewal +Protection"): Enduring Renewal's
            // "Whenever a creature is put into your graveyard from the battlefield,
            // return it to your hand" (untagged 09-04, before the ruling above);
            // and in other words the same day ("Sì, +Protection"): Liesa,
            // Forgotten Archangel's "Whenever another nontoken creature you
            // control dies, return that card to its owner's hand at the beginning
            // of the next end step" (untagged 11-13). 3 of 3 reviewed; Koll's "if
            // it was enchanted or equipped", Rienne's multicolored creature and
            // Ares' attacking creature are conditions and do not fit.
            // Decaying Soil's gives the line to the card "as long as" seven cards
            // are in the graveyard, and that threshold is no condition that
            // keeps the return out, ruled 2026-12-13 (Decaying
            // Soil kept as Protection against the recommendation). It is read as
            // the one wording of the card, quoted trigger included, and
            // "nontoken" joined with it: 1 of 1 reviewed (Decaying Soil, tagged
            // by hand), and no other card of the store says it. The broader
            // threshold line "as long as there are seven or more cards in your
            // graveyard, … has" fits 2 tagged and 9 untagged reviewed cards
            // (keyword grants to a creature): measured and not read.
            + @"|^(?:threshold — as long as there are seven or more cards in your graveyard, this enchantment has "")?whenever a (?:nontoken )?creature is put into your graveyard from the battlefield, (?:you may pay (?:\{[^}]+\})+\. if you do, )?return (?:it|that card) to your hand"
            + @"|^whenever (?:a|another) (?:nontoken )?creature you control dies, return (?:it|that card) to (?:your|its owner's) hand(?: at the beginning of the next end step)?",
            RegexOptions.Multiline);

        // DAMAGE LESSENED, always, for your creatures: Lashknife Barrier's "If a
        // source would deal damage to a creature you control, it deals that much
        // damage minus 1 to that creature instead" (Protection by hand 12-15, 1
        // of 1). Read 2026-12-19 as the static prevention over a group of your
        // permanents of 2026-09-29 (Protection.md, Areas: Inner Sanctum, Crystal
        // Barricade, Bubble Matrix). Its own shape, and not an AreaShield
        // alternative, because the sentence opens with "if" and ShieldCondition
        // would read the replacement effect's own word as a condition. The
        // damage of SPELLS lessened for every permanent and player is the area of
        // everybody, yours among them (Protection.md, Areas, 2026-12-08), ruled
        // 2026-12-19: Benevolent Unicorn's "If a spell would deal damage to a
        // permanent or player, it deals that much damage minus 1 to that permanent
        // or player instead" (untagged 09-08). With it the broad "deals that much
        // damage minus N" is 2 of 2 reviewed.
        private static readonly Regex AreaDamageReduced = Rx(
            @"^if a source would deal damage to a creature you control, it deals that much damage minus \d+ to that creature instead"
            + @"|^if a spell would deal damage to a permanent or player, it deals that much damage minus \d+ to that permanent or player instead",
            RegexOptions.Multiline);

        // …and a creature TYPE in front of "creatures" is a tribe, not an area
        // ("Human creatures you control" — Riders of Gavony, Sliver Hivelord).
        // Case-SENSITIVE: the type is what is capitalised.
        private static readonly Regex TribeInFrontOfTheArea = new(
            @"\b" + NotATribe + NotACardType + @"[A-Z][\w']+ creatures you control\b", RegexOptions.CultureInvariant);

        // A condition the card makes TRUE ITSELF as it enters is no condition,
        // ruled 2026-10-25: Dawnglade Regent makes you the monarch on entering,
        // so its "As long as you're the monarch, permanents you control have
        // hexproof" keeps Protection (1 of 1 reviewed; the initiative is read
        // the same way, on no card yet). Every other condition stands —
        // Bedrock Tortoise's "during your turn", K-9's "as long as K-9 is
        // untapped", Yuna and Zamriel, 0 of 4 tagged (measured 2026-10-25).
        private static readonly Regex ShieldCondition = Rx(
            @"\b(?:untapped|tapped|with (?:a|an|one or more) [\w+/-]+ counters? on|counters on them|during (?:your|each)"
            + @"|as long as|while|if)\b");

        private static readonly Regex CrownsYouOnEntering = Rx(
            @"\bwhen [^.\n]{0,40}\benters\b[^.\n]{0,40}, you (?:become the monarch|take the initiative)\b");

        private static readonly Regex TheCardsOwnCondition = Rx(
            @"\bas long as you(?:'re| are) the monarch\b|\bas long as you have the initiative\b");

        // Case-SENSITIVE: the type is what is capitalised ("protection from
        // red" is a colour, "protection from Salamanders" a tribe).
        private static readonly Regex ProtectionFromAType = new(
            @"\bprotection from [A-Z][\w'-]+", RegexOptions.CultureInvariant);

        // A shield for the PLAYER ALONE is neither this tag nor Pacify, ruled
        // 2026-09-29 ("nessuno dei due"): Absolute Virtue's "you have protection
        // from each of your opponents", Blossoming Calm's "you gain hexproof",
        // Gilded Light's shroud. The keyword has to follow "you" directly, so
        // "you AND permanents you control gain hexproof" (Veil of Summer, Dawn's
        // Truce) still shields the permanents, and "whenever you gain life,
        // target creature gains hexproof" is untouched. The reminder that follows
        // goes with it, because shroud's says "YOU can't be the targets"
        // (Gilded Light). Blanked with the tribal and taken-away shields in
        // Classify.
        private static readonly Regex ShieldForThePlayerAlone = Rx(
            @"[^.\n]*\byou (?:have|gain|get) (?:hexproof|shroud|protection)\b[^.\n]*\.?(?:\s*\([^)\n]*\))?");

        // …while phasing out EVERY permanent you control is a shield over an
        // area, held up in response: Teferi's Protection and Perch Protection
        // keep the tag through it, since their "you gain protection" does not
        // count.
        // Read again 2026-10-14 for the ones you CHOOSE: "any number of target
        // nonland permanents you control phase out" (Clever Concealment,
        // Gallifrey Falls // No More) and Ripples of Potential's "permanents you
        // control that had a counter put on them this way. Those permanents
        // phase out". Your own lands alone (Taniwha) are an upkeep cost.
        // The "any number of (other) target" form was taken out again on
        // 2026-10-24: PhasesOthersOut reads every plural target phased out
        // since, and dumping the store with and without it moved no card.
        // …and the phasing may be an option of the sentence after the targets,
        // read 2026-11-05: Change of Plans' "Each of X target creatures you
        // control connive. You may have any number of THEM phase out" (Filter
        // and Protection by hand, 1 of 1 in the store), a phase-out by choice
        // of your own like Clever Concealment's.
        private static readonly Regex PhasesYourPermanentsOut = Rx(
            @"\ball (?:nonland )?(?:permanents|creatures) you control phase out"
            + @"|\bpermanents you control\b[^.\n]{0,80}\. those permanents phase out"
            + @"|\btarget creatures you control\b[^.\n]{0,40}\. you may have (?:any number of |up to \w+ of )?them phase out"
            // …and the card itself WITH a creature of yours, read 2026-12-19 under
            // the phasing of your own (Protection.md, Blinks, unsummons and
            // phasing): U.S.S. Defiant's flash entry, "it and up to one target
            // creature you control phase out" (Protection by hand 12-17, 1 of 1;
            // no other card of the store says it). Here, not in PhasesOthersOut,
            // because HeldUp has to ask the flash of a card whose trigger is its
            // entry.
            + @"|\b(?:it|this \w+) and (?:up to \w+ )?(?:other )?target creatures? you control phase out");

        // BACKUP hands the abilities printed below it to the creature it lands
        // on, so a backup creature with flash and hexproof shields somebody else
        // in response (Saiba Cryptomancer, 2026-10-14).
        private static readonly Regex BackupGrantsAShield = Rx(
            @"\bbackup \d+\b[^\n]*\n(?:hexproof|indestructible|shroud|ward\b|protection from)");

        // A shield CHOSEN, then handed to the creatures you control: Linvala,
        // Shield of Sea Gate's "Sacrifice Linvala: Choose hexproof or
        // indestructible. Creatures you control gain that ability until end of
        // turn" (Protection by hand, ruled 2026-11-24, 1 of 1; no other card
        // words it so). The keyword and its beneficiary sit in two sentences,
        // so the keyword gate cannot see the second.
        private static readonly Regex ChosenShieldForYourCreatures = Rx(
            @"\bchoose (?:hexproof|indestructible|shroud)(?:,? (?:or )?(?:hexproof|indestructible|shroud))+\.\s*creatures you control gain that ability");

        // An Aura with FLASH that brings its creature back when it dies is held
        // up like a save in response, ruled 2026-11-24 (Minion's Return,
        // Reanimate and Protection by hand: "Flash. Enchant creature. When
        // enchanted creature dies, return that card to the battlefield under
        // your control"). The same Aura at sorcery speed is Reanimate alone
        // (False Demise, Necrogen Communion, Unholy Indenture): WithoutAWornShield
        // blanks it unless the card has flash. A return under its OWNER's
        // control is the same shield, ruled 2026-12-13 (Protection.md, Auras and
        // Equipment: "whatever control the return names"): Fungal Fortitude's
        // "return it to the battlefield tapped under its owner's control" and
        // Ferocity of the Hunt's, the only two cards of the store that say it
        // on a flash Aura (Buff by hand on Fungal Fortitude, and no card of the
        // store is Protection written so). "Tapped" joined with it. Aura
        // reanimations at sorcery speed say "under its owner's control" too
        // (Abduction, Steal by hand) and stay out as before:
        // WithoutAWornShield blanks them without flash.
        private static readonly Regex EnchantedCreatureComesBack = Rx(
            @"when enchanted creature dies, return (?:that card|it) to the battlefield(?: tapped)? under (?:your|its owner's) control");

        // A permanent that died THIS TURN brought back from your graveyard is a
        // save after the fact, when it can be held up (Samwise the Stouthearted's
        // flash, Gerrard's Hourglass Pendant's activation; 2026-10-14). Moira,
        // Urborg Haunt does it on entering at sorcery speed, and Lobelia from an
        // opponent's graveyard; neither is tagged.
        // A death TRIGGER that returns your creature is NOT here: over an area
        // with no condition it is AreaReturnsFromDeath (2026-11-10, Valkyrie's
        // Call), and with a condition it is out (Magnanimous Magistrate's
        // reprieve counters, Yarus's face-down creatures). The broad "dies …
        // return it to the battlefield" is tagged on 5 of 22, mostly a
        // creature's own return (Bogardan Phoenix, Nine-Lives Familiar) and an
        // Aura's reanimation (2026-10-24).
        // A return HELD UP for one creature that dies this turn is, ruled the
        // same day on Cryptek's "{1}{B}, {T}: Choose another target artifact
        // creature you control. When that creature dies this turn, return it
        // to the battlefield tapped", tagged by hand: 1 of 1 reviewed.
        // Reincarnation, which returns a creature card from that graveyard
        // instead, is not read.
        // Read 2026-11-12 under the ruling below, each the one reviewed card that
        // says it, Protection by hand: Sudden Salvation's "target permanent cards
        // IN GRAVEYARDS that were put there from the battlefield this turn",
        // returned under their owners' control (yours come back to you), and
        // Cosmic Intervention's "if a permanent you control would be put into a
        // graveyard from the battlefield this turn, exile it instead. Return it".
        private static readonly Regex ReturnsWhatDiedThisTurn = Rx(
            @"\bin your graveyard that (?:was|were) put there from the battlefield this turn\b"
            + @"|\bcards? in graveyards that (?:was|were) put there from the battlefield this turn\b"
            + @"|\bpermanents? you control would be put into a graveyard from the battlefield this turn, exile it instead\b"
            + @"|\bwhen (?:that|target) creature(?: other than this creature)? dies this turn, return (?:it|that card) to (?:the battlefield|its owner's hand)"
            // …and EACH PLAYER's, from their own graveyard, read 2026-12-12 (Second
            // Sunrise, an instant: "Each player returns to the battlefield all
            // artifact, creature, enchantment, and land cards in their graveyard
            // that were put there from the battlefield this turn", Protection by
            // hand, 1 of 1). Only this form of "put there from the battlefield this
            // turn": counted broad it is 9 tagged and 6 untagged reviewed, and the
            // six are an exile, lands, or a Reanimate from death (Cry of the
            // Carnarium, Lobelia Sackville-Baggins, Activated Sleeper, Moira,
            // Gerrard, Wreck Hunter), none of which says "each player returns".
            + @"|\beach player returns to the battlefield all [\w ,]{0,60}cards in their graveyard that (?:was|were) put there from the battlefield this turn\b");

        // The lines a Protection effect can be held up from without being an
        // instant or having flash: an ACTIVATED ability, a card turned FACE UP
        // (a special action, taken any time — Essence of Antiquity, Forum
        // Familiar), a trigger on something BECOMING THE TARGET (Monk Gyatso),
        // which is a response by construction, and CYCLING, which is an
        // activated ability from the hand (Agonasaur Rex). And a trigger on
        // casting a NONCREATURE or INSTANT spell, which you can do in response —
        // ruled 2026-09-29, "si possono usare instant quindi contano" (Kykar).
        private static readonly Regex ReactiveTrigger = Rx(
            @"\bwhen(?:ever)? [^,\n]{0,40}is turned face up|\bwhenever [^,\n]{0,60}becomes the target of"
            + @"|\bwhen(?:ever)? you cycle\b"
            + @"|\bwhenever you cast (?:or copy )?(?:a|an|your first|your second) (?:noncreature|instant)\b[^,\n]{0,40}spell");

        // Not a target instant or sorcery SPELL, which is no creature being
        // neutralised (Hidden Retreat, read 2026-12-08; see PreventFromChosenSource).
        private static readonly Regex PreventDealtBy = Rx(
            @"damage that would be dealt (?:to and dealt )?by(?! target instant or sorcery spell\b)");

        // The source-first wording has the same trap read the other way round:
        // Mercenaries' "the next time THIS CREATURE would deal damage to you,
        // prevent that damage" blunts the card's own drawback. Nothing is being
        // protected — the damage was never aimed at anything of yours.
        private static readonly Regex PreventsItsOwnDamage = Rx(
            @"th(?:is|e) (?:creature|permanent|artifact|enchantment|land) would deal damage");

        private static readonly Regex PreventsDamageToYouAlone = Rx(PreventsDamageToYouText);

        /// <summary>Whether the card prevents damage aimed at something other than
        /// itself — the prevention half of Protection. See the patterns above for
        /// why a fog, a self-shield and "damage dealt BY a creature" are all out.</summary>
        private static bool PreventsDamageForSomebodyElse(Card card, string text)
        {
            if (!PreventDamageTo.IsMatch(text) && !PreventFromChosenSource.IsMatch(text))
            {
                return false;
            }

            // A prevention aimed at the PLAYER ALONE is Pacify and not this,
            // ruled 2026-09-22. Nothing of yours is being saved — the attack
            // simply stops mattering, which is what a Propaganda does. Asked by
            // blanking it and seeing whether the card still shields anything:
            // Ultimate Magic: Holy hands your permanents indestructible on the
            // same line and keeps both tags, while Deep Wood, Shield of the
            // Ages and Thought Lash do nothing else and were realigned.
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

        /// <summary>"Prevent all combat damage that would be dealt to Diamond
        /// Weapon": an older card names itself where a modern one writes "this
        /// creature".</summary>
        private static bool PreventsForItselfByName(Card card)
        {
            string name = ShortName(card);
            if (name.Length == 0)
            {
                return false;
            }

            // A long name is also abbreviated to its first word in its own rules
            // text: Rasputin Dreamweaver writes "damage that would be dealt to
            // Rasputin". Checking the first word alone is safe because it is
            // matched immediately after "dealt to".
            int space = name.IndexOf(' ');
            string shortest = space > 0 ? name[..space] : name;

            string text = card.OracleText ?? string.Empty;
            int at = text.IndexOf("dealt to ", StringComparison.OrdinalIgnoreCase);
            return at >= 0 && text.AsSpan(at + 9).StartsWith(shortest, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Whether the card shields an AREA statically, with no condition
        /// in the sentence that does it. See AreaShield for the ruling.</summary>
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

                // The monarch the card makes you as it enters is no condition
                // (Dawnglade Regent, see ShieldCondition).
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

        /// <summary>Whether a Protection effect can be HELD UP: the card is cast
        /// in response, or the LINE carrying one of the pattern's matches is an
        /// activated ability or a reactive trigger (see ReactiveTrigger). Asked
        /// per line since 2026-09-28 — asked of the whole card, any unrelated
        /// activation vouched for a static shield: Flickering Ward's "{W}:
        /// return this Aura" for its protection from a colour, Paladin's Arms'
        /// equip cost for its ward. Reminder text is blanked first, because
        /// ward's own reminder says "whenever it becomes the target".
        /// <para>
        /// An activation limited to SORCERY SPEED does not hold anything up
        /// (see OnlyAsASorcery).
        /// </para></summary>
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

                // A modal BULLET belongs to the trigger or activation that
                // introduces it (Kykar's "whenever you cast a noncreature spell,
                // choose one — • exile another target creature you control"), so
                // the lines above it are read with it. Added 2026-09-29.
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

        /// <summary>The card's text with every shield an AURA or an EQUIPMENT
        /// gives the creature it is ON blanked out, unless the card itself comes
        /// in at instant speed. Ruled 2026-09-29 on the regeneration Auras —
        /// "quello non è protection: non è instant e non è ad area": Carapace,
        /// Thrull Retainer, The Brute and Regeneration say "Regenerate enchanted
        /// creature" behind a cost you can pay in response, but the Aura was put
        /// there at sorcery speed, which is the 2026-09-28 line ("niente auree o
        /// equip, salvo si possano usare a velocità istantanea") read to the
        /// end. A flash Aura still answers (Fae Flight, Shardmage's Rescue), and
        /// an ability the Aura hands its creature IN QUOTES shields somebody else
        /// and stays (Samite Blessing, Healer's Headdress).</summary>
        private static string WithoutAWornShield(Card card, string text)
        {
            string type = card.TypeLine ?? string.Empty;

            bool worn = type.Contains("Aura", StringComparison.Ordinal)
                || type.Contains("Equipment", StringComparison.Ordinal)
                || BecomesAnAura.IsMatch(text);

            return worn && !IsCastInResponse(card) ? ItsOwnCreature.Replace(text, " ") : text;
        }

        // A clause about the creature the card is on, stopped at a quote so that
        // an ability granted in quotes is left standing.
        private static readonly Regex ItsOwnCreature = Rx(@"[^.\n""]*\b(?:enchanted|equipped) creature\b[^.\n""]*");

        // A Licid is a creature until it becomes the Aura (Nurturing Licid), and
        // a creature that dies and comes back "as an Aura enchantment with
        // enchant creature you control" shields the creature it lands on, which
        // is the host and not a stranger: ruled 2026-11-24 on Bronzehide Lion,
        // Protection withheld ("{G}{W}: Enchanted creature gains indestructible"
        // is its host's, like any Aura's; 1 of 1 reviewed, untagged).
        private static readonly Regex BecomesAnAura = Rx(@"\bbecomes an aura\b|\bit's an aura enchantment with enchant\b");

        // A shield on a creature the same line DESTROYS at the next end step
        // saves nothing, ruled 2026-09-29 on Glyph of Destruction ("il muro viene
        // distrutto alla fine, non è una protezione"): its "prevent all damage
        // that would be dealt to it" buys one combat and the Wall is gone. The
        // whole line is blanked from what Protection reads. "Destroy or sacrifice
        // it at the beginning of the next end step" is on 15 reviewed cards and
        // none is Protection; Glyph was the one proposal it moves.
        private static readonly Regex ShieldForTheDoomed =
            Rx(@"^[^\n]*\b(?:destroy|sacrifice) (?:it|that creature) at the beginning of the next end step\b[^\n]*",
                RegexOptions.Multiline);

        // A shield whose recipient is chosen at SORCERY SPEED answers nothing.
        // First ruled for the BLINK on 2026-09-29: Lilysplash Mentor exiles
        // your own creature for {1}{G}{U} "Activate only as a sorcery", which is
        // a second enters trigger, and the human took its Protection off. Asked
        // of the blink alone until 2026-11-10, because a shield that lasts the
        // turn was held to cover it at sorcery speed (Endurance Bobblehead's
        // indestructible "until end of turn", ruled by name on 2026-09-25).
        // RULED 2026-11-10 under the definition (Protection.md, Held up): Bobblehead
        // loses the tag like Last Night Together, a sorcery whose indestructible
        // until end of turn is Buff alone, and so does every shield on such a
        // line (Burdened Stoneback, Daring Fiendbonder's indestructible counter).
        private static readonly Regex OnlyAsASorcery =
            Rx(@"activate (?:this ability )?only (?:as a sorcery|any time you could cast a sorcery)");
    }
}
