using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Removal"/>. The rulings are in
    /// docs/ontology/Removal.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Removal's two blind spots, added after the table because both need
        // to look at the whole card rather than one sentence.
        // A target that is a creature on the battlefield OR a card in a
        // graveyard (Savior of Ollenbock) is only half a graveyard target:
        // see BattlefieldOrGraveyard.
        // A shrink that takes toughness off one named creature. See the two
        // patterns in Combat.cs (ShrinksOneCreature, ShrinkCounters) for why the zero
        // and the single target both matter.
        // Late, so it can take the tag back off whatever granted it: a card
        // that can only answer what is already blocking it. See
        // OnlyWhatIsInCombatWithIt in Combat.cs; nothing else on these cards points outward.
        // …nor damage to the creature that attacks you. See
        // DamageToWhatAttacksYou; the card is asked again without it.
        // …and the same question asked of whose creature it is. Every aimed
        // clause on the card is read, and the tag only comes off when ALL of
        // them point at your own creature or at a graveyard — a card that
        // kills one of theirs and blinks one of yours keeps it. And the card
        // is asked again without those clauses, so a tag earned by DAMAGE
        // somewhere else stays: Immersturm blinks any creature and also
        // turns every creature that enters into a bite (2026-10-14).
        // …nor a SPELL whose damage waits on the next spells you cast. See
        // SpellDamageOnYourNextCasts; the card is asked again without it.
        // …nor the one-point ping of a token it makes. See TokenPing.
        // …nor a target limited to a creature TYPE. See
        // TargetLimitedToACreatureType; the card is asked again without it.
        // …nor damage that only another member of a TRIBE, or a spell of it,
        // turns on: it needs a tribal deck, for this tag as for Burn (ruled
        // 2026-12-20). See BurnOnATribe and BurnOnATribeCard.
        // …nor one that ends with the SAGA that made it, which is Pacify's
        // (it reads as Pacify through PacifyOutward). See ExileEndsWithTheSaga.
        // …nor an exile that comes back by SUSPEND, which is Bounce's. See
        // ExileWithTimeCounters.
        // …nor an exile that ends when the card UNTAPS: that is a tapper's
        // lock, Pacify's. See ExileEndsOnUntap.
        private static bool IsRemoval(Card card, string text)
        {
            bool removes = RemovalPatterns.Any(p => p.IsMatch(text)) || KillsAcrossAList(text)
                || DamageEqualTo.IsMatch(text) || ShrinksOneCreature.IsMatch(text) || ShrinkCounters.IsMatch(text);

            return removes
                && !OnlyWhatIsInCombatWithIt.IsMatch(text)
                && RemovesWithout(DamageToWhatAttacksYou, card, text)
                && (!OnlyAnswersNobody(text) || RemovesWithout(AimedAtACreature, card, text))
                && (card.MacroType != MacroType.Spell || RemovesWithout(SpellDamageOnYourNextCasts, card, text))
                && RemovesWithout(TokenPing, card, text)
                && RemovesWithout(TargetLimitedToACreatureType, card, text)
                && (!BurnsOnATribeItDoesNotMake(card, text) || RemovesWithout(BurnOnATribe, card, text))
                && RemovesWithout(BurnOnATribeCard, card, text)
                && RemovesWithout(ExileEndsOnUntap, card, text)
                && RemovesWithout(ExileEndsWithTheSaga, card, text)
                && RemovesWithout(ExileWithTimeCounters, card, text);
        }

        private static bool RemovesWithout(Regex clause, Card card, string text)
        {
            if (!clause.IsMatch(text))
            {
                return true;
            }

            string rest = clause.Replace(text, " ");
            return IsRemoval(new OneAbility(card, rest), rest);
        }

        private static bool KillsAcrossAList(string text) =>
            KillsAcrossCommas.IsMatch(HauntingACreature.Replace(text, " ")) && !ReturnsItToPlay.IsMatch(text)
            && !TargetsAGraveyard.IsMatch(BattlefieldOrGraveyard.Replace(text, "creature from the battlefield"));

        // Damage pointed at something is how most of the game kills a
        // creature, and reading it as Burn alone left 231 of 291 human-tagged
        // Removal cards untouched — by far the widest gap measured. Blaze and
        // Broadside Barrage answer a threat exactly the way Doom Blade does;
        // that the wording says "damage" rather than "destroy" is a detail of
        // the era a card was printed in, not a difference in what it does.
        //
        // "any target" is included deliberately, though it also covers a
        // player. The 2026-09-04 ruling drew the line at target CREATURE, but
        // measured against 3664 reviewed cards the human tags "deals X damage
        // to any target" as Removal in 68 of 75 cases, and the ruling was
        // widened to match that on 2026-09-11 rather than the other way round.
        //
        // Fight is the same act with the damage delegated to a creature you
        // already control, and an edict removes without ever saying "target".
        // The lookbehind is load-bearing in every one of these: NONCREATURE
        // ends in "creature", so "destroy target noncreature artifact"
        // (Gorilla Shaman, Joven) read as a kill. Same shape as tap/untap.
        private static readonly Regex[] RemovalPatterns =
        [
            // The exile filler may not cross a CARD: "exile target card
            // from a graveyard and put an oil counter on this creature"
            // (Armored Scrapgorger) found its creature at the far end.
            // A hyphen may stand in the list, 2026-11-24: Gelatinous Cube's
            // "exile target NON-OOZE creature an opponent controls" (Removal
            // by hand); the "non" keeps its hyphen when it is not a creature.
            // Nor may it stop on the card's OWN name, read 2026-11-29:
            // Deputy of Detention's "exile target nonland permanent … until
            // THIS CREATURE leaves the battlefield" is the O-Ring on any
            // permanent, RemovePermanent alone by hand (2026-11-06 ruling
            // on Minimus Containment, 99 of 101).
            Rx(@"exile target(?:(?! cards?\b)[\w -])*(?<!non)(?<!non-)(?<!\bthis )creature"),
            // THIS creature is never the victim of a "destroy target": Dwarven
            // Driller's "Destroy target land unless its controller has this
            // creature deal 2 damage to them" found its creature at the far end
            // (Burn and LandDestruction by hand 12-15, never Removal), read
            // 2026-12-19 with the rule of Goblin Vandal (Removal.md, "And this
            // creature assigns no combat damage names no victim"). Counted: of
            // the 12 reviewed cards that destroy or exile a target with "this
            // creature" after it, 6 are tagged and each names ANOTHER creature
            // as the victim (the O-rings' "until this creature leaves", "power
            // less than this creature's"), which this rule leaves alone; of the
            // 6 untagged, Dwarven Driller was the one that reached the tag by
            // this word alone.
            Rx(@"destroy target[\w ]*((?<!non)(?<!\bthis )creature|planeswalker)"),
            // A type list that closes on the planeswalker, and any number
            // of them, read 2026-11-12: Fracture's "destroy target
            // artifact, enchantment, or planeswalker" (Removal and
            // Disenchant by hand) and The Elderspell's "destroy any number
            // of target planeswalkers" (Removal by hand). 34 of 34 reviewed
            // cards that destroy a target planeswalker are Removal.
            Rx(@"destroy (?:any number of )?target (?:\w+, ){0,3}(?:(?:and|or|and/or) )?planeswalkers?\b"),
            // A colour that turns the answer into an exile, read
            // 2026-11-12 on Divine Smite ("Target creature or planeswalker
            // an opponent controls phases out. If that permanent is black,
            // exile it instead", Removal and Pacify by hand, the one
            // reviewed card written so).
            Rx(@"\bif (?:that|the) (?:permanent|creature) is (?:white|blue|black|red|green), (?:exile|destroy) it instead"),
            // A chosen target that the big creatures of yours all hit, read
            // 2026-11-12 on The Bears of Littjara's chapter III ("Choose up
            // to one target creature or planeswalker. Each creature with
            // power 4 or greater you control deals damage equal to its
            // power to that permanent", Removal by hand; Kamahl's Will, aimed at
            // any number of them, is Removal too, 2 of 2).
            Rx(@"\bchoose (?:up to one )?target creature(?: or planeswalker)?\. each creature [^.\n]{0,40}you control deals damage equal to its power to that (?:creature|permanent)"),
            // A creature STOLEN and sacrificed at the next end step is gone
            // from its owner for good, which is a kill, beside the Steal.
            // Ruled 2026-11-06 with the Burn definition ("Steal + Removal",
            // asked on Slave of Bolas and In Thrall to the Pit's kicker): the
            // attack is Act of Treason's and no Burn, the sacrifice is this.
            // The same steal worded with the timing FIRST, read 2026-12-19
            // (the human's tag of 12-17): Spinal Embrace's "Untap target
            // creature you don't control and gain control of it. … At the
            // beginning of the next end step, sacrifice it." (Removal and
            // Steal by hand; 1 of 1 reviewed, 0 of 0 unreviewed written so).
            // Counted broad, "gain control of target creature / it …
            // sacrifice": 2 of 2 reviewed tagged (Spinal Embrace, In Thrall
            // to the Pit), so the order of the words is all that was missing.
            Rx(@"\bgain control of target creature\b[^\n]{0,200}?\bsacrifice (?:it|that creature|the creature) at the beginning of the next end step"
                + @"|\bgain control of it\.[^\n]{0,200}?at the beginning of the next end step, sacrifice it\b"),
            // The AMOUNT is written as freely as the target: "half X damage,
            // rounded down" (Banshee), "X plus 1 damage" (Meteor Shower). And
            // "any target" has two more spellings — "any OTHER target"
            // (Self-Destruct) and "EACH OF X targets" (Firestorm).
            // "Each of UP TO two targets" too (Chandra, Hope's Beacon's −X),
            // read 2026-10-14.
            // The amount "FIVE TIMES X" (Crackle with Power's "deals five
            // times X damage to each of up to X targets", untagged by hand
            // 11-13) is Firestorm's damage to each of X targets, ruled
            // Removal and Burn 2026-12-13 (Removal.md, Burn.md); read
            // 2026-12-14, the only card with "times X damage" (0 unreviewed).
            Rx(@"deals? (?:half |\w+ times )?[\dX]+(?: plus \d+)? damage(?:, rounded (?:down|up),)? "
                + @"to (?:any (?:other )?target|that creature(?!'s)|each of (?:up to )?(?:[\dX]+|two|three) targets)"),
            // The SECOND half of a split shot, which has no "deals" of its
            // own: "4 damage to another target battle or opponent AND 1
            // damage to up to one target creature" (Invasion of Regatha).
            Rx(@"\band [\dX]+ damage to (?:up to one )?target [\w ]{0,20}(?<!non)creature"),
            // The damage rules could not read a QUALIFIED target — "damage to
            // target ATTACKING creature", "to target creature AN OPPONENT
            // CONTROLS" — which was 23 of the misses on its own, and the
            // amount is allowed to come after the target as well.
            // NB the qualifier deliberately cannot cross a COMMA. Letting it
            // reach "4 damage to target ATTACKING, BLOCKING, OR TAPPED
            // creature" (Sonar Strike) also lets it run past a sentence into
            // the next clause: measured 2026-09-19, two right for two wrong.
            // "Deals TWICE X damage to target creature" (Torch the Witness),
            // read 2026-10-16.
            // Not a target PLAYER and each creature they control, in one amount or two,
            // which is a sweep of one side, ruled 2026-12-24 (Chandra's Flame Wave).
            Rx(@"deals? (?:twice )?[\dX]+ damage to [\w ]{0,20}target (?!(?:player|opponent) and )[\w -]{0,28}(?<!non)creature"),
            // …and the ONE qualifier that does cross commas, spelled out
            // so the qualifier above need not: Sonar Strike's "4 damage
            // to target attacking, blocking, or tapped creature" (read
            // 2026-10-16).
            Rx(@"deals? [\dX]+ damage to target attacking, blocking, or tapped creature"),
            // Creatures NAMED by an earlier clause and hit as a group, read
            // 2026-10-16: Winter Blast's "Tap X target creatures. Winter
            // Blast deals 2 damage to each of those creatures with flying".
            // …and the ATTACKERS named the same way, read 2026-12-14 under the
            // ruling of 2026-12-13 (Removal.md, "aimed at attackers like
            // Desert and at 'each of those creatures' like Winter Blast"):
            // Choking Vines's "X target attacking creatures become blocked.
            // Choking Vines deals 1 damage to each of those creatures",
            // untagged by hand 09-08, the only card written so (0 unreviewed).
            Rx(@"\b(?:tap x target creatures|x target attacking creatures become blocked)\.[^\n]*deals? [\dX]+ damage to each of those creatures"),
            // "That much damage" is an amount too — Screaming Nemesis hands
            // back whatever it was dealt.
            // And at a target CREATURE, however the amount was reached —
            // "twice that much" for the lands discarded (Borborygmos and
            // Fblthp), the counters removed (Arcee, Sharpshooter), the
            // combat damage just dealt (The Sea Devils). Ruled 2026-10-14,
            // "Tutte Removal".
            Rx(@"deals? that much damage to any (?:other )?target"
                // "Deals THAT AMOUNT of damage to target creature that
                // player controls" (Fear of Burning Alive), read 2026-10-16.
                + @"|deals? (?:twice )?that (?:much|amount of) damage to target [\w ]{0,20}(?<!non)creature"
                // "It deals THAT damage to target creature INSTEAD" (Soltari
                // Guerrillas), read 2026-10-16.
                + @"|deals? that damage to target [\w ]{0,20}(?<!non)creature instead"
                // Damage REDIRECTED onto a target creature, read 2026-12-08:
                // Kor Chant's "All damage that would be dealt this turn
                // to target creature you control by a source of your choice is
                // dealt to another target creature instead" (Removal and
                // Protection by hand 12-06, the one reviewed card written so).
                // Not "dealt to THIS creature instead", the bodyguard that
                // takes the hit: the broad "dealt to … creature instead" is
                // tagged on Kor Chant alone, 1 of 11 reviewed (Veteran
                // Bodyguard, Martyrs of Korlis untagged).
                // …and when the destination is any of the three a damage
                // spell may name, read 2026-12-19: Captain's Maneuver's "The
                // next X damage that would be dealt to target creature,
                // planeswalker, or player this turn is dealt to another target
                // creature, planeswalker, or player instead" (Removal,
                // Protection and Burn by hand, answered 12-15; Removal.md,
                // "damage REDIRECTED onto another target creature"). Counted
                // broad, "is dealt to (another) target … instead": 4 tagged
                // (Kor Chant, Karona's Zealot, Zealous Inquisitor, Captain's
                // Maneuver) against 6 untagged, and the six send the damage to
                // "target creature YOU CONTROL" (the en-Kor cycle, General's
                // Regalia), which stays on your side; so only the creature and
                // the full three-way list are written.
                + @"|\bis dealt to (?:another )?target creature(?:, planeswalker, or player)? instead"),
            Rx(@"deals damage to [\w ]{0,20}target [\w -]{0,28}(?<!non)creature equal to"),
            // A target CHOSEN first and hit after, read 2026-10-16:
            // "Choose target creature or planeswalker. … deals that much
            // damage to that permanent" (Galvanic Discharge).
            // …and "deals 3 damage TO IT" (Grisly Sigil), read 2026-10-27.
            Rx(@"choose target creature or planeswalker\.[^\n]*deals? (?:that much damage to that permanent|[\dX]+ damage to it\b)"),
            // …and ANY target chosen first, read 2026-12-20: Erratic
            // Explosion's "Choose any target. Reveal cards … deals damage
            // equal to that card's mana value to that permanent or player",
            // whose creature face this tag reads as Burn reads its player
            // face (BurnPatterns, the same words).
            Rx(@"\bchoose any target\b[^\n]{0,300}?\bdeals? damage\b[^.\n]{0,100}?\bto that permanent or player\b"),
            // An Aura that taxes the creature out of the game, read
            // 2026-10-16: Mana Chains' "Enchanted creature has
            // 'Cumulative upkeep {1}.'" (the one card written so). Paid in
            // LIFE it is the same Aura, ruled the same day ("Removal, no
            // Pacify"): Decomposition's "Cumulative upkeep—Pay 1 life"
            // was Burn and Pacify by hand and is now Burn and Removal:
            // the upkeep does not stop the creature attacking or
            // blocking, it only makes it cost until its controller lets
            // it go (reason restated 2026-12-13).
            // …and the one that hands it an EDICT every upkeep, read
            // 2026-11-29: Inevitable End's "Enchanted creature has 'At the
            // beginning of your upkeep, sacrifice a creature.'" (Removal
            // by hand, the one reviewed Aura written so). One player's
            // edict, so not the every-player edict of Wipe (2026-11-08).
            // …and the one that makes it pay its MANA COST every upkeep,
            // read 2026-12-08: Pendrell Flux's "Enchanted creature
            // has 'At the beginning of your upkeep, sacrifice this creature
            // unless you pay its mana cost.'" (Removal by hand 12-06, the one
            // card written so), Mana Chains' tax in another coin.
            Rx(@"enchanted creature has ""cumulative upkeep(?: \{|—pay \d+ life)"
                + @"|enchanted creature has ""at the beginning of your upkeep, sacrifice a creature\."""
                // …or discards a card every upkeep, read 2026-12-19: Coral Net's
                // "Enchanted creature has 'At the beginning of your upkeep,
                // sacrifice this creature unless you discard a card.'" (Removal
                // by hand 12-15), Pendrell Flux's tax in another coin
                // (Removal.md, "Auras and upkeeps"). Counted broad, the same
                // granted upkeep with any price: 2 of 2 reviewed Auras for a
                // CREATURE tagged (Coral Net, Pendrell Flux). Essence Leak's
                // "Enchant PERMANENT" with the same tax is not here: the Aura
                // for any permanent is RemovePermanent's (ruled 2026-12-19).
                + @"|enchanted creature has ""at the beginning of your upkeep, sacrifice this creature unless you (?:pay its mana cost|discard a card)\."""),
            // A fireball split between several things still kills one of them.
            // The amount may be "equal to" something, read 2026-10-27 (2 of
            // 2 reviewed: Captain America, First Avenger's Equipment's mana
            // value, Orca, Siege Demon's power).
            Rx(@"deals? (?:half )?[\dX]+(?: plus \d+)? damage divided "
                + @"(?:evenly, rounded down, |as you choose )?among"
                + @"|deals? damage equal to [^.\n]{0,80}? divided (?:evenly, rounded down, |as you choose )?among"),
            // A fight has to name what it fights. The bare word also appears
            // in the NAME of a mode — School Daze offers "Fight Crime", which
            // counters a spell and draws a card.
            // Not a target of one TRIBE, read 2026-11-12 on Sawblade
            // Slinger's "fights target Zombie an opponent controls"
            // (Disenchant alone by hand, the one reviewed card written so).
            Rx(@"\bfights? [\w ,'-]{0,30}target(?! (?-i:[A-Z])[a-z]+ (?:an opponent controls|you don't control))|\bfights? (?:each|it)\b"),
            // A fight with a creature CHOSEN first, read 2026-12-19 (Removal.md,
            // "Fights", the creature an opponent controls): Time to Feed's
            // "Choose target creature an opponent controls. … Target creature
            // you control fights that creature" (Removal by hand 12-17, 1 of 1
            // reviewed). Counted broad, "fight(s) that creature": 1 tagged, 1
            // untagged (Skophos Maze-Warden, whose fighter is any creature that
            // became the target of a Labyrinth ability, no target of the
            // card's own), so the rule is kept to the chosen opponent's
            // creature.
            Rx(@"\bchoose target creature an opponent controls\.[^\n]*\bfights that creature\b"),
            // Damage an Aura hands back to the creature it enchants, read
            // 2026-12-19: Guilty Conscience's "Whenever enchanted creature
            // deals damage, this Aura deals that much damage to that creature"
            // (Removal by hand 12-15, 1 of 1 reviewed written so; no ruling in
            // Removal.md, so the rule is as narrow as the card). Counted broad,
            // "deals that much damage to that / enchanted creature": 1 tagged
            // against 6 untagged (Backfire, Binding Agony, Justice and
            // Repercussion hit the creature's CONTROLLER; Mangara's Equity and
            // Tephraderm hit back what dealt damage to you or to the card),
            // hence the Aura that watches the enchanted creature's own damage.
            Rx(@"\bwhenever enchanted creature deals damage, this aura deals that much damage to that creature\."),
            // …and one that burns the creature every upkeep, read 2026-12-23
            // (Fatal Attraction). Not the damage dealt once as the Aura
            // enters: Tilonalli's Crown's 1 is the price of its pump.
            Rx(@"\bat the beginning of your upkeep, this aura deals \w+ damage to enchanted creature"),
            // A pump that SENTENCES the creature, read 2026-10-16: Blood
            // Frenzy's "Target attacking or blocking creature gets +4/+0
            // until end of turn. Destroy that creature at the beginning
            // of the next end step." The target is directly "creature
            // gets", so Mogg Cannon and Stone Giant ("target creature
            // YOU CONTROL gets …") stay out.
            Rx(@"target [\w -]{0,28}(?<!non)creature gets [+-][\dX]+/[+-][\dX]+ until end of turn\. destroy that creature at the beginning of the next end step"),
            // …and the shrink that KILLS only if the power runs out,
            // read 2026-10-16: Depressurize's "Target creature gets
            // -3/-0 until end of turn. Then if that creature's power
            // is 0 or less, destroy it." (-N/-0 alone is Pacify's.)
            Rx(@"target [\w -]{0,28}(?<!non)creature gets -[\dX]+/-0 until end of turn\. then if that creature's power is 0 or less, destroy it"),
            // …and a base TOUGHNESS of zero, which kills as the shrink to
            // zero does, read 2026-12-20: Multiply by Zero's "Target
            // creature has base power and toughness 0/0 until end of turn".
            Rx(@"target [\w -]{0,28}(?<!non)creature has base power and toughness \d+/0\b"),
            // An edict by STATISTIC, read 2026-10-16: Drop of Honey's "At
            // the beginning of your upkeep, destroy the creature with the
            // least power" kills whoever is smallest, every turn.
            // Exile is the same edict, and one of THEIR creatures picked
            // from "among creatures target opponent controls" (Fall of the
            // Impostor's chapter III, "Exile a creature with the greatest
            // power among creatures target opponent controls", Removal
            // and Buff by hand, read 2026-11-05, 1 of 1 reviewed).
            // DAMAGE is the same edict, read 2026-12-08: Purging
            // Scythe's "deals 2 damage to the creature with the least
            // toughness" every upkeep (Removal by hand 12-06; 4 of 4
            // reviewed "creature with the least" tagged).
            Rx(@"(?:destroy|exile) (?:the|a) creature with the (?:least|lowest|greatest|highest|most) (?:power|toughness)"
                + @"|deals? [\dX]+ damage to the creature with the (?:least|lowest|greatest|highest) (?:power|toughness)"),
            // Loyalty taken off a planeswalker of theirs is the same
            // answer to a planeswalker as damage is (the tag's own line,
            // "one creature OR PLANESWALKER"): Confront the Past's "Remove
            // twice X loyalty counters from target planeswalker an
            // opponent controls" (Removal and Reanimate by hand,
            // 2026-11-05; 1 of 1 reviewed, no other card is written so).
            Rx(@"remove (?:all|twice [\dX]|[\dX]) loyalty counters? from target planeswalker(?![^.\n]{0,20}\byou control)"),
            // The creature the table VOTES out, read 2026-10-16: Vault 11:
            // Voter's Dilemma's "destroy each creature with the most votes
            // or tied for most votes". Sail into the West's votes pick a
            // mode, not a victim, and stay out.
            Rx(@"destroy each creature with the most votes"),
            // A creature CHOSEN first and killed later, read 2026-10-16:
            // "Choose target creature with mana value 3 or less … Exile
            // the chosen creature" (Expel the Unworthy), "Choose any number
            // of target creatures with equal toughness. Destroy the chosen
            // creatures" (V.A.T.S.), and "each player chooses a creature
            // you don't control. Destroy the chosen creatures" (Sadistic
            // Shell Game). Not Plasma Caster, whose "chosen creature" is
            // only the one blocking its wearer.
            // Read 2026-10-27, one card
            // each, all tagged: "destroy the chosen PERMANENT" after
            // "choose target creature, planeswalker, or Vehicle" (Quag
            // Feast); one target per opponent hit "to each of the chosen
            // creatures" (Mega Flare); ONE creature each player chooses,
            // which is the edict of 2026-09-27 (The Horus Heresy — Call to
            // the Void's two each is Wipe by hand); and one creature per
            // opponent named by its power and "destroy those creatures"
            // (Highcliff Felidar, Removal and not Wipe by hand). The
            // per-opponent target hit "to each of THOSE creatures" is
            // Mega Flare's again, read 2026-11-29 (Shellshock's X
            // damage, Removal by hand, 2 of 2 with Mega Flare).
            // The chosen creature may close a list of what can be exiled,
            // read 2026-12-20: Cloak and Dagger's "exile a nonland card from
            // their hand or the chosen creature until Cloak and Dagger leave
            // the battlefield", the O-ring held by the card.
            Rx(@"choose (?:any number of )?target [\w ]{0,40}creatures?(?! that's)[^\n]*?(?:exile|destroy) (?:[^.\n]{0,40}? or )?the chosen (?:creature|permanent)s?"
                + @"|each player chooses a creature you don't control\. destroy the chosen creatures"
                + @"|choose up to one target creature that player controls\.[^\n]*? damage [^.\n]{0,80}?to each of (?:the chosen|those) creatures"
                + @"|each player chooses a creature\. destroy each creature chosen this way"
                + @"|for each opponent, choose a creature [^.\n]{0,80}\. destroy those creatures"
                // A creature of theirs you choose, killed on a coin flip,
                // read 2026-12-08: Mogg Assassin's "You choose target
                // creature an opponent controls, and that opponent chooses
                // target creature. Flip a coin. If you win the flip, destroy
                // the creature you chose." (Removal by hand 12-06, the one
                // card written so). The flip is a mode like any random one
                // (Umaro, 2026-10-16).
                + @"|you choose target creature an opponent controls\b[^\n]*? destroy the creature you chose"),
            // An edict, in every wording. "EACH PLAYER sacrifices A creature"
            // costs you one too, and was declined here until 2026-09-27, when
            // the hand tags were found split three to two between this and
            // Wipe on the identical sentence: ONE creature each is an edict,
            // ruled Removal (Fleshbag Marauder, Plaguecrafter, Tariff). Two or
            // more each is Wipe's. The edict can EXILE instead of sacrificing,
            // and then says "chooses … and exiles it": Sothera does it every
            // time one of yours dies, and the human ruled it Removal on
            // 2026-09-28 because it only ever lands on the opponents.
            // DEFENDING PLAYER is the same opponent named by the attack:
            // Witch-king's edict on every attack, tagged Removal by the
            // human on 2026-09-29. "UNLESS defending player sacrifices"
            // is the opponent's choice of a price (Ogre Marauder), not
            // an edict, and stays out.
            // Read 2026-10-14: the edict
            // that EXILES ("target opponent exiles a creature they
            // control" — Blot Out, Debt to the Kami), the one offered as
            // a VILLAINOUS CHOICE (Midnight Crusader Shuttle, The Dalek
            // Emperor), and the life-or-creature price EACH PLAYER pays
            // every turn (Bellowing Mauler, Removal and Burn by hand) —
            // of a creature alone, so Tomb of Annihilation's "a
            // creature, artifact, or land" stays out. MEASURED AND
            // DROPPED: keeping "exiles a creature CARD" out of the
            // exile edict — the one card it reaches (Valki's "for each
            // opponent, exile a creature card") is Removal by its back
            // face anyway.
            // RULED 2026-11-08 (Wipe, "Wipe da solo"): TWO or more
            // creatures, or half of them, from one side are Wipe's and not
            // this tag's, like two or more from every side since
            // 2026-09-27 — Jecht's "each opponent sacrifices two
            // creatures", Rush of Dread's half and Make an Example's pile
            // (read here 2026-10-16 and 2026-11-05) left this table.
            // A hyphen may stand in the type, 2026-11-24: Pharika's Spawn's
            // "each opponent sacrifices a NON-GORGON creature of their choice"
            // (Removal by hand).
            // EACH OTHER PLAYER is each opponent, read 2026-12-08:
            // Grave Pact's "Whenever a creature you control dies, each other
            // player sacrifices a creature of their choice" (Removal by hand
            // 12-06), Sothera's edict on the same trigger. On a TRIBE's death
            // the card sets off by itself it is the same edict, ruled the same
            // day ("Removal, restituita"): Rampage of the Valkyries' "Whenever
            // an Angel you control dies", untagged on 11-05, handed back.
            // The opponent who CHOOSES the victim and then sees it destroyed,
            // read the same day: Imperial Edict's "Target opponent chooses a
            // creature they control. Destroy that creature." (Removal by hand
            // 12-06; Wei Assassins, unreviewed, is written so too).
            Rx(@"(?:target player|target opponent|each opponent|each other player|(?<!unless )defending player)[\w ,]{0,30}(?:sacrifices?|exiles?) (?:a|an|one)[\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|each player sacrifices (?:a|an|one|the) [\w -]{0,25}(?<!non)(?<!non-)creature"
                // One permanent of EACH type, the creature among them (Catch // Release). A
                // choice between types closes with "or" and is no creature edict.
                + @"|each player sacrifices an? [\w-]+, a creature,(?![^.\n]*\bor\b)"
                // The creature further down the list of what each player loses (Smallpox).
                + @"|each player loses [^.\n]{1,60}, sacrifices a creature of their choice"
                + @"|(?:each|target) opponent chooses (?:a|an|one) [\w ,-]{0,30}creature they control and (?:exiles|sacrifices) it"
                + @"|(?:each|target) opponent chooses (?:a|an|one) [\w ,-]{0,30}creature they control\. (?:destroy|exile) that creature"
                // "THEY sacrifice" is the same villainous choice, read
                // 2026-11-29 (Damocles Base, Sword of Kang; 3 of 3
                // reviewed villainous sacrifices tagged).
                + @"|villainous choice — (?:that player sacrifices|they sacrifice) a [\w ]{0,25}(?<!non)creature"
                + @"|loses? [\dX]+ life unless they sacrifice a (?:nontoken )?creature\b(?!,)"
                // PUNISHER = Removal, ruled 2026-10-16: an opponent (or each
                // player) choosing between losing a creature and something
                // else is an edict like Bellowing Mauler's. "Unless THEY /
                // THAT PLAYER sacrifice a creature" reaches Mogis, Tomb
                // Blade, Unnatural Hunger and Demanding Dragon; Pillar Tombs
                // of Aku asks the same as "may sacrifice … If that player
                // doesn't". Never "unless YOU sacrifice" (your own cost),
                // never "defending player" (Ogre Marauder's price for
                // evasion), and the comma keeps Tomb of Annihilation's "a
                // creature, artifact, or land" out.
                // Read 2026-10-16: the edict between TWO named creatures —
                // Retribution's "Choose two target creatures controlled by
                // the same opponent. That player chooses and sacrifices one
                // of those creatures."
                // HALF of them (Rush of Dread, read 2026-10-16) and the pile
                // you pick (Make an Example, read 2026-11-05) were here until
                // the Wipe ruling of 2026-11-08 above.
                // …and the edict that takes a permanent FIRST, read 2026-10-16:
                // Vile Mutilator's "each opponent sacrifices a nontoken
                // enchantment of their choice, then sacrifices a nontoken
                // creature of their choice".
                + @"|each opponent sacrifices an? [\w ]{0,30} of their choice, then sacrifices an? (?:nontoken )?creature"
                // …"the same PLAYER … sacrifices one of THEM" (Incriminate),
                // and the creature you and the opponent each choose secretly
                // among theirs (Malik, Grim Manipulator), read 2026-10-27.
                // Not ANNIHILATOR, whose victim is a permanent of their
                // choice: ruled 2026-10-27 ("No, togli Removal"), 6 of the
                // 7 reviewed cards untagged, Nazgûl Battle-Mace corrected
                // by name.
                // …and the same pair when YOU exile one of them, read
                // 2026-12-08: Cannibalize's "Exile one of those
                // creatures and put two +1/+1 counters on the other"
                // (Removal by hand 12-06); "THEIR CONTROLLER chooses and
                // sacrifices one of them" is Retribution's again (Barrin's
                // Spite, unreviewed). 3 cards say "two target creatures
                // controlled by the same player", all three this tag.
                + @"|choose two target creatures controlled by the same (?:opponent|player)\. (?:that player|their controller) (?:chooses and )?sacrifices one of (?:those creatures|them)"
                + @"|choose two target creatures controlled by the same (?:opponent|player)\. exile one of those creatures"
                + @"|secretly choose a creature that player controls\.[^\n]*?that player sacrifices those creatures"
                + @"|\bunless (?:they|that player) sacrifices? (?:a|an|another) (?:nontoken )?creature\b(?!,)"
                // The discard offered beside the creature changes nothing (Polygraph Orb).
                + @"|\bunless (?:they|that player) discards? [\w ]{1,12}cards? or sacrifices? an? (?:nontoken )?creature\b(?!,)"
                + @"|that player may sacrifice a [\w ]{0,25}(?<!non)creature of their choice\. if that player doesn't"
                // The edict on COMBAT DAMAGE, ruled 2026-11-24 ("Removal"):
                // the trigger is only the
                // moment, as Witch-king's attack is (3 of 3 attack edicts
                // tagged). Demon of Loathing named. Kept to "deals combat
                // damage": the broad "that player sacrifices a creature"
                // also reaches the upkeep edicts that are Wipe's (Ruthless
                // Winnower) and 12 unreviewed cards nobody asked about.
                + @"|deals combat damage to (?:a player|an opponent), that player sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                // Three more edicts, read 2026-12-12, each Removal by hand and
                // the one reviewed card written so, each by the definition
                // (ONE creature per player taken by a rule):
                // the coin that picks WHO sacrifices, Goblin Assassin's
                // "each player flips a coin. Each player whose coin comes
                // up tails sacrifices a creature of their choice", the
                // edict of Mogg Assassin's flip (2026-12-08);
                + @"|each player whose coin comes up tails sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                // The edict on EACH OPPONENT'S upkeep, read 2026-12-19 under
                // Wipe.md ("An edict that only ever lands on the OPPONENTS is
                // Removal however often it comes back") and Removal.md,
                // "Edicts": Sheoldred, Whispering One's "At the beginning of
                // each opponent's upkeep, that player sacrifices a creature of
                // their choice", and the emblem of Sorin, Solemn Visitor's −6.
                // Counted: the only 2 cards written so, both unreviewed (0
                // reviewed). The first alternative above stops at the
                // apostrophe of "opponent's". Never "each PLAYER's upkeep",
                // the every-player edict that stays Wipe's (Ruthless Winnower,
                // Call to the Grave, The Abyss), nor Mogis's "unless they
                // sacrifice", which is the punisher above.
                // The ENCHANTED player's upkeep is one opponent's too (Cruel Reality).
                + @"|(?:each opponent's|enchanted player's) [\w ]{0,20}, that player sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                // BLIGHT, which is a -1/-1 counter on a creature the player
                // controls (High Perfect Morcant's "each opponent blights
                // 1"): the opponent's own shrink, 1 of 1. Only a blight
                // aimed at THEM: the 11 other reviewed blight cards make
                // YOU blight, a cost or a rider, none of them tagged.
                // "TARGET opponent blights 2" (Champion of the Weird's
                // sorcery-speed ability, paid with life and a blight of
                // its own, untagged 12-09) was measured and rejected on
                // 2026-12-12 (Removal on 1 reviewed card of 1, against the
                // hand) and OVERTURNED 2026-12-13 (Removal.md, "Pay 1
                // life, Blight 2: Target opponent blights 2", High Perfect
                // Morcant's blight at one opponent, the life and the
                // blight of your own being the price). Read 2026-12-14:
                // the only card with "target opponent blights" (1 of 1
                // reviewed, 0 unreviewed).
                + @"|(?:each|target) opponent blights [\dX]+"
                // and the Aura that makes its creature's controller
                // sacrifice it at the end step (Lingering Death, no price),
                // or unless they pay a mana tax every upkeep: Slow Motion's
                // "sacrifices that creature unless they pay {2}", untagged
                // by hand 12-06 and ruled Removal 2026-12-13 (Removal.md,
                // "Pendrell Flux's tax in another coin"), read 2026-12-14;
                // its return to the hand is a rider. Family of one (0
                // unreviewed).
                + @"|enchanted creature's controller, that player sacrifices that creature(?: unless they pay \{\d+\})?\."),
            // Every creature DEALT DAMAGE destroyed, ruled 2026-12-19 ("Sì,
            // entrambe Removal"): any damage becomes a kill, for one turn
            // (Shriveling Rot's mode, Removal by hand 12-17) or for as long
            // as the card stays (Death Pits of Rath, untagged 09-08). The
            // only 2 cards written so (2 of 2 reviewed).
            Rx(@"whenever a creature is dealt damage, destroy it"),
            // A TOKEN destroyed or exiled is a creature answered, ruled
            // 2026-12-19 ("una pedina creatura è una creatura"): Dogged
            // Hunter's "Destroy target creature token" (Removal by hand
            // 12-10, read already by KillsAcrossCommas), Kraul Whipcracker's
            // "destroy target token an opponent controls" (untagged 09-25)
            // and The Ruinous Wrecking Crew's mode. Counted: 3 reviewed, 0
            // unreviewed. The broader "target … token(s)" (6 tagged, 8
            // untagged) is mostly a blink or a shield of your own (Flicker,
            // Become Anonymous) and is not read.
            Rx(@"(?:destroy|exile) target (?:creature )?token\b(?! you control)"),
            // A creature that ends up in a LIBRARY is as answered as one that
            // is destroyed, and the Auras are the only place this wording
            // appears: The Spot's Portal puts it on the bottom, Dramatic
            // Accusation, Stay Hidden Stay Silent and Watery Grasp shuffle it
            // in. Added 2026-09-19.
            Rx(@"put target[\w ,'-]{0,30}(?<!non)creature[\w ,'-]{0,25}on the bottom of[\w ']{0,25}library"),
            // Read 2026-10-16: "Shuffle THIS CREATURE and target creature
            // with a stun counter on it into their owners' libraries"
            // (Floodpits Drowner).
            Rx(@"shuffle this creature and target [\w ,-]{0,40}(?<!non)creature[\w ,-]{0,40} into their owners' libraries"
                + @"|shuffles? enchanted creature into[\w ']{0,25}library"
                + @"|enchanted creature'?s owner shuffles it into"
                // …and from a spell or an ability, read 2026-10-14 (4 of 4 on
                // 10-09): "target creature's owner shuffles it
                // into" (This Is How It Ends, Ominous Cemetery), "the owner of
                // target artifact or creature … shuffles it" (Zoyowa's
                // Justice), "choose target creature. Its owner shuffles it"
                // (Blink), and "choose target creature or planeswalker an
                // opponent controls. Its owner shuffles it" (Living Library,
                // read 2026-12-20).
                + @"|target [\w ,-]{0,40}(?<!non)creature's owner shuffles it into"
                + @"|owner of target [\w ,-]{0,30}(?<!non)creature[\w ,-]{0,40} shuffles it into"
                // …paid for with cards first (Unification).
                + @"|owner of up to one target creature draws \w+ cards, then shuffles that creature into"
                + @"|choose target [\w ,-]{0,30}(?<!non)creature(?: or planeswalker)?(?: an opponent controls)?\. its owner shuffles it into"),
            // A creature that stops being one is as answered: it becomes a
            // Treasure, a Clue or a Food (Vraska, Betrayal's Sting's −2,
            // Kitesail Larcenist, In Too Deep), or a face-down 2/2 with
            // nothing printed on it (Cyber Conversion). Read 2026-10-14.
            Rx(@"target [\w ,-]{0,40}creature becomes a (?:Treasure|Clue|Food)\b"
                + @"|chosen permanents become (?:Treasure|Clue|Food)\b"
                // The colour need not be said: Minimus Containment's
                // "Enchanted permanent is a Treasure artifact with …
                // and it loses all other abilities" (RULED 2026-11-05,
                // Removal and RemovePermanent, not Pacify; CORRECTED
                // 2026-11-06 to RemovePermanent alone, see below; the
                // "not Pacify" OVERTURNED 2026-11-24, "Pacify a tutte":
                // the Aura holds it only while it stays, see
                // NeutralisesWithoutKilling in Combat.cs). Without
                // the colour the family is 3 reviewed Auras: In Too Deep
                // and Sugar Coat already said "colorless" and are Removal
                // by hand (Sugar Coat also Pacify), Minimus Containment
                // was the only one that did not.
                //
                // The Aura that enchants ANY nonland permanent is left out
                // of this one by the lookbehind (it opens the card): "è sia
                // removal che remove permanent ma basta solo questo
                // [RemovePermanent] secondo me per l'ontologia attuale",
                // 2026-11-06. Of 101 reviewed cards tagged RemovePermanent
                // by hand, 99 carry no Removal; the 2 that do (Molten
                // Collapse, Witherbloom Command) have a SEPARATE creature
                // mode. One effect on any nonland permanent is the breadth
                // of Vindicate, so RemovePermanent alone (Audacious Swap,
                // "Solo RemovePermanent", 2026-10-27). Sugar Coat and In
                // Too Deep, which enchant a creature (or Food, or Clue),
                // do not move.
                + @"|(?<!\Aenchant nonland permanent\n)enchanted (?:permanent|creature) is an? (?:colorless )?(?:Treasure|Clue|Food)\b"
                + @"|turn target [\w ,-]{0,30}(?<!non)creature face down"),
            // Phased out for as long as the card that did it stays, the
            // way an O-ring exiles (Oubliette). A PERMANENT phased out so
            // is RemovePermanent's since 2026-11-08 (The Phasing of
            // Zhalfir). "For as long as The Pandorica REMAINS TAPPED" is a
            // tapper's lock and Pacify's, by hand.
            Rx(@"target [\w ,-]{0,30}creature phases out"
                + @"(?: until [\w' ]{0,40}leaves the battlefield|\. it can't phase in for as long as you control)"),
            // An Aura that can EXILE what it holds, for a price (Cooped
            // Up, Redemption Arc, Utter Insignificance: 3 of 4 by hand).
            // The full stop keeps Flickerform's "exile enchanted creature
            // AND ALL AURAS" — a blink of your own — out.
            Rx(@": exile enchanted creature\."),
        ];

        // The Removal rules read "destroy target creature" but nothing wider,
        // because [\w ] cannot cross a comma — so "destroy target artifact,
        // creature, or land" (Aftershock, Boom Box, Shattered Wings) went unread,
        // and so did every "exile UP TO ONE target creature" O-ring, where the
        // filler sits in front of "target". That was 49 of the 189 misses, and
        // repairing it cost no precision at all once two families are kept out.
        // Widened to {0,20} on 2026-09-19: "destroy UP TO ONE OTHER target
        // creature" is 16 characters of filler, and Faller's Faithful and Koh
        // both fell one word past the old limit.
        // "Destroy target … this creature" is never a kill of THIS creature, read
        // 2026-12-19 (Dwarven Driller's "Destroy target land unless its controller has
        // this creature deal 2 damage to them", Burn and LandDestruction by hand, 0 of
        // 1 reviewed tagged; the table's destroy rule has the same lookbehind). The
        // EXILE half has it too since 2026-12-19, when the human confirmed the O-ring
        // ruling of 11-29 on Constable of the Realm ("exile up to one other target
        // nonland permanent until this creature leaves", Removal by hand 11-10,
        // RemovePermanent alone since): it moves Constable and Admonition Angel
        // (unreviewed), whose only creature was the card's own.
        private static readonly Regex KillsAcrossCommas = Rx(
            @"destroy (?:[\w -]{0,20})?target[\w ,-]{0,45}(?<!non)(?<!\bthis )creature"
            + @"|exile (?:[\w -]{0,20})?target[\w ,-]{0,45}(?<!non)(?<!\bthis )creature");

        // HAUNT is no exile of the creature it names: the card haunts a creature
        // of either side and the creature is not removed, read 2026-12-19 (the
        // human's tag of 12-17, Benediction of Moons, "exile it haunting target
        // creature" in the reminder, untagged). Blanked before KillsAcrossCommas
        // is asked, so a haunt card whose haunt trigger destroys a creature keeps
        // its tag from that line (Seize the Soul, Orzhov Euthanist). Counted: 1
        // reviewed card, untagged; 9 unreviewed, of which 6 lose a Removal that
        // came only from this phrase (Absolver Thrull, Belfry Spirit, Blind
        // Hunter, Cry of Contrition, Graven Dominator, Orzhov Pontiff).
        private static readonly Regex HauntingACreature = Rx(
            @"exile it haunting target creature");

        // Every clause that points a destroy or an exile at a creature, with
        // enough of the tail to see WHOSE creature it is and WHERE it is. Used by
        // the guard below, which asks whether any of them is a real answer.
        // The tail may run on into the NEXT sentence by exactly one thing: the
        // creature handed back, to the battlefield or to its owner's hand.
        // Read 2026-10-27: the return may follow "If you do," (Astral Drift,
        // Protection alone by hand), and the owner's permission may be "For as
        // long as that card remains exiled" (Prowl, Stoic Strategist, Bounce).
        // Read 2026-11-05: the tail crosses a "/" and reaches 40 characters, so
        // "exile any number of target creatures AND/OR planeswalkers YOU
        // CONTROL" (Semester's End, a blink of your own that saves, Protection
        // alone by hand) shows its "you control" to AnswersNobody, under the
        // 2026-09-28 rule that your own creature is no kill; and ", then
        // return it" is read after a longer type list too (Flicker of Fate's
        // "creature or enchantment"): a blink of any creature is out of this
        // tag.
        private static readonly Regex AimedAtACreature = Rx(
            @"(?:destroy|exile) (?:[\w -]{0,20})?target[\w ,'-]{0,45}(?<!non)creature[\w ,'/-]{0,40}"
            // The return may name its moment first, "At the beginning of the next end step, return
            // that card" (Otherworldly Journey), or last, and then "the exiled card" is a blink
            // too (Voyager Staff), even past a copy made in between (Identity Thief).
            + @"(?:\. (?:if you do, |at the beginning of the next end step, )?(?:return (?:it|that card|them|those cards)\b"
            + @"|(?:if you do, [^.\n]{0,80}\. )?return the exiled card\b[^.\n]{0,60}\bat the beginning of the next end step\b"
            + @"|(?:for each of those cards|for as long as that card remains exiled), its owner may play it\b))?");

        // Two ways a clause that reads like a kill answers nothing. YOUR OWN
        // creature is a blink, a sacrifice outlet or a way to hide it from a
        // Wrath — Cold Storage, Safe Haven, Niko and Y'shtola all exile one and
        // hand it back. And a creature CARD IN A GRAVEYARD is already dead, so
        // Eater of the Dead and Summoner's Sending are graveyard hate.
        // Read again 2026-10-14, three more:
        // the creature YOU OWN is yours too (Northampton Farm, Sword of Hearth
        // and Home; Slip On the Ring hands its back as well); a creature card
        // FROM a graveyard is one even when the tail is cut before the word
        // "graveyard" (Lobelia Sackville-Baggins, "from an opponent's
        // graveyard"); and ANY creature exiled and RETURNED is a blink, not an
        // answer — Twining Twins, The Eternal Wanderer and Explosive Getaway,
        // 3 of 3 by hand — as is one whose owner may play it from exile
        // (Extraordinary Journey, Bounce by hand).
        // A target creature CARD described at length before its zone is one
        // too, read 2026-10-16: Lazotep Quarry's "exile target creature card
        // WITH MANA VALUE X from your graveyard" ran past the tail.
        // And a creature card OR ANOTHER card, read 2026-11-10: Nahiri, the
        // Unforgiving's "Exile target creature or Equipment card with mana
        // value less than Nahiri's loyalty from your graveyard" (Removal never
        // tagged by hand). Counted broad, a target creature followed by "(or
        // X) card" after an exile: 26 reviewed, Nahiri the only one proposed
        // Removal; Savior of Ollenbock's "creature from the battlefield or
        // creature card", the one tagged, is BattlefieldOrGraveyard's. Widening
        // TargetsAGraveyard the same way was tried and dropped: it reads the
        // whole card, and took Yawgmoth's Vile Offering's real "Destroy up to
        // one target creature or planeswalker" for its reanimated card.
        private static readonly Regex AnswersNobody = Rx(
            @"you control|you own|cards? (?:from|in)[\w ']{0,25}graveyard|\bcreature cards? from\b|\btarget creature (?:or [\w-]+ )?cards?\b"
            + @"|\breturn (?:it|that card|them|those cards|the exiled card)\b|\bits owner may play it\b");

        // A TARGET LIMITED TO A CREATURE TYPE is never Removal, ruled 2026-10-16
        // (7 of the 9 reviewed cards were untagged: the Walls, King Suleiman's
        // Djinn or Efreet, Knight of the Mists; the same spirit as the tribal
        // rulings of 10-15). The subtype is the capitalised noun after "target"
        // — "target Human creature" (Human Frailty) — which is why this
        // one pattern is CASE-SENSITIVE; "target non-Human creature" and
        // "target nonWall creature" begin in lower case and stay broad. Blanked
        // and the card asked again, so Chaos Charm keeps its damage mode. A
        // capitalised LAND type followed by another target is a different
        // sentence (Reign of Chaos: "Destroy target Plains and target white
        // creature") and is left alone. A NONCREATURE subtype reads the same and
        // is meant to: "destroy target Aura attached to a creature" (Devout
        // Harpist, Piety Charm) owed its Removal to the words "a creature", and
        // these two were the only non-creature subtypes it reached when measured
        // on 2026-10-16.
        // The FIGHTER limited to a type is the same tribe, read 2026-10-27 with
        // the tribal rulings: Ayula, Queen Among Bears' "Target Bear you control
        // fights target creature you don't control", untagged by hand, the one
        // reviewed card written so.
        // A type that the list continues past into a plain CREATURE is not a
        // limit, ruled 2026-11-24 (Thraben Exorcism, Removal and Disenchant by
        // hand: "exile target Spirit, creature with disturb, or enchantment"
        // can be any creature with disturb, so it answers their board). The
        // 2026-10-16 reading had put it among the type-limited ones; a list that
        // ends on the type ("target Spirit or Dragon creature") still is.
        private static readonly Regex TargetLimitedToACreatureType = new(
            @"(?:[Dd]estroy|[Ee]xile|deals? [\dX]+ damage to) target (?:(?:attacking|blocking|tapped|untapped|other|another)(?: or)? )*"
            + @"(?>[A-Z][a-z]+(?:,? (?:or )?[A-Z][a-z]+)*)(?! and target)(?!(?:,| or)(?: or)? creature\b)"
            + @"|[Tt]arget (?:[A-Z][a-z]+ )+you control fights\b",
            RegexOptions.CultureInvariant);

        // It comes back: a blink is not an answer.
        // "Return THE EXILED CARDS to the battlefield", read 2026-11-24 with the
        // Removal definition (gone for good): Disorder in the Court's X creatures
        // come back at the next end step, Removal never by hand. The plural only:
        // "the exiled CARD" is the O-Ring's return when it leaves (Fiend Hunter,
        // Faceless Butcher), which stays Removal.
        private static readonly Regex ReturnsItToPlay = Rx(
            @"return (?:it|them|that card|those cards|the exiled cards)[\w ,']{0,40}to the battlefield");

        // "Exile up to one other target creature from the battlefield or creature
        // card from a graveyard" (Savior of Ollenbock, Removal + Reanimate by hand,
        // read 2026-11-05): the target is either one, so the creature half can be
        // an opponent's and the card is Removal. Asked by OnlyAnswersNobody and
        // by the KillsAcrossCommas guard in Classify.
        private static readonly Regex BattlefieldOrGraveyard = Rx(
            @"\bcreature from the battlefield or creature cards? from (?:a|any|target player's|an opponent's) graveyard");

        // A creature card in a graveyard is already dead — that is graveyard hate.
        private static readonly Regex TargetsAGraveyard = Rx(
            @"creature cards? from[\w ']{0,25}graveyard|target creature card");

        // "Deals damage equal to the number of Swamps you control to any target"
        // kills exactly like a fixed number does; the rule only read digits.
        // Widened 2026-09-19, and it was the single largest family of misses.
        // "Equal to" is how the game writes a creature hitting another creature,
        // and the rule read one word order, one length of filler and four
        // destinations. All three were short:
        //   the ORDER reverses — "target creature deals damage TO ITSELF EQUAL TO
        //     its power" (Repentance, Cut Propulsion, Wisecrack);
        //   the FILLER runs long — "damage equal to the number of creatures you
        //     control plus the number of Equipment you control to target creature"
        //     (Slash of Light) is 99 characters of it;
        //   and the DESTINATION is qualified as freely as any other target —
        //     "to target creature AN OPPONENT CONTROLS" (Allies at Last, Terrific
        //     Team-Up), "to UP TO ONE OTHER target creature" (Venom Blast), "to
        //     EACH OF TWO OTHER target creatures" (Betrayal at the Vault), "to ANY
        //     OTHER target" (Screaming Nemesis), or back at itself.
        // Read again 2026-10-14: "to each of X target creatures" (Spinning
        // Wheel Kick) and "to target creature OR PLANESWALKER equal to" (Fires
        // of Victory).
        // Read 2026-10-16: "to A target creature" — the article is allowed,
        // for the removal a spell GRANTS for one turn (Gaze of Pain: "Until
        // end of turn, whenever a creature you control attacks and isn't
        // blocked, you may choose to have it deal damage equal to its power
        // to a target creature"), ruled Removal.
        // Read 2026-12-08 in the Burn session ("+Burn e +Removal"): "to YOU AND
        // any target" (Ian the Reckless, reviewed 09-12 without tags, before
        // the 09-15 "any target" ruling, handed back with both). The damage to
        // you is the price. Family of one.
        // Read 2026-12-12: "to EACH OF UP TO X
        // targets", the destination of a multikicker bite (Batroc the Leaper,
        // "he deals damage equal to his power to each of up to X targets",
        // Removal and Burn by hand, 1 of 1). Counted broad, "deals damage equal
        // to … to each of up to X targets": no other card is written so; the
        // other family of "each of up to X targets", an AMOUNT then the targets
        // (Firestorm, Crackle with Power), is a different rule, in Rules.cs:
        // Crackle with Power's "five times X damage to each of up to X targets"
        // was ruled Removal and Burn 2026-12-13, like Firestorm, and is read
        // there since 2026-12-14.
        private static readonly Regex DamageEqualTo = Rx(
            @"deals? damage equal to [\w' ,\-]{0,110}to (?:(?:you and )?any (?:other )?target|itself"
            + @"|(?:each of )?(?:two |three |X )?(?:any |another |other |a |up to \w+ )*target[\w ,'-]{0,30}creature"
            + @"|each of up to [\dX]+ targets"
            + @"|that creature(?!'s)"
            // Read 2026-10-16: "choose target creature you control and target
            // creature an opponent controls … The creature you control deals
            // damage equal to its power to THE CREATURE AN OPPONENT CONTROLS"
            // (Beastie Beatdown, Removal by hand).
            + @"|the creature an opponent controls)"
            // Not EACH creature hitting itself, a board (Solar Blaze, Wipe
            // alone by hand, read 2026-11-12 in the Wipe table).
            // …whatever qualifies the creature, ruled 2026-11-24: The Akroan War's
            // "each TAPPED creature deals damage to itself" (Wipe alone by hand).
            + @"|(?<!\beach(?: [\w-]{1,15}){0,3} creature )deals? damage to (?:itself|any (?:other )?target|that creature(?!'s)"
            + @"|target[\w ,'-]{0,30}creature(?: or planeswalker)?) equal to");

        // A shrink is an answer: a creature whose toughness reaches zero dies just
        // as surely as one that is destroyed, and the two vocabularies for it are
        // "gets -N/-N" and a -1/-1 counter. Ruled 2026-09-15.
        //
        // TOUGHNESS is what matters, so the second number has to be non-zero:
        // "-2/-0" takes the attack away and leaves the creature standing, which is
        // Pacify's job, not this one. And the shrink has to be aimed at ONE named
        // creature — measured, reading a mass "-1/-1 to each creature" as Removal
        // costs 38 errors, because that is a Wipe and is tagged as one.
        // The qualifier sits in two places and both had to be allowed for: before
        // the noun ("target ATTACKING creature") and after it ("target creature
        // AN OPPONENT CONTROLS gets -X/-X"). Widened 2026-09-17.
        // An AURA is the third place the shrink lives, and it was invisible to
        // both rules because an Aura never says "target": it says "ENCHANTED
        // CREATURE gets -2/-2" (Weakness, Enfeeblement, Swampsnare Trap) or "gets
        // +2/-2" (Immolation, Phyrexian Boon), which kills a two-toughness
        // creature exactly as a spell would. Added 2026-09-19.
        //
        // ANY toughness malus counts, ruled 2026-09-19 — the size of it is not the
        // question, and neither is what happens to the power. "+2/-1" (Funeral
        // Charm), "+1/-1" (Coils of the Medusa) and "-0/-1" (Ironclaw Curse) are
        // all this tag; a threshold tried earlier, requiring real power loss or
        // two whole points of toughness, was reading four hand tags as a rule and
        // they were slips. "-2/-0" remains Pacify, which is the same ruling read
        // from the other side: it is the TOUGHNESS that has to move.
        // An Aura for an "artifact or creature" says "As long as enchanted
        // permanent is a creature, it gets -1/-1" (Clawing Torment, read
        // 2026-10-27).
        private static readonly Regex ShrinksOneCreature = Rx(
            @"target [\w -]{0,28}(?<!non)creature[\w ' -]{0,28}(?<!you control )gets? [+-][\dX]+/-[1-9X]"
            + @"|(?:enchanted creature|otherwise, it|as long as enchanted permanent is a creature, it) gets [+-][\dX]+/-[1-9X]");

        // ...and the counter version has the same blind spot, plus one of its own:
        // Serrated Biskelion puts the first counter on ITSELF and the second on
        // the victim, so the victim is no longer the word after "on".
        // The counter is not always a -1/-1: Contagion distributes "-2/-1
        // counters", and under the 2026-09-19 ruling the size does not matter, so
        // the rule reads any counter that takes toughness. DISTRIBUTE is the other
        // verb the game uses for the same thing.
        // Read 2026-10-16: the counter that arrives LATER on a creature the
        // ability already named — Giant Oyster's "target tapped creature
        // doesn't untap … and at the beginning of each of your draw steps,
        // put a -1/-1 counter on that creature".
        // …and the creature CHOSEN first and shrunk by a die roll, read
        // 2026-10-30: Attempted Murder's "Choose target creature. Roll X
        // six-sided dice. For each even result, put two -1/-1 counters on that
        // creature", Removal by hand (1 of 1).
        private static readonly Regex ShrinkCounters = Rx(
            @"put(?:s)? (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? on "
            // Not a creature YOU CONTROL, read 2026-12-19 (Removal.md, "A shrink
            // aimed at a creature YOU CONTROL is a pump with a price"): Defiant
            // Greatmaw's "put two -1/-1 counters on target creature you control"
            // (untagged by hand 12-17, 0 of 1 reviewed; 7 unreviewed lose the tag:
            // Baleful Ammit, Channeler Initiate, Crocodile of the Crossing,
            // Exemplar of Strength, Manticore of the Gauntlet, Ornery Kudu, Plague
            // Belcher). ShrinksOneCreature has the same guard since 2026-09-19
            // ("(?<!you control )gets").
            + @"(?:[\w ,'\-/]{0,40}(?:target|up to)(?! [\w -]{0,28}creature you control)|enchanted creature)"
            + @"|at the beginning of each of your draw steps, put a -1/-1 counter on that creature"
            + @"|\bchoose target creature\. [^\n]{0,120}\bput (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? on that creature"
            + @"|distributes? (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? among");

        // Removal's side of the same combat, the other way round: damage dealt to
        // the creature that ATTACKS YOU answers only what chose to come at you,
        // ruled 2026-12-13 ("Palazzo Archers e Sarkhan perdono Removal",
        // after Storm, Queen of Wakanda's Removal came off by hand 12-09). Storm
        // and Palazzo Archers say "deals damage equal to its power to that
        // creature", Sarkhan the Masterless "each Dragon you control deals 1
        // damage to that creature": 0 of 4 reviewed after the answer (Barbed
        // Foliage's "deals 1 damage to it" too). Unreviewed, Circle of Flame
        // follows; Raking Canopy was never proposed. A target ATTACKING creature
        // (Femeref Archers, Divine Retribution, Desert) is aimed and stays.
        // Blanked and the card asked again, so a kill elsewhere keeps the tag.
        private static readonly Regex DamageToWhatAttacksYou = Rx(
            @"^whenever an? [^\n,]{1,40} attacks you\b[^\n,]{0,40}, [^\n]*?\bdeals? [^\n.]{0,60}?damage[^\n.]{0,40}? to (?:that creature|it)\b[^\n]*",
            RegexOptions.Multiline);

        /// <summary>Whether every destroy-or-exile clause on the card points at
        /// something that answers nobody. Returns false when the card has no such
        /// clause at all, because then the tag came from damage, a fight, a shrink
        /// or an edict and this question does not apply to it.</summary>
        private static bool OnlyAnswersNobody(string text)
        {
            bool sawOne = false;

            foreach (Match match in AimedAtACreature.Matches(text))
            {
                sawOne = true;
                // A target that may be a creature on the battlefield OR a card in a
                // graveyard (Savior of Ollenbock) can still be theirs: only the
                // graveyard half answers nobody, so it is cut off before asking.
                if (!AnswersNobody.IsMatch(BattlefieldOrGraveyard.Replace(match.Value, "creature from the battlefield")))
                {
                    return false;
                }
            }

            return sawOne;
        }

        // Removal's side of the same question, narrower: the ONE point a token
        // pings for is the token's (the Devil that dies — Ob Nixilis, the
        // Adversary, Pugnacious Pugilist, Spiked Corridor, 3 of 3 by hand).
        // Two or three points from a token that enters or leaves still kill
        // something and stay (Roxanne's Meteorite, Dragonbroods' Relic,
        // Weapons Manufacturing). Read 2026-10-14; the whole quote is taken,
        // so the card is asked again without it.
        private static readonly Regex TokenPing = Rx(
            @"""[^""]{0,160}\bthis token[^""]{0,60}deals? 1 damage[^""]*""");

        // A SPELL that only sets up damage on the NEXT spells you cast removes
        // nothing by itself, ruled 2026-10-13 on Season of the Bold ("di suo
        // non genera una removal, deve aggiungere un altro effetto"). A
        // PERMANENT with the same trigger is Removal (Flaming Tyrannosaurus,
        // Surtr, Screamer-Killer, Defiler of Instinct: 4 of 4).
        private static readonly Regex SpellDamageOnYourNextCasts = Rx(
            @"[^.\n]*whenever you cast [^,\n]{0,40}spell[^.\n]{0,60}deals? (?:\d+|x) damage[^.\n]*\.?");
    }
}
