using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Wipe"/>. The rulings are in
    /// docs/ontology/Wipe.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // "Destroy all creatures blocking or blocked by this creature" reads
        // like a sweeper and only ever touches what is already in combat with
        // it — Abu Ja'far, Kjeldoran Frostbeast, the Glyph cycle. It is a
        // combat trick, and it was every false positive the widened Wipe
        // patterns (Rules.cs) introduced.
        // …and the sentences that sweep only what attacked or blocked, or
        // only one creature type, plus the dexterity cards. See
        // SweepsOnlyWhatIsInCombat, SweepsOneCreatureType and
        // FlippedOntoTheTable (Combat.cs).
        // …and a board exiled for a turn, back at the next end step. See
        // ExilesTheBoardForATurn.
        private static bool IsWipe(string text)
        {
            if (OnlyWhatIsInCombatWithIt.IsMatch(text) || FlippedOntoTheTable.IsMatch(text))
            {
                return false;
            }

            string swept = WithTheOverloadCast(text);
            string forGood = ExilesTheBoardForATurn.Replace(SweepsOnlyWhatIsInCombat.Replace(swept, " "), " ");
            return WipePatterns.Any(p => p.IsMatch(swept))
                && WipePatterns.Any(p => p.IsMatch(SweepsOneCreatureType.Replace(forGood, " ")));
        }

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
        private static readonly Regex[] WipePatterns =
        [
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
                // The hand named before the permanents (The Great Aurora, Sway of the Stars).
                + @"|\bshuffles [^.\n]{0,60}\ball permanents they own into their library"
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
                // The weakest creature of anybody's at your upkeep only empties the board
                // too, at half the speed (Drop of Honey, Porphyry Nodes). It has to die:
                // Purging Scythe's 2 damage does not empty a board.
                + @"|at the beginning of your upkeep, destroy the creature with the least power"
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
            // Wipe through the patterns above.,
        ];

        /// <summary>The OVERLOAD line with its reminder, and the word it
        /// changes. See <see cref="WithTheOverloadCast"/>.</summary>
        private static readonly Regex OverloadLine = Rx(@"^overload \{[^\n]*change ""target"" in its text to ""each\.""\)", RegexOptions.Multiline);

        private static readonly Regex TargetWord = Rx(@"\btarget\b");

        /// <summary>The text with the spell cast for its OVERLOAD cost added
        /// after it, "target" read as "each" in every line above the overload
        /// line; the text itself when it has none. Asked of the Wipe patterns
        /// only, ruled 2026-11-29 ("Sì, Wipe"): Damn was Removal and Wipe by
        /// hand, Winds of Abandon Removal alone, the same day.</summary>
        private static string WithTheOverloadCast(string text)
        {
            Match overload = OverloadLine.Match(text);
            if (!overload.Success)
            {
                return text;
            }

            return text + "\n" + TargetWord.Replace(text[..overload.Index], "each");
        }

        // Wipe's side of the same question, read a SENTENCE at a time because
        // the sweeper names the combat in words OnlyWhatIsInCombatWithIt does not
        // know: the creatures that DIDN'T ATTACK (Season of the Witch, Total War,
        // Siren's Call, Maddening Imp), the ones BLOCKED BY THAT Wall (Glyph of
        // Doom, Glyph of Reincarnation), the ones BLOCKING ENCHANTED CREATURE
        // (Coils of the Medusa), and the ones that BLOCKED OR WERE BLOCKED (Heat
        // Stroke). Measured 2026-09-27: 0 of the 26 reviewed cards written this
        // way carry Wipe. Blanked rather than vetoed, so a card that also sweeps
        // in another sentence keeps the tag. "X target creatures … damage to EACH
        // OF THOSE creatures" (Choking Vines, Winter Blast) needs no entry here:
        // the damage rule reads the SINGULAR "each creature" only, and the plural
        // is several aimed kills, not a board — an alternative for it was written,
        // and neutralising it turned nothing red. NB damage to EACH attacking or
        // EACH blocking creature is NOT here either: it is a whole side of the
        // combat, and the human tags it Wipe (Lava Storm, Hail Storm).
        private static readonly Regex SweepsOnlyWhatIsInCombat = Rx(
            @"[^.\n]*\b(?:didn't attack|(?:were|was) blocked by (?:that|target)\b|blocking enchanted creature"
            + @"|blocked or was blocked)[^.\n]*");

        // A sweeper of ONE CREATURE TYPE is a tribal card's business, not a
        // board: Goblin Shrine pings each GOBLIN creature, ruled 2026-09-27
        // ("è tribale quindi niente"). Read CASE-SENSITIVELY, which is the only
        // thing that tells a type from an adjective — the game capitalises
        // "Goblin" and never "white" — and so deliberately built without Rx.
        // "Non-Dragon" and "non-Elf" start lower-case and stay sweepers
        // (Crux of Fate's other mode, Eyeblight Massacre). Only the PHRASE is
        // blanked, not the sentence around it: Genesis of the Daleks offers
        // "destroy all Dalek creatures … or destroy all non-Dalek creatures" in
        // one sentence, and the second half is a Wrath.
        private static readonly Regex SweepsOneCreatureType = new(
            @"\b(?:each|all) [A-Z][a-z]+ creatures?\b", RegexOptions.CultureInvariant);

        // A board exiled and brought back at the NEXT END STEP is gone for a turn,
        // not swept: "Not for a turn" (Wipe.md, Out to the hand, the library or a
        // phasing; Teferi, Timeless Voyager's phasing until the end of your next
        // turn is no Wipe either). Read 2026-12-19 on Planar Guide, whose "{3}{W},
        // Exile this creature: Exile all creatures. At the beginning of the next
        // end step, return those cards to the battlefield under their owners'
        // control" is Protection and not Wipe by hand (12-15, 1 of 1 reviewed).
        // Both word orders are read, the clock first (Planar Guide) and the
        // return first (Sudden Disappearance's "Exile all nonland permanents
        // target player controls. Return the exiled cards … at the beginning of
        // the next end step", unreviewed and the one other card it moves: a
        // question in the report). Blanked rather than vetoed, so a card that
        // also sweeps in another sentence keeps the tag. The "next combat"
        // (Legion's Initiative) and "you control" (Ghostway, Eerie Interlude)
        // boards were never Wipe.
        private static readonly Regex ExilesTheBoardForATurn = Rx(
            @"\bexile (?:all|each) [\w ,'-]{0,40}(?:creatures|permanents)\b[^.\n]{0,40}\.\s*"
            + @"(?:at the beginning of the next end step, return (?:those|the exiled) cards"
            + @"|return (?:those|the exiled) cards[^.\n]{0,80}at the beginning of the next end step)[^.\n]*");

        // A DEXTERITY card sweeps whatever it lands on, which is one or two
        // things on a real table: Chaos Orb and Falling Star, both reviewed and
        // neither tagged.
        private static readonly Regex FlippedOntoTheTable = Rx(@"from a height of at least one foot");
    }
}
