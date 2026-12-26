using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Wipe"/>: several creatures of
    /// somebody else's leave the battlefield at once, taken by a rule and not target by target.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Wipe.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // What fights this card and the dexterity cards are refused whole. Everything else that is no board
        // is blanked and the card asked again, so one that also sweeps in another sentence keeps the tag.
        private static bool IsWipe(string text)
        {
            // Bushido and flanking name the combat in their reminder text (Ronin Cliffrider).
            if (OnlyWhatIsInCombatWithIt.IsMatch(Parenthetical.Replace(text, " ")) || FlippedOntoTheTable.IsMatch(text))
            {
                return false;
            }

            string swept = WithTheOverloadCast(text);
            string forGood = ExilesTheBoardForATurn.Replace(SweepsOnlyWhatIsInCombat.Replace(swept, " "), " ");
            return WipePatterns.Any(p => p.IsMatch(swept))
                && WipePatterns.Any(p => p.IsMatch(SweepsOneCreatureType.Replace(forGood, " ")));
        }

        private static readonly Regex[] WipePatterns =
        [
            // All or each, with any adjectives or a list of types before the noun (Wrath of God, Jokulhaups).
            // The lookaheads keep out, in order: cards in a graveyard, your own creatures or a chosen group
            // (Golden Argosy's crew), what a name or a vote picks, and tokens named one by one (Wirefly
            // Hive).
            Rx(@"(?:destroy|exile) (?:all|each)(?: (?!attached\b)[\w-]{1,15},?){0,4}(?: and| or)? (?:creature|permanent)"
                + @"(?![\w ]{0,12}\bcards?\b)(?!s? (?:of the chosen type|you control|chosen this way|that crewed))"
                + @"(?!s? with (?:the same name|that name|the most votes))"
                + @"(?!s? named\b)"),
            // "Those creatures" of a sweep, not one chosen for each opponent (Highcliff Felidar).
            Rx(@"(?<!don't )(?<!for each opponent, choose a creature [^.\n]{0,80}\. )destroy those creatures"
                + @"|airbend all(?: [\w-]{1,15}){0,3} creatures"),
            // The tokens of both sides (Illness in the Ranks). A shrink of the power alone is Pacify.
            Rx(@"\bcreature tokens(?! you control\b)(?: you don't control)? get -[\dX]+/-[1-9X]"),
            // The card goes with the board (Gideon, the Oathsworn). "And ALL creatures it blocked" is its own
            // block (Defiant Vanguard).
            Rx(@"\b(?:destroy|exile) (?!target\b)[\w,' ]{1,40} and each (?:other )?(?:[\w-]+(?:,| and| or) ){0,3}creature\b(?! you control)"),
            // Other ways a whole board goes, in the order of the lines below:
            // - the card listed first (Sphere of Annihilation);
            // - phased out while the card stays (Out of Time), or while "permanents can't phase in" holds it
            //   (The City on the Edge of Forever);
            // - put under the libraries (Terminus);
            // - every creature hurting itself with its own power (Solar Blaze).
            Rx(@"\bexile this \w+, all creatures\b(?! you control)"
                + @"|\ball creatures\b[^.\n]{0,40}\bphase out until this \w+ leaves the battlefield"
                + @"|\ball(?: [\w-]{1,15},?){0,4}(?: and| or)? (?:creatures|permanents)\b[^.\n]{0,80}\bphase out\.[^.]{0,80}\bpermanents can't phase in\b"
                + @"|\bput all(?: [\w-]{1,15}){0,3} creatures on the (?:top|bottom) of their owners' libraries"
                + @"|\beach(?: [\w-]{1,15}){0,3} creature deals damage to itself equal to its power"),
            // A plural needs neither all nor each: "white creatures get -1/-1" (Dread of Night). The power
            // may go up as the toughness goes down (Flowstone Slide). Not targets, not a side of the combat,
            // and not creatures picked by a name or a shared type (Bile Blight, Crown of Suspicion).
            Rx(@"(?<!target |attacking |blocking )\bcreatures\b(?:(?! you control\b| with the same name\b| that share a creature type\b)[^.\n]){0,60}? get [+-][\dX]+/-[1-9X]"),
            // Radiance: the target only picks the colour (Cleansing Beam).
            Rx(@"\bdamage to target creature and each other creature that shares a color with it"),
            Rx(@"\beach(?: [\w-]{1,15}){0,3} creature\b(?:(?! you control\b)[^.\n]){0,60}? gets (?:twice )?-[\dX]+/-[1-9X]"),
            Rx(@"-1/-1 counters? on each(?: [\w-]{1,15}){0,3} creature\b(?! you control)"),
            // Damage to each creature, in any amount: X, "that much", "equal to its power" (Earthquake,
            // Waltz of Rage). Not to each creature you control (Cinder Giant).
            Rx(@"deals? (?:(?:twice )?[\dX]+(?: plus [\dX]+)? |that much )?damage (?:equal to [^.\n]{1,60}? )?to each(?: [\w/-]{1,20}){0,4} creature\b(?!s? you control)"),
            // A player "and each creature that player controls" (Mob Verdict), a sum divided among them all
            // (Dwarven Catapult), and a second amount to each (Seismic Wave).
            Rx(@"damage to [^.\n]{1,60}\band each creature (?:and planeswalker )?(?:that player|they)\b[^.\n]{0,40}controls?"
                + @"|damage divided [^.\n]{0,30}among all creatures"
                + @"|\band (?:an additional )?[\dX]+ damage to each(?: [\w/-]{1,20}){0,4} creature\b(?!s? you control)"),
            // Back to the hands (Evacuation), or with the hand named first (Engulf the Shore). Not your own
            // creatures (Denizen of the Deep), nor what is attached to one (Scarab of the Unseen).
            Rx(@"return (?:all|each)(?![\w ,-]{0,30}attached to)[\w ,-]{0,30}(?:permanent|creature)(?!s? you control\b)s?[\w ,'+/-]{0,40}to (?:their owners'|its owner's) hands?"
                + @"|return to (?:its owner's|their owners') hands? (?:each|all)(?: [\w-]+){0,2} (?:creature|permanent)s?\b"),
            // Shuffled into the libraries (Collision of Realms), the hand with them (The Great Aurora), or
            // all but the chosen ones destroyed (Duneblast).
            Rx(@"shuffles? (?:each|all) [\w ]{0,20}(?:permanents?|creatures?)[^.\n]{0,40} into (?:its owner's|their owners'|their) librar"
                + @"|\bshuffles [^.\n]{0,60}\ball permanents they own into their library"
                + @"|\bdestroy the rest\b"),
            // Two or more creatures from one side (Portal to Phyrexia), a pile of them (Make an Example, Whims
            // of the Fates, Liliana of the Veil), or two picked by each player (Call to the Void). One is an edict, which is Removal. Not
            // "permanents": the victim would give lands or tokens.
            Rx(@"(?:each opponent|target opponent|target player) sacrifices (?!(?:a|an|one|the|that(?! many)|it|this)\b)[\w ]{0,20}creatures\b"
                + @"|each opponent sacrifices the creatures in their chosen pile"
                + @"|that player sacrifices all permanents in the pile of their choice"
                + @"|separates all permanents they control into \w+ piles\.[^\n]{0,80}\bsacrifices those permanents"
                + @"|chooses a creature they control and a creature they don't control\.[^\n]{0,60}\bdestroy each creature chosen this way"),
            // The same from every player: the rest (Cataclysm), all, half or a third of them (Pox), two or
            // more, and Balance's "the same way".
            Rx(@"each player[^.\n]{0,120}\b(?:creatures?|permanents?)\b[^.\n]{0,120}sacrifices the rest"
                + @"|sacrifice creatures (?:and discard cards )?the same way"
                + @"|each player[^.\n]{0,160}\bsacrifices? (?:all|half|a third of) (?:the |other )?(?:[\w-]+ )?creatures"
                + @"|each player sacrifices (?!(?:a|an|one|the)\b)[\w ]{0,20}(?:creature|permanent)"
                + @"|each player [^.\n]{1,100}, (?:then )?sacrifices (?!(?:a|an|one|the|that)\b)[\w ]{0,20}creatures\b"
                + @"|each player chooses (?:two|three|\d+|x)\b[^.\n]{0,40}creatures they control\. (?:exile|destroy) them"),
            // Every creature on the table, each one kept only by paying for it (Killing Wave).
            Rx(@"for each creature, its controller sacrifices it unless"),
            // One edict every turn empties the board by instalments (The Abyss), and so do the same edict on
            // everybody at each of your upkeeps (Anowon, the Ruin Sage), the weakest creature at each of them
            // (Drop of Honey) and the end step after a turn with no attack (Keldon Twilight).
            Rx(@"at the beginning of each (?:player's )?upkeep, (?:that player sacrifices [\w ,-]{0,40}(?:creature|permanent)"
                + @"|destroy target[^.\n]{0,40}creature that player controls)"
                + @"|at the beginning of your upkeep, destroy the creature with the least power"
                + @"|at the beginning of your upkeep, each player sacrifices (?:a|an|one) [\w -]{0,25}creature"
                + @"|at the beginning of each player's end step, if no creatures attacked this turn, that player sacrifices (?:a|an|one) [\w -]{0,25}creature"),
            // Everything printed in one expansion (City in a Bottle).
            Rx(@"permanents? with a name originally printed in the"),
            // One permanent for each of a kind is all of that kind (Omen of Fire).
            Rx(@"sacrifices? [^.\n]{0,60}\bpermanent\b[^.\n]{0,30} for each [\w ]{0,20}permanent they control"),
        ];

        private static readonly Regex OverloadLine = Rx(@"^overload \{[^\n]*change ""target"" in its text to ""each\.""\)", RegexOptions.Multiline);

        private static readonly Regex TargetWord = Rx(@"\btarget\b");

        // The text with the overloaded spell added after it, "target" read as "each" (Cyclonic Rift).
        private static string WithTheOverloadCast(string text)
        {
            Match overload = OverloadLine.Match(text);
            if (!overload.Success)
            {
                return text;
            }

            return text + "\n" + TargetWord.Replace(text[..overload.Index], "each");
        }

        // The sentences that sweep only what did or did not fight: what didn't attack (Season of the
        // Witch), what a Wall blocked (Glyph of Doom), what blocks the enchanted creature (Coils of the
        // Medusa). Damage to EACH attacking or blocking creature is a whole side, and stays (Hail Storm).
        private static readonly Regex SweepsOnlyWhatIsInCombat = Rx(
            @"[^.\n]*\b(?:didn't attack|(?:were|was) blocked by (?:that|target)\b|blocking enchanted creature"
            + @"|blocked or was blocked)[^.\n]*");

        // One creature type is a tribal card's business (Goblin Shrine). Built without Rx because only the
        // capital tells a type from an adjective; "non-Dragon" starts lower-case and stays. The phrase
        // alone is blanked: the other half of its sentence can be a sweep (Genesis of the Daleks).
        private static readonly Regex SweepsOneCreatureType = new(
            @"\b(?:each|all) [A-Z][a-z]+ creatures?\b", RegexOptions.CultureInvariant);

        // Back at the next end step, with the return before or after the clock (Planar Guide, Sudden
        // Disappearance).
        private static readonly Regex ExilesTheBoardForATurn = Rx(
            @"\bexile (?:all|each) [\w ,'-]{0,40}(?:creatures|permanents)\b[^.\n]{0,40}\.\s*"
            + @"(?:at the beginning of the next end step, return (?:those|the exiled) cards"
            + @"|return (?:those|the exiled) cards[^.\n]{0,80}at the beginning of the next end step)[^.\n]*");

        // It takes the one or two things it lands on (Chaos Orb).
        private static readonly Regex FlippedOntoTheTable = Rx(@"from a height of at least one foot");
    }
}
