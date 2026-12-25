using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Burn"/>. The rulings are in
    /// docs/ontology/Burn.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Burn, both ways round. The old punishers name a face as "that
        // permanent's controller", and a card that killed the permanent
        // first is charging for the kill rather than burning. See the two
        // patterns for the ruling and the seven cards it turns on. A shield on
        // the card itself is none: see ShieldAgainstTargetingTheCard.
        // The creature that is really a burn spell. See GoneAtEndOfTheTurn.
        // …and what a TOKEN does is the token's. Asked by stripping and
        // re-asking, so a card that makes a pinging token AND burns on a
        // line of its own keeps the tag it earned on the second.
        // …nor damage or a drain that waits on another member of a TRIBE.
        // See BurnOnATribe.
        // …nor the EXCESS of a kill handed to the controller. See
        // ExcessDamageToTheController; the card is asked again without it.
        // …nor the charge on a player beside a kill. See ChargeBesideAKill.
        // …nor a punisher on the card's own combat. See OwnCombatPunisher.
        // …nor one behind a card of a tribe revealed or cast. See BurnOnATribeCard.
        // …nor a player paid in cards for the life. See DrawsForTheLife.
        // A punisher on an opponent's own SACRIFICE was vetoed here from
        // 2026-10-16 ("0 of 3", but two of the three drained nobody) until
        // 2026-11-06, when it was ruled Burn like every other punisher
        // ("Burn, veto tolto": Vengeful Tracker against Nazgûl Battle-Mace).
        private static bool IsBurn(Card card, string text)
        {
            bool burns = BurnPatterns.Any(p => p.IsMatch(text)) || PunishesTheController(text)
                || AttacksOnceAndIsGone(card, text);

            return burns
                && DealsDamageOfItsOwn(text)
                && (!BurnsOnATribeItDoesNotMake(card, text) || BurnsWithout(BurnOnATribe, card, text))
                && BurnsWithout(ExcessDamageToTheController, card, text)
                && (!ChargeBesideAKill.IsMatch(text) || StillBurns(card, WithoutTheChargeBesideAKill(text)))
                && BurnsWithout(OwnCombatPunisher, card, text)
                && BurnsWithout(BurnOnATribeCard, card, text)
                && BurnsWithout(DrawsForTheLife, card, text);
        }

        private static bool BurnsWithout(Regex clause, Card card, string text) =>
            !clause.IsMatch(text) || StillBurns(card, clause.Replace(text, " "));

        private static bool StillBurns(Card card, string rest) => IsBurn(new OneAbility(card, rest), rest);

        private static bool DealsDamageOfItsOwn(string text)
        {
            if (!DamageFromSomethingItMade.IsMatch(text))
            {
                return true;
            }

            string itsOwnDamage = DamageFromSomethingItMade.Replace(text, " ");
            return BurnPatterns.Any(p => p.IsMatch(itsOwnDamage)) || PunishesTheController(itsOwnDamage);
        }

        private static bool PunishesTheController(string text) =>
            DamageToTheirController.IsMatch(ShieldAgainstTargetingTheCard.Replace(text, " "))
            && !ChargesForAKillItJustMade.IsMatch(text);

        private static bool AttacksOnceAndIsGone(Card card, string text)
        {
            if (card.MacroType != MacroType.Creature)
            {
                return false;
            }

            string itsOwnText = Quoted.Replace(text, " ");
            return (GoneAtEndOfTheTurn.IsMatch(itsOwnText) && Hasty.IsMatch(itsOwnText))
                || card.Keywords?.Any(HastyAndGoneKeywords.Contains) == true;
        }

        // [\dX] rather than \d so a scaling burn spell counts: Blaze and Fireball
        // say "deals X damage", and matching only literal numbers left them as
        // Removal without being Burn once damage started reading as Removal —
        // an ontology that contradicted itself on the same sentence.
        //
        // Worth 15 recovered against 9 wrongly fired on the reviewed set, which
        // is thin: it is here for the consistency, not for the score. The wider
        // Burn problem — "each" in the object list tagging mass damage as
        // Burn, 37 false positives against 22 hand-tagged cards — was left
        // to the user then and SETTLED 2026-09-15, see the paragraph below
        // and Burn.md.
        // Burn is damage aimed at a FACE. Damage pointed at a creature is how
        // the game kills creatures and is already Removal; reading it as Burn
        // as well is what gave the tag 129 false positives, Explosive Shot and
        // Fanged Flames among them. Two shapes qualify: a player named as the
        // target, and the sweeper that catches players on its way past —
        // Inferno's "each creature and each player", which is Wipe AND Burn,
        // while a sweeper that only hits creatures is Wipe alone. Ruled
        // 2026-09-15.
        //
        // "damage to you" is deliberately absent: a painland, Ancient Tomb and
        // Juzam Djinn charge themselves, and self-damage is a price the same
        // way a self-mill or a sacrifice cost is. Precision 58.7% -> 86.3%.
        private static readonly Regex[] BurnPatterns =
        [
            // The AMOUNT and the FACE, both read as widely as the game
            // writes them. Every widening here was a card the rule already
            // agreed with and simply could not read: "half X damage,
            // rounded down" (Banshee), "each of X targets" (Firestorm),
            // "any OTHER target" (Screaming Nemesis, Self-Destruct), "each
            // OTHER opponent" (Parapet Thrasher), "defending player"
            // (Ghost-Spider), "the player" (Monsoon), "them" (Vexing
            // Arcanix) and "the controller of" (Suffocation).
            // "FIVE TIMES X damage to each of up to X targets" (Crackle with
            // Power, untagged by hand 11-13) is Firestorm's damage to each of
            // X targets, ruled Burn and Removal 2026-12-13 (Burn.md), read
            // 2026-12-14; the only card with "times X damage".
            Rx(@"deals? (?:half |\w+ times )?[\dX]+(?: plus \d+)? damage(?:, rounded (?:down|up),)? to " + BurnTarget + @"\b"),
            Rx(@"deals? that much damage to " + BurnTarget + @"\b"),
            Rx(@"deals? [\dX]+ damage to [\w ,]{0,45}each (?:player|opponent)"),
            // "Each opponent loses 2 life" is a Lava Spike at every face at
            // once; the game just declined to call it damage. 18 of the 27
            // reviewed cards that say it are hand-tagged Burn, and every one
            // of them was being missed. Ruled 2026-09-15.
            //
            // ONE point of life is a rider, not a burn. Ruled 2026-09-20
            // after measuring the family: eleven reviewed cards drain
            // exactly one and carry no Burn tag (Agate-Blade Assassin,
            // Al Bhed Salvagers, Ebony Charm, Nafs Asp, Sanguine Syphoner,
            // Venerated Stormsinger and five more), against two that do —
            // and one of those two, Susurian Voidborn, is word for word
            // Al Bhed Salvagers. From TWO the tag stands, and X counts
            // because X is not one (Northern Air Temple). The subject list
            // is spelled out so that "you lose 2 life" stays a price.
            Rx(LosesLifeSubject + @" ?loses? (?:[2-9]|\d\d+|x) life"),
            // An EXCHANGE of life totals is life the opponent loses,
            // ruled 2026-11-08 ("Burn"), when Steal stopped taking
            // anything but a permanent: Mirror Universe, Mister Negative,
            // Psychic Transfer and Profane Transfusion, Steal by hand
            // until then and all four named in the question. A
            // REDISTRIBUTION is the same exchange among any number of
            // players, read 2026-12-19 (Reverse the Sands, Burn by hand
            // 12-18, the one card written so).
            Rx(@"exchange life totals|redistribute any number of players' life totals"),
            // …unless the one point comes AGAIN AND AGAIN. Revised
            // 2026-09-29 ("ripetuto sì, singolo no"): since 09-23 the
            // human had tagged twelve of sixteen repeated one-point drains
            // Burn (Vengeful Bloodwitch, Raven of Fell Omens, Wispdrinker
            // Vampire, Mirkwood Bats …), against the 09-20 threshold. A
            // trigger or an activation on the same LINE makes it repeated;
            // an enters or dies trigger, or a spell, drains once and stays
            // the rider the threshold refuses.
            Rx(@"(?:\bwhenever\b|\bat the beginning of\b|^[^\n:""]{1,70}:)[^\n]*?"
                + LosesLifeSubject + @" ?loses? 1 life", RegexOptions.Multiline),
            // An enters drain on a permanent that RETURNS ITSELF to hand
            // is cast again, and so repeats — the dash reading of Riders
            // of Rohan (2026-10-13), applied to Intimidation Campaign on
            // 2026-10-16.
            Rx(@"\benters, [^\n]*?" + LosesLifeSubject + @" ?loses? 1 life[\s\S]*"
                + @"\breturn this \w+ to its owner's hand"),
            // The same life loss sized by a COUNT. Ruled 2026-09-20 and it
            // splits cleanly on WHOSE life it is: four reviewed cards say
            // "YOU lose life equal to" (Reanimate, Lich, Teval, Darkstar
            // Augur) and none is tagged, because that is the price the card
            // charges; seven say somebody else does and six are tagged.
            Rx(LosesLifeSubject + @" ?loses? life equal to"),
            // …and sized by the life just gained: "whenever you gain life,
            // target opponent loses THAT MUCH life" (Enduring Tenacity;
            // 2026-10-16). "That much" is read only here and in the
            // damage-sized shapes below, not after any trigger.
            Rx(@"whenever you gain life\b[^\n]*?" + LosesLifeSubject + @" ?loses? that much life"),
            // …and sized by the damage of the creature an Aura is on,
            // ruled 2026-12-20: the Aura goes on an opponent's creature
            // and charges its controller every time, a punisher like
            // Backfire's. Dealt to it (Ragged Veins) or dealt by it
            // (Visions of Brutality).
            Rx(@"\bwhenever enchanted creature (?:is dealt|deals) damage, its controller loses that much life"),
            // …and sized by the damage this creature is dealt, charged to
            // an opponent: Mogg Maniac's "deals that much damage to target
            // opponent" with the verb of life, ruled 2026-12-20 (Barbed
            // Servitor). "You lose that much life" stays a price.
            Rx(@"\bwhenever this creature is dealt damage, (?:target|each) opponent loses that much life"),
            // HALF their life, aimed at an opponent, is always Burn —
            // ruled 2026-10-16 ("sempre Burn") on Aphelia, Rush of Dread,
            // Unstoppable Slasher and Grievous Wound against Alpharael and
            // Betor, which were handed back. "Its OWNER" stays out: it is
            // Personal Incarnation charging the player who owns it. "EACH
            // PLAYER" was out too, for Shahrazad, until 2026-11-29 (B,
            // "Burn, come each player loses 2", asked on Scourge of the
            // Skyclaves, Burn by hand): the halving that takes you too is
            // read as "each player loses 2 life" already is. Shahrazad's
            // "each player who doesn't win the subgame" never matched.
            Rx(@"(?:each opponent|target opponent|target player|that player|\bthey|defending player|each player)"
                + @" loses? half their life"),
            // Damage DIVIDED among "targets" — bare, so a face can be one of
            // them. Ruled 2026-09-20: five of the six reviewed cards written
            // that way are tagged (Fireball, Rolling Thunder, Pyrotechnics,
            // Meteor Shower, Mogg Mob), while all seven that say "among
            // target CREATURES" are not, because those can never reach a
            // player. The lookahead is Fiery Justice, the sixth, which the
            // human ruled an exception ON PURPOSE: it hands the opponent
            // back exactly the five life it dealt, so the count is zero.
            // The amount may be a count: Orca, Siege Demon's "damage equal
            // to its power divided … among any number of targets"
            // (2026-10-23, tagged by hand).
            Rx(@"damage (?:equal to [\w' ,+/]{0,70}? )?divided (?:evenly,? )?(?:rounded down,? )?(?:as you choose )?"
                // "among UP TO EIGHT targets" (Blaster Hulk, 2026-10-16).
                // "among ONE OR TWO targets" (Ral, Monsoon Mage, Burn by hand,
                // reviewed 11-03; read 2026-11-05 under this same ruling).
                // Family: 10 cards, 1 reviewed (Ral, tagged). The nine
                // unreviewed ones gain Burn: Forked Bolt, Electrolyze, Arc
                // Mage, Chandra's Pyrohelix, Twin Bolt, Skarrgan Hellkite,
                // Fire // Ice, Samut the Tested, Death to Our Enemies.
                + @"among (?:any number of|one, two, or three|one or two|up to \w+|\w+) targets\b"
                + @"(?![^\n]{0,40}gains? [\dX]+ life)"),
            // The same damage with the word order the other way round —
            // "deals damage TO that player EQUAL TO the number of artifacts
            // they control" — which the rule below could not read at all.
            // Twelve of the eighteen reviewed cards written this way were
            // already tagged and the human ruled the other six in on
            // 2026-09-20, the upkeep punishers among them.
            // A "who" clause may run longer: Spiteful Repossession's "to
            // each opponent WHO CONTROLS MORE LANDS THAN YOU equal to the
            // difference" (2026-10-23).
            Rx(@"deals? damage to [\w ,'-]{0,40}" + BurnTarget + @"(?: who\b[\w ,'-]{0,50}|[\w ,'-]{0,20}) equal to"),
            // Damage sized by a COUNT rather than a digit. The rule for this
            // already existed and fed Removal alone, so Cat-Gator's "damage
            // equal to the number of Swamps to any target" was read as a kill
            // and not as a burn. 11 of 12 such cards are tagged. The window
            // was 45 characters and Summon: Bahamut puts 52 between the two
            // halves ("the total mana value of other permanents you
            // control"), and Cyclone names the creatures before the players.
            // The count may be of +1/+1 COUNTERS, whose signs and slash the
            // window did not admit, and the creatures may be qualified before
            // the players — "to each creature WITHOUT FLYING and each player"
            // runs to 33 characters (Magmasaur, ruled Wipe and Burn with the
            // rest of the symmetric sweepers on 2026-09-27).
            // A player named only as the CONTROLLER of the creature hit
            // is no face (Lothlórien Blade's "to target creature
            // defending player controls", untagged by the human on
            // 2026-09-29), hence the lookahead.
            // The verb may be the bare infinitive a card HANDS to a
            // creature, read 2026-12-08: Pandemonium's "that creature's
            // controller may have it DEAL damage equal to its power to any
            // target", Removal and Burn
            // by hand on 12-06. Family: 1 reviewed card, tagged; Goblin
            // Razerunners ("to target player or planeswalker"),
            // unreviewed, gains the tag.
            Rx(@"deals? damage equal to [\w' ,+/]{0,70}to [\w ,'-]{0,40}" + BurnTarget + @"\b(?! controls?\b)"),
            // Life paid to keep something from happening is life lost.
            // Ruled 2026-09-20 with the rest of Burn: Breathstealer's Crypt,
            // Sirocco and Cleansing all charge a player life to stop the
            // card, and all three are tagged. Restricted to SOMEBODY ELSE
            // paying, so an additional cost you pay stays a price.
            // The threshold applies here too, with one escape: a single
            // point charged FOR EACH of something is not one point at all
            // (Cleansing charges one per land destroyed).
            // A WARD paid in life is the reminder "counter it unless that
            // player pays 2 life", and protects the creature rather than
            // burning anybody: 0 of the 6 reviewed ward-life cards are
            // tagged for it (Zul Ashur, Sire of Seven Deaths, Nine-Fingers
            // Keene …), Gev and Invasion of Karsus for other lines. 2026-10-16.
            // The same shield written out for the player and every permanent
            // ("counter THAT SPELL OR ABILITY unless that player pays 4
            // life") is Parnesse, the Subtle Brush, tagged Protection only
            // (2026-10-23).
            Rx(@"(?<!counter (?:it|that spell(?: or ability)?) )unless (?:that player|they|any player|its controller) pays? (?:[2-9]|\d\d+|x) life"
                + @"|for each[^\n.]{0,70}unless (?:that player|they|any player|its controller) pays? [\dX]+ life"
                // The same charge written as a choice, "MAY PAY N life. IF
                // THEY DON'T", ruled 2026-12-08 ("Burn, = unless"):
                // Umbilicus' "that player may pay 2 life. If they don't, they
                // return a permanent", Burn by hand on 12-06, named; Meathook
                // Massacre II (09-23, Wipe), reviewed without Burn before the
                // 2026-11-06 definition, handed back with it. 3 reviewed cards
                // say it; the third, Tempest Efreet, is an ANTE card and keeps no
                // tag (the veto at the top of Classify, confirmed the same day).
                // Not the "If they DO … Otherwise" form: Zur's Weirding pays
                // to mill somebody else's draw, a price, and Bronze Tablet
                // and Dash Hopes were not asked.
                + @"|\b(?:that player|they|each opponent|target (?:opponent|player)|any player|its controller|each player) may pay (?:[2-9]|\d\d+|x) life\. "
                + @"if (?:they|that player) (?:don't|doesn't)\b"),
            // …and the same charge handed in quotes to the creature an
            // Aura is on, whose controller is the "you" who pays every
            // upkeep (Morgul-Knife Wound, 2026-10-14). The plain upkeep
            // drain handed over the same way is the repeated point of
            // 2026-09-29: Clawing Torment's enchanted PERMANENT has "At the
            // beginning of your upkeep, you lose 1 life" (tagged 2026-10-23;
            // Relic Bane gives it to an artifact), read by the next rule.
            Rx(@"enchanted (?:creature|permanent|artifact|land)\b[^""\n]{0,40}\bhas ""[^""\n]*"
                + @"\b(?:unless you pay (?:[2-9]|\d\d+|x) life)"),
            // …and the same upkeep drain handed to creatures that are not
            // enchanted, read 2026-12-12: Olinda the Oblivious' "Each of those
            // creatures has 'At the beginning of your upkeep, you lose 2
            // life'", Burn by hand. The family
            // "has/have 'at the beginning of your upkeep, you lose N life'"
            // is 4 reviewed cards, all tagged (Olinda, Clawing Torment, Relic
            // Bane, Withercrown), and 1 unreviewed that is proposed already
            // (Pillory of the Sleepless). It SUPERSEDES the "you lose N life"
            // half of the enchanted rule above, taken out the same day:
            // measured, no card moved without it.
            Rx(@"\b(?:has|have) ""at the beginning of your upkeep, you lose [\dX]+ life\b"),
            // An EMBLEM handed to an opponent burns them on every upkeep
            // (Chandra, Awakened Inferno, tagged 2026-10-20). One that YOU
            // get and that only prevents damage is none (Ajani Steadfast).
            Rx(@"(?:each|target) (?:opponent|player) gets an emblem with ""[^""]*"
                + @"\b(?:deals? [\dX]+ damage to you|you lose [\dX]+ life)"),
            // …and a TOKEN handed to an opponent that burns its controller on
            // every upkeep, ruled 2026-11-24 ("1 che si ripete"): Relic Robber's
            // "that player creates a 0/1 … token with 'At the beginning of your
            // upkeep, this token deals 1 damage to you'", Burn by hand, the one
            // card the store words so (see DamageFromSomethingItMade).
            Rx(@"\b(?:that player|target (?:opponent|player)|each opponent) creates? [^""\n]{0,100}tokens? with "
                + @"(?:""[^""\n]*"" and )?""[^""\n]*\bat the beginning of your upkeep, this token deals? [\dX]+ damage to you"),
            // Life or a sacrifice, whoever is asked: the punisher above with
            // the source's controller named as the victim (Archfiend of
            // Spite, "loses that much life unless they sacrifice that many
            // permanents", 2026-10-20). Seven reviewed punishers written
            // this way, all seven tagged.
            Rx(@"\bloses? (?:that much|[\dX]+) life unless (?:they|that player) sacrifices?\b"),
            // The life loss at the END of a list of things the opponent
            // does: "sacrifices a creature of their choice, discards a
            // card, and loses 4 life" (Dusk Mangler). Ruled 2026-10-23
            // ("Sì, Burn"), Scarring Memories corrected with it. The
            // threshold holds: Mind Drain's one point is not here.
            Rx(@"\b(?:each|target|an) (?:opponent|player)s? (?:sacrifices?|discards?|mills?)\b[^.\n]{0,90}, and loses? (?:[2-9]|\d\d+|x) life"),
            // "Any number of target creatures, planeswalkers, AND/OR
            // PLAYERS", then the damage (Soulfire Eruption, 2026-10-20).
            Rx(@"\btarget [\w ,]{0,40}\band/or players\b[^\n]{0,200}\bdeals? damage\b"),
            // A hasty TOKEN gone at the next end step is the Viashino's
            // burn made by another card, ruled 2026-10-14 for the whole
            // family ("tutta la famiglia Burn"): Urabrask's Forge, and
            // Balduvian Dead and Daring Piracy handed back with it.
            // A token COPY given haste is the same since 2026-10-23
            // ("tutto allineato" with Ball Lightning, encore and unearth):
            // Kiki-Jiki, Hate Mirage, Mimic Vat, encore handed out by
            // Graywater's Fixer, and the token populate makes (Determined
            // Iteration). A creature the card only TAKES is read by the
            // patterns below: from the library (2026-10-27), a graveyard,
            // a hand or the command zone (2026-11-06). One taken from an
            // OPPONENT is Removal beside the Steal, not burn (Slave of
            // Bolas, 2026-11-06).
            Rx(@"\b(?:create\b[^\n]{0,200}?\btokens?|populate)\b[^\n]{0,200}?\bhaste\b[^\n]{0,160}?"
                + @"\b(?:(?:sacrifice|exile) (?:it|them|that token|those tokens|the token|the tokens)"
                + @"|return (?:it|them|that token|those tokens) to (?:its|their) owner'?s hand)"
                + @" at the beginning of the next end step"),
            // …and one out of your LIBRARY counts as made, ruled
            // 2026-10-27 ("Allarga la regola alla libreria"): milled
            // (Random Encounter, by name), exiled off the top (Anzrag's
            // Rampage) or searched for (Zirilan of the Claw), the three
            // reviewed cards with the wording, two realigned. The command
            // zone is the next pattern's (Hellkite Courser).
            Rx(@"(?:\blibrar(?:y|ies)\b|\bmilled\b)[^\n]{0,250}?\bonto the battlefield\b[^\n]{0,250}?\bhaste\b"
                + @"[^\n]{0,250}?\bnext end step\b"),
            // …and one out of a GRAVEYARD, a HAND or the COMMAND ZONE. The
            // graveyard was ruled 2026-11-05 ("Anche preso è Burn", Balduvian
            // Atrocity against Shallow Grave and Corpse Dance), the rest
            // 2026-11-06 with the Burn definition: the body that attacks once
            // and is gone is the damage, wherever it came from — Through the
            // Breach and Sneak Attack from the hand, Hellkite Courser's
            // commander, and the return to hand or to the command zone at the
            // end step (Swift Warkite, as Anzrag's Rampage already was). Gone
            // may be in the quotes the creature is given (Terminal Velocity's
            // "At the beginning of your end step, sacrifice this permanent").
            // Out by the words, as the definition has it: a card that is no
            // CREATURE card (Arms Race's and Kami of Industry's artifact, Moira
            // and Teshar's nonland permanent), and a creature taken from an
            // OPPONENT, whose attack is Act of Treason's — the sacrifice that
            // follows is Removal (the stolen creature sacrificed, in the Removal
            // table).
            // Nor a creature card of one TYPE, ruled 2026-11-06 ("regola
            // tribale anche qui", Incandescent Soulstoke's Elemental card
            // from the hand): only a tribal deck feeds it, the exception the
            // burn on a tribe keeps (BurnOnATribe). The type is the
            // capitalised word in front of "creature card"; Soulstoke is the
            // one card of 32053 it reaches, and no library rule names a type.
            // The keyword handed to a tribe stays (Dregscape Sliver, Sliver
            // Gravemother: of the tribe, so on themselves, Burn by hand).
            Rx(@"\b(?:return|put) [^.\n]{0,60}\b(?<!(?-i:\b[A-Z][a-z]+) )(?:creature cards?|commanders?)\b[^.\n]{0,80}\b(?:graveyards?|hand|command zone)\b"
                + @"[^.\n]{0,40}\b(?:onto|to) the battlefield\b"
                + @"[^.\n]{0,60}\.[^\n]{0,200}?\bhaste\b[^\n]{0,200}?"
                // Each alternative is one a card needs, neutralised 2026-11-06;
                // "this permanent", "your end step" before, and "return" or
                // "the creature" after the step went red on nothing and were
                // taken out (no card moved).
                + @"(?:\b(?:sacrifice|exile|return) (?:it|them|that creature|the creature)\b[^\n]{0,60}\bnext end step\b"
                + @"|\b(?:next|your) end step, (?:sacrifice|exile) (?:it|them|that creature|this permanent)\b)"),
            // …the creature cards chosen first and "the other" returned
            // sentences later, read 2026-11-12 on Wake to Slaughter
            // ("Choose up to two target creature cards in your graveyard.
            // … Return the other to the battlefield under your control. It
            // gains haste. Exile it at the beginning of the next end
            // step", Reanimate and Burn by hand, 1 of 1).
            Rx(@"\btarget creature cards? in your graveyard\.[^\n]{0,120}\breturn the other to the battlefield\b[^\n]{0,40}\bhaste\b[^\n]{0,20}\bexile it at the beginning of the next end step"),
            // …one put TAPPED AND ATTACKING from a hand and returned at the
            // next end step, ruled 2026-11-28 ("Burn: … per le carte",
            // Ilharg, the Raze-Boar; "Burn: vale ogni mano", Zara,
            // Renegade Recruiter's "creature card from it", the defending
            // player's hand). It attacks once and is gone, as Sneak Attack's
            // does. Another ruling of that day stands for the bodies a card
            // creates and for Arthur, Marigold Knight (off the library, gone at
            // end of combat). 2 of 2 by hand; the tribal guard of the rule above
            // holds.
            Rx(@"\b(?<!(?-i:\b[A-Z][a-z]+) )creature card from (?:[\w' ]{0,30}\bhand|it)\b[^.\n]{0,80}\bonto the battlefield\b"
                + @"[^.\n]{0,80}\btapped and attacking\b[^.\n]{0,80}\.\s?return (?:it|that creature|the creature) to [\w' ]{0,20}\bhand"
                + @" at the beginning of the next end step"),
            // …and the haste granted on another line: Purphoros, Bronze-
            // Blooded's "Other creatures you control have haste" beside its
            // Sneak Attack, read 2026-11-29 (Burn and Cheat by
            // hand, 1 of 1).
            Rx(@"\bcreatures you control have haste\b[\s\S]*\bput [^.\n]{0,60}\bcreature cards?\b[^.\n]{0,80}\bhand\b"
                + @"[^.\n]{0,40}\bonto the battlefield\b[^.\n]{0,60}\.\s?sacrifice it at the beginning of the next end step"),
            // …and the COPY of a creature spell given haste and sacrificed
            // at the end step, the token copy of 2026-10-23 made from a
            // spell: Choreographed Sparks' second mode, Burn by hand (read
            // 2026-11-28, 1 of 1).
            Rx(@"\bcopy target creature spell\b[^\n]{0,60}\bhaste\b[^\n]{0,80}\bsacrifice this token\b"),
            // …and the token copy whose going-away sits INSIDE the quotes
            // it is given, ruled 2026-12-12 ("Burn a tutte e tre",
            // asked on Kindle the Inner Flame against Electroduplicate and
            // Chandra, Flameshaper): "a token that's a copy of target
            // creature you control, except it has haste and 'At the
            // beginning of the end step, sacrifice this token.'" Mirage
            // Phalanx, the whole token-maker in the quotes a soulbond
            // grants, "Exile it at end of combat.", is reached by the same
            // answer. 4 of 4 reviewed are Burn by hand. The broad family
            // (a token copy with haste, gone at the end of the turn) was 20
            // tagged against 5 untagged before the ruling; March from Velis
            // Vel (lands become copies, no token) and Esper Terra (a copy of
            // an enchantment) stay out and are not asked for.
            Rx(@"\btoken that's a copy of [^\n""]{0,100}?\bhaste and ""at the beginning of (?:the|your) end step, "
                + @"(?:sacrifice|exile) (?:this|that) token\.""|\btoken that's a copy of [^\n]{0,100}?\bhaste\b[^\n""]{0,40}"
                + @"\. exile it at end of combat\."""),
            // …everybody's LIFE TOTAL brought down: to a count of creatures (Biorhythm), to a
            // single digit (Sway of the Stars, Worldfire), to the lowest one (Repay in Kind).
            // Not to the highest, which only gains life (Arbiter of Knollridge).
            // Captive Audience's "your life total becomes 4" stays a known disagreement
            // (Burn.md).
            Rx(@"\beach player's life total becomes (?:the number of\b|the lowest\b|\d\b)"),
            // …and the damage a source "would deal to you" sent back at its
            // CONTROLLER, ruled 2026-12-12 (New Way Forward, Burn by hand
            // 12-09): "deals that much damage to that source's controller",
            // the face the old punishers name as "that permanent's
            // controller" (DamageToTheirController). Eye for an Eye says it
            // word for word: untagged 09-02, before the 2026-11-06
            // definition, and Burn by hand since the review of 12-13.
            Rx(@"\bdeals? that much damage to that source's controller\b"),
            // …and damage aimed at ANY target REDIRECTED to another one, a
            // creature, a planeswalker or a player, ruled 2026-12-19
            // (Captain's Maneuver, Burn by hand 12-15: "solo se devia danno
            // altrui"). Damage aimed at the card itself or at you and sent on
            // to any target is a shield, as Tephraderm's is (Glarecaster,
            // Mirrorwood Treefolk, Zhalfirin Crusader: 0 of 3 reviewed
            // tagged; Harm's Way, Shining Shoal, Ward of Piety unreviewed).
            Rx(@"damage that would be dealt to target creature, planeswalker, or player this turn is dealt to another target creature, planeswalker, or player instead"),
            // …and a BID of life the opponent can win to stop the card:
            // Mages' Contest, "you and target spell's controller bid life
            // … the high bidder loses life equal to the high bid. If you win
            // the bidding, counter that spell", Burn by hand 12-15 under
            // "life paid to stop the card" (Burn.md). Family: 1 reviewed
            // card, tagged, 0 unreviewed. Illicit Auction, the other card
            // that bids life (Steal alone, reviewed 09-08), bids for a
            // creature instead of against a spell and does not match.
            Rx(@"\bbid life\b[^\n]{0,400}?\bcounter that spell\b"),
            // …and damage handed to a target CHOSEN BEFORE the amount is
            // known: Erratic Explosion's "choose any target. Reveal cards …
            // deals damage equal to that card's mana value to that
            // permanent or player", Burn and Removal by hand 12-15, "any
            // target" read as the face it can be (Burn.md, Faces). Family:
            // 1 reviewed card, tagged; Blast of Genius, Explosive
            // Revelation, Heretic's Punishment and Riddle of Lightning,
            // unreviewed, gain the tag. "To that permanent or player" on
            // its own was measured and rejected: 6 tagged of 18 reviewed,
            // the twelve untagged being damage doublers and prevention
            // (Furnace of Rath, Benevolent Unicorn, Quest for Pure Flame).
            Rx(@"\bchoose any target\b[^\n]{0,300}?\bdeals? damage\b[^.\n]{0,100}?\bto that permanent or player\b"),
            // …and a token that is no copy, with haste and the sacrifice in
            // the quotes it is given: Sparkspitter's "create a 3/1 red
            // Elemental creature token named Spark Elemental. It has trample,
            // haste, and 'At the beginning of the end step, sacrifice this
            // token.'", Burn by hand 12-17 under the made-by-the-card ruling
            // of 2026-10-14 and its quoted-sacrifice reading of 2026-12-12.
            // The family of every token made with haste is 47 tagged of 100
            // reviewed, so only this quoted wording is read: 1 reviewed
            // card, tagged.
            Rx(@"\bcreate [^\n""]{0,150}\btoken\b[^\n"".]{0,100}\.\s?it has [^\n""]{0,60}\bhaste\b[^\n""]{0,30}"
                + @"""at the beginning of (?:the|your) end step, (?:sacrifice|exile) this token\."""),
            // …and the keyword that does it, handed to OTHER cards: unearth
            // in the graveyard (Dregscape Sliver, Sedris, Ghost Ark), blitz
            // on the creature spells you cast (Henzie). The cards that have
            // it themselves are asked by keyword (HastyAndGoneKeywords).
            // "If it has unearth" (Meticulous Excavation) gives nothing.
            Rx(@"\b(?:cards?|spells?)\b[^.\n]{0,60}?\b(?:has|have|gains?) (?:unearth|blitz|encore|dash)\b"),
            // "Loses 1 life FOR EACH card type" is not the one-point rider
            // the threshold above refuses — the count is what it is
            // multiplied by (Polluted Cistern, Fandaniel). The subject is
            // asked for the same reason as everywhere else in this tag:
            // Reign of Terror charges YOU two life for each creature it
            // killed, and that is the price of a Wrath.
            Rx(LosesLifeSubject + @" ?loses? [\dX]+ life for each"),
        ];

        /// <summary>Every way the game names a FACE as the thing damage lands
        /// on. "Any target" is in it because a card that may point at a player
        /// is Burn as well as Removal, which is the ruling Burn has carried
        /// since 2026-09-15.</summary>
        private const string BurnTarget =
            @"(?:any (?:other )?target|target player|target opponent|each player|each opponent"
            + @"|each other (?:player|opponent)|that player|defending player|the player|them"
            + @"|each of (?:up to )?(?:[\dX]+|\w+) targets|the controller of|its controller"
            // 2026-10-14: Chandra, Hope's Beacon's "each of UP TO TWO targets"
            // and Invasion of Regatha's "another target BATTLE OR opponent".
            + @"|(?:another )?target battle or opponent"
            // 2026-10-16: Aurelia, the Law Above's "to each of your opponents".
            + @"|each of your opponents"
            // 2026-10-23: Coalborn Entity's "target creature token, player, or
            // planeswalker".
            + @"|target creature token, player"
            // 2026-11-05: a player in an "EACH OF UP TO" list of separate targets,
            // "it deals 1 damage to each of up to one target creature, up to one
            // target player, and/or up to one target planeswalker" (Volatile
            // Arsonist, Burn by hand, reviewed 11-05), read under the Coalborn
            // Entity / Soulfire Eruption rulings above. Family of one by wording.
            + @"|each of up to \w+ target [\w ]{1,20}, up to \w+ target player"
            // 2026-11-05: the player a card CHOSE earlier, "choose another target
            // player. The Lord of Pain deals damage equal to that spell's mana value
            // to the chosen player" (Burn by hand, reviewed 10-26). Family: 3 cards
            // deal damage to "the chosen player" (Saskia the Unyielding and Stuffy
            // Doll, unreviewed, gain Burn); Sawhorn Nemesis (reviewed, untagged)
            // only DOUBLES damage dealt to the chosen player and never matches.
            + @"|the chosen player"
            // 2026-11-10, two faces the list did not name, each tagged Burn by hand
            // on 11-06 and a family of one: "UP TO ONE target player" on a loyalty
            // ability that comes again (Chandra, Dressed to Kill's +1), and "an
            // opponent CHOSEN AT RANDOM" (Zaffai, Thunder Conductor's 10 damage).
            + @"|up to one target (?:player|opponent)|an opponent chosen at random"
            // 2026-12-08: Oath of Mages' "The first
            // player may have this enchantment deal 1 damage to THE SECOND
            // PLAYER", every upkeep, Burn by hand on 12-06 (a point that comes
            // again). Family of one: Cruel Entertainment names "the second
            // player" and deals no damage.
            + @"|the second player)";

        /// <summary>The players a life-loss clause can name, with room for the
        /// relative clause the modern templating puts between the subject and
        /// the verb — "each opponent WHO DOESN'T loses 2 life" (Fandaniel),
        /// "each opponent sacrifices a creature of their choice AND loses 3
        /// life" (Summon: Anima), "each player WHO OWNS A SPELL YOU CAST THIS
        /// WAY loses life equal to its mana value" (Kefka). A clause opened by
        /// "who" or "dealt" may run longer (Gollum, Obsessed Stalker's "each
        /// opponent DEALT COMBAT DAMAGE THIS GAME BY A CREATURE NAMED …", 2026-10-14);
        /// widening every subject to 90 instead reached Scarring Memories'
        /// "sacrifices …, discards a card, and loses 3 life", then untagged and
        /// ruled Burn on 2026-10-23 — that list has a rule of its own in the
        /// Burn table, so the subjects stay at 45. "Its
        /// OWNER" joined the same day, for a spell cast from an opponent's
        /// library (The Ruinous Powers). "Half their life" is read apart, with a
        /// narrower subject list — see the Burn table.</summary>
        private const string LosesLifeSubject =
            @"(?:each opponent|target opponent|target player|that player|that opponent|each player"
            + @"|its controller|its owner|they|defending player|the chosen player|that spell's controller"
            // 2026-11-29 (A, "Burn, come ogni punitore", asked on Revenge of
            // Ravens): the controller of the creature that attacks you, blocks or
            // dies is a face. Revoked that afternoon on Baneblade Scoundrel and
            // ruled again the same session, narrower: "se è grande o ripetuto e
            // non su attacco o blocco specifico" — never on the card's OWN combat,
            // see OwnCombatPunisher.
            + @"|that creature's controller)"
            + @"(?: (?:who|dealt)\b[\w ,'-]{0,90}|[\w ,'-]{0,45})\b";

        // Damage aimed at THAT PERMANENT'S CONTROLLER, which is how the old
        // punishers name a face: Psychic Venom, Ankh of Mishra, Dingus Egg and
        // Staff, Haunting Wind, Seizures, Orcish Mine, Artifact Possession,
        // Stinging Licid. Ten of the seventeen reviewed cards written this way
        // are tagged.
        // "IS DEALT TO that spell's controller" is the passive voice of the
        // same thing: Reverberation turns a sorcery round on the player who
        // cast it, which is a Lava Spike they wrote themselves.
        // "ENCHANTED artifact's controller" is the Aura's way of naming the same
        // face (Gremlin Infestation's "deals 2 damage to enchanted artifact's
        // controller", Burn by hand 12-17, the Artifact Possession ruling of
        // 2026-09-20; the one card in the store written so). "Enchanted X's
        // controller" on its own was measured and rejected: 18 tagged of 33
        // reviewed, every kind of Aura line (Dance of the Dead, Slow Motion,
        // Paralyze), so only the damage dealt to it is read. "Is dealt to that
        // SOURCE's controller" is the 2026-12-13 "that source's controller" in the
        // passive voice: Reflect Damage, the one card so worded, reviewed 09-08
        // before that ruling and without Burn, proposed as a hand-tag change.
        private static readonly Regex DamageToTheirController = Rx(
            @"(?:deals?|is dealt) (?:[\dX]+|that much|half [\dX]+)? ?damage[\w ,'-]{0,40}to "
            + @"(?:(?:that|the) (?:creature|land|artifact|permanent|spell)|enchanted (?:creature|land|artifact|permanent))'s controller"
            + @"|damage[\w ,'-]{0,80}is dealt to that (?:creature|land|artifact|permanent|spell|source)'s controller");

        // A SHIELD ON THE CARD, not a burn: "whenever a spell deals damage to THIS
        // creature, this creature deals that much damage to that spell's
        // controller" only answers whoever aims at the card and sends the damage
        // back at the source's controller, a protection that discourages
        // targeting it. Ruled 2026-12-17 ("ha una protezione che disincentiva il
        // bersagliarlo"), Tephraderm, reviewed 12-15 without Burn: the one card in
        // the store worded so (0 reviewed tagged, 1 untagged, 0 unreviewed).
        // Narrow on purpose. "Whenever this creature is dealt damage, it deals that
        // much damage to any target" stays Burn (Brash Taunter, Screaming Nemesis:
        // 9 of 10 reviewed cards that say it are tagged, and Jackal Pup, the one
        // untagged, hits YOU), and so does Eye for an Eye's "that source's
        // controller": a shield that protects the player, not the card. Blanked
        // and the card asked again.
        private static readonly Regex ShieldAgainstTargetingTheCard = Rx(
            @"\bwhenever an? (?:spell|creature|source|permanent)\b[^.\n]{0,40}?\bdeals? (?:combat )?damage to "
            + @"this (?:creature|permanent|artifact|enchantment|land), this (?:creature|permanent|artifact|enchantment|land) "
            + @"deals that much damage to that (?:spell|creature|source|permanent)'s controller\.?");

        // …and the other seven, which are the same words hanging off an ANSWER.
        // Ruled 2026-09-20: a card that kills the permanent and then charges its
        // controller for it is a removal spell with a bonus, not a burn spell —
        // Detonate, Icequake, Cinder Cloud, Stench of Evil all destroy first,
        // and Misthios's Fury and Wisecrack shoot the creature first. Read
        // across sentences, because the kill and the charge are rarely in the
        // same one.
        // The verb is often ELIDED on the second half — Judgment Bolt says
        // "deals 5 damage to target creature AND X damage to that creature's
        // controller" with no second "deals" — so it is optional here. The
        // opening alternative has already established that a kill came first.
        //
        // A LAND is in the list since 2026-11-06 ("Mai Burn, terre comprese",
        // asked on Detonate against Choking Sands): the charge on a kill is a
        // rider whatever was killed, and 12 of 12 reviewed removal riders were
        // untagged. That OVERTURNS the 2026-09-20 land exception, which had
        // tagged Choking Sands, Icequake (one point, once: under the threshold
        // anyway), Stench of Evil and Orcish Mine; the four were handed back.
        // EXCESS damage handed on to the controller was read as the burn that
        // goes past the kill (Gandalf's Sanction, 2026-10-14) until 2026-11-12,
        // and is never Burn since — see ExcessDamageToTheController.
        private static readonly Regex ChargesForAKillItJustMade = Rx(
            @"(?:destroy|exile|deals? [\dX]+ damage to target creature"
            + @"|damage equal to [\w' ]{0,25}to itself)"
            + @"[\s\S]{0,160}(?:deals? )?(?:[\dX]+|that much|half [\dX]+)? ?(?<!\bexcess )damage"
            + @"[\w ,'-]{0,40}to (?:that|the) (?:creature|land|artifact|permanent|spell)'s controller");

        // EXCESS DAMAGE DEALT TO THE CONTROLLER is never Burn, ruled 2026-11-12
        // ("L'eccesso non è mai Burn"), overturning the 2026-10-14 reading
        // of Gandalf's Sanction: Pigment Storm, Removal alone by hand;
        // Gandalf's Sanction and Ravenous Tyrannosaurus, Removal and Burn
        // before, handed back; Flame Spill and Ram Through lose the proposal.
        // Blanked and the card asked again, so a burn of its own elsewhere
        // stays. The note of that day on a large charge ("tipo 4+") was closed
        // on 2026-12-13: a charge beside a kill is a rider at any amount (see
        // ChargeBesideAKill).
        private static readonly Regex ExcessDamageToTheController = Rx(
            @"(?:if [^.\n]{0,60}, )?excess damage is dealt to (?:that|the) (?:creature|permanent|planeswalker)'s controller instead\.?");

        // A CHARGE ON A PLAYER BESIDE A KILL is a rider on the kill, the rule
        // of 2026-11-06 ("Mai Burn, terre comprese") read in the two shapes
        // ChargesForAKillItJustMade does not. Ruled 2026-11-28 ("Rider anche a
        // parte", asked on Bedeck // Bedazzle): DAMAGE to a player on a separate
        // target of the same spell — Bedazzle's "Destroy target nonbasic land.
        // Bedazzle deals 2 damage to target opponent or planeswalker" (named),
        // The Fall of Kroog's "that player" (handed back 11-28), Angrath's Fury and
        // Extended Absence (unreviewed). Ruled 2026-11-29 (C, "Rider anche la
        // vita", then "Rider sempre, vita e danno": no threshold, confirmed on
        // 2026-12-13 when the 11-12 note on 4+ was closed): the LIFE the
        // controller loses — "Destroy target creature. Its controller loses 2
        // life" (Bitter Downfall, Liliana, Death
        // Mage, Exterminate!, Dalek Drone, Suspended Sentence, Inevitable Defeat:
        // 6 of 6 Burn by hand, handed back without it). A target that is a CARD
        // is no kill (Klothys, God of Destiny, Burn by hand). The charge may sit
        // on the next line only an ability word away (Foolish Fate's Infusion):
        // a line of its own is another ability or another mode (Consuming
        // Sinkhole, Invader Parasite, Nicol Bolas's −9, and Mage Hunters'
        // Onslaught's "whenever a creature blocks this turn, its controller
        // loses 1 life", the blocker's), four cards the first draft took. Two
        // guards were tried and neutralised the same day, a GRAVEYARD target
        // beside the card and a charge inside a trigger: neither turned a test
        // red and no card moved without them. Only the charge is blanked, and the
        // card is asked again, so a burn of its own elsewhere stays.
        private static readonly Regex ChargeBesideAKill = Rx(
            @"(?<kill>\b(?:destroy|exile) target (?![^.\n]*\bcards?\b)[^.\n]*\.(?:[^\n]{0,60}?|\n[\w' ]{1,20} — ))"
            + @"(?<charge>[^.\n]*\b(?:deals? [\dX]+ damage to (?:target (?:player|opponent)|that player|each opponent)"
            + @"|(?:its controller|that player|that creature's controller) loses? [\dX]+ life)\b[^.\n]*\.?)");

        /// <summary>The text with every charge beside a kill blanked out and the
        /// kill kept. See ChargeBesideAKill.</summary>
        private static string WithoutTheChargeBesideAKill(string text) =>
            ChargeBesideAKill.Replace(text, match => match.Groups["kill"].Value + " ");

        // A PUNISHER ON THE CARD'S OWN COMBAT is never Burn. Ruled 2026-11-29 in
        // the Burn session, after ruling A ("that creature's controller" is a
        // face) was revoked on Baneblade Scoundrel and asked again card by card:
        // "se è grande o ripetuto e non su attacco o blocco specifico". The
        // charge on the controller of the creature that blocks THIS creature,
        // that it blocks or damages, is the card's combat, at any size: Vicious
        // Battlerager's 5 and Meglonoth's power are out with Gloom Sower's 2.
        // Named without Burn: Gloom Sower, Vicious Battlerager and Bellowing
        // Fiend ("whenever this creature deals damage to a creature", Burn since
        // 09-08, "senza rimetterlo in review"); Baneblade Scoundrel's "a creature
        // blocking this creature dies" was already untagged. Assembled Alphas,
        // Death Charmer, Flayed Nim and Meglonoth, unreviewed, follow. The same
        // charge on ANY creature's combat or death repeats and stays Burn: Gimli,
        // Carnage Gladiator and Tetsuko Umezawa, Pursuer named, with Heat of
        // Battle, Dingus Staff and Revenge of Ravens. The size that makes a
        // one-time punisher Burn is 3, ruled the same day ("3+", Impending
        // Doom's 3 on its creature's death): no card in the store charges 2
        // once in this shape, so the classifier does not read the threshold.
        // "Attacks" is not among the verbs: no card charges the controller of
        // "that creature" when this one attacks, there being no other creature.
        private static readonly Regex OwnCombatPunisher = Rx(
            @"\bwhenever (?:this creature|a creature blocking this creature)\b[^.\n]{0,40}?"
            + @"\b(?:blocks|becomes blocked|deals (?:combat )?damage to a creature|dies)\b[^.\n]{0,100}?"
            + @"\b(?:that creature's controller loses|damage to that creature's controller)\b[^.\n]*\.?");

        // Damage a TOKEN does, printed inside the quotes the token is created
        // with. Ruled 2026-09-20 with the opposite answer to the one Tokens
        // gives: the card makes a body, and what the body then does is the
        // body's. Eight reviewed cards create the 0/1 Wizard that pings on every
        // noncreature spell and none of the eight carries Burn. Keyed on "THIS
        // TOKEN", so an ability granted to a creature you already control keeps
        // the tag: Black Mage's Rod says "this creature" and Fire Whip burns on a
        // line of its own.
        // The LIFE LOSS a created token's quoted ability does is the token's too,
        // read once the repeated one-point drain became Burn (2026-09-29): Keimi,
        // the Frog token Tatsunari makes, drains on every enchantment spell, and
        // that is the Frog's, the same evening the human ruled Smaug's Treasures
        // Smaug's and not There and Back Again's. A keyword may come before the
        // quotes (Kaito, Dancing Shadow's Drone "with deathtouch and", 2026-10-14).
        // An EMBLEM is not a body: it cannot be answered and it never dies, so the
        // damage it deals is the card's burn, ruled 2026-11-24 ("Tutti Burn"):
        // Narset of the Ancient Way's "Whenever you cast a noncreature spell, this
        // emblem deals 2 damage to any target" (Burn by hand), and with it Koth,
        // Fire of Resistance's Mountain, Chandra, Spark Hunter's artifact and
        // Karn, Living Legacy's tap (untagged by hand before that day, named);
        // Ral, Izzet Viceroy, unreviewed, follows. This overturns the emblem half
        // of the 2026-09-20 key; the emblem handed to an opponent (Chandra,
        // Awakened Inferno, 2026-10-23) needs no lookbehind of its own any more.
        // A token the OPPONENT creates, whose quoted ability damages its own
        // controller ("you" in the quote), is the drain the card put on them, ruled
        // 2026-11-24: Relic Robber's Goblin Construct, "that player creates a 0/1 …
        // token with 'At the beginning of your upkeep, this token deals 1 damage to
        // you'", Burn by hand ("1 che si ripete").
        private static readonly Regex DamageFromSomethingItMade = Rx(
            @"(?<!\bthat player creates? [^""\n]{0,100}tokens? with (?:""[^""\n]*"" and )?)"
            + @"""[^""]{0,160}\bthis token[^""]{0,60}deals? [\dX]+ damage"
            + @"|\btokens? with (?:[\w ,]{0,40} and )?""[^""]{0,200}\bloses? [\dX]+ life[^""]*""");

        // Damage or a drain that fires when ANOTHER MEMBER OF A TRIBE enters,
        // attacks or dies waits on cards the card is not, so only a tribal deck
        // feeds it: ruled 2026-10-13 on the drain (Obyra, Dreaming Duelist's
        // "Whenever another Faerie you control enters, each opponent loses 1
        // life": "dipendono da condizioni esterne") and 2026-12-20 on the damage
        // (Boggart Cursecrafter, Aether Charge, Crossbones). A Villain is a tribe
        // like any other (2026-12-13). The type is the capitalised word, so
        // "another creature you control" — any body at all — is not here
        // (Thunder of Unity keeps Burn), nor is a basic land type, which no
        // tribal deck is built around (Valakut's Mountains). A card that MAKES
        // that tribe itself enables its own trigger and keeps it (Aatchik's
        // Insects, Boggart Mischief's Goblins, Criminal Enterprise's Villain),
        // and so does one that IS of the tribe and says "a", not "another" — it
        // fires on itself (Leeching Sliver, Sanctum Seeker, Defiant Thundermaw).
        private static readonly Regex BurnOnATribe = Rx(
            @"^whenever (?<another>another|a|an|one or more(?: other)?) "
            + @"(?!creatures?\b|nontoken\b|tokens?\b|(?:plains|island|swamp|mountain|forest)s?\b)(?<tribe>(?-i:[A-Z])[a-z]+?)s? "
            + @"(?:creatures? )?you control (?:enters?|attacks?|dies|die|is put into a graveyard from the battlefield)"
            + @"[^\n]*\b(?:loses? [\dX]+ life|deals? [\dX]+ damage)[^\n]*",
            RegexOptions.Multiline);

        // The same wait on a card OF A TRIBE that is not on the battlefield: one
        // revealed from the hand, read 2026-11-10 ("Tribale fuori, come
        // Reanimate"; Invasion of the Giants' "you may reveal a Giant card from
        // your hand. When you do, this Saga deals 2 damage to target opponent"),
        // and a spell of the tribe cast, ruled 2026-12-20 (Gev, Scaled Scorch's
        // "Whenever you cast a Lizard spell, Gev deals 1 damage to target
        // opponent"). The card that waits is never the one revealed or cast, so
        // the guards of BurnOnATribe do not apply. Case-sensitive like
        // TribalCard, because the tribe is the capitalised word.
        private static readonly Regex BurnOnATribeCard = new(
            @"\breveal an? " + ACreatureType + @" card from your hand\. (?i:when|if) you do, [^.\n]*\.?"
            + @"|^Whenever you cast an? " + ACreatureType + @" (?:creature )?spell\b[^\n]*?"
            + @"\b(?i:loses? [\dX]+ life|deals? [\dX]+ damage)[^\n]*",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        /// <summary>"Target player draws three cards and loses 3 life" is never
        /// Burn, ruled 2026-10-16 ("mai Burn"): the life is what the cards cost,
        /// whoever is pointed at. Insatiable Avarice, Unscrupulous Contractor
        /// and Vault Plunderer were already untagged. Blanked and asked again,
        /// so Ob Nixilis, the Adversary keeps Burn through its +1.
        /// <para>EXCEPT a VARIABLE X pointed at a player, ruled 2026-11-05 ("Sì:
        /// target player + X = Burn", asked on Eldritch Pact against Pact of the
        /// Serpent and Monumental Corruption): "TARGET PLAYER draws X cards and
        /// loses X life" can be large and can be an opponent, so it is Burn.
        /// "Mai Burn" (2026-10-16) still holds for a fixed N (Sign in Blood, Blood Pact, Insatiable
        /// Avarice, Vault Plunderer) and for YOU drawing X and losing X (Cut of
        /// the Profits, Estinien Varlineau, The Speed Demon, Painful Truths).
        /// Family measured: 4 cards say "target player draws X cards and loses X
        /// life" (Eldritch Pact, Pact of the Serpent, Monumental Corruption,
        /// Damnable Pact); the 5 "you draw X cards and lose X life" ones are not
        /// Burn either way (Estinien, Graveborn Muse, The Speed Demon, Painful
        /// Truths, Savanti Romero): no Burn rule reads them, so the veto does not
        /// name them. A "you draw X" alternative was tried and neutralised: nothing
        /// went red, a dead alternative.</para></summary>
        private static readonly Regex DrawsForTheLife = Rx(
            @"draws? (?:a|an|one|two|three|four|five|six|seven|\d+) cards? and loses? [\dX]+ life");

        /// <summary>True when the card has damage or a drain on another member
        /// of a tribe it neither makes nor is. See BurnOnATribe.</summary>
        private static bool BurnsOnATribeItDoesNotMake(Card card, string text) =>
            BurnOnATribe.Matches(text).Any(m =>
            {
                string tribe = Regex.Escape(m.Groups["tribe"].Value);
                bool makesIt = Rx(@"\bcreate[^.\n]*\b" + tribe + @"s?\b[^.\n]*\btokens?\b").IsMatch(text);
                bool isIt = !m.Groups["another"].Value.Contains("other", StringComparison.OrdinalIgnoreCase)
                    && Rx(@"\b" + tribe + @"\b").IsMatch(card.TypeLine ?? string.Empty);
                return !makesIt && !isIt;
            });

        // A creature with HASTE that is gone at the end of the turn it arrived
        // is a burn spell with legs. Ruled 2026-09-20: it attacks once and then
        // it is not there any more, so what it really did was put its power on
        // a face — Ball Lightning, Spark Elemental, Blistering Firecat,
        // Groundbreaker, Lightning Skelemental. The human extended the ruling
        // the same day to the ones that BOUNCE rather than die, which is the
        // same turn and the same attack: Viashino Sandstalker, Archwing Dragon,
        // Glitterfang and the rest of the Viashinos.
        //
        // Asked of the card with QUOTED text blanked out, because a drawback in
        // quotes is another creature's: Strago and Relm's free cast off an
        // opponent's library may turn out a creature with haste and "At the
        // beginning of the end step, sacrifice this creature.", one outcome of
        // three, and stays out (2026-12-13).
        // "YOUR end step" too, found 2026-09-29 on Fleeting Effigy, which the
        // human had tagged Bounce and ruled "come il viashino".
        private static readonly Regex GoneAtEndOfTheTurn = Rx(
            @"at the beginning of (?:the (?:next )?|your )end step, (?:sacrifice this creature"
            + @"|return this creature to (?:its|their) owner'?s hand)");

        private static readonly Regex Hasty = Rx(@"\bhaste\b");

        // The same creature by keyword, ruled 2026-10-23 ("Sì, sempre Burn" for
        // encore, then "tutto allineato" for the rest): each of these gives the
        // card haste and takes it away at the next end step — dead, exiled or
        // back in hand. Asked by KEYWORD because Phyrexian Dragon Engine,
        // Ziatora's Envoy and Broodmate Tyrant print theirs without the
        // reminder. Creatures only: Mask of the Jadecrafter's unearth returns
        // an artifact nobody attacks with.
        private static readonly HashSet<string> HastyAndGoneKeywords =
            new(["Unearth", "Encore", "Blitz", "Dash"], StringComparer.OrdinalIgnoreCase);
    }
}
