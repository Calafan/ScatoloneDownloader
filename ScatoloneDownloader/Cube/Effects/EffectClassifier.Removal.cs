using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Removal"/>: a creature or planeswalker of somebody
    /// else's is gone for good, aimed at or taken one per player. The rulings are in
    /// docs/ontology/Removal.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // What answers nobody is blanked and the card asked again, so one that also kills on another line
        // keeps the tag.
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

        // The lookbehind for "non" is needed everywhere: "noncreature" ends in "creature" (Gorilla Shaman).
        // So is the one for "this", where the card's own name stands at the end of the clause.
        private static readonly Regex[] RemovalPatterns =
        [
            // Not across a card: "exile target card from a graveyard and put a counter on this creature"
            // (Armored Scrapgorger). An O-ring on any permanent names only "this creature" (Deputy of
            // Detention).
            Rx(@"exile target(?:(?! cards?\b)[\w -])*(?<!non)(?<!non-)(?<!\bthis )creature"),
            // "Unless its controller has this creature deal 2 damage" names no victim (Dwarven Driller).
            Rx(@"destroy target[\w ]*((?<!non)(?<!\bthis )creature|planeswalker)"),
            // A type list that closes on the planeswalker (Fracture), or any number of them (The Elderspell).
            Rx(@"destroy (?:any number of )?target (?:\w+, ){0,3}(?:(?:and|or|and/or) )?planeswalkers?\b"),
            // The colour that turns another answer into an exile (Divine Smite).
            Rx(@"\bif (?:that|the) (?:permanent|creature) is (?:white|blue|black|red|green), (?:exile|destroy) it instead"),
            // Chosen first, then hit by each of your big creatures (The Bears of Littjara).
            Rx(@"\bchoose (?:up to one )?target creature(?: or planeswalker)?\. each creature [^.\n]{0,40}you control deals damage equal to its power to that (?:creature|permanent)"),
            // Stolen and sacrificed: gone for good. The timing may come last (In Thrall to the Pit) or first
            // (Spinal Embrace).
            Rx(@"\bgain control of target creature\b[^\n]{0,200}?\bsacrifice (?:it|that creature|the creature) at the beginning of the next end step"
                + @"|\bgain control of it\.[^\n]{0,200}?at the beginning of the next end step, sacrifice it\b"),
            // The amount is written freely (Banshee, Meteor Shower, Crackle with Power), and so is "any
            // target" (Self-Destruct, Firestorm).
            Rx(@"deals? (?:half |\w+ times )?[\dX]+(?: plus \d+)? damage(?:, rounded (?:down|up),)? "
                + @"to (?:any (?:other )?target|that creature(?!'s)|each of (?:up to )?(?:[\dX]+|two|three|one or two) targets)"),
            // The second half of a split shot has no "deals" of its own (Invasion of Regatha).
            Rx(@"\band [\dX]+ damage to (?:up to one )?target [\w ]{0,20}(?<!non)creature"),
            // The qualifier may not cross a comma, or it runs into the next clause. "Target player and each
            // creature" is a sweep of one side (Chandra's Flame Wave).
            Rx(@"deals? (?:twice )?[\dX]+ damage to [\w ]{0,20}target (?!(?:player|opponent) and )[\w -]{0,28}(?<!non)creature"),
            // The one qualifier with commas, spelled out (Sonar Strike).
            Rx(@"deals? [\dX]+ damage to target attacking, blocking, or tapped creature"),
            // Named by the clause before and hit as a group (Winter Blast, Choking Vines).
            Rx(@"\b(?:tap x target creatures|x target attacking creatures become blocked)\.[^\n]*deals? [\dX]+ damage to each of those creatures"),
            // An amount already said:
            // - to any target (Screaming Nemesis);
            // - to a target creature, doubled too (Borborygmos and Fblthp, Fear of Burning Alive);
            // - instead of the combat damage (Soltari Guerrillas);
            // - redirected onto a target of anybody's (Kor Chant, Captain's Maneuver). One sent to "target
            //   creature you control" stays on your side (the en-Kor).
            Rx(@"deals? that much damage to any (?:other )?target"
                + @"|deals? (?:twice )?that (?:much|amount of) damage to target [\w ]{0,20}(?<!non)creature"
                + @"|deals? that damage to target [\w ]{0,20}(?<!non)creature instead"
                + @"|\bis dealt to (?:another )?target creature(?:, planeswalker, or player)? instead"),
            Rx(@"deals damage to [\w ]{0,20}target [\w -]{0,28}(?<!non)creature equal to"),
            // Chosen first and hit after (Galvanic Discharge, Grisly Sigil).
            Rx(@"choose target creature or planeswalker\.[^\n]*deals? (?:that much damage to that permanent|[\dX]+ damage to it\b)"),
            // Any target chosen first; Burn reads the same words (Erratic Explosion).
            Rx(@"\bchoose any target\b[^\n]{0,300}?\bdeals? damage\b[^.\n]{0,100}?\bto that permanent or player\b"),
            // An Aura that taxes the creature away: a cumulative upkeep in mana or life (Mana Chains,
            // Decomposition), an edict each upkeep (Inevitable End), or its mana cost or a discard (Pendrell
            // Flux, Coral Net).
            Rx(@"enchanted creature has ""cumulative upkeep(?: \{|—pay \d+ life)"
                + @"|enchanted creature has ""at the beginning of your upkeep, sacrifice a creature\."""
                + @"|enchanted creature has ""at the beginning of your upkeep, sacrifice this creature unless you (?:pay its mana cost|discard a card)\."""),
            // Divided, by a number or by "equal to" (Orca, Siege Demon).
            Rx(@"deals? (?:half )?[\dX]+(?: plus \d+)? damage divided "
                + @"(?:evenly, rounded down, |as you choose )?among"
                + @"|deals? damage equal to [^.\n]{0,80}? divided (?:evenly, rounded down, |as you choose )?among"),
            // The fight must name its victim: "Fight Crime" is the name of a mode (School Daze). The capital
            // tells a victim of one tribe (Sawblade Slinger).
            Rx(@"\bfights? [\w ,'-]{0,30}target(?! (?-i:[A-Z])[a-z]+ (?:an opponent controls|you don't control))|\bfights? (?:each|it)\b"),
            // The victim chosen first (Time to Feed). Kept to the opponent's: "fights that creature" alone
            // may follow any creature (Skophos Maze-Warden).
            Rx(@"\bchoose target creature an opponent controls\.[^\n]*\bfights that creature\b"),
            // Only the Aura that watches its creature's own damage (Guilty Conscience): the others hit the
            // controller (Backfire).
            Rx(@"\bwhenever enchanted creature deals damage, this aura deals that much damage to that creature\."),
            // Every upkeep (Fatal Attraction); the damage dealt once as the Aura enters is the price of its
            // pump (Tilonalli's Crown).
            Rx(@"\bat the beginning of your upkeep, this aura deals \w+ damage to enchanted creature"),
            // A pump that sentences the creature (Blood Frenzy). "Gets" follows the noun, so "target creature
            // you control gets" stays out (Mogg Cannon).
            Rx(@"target [\w -]{0,28}(?<!non)creature gets [+-][\dX]+/[+-][\dX]+ until end of turn\. destroy that creature at the beginning of the next end step"),
            // The shrink that kills when the power runs out (Depressurize).
            Rx(@"target [\w -]{0,28}(?<!non)creature gets -[\dX]+/-0 until end of turn\. then if that creature's power is 0 or less, destroy it"),
            // A base toughness of zero (Multiply by Zero).
            Rx(@"target [\w -]{0,28}(?<!non)creature has base power and toughness \d+/0\b"),
            // An edict by statistic: destroyed, exiled or damaged (Drop of Honey, Fall of the Impostor,
            // Purging Scythe).
            Rx(@"(?:destroy|exile) (?:the|a) creature with the (?:least|lowest|greatest|highest|most) (?:power|toughness)"
                + @"|deals? [\dX]+ damage to the creature with the (?:least|lowest|greatest|highest) (?:power|toughness)"),
            // Loyalty taken off a planeswalker of theirs (Confront the Past).
            Rx(@"remove (?:all|twice [\dX]|[\dX]) loyalty counters? from target planeswalker(?![^.\n]{0,20}\byou control)"),
            // The vote picks the victim (Vault 11: Voter's Dilemma), not a mode (Sail into the West).
            Rx(@"destroy each creature with the most votes"),
            // Chosen first and killed later, in the order of the lines below. "That's" keeps out the creature
            // blocking the wearer (Plasma Caster).
            // - the chosen creature or permanent, also closing a list (Expel the Unworthy, Quag Feast, Cloak
            //   and Dagger);
            // - one of theirs chosen by each player (Sadistic Shell Game);
            // - one target for each opponent (Mega Flare, Shellshock);
            // - one creature chosen by each player (The Horus Heresy);
            // - one for each opponent, named by its power (Highcliff Felidar);
            // - yours to choose, killed on a coin flip (Mogg Assassin).
            Rx(@"choose (?:any number of )?target [\w ]{0,40}creatures?(?! that's)[^\n]*?(?:exile|destroy) (?:[^.\n]{0,40}? or )?the chosen (?:creature|permanent)s?"
                + @"|each player chooses a creature you don't control\. destroy the chosen creatures"
                + @"|choose up to one target creature that player controls\.[^\n]*? damage [^.\n]{0,80}?to each of (?:the chosen|those) creatures"
                + @"|each player chooses a creature\. destroy each creature chosen this way"
                + @"|for each opponent, choose a creature [^.\n]{0,80}\. destroy those creatures"
                + @"|you choose target creature an opponent controls\b[^\n]*? destroy the creature you chose"),
            // The edicts: one creature for each player, sacrificed or exiled. In the order of the lines
            // below:
            // - "defending player" is the opponent (Witch-king), but "unless defending player sacrifices" is
            //   a price (Ogre Marauder);
            // - one permanent of each type (Catch // Release), not a choice between types;
            // - in the list of what each player loses (Smallpox);
            // - the opponent chooses it, and it is exiled or destroyed (Sothera, Imperial Edict);
            // - a villainous choice (The Dalek Emperor);
            // - a creature or life; the comma keeps out "a creature, artifact, or land" (Bellowing Mauler);
            // - after another permanent (Vile Mutilator);
            // - one of two targets of the same player (Retribution, Incriminate, Cannibalize);
            // - chosen in secret among theirs (Malik, Grim Manipulator);
            // - "unless they sacrifice a creature" (Mogis), never "unless you";
            // - a discard offered beside the creature (Polygraph Orb);
            // - "may sacrifice… if that player doesn't" (Pillar Tombs of Aku);
            // - on combat damage only: the wider "that player sacrifices" is also Wipe's edict for everybody
            //   (Ruthless Winnower);
            // - a coin picks who sacrifices (Goblin Assassin);
            // - on each opponent's or the enchanted player's upkeep (Sheoldred, Cruel Reality), never on each
            //   player's;
            // - blight aimed at them (High Perfect Morcant);
            // - the Aura that makes its controller sacrifice the creature (Lingering Death, Slow Motion).
            Rx(@"(?:target player|target opponent|each opponent|each other player|(?<!unless )defending player)[\w ,]{0,30}(?:sacrifices?|exiles?) (?:a|an|one)[\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|each player sacrifices (?:a|an|one|the) [\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|each player sacrifices an? [\w-]+, a creature,(?![^.\n]*\bor\b)"
                + @"|each player loses [^.\n]{1,60}, sacrifices a creature of their choice"
                + @"|(?:each|target) opponent chooses (?:a|an|one) [\w ,-]{0,30}creature they control and (?:exiles|sacrifices) it"
                + @"|(?:each|target) opponent chooses (?:a|an|one) [\w ,-]{0,30}creature they control\. (?:destroy|exile) that creature"
                + @"|villainous choice — (?:that player sacrifices|they sacrifice) a [\w ]{0,25}(?<!non)creature"
                + @"|loses? [\dX]+ life unless they sacrifice a (?:nontoken )?creature\b(?!,)"
                + @"|each opponent sacrifices an? [\w ]{0,30} of their choice, then sacrifices an? (?:nontoken )?creature"
                + @"|choose two target creatures controlled by the same (?:opponent|player)\. (?:that player|their controller) (?:chooses and )?sacrifices one of (?:those creatures|them)"
                + @"|choose two target creatures controlled by the same (?:opponent|player)\. exile one of those creatures"
                + @"|secretly choose a creature that player controls\.[^\n]*?that player sacrifices those creatures"
                + @"|\bunless (?:they|that player) sacrifices? (?:a|an|another) (?:nontoken )?creature\b(?!,)"
                + @"|\bunless (?:they|that player) discards? [\w ]{1,12}cards? or sacrifices? an? (?:nontoken )?creature\b(?!,)"
                + @"|that player may sacrifice a [\w ]{0,25}(?<!non)creature of their choice\. if that player doesn't"
                + @"|deals combat damage to (?:a player|an opponent), that player sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|each player whose coin comes up tails sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|(?:each opponent's|enchanted player's) [\w ]{0,20}, that player sacrifices (?:a|an|one) [\w -]{0,25}(?<!non)(?<!non-)creature"
                + @"|(?:each|target) opponent blights [\dX]+"
                + @"|enchanted creature's controller, that player sacrifices that creature(?: unless they pay \{\d+\})?\."),
            // Any damage becomes a kill (Death Pits of Rath).
            Rx(@"whenever a creature is dealt damage, destroy it"),
            // A creature token is a creature (Dogged Hunter). No wider "target token": most of those blink or
            // shield your own (Flicker).
            Rx(@"(?:destroy|exile) target (?:creature )?token\b(?! you control)"),
            // Into a library, on the bottom (The Spot's Portal) or shuffled away: with the card itself
            // (Floodpits Drowner), by an Aura (Watery Grasp), by its owner (This Is How It Ends, Zoyowa's
            // Justice), paid for with cards (Unification) or chosen first (Living Library).
            Rx(@"put target[\w ,'-]{0,30}(?<!non)creature[\w ,'-]{0,25}on the bottom of[\w ']{0,25}library"),
            Rx(@"shuffle this creature and target [\w ,-]{0,40}(?<!non)creature[\w ,-]{0,40} into their owners' libraries"
                + @"|shuffles? enchanted creature into[\w ']{0,25}library"
                + @"|enchanted creature'?s owner shuffles it into"
                + @"|target [\w ,-]{0,40}(?<!non)creature's owner shuffles it into"
                + @"|owner of target [\w ,-]{0,30}(?<!non)creature[\w ,-]{0,40} shuffles it into"
                + @"|owner of up to one target creature draws \w+ cards, then shuffles that creature into"
                + @"|choose target [\w ,-]{0,30}(?<!non)creature(?: or planeswalker)?(?: an opponent controls)?\. its owner shuffles it into"),
            // No longer a creature: a Treasure, a Clue, a Food, or face down (Vraska, Betrayal's Sting; Cyber
            // Conversion). An Aura for any nonland permanent is RemovePermanent's (Minimus Containment), and
            // the lookbehind finds it by the line that opens the card.
            Rx(@"target [\w ,-]{0,40}creature becomes a (?:Treasure|Clue|Food)\b"
                + @"|chosen permanents become (?:Treasure|Clue|Food)\b"
                + @"|(?<!\Aenchant nonland permanent\n)enchanted (?:permanent|creature) is an? (?:colorless )?(?:Treasure|Clue|Food)\b"
                + @"|turn target [\w ,-]{0,30}(?<!non)creature face down"),
            // Phased out for as long as the card stays (Oubliette). "Remains tapped" is a tapper's lock,
            // Pacify's (The Pandorica).
            Rx(@"target [\w ,-]{0,30}creature phases out"
                + @"(?: until [\w' ]{0,40}leaves the battlefield|\. it can't phase in for as long as you control)"),
            // An Aura that can exile what it holds (Cooped Up). The full stop keeps out the blink of your
            // own, "and all Auras attached to it" (Flickerform).
            Rx(@": exile enchanted creature\."),
        ];

        // A target in a list, "destroy target artifact, creature, or land" (Aftershock), or behind "up to one
        // other" (Koh). Outside the table because a comma also lets in blinks and graveyard hate.
        private static readonly Regex KillsAcrossCommas = Rx(
            @"destroy (?:[\w -]{0,20})?target[\w ,-]{0,45}(?<!non)(?<!\bthis )creature"
            + @"|exile (?:[\w -]{0,20})?target[\w ,-]{0,45}(?<!non)(?<!\bthis )creature");

        // The haunted creature is not the one exiled (Benediction of Moons).
        private static readonly Regex HauntingACreature = Rx(
            @"exile it haunting target creature");

        // Each clause that destroys or exiles a creature, with enough of its tail to see whose creature it is
        // and where: past a "/" (Semester's End), and into the next sentence when that hands the creature
        // back, whatever comes first (Astral Drift, Otherworldly Journey, Voyager Staff, Prowl).
        private static readonly Regex AimedAtACreature = Rx(
            @"(?:destroy|exile) (?:[\w -]{0,20})?target[\w ,'-]{0,45}(?<!non)creature[\w ,'/-]{0,40}"
            + @"(?:\. (?:if you do, |at the beginning of the next end step, )?(?:return (?:it|that card|them|those cards)\b"
            + @"|(?:if you do, [^.\n]{0,80}\. )?return the exiled card\b[^.\n]{0,60}\bat the beginning of the next end step\b"
            + @"|(?:for each of those cards|for as long as that card remains exiled), its owner may play it\b))?");

        // Your own creature, a card in a graveyard, or a blink. "Creature or Equipment card" names the
        // graveyard after the other type (Nahiri, the Unforgiving).
        private static readonly Regex AnswersNobody = Rx(
            @"you control|you own|cards? (?:from|in)[\w ']{0,25}graveyard|\bcreature cards? from\b|\btarget creature (?:or [\w-]+ )?cards?\b"
            + @"|\breturn (?:it|that card|them|those cards|the exiled card)\b|\bits owner may play it\b");

        // Case-sensitive: only the capital tells a creature type, "target Human creature" (Human Frailty)
        // from "target non-Human creature". A list that goes on to a plain creature is no limit (Thraben
        // Exorcism), and "target Plains and target creature" is two targets (Reign of Chaos). The last line
        // is a fighter of one type (Ayula, Queen Among Bears).
        private static readonly Regex TargetLimitedToACreatureType = new(
            @"(?:[Dd]estroy|[Ee]xile|deals? [\dX]+ damage to) target (?:(?:attacking|blocking|tapped|untapped|other|another)(?: or)? )*"
            + @"(?>[A-Z][a-z]+(?:,? (?:or )?[A-Z][a-z]+)*)(?! and target)(?!(?:,| or)(?: or)? creature\b)"
            + @"|[Tt]arget (?:[A-Z][a-z]+ )+you control fights\b",
            RegexOptions.CultureInvariant);

        // A blink. "The exiled cards" in the plural only: "the exiled card" is also the O-ring's return
        // (Fiend Hunter).
        private static readonly Regex ReturnsItToPlay = Rx(
            @"return (?:it|them|that card|those cards|the exiled cards)[\w ,']{0,40}to the battlefield");

        // Either one may be the target, so the creature half is still an answer (Savior of Ollenbock).
        private static readonly Regex BattlefieldOrGraveyard = Rx(
            @"\bcreature from the battlefield or creature cards? from (?:a|any|target player's|an opponent's) graveyard");

        private static readonly Regex TargetsAGraveyard = Rx(
            @"creature cards? from[\w ']{0,25}graveyard|target creature card");

        // The amount may stand before the destination, with a long filler (Slash of Light), or after it
        // (Repentance). Each creature hitting itself is a Wipe, whatever qualifies it (Solar Blaze, The
        // Akroan War).
        private static readonly Regex DamageEqualTo = Rx(
            @"deals? damage equal to [\w' ,\-]{0,110}to (?:(?:you and )?any (?:other )?target|itself"
            + @"|(?:each of )?(?:two |three |X )?(?:any |another |other |a |up to \w+ )*target[\w ,'-]{0,30}creature"
            + @"|each of up to [\dX]+ targets"
            + @"|that creature(?!'s)"
            + @"|the creature an opponent controls)"
            + @"|(?<!\beach(?: [\w-]{1,15}){0,3} creature )deals? damage to (?:itself|any (?:other )?target|that creature(?!'s)(?: and that player)?"
            + @"|target[\w ,'-]{0,30}creature(?: or planeswalker)?) equal to");

        // The toughness has to go down: "-2/-0" is Pacify's. One creature, because "each creature gets -1/-1"
        // is a Wipe. An Aura never says "target" (Weakness), and one for an artifact or creature says "as
        // long as enchanted permanent is a creature" (Clawing Torment).
        private static readonly Regex ShrinksOneCreature = Rx(
            @"target [\w -]{0,28}(?<!non)creature[\w ' -]{0,28}(?<!you control )gets? [+-][\dX]+/-[1-9X]"
            + @"|(?:enchanted creature|otherwise, it|as long as enchanted permanent is a creature, it) gets [+-][\dX]+/-[1-9X]");

        // Any counter that takes toughness, put or distributed (Contagion):
        // - the first may go on the card itself (Serrated Biskelion), but one on a creature you control is
        //   the price of something (Defiant Greatmaw);
        // - later, on a creature already named (Giant Oyster);
        // - on a creature chosen first (Attempted Murder).
        private static readonly Regex ShrinkCounters = Rx(
            @"put(?:s)? (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? on "
            + @"(?:[\w ,'\-/]{0,40}(?:target|up to)(?! [\w -]{0,28}creature you control)|enchanted creature)"
            + @"|at the beginning of each of your draw steps, put a -1/-1 counter on that creature"
            + @"|\bchoose target creature\. [^\n]{0,120}\bput (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? on that creature"
            + @"|distributes? (?:a|an|two|three|four|\d+|x) -[\dX]+/-[1-9X] counters? among");

        // It answers only what chose to come at you (Palazzo Archers). A target attacking creature is aimed,
        // and stays (Desert).
        private static readonly Regex DamageToWhatAttacksYou = Rx(
            @"^whenever an? [^\n,]{1,40} attacks you\b[^\n,]{0,40}, [^\n]*?\bdeals? [^\n.]{0,60}?damage[^\n.]{0,40}? to (?:that creature|it)\b[^\n]*",
            RegexOptions.Multiline);

        // False when the card destroys and exiles no creature: the tag then came from damage, a fight, a
        // shrink or an edict.
        private static bool OnlyAnswersNobody(string text)
        {
            bool sawOne = false;

            foreach (Match match in AimedAtACreature.Matches(text))
            {
                sawOne = true;
                if (!AnswersNobody.IsMatch(BattlefieldOrGraveyard.Replace(match.Value, "creature from the battlefield")))
                {
                    return false;
                }
            }

            return sawOne;
        }

        // One point from a token is the token's, not the card's (Tibalt, Rakish Instigator). Two or more
        // still count (Roxanne's Meteorite).
        private static readonly Regex TokenPing = Rx(
            @"""[^""]{0,160}\bthis token[^""]{0,60}deals? 1 damage[^""]*""");

        // The spell removes nothing by itself (Season of the Bold). A permanent with the same trigger does
        // (Surtr).
        private static readonly Regex SpellDamageOnYourNextCasts = Rx(
            @"[^.\n]*whenever you cast [^,\n]{0,40}spell[^.\n]{0,60}deals? (?:\d+|x) damage[^.\n]*\.?");
    }
}
