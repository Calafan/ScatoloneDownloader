using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The rule table — one entry per effect, a card gets the effect if ANY of its
    /// patterns hit — and the guards that are asked outside it. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // One entry per effect; a card gets the effect if ANY of its patterns hit.
        private static readonly (CardEffect Effect, Regex[] Patterns)[] Rules;

        // All seven are the SAME ARRAY the table holds, looked up once —
        // hoisted out of it for the same reason as MillPatterns and
        // ReanimatePatterns: the vetoes that strip a tag re-ask its own patterns
        // against the text with the offending shape blanked out, so a card that
        // selects on one line and makes bodies on another keeps what it earned.
        private static readonly Regex[] FilterPatterns;

        private static readonly Regex[] BurnPatterns;

        private static readonly Regex[] WipePatterns;

        private static readonly Regex[] DiscardPatterns;

        private static readonly Regex[] BouncePatterns;

        private static readonly Regex[] ManaFixingPatterns;

        private static readonly Regex[] CheatPatterns;

        // Sadistic Simulation's chapter III, in the Filter table (and in Cheat's
        // until 2026-11-03).
        private static readonly Regex ExileThatManyAndPlayOne = Rx(
            @"exile that many cards from the top\. you may play one of those cards without paying its mana cost");

        // A STATIC CONSTRUCTOR rather than field initialisers, and that is
        // forced by the split: initialisers run in textual order within a file but
        // in UNSPECIFIED order across the files of a partial class, so this table —
        // which reads two dozen pattern arrays that now live in the other files —
        // could be built from nulls. Every field initialiser is guaranteed to have
        // run before a static constructor body, so this is the one place the order
        // is safe.
        static EffectClassifier()
        {
            Rules =
            [
                (CardEffect.Tokens, TokenPatterns),

                // Mass removal first (a wiper also reads as removal; both are fine).
                // Mass DAMAGE is the oldest wiper wording there is and was missing
                // entirely: Earthquake, Crypt Rats and Fire Magic sweep a board
                // without the word "destroy" appearing anywhere. [\dX] because the
                // interesting ones scale — "deals X damage to each creature".
                // Every one of these used to stop at the first adjective, which is
                // where half the sweepers in the game put one: "destroy all WHITE
                // permanents" (Anarchy), "destroy all GREEN creatures" (Perish),
                // "1 damage to each WHITE AND/OR BLUE creature" (Evaporate). Widened
                // 2026-09-15, together with the two other ways a board gets emptied —
                // returning it all to hand, and making everybody sacrifice.
                //
                // Widened again 2026-09-27, where 46 of the 73 disagreements on
                // 6,321 reviewed cards were: the sweeper was there and the words
                // around it were one more than the rules allowed.
                //   a TYPE LIST     — "destroy all artifacts, CREATURES, and
                //                     lands" (Jokulhaups, Nevinyrral's Disk) put a
                //                     comma before the noun;
                //   EACH            — "destroy EACH creature with mana value X or
                //                     less" (Wave of Terror, Wrath of the Skies,
                //                     Selective Obliteration) is "all" by another
                //                     word, and so is "destroy THOSE creatures";
                //   a BARE PLURAL   — "white creatures get -1/-1" (Dread of Night),
                //                     "creatures your opponents control get -1/-1"
                //                     (Seeker's Folly, Sephiroth, Wail of War) and
                //                     "other creatures get -2/-2" (Harvester of
                //                     Misery) never say all or each, and the
                //                     singular "each non-Dragon creature GETS -X/-X"
                //                     (Exude Toxin, Nuclear Fallout) nor the -1/-1
                //                     COUNTER on each creature (Harbinger of Night);
                //   the AMOUNT      — "damage EQUAL TO ITS POWER to each other
                //                     creature" (Showstopping Surprise, Waltz of
                //                     Rage), "THAT MUCH damage" (Territorial
                //                     Aetherkite), "damage to each creature ... equal
                //                     to" (Volcanic Eruption), X "DIVIDED among all
                //                     creatures" (Dwarven Catapult), and a player
                //                     hit "AND EACH CREATURE THAT PLAYER CONTROLS"
                //                     (Mob Verdict, Heart of Bogardan);
                //   AIRBEND ALL     — Avatar's Wrath;
                //   the SACRIFICE   — "sacrifices ALL creatures they control"
                //                     (Living Death, Destined Confrontation), "HALF"
                //                     or "A THIRD" of them (Zodiark, Pox), Balance's
                //                     "sacrifice creatures THE SAME WAY".
                // Four shapes match the words and are not this tag, each read where
                // it is asked: the plural shrink stops at "target creatures" (that
                // is Miasma Demon's Removal), at "creatures YOU CONTROL" (Vampirism,
                // Vibrating Sphere) and at ATTACKING creatures (Wind Shear); damage
                // to each other creature YOU CONTROL is Cinder Giant's price; CARDS
                // in a graveyard are not the board (Yggdrasil, Zombie Mob). The
                // combat-only and the dexterity sweepers are read after the
                // table, in Classify.
                (CardEffect.Wipe, [
                    Rx(@"(?:destroy|exile) (?:all|each)(?: (?!attached\b)[\w-]{1,15},?){0,4}(?: and| or)? (?:creature|permanent)"
                        // The creatures that CREWED it are your own, exiled and
                        // returned (Golden Argosy, untagged; 2026-10-14).
                        + @"(?![\w ]{0,12}\bcards?\b)(?!s? (?:of the chosen type|you control|chosen this way|that crewed))"
                        + @"(?!s? with (?:the same name|that name|the most votes))"
                        // Permanents NAMED one by one are the card's own tokens (Wirefly Hive).
                        + @"(?!s? named\b)"),
                    // "Those creatures" is not a board when they are ONE per
                    // opponent: Highcliff Felidar's "for each opponent, choose a
                    // creature … Destroy those creatures" is Removal alone by hand
                    // (2026-10-20), read 2026-10-27.
                    Rx(@"(?<!don't )(?<!for each opponent, choose a creature [^.\n]{0,80}\. )destroy those creatures"
                        + @"|airbend all(?: [\w-]{1,15}){0,3} creatures"),
                    // The shrink on a group named by what it IS, not by a colour
                    // or a controller: Bloodline Culling's "Creature TOKENS get
                    // -2/-2 until end of turn" (Removal and Wipe by hand,
                    // 2026-11-05, 1 of 1 reviewed), the sibling of "white
                    // creatures get -1/-1" above. The tokens of both sides are
                    // swept, so "you control" keeps it out like the plural
                    // shrink. It reaches two unreviewed statics (Illness in the
                    // Ranks, Virulent Plague); a -1/-0 stays Pacify's.
                    Rx(@"\bcreature tokens(?! you control\b)(?: you don't control)? get -[\dX]+/-[1-9X]"),
                    // The card swept away WITH the board, read 2026-10-30: Fraying
                    // Line's "exile this artifact and each creature without a rope
                    // counter on it" and Gideon, the Oathsworn's −9 "exile Gideon
                    // and each creature your opponents control", both Wipe by hand
                    // (2 of 2). Defiant Vanguard's "destroy it and ALL creatures it
                    // blocked this turn" is its own block, not a board. A type list
                    // may stand before the creature, read 2026-11-08: Ajani,
                    // Strength of the Pride's "exile Ajani and each ARTIFACT AND
                    // creature your opponents control" (Wipe by hand, 1 of 1).
                    Rx(@"\b(?:destroy|exile) (?!target\b)[\w,' ]{1,40} and each (?:other )?(?:[\w-]+(?:,| and| or) ){0,3}creature\b(?! you control)"),
                    // Three more boards read 2026-11-12, one reviewed card each,
                    // Wipe by hand and never proposed: the card listed first with
                    // a comma (Sphere of Annihilation's "exile this artifact, all
                    // creatures and planeswalkers with mana value …"), every
                    // creature phased out for as long as the card stays, the
                    // O-ring phasing of Removal.md over the whole board (Out of
                    // Time), and every creature dealing its power to itself (Solar
                    // Blaze; Repentance's TARGET creature stays Removal, and
                    // DamageEqualTo does not read "each creature" for it).
                    Rx(@"\bexile this \w+, all creatures\b(?! you control)"
                        + @"|\ball creatures\b[^.\n]{0,40}\bphase out until this \w+ leaves the battlefield"
                        // …and the same board held out by whatever says
                        // "permanents can't phase in", ruled 2026-11-29 (2 of 2,
                        // both named): The City on the Edge of Forever's chapter
                        // I, "All artifacts and creatures phase out. Create a 0/1
                        // … token with "Permanents can't phase in."" (Wipe instead
                        // of Bounce), and Disciple of Caelus Nin, whose "all
                        // permanents … that weren't chosen this way phase out"
                        // keeps five a player like a Cataclysm keeps four.
                        // Teferi, Timeless Voyager's "until the end of your next
                        // turn, they can't phase in" is a turn, not a board, and
                        // stays out.
                        + @"|\ball(?: [\w-]{1,15},?){0,4}(?: and| or)? (?:creatures|permanents)\b[^.\n]{0,80}\bphase out\.[^.]{0,80}\bpermanents can't phase in\b"
                        // A board put under the libraries is a board exiled, read
                        // 2026-11-29: Terminus and Hallowed Burial, "Put all
                        // creatures on the bottom of their owners' libraries"
                        // (no reviewed card, never proposed).
                        + @"|\bput all(?: [\w-]{1,15}){0,3} creatures on the (?:top|bottom) of their owners' libraries"
                        // …a qualified one too, ruled 2026-11-24: The Akroan War's
                        // chapter III, "each TAPPED creature deals damage to itself
                        // equal to its power" (Wipe by hand, not Removal).
                        + @"|\beach(?: [\w-]{1,15}){0,3} creature deals damage to itself equal to its power"),
                    // The power may go UP while the toughness goes down: Flowstone
                    // Slide's "All creatures get +X/-X" kills the same board. Not
                    // the creatures that share a TYPE with one (Crown of Suspicion).
                    Rx(@"(?<!target |attacking |blocking )\bcreatures\b(?:(?! you control\b| with the same name\b| that share a creature type\b)[^.\n]){0,60}? get [+-][\dX]+/-[1-9X]"),
                    // RADIANCE that deals damage is a sweep of a colour, ruled
                    // 2026-12-23: the target only picks which one (Brightflame,
                    // Cleansing Beam). Removal stays for the target.
                    Rx(@"\bdamage to target creature and each other creature that shares a color with it"),
                    Rx(@"\beach(?: [\w-]{1,15}){0,3} creature\b(?:(?! you control\b)[^.\n]){0,60}? gets (?:twice )?-[\dX]+/-[1-9X]"),
                    Rx(@"-1/-1 counters? on each(?: [\w-]{1,15}){0,3} creature\b(?! you control)"),
                    // "X PLUS 2 damage" is an amount too (Let the Galaxy Burn, Wipe
                    // by hand, read 2026-11-03), and so is "TWICE X damage"
                    // (Nylea's Intervention's mode, Wipe by hand, read 2026-11-29;
                    // 15 of 15 reviewed "damage to each creature with" are Wipe).
                    Rx(@"deals? (?:(?:twice )?[\dX]+(?: plus [\dX]+)? |that much )?damage (?:equal to [^.\n]{1,60}? )?to each(?: [\w/-]{1,20}){0,4} creature\b(?!s? you control)"),
                    Rx(@"damage to [^.\n]{1,60}\band each creature (?:that player|they)\b[^.\n]{0,40}controls?"
                        + @"|damage divided [^.\n]{0,30}among all creatures"
                        // …and the same side swept after a kill with a count of
                        // its own: Fear, Fire, Foes!'s "X damage to target
                        // creature AND 1 DAMAGE TO EACH OTHER CREATURE WITH THE
                        // SAME CONTROLLER", tagged Wipe by the human on 2026-09-29.
                        // Widened 2026-11-03 to any second amount "AND n DAMAGE TO
                        // EACH … creature", whoever controls it: Seismic Wave's
                        // "2 damage to any target and 1 damage to each nonartifact
                        // creature target opponent controls", The Fall of Kroog's
                        // "3 damage to that player and 1 damage to each creature
                        // they control" (6 of 6 reviewed without "deals" in front
                        // are Wipe by hand). Creatures you control stay out.
                        + @"|\band (?:an additional )?[\dX]+ damage to each(?: [\w/-]{1,20}){0,4} creature\b(?!s? you control)"),
                    // "+1/+1" may stand between the creature and the hand (Wave
                    // Goodbye's "each creature without a +1/+1 counter on it",
                    // 2026-10-14).
                    // Your OWN creatures returned are no board swept, read
                    // 2026-12-08: Denizen of the Deep's "return each other
                    // creature you control to its owner's hand" (untagged by hand,
                    // 1 of 1 with "you control" there; Bounce already left it out).
                    // The hand may come FIRST, ruled 2026-12-06 ("= Evacuation"):
                    // Noetic Scales' "return to its owner's hand each creature that
                    // player controls with power greater than …" (Wipe and Bounce by
                    // hand, 1 of 1; Engulf the Shore and Profaner of the Dead, the
                    // other two so worded, unreviewed).
                    Rx(@"return (?:all|each)(?![\w ,-]{0,30}attached to)[\w ,-]{0,30}(?:permanent|creature)(?!s? you control\b)s?[\w ,'+/-]{0,40}to (?:their owners'|its owner's) hands?"
                        + @"|return to (?:its owner's|their owners') hands? (?:each|all)(?: [\w-]+){0,2} (?:creature|permanent)s?\b"),
                    // Two more ways to empty the board, read 2026-10-14: every
                    // permanent of a player SHUFFLED into the library (Teferi,
                    // Temporal Pilgrim's -12), and all but the creatures chosen
                    // destroyed (Mount Doom, Duneblast, Divine Reckoning). The
                    // library may be "their library", read 2026-11-08: Collision of
                    // Realms' "each player shuffles all creatures they own into their
                    // library" (Wipe by hand, 1 of 1). A guard against creature
                    // CARDS shuffled back was tried and dropped: no card in the
                    // store is written so, a dead alternative.
                    // RULED 2026-11-08 ("-Wipe, resta Pacify"): "any number of
                    // TARGET tapped creatures turned face down" (Illithid Harvester,
                    // Wipe here from 2026-10-14) is targets picked one by one, like
                    // Phyrexian Purge's "destroy any number of target creatures"
                    // (Removal by hand, 27 of 29 reviewed with that phrase untagged
                    // Wipe), and the 2/2 left face down is Pacify's.
                    Rx(@"shuffles? (?:each|all) [\w ]{0,20}(?:permanents?|creatures?)[^.\n]{0,40} into (?:its owner's|their owners'|their) librar"
                        + @"|\bdestroy the rest\b"),
                    // ONE creature each is an edict and is Removal, ruled 2026-09-27
                    // after the hand tags split three to two on the same sentence
                    // (Abyssal Gatekeeper against Accursed Marauder): "un singolo
                    // sacrifice lo mettiamo removal". Two or more each, or all, or
                    // the rest, empties the board. Two wordings read on 2026-10-17,
                    // each of which had held Wipe only through the land-sweep
                    // alternative overturned that day: Restore Balance puts
                    // Balance's line the other way round ("sacrifice creatures and
                    // discard cards the same way"), and Death Cloud's "sacrifices X
                    // creatures" closes a list of what each player loses.
                    // RULED 2026-11-08 ("Wipe da solo"): two or more creatures, or
                    // half of them, from ONE side is the same Wrath as from every
                    // side — Portal to Phyrexia's "each opponent sacrifices three
                    // creatures" (Wipe by hand), Jecht's two, Rush of Dread's half
                    // and Make an Example's pile (Removal by hand until that day,
                    // handed back); Removal keeps the single creature. And Call to
                    // the Void's TWO creatures each player chooses, one of theirs and
                    // one of somebody else's (Wipe by hand, 1 of 1), read the same
                    // day — The Horus Heresy's one each stays Removal's edict.
                    // Not an edict of PERMANENTS of the victim's choice
                    // (annihilator, 0 of the 8 reviewed; Lord Xander's "half the
                    // nonland permanents", 0 of 1): they give lands or tokens.
                    // "THAT MANY creatures", as many as the Zombies you sacrificed, is
                    // a count of two or more as well, ruled 2026-11-24 (Ravenous
                    // Rotbelly, Wipe by hand: "each opponent sacrifices that many
                    // creatures of their choice", Removal by hand until that day).
                    Rx(@"(?:each opponent|target opponent|target player) sacrifices (?!(?:a|an|one|the|that(?! many)|it|this)\b)[\w ]{0,20}creatures\b"
                        + @"|each opponent sacrifices the creatures in their chosen pile"
                        + @"|chooses a creature they control and a creature they don't control\.[^\n]{0,60}\bdestroy each creature chosen this way"),
                    Rx(@"each player[^.\n]{0,120}\b(?:creatures?|permanents?)\b[^.\n]{0,120}sacrifices the rest"
                        + @"|sacrifice creatures (?:and discard cards )?the same way"
                        + @"|each player[^.\n]{0,160}\bsacrifices? (?:all|half|a third of) (?:the |other )?(?:[\w-]+ )?creatures"
                        + @"|each player sacrifices (?!(?:a|an|one|the)\b)[\w ]{0,20}(?:creature|permanent)"
                        + @"|each player [^.\n]{1,100}, (?:then )?sacrifices (?!(?:a|an|one|the|that)\b)[\w ]{0,20}creatures\b"
                        + @"|each player chooses (?:two|three|\d+|x)\b[^.\n]{0,40}creatures they control\. (?:exile|destroy) them"),
                    // …but the SAME edict every turn, for every player, grinds the
                    // board away and is Wipe: Dystopia, The Abyss, ruled 2026-09-27.
                    // One LAND or one ARTIFACT a turn (Mana Vortex, Destructive
                    // Flow, Molder Slug) is the other tags' business, and so is
                    // Nature's Wrath, "that player sacrifices an Island or blue
                    // permanent" whenever one enters: Wipe on 2026-09-27, ruled
                    // LandDestruction alone on 2026-10-17, which took out the only
                    // alternative that read it.
                    // The end step's edict on a turn with NO ATTACK is the same
                    // edict every turn, Wipe alone like Ruthless Winnower's, ruled
                    // 2026-12-19 (Keldon Twilight, Removal alone by hand 12-13):
                    // "if no creatures attacked" asks whether the player attacked,
                    // and is not the combat shape that kills only the creatures
                    // that stayed home (Season of the Witch, Total War;
                    // SweepsOnlyWhatIsInCombat). The one card written so.
                    Rx(@"at the beginning of each (?:player's )?upkeep, (?:that player sacrifices [\w ,-]{0,40}(?:creature|permanent)"
                        + @"|destroy target[^.\n]{0,40}creature that player controls)"
                        + @"|at the beginning of each player's end step, if no creatures attacked this turn, that player sacrifices (?:a|an|one) [\w -]{0,25}creature"),
                    // The old-set sweepers take everything printed in one expansion,
                    // however they word the kill — Golgothian Sylex and City in a
                    // Bottle make the controllers sacrifice. Ruled 2026-09-27.
                    Rx(@"permanents? with a name originally printed in the"),
                    // A permanent sacrificed FOR EACH permanent of a kind is every
                    // one of that kind: Omen of Fire takes all the white ones, ruled
                    // Wipe on 2026-09-28. A LAND paid per creature is a tax (Flooded
                    // Woodlands, Reclamation) and names no permanent here.
                    Rx(@"sacrifices? [^.\n]{0,60}\bpermanent\b[^.\n]{0,30} for each [\w ]{0,20}permanent they control"),
                    // The LANDS swept were a board too from 2026-10-16 ("mettiamo
                    // wipe a tutti questi spacca terra ad area", on Omen of Fire
                    // against Boil) until the ruling was overturned on 2026-10-17
                    // ("ribaltiamo il lavoro sui soli LandDestruction Wipe"), once
                    // the cube report counted Wipe among the creature answers: a
                    // sweep that takes ONLY lands — all lands or all of a basic type
                    // destroyed, exiled or returned (Armageddon, Boil, Sunder), every
                    // land sharing the name (Wake of Destruction), a pile of lands
                    // kept (Natural Balance, Global Ruin), lands sacrificed two or
                    // more each (Tectonic Break, Thoughts of Ruin) — answers no
                    // creature and is LandDestruction alone. The alternative that
                    // read them is gone, and 31 cards left the tag with it, 7 of
                    // them reviewed (Armageddon, Boil, Natural Balance …), which
                    // the human had tagged LandDestruction alone before that day.
                    // A sweep that takes the creatures WITH the lands (Jokulhaups,
                    // Devastation, Balance, Apocalypse, Wildfire's damage) is still
                    // Wipe through the patterns above.
                ]),

                // "Nonland permanent" is how the whole modern O-ring family is worded
                // (Stormplain Detainment, Web Up, Emergency Eject), and reading only
                // the bare "target permanent" left 22 of 31 hand-tagged cards
                // untouched. Ruled 2026-09-15: an answer that can point at ANY
                // permanent is RemovePermanent, not Removal, even when the card that
                // exiles it happens to be aimed at a creature in practice.
                // Recall 29.0% -> 83.9%, 24 wrong -> 12.
                // Read 2026-10-15: a permanent YOU OWN or control is no answer
                // (Despotic Scepter, Staff of Compleation, Telim'Tor's Edict, and
                // the blinks — Felidar Guardian, Displacer Kitten); "destroy up to
                // three OTHER target nonland permanents" is (Soul of Emancipation);
                // and so is the edict whose victim must share the card type of a
                // permanent you chose (Fatal Grudge) — the plain edict of "a
                // permanent of their choice" stays out, 3 reviewed against it
                // (Kefka, Throne of the Grim Captain, annihilator).
                //
                // Read later the same day: the permanent may be narrowed by more
                // than "nonland" — "target LEGENDARY permanent" (Commander Sofia
                // Daguerre), "NONCREATURE permanent" (Extinguisher Battleship),
                // "noncreature, nonland permanent" (Thief of Existence; Molten
                // Collapse, 3:1, handed back). (A bare TOKEN was read here too,
                // Kraul Whipcracker, until 2026-12-13: see the rule below.)
                // A permanent CARD is in a graveyard (Savvy Trader,
                // Split the Spoils). A blink is no answer when the return follows
                // straight on, ", then return it" or ". Return that card"
                // (Eldrazi Confluence, Mistmeadow Vanisher) — a return further
                // off is somebody else's (Unyielding Gatekeeper returns only your
                // own; Dion destroys before it exiles). And The Spot hands its
                // exile back to the owners' hands, which the human tags Bounce.
                //
                // Defined 2026-11-08 from Vindicate (docs/ontology/RemovePermanent.md):
                // somebody else's permanent of ANY type — the card says
                // "permanent", narrowed or not — that YOU choose, taken off the
                // battlefield for good: destroyed, exiled, shuffled away or turned
                // into a Treasure. An edict, where THEY choose, stays out (Shard of
                // the Void Dragon, Lord Xander and Braids corrected by name). An
                // exile its OWNER MAY PLAY for as long as it stays exiled is a
                // bounce with a tax, like airbend (Soul Partition corrected by
                // name to Bounce, Aerial Extortionist was Bounce by hand already).
                (CardEffect.RemovePermanent, [
                    // A COLOUR COUNT may qualify it like "legendary", read
                    // 2026-11-12 on Vanishing Verse's "exile target monocolored
                    // permanent" (RemovePermanent by hand, the one reviewed card
                    // written so).
                    Rx(@"(?:destroy|exile) (?:[\w ]{0,15})?target (?:(?:non[\w-]+|legendary|monocolou?red),? )*permanent"
                        + @"(?!s? you (?:own|control)\b)(?!s? cards?\b)"
                        + @"(?![\w ,]{0,30}(?:,? then return it|\. return (?:it|that card)) to the battlefield)"
                        // " and the top card of your library" may stand before the
                        // period (Suspend Aggression, Bounce, 2026-11-08).
                        + @"(?!s?(?: and [^.\n]{0,40})?\.[^.\n]{0,60}\bits owner may (?:play|cast) it\b)"
                        + @"(?![\s\S]*\breturn the exiled cards? to (?:their|its) owners?'? hands?)"
                        + @"|destroy up to \w+ other target nonland permanents"
                        // …and the O-ring on "UP TO ONE OTHER target nonland
                        // permanent", whose filler is one character past the limit
                        // above, read 2026-12-19 under the O-ring ruling of 2026-11-29
                        // (Removal.md, "For good or given back"): Constable of the
                        // Realm, Removal by hand 11-10, and Aang's Iceberg, Filter
                        // alone by hand 09-10, both reviewed before the O-ring rules
                        // and handed back. Only the O-ring: "exile up to one other
                        // target nonland permanent" is also a blink of your own
                        // (Phelia, The Mind Stone).
                        + @"|exile up to one other target nonland permanent until this (?:creature|enchantment) leaves the battlefield"),
                    // An Aura for ANY permanent that makes it pay its mana cost every
                    // upkeep, ruled 2026-12-19 (Essence Leak, Removal by hand 12-15:
                    // "RemovePermanent", the 2026-11-24 rule on Auras for any
                    // permanent). The one card written so (1 of 1 reviewed).
                    Rx(@"enchanted permanent [\w ]{0,30}, it has ""at the beginning of your upkeep, sacrifice this permanent unless you pay its mana cost\."""),
                    // NB a bare "destroy target token" is NOT here since 2026-12-13
                    // ("Togliamo RemovePermanent a 'target token'",
                    // reversing 2026-10-15): the family measured 2 cards
                    // of 2 (Kraul Whipcracker, RemovePermanent since 2026-09-25;
                    // The Ruinous Wrecking Crew, Removal and Burn by hand, no
                    // RemovePermanent), no unreviewed one. "Target creature token"
                    // (Dogged Hunter) and "target artifact token" (Pinecone
                    // Strike) never matched it and are Removal by hand.
                    //
                    // A permanent SHUFFLED into its owner's library, as a creature
                    // is for Removal (2026-10-14): "the owner of target
                    // nonenchantment permanent shuffles it into their library"
                    // (Audacious Swap, Removal by hand) ruled RemovePermanent alone
                    // on 2026-10-27 ("Solo RemovePermanent"); Chaos Warp and
                    // Oblation follow.
                    Rx(@"owner of target (?:(?:non[\w-]+|legendary),? )*permanent[\w ,-]{0,40} shuffles it into"),
                    // …and one per player, the owners named after the targets
                    // (Guff Rewrites History's "choose target nonenchantment,
                    // nonland permanent that player controls. Those permanents'
                    // owners shuffle them into their libraries", RemovePermanent
                    // by hand, read 2026-10-30).
                    Rx(@"target (?:(?:non[\w-]+|legendary),? )*permanent[\w ]{0,30}\. those permanents' owners shuffle them into"),
                    Rx(@"\bchooses an? permanent they control that shares a card type\b[^.\n]{0,60}\bsacrifices it\b"),
                    // YOU choose it among theirs, and a die picks (read 2026-11-05):
                    // Chaos Defiler's "for each opponent, choose a nonland
                    // permanent that player controls. Destroy one of them chosen at
                    // random" (RemovePermanent by hand, 1 of 1 reviewed). Not the
                    // plain edict of 2026-10-15, where THEY choose.
                    Rx(@"for each opponent, choose an? nonland permanent that player controls\. destroy one of them chosen at random"),
                    // The same pool named in one go, read 2026-12-23: Haphazard
                    // Bombardment's four permanents marked with a counter, Wild
                    // Swing's three targets.
                    Rx(@"\bpermanents\b[^\n]{0,120}\bdestroy one of (?:them|those permanents) at random"),
                    // A VOTE is your choice when your vote always ends at least
                    // tied for most, ruled 2026-12-13: Council's Judgment's "each
                    // player votes for a nonland permanent you don't control.
                    // Exile each permanent with the most votes or tied for most
                    // votes" (unreviewed; the only card worded so, 1 of 1 in the
                    // store). The "or tied for most votes" is the guarantee; a
                    // vote with no tie clause is not asked.
                    Rx(@"each player votes for an? nonland permanent you don't control\. (?:exile|destroy) each permanent with the most votes or tied for most votes"),
                    // An Aura that turns ANY nonland permanent into a Treasure is
                    // the breadth of Vindicate: Minimus Containment ("Enchant
                    // nonland permanent … Enchanted permanent is a Treasure
                    // artifact", RULED 2026-11-05, corrected 2026-11-06: this tag,
                    // no Removal, and Pacify since 2026-11-24; see the Removal
                    // pattern for the Auras that turn a permanent into a Treasure,
                    // a Clue or a Food). The
                    // Auras that enchant a creature, a planeswalker or a Clue
                    // (In Too Deep, Removal) or a creature or Food (Sugar Coat,
                    // Removal and Pacify) stay without this tag.
                    Rx(@"^enchant nonland permanent\n[^\n]*\benchanted permanent is an? (?:colorless )?(?:Treasure|Clue|Food)\b", RegexOptions.Multiline),
                    // The victim named by its mana value, then destroyed on the
                    // reflexive trigger (Behemoth of Vault 0), and the permanents
                    // each player chooses among yours (The Legend of Yangchen).
                    Rx(@"target nonland permanent's [\w ]{0,20}\. when you do, destroy that permanent"
                        + @"|chooses up to one permanent [^.\n]{0,60}\bpermanents your opponents control\. exile those permanents"),
                    // A COLOUR-restricted permanent kill belongs here rather than to
                    // Removal, ruled 2026-09-20. It was tried as Removal the day
                    // before, on the reading that "destroy target red permanent" is
                    // aimed at a creature in practice — but the BREADTH is what this
                    // tag is for, and it is the same reading that keeps Vindicate
                    // here even though you usually point it at a creature. Active
                    // Volcano, Flash Flood and both Paladins.
                    //
                    // NB the colours are listed one by one on purpose. A "non\w+"
                    // alternation written to catch "nonblack permanent" also catches
                    // "NONLAND permanent", which the first rule above already reads —
                    // 26 false positives in one measurement while it sat on Removal.
                    Rx(@"(?:destroy|exile) target (?:white|blue|black|red|green|colorless|multicolored"
                        + @"|nonwhite|nonblue|nonblack|nonred|nongreen)[\w ]{0,15}permanent"),
                    // A permanent PHASED OUT for as long as the card that did it
                    // stays is an O-ring on any permanent (The Phasing of
                    // Zhalfir, Removal by hand, ruled RemovePermanent 2026-11-08);
                    // the creature form stays Removal's (Oubliette).
                    Rx(@"target [\w ,-]{0,30}permanent phases out"
                        + @"(?: until [\w' ]{0,40}leaves the battlefield|\. it can't phase in for as long as you control)")]),

                // Three deliberate tightenings, each from a card that fooled a looser
                // version of these rules:
                //   \b before "land"   — "islandwalk" and "an Island" contain the
                //                        letters but not the word.
                //   {0,2} filler words — "destroy target Aura attached to a land"
                //                        (Pyramids) puts four words in between, and
                //                        it PROTECTS lands rather than killing them.
                //   a named victim     — "at the beginning of your upkeep, sacrifice
                //                        a land" (Serendib Djinn) is a drawback you
                //                        pay, not an effect you aim at someone.
                //
                // Widened 2026-09-19, where all 23 of the misses were: the land is
                // almost never alone in the sentence. It sits in a TYPE LIST
                // ("destroy target artifact, creature, or land" — Aftershock, Creeping
                // Mold, Amulet of Unmaking), or behind a count ("destroy UP TO ONE
                // target artifact, up to one target creature, and up to one target
                // land" — Boom Box), or beside a second target ("destroy target
                // creature AND target land" — Fumarole), and the {0,2} filler words
                // could not cross a comma to reach any of them. The mass form has the
                // same problem: "destroy all CREATURES AND lands" (Devastation).
                //
                // A BASIC LAND TYPE is a land by another name, and the only wording
                // Boil, Boiling Seas, Acid Rain and Reign of Chaos ever use. The \b
                // that keeps "islandwalk" out is still doing its job — the letters of
                // "land" inside "Island" have a word character in front of them.
                // Three shapes match the words and are not this tag; they are read line
                // by line in AnswersALand below.
                (CardEffect.LandDestruction, LandDestructionPatterns),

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
                (CardEffect.Removal, [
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
                    Rx(@": exile enchanted creature\.")]),

                // Defined 2026-11-08 from Counterspell (docs/ontology/Counter.md):
                // somebody else's spell or ability taken off the stack — countered,
                // exiled, back to hand or into the library — by an answer YOU
                // time, a target or a moment (flash, entering, turned face up).
                // A trigger that counters by itself whatever is cast is a rule of
                // the table, like ward, and no rule here reads one: Jin-Gitaxias's
                // "whenever an opponent casts …, counter that spell" lost its hand
                // tag, the one of 10 such cards reviewed that had it (Invoke
                // Prejudice, Swindler's Scheme, Nether Void, Void Mirror untagged).
                //
                // The stack answer, whatever it answers. Read 2026-10-13:
                // an ABILITY countered is the same
                // answer ("Sì, tutti Counter" — Tishana's Tidebinder, Emerald
                // Dragon, Brown Ouphe, Rust, Interdict, with Adric and Ayesha
                // Tanaka's "unless that ability's controller pays" among them);
                // "counter ALL other spells" is the mass one (Reverse the
                // Polarity); and "return TARGET spell to its owner's hand" takes
                // it off the stack as surely — 6 of 6 reviewed (Reprieve,
                // Spellscorn Coven, Obscura Interceptor, and beside the Bounce of
                // their permanent half Press the Enemy, Sink into Stupor, Jeskai
                // Revelation). Krark's "return THAT spell" is a coin flip on its
                // own and stays out. The same reading covers the other ways a
                // spell leaves the stack, every one tagged by hand: a spell CHOSEN
                // first and countered later in the text (Aether Spike, Swallowed
                // by Leviathan, Invert Polarity), EXILED (Smirking Spelljacker,
                // Ertai's Meddling), put into its owner's LIBRARY (Sudden
                // Setback), AIRBENT (Aang, Swift Savior); and the counter of
                // "artifact, creature, or planeswalker spell" across its commas
                // (Strix Serenade) and of "up to one" (Repulsive Mutation).
                //
                // Not a counter: one of YOUR OWN spells (Goblin Artisans) — the
                // definition says somebody else's; and one that targets THIS
                // creature, which only protects the card itself and is neither
                // Counter nor Protection ("È protezione per se stessi. Non conta
                // Counter nè Protection", 2026-11-08, the self rule every tag
                // keeps; Mistfolk, against Cerulean Drake's "targets you" and Avoid
                // Fate's "a permanent you control", both Counter). A counterspell
                // printed in a created TOKEN's quotes is the token's (Mage's
                // Attendant's Wizard), as its damage is (DamageFromSomethingItMade).
                //
                // Read 2026-11-08 under the definition, every one tagged by hand
                // or unreviewed: a counter of "up to FOUR" or "up to TWO" targets
                // (Katara's Reversal, Double Negative) and of "any number of"
                // (Mindbreak Trap's exile), "counter all ABILITIES your opponents
                // control" at the moment the card is turned face up (Kadena's
                // Silencer, Summary Dismissal), and an instant's "for each spell
                // and ability your opponents control, counter it" (Whirlwind
                // Denial). An instant that ENDS THE TURN is in Classify, because
                // it asks the type line.
                (CardEffect.Counter, [
                    Rx(@"(?<!\btokens? with ""[^""]{0,120})counter (?:up to \w+ |any number of )?target [\w ,]{0,60}?spell(?! you control| that targets this\b)"),
                    // A LOYALTY ability is an activated one, read 2026-11-12 on
                    // Verdant Command's "Counter target loyalty ability of a
                    // planeswalker" (Tokens and Counter by hand, 1 of 1).
                    Rx(@"counter (?:up to one )?target (?:activated|triggered|loyalty)\b"),
                    Rx(@"counter all (?:other )?spells\b|\bcounter all abilities\b"
                        + @"|\bfor each spell (?:and ability )?your opponents control, counter it\b"),
                    Rx(@"return (?:up to one )?target spells?\b[^.\n]{0,60}?to its owner's hand"),
                    // The spell may be chosen by naming its controller, read
                    // 2026-12-20: Mages' Contest's "You and target spell's
                    // controller bid life … If you win the bidding, counter that
                    // spell".
                    Rx(@"\b(?:choose target spell|target spell's controller)\b[\s\S]{0,250}?\bcounter (?:that|the chosen) spell\b"),
                    // A trigger that lets ANOTHER player pay to counter is an
                    // answer that player chooses, not a rule of the table, ruled
                    // 2026-12-13: Ice Cave. A spell that offers its own counter
                    // to a payer (Dash Hopes) stays out: it is your own spell.
                    Rx(@"\bany other player may pay that spell's mana cost\. if a player does, counter the spell\b"),
                    Rx(@"\bexile (?:up to one |any number of )?target spells?\b|\btarget spell's controller exiles it\b"),
                    Rx(@"\bowner of target spell\b[^.\n]{0,60}\bputs it\b"
                        // …chosen as "up to one target creature spell or planeswalker
                        // spell", ruled Counter and not Bounce 2026-11-24 (Subtlety):
                        // only spells are aimed at, which is a counter of them.
                        + @"|\bchoose target spell\b[^.\n]{0,60}\.\s*its owner puts it\b"
                        + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it\b"),
                    Rx(@"(?<!\bto )\bairbend [^.\n]{0,40}\bspells?\b")]),

                // Defined 2026-11-09 from Redirect ("You may choose new targets for
                // target spell"; docs/ontology/Redirect.md): a spell or ability
                // ALREADY ON THE STACK, anybody's, made over without being
                // countered — new targets, a new controller, or a copy (aimed, the
                // next one, or each one of a kind you cast). Out: a card copying
                // only itself, a copy of a CREATURE spell (Tokens; a copied
                // artifact spell IS this, ruled 2026-12-13 — see the "ARTIFACT
                // spell" comment below), a trigger that "triggers an additional time",
                // an ability copied on every activation, a copy handed to an
                // opponent as well (demonstrate), and a copy that can only
                // target the card itself.
                //
                // The other way to answer something on the stack. "copy target" is
                // required rather than the bare word "copy": a token that enters "as a
                // copy OF target creature" is Tokens, not stack interaction.
                // Widened 2026-09-19 for the possessive: Meddle says "change THAT
                // SPELL'S TARGET to another creature" where Deflection says "change
                // the target of", and no rule reading the second could see the first.
                //
                // The aimed copy, "copy TARGET instant or sorcery spell", is Fork,
                // Reverberate and Twincast. The DELAYED COPY of a spell of your own,
                // ruled out the same day, is this tag since 2026-09-28 (below).
                // Not when only what targets the CARD ITSELF can be changed, ruled
                // 2026-12-06 ("solo la carta stessa", Silver Wyvern: "Change the
                // target of target spell or ability that targets only this creature.
                // The new target must be a creature", untagged by hand, a veto: 0 of
                // 1 reviewed with this wording): the card protects itself, which is
                // the self rule of Redirect.md ("Where the copy lands"). The one
                // card worded so; coded 2026-12-12.
                (CardEffect.Redirect, [Rx(@"change the targets? of(?! target spell or ability that targets only this \w+)"),
                    Rx(@"change (?:that|target) spell's targets?"),
                    // The spell or ability left unnamed, read 2026-12-23 (Psychic
                    // Battle's "may change the target or targets").
                    Rx(@"\bmay change the target or targets\b"),
                    // "Copy ANY NUMBER OF target instant AND/OR sorcery spells"
                    // (Display of Power), read 2026-10-15. An ABILITY of your own
                    // copied on every activation is not this, "whenever you
                    // activate …, you may copy that ability" (Ertha Jo, Rowan's
                    // Talent, Verrak, Firebender Ascension, Ashnod; see below); the
                    // NEXT ability you activate is (Dynaheir, Pit Automaton).
                    Rx(@"cop(?:y|ies) (?:any number of )?target[\w /]*(?:spell|ability)"),
                    // Two more ways to act on a spell already on the stack, both
                    // tagged and neither read before 2026-09-28: choosing NEW
                    // TARGETS for other spells outright (Boltbender), and taking
                    // CONTROL of the spell (Invert Polarity), which is not Steal —
                    // a spell is not a permanent.
                    // An EXCHANGE of control takes the spell too, read 2026-11-09:
                    // Sudden Substitution's "exchange control of target noncreature
                    // spell and target creature" (Steal and Redirect by hand, 1 of
                    // 1; the creature is Steal's).
                    Rx(@"choose new targets for (?:any number of )?(?:other |target )?spells?"
                        + @"|gains? control of (?:target|that) spell"
                        + @"|\bexchange control of target [\w ]{0,30}\bspell\b"),
                    // Read 2026-11-09 under the definition. A copy AIMED by the
                    // card: "Copy that spell. The copy targets the chosen permanent"
                    // (Exterminator Magmarch, Zevlor, 2 of 2 by hand), where the
                    // chosen one is an opponent's. A copy that can only target the
                    // card itself is the self rule ("Fuori, regola di sé": Ivy,
                    // Gleeful Spellthief's "The copy targets Ivy", untagged).
                    // RULED 2026-11-10 evening, overturning the reading of
                    // 11-09 that handed them back with +Redirect: a copy of your
                    // spell on your own creature, aimed at "THAT creature / token"
                    // the trigger picked, is not this — the copy can only land on
                    // one of yours (Feather, Radiant Arbiter and Frontline Heroism,
                    // named, -Redirect). A copy with new targets free (Leyline of
                    // Resonance) stays. Counted: "the copy targets that" 0 of 2
                    // reviewed, "the copy targets the chosen" 2 of 2.
                    Rx(@"\bcopy that spell(?: for each [^.\n]{0,80})?(?:\.|,)(?: and)? the copy targets the chosen\b"),
                    // A target spell chosen first and copied in the next sentence:
                    // Tempt with Mayhem's "Choose target instant or sorcery spell.
                    // … You copy that spell once plus an additional time" (1 of 1
                    // by hand), and Radiate's "Copy that spell for each other
                    // permanent or player".
                    Rx(@"\bchoose target [\w ]{0,40}\bspell\b[^.\n]{0,100}\.[^\n]{0,200}?\bcop(?:y|ies) that spell\b"),
                    // NOT every spell of yours copied at once, RULED 2026-11-10
                    // evening ("Sia 1 che 2"), overturning the reading of 11-09:
                    // Ulalek, Fused Atrocity's "Whenever you cast an Eldrazi spell,
                    // … copy all spells you control, then copy all other activated
                    // and triggered abilities you control" is -Redirect for both
                    // reasons — a TRIBAL trigger is never this tag, and copying all
                    // you control is a doubler, like an ability copied on every
                    // activation. The rule "copy all spells you control" read
                    // Ulalek alone and is removed. Chancellor of Tales, Gorion and
                    // Jeong Jeong name Adventure and Lesson, not a tribe. The other
                    // tribal cast triggers, Double Down's "outlaw spell" and Archmage
                    // of Echoes's "Faerie or Wizard permanent spell" (both untagged by
                    // hand), are kept out by the "outlaw|permanent" guard of the last
                    // rule below.
                    // Copying a spell of YOUR OWN is this tag too, ruled 2026-09-28,
                    // which OVERTURNS the 2026-09-19 ruling that took it off: every
                    // such card reviewed since 09-23 had been tagged (Sword of Wealth
                    // and Power, Cursed Recording, Breeches, Jace Reawakened, Leyline
                    // of Resonance, Sunken Palace), and Ether reads word for word like
                    // Sword. Read two ways — the copy that gets NEW TARGETS, and the
                    // trigger that copies "your second spell" without saying so
                    // (Taigam). A spell that copies ITSELF is not this: a keyword's
                    // own reminder says "when you cast THIS SPELL, copy it" (Storm on
                    // Tempest Technique) and so do Mentor's Guidance, Show of
                    // Confidence and Banish into Fable. A keyword GIVEN to your other
                    // spells is the same copy and is read through its reminder, which
                    // says "that spell" or "it" instead — storm (Crackling
                    // Spellslinger), replicate (Djinn Illuminatus), conspire (Wort).
                    // A bracket guard and a dedicated storm rule were both tried and
                    // removed: the first kept those grants out, the second never fired
                    // once the reminder was read. A copy counted by COMMANDER casts is
                    // none at all in the cube (Thunderclap Drake). A copy of a
                    // CREATURE spell is a token and is Tokens, not this — see
                    // CopiesYourCreatureSpell.
                    // An ability copied on EVERY activation stays out, ruled
                    // 2026-11-09 ("Fuori"): doubling your own abilities each
                    // time is a doubler like Panharmonicon's "triggers an
                    // additional time", not a play on the stack. 11 of 12 reviewed
                    // were untagged (Rowan's Talent, Leori, Ertha Jo, Ashnod,
                    // Verrak, Chandra's Regulator, …); The Enigma Jewel's Locus
                    // ("Whenever you activate an ability that isn't a mana
                    // ability, copy it") was the twelfth and was ruled -Redirect.
                    // Nor a spell of yours that "targets only this creature",
                    // read 2026-11-12 on Reflective Golem (untagged by hand, the
                    // one reviewed card written so): your own trick doubled.
                    Rx(@"(?<!\bcast this spell\b[^.\n]{0,80})(?<!\bwhenever you activate [^.\n]{0,120})"
                        + @"(?<!\bspell that targets only this creature\b[^\n]{0,80})"
                        + @"\bcop(?:y|ies) (?:it|that spell(?: or ability)?|them)\b"
                        + @"[^.\n]{0,60}?(?:\.|,| and) you may choose new targets for the cop(?:y|ies)"
                        // Two more delayed copies, read 2026-10-30: "copy THE NEXT
                        // instant or sorcery spell you cast this turn when you cast
                        // it" (Tzaangor Shaman, tagged; Flamehold Grappler, untagged
                        // on 2026-09-11 before the ruling of 09-28, handed back), and
                        // the next ABILITY named "that ability" (Dynaheir, Invoker
                        // Adept, as Pit Automaton's "copy it" — 2 of 2). A TRIGGER on
                        // every activation, "whenever you activate …, copy that
                        // ability", stays out (0 of 10, Leori, Sparktouched Hunter).
                        + @"|\bcopy the next [\w ]{0,40}spell you cast this turn when you cast it\. you may choose new targets for the copy"
                        + @"|\bwhen you next activate [^.\n]{0,120}, copy that ability\. you may choose new targets for the copy"),
                    // "…, YOU MAY copy it" is the same copy, read 2026-11-09:
                    // Spider-Verse (untagged on 09-10 before the ruling of 09-28,
                    // handed back) and three reviewed cards already tagged. Not
                    // when an opponent copies it as well: demonstrate's reminder
                    // "When you cast that spell, you may copy it. If you do,
                    // choose an opponent to also copy it" ("Fuori": The
                    // Twelfth Doctor, untagged). Historic and colorless spells are
                    // not always permanents (The Sixth Doctor, Echoes of Eternity,
                    // Redirect by hand).
                    // A copied ARTIFACT spell is this tag like any copy of your
                    // spell, ruled 2026-12-13 (Redirect.md, "Your own spells": "A
                    // copy of an ARTIFACT or PERMANENT spell is a copy of your
                    // spell like any other, though it becomes a token"; Myojin of
                    // Cryptic Dreams and Drafna, Redirect by hand, read by the
                    // "copy target" rule above). Read here for the trigger and the
                    // keyword reminder: Iron Man, Bleeding Edge's "whenever you cast
                    // an artifact spell, you may copy it" and Hugh, First of Many's
                    // replicate reminder, "whenever you cast an artifact spell, copy
                    // it for each time you paid its replicate cost". The guard
                    // against "artifact spell" is gone: it moves exactly those two
                    // cards (Hugh, Iron Man) and no other. "permanent" stays in the
                    // guard, MEASURED 2026-12-14: no card prints an untribed
                    // "permanent spell" cast trigger, and dropping the word moves
                    // Archmage of Echoes (0 of 1 reviewed tagged) in, its tribal
                    // "Faerie or Wizard permanent spell" (a tribal cast trigger is
                    // never this tag, Redirect.md "Tribes"). Only the CREATURE spell
                    // is Tokens instead.
                    Rx(@"\b(?:whenever|when) you (?:next )?cast "
                        + @"(?!this spell\b)(?![^.\n,]{0,60}\b(?:creature|outlaw|permanent) spell)"
                        + @"[^.\n,]{0,60}\bspells?\b[^.\n,]{0,40}, "
                        + @"(?:you may )?copy (?:it|that spell)\b(?! for each time you've cast your commander)"
                        + @"(?!\. if you do, choose an opponent to also copy)"),
                    // CASUALTY given to your spells is the same copy as storm and
                    // replicate, ruled 2026-12-13 for artifact spells (Ashad, the
                    // Lone Cyberman: "The first nonlegendary artifact spell you cast
                    // each turn has casualty 2") and 2026-12-15 for instants and
                    // sorceries (Anhelo, the Painter, reviewed without the tag;
                    // Silverquill, the Disputant). Its reminder says "copy the
                    // spell", which no wording above reads. The family is these
                    // three cards; the casualty a card has on itself ("Casualty 2",
                    // Cut Your Losses) is not granted and stays out.
                    Rx(@"\bspells? you cast\b[^.\n]{0,40}\b(?:has|have) casualty\b")]),

                // Bounce has to say WHICH permanent goes back, because the bare
                // sentence is just as often the price the card pays: Ovinomancer's
                // "{T}, Return this creature to its owner's hand:" is a cost and
                // Fleeting Effigy's end-step return is a drawback. Requiring
                // "target" (or a mass "return each/all") took the tag from 74 wrong
                // out of 114 fired down to 8 wrong out of 56.
                //
                // The filler before "target" is what admits "return UP TO ONE OTHER
                // target nonland permanent"; the possessive alternation is what
                // admits the plural "to their owners' hands".
                //
                // A SPELL returned and nothing else is Counter instead (Reprieve,
                // Spellscorn Coven, 2026-10-13); "target spell OR nonland
                // permanent" keeps this for its permanent.
                //
                // Defined 2026-11-08 from Unsummon (docs/ontology/Bounce.md): a
                // NONLAND permanent that can be somebody else's leaves the
                // battlefield but stays its owner's, who has to play it again —
                // in hand, on or near the top of the library, or in an exile its
                // owner may play it from. Tempo, not removal. Read the same day:
                // the list may say "and/or" and "non-Spirit" (Sea God's Scorn,
                // Baral's Expertise, Repulsor Bots, Roaming Ghostlight).
                (CardEffect.Bounce, [
                    Rx(@"return (?:[\w' ]{0,30})?target(?! spells?(?: you don't control)? to )[\w ,'/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"),
                    // …but not LANDS alone: returning every Island is a mana base
                    // set back, which the human tags LandDestruction and Wipe and not
                    // this (Omen of Fire, 2026-09-28).
                    // A hyphen and "+1/+1" may stand in the list, 2026-10-14
                    // (Jin-Gitaxias's "all non-Phyrexian creatures", Wave Goodbye).
                    // HALF of a player's creatures is a mass return like all of them,
                    // ruled 2026-11-24 (Split the Party, Bounce by hand).
                    Rx(@"return (?:each|all|every|half(?: of)?)(?! (?:lands|islands|plains|swamps|mountains|forests)\b)[\w ,'+/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"
                        // Hurkyl's Recall names the owner as the TARGET instead.
                        + @"|return all [\w ]{0,30}target player owns to their hand"
                        // The hand may come first (Noetic Scales, Engulf the Shore,
                        // Profaner of the Dead), read 2026-12-08 with Wipe's ruling of 2026-12-06.
                        + @"|return to (?:its owner's|their owners') hands? (?:each|all)(?: [\w-]+){0,2} (?:creature|permanent)s?\b"),
                    // The owner's choice of TOP OR BOTTOM of the library is the
                    // same tempo answer as a return to hand: 9 of 9 reviewed
                    // cards that say it are tagged Bounce (Trip Up, Ice Magic,
                    // Jailbreak Scheme), and none was read before 2026-09-25.
                    // Widened 2026-09-29 for "THE OWNER OF TARGET nonland permanent
                    // puts it on their choice" (Riverwalk Technique, Sudden Setback).
                    // Read 2026-11-08: a longer list, "target spell, nonland
                    // permanent, or card in a graveyard" (Endless Detour, Bounce
                    // by hand), and "of UP TO ONE OTHER target" (Plan for All
                    // Outcomes).
                    Rx(@"owner (?:of (?:up to \w+ )?(?:other )?target [^.\n]{0,60})?puts it on their choice of the top or bottom of their library"
                        // The same choice at a price, and several targets put on
                        // top at once, read 2026-12-23 (Clash of Elements,
                        // Rebuking Ceremony). Not lands alone, as above for the hand.
                        + @"|\bits owner may put it on top of their library"
                        + @"|\bput \w+ target (?!lands\b)[\w ,]{1,40} on top of their owners' libraries"),
                    // …and the other library placements the hand tags carry on every
                    // reviewed card (8 of 8), read the same day: ON TOP of its
                    // owner's library (Time Ebb, Ether Well — "creature" must meet
                    // "on top" directly, which is what keeps Civic Guildmage's
                    // "target creature YOU CONTROL on top", a cost, out; a guard for
                    // it was written and turned nothing red), and SECOND or THIRD
                    // FROM THE TOP (Deem Inferior, Lost Days, Wan Shi Tong, Riptide
                    // Gearhulk) — of a TARGET, because the God-Eternals, Borborygmos
                    // and Fblthp and Braided Net put THEMSELVES there, and Lost Hours
                    // a card from a hand.
                    // Read 2026-11-08 under the definition: ANY nonland permanent
                    // put on top, not a creature alone — "target artifact or
                    // enchantment" (Disempower, untagged by hand on 09-08 and
                    // corrected by name), "nonland permanent" (Set Adrift,
                    // Vanishment), "permanent an opponent controls" (Metamorphose),
                    // "creature or land" (Temporal Eddy), "up to one target tapped
                    // creature" (Dovin's Dismissal). A land alone stays out
                    // (Uproot, Rootrunner: LandDestruction), and so does a card
                    // from a graveyard (Noxious Revival).
                    // A few cards BENEATH the top is the same near-top placement,
                    // ruled 2026-11-24 (Underdark Rift, Bounce by hand: "into its
                    // owner's library just beneath the top X cards"); Quarry Colossus
                    // and Unexpectedly Absent, unreviewed, come with it.
                    Rx(@"put (?:up to \w+ )?target (?:[\w,]+ ){0,5}?(?:creature|permanent|artifact|enchantment|planeswalker)"
                        + @"(?: or land)?(?: an opponent controls)? on top of its owner's library"
                        // FOURTH joined 2026-10-14 (Lost to Legend).
                        + @"|\btarget [^.\n]{0,60}\binto (?:their|its owner's) library (?:(?:second|third|fourth) from the top|just beneath the top)"),
                    // Creatures the OPPONENTS chose, returned (Summon: Valefor).
                    // Read 2026-12-14 under the 2026-12-13 ruling: a PERMANENT the
                    // victim picks, a land allowed, is not this, the land being
                    // their way out as for a choice edict (Teferi, Temporal
                    // Pilgrim's -12, "Target opponent chooses a permanent they
                    // control and returns it to its owner's hand", Bounce by hand
                    // and proposed until then, 1 of 1 reviewed, no unreviewed card
                    // words it so). So the two "chooses ... returns" wordings
                    // below name a CREATURE only; "choose a player. They return a
                    // permanent" moved no card (0 in the store), narrowed with it
                    // so the two do not contradict. A "nonland permanent" kept in
                    // them is not written: counted, "chooses a nonland permanent"
                    // is 3 cards (1 reviewed, Consuming Tide), and none of them
                    // says "they control and returns it"; Tide returns "all ...
                    // not chosen", read by its own line.
                    // Ruled 2026-11-24: the creature of a CHOSEN player, "Choose a
                    // player. They return a creature they control" (Multiple Choice,
                    // Bounce by hand); and the creature a punisher gives back
                    // UNLESS its controller pays the price, "return that creature to
                    // its owner's hand unless its controller has you draw a card"
                    // (Decoy Gambit, Bounce by hand). The edict-bounce on whoever's
                    // upkeep it is stays out (Sunken Hope, Umbilicus, both untagged
                    // by hand). On EVERY player it is Curfew's, read
                    // 2026-12-12 now that the hand tags it (Bounce and Protection,
                    // reviewed 2026-12-06, 1 of 1 in the store): "Each player returns
                    // a creature they control to its owner's hand". A PERMANENT so is
                    // not this, a land being the way out (Words of Wind; 2026-12-13).
                    // Read 2026-12-12: the edict that spares the OTHER of two targets,
                    // "Their controller chooses and sacrifices one of them. Return the
                    // other to its owner's hand" (Barrin's Spite, Removal and Bounce by
                    // hand, 1 of 1 reviewed, the one card worded so): the one that is
                    // returned is a target of the card, and the owner plays it again.
                    Rx(@"return those (?:creatures|permanents) to their owners' hands"
                        + @"|\bsacrifices one of them\. return the other to its owner's hand"
                        + @"|\beach player returns a creature they control to its owner's hand"
                        + @"|chooses an? [\w ]{0,20}creature they control and returns it to its owner's hand"
                        + @"|choose a player\. they return an? [\w ]{0,20}creature they control to its owner's hand"
                        + @"|return that (?:creature|permanent) to its owner's hand unless"),
                    // A creature exiled with TIME COUNTERS and given suspend comes
                    // back to its owner within turns, ruled 2026-11-24 (Suspend,
                    // Bounce by hand, not Removal): "exile target creature and put two
                    // time counters on it", and Sinister Concierge's "exile UP TO ONE
                    // target creature and put three time counters" with it, ruled the
                    // same day ("Concierge Bounce", Removal by hand until then). See
                    // ExileWithTimeCounters.
                    ExileWithTimeCounters,
                    // Ruled 2026-09-29. AIRBEND aimed where an opponent's permanent
                    // can be is this tag ("airbend sull'opponent è bounce"):
                    // Airbending Lesson, Glider Staff, Aang, the Last Airbender,
                    // Avatar's Wrath's "all other creatures". Airbending YOUR OWN is
                    // Protection instead (Airbender's Reversal, Appa, Steadfast
                    // Guardian, Monk Gyatso's "that creature"), and "to airbend a
                    // creature" is only the reminder.
                    Rx(@"(?<!\bto )\bairbend (?!that creature)(?:up to \w+ |any number of |all |another |each )?(?:other )?(?:target )?"
                        + @"(?![^.\n]{0,50}\byou control)[^.\n]{0,40}?\b(?:creatures?|permanents?|spells?)\b"),
                    // An Aura's creature returned, however it is paid for (Phantom
                    // Wings, Sun Clasp — "bounce entrambe", 2026-09-29).
                    // Read 2026-11-08: or put into its owner's library third from
                    // the top (Shattered Ego).
                    Rx(@"return enchanted creature to its owner's hand"
                        + @"|put enchanted creature (?:on top of|into) its owner's library(?: (?:second|third|fourth) from the top)?"),
                    // A permanent exiled until the card leaves or dies and then
                    // returned to its owner's HAND is bounced, if late (Aurelia's
                    // Vindicator, The Spot — ruled Bounce and Regrowth, 2026-09-29).
                    Rx(@"exile (?:up to (?:\w+|x) )?(?:other )?target (?:nonland permanents?|creatures?)[\s\S]{0,250}"
                        + @"return the exiled cards to their owners' hands"),
                    // …and one its OWNER MAY PLAY for as long as it stays exiled is
                    // the same card back in hand (Extraordinary Journey, Bounce by
                    // hand, 2026-10-09). Read 2026-10-14. The other word order,
                    // "For as long as that card remains exiled, its owner may play
                    // it", on "up to one other target tapped creature or Vehicle"
                    // (Prowl, Stoic Strategist, Bounce by hand), read 2026-10-27.
                    // A nonland PERMANENT so, which its owner may play or CAST,
                    // ruled 2026-11-08 under the RemovePermanent definition: Soul
                    // Partition (RemovePermanent by hand, corrected by name) and
                    // Aerial Extortionist (Bounce by hand), like airbend.
                    // Ruled 2026-11-08: one its owner may play only UNTIL THE
                    // END OF THEIR NEXT TURN is this too, played again at once
                    // (Suspend Aggression, proposed RemovePermanent before).
                    Rx(@"exile (?:up to (?:\w+|x) )?target [\w ]{0,30}creatures?\.[^.\n]{0,30}\bits owner may play it for as long as it remains exiled"
                        + @"|exile (?:up to (?:\w+|x) )?(?:other )?target [\w ]{0,30}(?:creatures?(?: or vehicles?)?|permanents?)(?: and [^.\n]{0,40})?\. "
                        + @"(?:for as long as that card remains exiled|for each of those cards), its owner may (?:play|cast) it")]),

                // The filler before the noun is bounded and cannot cross "non" or
                // "non-": "destroy target NONartifact, nonblack creature" (Terror,
                // Nekrataal, The Abyss) and "exile target nonland permanent … until
                // this ENCHANTMENT leaves the battlefield" (Web Up, Seam Rip, White
                // Auracite) do not reach the noun.
                //
                // A counting word in front of the noun does not change the tag
                // ("UP TO ONE target", "X target", "TWO target", "ANOTHER target",
                // "destroy all enchantments"). AURA is the third noun: Serene Heart
                // and Hope Charm answer the same cards this tag exists for.
                //
                // An ARTIFACT CREATURE is a creature, and the human tags it Removal:
                // Chandler and Hearth Charm both read "destroy target artifact
                // creature" and neither is tagged here, so the noun refuses to be
                // followed by "creature".
                //
                // An AURA ATTACHED TO something named is about that thing, not about
                // the Aura: Savaen Elves and Pyramids ("destroy target Aura attached
                // to a land") are land protection, Miracle Worker pulls an Aura off
                // your own creature, and Hakim and Gauntlets of Chaos strip the ones
                // on a permanent the card itself just touched. A bare "destroy target
                // Aura" (Hope Charm) or "destroy all Auras" (Serene Heart) still
                // counts, which is why the noun tests only for the words that follow.
                //
                // Three more shapes match the words and are not this tag (a sweep
                // that takes the creatures too, an exile that comes back, your own
                // permanent), nor is a CARD in a graveyard (2026-10-16); all four
                // are read line by line in AnswersAnArtifactOrEnchantment.
                (CardEffect.Disenchant, DisenchantPatterns),

                // Same reading as Mill, and the same result. A bare "discard a card"
                // is overwhelmingly a COST — madness, blitz, cycling reminder text,
                // the second half of looting — rather than an attack on a hand.
                // Naming the victim took Discard from 129 wrong out of 188 fired to
                // 16 wrong out of 69, the largest precision gain on the board.
                // And the hand attack that EXILES rather than discards: "target
                // opponent reveals their hand. You choose a nonland card from it
                // and exile that card" — 4 of 5 reviewed cards tagged (Aggressive
                // Negotiations, Severance Priest, Soul Search, Cruelclaw's Heist;
                // Intimidation Tactics is not). Added 2026-09-25.
                //
                // Widened 2026-09-28 for five wordings, each tagged on every
                // reviewed card that uses it and none read: the PUNISHER, "loses 3
                // life unless that player sacrifices a nonland permanent or
                // DISCARDS A CARD" (Perforating Artist, Starseer Mentor, Forbidden
                // Ritual — 6 of 6); the chosen card discarded by a PRONOUN, "you
                // choose a nonland card from it … THEY discard that card" (Binding
                // Negotiation, Leshrac's Sigil, Thought-Stalker Warlock — 11 of 11);
                // "they discard" after a player was named (Sonic Shrieker, 4 of 4);
                // a LIST, "target opponent sacrifices a creature, DISCARDS A CARD,
                // and loses 3 life" (Scarring Memories); and the name SEARCH through
                // a hand, "search target opponent's graveyard, HAND, and library …
                // exile them" (Lobotomy, Ancient Vendetta, The Rise of Sozin).
                // Four shapes match the words and are not this tag; they are
                // blanked and the question asked again in Classify.
                (CardEffect.Discard, [
                    Rx(OtherPlayer + @"[\w ,]{0,30}discards?\b"),
                    // "Each OTHER player discards a card" attacks every hand but
                    // yours (Syphon Mind, read 2026-12-20).
                    Rx(@"\beach other player[\w ,]{0,30}discards?\b"),
                    // "Those players" are the opponents the sentence before has hit (Skull Rend).
                    Rx(@"\bthose players each discard\b"),
                    // The mandatory "each player discards" past a long first clause,
                    // "each player reveals their hand, chooses one card of each color
                    // from it, then discards all other nonland cards" (Noxious
                    // Vapors) and Pox's "loses a third of their life, then discards a
                    // third of the cards in their hand" (2026-12-20).
                    Rx(@"\beach player\b[^.\n]{0,120}, then discards?\b"),
                    // …and the card chosen from their GRAVEYARD OR HAND, read
                    // 2026-11-29: Memory Leak and Covetous
                    // Urge, "you choose a nonland card from that player's graveyard
                    // or hand and exile it", Discard by hand, 2 of 2 reviewed.
                    Rx(@"reveals? their hand[^\n]{0,60}choose [^\n]{0,60}"
                        + @"(?:from it|from among|from (?:that player's|their) graveyard or hand)[^\n]{0,40}exile"),
                    // …and the punisher that offers the OPPONENTS the choice outright,
                    // "each opponent MAY sacrifice a nonland permanent or discard a
                    // card", then punishes who did neither (Osseous Sticktwister).
                    // Confirmed 2026-09-29 against "each player may discard", which
                    // is not this: there everybody chooses, you included.
                    Rx(@"unless (?:that player|they|he or she)[^.\n]{0,80}\bdiscards? (?:a|two) cards?"
                        + @"|(?:each|target) opponent may [^.\n]{0,80}\bor discard (?:a|two) cards?"),
                    Rx(@"choose (?:a|an|one|two|up to \w+)[^.\n]{0,60}from it[^\n]{0,60}\b(?:they|the player) discards?\b"
                        + @"|\bthey discard (?:a|two|three|that|their)\b"),
                    // The list reaches past a long first item, "target opponent
                    // sacrifices a creature or planeswalker of their choice, discards
                    // a card" (Archon of Cruelty, 2026-12-20).
                    Rx(@"(?:target opponent|each opponent|target player)[^.\n]{0,80}, discards? a card"),
                    // Not when the name comes from a card in a GRAVEYARD, read
                    // 2026-11-10: Kotose, the Silent Spider's
                    // "exile target card … from an opponent's graveyard. Search
                    // that player's graveyard, hand, and library for any number of
                    // cards with the same name" is untagged by hand, as Deadly
                    // Cover-Up's "its owner's" search after a graveyard card (Wipe
                    // alone). Counted: 0 of 1 reviewed with "that player's".
                    Rx(@"(?<!graveyard[^.\n]{0,40}\.\s{0,2}(?:then )?)"
                        + @"search (?:target (?:player|opponent)'s|that player's) [\w ,]{0,30}\bhand\b[^.\n]{0,100}\bexile"),
                    // Three hand attacks ruled 2026-09-28, each settling a split in
                    // the hand tags: a card EXILED from their hand, however many and
                    // however chosen (Ruthless Negotiation against Unscrupulous Agent,
                    // same sentence; Crabomination's card at random), but not one
                    // they may still PLAY (Lightstall Inquisitor, Elkin Lair); a card
                    // chosen from their hand and put back ON THEIR LIBRARY (Agonizing
                    // Memories against Painful Memories); and the whole hand looked at
                    // and EXILED (Apple of Eden, "come Wheel of Fortune e sorelle").
                    // "They" once the player is named (Isildur's Fateful Strike,
                    // 2026-10-15).
                    Rx(@"(?:target opponent|each opponent|target player|that player|\bthey) exiles? [^.\n]{0,100}?\bcards?(?: at random)? "
                        + @"from their hand(?![^\n]{0,60}(?<!\byou )\bmay play)"
                        // …and the same exile written as YOURS, read 2026-11-10:
                        // Elder Brain's "exile all cards from
                        // that player's hand, then they draw that many cards" and
                        // Thought Distortion's "Exile all noncreature, nonland
                        // cards from that player's hand and graveyard", Discard by
                        // hand, as Isildur's Fateful Strike — 3 of 3 reviewed.
                        // YOU may play them afterwards (Elder Brain): the owner's
                        // "may play" above is the one that stays out.
                        + @"|(?<!\bthey |\bplayer |\bopponent )\bexile (?:all |each |up to \w+ |a |an |one |two |three |x )?[^.\n]{0,50}?\bcards? "
                        + @"from (?:that player's|target (?:player|opponent)'s|their|each opponent's|an opponent's|defending player's) hands?\b"),
                    // Read 2026-12-12 under "also every player at once (Wheel of
                    // Fortune)" and "a card EXILED from their hand IS": "Each player
                    // exiles two cards from their hand" (Mind Swords, Discard by hand,
                    // 1 of 1 reviewed; "each player exiles N cards from their hand" 1
                    // of 1). Not "exiles ALL cards from their hand face down", Memory
                    // Jar's own hand drawn back (CardAdvantage alone by hand).
                    Rx(@"\beach player exiles (?:a|two|three|\d+) cards? from their hand(?![^\n]{0,60}\bmay play)"),
                    // …and a card revealed AT RANDOM from their hand and exiled when it
                    // is an instant or sorcery, which YOU may cast and which goes
                    // back to its owner's hand if you do not (Planeswalker's
                    // Mischief, Discard and CardAdvantage by hand 2026-12-10): a card
                    // taken at random is Crabomination's, and one that goes back or
                    // that you play is Painful Memories' and Elder Brain's. Counted: 1
                    // of 1 reviewed with this wording.
                    Rx(@"target opponent reveals a card at random from their hand\. if it's an? [\w ]{0,30}card, exile it"),
                    Rx(@"look at target (?:player|opponent)'s hand and choose [^.\n]{0,40}\. put (?:them|it|that card) on (?:top|the bottom)"
                        + @"|look at target (?:player|opponent)'s hand and exile"
                        // The same exile as a second sentence, "look at target
                        // opponent's hand. You may exile a nonland card from it"
                        // (Deep-Cavern Bat, tagged by the human on 2026-09-29),
                        // even when its owner may still play it: the card YOU
                        // chose from a hand you looked at, ruled 2026-10-15
                        // (Invasion of Gobakhan, Elite Spellbinder). The card
                        // THEY choose or lose at random and may play stays out
                        // above (Lightstall Inquisitor, Elkin Lair).
                        + @"|look at target (?:player|opponent)'s hand\. you may exile [^.\n]{0,40}\bfrom it"),
                    // A hand SHUFFLED into its library is this tag when the card
                    // makes everybody (or a player it names) do it, ruled
                    // 2026-11-10 ("anche Timetwister o Wheel of Fortune lo sono
                    // perché scegli tu quando farlo"): Timetwister named, Echo of
                    // Eons, Diminishing Returns and Winds of Change reached (0 of 4
                    // tagged before). Your own hand (Weftwalking, Midnight Clock)
                    // and "each player MAY shuffle" (Step Between Worlds) are not
                    // written this way; Teferi's Puzzle Box, every draw step by
                    // itself, puts the cards "in" a hand on the bottom and is not
                    // read here — not chosen when, so no tag (same day).
                    Rx(@"\b(?:each player|target player|target opponent|each opponent|that player) shuffles "
                        + @"(?:their hand|the cards from their hand)[^.\n]{0,60}\binto their library"),
                    // …and a card of their hand PUT BACK on their library because
                    // the card says so, ruled the same day: Jester's Mask named
                    // ("target opponent puts the cards from their hand on top of
                    // their library", then YOU pick their new hand), and Chittering
                    // Rats, where they pick the card and lose the draw ("perde una
                    // pescata"), with no reviewed card. Widespread Panic's "that
                    // player puts" on THEIR shuffle is a table rule, as Puzzle Box.
                    Rx(@"\b(?:target opponent|target player|each opponent|each player)\b[^.\n]{0,30}?\bputs? "
                        + @"(?:a|one|two|the|all)? ?(?:\w+ )?cards? from their hand on (?:top|the bottom) of their library")]),

                // Drawing ONE card off a spell you cast replaces the spell — that is
                // card parity, not advantage, which is why Eject and Broadside
                // Barrage do not earn the tag for their trailing "Draw a card". The
                // tag needs a card the opponent does not get: draw two or more, or a
                // draw you can go back to. Decided 2026-09-11 after measuring that
                // firing on any bare "draw a card" cost 179 false positives, the
                // worst precision on the board at 42%.
                //
                // Repeatable means an activated ability (a cost, then a colon) or a
                // recurring trigger. "Whenever" and "At the beginning of" qualify;
                // plain "When this creature enters" does not, because an ETB fires
                // once and is therefore the same one-shot replacement as a cantrip.
                (CardEffect.CardAdvantage, [
                    Rx(@"draws? (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards"),
                    Rx(@"^[^\n:]{1,70}:[^\n]{0,100}draws? (?:a|one) card", RegexOptions.Multiline),
                    // SACRIFICING ANOTHER PERMANENT to draw is advantage (2026-09-21/
                    // 22, 10 of 10), read past the 100 window, 2026-11-13: Priest of
                    // Forgotten Gods' "{T}, Sacrifice two other creatures: Any number
                    // of target players each lose 2 life and sacrifice a creature of
                    // their choice. You add {B}{B} and draw a card" (Removal, Ramp,
                    // CardAdvantage and Burn by hand). The window is not widened for
                    // every activated draw, which was measured and rejected at 260
                    // (3 right, 3 wrong, see below); only a cost that names ANOTHER or
                    // OTHER permanent is asked, and Priest is the only card in the
                    // store that says it past the 100.
                    Rx(@"^[^\n:]{0,60}\bsacrifice [^\n:]{0,60}\b(?:another|other)\b[^\n:]{0,60}:[^\n]*\bdraws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // The station prefix is part of the anchor: a Spacecraft
                    // prints its abilities behind "3+ | " and "12+ | ", and the
                    // trigger word is no longer first on the line. Uthros
                    // Research Craft draws on every artifact you cast.
                    Rx(@"^(?:\d+\+ \| )?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card", RegexOptions.Multiline),
                    // …and two draws of YOURS that a long trigger puts past the
                    // 160: "Otherwise, you draw a card" (Gandalf, Westward
                    // Voyager) and a villainous choice whose first branch is your
                    // draw (Davros), both tagged by the human on 2026-09-29.
                    // Widening the window to 260 instead was measured the same
                    // day: 3 right and 3 wrong (Captain Howler, Charitable Levy,
                    // Finneas), because past 160 the draw is often somebody
                    // else's. (Captain Howler is this tag since 2026-11-03, through
                    // the window rule below.)
                    Rx(@"^(?:whenever|at the beginning of)[^\n]*(?:\botherwise, you draw a card|villainous choice — you draw a card)",
                        RegexOptions.Multiline),
                    // …and an ACTIVATED ability whose draw closes a punisher past
                    // the 100: the opponent chooses, and either branch pays you.
                    // Cmdr. Troi, Outgoing Empath's "{T}: Target opponent whose
                    // turn it is may cast a spell … If they do, you copy that spell
                    // … If they don't, you draw a card" — a conditional draw is
                    // decided by the repetition (2026-10-27). Read 2026-12-20.
                    Rx(@"^[^\n:]{1,70}:[^\n]*\bif they don't, you draw (?:a|one) card", RegexOptions.Multiline),
                    // The same trigger with ONE SENTENCE in front of it. Rowen
                    // says "Reveal the first card you draw each turn. Whenever
                    // you reveal a basic land card this way, draw a card", and
                    // the anchor above wants the trigger word first. Reading the
                    // trigger word ANYWHERE was measured on 2026-09-18 and loses
                    // 11, so this allows exactly one short sentence and no more.
                    Rx(@"^[^\n]{0,70}\. (?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // A WINDOW opened by a one-shot, "whenever X THIS TURN, draw a
                    // card" or "UNTIL END OF TURN (or your next turn), whenever X,
                    // draw a card", draws on every X and is this tag, ruled
                    // 2026-11-03 ("CA, si ripete", the same reading as "Si ripete =
                    // CA"): Warhost's Frenzy named, Captain Howler reached and
                    // handed back (3 of 5 reviewed were tagged before, Maeve and
                    // Summon: Leviathan through other rules). The Clone
                    // Saga stays out on the chosen card name, the trigger
                    // difficulty of 2026-09-22 (ADrawYouCannotCount). Read wherever
                    // it sits on the line, behind a kicker clause or a pump.
                    Rx(@"[.,] whenever\b[^.\n]{0,120}\bthis turn, (?:you )?draws? (?:a|one) card"
                        + @"|\buntil (?:end of turn|your next turn), whenever\b[^.\n]{0,120}, (?:you )?draws? (?:a|one) card"),
                    // The window can be a REPLACEMENT that moves the draw to you,
                    // ruled 2026-12-13 (left against the
                    // recommendation): Plagiarize, "Until end of turn, if target
                    // player would draw a card, instead that player skips that
                    // draw and you draw a card", steals every draw of the turn and
                    // is this tag, an exception to the one-shot count. It is not
                    // the replacement of ReplacesTheDraw, which spends a draw of
                    // YOURS on something else: here the card comes to you. Counted:
                    // 1 of 1 reviewed (Plagiarize), nothing else moves. The standing
                    // sibling Notion Thief ("except the first one they draw in each
                    // of their draw steps", unreviewed) is NOT read: it waits on the
                    // opponents' extra draws (ADrawYouCannotCount's opponents'
                    // choice), and the "until end of turn" anchor keeps it out.
                    Rx(@"\buntil end of turn, if target player would draw a card, instead that player skips that draw and you draw a card"),
                    // Three more shapes of the same trigger, each tagged by hand
                    // on the one reviewed card that says it (2026-10-14): an
                    // ENTERS trigger joined to a repeating one, "When this
                    // enchantment enters and whenever you cast a spell …, draw a
                    // card" (Up the Beanstalk); and a draw of YOURS past the 160,
                    // said as "and YOU draw a card" (The Toymaker's Trap) or as a
                    // closing sentence of its own, "Draw a card." (Erestor of the
                    // Council). Not the 260 window rejected above. Orcish
                    // Bowmasters' "whenever an opponent DRAWS" is not "draw a
                    // card"; Ivora's Blood reminder is kept out by the Blood
                    // guard, so a comma written in front of "draw" for it was
                    // MEASURED AND DROPPED.
                    Rx(@"^when [^\n,]{0,60} and (?:whenever|at the beginning of)[^\n]{0,160}\bdraw (?:a|one) card"
                        // …and "Then draw a card." closing a long upkeep trigger
                        // (Fisher's Talent, read 2026-10-16).
                        + @"|^(?:whenever|at the beginning of)[^\n]*(?:\band you draw (?:a|one) card|\. (?:then )?draw (?:a|one) card\.$"
                        // …and the same closing draw behind a condition, "If that
                        // creature's power is 4 or greater, draw a card." (Aradesh,
                        // the Founder, read 2026-10-27: 12 of 14 reviewed written
                        // this way are tagged; Finneas, Ace Archer was corrected by
                        // name and Nael, Avizoa Aeronaut stays Filter). Vetoes for "if
                        // you do" (a loot: the parity guard reads it) and "if you
                        // don't" (Shiko and Narset, behind an ability word) were
                        // tried and moved no card.
                        // "…, YOU draw a card." with a reminder after it is the
                        // same sentence: Anowon, the Ruin Thief's "If the player
                        // mills at least one creature card this way, you draw a
                        // card. (To mill …)", +CardAdvantage by hand (read
                        // 2026-11-28, 1 of 1 reviewed beside Freyalise's Charm).
                        + @"|\. (?:then )?if [^.\n]{0,80}, (?:you )?draw (?:a|one) card\.(?: \([^)\n]*\))?$)",
                        RegexOptions.Multiline),
                    // A combat trigger of your own whose draw sits past the 160 as a
                    // closing sentence, "Then if you control six or more Humans,
                    // draw a card." (Éowyn, Shieldmaiden), or as the vote's tied
                    // branch (Galadriel, Elven-Queen), both tagged by hand (read
                    // 2026-10-16). Oil-Gorger Troll's draw is an enters trigger.
                    Rx(@"^(?:will of the council — )?at the beginning of combat on your turn,[^\n]*(?:\. then if you control [^,\n]{0,40}, draw (?:a|one) card\.$"
                        + @"|guidance gets more votes or the vote is tied, draw (?:a|one) card\.$)",
                        RegexOptions.Multiline),
                    // Arcane Bombardment copies what it exiled and casts any number
                    // of the copies, every first spell of the turn (read 2026-10-16).
                    Rx(@"then copy each card exiled with this \w+\. you may cast any number of the copies"),
                    // An extra upkeep, draw step and everything else every turn:
                    // Shadow of the Second Sun, tagged by hand (read 2026-10-16).
                    Rx(@"there is an additional beginning phase"),
                    // "An ADDITIONAL card" is a card, ruled 2026-09-21. Howling
                    // Mine and Sylvan Library say it and are tagged; the one
                    // card that says it and is not — Anvil of Bogardan — takes
                    // the card straight back ("then discards a card") and the
                    // parity guard already reads that.
                    //
                    // "Draws UP TO n cards" joins it without the "may": that
                    // word is what separates Diminishing Returns, which is
                    // tagged, from Truce and Temporary Truce, where every player
                    // MAY decline and the two of them are not.
                    Rx(@"draws? (?:an|\w+) additional cards?|(?<!may )draws? up to \w+ cards"),
                    // "Draw a card for each creature you control" is multi-card draw
                    // written the other way round, and the count-first wording was
                    // missed entirely: Balance of Power, Baleful Stare, Become the
                    // Avalanche. Worth 24 recovered for 2 wrongly fired.
                    // Not a card for each card the DRAWER discarded, read
                    // 2026-11-06: as many back as were given is a wheel or a
                    // rummage, Filter (Change of Fortune's "you've discarded",
                    // Mishra's Command's "they may discard … then they draw a card
                    // for each card discarded this way"; see the Filter pattern
                    // beside DrawThatManyHandedBack). Syphon Mind's "you draw a
                    // card for each card discarded this way" by the others stays.
                    // A "they draw a card for each" of anything else was tried
                    // and moved no card: none is printed.
                    Rx(@"(?<!\bthey )draws? a card for each(?! card you've discarded)"
                        // …nor "equal to" the cards discarded this way (Borrowed Knowledge's wheel, 2026-12-20).
                        + @"|draws? cards equal to(?! the number of cards discarded this way)"),
                    // Mill a few and put ALL of a kind from among them into your
                    // hand: more than one card kept, a card even once (the
                    // "take more than one" reading). Tazri and Beluna Grandsquall,
                    // both tagged by the human on 2026-09-29, and the only two
                    // cards in the store written this way.
                    Rx(@"\bmills? (?:\w+|x) cards\.? (?:then )?put all [^.\n]{0,100}from among the milled cards into your hand"),
                    // …and the count-first version of the same sentence, where
                    // the "for each" opens it and the draw closes it: Mob
                    // Verdict pays a card per vote you took, Tempt with Bunnies
                    // one per opponent who accepted. Both tagged, and they are
                    // the only two reviewed cards written this way.
                    //
                    // Not "for each opponent who CAN'T, you draw a card", read
                    // 2026-10-16: it follows a discard and pays you only when an
                    // opponent has no card to give, a conditional rider
                    // (Refurbished Familiar, 0 of 1 tagged; hand: Discard alone).
                    // A mana symbol is a word here too, read 2026-10-23: "for each
                    // {U}{U} spent to cast it, draw a card" (Bladecoil Serpent).
                    Rx(@"for each (?![\w '{}]{0,40}\bcan't, )[\w '{}]{0,40}, (?:you )?draws? (?:a|one) card"),
                    // ONE trigger word covering TWO events is two cards, not
                    // one: Cryogen Relic draws when it enters and again when it
                    // leaves, so the artifact replaces itself and pays a card
                    // on the way out. One reviewed card says it, tagged.
                    Rx(@"enters or leaves the battlefield, draws? (?:a|one) card"),
                    // CUMULATIVE UPKEEP paid in CARDS draws one more every turn
                    // it survives, and the draw is written where a cost goes so
                    // no rule was looking there. Psychic Vortex is the only
                    // reviewed card that charges cards this way and it is
                    // tagged (ruled 2026-09-22).
                    Rx(@"cumulative upkeep—draws? "),
                    // BOTH PLAYERS reveal the top of their library and BOTH
                    // take it, every end step. Symmetry is not parity when
                    // everybody gains — this is Howling Mine's reading, which
                    // the human gave by name on 2026-09-22, and the guard that
                    // reads a draw for somebody else has nothing to withdraw
                    // because you are one of the somebodies. Parker Luck is the
                    // one reviewed card written this way and it is tagged.
                    // Said from YOUR side, read 2026-11-13: Keen Duelist's "you and
                    // target opponent each reveal the top card of your library …
                    // You each put the card you revealed into your hand", every
                    // upkeep, the same Howling Mine reading (CardAdvantage by
                    // hand). Counted: 2 reviewed cards, both tagged, no
                    // unreviewed card.
                    Rx(@"each reveal the top card of their library"
                        + @"[^\n]{0,140}each put the card they revealed into their hand"
                        + @"|each reveal the top card of your library"
                        + @"[^\n]{0,140}you each put the card you revealed into your hand"),
                    // A trigger hiding behind a LABEL. The anchored rule above wants
                    // "whenever" at the start of the line, and modern cards put an
                    // ability word or a Siege bullet in front of it — "Eerie —
                    // Whenever ...", "• Jeskai — Whenever ...". Same bug as the
                    // impulse had, and the same fix; reading the trigger word ANYWHERE
                    // instead was measured and loses 11.
                    Rx(@"^(?:• )?[\w' ]{1,28}— ?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // A Saga chapter that names TWO numbers fires twice, so the card
                    // it draws was bought once and drawn again — the same reading
                    // SeveralChapters gives the put-into-hand rule. Found
                    // 2026-09-20 on Jecht, Reluctant Guardian, whose "I, II — Jecht
                    // Beam — Each opponent discards a card and you draw a card" is
                    // hand-tagged CardAdvantage and was being missed.
                    // Widened 2026-09-21 to ANY number of numbers and to the draw
                    // written without "you": "I, II, III — Pain — You draw a card"
                    // (Summon: Anima), "I, II — Scry 2, then draw a card" (The
                    // Legend of Kuruk), "II, III — Until end of turn, whenever a
                    // Kraken ... attacks, draw a card" (Summon: Leviathan).
                    //
                    // A chapter naming ONE number stays out. "A Saga chapter that
                    // draws is CardAdvantage" was measured whole on 2026-09-21 and
                    // REJECTED at 7 tagged out of 13 — Founding of Omashu, Leaves
                    // from the Vine, Summon: G.F. Ifrit, The Clone Saga, The Tale
                    // of Tamiyo and Vault 11 all draw a chapter's worth and none is
                    // tagged. So it is the REPETITION that earns the tag here, the
                    // same as everywhere else, and not the chapter.
                    //
                    // And the draw has to be UNCONDITIONAL, which is why the
                    // window forbids the word "if" rather than allowing any
                    // character. A chapter that draws only when something else
                    // went its way is the conditional rider the tag has no
                    // ruling on yet, and both reviewed cards written that way
                    // are untagged: The Tale of Tamiyo draws when two milled
                    // cards happen to share a type, and Vault 11 draws only
                    // when a vote produced no creature — and pays every player
                    // when it does.
                    Rx(@"^[ivx]+(?:, [ivx]+)+ (?:(?!\bif\b)[^\n]){0,140}\b(?:you )?draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // The top of your library is a second hand, ruled 2026-09-16:
                    // Fblthp, Glarb and the Traveling Chocobo never run out of cards
                    // to play even though they never draw one.
                    // Removed 2026-11-24: every card the pattern here read (two
                    // alternatives, "you may play/cast … top card of your library"
                    // and "play lands/cards … from the top of your library") is
                    // read by SecondHandOnTop below (measured: no proposal moves).
                    // Looking at N and taking MORE THAN ONE is a draw with selection.
                    // Taking exactly one is Filter, which the Filter rules say and
                    // this deliberately does not contradict. Ruled 2026-09-16.
                    // Widened 2026-09-21: the count can be X, the cards can be
                    // named "from among them", and the look can be written the
                    // other way round — Stargaze says "Look at TWICE X cards
                    // FROM THE TOP of your library. Put X cards from among them
                    // into your hand". "Put UP TO two of them" is the same, read
                    // 2026-10-23 (The Mana Rig).
                    Rx(@"look at (?:the top \w+ cards?|twice \w+ cards?) (?:of|from the top of) your library"
                        + @"[^\n]{0,60}put (?:up to )?(?:two|three|four|five|x|\d+) "
                        + @"(?:of them|of those cards|cards? from among them) into your hand"),
                    // …and taking ALL of a kind is more than one too, however many
                    // that turns out to be: Marina Vendrell reveals seven and keeps
                    // every enchantment. Added 2026-09-27, when milling and
                    // revealing to keep one became Filter and this card with it.
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}"
                        + @"put all [\w ]{1,30}cards from among them into your hand"),
                    // …said "revealed this way", RULED 2026-11-28 ("CA, salvo solo
                    // terre"): every card of a card type, or of the type chosen
                    // first, is this tag even when two are revealed. Winding Way
                    // named (+CardAdvantage by hand on 11-28); Alrund, God of the
                    // Cosmos reached (Filter alone by hand on 11-05, handed back).
                    // LANDS ALONE are not: Wrenn and Seven's +1 is its Ramp, and
                    // Mulch stays out. The type is a card type from a list, so a
                    // printed creature type stays the tribe's (Goblin Ringleader,
                    // Kavu Howler, the tribal ruling of 2026-10-16); a creature
                    // type CHOSEN first is no tribe (Brass Herald, 2026-10-30).
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}put all "
                        + @"(?:(?:nonland |noncreature )?(?:artifact|creature|enchantment|instant|sorcery|planeswalker|permanent)"
                        + @"[\w ]{0,30}? )?cards (?:of the chosen type )?revealed this way into your hand"),
                    // So is "up to two" or "any number of", revealed rather than
                    // looked at (Torsten, Pieces of the Puzzle, Kruphix's Insight):
                    // no reviewed card says it, and without this they would read
                    // as the keep-one shape the same day made Filter.
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,80}"
                        + @"put (?:up to (?:two|three|four|five|x|\d+)|any number of) [\w /,'-]{0,60}cards? "
                        + @"from among them into your hand"),
                    // The same thing counted one card at a time. Memories Returning
                    // says "Put one of them into your hand", then "Then you put one
                    // into your hand", then "Put the other into your hand" — three
                    // cards for a spell, which is advantage by the count and not by
                    // repetition. Written narrowly against the second "Then YOU":
                    // every other reviewed card that reaches into its hand twice
                    // does it CONDITIONALLY ("put two of those cards into your hand
                    // INSTEAD if this spell was kicked" — Consult the Star Charts,
                    // Accumulate Wisdom), and those are Filter and stay Filter.
                    Rx(@"into your hand[^\n]{0,120}then you put one into your hand"),
                    // The top of your library kept as a second hand, and several
                    // cards off a top that you may then play. See SecondHandOnTop
                    // and ExileSeveralAndPlayThem for the measurements.
                    SecondHandOnTop]),

                // Filter is selection at NO net gain: look at some and take one, or
                // hand back exactly what you drew. The rummage family — "you may
                // discard a card. If you do, draw a card" — is the plainest shape
                // there is and had never been read: 14 cards fired on the "you may
                // discard a card. If you do, draw" pattern and 12 of them were
                // already tagged by hand. The activated version ("Discard a card:
                // Draw a card") is the anchored pattern with the colon; its
                // lookahead is what keeps CYCLING reminder text out, because
                // cycling pays a card to replace itself and attacks nobody.
                // Added 2026-09-19.
                // Scry and surveil ARE Filter, ruled 2026-09-19 unconditionally —
                // overturned 2026-09-27 for one made once in passing, see
                // SelectsOnlyInPassing. Read across every printed form, which "scry \d" was
                // not: the bulk carries "scry X" on 17 cards and "surveil X" on 6,
                // and a handful say "scries"/"surveils" because the subject is a
                // player. The count is required so that "whenever you scry OR
                // surveil" — a trigger that watches one happen — stays out.
                // EMPOWER JACE N makes a Jace planeswalker token whose whole job is
                // "[-1]: Surveil 1" and "[-3]: Draw a card", so the keyword is a
                // Filter by itself. Ruled 2026-09-19. Thirty-five cards print it and
                // 31 carry the reminder text, which the surveil rule below already
                // reads; this is for the four that do not — Sanctum Lurker,
                // Theorist's Sanctum, Jace Reality Sculptor and Fatehold Charm.
                // The token is a PLANESWALKER, so Tokens stays out of it.
                (CardEffect.Filter, [Rx(@"\bempowers? jace\b"),
                    Rx(@"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b"),
                    // LEARN is this tag, ruled 2026-11-12 ("Learn = Filter"):
                    // the rummage it offers is a loot. Pop Quiz, tagged by hand;
                    // the other 14 reviewed learn cards (Divide by Zero, Cram
                    // Session, Field Trip, Study Break …) handed back. None of
                    // them is CardAdvantage, which would exclude it (09-27). Not
                    // You Find the Villains' Lair's mode NAMED "Learn Their
                    // Secrets", whose loot is read by its own words.
                    // OVERTURNED IN PART 2026-11-24 ("Learn è Filter ma con le
                    // stesse regole. Se assieme ad altro no, se è su un permanente
                    // solo se ripetuto"): beside another effect it is a rider and
                    // loses the tag: of the 21 reviewed learn cards of the store, 14
                    // are tagged Filter and 12 of them lose it (to be handed back),
                    // while the 7 untagged ones are now right; Pop Quiz and
                    // Overgrown Arch keep it.
                    // The word is asked in OneScryOrSurveil and
                    // LearnBesideAnotherEffect (Cards.cs), not here.
                    // Read through LearnWord (the same 21 cards as the pattern
                    // it replaced, measured 2026-11-24).
                    LearnWord,
                    Rx(@"look at the top \w+ cards? of your library"),
                    // An EXPLORE said in its own words, read 2026-11-13 (explore =
                    // Filter, 2026-09-29): Kianne, Dean of Substance's "{T}: Exile
                    // the top card of your library. If it's a land card, put it into
                    // your hand. Otherwise, put a study counter on it", a land into
                    // the hand or a counter on the card, every tap (Tokens,
                    // CardAdvantage and Filter by hand). Counted: it is the only card
                    // in the store that exiles the top card and keeps it only if it
                    // is a land; no other reviewed card says it.
                    Rx(@"exile the top card of your library\. if it's a land card, put it into your hand\. otherwise, put an? \w+ counter on it"),
                    // SEVERAL UNDER A CAP, ONCE, is still this tag (United
                    // Battlefront, read 2026-11-06), said as a dig: Aurora
                    // Awakener's "reveal cards … until you reveal X permanent cards
                    // … Put any number of those permanent cards onto the
                    // battlefield, then put the rest … on the bottom" as it enters,
                    // Filter by hand (2026-11-28, 1 of 1). The dig that puts ALL of
                    // them in chooses nothing (Auspicious Starrix, untagged), and a
                    // land dug for is Ramp (Open the Way, Will Riker).
                    Rx(@"reveal cards from the top of your library until you reveal (?:x|two|three|\d+) permanent cards\b[^.\n]{0,80}\. "
                        + @"put any number of those permanent cards onto the battlefield"),
                    // A dig for a creature of the SACRIFICED creature's type, which
                    // TribalCard keeps from being Cheat: Descendants' Fury, Filter
                    // by hand like Call to the Kindred's look at five (read
                    // 2026-10-30). Not widened to a printed type: Hei Bai's
                    // "Shrine card" is Filter by hand and Tom Bombadil's "Saga
                    // card" untagged, 1 to 1 (until 2026-11-24: Tom Bombadil is
                    // Filter since then, by its own pattern below).
                    //
                    // GENERALISED 2026-11-24 ("la definizione 1 è corretta":
                    // reveal or exile from the top until a hit, the rest to the
                    // bottom, at zero net balance is Filter): what makes it level
                    // is the PERMANENT sacrificed to pay for it, whatever the card
                    // dug for. Audacious Reshapers ("{T}, Sacrifice an artifact:
                    // reveal … an artifact card"), Dreamshaper Shaman ("pay … and
                    // sacrifice a nonland permanent. If you do, reveal …") and the
                    // old Descendants' Fury are Filter by hand, and Kethek,
                    // Crucible Goliath ("sacrifice another creature. If you do,
                    // reveal … a nonlegendary creature card with lesser mana
                    // value") is REACHED (+Filter, handed back). Counted, "sacrifice
                    // a/an/another/one of … reveal cards … until … onto the
                    // battlefield … the rest on the bottom": 4 reviewed cards, 3
                    // tagged Filter and Kethek the reached one.
                    // WIDENED THE SAME DAY ("Filter a entrambe"): the
                    // definition counts only the zero balance, so WHERE THE REST
                    // GOES (exiled, shuffled, the bottom) and WHERE THE CARD GOES
                    // (the battlefield or the hand) do not matter, and the
                    // permanent sacrificed may be the card ITSELF: Sacred Guide's
                    // "Sacrifice this creature: Reveal … a white card. Put that card
                    // into your hand and exile all other cards" (untagged by hand)
                    // and Aspiring Champion's "sacrifice it. If you do, reveal …
                    // shuffle the rest" (Burn by hand, which it keeps) are REACHED,
                    // +Filter. This replaces the note that kept Aspiring Champion
                    // out for shuffling. Spinner of Souls, Rohirrim Chargers and
                    // House Cartographer pay nothing and repeat, which is
                    // CardAdvantage: none of them says "sacrifice" before the dig.
                    Rx(@"\bsacrifice (?:a|an|another|one of|this \w+|it)\b[^\n]{0,150}?\breveal cards from the top of your library until you reveal [^.\n]{0,100}[.,]"
                        + @"[^\n.]{0,40}\b(?:onto the battlefield|into your hand)\b"),
                    // …and Tom Bombadil's dig for a Saga on the final chapter of one:
                    // that Saga then leaves, one out and one in, zero balance
                    // (2026-11-24, "… definizione 1: il permanente pagato"), REACHED
                    // (untagged by hand), 1 of 1: no other card says it.
                    Rx(@"whenever the final chapter ability of a saga you control resolves, reveal cards from the top of your library until you reveal a saga card\. put that card onto the battlefield"),
                    // …and an ARTIFACT's polymorph, the dig paid with the target's
                    // sacrifice: the artifact is almost always your own (2026-12-20,
                    // Shape Anew). A creature's polymorph stays Removal (Polymorph,
                    // Proteus Staff, Transmogrify).
                    Rx(@"the controller of target artifact sacrifices it, then reveals cards from the top of their library until they reveal an artifact card"),
                    // A creature that ONCE (it enters, it exploits) sacrifices "a
                    // creature" — itself included — to draw ONE card is -1 +1, zero
                    // balance, Filter and no CardAdvantage (ruled 2026-11-24,
                    // "Filter"): Crypt Lurker's "you may sacrifice a creature or
                    // discard a creature card. If you do, draw a card" (the discard
                    // is parity anyway) and Stitched Assistant's "when this creature
                    // exploits a creature, scry 1, then draw a card", both Filter by
                    // hand. Two cards stay CardAdvantage (Fell Stinger, Unscrupulous
                    // Contractor) and a sacrifice that repeats does too (Soulreaper
                    // of Mogis, Gibbering Barricade, Spark Reaper, Kels, Thalia and
                    // The Gitrog Monster). The scry may be blanked first (the rider
                    // veto), hence the loose gap before "draw". Not "ANOTHER
                    // creature": it cannot be the card itself, so the one card is a
                    // gain (a permanent paid is no card, 2026-11-07); no card in the
                    // store says it on entering (2026-11-24).
                    Rx(@"^when this creature enters, you may sacrifice a creature(?: or discard a creature card)?\. if you do, draw a card\."
                        + @"|^when this creature exploits a creature,\s*(?:scry \d+)?,?\s*(?:then\s+)?draw a card\.", RegexOptions.Multiline),
                    // The same level swap with the dig EXILED and CAST: Unpredictable
                    // Cyclone makes a cycling ability exile cards "until you exile a
                    // card that shares a card type with the cycled card", cast it
                    // free and put the rest on the bottom — the draw it replaces
                    // for a card (Filter by hand, read 2026-11-24, 1 of 1:
                    // no other card says "shares a card type with the cycled card").
                    Rx(@"exile cards from the top of your library until you exile a card that shares a card type with the cycled card\."
                        + @"[^\n]{0,80}\bthen put the exiled cards that weren't cast this way on the bottom of your library"),
                    // Removed 2026-11-24: "discard … then draw" matched 0 of 32580
                    // store cards.
                    Rx(@"draws? [\w ]{0,20}cards?[.,] ?(?:then |and )?(?:you may )?discards?"),
                    // The same exchange written discard-first WITH a count:
                    // "Discard a card, then draw two cards" (Romantic Rendezvous,
                    // Summon: Kujata's third chapter), which the pattern above
                    // misses (it wants the draw first; the "discard … then draw"
                    // pattern removed above could not cross the comma). The
                    // lookahead keeps CYCLING out, which is what an earlier and
                    // looser version of this pattern swallowed: it fired
                    // on 45 cards of which only 4 were tagged.
                    // Not THEIR loot: Memory Worm makes the player it hit discard
                    // and draw (untagged Filter by hand, 2026-10-14). "Target
                    // player" can be you, and Forget is Filter by hand.
                    Rx(@"(?<!\bthat player )discards? (?!this card)(?:a|one|two|three|four|five|x|\d+) cards?,? (?:then |and )(?:you )?draws?"),
                    Rx(@"you may discard (?:a|one|up to \w+|any number of) cards?\.? ?(?:if you do, )?draws?"),
                    Rx(@"discards? (?:a|one|up to \w+|any number of|that many) cards?, then draws? that many"),
                    // The card discarded may be NAMED by a word — "Discard a
                    // Mountain card or a red card: Draw a card" (Chandra's
                    // Regulator, tagged 2026-10-20). One card only: Sphinx of the
                    // Chimes discards two named cards for four. A veto for a LAND
                    // card (Soul of Windgrace, CardAdvantage alone) was tried and
                    // moved no card.
                    Rx(@"^[^\n:]{0,50}discard (?!this card)(?:(?:a|an|one) [\w-]+ card|(?:a|one|\w+) cards?)[^\n:]{0,30}: ?draw",
                        RegexOptions.Multiline),
                    // The two halves change hands without the word "discard": you may
                    // draw and then hand one back (Oblivious Bookworm, Rook Turret),
                    // or pay the card by some other verb — Brainstorm and Dream Cache
                    // put cards back on top, Lat-Nam's Legacy shuffles one in,
                    // Jandor's Ring hands back exactly what it just drew. Each is a
                    // card changing places at no net gain, which is Filter exactly.
                    //
                    // Loot is not reused wholesale, which was tried and measured:
                    // Loot's middle alternative reads CYCLING reminder text as a loot
                    // and fires on 45 cards of which 4 are tagged, costing 42 false
                    // positives on its own. DrawPaidForWithACard (Cards.cs) is the
                    // part that was kept: its five alternatives fire on 3, 1, 1, 5
                    // and 1.
                    Rx(@"(?:you may )?draws? (?:a|one|\w+) cards?\. if you do, discard"),
                    // The card can be a LAND instead, either way round: Highway
                    // Robbery's "discard a card or sacrifice a land. If you do,
                    // draw two cards" is level with the spell counted, and was
                    // read as a draw two. Named Filter by the human 2026-09-27.
                    Rx(@"(?:sacrifice[\w ]{0,25}or )?discard (?:a|one|\w+) cards?(?: or sacrifice (?:a|an) \w+)?\. if you do, draw"),
                    // N for N: Horrid Shadowspinner draws its power and hands the
                    // same number back, which is a rummage however big.
                    Rx(DrawThatManyHandedBack),
                    // N for N plus ONE, with the spell itself spent: Valakut
                    // Awakening's "put any number of cards from your hand on the
                    // bottom of your library, then draw that many cards plus one"
                    // is the count of 2026-11-07 ("the card itself is a card", -1
                    // +1 for the spell) and the put-back-and-draw of Brainstorm
                    // and Dream Cache (DrawPaidForWithACard): Filter by hand,
                    // 2026-11-24, 1 of 1. Into the Fire's second mode says
                    // the same words (Wipe by hand, 10-09) and is REACHED, +Filter.
                    Rx(@"put any number of cards from your hand on the bottom of your library, then draw that many cards plus one"),
                    // …and the other way round, a card back FOR EACH card
                    // discarded, read 2026-11-06: Change of
                    // Fortune's wheel of your hand and Mishra's Command's "they
                    // may discard up to X cards. Then they draw a card for each
                    // card discarded this way" (Filter by hand, 11-05 and 11-03).
                    Rx(@"\bdiscard (?:your hand|up to \w+ cards)[.,] then (?:they |you )?draws? a card for each card "
                        + @"(?:you've |they've )?discarded"
                        // The same wheel counted "equal to": Borrowed Knowledge's mode (2026-12-20).
                        + @"|\bdiscard your hand, then draw cards equal to the number of cards discarded this way"),
                    DrawPaidForWithACard,
                    // A discard charged as an ADDITIONAL COST is still a card
                    // changing places — Grab the Prize pays one to draw two, which
                    // with the spell itself is exactly level, and is functionally
                    // Abandon Attachments with the discard moved into the cost line.
                    // Ruled 2026-09-19.
                    Rx(@"as an additional cost to cast this spell,[^\n.]{0,60}discard"
                        + @"[\s\S]{0,120}draws? (?:a|one|two|three|four|five|x|\d+) cards?"),
                    // SOMEBODY ELSE'S TOP, rearranged or trimmed, ruled 2026-09-27
                    // ("sì, guardare e basta no"), overturning the 2026-09-19
                    // measurement that had it out at 2 of 8. What counts is doing
                    // something to the cards — back in any order, one into their
                    // graveyard, one to the bottom, one exiled: Natural Selection
                    // and Elemental Augury print the same words and were tagged
                    // both ways. Only LOOKING is not this (Orcish Spy, Visions).
                    // A card that then lets you CAST from that pile is not this
                    // either: their cards played are CardAdvantage at most (Black
                    // Cat, Laughing Jasper Flint; Steal until 2026-11-08, and three
                    // or more are Mill too since 2026-11-28). Not inside brackets: manifest
                    // dread's reminder has the victim look at their own library.
                    // Only a top YOU could be the owner of, ruled 2026-11-06 ("Fuori:
                    // solo le tue carte"): Filter is choosing the cards you will have,
                    // so "TARGET OPPONENT's" and "EACH OPPONENT's" left (Cruel Fate,
                    // Sealed Fate, Precognition, 3 of 3 by hand, named), and "target
                    // player" stays because you can point it at yourself, like Forget.
                    Rx(@"(?<!\([^()\n]*)looks? at the top (?:\w+ )?cards? of "
                        + @"(?:target player's|their|that player's) library"
                        + @"(?![^\n]{0,300}\byou may (?:play|cast))[^\n]{0,200}"
                        + @"(?:in any order|into (?:their|that player's) graveyard|on the bottom of (?:their|that player's) library"
                        + @"|exile (?:one|any number) of (?:them|those cards)|puts? one of them back)"),
                    // The top card looked at every upkeep until ONE of a kind is
                    // taken, and then the card transforms: one card chosen, even
                    // once (Filter, 2026-11-06). Sidequest: Catch a Fish,
                    // Filter by hand since 2026-09-25 with no rule reading it.
                    Rx(@"look at the top card of your library\. if it's an? [\w ]{0,30}card, you may reveal it and put it "
                        + @"into your hand\. if you put a card into your hand this way, [^.\n]{0,60}\btransform"),
                    // MILL OR REVEAL N AND KEEP ONE is the look-at-N shape, ruled
                    // 2026-09-27: "sì, ma in caso di terre è ManaFix". Cache Grab,
                    // Malevolent Rumble, Rosheen and Wood Sage were tagged, Eerie
                    // Gravestone was the human's slip. A LAND kept this way is
                    // ManaFixing instead — see LandFromAmongThemToHand. "From among
                    // the MILLED CARDS" is the same words (Seed of Hope, Picklock
                    // Prankster, Wrenn and Realmbreaker's −2, 2026-10-14).
                    // "Put up to one enchantment card MILLED THIS WAY into your
                    // hand" (Terra, Magical Adept, 2026-10-16). "Then RETURN a
                    // creature card milled this way to your hand" (Monster
                    // Manual's Zoological Study, 2026-10-23).
                    Rx(@"(?:\bmill|reveal the top) (?:\w+|x) cards?[^\n]{0,120}?"
                        + @"(?:put [^\n]{0,60}from among (?:them|the cards milled this way|the milled cards) into your hand"
                        + @"|put all of them with that name into your hand"
                        + @"|put (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way into your hand"
                        + @"|return (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way to your hand)"),
                    // …and the one kept CAST free or put ONTO THE BATTLEFIELD, read
                    // 2026-10-16, each the one reviewed card that says it: "mill X
                    // cards. You may cast an instant or sorcery spell … from among
                    // them without paying" (Summons of Saruman), "mill seven cards.
                    // Then put a creature, enchantment, or land card from among the
                    // milled cards onto the battlefield" (Bramble Familiar), and
                    // "reveal the top X cards … put any number of Aura cards … from
                    // among them onto the battlefield" (Knickknack Ouphe; the
                    // look-at form of it is 7 of 7 reviewed). Not a LAND alone,
                    // which is Ramp (Shigeki, the 2026-09-20 ruling below).
                    // Without the "may" and with a long cap: Smelting Vat puts
                    // "up to two noncreature artifact cards with total mana value
                    // less than or equal to the sacrificed artifact's mana value"
                    // (tagged 2026-10-22). Not ALL of a kind, which is no choice
                    // (Animist's Awakening's lands, Muxus's Goblins), nor A
                    // RANDOM one (Getaway Barrel).
                    Rx(@"\bmill (?:\w+|x) cards?\. you may cast [^.\n]{0,80}from among them without paying"
                        + @"|\bmill (?:\w+|x) cards?\. then put [^.\n]{0,60}from among the milled cards onto the battlefield"
                        + @"|reveal the top (?:\w+|x) cards? of your library\. (?:you may )?put (?!all\b|a random\b|(?:a|up to one) (?:basic )?land cards?\b)"
                        + @"[^.\n]{0,120}from among them onto the battlefield"),
                    // …and CHOSEN from among them before they go to hand: Green
                    // Sun's Twilight reveals X plus one and keeps a creature
                    // and/or a land (Filter by hand, 2026-10-14).
                    Rx(@"reveal the top (?:\w+|x)(?: plus one)? cards? of your library\. choose [^.\n]{0,60}from among them\. "
                        + @"put (?:it|that card|those cards) into your hand"),
                    // …and said as "put one of them" (Reviving Vapors, 2026-12-20).
                    Rx(@"reveal the top (?:\w+|x) cards? of your library and put one of them into your hand"),
                    // A DIG that offers each card in turn until you keep one: you see
                    // more than you keep (Tainted Pact, 2026-12-20).
                    Rx(@"exile the top card of your library\. you may put that card into your hand unless[^.\n]{0,80}\. "
                        + @"repeat this process until you put a card into your hand"),
                    // Four more shapes named Filter by the human on 2026-09-27, one
                    // card each in the reviewed set: a WHEEL that gives back what
                    // it took (Winds of Change), a search that EXILES what it finds
                    // to thin the library (Foresight, Mana Severance), and Scroll
                    // Rack trading cards from hand with the top.
                    Rx(@"shuffles? (?:the cards from )?(?:their|your) hand into (?:their|your) library, then draws? that many cards"),
                    // …and the same exchange with a CHOICE of how many cards go back:
                    // Credit Voucher's "Shuffle any number of cards from your hand into
                    // your library, then draw that many cards" (Filter by hand,
                    // 2026-12-10; the paid, sacrificed card itself, as the wheel above:
                    // 1 of 1 reviewed with this wording).
                    Rx(@"shuffle any number of cards from your hand into your library, then draw that many cards"),
                    // NOT a top revealed with the OPPONENT choosing the card that
                    // goes onto the battlefield, ruled 2026-12-13 ("perde
                    // Filter"): Animal Magnetism's "An opponent chooses a creature
                    // card from among them" selects nothing for you, as the
                    // definition says (you choose). Read 2026-12-12 on its hand tag
                    // and taken out again with the tag.
                    // The same wheel through the graveyard: Decaying Time Loop
                    // discards your hand and draws that many, Path of the
                    // Pyromancer that many plus one (both Filter by hand,
                    // 2026-10-14). YOUR hand only — Shocker and Sycorax Commander
                    // make the OPPONENT do it, and are Discard.
                    // "If you do" in place of "then" is the same wheel, read
                    // 2026-12-23 (Forgotten Creation).
                    Rx(@"discard all the cards in your hand[^\n]{0,60}(?:then|if you do,) draw that many"),
                    // The same wheel for a TARGET player, who can be you, or for EACH one
                    // (Collective Defiance, Incendiary Command). "That player" was hit by the card
                    // and is never you (Shocker), and "minus one" is a loss (Dark Deal).
                    Rx(@"\b(?:target|each) player discards all the cards in their hand, then draws that many cards(?! minus)"),
                    // …but not cards exiled to be CAST, which is no thinning of
                    // the library (Ugin, Eye of the Storms' −11, 2026-09-29).
                    // ONE land exiled thins the same way: Strata Scythe, named
                    // Filter with Mana Severance and Trench Gorger on 2026-11-10
                    // ("puliscono il mazzo ma poi la terra non è in uso"). Only a
                    // land: Distant Memories and Hoarding Dragon exile ONE card
                    // to have it later, and are Tutor.
                    Rx(@"search your library for [^.\n]{0,40}cards?, exile them, then shuffle"
                        + @"(?!\.[^\n]{0,30}you may (?:cast|play) (?:those cards|them))"
                        + @"|search your library for [^.\n]{0,40}\bland card, exile it, then shuffle"),
                    Rx(@"put that many cards from the top of your library into your hand"),
                    // Vault 112: Sadistic Simulation's chapter III exiles that
                    // many off the top and lets you play ONE of them free: a
                    // look and one kept, so Filter, and also Cheat (next to
                    // the Cheat patterns). Ruled 2026-10-16; the one card
                    // written this way, 0 of 1 tagged by rule.
                    ExileThatManyAndPlayOne]),

                // The [\w ] runs still cannot cross a FULL STOP, which is what keeps
                // a card that exiles from a graveyard in one sentence and bounces a
                // creature in the next from reading as recursion. But they could not
                // cross a COMMA or a SLASH either, and that is where modern cards
                // put their card-type lists: "one or two target creature AND/OR
                // planeswalker cards", "non-Assassin historic card", "up to one
                // target creature card, up to one target Mount card, …". Widened
                // 2026-09-19 to allow punctuation inside the run but not a stop —
                // worth 4 more Regrowth and 2 more Reanimate, at no cost.
                (CardEffect.Reanimate, ReanimatePatterns),

                // The sibling of Reanimate: same origin, different destination.
                (CardEffect.Regrowth, RegrowthPatterns),

                (CardEffect.Mill, MillPatterns),

                (CardEffect.Buff, BuffPatterns),

                (CardEffect.Protection, ProtectionPatterns),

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
                (CardEffect.Burn, [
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
                    // …a LIFE TOTAL set to a count of creatures, ruled 2026-12-12
                    // (Biorhythm, Burn by hand 12-10, "come Captive Audience"): the
                    // wording "becomes the number of" is measured at 1 of 1. The
                    // wider "each player's life total becomes" (Worldfire, Repay in
                    // Kind, Sway of the Stars, Arbiter of Knollridge, unreviewed)
                    // is NOT read: it sets a total to a number nobody counted in the
                    // review, and Captive Audience's own "your life total becomes 4"
                    // stays a known disagreement (Burn.md, 2026-11-28).
                    Rx(@"\beach player's life total becomes the number of\b"),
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
                    Rx(LosesLifeSubject + @" ?loses? [\dX]+ life for each")]),

                // Sacrifice is a sacrifice OUTLET: somewhere to put your OWN permanents
                // on demand, which is what makes a stolen creature (see Steal) worth
                // taking. Ruled 2026-09-15. Two things fall out of that and are handled
                // by the guard in Classify: an edict is somebody else sacrificing, and an
                // additional cost to cast is a one-shot price rather than an outlet you
                // can point at anything. Precision 56.5% -> 88.1%, 84 wrong -> 44.
                //
                // The fuel can be a creature, an artifact, or a permanent named as such
                // ("Sacrifice a nontoken permanent:") — Atog, Dwarven Weaponsmith and
                // Infernal Tribute are all Ashnod's Altar with a different thing going
                // in. Artifacts were worth 12 recovered against 7 wrongly fired;
                // "permanent" a further 3 against 0.
                //
                // A LAND is deliberately not on the list, and does not need to be
                // excluded either: "sacrifice a land" is Harrow paying for a fetch and
                // never says "permanent", so it simply does not match.
                //
                // Only a REPEATABLE outlet counts, ruled 2026-09-25 (see
                // SacrificeOutlet for the shapes). The candidates below read every
                // way a card lets you feed your own creatures and artifacts ("any
                // number of" needs nothing: the unbounded "a" already takes the "a"
                // of "any" — measured; "one or more" and "X" do, or Radiant Lotus's
                // "Sacrifice one or more artifacts:" is never asked about), exploit
                // handed to others (Colonel Autumn), a
                // card cast again by sacrificing (Wickerfolk Indomitable), an equip
                // cost (Dissection Tools), and destroying or exiling your OWN
                // permanent at will, which the human ruled an outlet by another name
                // (Despotic Scepter, Rats of Rath, City of Shadows).
                //
                // NB fuel limited to a creature TYPE is not this tag, ruled
                // 2026-12-13 (Sacrifice.md, "Tribes"): a bare "Sacrifice a Goblin:"
                // is never read, and "a Goblin creature" (Airdrop Condor, Starlit
                // Sanctum, Blood-Chin Fanatic's "another Warrior creature") is
                // taken out by WhatAnOutletEats, which IsSacrificeOutlet asks of
                // every card this rule proposes; the gate below still reads it.
                (CardEffect.Sacrifice, [
                    // An Aura "ATTACHED TO this creature" is not a creature
                    // sacrificed (Faunsbane Troll, 2026-10-15).
                    // "UP TO three permanents" is a count like the others, read
                    // 2026-11-06 from Baba Lysaga, Night Witch ("{T}, Sacrifice up
                    // to three permanents:", Sacrifice by hand): the cost in front
                    // of a colon is the repeatable outlet of 2026-09-25, whatever
                    // the number. Counted broad ("sacrifices? up to"): 1 reviewed
                    // card, tagged, and 1 unreviewed.
                    // A hyphenated qualifier is one word (Dreadfeast Demon's "non-Demon
                    // creature", 2026-11-12; see WhatAnOutletEats).
                    Rx(@"sacrifices? (?:a|an|another|two|three|\d+|x\b|one or more\b|up to \w+\b)(?:(?!\battached to\b)[\w -])*(?:creature|artifact|permanent)"),
                    Rx(SacrificeKeywordGranted + @"|\bsacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
                        + @"|" + SacrificesOneOfThem),
                    Rx(SacrificesYourOwnByAnotherVerb, RegexOptions.Multiline)]),

                // A PERMANENT somebody else controls, taken (redefined 2026-11-08).
                // The patterns are in StealPatterns, declared in
                // EffectClassifier.Permanents.cs with the definition and what it
                // dropped; the exiled-then-yours route (Sothera) is in Classify.
                (CardEffect.Steal, StealPatterns),

                // Widened 2026-09-19. The old pair read "search your library for a
                // card" and a list of five card TYPES, and the game names what it
                // fetches in every other way there is: a SUBTYPE (Equipment, Demon,
                // Vehicle, Dragon), a COLOUR ("a black card, a green card, and a blue
                // card"), a COUNT ("three cards", "five cards"), a NEGATION ("a
                // nonland permanent card"), a second ZONE ("your library and/or
                // graveyard"), and every one of those behind an optional "up to two".
                // Twenty-one of the 48 hand-tagged cards went untouched.
                //
                // Still deliberately NOT a land search, which is Ramp or ManaFixing —
                // ANY land since the redefinition of 2026-11-08 (Demonic Tutor: a
                // card the searcher chooses), when Elemental Teachings, the one card
                // that had held out against the family, was untagged by name.
                (CardEffect.Tutor, TutorPatterns),

                // The one-line fixers are FixesColourOnThisLine (Combat.cs): any
                // colour, a choice of two, and "mana in any combination of colours",
                // read 2026-10-13 from Great Hall of the Citadel and Wizard's
                // Rockets, both ManaFixing by hand; a free source that says it is
                // withdrawn by EveryFixerIsASource like any other.
                (CardEffect.ManaFixing, [FixesColourOnThisLine,
                    // Two colours of your choice, read 2026-10-30: Guild Globe and
                    // Interplanar Beacon, both ManaFixing by hand (2 of 2).
                    Rx(@"add two mana of different colou?rs"),
                    // Typecycling fetches the colour you are short of, which is the
                    // whole job. Added 2026-09-15; worth 11 on its own.
                    TypeCycling,
                    // A land fetched to HAND fixes the colour you are short of and
                    // ramps nothing — the land still has to be played, off your one
                    // land drop. The same search that puts it onto the BATTLEFIELD is
                    // Ramp instead, and deliberately stays out: measured 2026-09-18
                    // over the 5,035 reviewed cards, to-hand was tagged 28 of 30
                    // (93.3%) and to-battlefield 8 of 51 (15.7%). Worth 17 on its own.
                    LandSearchToHand, LandSearchToTop, LandSearchSplitToHand,
                    // …and dug up to hand, "reveal cards from the top of your
                    // library until you reveal a land card. Put that card into
                    // your hand" (House Cartographer, 2026-10-16), or "a BASIC land
                    // card" (Hermit Druid, 2026-12-06) — see LandDugUpIntoHand.
                    LandDugUpIntoHand,
                    // Lands sacrificed for as many lands searched are the swap of
                    // PaysALandForTheLand, multiplied (Scapeshift, Genesis Device;
                    // 2026-12-20). Here and not there, because that one also
                    // withdraws Ramp, which Genesis Device keeps for its first land.
                    Rx(@"\bsacrifice any number of lands(?: you control)?(?:\.|, then) search your library for up to that many land cards"),
                    // A land made the BASIC TYPE you choose is the colour you are
                    // short of, ruled 2026-10-16 ("MF a entrambe") on Mystic
                    // Compass, which repeats it, and Jinx, which does it once;
                    // a land of yours alike (Unstable Frontier, 2026-12-18).
                    Rx(@"\btarget land (?:you control )?becomes the basic land type of your choice"),
                    // …and so does an Aura that makes its land the type chosen, or
                    // several basic types at once (Phantasmal Terrain, Lush Growth;
                    // 2026-12-20). One fixed type replaces and stays out (Evil
                    // Presence).
                    Rx(@"\benchanted land is the chosen type"),
                    Rx(@"\benchanted land is an? (?:plains|island|swamp|mountain|forest)"
                        + @"(?:, (?:an? )?(?:plains|island|swamp|mountain|forest))+,? and "),
                    // A land tapped for mana that makes the colour of your choice
                    // instead (Harvest Mage, Pulse of Llanowar; 2026-12-17). A fixed
                    // colour instead replaces, like Deep Water, and stays out.
                    Rx(@"produces (?:one )?mana of a colou?r of your choice instead"),
                    // A land of an opponent's chosen out of their exiled cards and
                    // played (Ensign Pavel Chekov, 2026-12-13).
                    Rx(@"choose a land card [^.\n]{0,40}exiled this way\. you may play the chosen cards"),
                    // A colour filter: you feed it mana and it hands back a colour
                    // you did not have. Ruled 2026-09-18, the mirror of the Ramp
                    // ruling — the same ability that adds no mana converts colour,
                    // and that IS the job. Two shapes, and the difference matters:
                    //
                    //   GENERIC in, colour out  — Farrelite Priest "{1}: Add {W}",
                    //   Sea Scryer, Coal Golem. Always a filter.
                    //
                    //   COLOUR in, a DIFFERENT colour out — Fire Sprites "{G}, {T}:
                    //   Add {R}", Agent of Stromgald. The backreference is the whole
                    //   point: Evendo's "{G}, {T}: Add {G} for each creature you
                    //   control" pays green for more green, which is Ramp and not a
                    //   filter, and it was the only thing the first pattern got
                    //   wrong.
                    //
                    // {C} is deliberately not an output colour — colourless fixes
                    // nothing.
                    //
                    // …but not the colour a paid ability hands back "FOR EACH": that is
                    // more mana, not the same mana in another colour. Cabal Coffers's
                    // "{2}, {T}: Add {B} for each Swamp you control" is Ramp alone by
                    // hand (12-10), ruled 2026-12-12; Magus of the Coffers, Cabal
                    // Stronghold and Crypt of Agadeem, unreviewed, say the same.
                    Rx(@"^[^\n:]*\{\d+\}[^\n:]*: add [\w ]{0,20}\{[wubrg]\}(?! for each)", RegexOptions.Multiline),
                    Rx(@"^[^\n:]*\{([wubrg])\}[^\n:]*: add [\w ]{0,20}\{(?!\1)[wubrg]\}", RegexOptions.Multiline),
                    // A Treasure is one mana of whatever colour you were short of.
                    // It fixes however many you get; whether it also RAMPS is the
                    // separate question TreasureAlsoRamps asks. Ruled 2026-09-18.
                    MakesATreasure,
                    // A land with two mana abilities in different colours fixes even
                    // though no single line says "or" — Bleachbone Verge, and the
                    // whole modern "{T}: Add {B}. / {T}: Add {W}." cycle.
                    Rx(@"^\{t\}: add \{([wubrg])\}\.?$[\s\S]{0,120}?^\{t\}: add \{(?!\1)([wubrg])\}", RegexOptions.Multiline)]),

                // Mana ability (dork/rock). Lands are stripped in Classify — a land
                // tapping for its own mana is not "ramp".
                // The land-search rule that used to sit here moved into the guarded
                // branch in Classify, where LandOntoTheBattlefield says the same
                // thing more widely AND asks the two questions this one could not:
                // whose land is it, and did you pay a land for it.
                (CardEffect.Ramp, [TapAddsMana]),

                (CardEffect.Pacify, PacifyPatterns),

                // Cheat: the mana cost of a card the player CHOSE is skipped — put
                // out of the hand or SEARCHED out of the library onto the
                // battlefield, or cast under a standing permission. Ruled
                // 2026-09-18 and redefined 2026-11-03 ("1. CA 2. NO 3. Fuori"):
                // nothing that comes off the TOP of a library is this tag any more,
                // whether it is cast free, put onto the battlefield, looked at and
                // chosen, revealed until a type, milled or cascaded into, once or
                // again and again; and EVERY cap keeps a card out, whatever sets it.
                // See docs/ontology/Cheat.md for the edges and the numbers.
                (CardEffect.Cheat, [
                    // Out of hand. The lookahead keeps LANDS out — "put a basic
                    // Forest card from your hand onto the battlefield" is Gaea's
                    // Touch and is Ramp — and "their hand" is in because Show and
                    // Tell is the card the whole family is named after.
                    // The window is 60 and not 40 because Show and Tell lists four
                    // card types before it gets to the noun. The land lookahead is
                    // narrower on purpose: it uses [\w ], which stops at the first
                    // comma, so a LIST that happens to mention lands (Show and Tell
                    // again) still counts while "put a basic Forest card" does not.
                    // Widened 2026-10-13 to "any number of" and to a card named
                    // with a cap after the noun (Ghalta, Last March of the Ents,
                    // Jhoira, Paladin Elizabeth Taggerdy, Vault 101's "hand or
                    // graveyard", Yuna's Decision; the caps themselves out since
                    // 2026-11-03, below) — but not a LESSER cap, ruled
                    // the same day (Shadowfax, untagged: "lesser = niente"), and
                    // not an OPPONENT putting from their own hand (Wumpus
                    // Aberration), widened 2026-11-05 to a sentence of its own, ". That player
                    // may put", after an exile (Divine Gambit: the opponent's free permanent is no
                    // Cheat of yours; the Cheat.md 2026-11-03 ruling. Measured as a family: "that
                    // player may put ... from their hand" 3 reviewed, 0 tagged). NOT "each player's
                    // upkeep, that player may put" (Braids, Conjurer Adept: it carries you too).
                    // A noun LIST that ends in a land is no land
                    // card either, read 2026-10-25 as Bramble Familiar's out of
                    // the library: Court of Bounty's "a creature or land card",
                    // the one reviewed card it moves.
                    // EVERY mana-value cap keeps a card out, ruled 2026-11-03 ("Ogni
                    // tetto fuori", overturning the 2026-10-25 Covert Technician
                    // ruling that a cap the BOARD sets was the X cap): the damage
                    // dealt (Covert Technician, Broodcaller Scourge, named), the
                    // lands you control (Anticausal Vestige, untagged by hand on
                    // 10-26), a creature's power (Minn; Paladin Elizabeth Taggerdy's
                    // "X or less", reached), the counters (Aether Vial's "equal
                    // to"), as well as the lesser cap (Arni Metalbrow, Kodama of the
                    // East Tree's "equal or lesser").
                    // Read 2026-12-14 from Cheat.md's Caps section (2026-12-13: "An X
                    // the player PAYS or CHOOSES" is a cap, "Fuori, come Aether Vial"): a
                    // creature card "with mana value X", X the counters removed or the
                    // mana paid (Mercadian Lift, Cheat by hand 12-06 and to be untagged;
                    // Metathran Aerostat), and a cap on total power and toughness
                    // ("A cap on something other than the mana value": Meek Attack).
                    // Counted as a family before writing it: "put ... mana value X ...
                    // from your hand" 1 reviewed tagged (Mercadian Lift) against 4 untagged
                    // that no other rule proposes (Kinscaer Sentry, Eddie Brock, Jhoira,
                    // Paladin Elizabeth Taggerdy), 3 unreviewed of which 1 proposed
                    // (Metathran Aerostat); "total power and toughness" from the hand
                    // 0 reviewed, 1 unreviewed and proposed (Meek Attack).
                    // Nor EVERY OTHER player, "each other player may put a creature
                    // card from their hand onto the battlefield" (Hunted Wumpus,
                    // untagged by hand 2026-12-10, a veto: 0 of 1 reviewed with the
                    // creature, 0 of 2 with Charmed Griffin's "artifact or
                    // enchantment"): the opponents' free permanents are no Cheat of
                    // yours, as the opponent's (Wumpus Aberration) and "that player"
                    // (Divine Gambit) above.
                    // Nor the controller of the spell the card countered (Fold into Aether). A
                    // SPACECRAFT card is a tribe's (Unification), and TribalCard does not say so:
                    // it leaves that subtype out for the other tags.
                    Rx(@"(?<!opponent may |\. that player may |\beach other player may |\bits controller may )put (?:an?|any number of|up to \w+|one or more) "
                        + @"(?!spacecraft cards?\b)"
                        + @"(?![^.\n]{0,80}\b(?:lesser\b|less than\b|total power and toughness\b|mana value (?:equal to\b|x\b|\w+ or less\b)))"
                        + @"(?![\w ]{0,25}(?<!(?:creature|artifact|enchantment|planeswalker|permanent),? or )(?:land|forest|island|swamp|mountain|plains) cards? from)"
                        + @"[\w ,/-]{0,60}cards?[\w ,/'-]{0,80} from (?:your|their) hand(?: or graveyard)? onto the battlefield"),
                    // Out of the library by a SEARCH, the one way a library card is
                    // chosen. Natural Order, and since 2026-10-13 "any number of"
                    // (Bilbo). Not a copy of a creature already on the battlefield,
                    // ruled 2026-10-25 on March of Burgeoning Life ("stesso nome";
                    // Tutor alone by hand). Not under a cap, ruled 2026-11-03 ("3.
                    // Fuori", on Green Sun's Zenith): an X the player PAYS (Green
                    // Sun's Zenith, Chord of Calling, Nature's Rhythm, Rocco, Fiend
                    // Artisan), a fixed one (Woodland Bellower's 3, Protean Hulk's
                    // total 6) or a lesser one (Rushed Rebirth, Vivien, Monsters'
                    // Advocate) is Tutor alone. An X the BOARD sets ("where X is")
                    // would stay, but no tutor in the store says it, so the guard
                    // does not ask (an exemption for it was written and turned
                    // nothing red, 2026-11-03). Protean Hulk's "total mana value 6
                    // or less" is the fixed cap's own words; a separate "total"
                    // alternative moved no card.
                    // Any player's library, ruled 2026-11-08 ("Cheat", Bribery,
                    // when Steal stopped taking cards): the card is chosen and its
                    // cost skipped all the same (Inevitable Betrayal, named, Steal
                    // alone by hand until then).
                    Rx(@"search (?:your|target opponent's|an opponent's|that player's) library for (?:an?|any number of|up to \w+) "
                        + @"(?![^.\n]{0,60}?\b(?:mana value (?:\d+|x) or less\b|lesser mana value\b))"
                        + @"[\w ]{0,30}creature cards?(?! with the same name)"
                        + @"[\w ,']{0,40}put (?:it|that card|them|those cards) onto the battlefield"),
                    // The same search for an ARTIFACT, read 2026-12-12 from Cheat.md's
                    // "SEARCHED out of your library ... onto the battlefield" (Tinker,
                    // Tutor and Cheat by hand 12-06: Natural Order for artifacts). Only
                    // when the SPELL's own line is the search, anchored at the start of
                    // the line. Counted broad, "search your library for an artifact
                    // card ... put it onto the battlefield" anywhere: 1 reviewed card
                    // tagged and 4 untagged, and all four are the same search as a COST
                    // of something else (Vexing Puzzlebox's 100 charge counters, Dyfed's
                    // ultimate, Templar Knight's five attackers, Transmutation Font's
                    // three tokens): Tutor alone, so the anchor is what keeps them out.
                    Rx(@"^search your library for an artifact card, put that card onto the battlefield", RegexOptions.Multiline),
                    // GONE 2026-11-03, with the human's "2. NO" and "Fuori" on a look
                    // and a choice: every card put onto the battlefield from among
                    // the cards LOOKED AT, REVEALED or MILLED (the 2026-10-13 ruling:
                    // Arthur, Ojer Kaslem, Majestic Genesis, Bramble Familiar,
                    // Vorinclex), or revealed or exiled "this way" (Doors of Durin,
                    // Eladamri, Hew the Entwood, Over the Top), or revealed UNTIL the
                    // first creature or permanent (the 2026-10-25 reading: Aspiring
                    // Champion, Atla Palani, Polymorph's family). They keep what the
                    // look already earns them, Filter, and nothing else.
                    // A STANDING permission to cast free, and the discriminator is
                    // GRAMMATICAL NUMBER. A standing permission covers a class of
                    // spells, so its wording is plural — "Dragon spells … without
                    // paying THEIR MANA COSTS" (Dracogenesis), "creature spells with
                    // mana value 3 or less" (Aluren), "spells from your hand"
                    // (Omniscience). The impulse rider covers the one card this card
                    // just exiled and is always singular: "you may cast a spell from
                    // among them without paying ITS MANA COST". Reading the object
                    // phrase instead was tried first and let ten riders through,
                    // because they name the card ten different ways.
                    // The plural alone still let the MULTI-card rider through — Ugin
                    // and Arcane Bombardment exile several and say "cast them
                    // without paying their mana costs" — so the object phrase is
                    // tempered as well: anything pointing back at cards this card
                    // exiled is the rider, not a permission.
                    // A FIXED cap keeps it out, ruled 2026-11-03 ("3. Fuori", on
                    // Aluren's "mana value 3 or less", Cheat by hand on 09-08): the
                    // free-cast side of the 2026-10-16 Bobblehead ruling. And any
                    // "from among" is a pile, not a class of spells: Fevered
                    // Suspicion's "among those nonland cards" got past "those
                    // cards" (unreviewed, found 2026-11-03).
                    Rx(@"(?:you|any player|each player|players) may cast "
                        + @"(?!this card\b|this spell\b)"
                        + @"(?![^.\n]{0,60}?\bmana value \d+ or less\b)"
                        + @"(?:(?!\bamong\b|those cards|exiled|from exile|\bthem\b|copies)[\w ,'-]){0,60}"
                        + @"without paying their mana costs"),
                    // A spell out of your HAND cast free (Great Intelligence's Plan,
                    // One with the Multiverse), ruled 2026-10-13, under no fixed cap
                    // (2026-11-03: Marvo's 8 keeps it out).
                    // GONE 2026-11-03 ("1. CA"): spells from among a PILE of exiled
                    // cards, mine or theirs, the 2026-10-13 "carta grossa" (Etali,
                    // Dance with Calamity, Kylox, Wand of Wonder, Plargg and Nassari,
                    // Ral's −8, Kotis, Villainous Wealth, Epic Experiment), and
                    // Ignite the Future's pile played free: what comes off the top is
                    // CardAdvantage, however big it turns out to be.
                    Rx(@"cast (?:a|an|up to \w+|any number of) (?![^.\n]{0,60}?\bmana value \d+ or less\b)[^.\n]{0,40}spells? from your hand"
                        + @"[^.\n]{0,40}without paying (?:its|their) mana costs?"),
                    // The spell may be named by colour and type, ruled 2026-12-23
                    // (World War Hulk's "next red or green creature spell"): the
                    // limits that take the tag away are on the COST.
                    Rx(@"the next [\w ]{0,30}spell you cast [^.\n]{0,40}can be cast without paying its mana cost"),
                    // Another spell's cost paid with something else (Dream Halls,
                    // Cramped Vents, 2026-10-13). The spell may be named by a type
                    // and come out of the graveyard too, read 2026-10-25: Anrakyr
                    // the Traveller's "an artifact spell from your hand or
                    // graveyard", Cheat and Reanimate by hand. Read 2026-11-03 by the
                    // same rulings, each reviewed without the tag the shape never
                    // offered and handed back: a TYPED spell from the hand (Darksteel
                    // Monolith's "a colorless spell you cast from your hand"), one
                    // with no zone named (Demon of Fate's Design's "an enchantment
                    // spell by paying life"), and the next spell paid with life
                    // (Marshland Bloodcaster, unreviewed). A real FIXED price for
                    // every spell is no cap, ruled 2026-11-03 ("7. OK"): Leyline of
                    // Mutation's {W}{U}{B}{R}{G}, Nissa, Worldsoul Speaker's eight
                    // energy, Conspiracy Unraveler's collect evidence 10, each
                    // untagged by hand before 10-25; a type of two words is a
                    // tribe and is not read (Rooftop Storm's "Zombie creature
                    // spells"). Not a spell cast from EXILE, ruled the same day ("8.
                    // OK"): Charred Foyer's exile is its own impulse, a card off the
                    // top, and Tlincalli Hunter never said "a spell".
                    // Read 2026-12-14 from Cheat.md's Caps section (2026-12-13): As
                    // Foretold's "a spell you cast with mana value X or less", X its time
                    // counters, is a cap, so the first alternative skips it ("a {0} cost
                    // for a spell of mana value X or less"). Counted: 1 card, unreviewed
                    // and proposed; no reviewed or other card has the wording.
                    Rx(@"rather than pay the mana cost for a spell(?! you cast from exile| you cast with mana value x\b)"
                        + @"|rather than pay the mana cost for (?:[\w-]+ )?spells you cast"
                        + @"|rather than pay the mana cost for (?:a|an) [\w-]+ spell you cast from your hand"
                        + @"|rather than pay the mana cost of the next spell you cast"
                        + @"|cast (?:a|an) (?:[\w-]+ )?spell(?: from your hand(?: or graveyard)?)? by paying [^.\n]{0,40} rather than paying its mana cost"),
                    // GONE 2026-11-03 ("1. CA"): the cost paid otherwise for a card
                    // off the TOP of a library, the 2026-10-25 Xander's Pact ruling
                    // ("Cheat a tutti") — life (Bismuth Mindrender, Nashi, Valgavoth,
                    // Gwenom, Bolas's Citadel, Inside Information), a discard (The
                    // Infamous Cruelclaw), {1} (Jadzi) — and Eye of Duskmantle's
                    // surveilled cards out of the graveyard, which keeps Regrowth.
                    // GRANTING SUSPEND to a card out of your HAND is a free cast on a
                    // timer, ruled 2026-10-13 (The Eleventh Doctor; The Tenth Doctor
                    // realigned). Not the card suspending ITSELF (Rory Williams), nor
                    // the spell you just cast and paid for (Taigam), and since
                    // 2026-11-03 not a card off the top of the library (Sibylline
                    // Soothsayer, The Parting of the Ways). Taigam's spell is a
                    // "spell from your hand" in Gandalf of the Secret Fire's words,
                    // untagged by hand on 10-26 (read 2026-11-03).
                    Rx(@"(?<!\bspells? )from your hand[^\n]{0,250}gains suspend"),
                    // …and the same suspend spelled out without the keyword, read
                    // 2026-10-25: Alaundo the Seer's time counters on a card from
                    // the hand, cast free when the last one is removed.
                    Rx(@"from your hand and put [^.\n]{0,60}time counters? on it[^\n]{0,200}"
                        + @"when the last time counter is removed[^\n]{0,80}you may cast it without paying its mana cost"),
                    // GONE 2026-11-03 ("Fuori" on a look and a choice, "1. CA" on the
                    // rest): a look at the top few and one of them cast free (Perception
                    // Bobblehead's "lo mettiamo Cheat" of 2026-09-27, Aetherworks Marvel),
                    // a look that exiles the one it keeps and casts it later (Djeru and
                    // Hazoret, The Dragon-Kami Reborn, 2026-10-16), and an exile until a
                    // NONLAND card cast free (Sarevok's Tome, Wanda's Vision). A look stays
                    // Filter; the exiled card cast free stays CardAdvantage. Vault 112:
                    // Sadistic Simulation's one card of the many it exiled is Filter
                    // alone (ExileThatManyAndPlayOne, in the Filter table only).
                    // A card out of your HAND cast free, as Great Intelligence's
                    // Plan, when it is chosen first (The Seventh Doctor), and the
                    // card a loot discarded (Malcolm, named 2026-10-13). One card
                    // each; the impulse rider ("exile the top card … cast it") and
                    // Steal's (Hidetsugu and Kairi) say neither.
                    Rx(@"choose a card in your hand\.[^\n]{0,200}you may cast it without paying its mana cost"),
                    Rx(@"you may cast the discarded card without paying its mana cost")]),
            ];

            FilterPatterns = Rules.First(rule => rule.Effect == CardEffect.Filter).Patterns;
            BurnPatterns = Rules.First(rule => rule.Effect == CardEffect.Burn).Patterns;
            WipePatterns = Rules.First(rule => rule.Effect == CardEffect.Wipe).Patterns;
            DiscardPatterns = Rules.First(rule => rule.Effect == CardEffect.Discard).Patterns;
            BouncePatterns = Rules.First(rule => rule.Effect == CardEffect.Bounce).Patterns;
            ManaFixingPatterns = Rules.First(rule => rule.Effect == CardEffect.ManaFixing).Patterns;
            CheatPatterns = Rules.First(rule => rule.Effect == CardEffect.Cheat).Patterns;
        }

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

        // "End the turn" exiles every spell and ability on the stack. It is
        // Counter on an INSTANT only, ruled 2026-11-08 ("Solo istantanei"):
        // Hurkyl's Final Meditation (tagged) is cast with their spell on the
        // stack; a sorcery never is (Ultima, Day's Undoing), and an ability
        // that ends the turn only on yours is a combo piece, not an answer
        // (Obeka, Sundial of the Infinite) — both untagged or unproposed.
        private static readonly Regex EndsTheTurn = Rx(@"\bend the turn\b");

        // The same creature by keyword, ruled 2026-10-23 ("Sì, sempre Burn" for
        // encore, then "tutto allineato" for the rest): each of these gives the
        // card haste and takes it away at the next end step — dead, exiled or
        // back in hand. Asked by KEYWORD because Phyrexian Dragon Engine,
        // Ziatora's Envoy and Broodmate Tyrant print theirs without the
        // reminder. Creatures only: Mask of the Jadecrafter's unearth returns
        // an artifact nobody attacks with.
        private static readonly HashSet<string> HastyAndGoneKeywords =
            new(["Unearth", "Encore", "Blitz", "Dash"], StringComparer.OrdinalIgnoreCase);

        // Shapes that look like selection and are not. The first three were ruled
        // 2026-09-20 off the nine cards where the classifier said Filter and the
        // hand did not; the others follow, each dated where it is declared, and
        // WithoutFalseSelection blanks them all.
        //
        //   CLOAK AND MANIFEST DREAD turn what you picked FACE DOWN into a 2/2.
        //   Nothing is selected as a card — what the ability gave you is a body,
        //   which is why Curator Beastie and Hide in Plain Sight are Tokens
        //   alone. Named by the keyword rather than by "onto the battlefield",
        //   because a card put onto the battlefield AS ITSELF is still a choice
        //   made: Aang, Gilgamesh, Jet, United Battlefront and Web of Life and
        //   Destiny all do that and all five are tagged Filter.
        //   Both this veto and the land one refuse to fire when the SAME LINE
        //   also puts a card into your hand, because then the card really did
        //   select: Planar Genesis looks at four, takes a land if there is one
        //   and a CARD if there is not, and it is tagged Ramp and Filter both.
        private static readonly Regex LooksAtTopAndMakesBodies = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"(?:\bcloaks?\b|onto the battlefield face down)"
            + @"|manifest dread\.? \(look at the top");

        //   A LAND out of the top few is Ramp, ruled 2026-09-20 on Famished
        //   Worldsire and Ignis Scientia — the same rail that makes a land
        //   search Ramp or ManaFixing rather than Tutor. What you looked at
        //   bought mana, not a choice.
        private static readonly Regex LooksAtTopForALand = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"put (?:a|any number of|up to \w+|\w+) (?:basic |snow )*land cards? from among them");

        //   A LAND KEPT IN HAND out of the few milled, revealed or looked at is
        //   ManaFixing, ruled 2026-09-27 — "in caso di terre è ManaFix". Ainok
        //   Wayfarer, Ostrich-Horse and Town Greeter mill a few and keep a land,
        //   the land fetched to hand the ManaFixing ruling already names.
        //   The keep said "THIS WAY" with no "from among" was not read until
        //   2026-12-08 ("MF a tutte"): Mulch's
        //   "put all land cards revealed this way into your hand", tagged, said
        //   word for word by Wrenn and Seven's +1, untagged on 11-06, and Sparring
        //   Dummy's repeating "put a land card milled this way into your hand",
        //   CardAdvantage alone on 10-16 — both handed back with the tag. A basic
        //   type counts as the land search to hand does (Merfolk Wayfinder's
        //   "Island cards", unreviewed); "all creature and land cards" stays out,
        //   a tutor like Archdruid's Charm (Lair Delve, unreviewed).
        private static readonly Regex LandFromAmongThemToHand = Rx(
            @"(?:\bmill|reveal the top|look at the top) (?:\w+|x) cards?[^\n]{0,120}?"
            + @"(?:put|reveal) (?:a|up to \w+|any number of) (?:basic )?land cards? from among (?:them|the cards milled this way|the milled cards)"
            + @"(?: and put (?:it|them))? into your hand"
            + @"|\bput (?:all|a) (?:basic )?(?:land|plains|island|swamp|mountain|forest) cards? (?:revealed|milled) this way into your hand");

        //   A card looked at and CAST FOR FREE was vetoed here from 2026-09-27,
        //   on Perception Bobblehead (Ramp and Cheat by hand). Withdrawn
        //   2026-10-16: the 10-13 ruling on Kiora, Sovereign of the Deep made
        //   the same words Cheat AND Filter ("Kiora Cheat+Filter"; the tribal
        //   ruling later took only the Cheat), and Bobblehead was handed back.
        //   The exile-and-cast form stays CardAdvantage (Djeru and Hazoret,
        //   Keldon Flamesage).

        //   A connive on the enters trigger that also sends a SPELL back is the
        //   rider Refute's loot is (2026-09-27): Obscura Interceptor is Counter
        //   alone by hand (2026-10-16). The whole line goes, reminder and all.
        private static readonly Regex ConniveBesideACounter = Rx(
            @"^[^\n]*\bconnives\b[^\n]*\breturn up to one target spell\b[^\n]*", RegexOptions.Multiline);

        // A SORCERER ROLE's scry was the Role's, not the card's, from 2026-10-13
        // (Unassuming Sage, Spellbook Vendor and Living Lectern untagged) until
        // 2026-11-06, ruled the other way: "Role = Filter come Equipment". The
        // Role's "whenever this creature attacks, scry 1" comes again on every
        // attack like Candlestick's surveil (10 of 11 such Equipment tagged), and
        // Buff already reads the Role's +1/+1 (10-14). The veto that blanked it
        // (SorcererRoleScry) is gone; the four are named +Filter.

        // An OPPONENT's loot, read 2026-10-24: Balor makes "target opponent
        // draw three cards, then discard three cards at random" (untagged by
        // hand, 2026-10-23) — Memory Worm's reading of 2026-10-14 with the
        // victim named. "Target PLAYER" can still be you (Forget).
        private static readonly Regex TheirLoot = Rx(
            @"\b(?:target|each) opponent draws [^.\n]{0,20}cards?, then discards [^.\n]*");

        // A scry only a TRIBE's spell pays out, the tribal ruling of 2026-10-16:
        // Lapis Orb of Dragonkind's "when you spend this mana to cast a Dragon
        // creature spell, scry 2" (untagged by hand, 2026-10-22). Case-sensitive
        // on the type, as TribalCard is.
        private static readonly Regex ScryForATribe = new(
            @"\b[Ww]hen you spend this mana to cast an? " + ACreatureType
            + @" (?:creature )?spell, (?:scry|surveil) \d+\.?(?: ?\([^()]*\))?",
            RegexOptions.CultureInvariant);

        // Every shape above blanked, for the tag to be asked again.
        private static string WithoutFalseSelection(string text) =>
            ScryForATribe.Replace(TheirLoot.Replace(
            ConniveBesideACounter.Replace(LandFromAmongThemToHand.Replace(TheirDiscardYourDraw.Replace(
                LooksAtTopForALand.Replace(LooksAtTopAndMakesBodies.Replace(text, " "), " "), " "), " "), " "), " "), " ");

        //   AND A LOOT THAT IS NOT YOURS. "Each opponent discards a card AND YOU
        //   DRAW a card" is two different players doing two different things,
        //   not one player trading. Jecht, Reluctant Guardian is Discard and
        //   CardAdvantage and nothing else. The carve-out is deliberate and
        //   matches the one CardAdvantage already makes: "TARGET player" and
        //   "EACH player" stay in, because you can point Forget at yourself and
        //   because Flux loots everybody including you — both were put to the
        //   human on 2026-09-20 and both keep the tag.
        private static readonly Regex TheirDiscardYourDraw = Rx(
            @"(?:each opponent|target opponent|an opponent|each other player|each player other than you)"
            + @"[\w ,'-]{0,30}discards?[\w ,'-]{0,40}(?:and|then) you draw");
    }
}
