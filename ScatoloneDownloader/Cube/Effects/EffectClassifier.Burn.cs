using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Burn"/>: life an opponent loses or damage a player can
    /// be hit by. The rulings are in docs/ontology/Burn.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // What is no burn is blanked and the card asked again, so one that also burns on another line keeps
        // the tag.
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

        // Damage only at a creature is Removal's. "Damage to you" is never read: it is the price the card
        // charges its owner (Juzam Djinn).
        private static readonly Regex[] BurnPatterns =
        [
            // The amount is written freely (Banshee, Crackle with Power).
            Rx(@"deals? (?:half |\w+ times )?[\dX]+(?: plus \d+)? damage(?:, rounded (?:down|up),)? to " + BurnTarget + @"\b"),
            Rx(@"deals? that much damage to " + BurnTarget + @"\b"),
            Rx(@"deals? [\dX]+ damage to [\w ,]{0,45}each (?:player|opponent)"),
            // From two life: a single point is a rider (Al Bhed Salvagers), unless it comes again, below.
            Rx(LosesLifeSubject + @" ?loses? (?:[2-9]|\d\d+|x) life"),
            // Life the opponent loses (Mirror Universe, Reverse the Sands).
            Rx(@"exchange life totals|redistribute any number of players' life totals"),
            // One point that comes again: a trigger or an activation on the same line (Mirkwood Bats).
            Rx(@"(?:\bwhenever\b|\bat the beginning of\b|^[^\n:""]{1,70}:)[^\n]*?"
                + LosesLifeSubject + @" ?loses? 1 life", RegexOptions.Multiline),
            // An enters drain on a permanent that returns itself is cast again (Intimidation Campaign).
            Rx(@"\benters, [^\n]*?" + LosesLifeSubject + @" ?loses? 1 life[\s\S]*"
                + @"\breturn this \w+ to its owner's hand"),
            // Always somebody else's life: "you lose life equal to" is a price (Reanimate).
            Rx(LosesLifeSubject + @" ?loses? life equal to"),
            // "That much" is read only where the amount is life gained (Enduring Tenacity) or damage dealt
            // (Ragged Veins, Visions of Brutality, Barbed Servitor).
            Rx(@"whenever you gain life\b[^\n]*?" + LosesLifeSubject + @" ?loses? that much life"),
            Rx(@"\bwhenever enchanted creature (?:is dealt|deals) damage, its controller loses that much life"),
            Rx(@"\bwhenever this creature is dealt damage, (?:target|each) opponent loses that much life"),
            // Not "its owner", who is its own controller (Personal Incarnation).
            Rx(@"(?:each opponent|target opponent|target player|that player|\bthey|defending player|each player)"
                + @" loses? half their life"),
            // Divided among "targets" with no noun, so one can be a player. The lookahead is a card that
            // gives the life back (Fiery Justice).
            Rx(@"damage (?:equal to [\w' ,+/]{0,70}? )?divided (?:evenly,? )?(?:rounded down,? )?(?:as you choose )?"
                + @"among (?:any number of|one, two, or three|one or two|up to \w+|\w+) targets\b"
                + @"(?![^\n]{0,40}gains? [\dX]+ life)"),
            // The amount after the player: "to each opponent who controls more lands than you equal to"
            // (Spiteful Repossession).
            Rx(@"deals? damage to [\w ,'-]{0,40}" + BurnTarget + @"(?: who\b[\w ,'-]{0,50}|[\w ,'-]{0,20}) equal to"),
            // The amount before the player (Cat-Gator, Magmasaur). A player who is only the controller of the
            // creature hit is no target (Lothlórien Blade).
            Rx(@"deals? damage equal to [\w' ,+/]{0,70}to [\w ,'-]{0,40}" + BurnTarget + @"\b(?! controls?\b)"),
            // Life somebody else pays to stop the card (Sirocco), one point too when it is for each of
            // something (Cleansing). Not the price of a counter: ward, and Parnesse's shield.
            Rx(@"(?<!counter (?:it|that spell(?: or ability)?) )unless (?:that player|they|any player|its controller) pays? (?:[2-9]|\d\d+|x) life"
                + @"|for each[^\n.]{0,70}unless (?:that player|they|any player|its controller) pays? [\dX]+ life"
                // The same choice as "may pay… if they don't" (Umbilicus). "If they do… otherwise" is a price
                // for something else (Zur's Weirding).
                + @"|\b(?:that player|they|each opponent|target (?:opponent|player)|any player|its controller|each player) may pay (?:[2-9]|\d\d+|x) life\. "
                + @"if (?:they|that player) (?:don't|doesn't)\b"
                // Paid to counter the card itself (Dash Hopes, Temporal Extortion).
                + @"|\bany player may pay (?:(?:[2-9]|\d\d+|x) life|half their life, rounded up)\. if a player does, counter\b"
                // The second choice of a punisher (Indulgent Tormentor).
                + @"|\bunless (?:that player|they|target opponent|an opponent|any player) [^.\n]{0,60}\bor pays? (?:[2-9]|\d\d+|x) life"),
            // Handed in quotes to the creature or permanent an Aura is on, whose controller is the "you"
            // (Morgul-Knife Wound), or to other creatures (Olinda the Oblivious).
            Rx(@"enchanted (?:creature|permanent|artifact|land)\b[^""\n]{0,40}\bhas ""[^""\n]*"
                + @"\b(?:unless you pay (?:[2-9]|\d\d+|x) life)"),
            Rx(@"\b(?:has|have) ""at the beginning of your upkeep, you lose [\dX]+ life\b"),
            // An emblem or a token given to the opponent, that burns them (Chandra, Awakened Inferno; Relic
            // Robber).
            Rx(@"(?:each|target) (?:opponent|player) gets an emblem with ""[^""]*"
                + @"\b(?:deals? [\dX]+ damage to you|you lose [\dX]+ life)"),
            Rx(@"\b(?:that player|target (?:opponent|player)|each opponent) creates? [^""\n]{0,100}tokens? with "
                + @"(?:""[^""\n]*"" and )?""[^""\n]*\bat the beginning of your upkeep, this token deals? [\dX]+ damage to you"),
            // Life or a sacrifice (Archfiend of Spite).
            Rx(@"\bloses? (?:that much|[\dX]+) life unless (?:they|that player) sacrifices?\b"),
            // The life at the end of what the opponent does, one thing (Baron Vladimir Harkonnen) or a list
            // (Dusk Mangler).
            Rx(@"\b(?:each|target|an) (?:opponent|player)s? (?:sacrifices?|discards?|mills?)\b[^.\n]{0,90},? and loses? (?:[2-9]|\d\d+|x) life"),
            // Players among the targets, and the damage in a later sentence (Soulfire Eruption).
            Rx(@"\btarget [\w ,]{0,40}\band/or players\b[^\n]{0,200}\bdeals? damage\b"),
            // A body that attacks once and is gone is damage. Here a hasty token (Urabrask's Forge), a copy
            // (Kiki-Jiki) or a populated one (Determined Iteration).
            Rx(@"\b(?:create\b[^\n]{0,200}?\btokens?|populate)\b[^\n]{0,200}?\bhaste\b[^\n]{0,160}?"
                + @"\b(?:(?:sacrifice|exile) (?:it|them|that token|those tokens|the token|the tokens)"
                + @"|return (?:it|them|that token|those tokens) to (?:its|their) owner'?s hand)"
                + @" at the beginning of the next end step"),
            // The same body out of the library (Zirilan of the Claw).
            Rx(@"(?:\blibrar(?:y|ies)\b|\bmilled\b)[^\n]{0,250}?\bonto the battlefield\b[^\n]{0,250}?\bhaste\b"
                + @"[^\n]{0,250}?\bnext end step\b"),
            // Out of a graveyard, a hand or the command zone (Corpse Dance, Sneak Attack, Hellkite Courser).
            // A creature card only (Arms Race puts an artifact), and with no capital before it, which would
            // be a tribe (Incandescent Soulstoke).
            Rx(@"\b(?:return|put) [^.\n]{0,60}\b(?<!(?-i:\b[A-Z][a-z]+) )(?:creature cards?|commanders?)\b[^.\n]{0,80}\b(?:graveyards?|hand|command zone)\b"
                + @"[^.\n]{0,40}\b(?:onto|to) the battlefield\b"
                + @"[^.\n]{0,60}\.[^\n]{0,200}?\bhaste\b[^\n]{0,200}?"
                + @"(?:\b(?:sacrifice|exile|return) (?:it|them|that creature|the creature|that card)\b[^\n]{0,60}\bnext end step\b"
                + @"|\b(?:next|your) end step, (?:sacrifice|exile) (?:it|them|that creature|this permanent)\b)"),
            // The cards chosen first and "the other" returned later (Wake to Slaughter).
            Rx(@"\btarget creature cards? in your graveyard\.[^\n]{0,120}\breturn the other to the battlefield\b[^\n]{0,40}\bhaste\b[^\n]{0,20}\bexile it at the beginning of the next end step"),
            // Put in attacking and returned (Ilharg, the Raze-Boar).
            Rx(@"\b(?<!(?-i:\b[A-Z][a-z]+) )creature card from (?:[\w' ]{0,30}\bhand|it)\b[^.\n]{0,80}\bonto the battlefield\b"
                + @"[^.\n]{0,80}\btapped and attacking\b[^.\n]{0,80}\.\s?return (?:it|that creature|the creature) to [\w' ]{0,20}\bhand"
                + @" at the beginning of the next end step"),
            // The haste is granted on another line (Purphoros, Bronze-Blooded).
            Rx(@"\bcreatures you control have haste\b[\s\S]*\bput [^.\n]{0,60}\bcreature cards?\b[^.\n]{0,80}\bhand\b"
                + @"[^.\n]{0,40}\bonto the battlefield\b[^.\n]{0,60}\.\s?sacrifice it at the beginning of the next end step"),
            // The copy of a creature spell (Choreographed Sparks).
            Rx(@"\bcopy target creature spell\b[^\n]{0,60}\bhaste\b[^\n]{0,80}\bsacrifice this token\b"),
            // The copy whose sacrifice is in the quotes it is given (Electroduplicate, Mirage Phalanx).
            Rx(@"\btoken that's a copy of [^\n""]{0,100}?\bhaste and ""at the beginning of (?:the|your) end step, "
                + @"(?:sacrifice|exile) (?:this|that) token\.""|\btoken that's a copy of [^\n]{0,100}?\bhaste\b[^\n""]{0,40}"
                + @"\. exile it at end of combat\."""),
            // Down to a count, a digit or the lowest total (Biorhythm, Worldfire, Repay in Kind). The highest
            // only gains life (Arbiter of Knollridge).
            Rx(@"\beach player's life total becomes (?:the number of\b|the lowest\b|\d\b)"),
            // One player's, down to ten at most or to half (Vraska, Relic Seeker, Magister Sphinx, Torgaar).
            Rx(@"\b(?:target player|target opponent|that player)'s life total becomes (?:(?:\d|10)\b(?! times)|half\b)"),
            // A card that hurts whoever controls it, and goes to an opponent (Witch Hunt, Jinxed Idol).
            Rx(@"^(?=[\s\S]*\b(?:target opponent(?: chosen at random)?|an opponent(?: of your choice)?) gains? control of (?:this|it)\b)"
                + @"[\s\S]*\b(?:this \w+ deals (?:[\dX]+ )?damage to you\b|sacrifice this \w+ and you lose [\dX]+ life)"),
            // Damage meant for you, sent back (Eye for an Eye).
            Rx(@"\bdeals? that much damage to that source's controller\b"),
            // Damage aimed at anybody and moved to another (Captain's Maneuver). Moving what was aimed at you
            // or at the card is a shield (Glarecaster).
            Rx(@"damage that would be dealt to target creature, planeswalker, or player this turn is dealt to another target creature, planeswalker, or player instead"),
            // A bid of life to stop the card (Mages' Contest), not one for a creature (Illicit Auction).
            Rx(@"\bbid life\b[^\n]{0,400}?\bcounter that spell\b"),
            // Chosen before the amount is known (Erratic Explosion). "To that permanent or player" alone is
            // also a damage doubler's (Furnace of Rath).
            Rx(@"\bchoose any target\b[^\n]{0,300}?\bdeals? damage\b[^.\n]{0,100}?\bto that permanent or player\b"),
            // The quoted sacrifice again, on a token that is no copy (Sparkspitter).
            Rx(@"\bcreate [^\n""]{0,150}\btoken\b[^\n"".]{0,100}\.\s?it has [^\n""]{0,60}\bhaste\b[^\n""]{0,30}"
                + @"""at the beginning of (?:the|your) end step, (?:sacrifice|exile) this token\."""),
            // The keyword handed to other cards (Sedris, Henzie). "If it has unearth" gives nothing
            // (Meticulous Excavation).
            Rx(@"\b(?:cards?|spells?)\b[^.\n]{0,60}?\b(?:has|have|gains?) (?:unearth|blitz|encore|dash)\b"),
            // One point for each of something is more than one (Polluted Cistern).
            Rx(LosesLifeSubject + @" ?loses? [\dX]+ life for each"),
        ];

        // Every way to name a player the damage can land on. "Any target" may be one.
        private const string BurnTarget =
            @"(?:any (?:other )?target|target player|target opponent|each player|each opponent"
            + @"|each other (?:player|opponent)|that player|defending player|the player|them"
            + @"|each of (?:(?:up to )?(?:[\dX]+|\w+)|one or two) targets|the controller of|its controller"
            + @"|(?:another )?target battle or opponent"
            + @"|target creature or player"
            + @"|each of your opponents"
            + @"|target creature token, player"
            + @"|each of up to \w+ target [\w ]{1,20}, up to \w+ target player"
            + @"|the chosen player"
            + @"|up to one target (?:player|opponent)|an opponent chosen at random"
            + @"|the second player)";

        // The players a life loss can name, with room for what stands before the verb ("sacrifices a creature
        // of their choice and loses", Summon: Anima). Only a clause opened by "who" or "dealt" may run longer
        // (Gollum, Obsessed Stalker).
        private const string LosesLifeSubject =
            @"(?:each opponent|target opponent|target player|that player|that opponent|each player"
            + @"|its controller|its owner|they|defending player|the chosen player|that spell's controller"
            + @"|that creature's controller)"
            + @"(?: (?:who|dealt)\b[\w ,'-]{0,90}|[\w ,'-]{0,45})\b";

        // The old punishers name the player as "that permanent's controller" (Ankh of Mishra), in the passive
        // too (Reverberation). "Enchanted X's controller" counts only as the one the damage is dealt to.
        private static readonly Regex DamageToTheirController = Rx(
            @"(?:deals?|is dealt) (?:[\dX]+|that much|half [\dX]+)? ?damage[\w ,'-]{0,40}to "
            + @"(?:(?:that|the) (?:creature|land|artifact|permanent|spell)|enchanted (?:creature|land|artifact|permanent))'s controller"
            + @"|damage[\w ,'-]{0,80}is dealt to that (?:creature|land|artifact|permanent|spell|source)'s controller");

        // A shield on the card itself, against whoever aims at it (Tephraderm).
        private static readonly Regex ShieldAgainstTargetingTheCard = Rx(
            @"\bwhenever an? (?:spell|creature|source|permanent)\b[^.\n]{0,40}?\bdeals? (?:combat )?damage to "
            + @"this (?:creature|permanent|artifact|enchantment|land), this (?:creature|permanent|artifact|enchantment|land) "
            + @"deals that much damage to that (?:spell|creature|source|permanent)'s controller\.?");

        // A charge on whoever lost the permanent, read across sentences: it is a rider on the kill, lands
        // included (Detonate, Icequake). The second "deals" is often left out (Judgment Bolt).
        private static readonly Regex ChargesForAKillItJustMade = Rx(
            @"(?:destroy|exile|deals? [\dX]+ damage to target creature"
            + @"|damage equal to [\w' ]{0,25}to itself)"
            + @"[\s\S]{0,160}(?:deals? )?(?:[\dX]+|that much|half [\dX]+)? ?(?<!\bexcess )damage"
            + @"[\w ,'-]{0,40}to (?:that|the) (?:creature|land|artifact|permanent|spell)'s controller");

        // The excess of a kill (Pigment Storm).
        private static readonly Regex ExcessDamageToTheController = Rx(
            @"(?:if [^.\n]{0,60}, )?excess damage is dealt to (?:that|the) (?:creature|permanent|planeswalker)'s controller instead\.?");

        // The charge on a separate target (Bedeck // Bedazzle) or in life (Bitter Downfall). A target that is
        // a card is no kill (Klothys, God of Destiny). On the next line only behind an ability word (Foolish
        // Fate): any other line is another ability or mode (Consuming Sinkhole).
        private static readonly Regex ChargeBesideAKill = Rx(
            @"(?<kill>\b(?:destroy|exile) target (?![^.\n]*\bcards?\b)[^.\n]*\.(?:[^\n]{0,60}?|\n[\w' ]{1,20} — ))"
            + @"(?<charge>[^.\n]*\b(?:deals? [\dX]+ damage to (?:target (?:player|opponent)|that player|each opponent)"
            + @"|(?:its controller|that player|that creature's controller) loses? [\dX]+ life)\b[^.\n]*\.?)");

        private static string WithoutTheChargeBesideAKill(string text) =>
            ChargeBesideAKill.Replace(text, match => match.Groups["kill"].Value + " ");

        // The charge on what fights the card itself (Gloom Sower). On anybody's combat or death it is Burn
        // (Dingus Staff).
        private static readonly Regex OwnCombatPunisher = Rx(
            @"\bwhenever (?:this creature|a creature blocking this creature)\b[^.\n]{0,40}?"
            + @"\b(?:blocks|becomes blocked|deals (?:combat )?damage to a creature|dies)\b[^.\n]{0,100}?"
            + @"\b(?:that creature's controller loses|damage to that creature's controller)\b[^.\n]*\.?");

        // What a token does is the token's, damage or life. "This token" is the key: an ability given to a
        // creature says "this creature" (Black Mage's Rod), and an emblem is no body (Koth, Fire of
        // Resistance). A token the opponent is given burns them (Relic Robber), hence the lookbehind.
        private static readonly Regex DamageFromSomethingItMade = Rx(
            @"(?<!\bthat player creates? [^""\n]{0,100}tokens? with (?:""[^""\n]*"" and )?)"
            + @"""[^""]{0,160}\bthis token[^""]{0,60}deals? [\dX]+ damage"
            + @"|\btokens? with (?:[\w ,]{0,40} and )?""[^""]{0,200}\bloses? [\dX]+ life[^""]*""");

        // Another member of the tribe has to turn it on (Obyra, Dreaming Duelist). The tribe is the
        // capitalised word, but a basic land type is none (Valakut).
        private static readonly Regex BurnOnATribe = Rx(
            @"^whenever (?<another>another|a|an|one or more(?: other)?) "
            + @"(?!creatures?\b|nontoken\b|tokens?\b|(?:plains|island|swamp|mountain|forest)s?\b)(?<tribe>(?-i:[A-Z])[a-z]+?)s? "
            + @"(?:creatures? )?you control (?:enters?|attacks?|dies|die|is put into a graveyard from the battlefield)"
            + @"[^\n]*\b(?:loses? [\dX]+ life|deals? [\dX]+ damage)[^\n]*",
            RegexOptions.Multiline);

        // The same on a card of the tribe revealed (Invasion of the Giants) or cast (Gev, Scaled Scorch).
        // Case-sensitive, for the capital.
        private static readonly Regex BurnOnATribeCard = new(
            @"\breveal an? " + ACreatureType + @" card from your hand\. (?i:when|if) you do, [^.\n]*\.?"
            + @"|^Whenever you cast an? " + ACreatureType + @" (?:creature )?spell\b[^\n]*?"
            + @"\b(?i:loses? [\dX]+ life|deals? [\dX]+ damage)[^\n]*",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // The life is the price of the cards, whoever draws (Sign in Blood). An X aimed at a player can be
        // large, and burns (Damnable Pact): the draw is not read for X.
        private static readonly Regex DrawsForTheLife = Rx(
            @"draws? (?:a|an|one|two|three|four|five|six|seven|\d+) cards? and loses? [\dX]+ life");

        // A card that makes the tribe turns itself on (Boggart Mischief), and so does one that is of it and
        // says "a", not "another" (Leeching Sliver).
        private static bool BurnsOnATribeItDoesNotMake(Card card, string text) =>
            BurnOnATribe.Matches(text).Any(m =>
            {
                string tribe = Regex.Escape(m.Groups["tribe"].Value);
                bool makesIt = Rx(@"\bcreate[^.\n]*\b" + tribe + @"s?\b[^.\n]*\btokens?\b").IsMatch(text);
                bool isIt = !m.Groups["another"].Value.Contains("other", StringComparison.OrdinalIgnoreCase)
                    && Rx(@"\b" + tribe + @"\b").IsMatch(card.TypeLine ?? string.Empty);
                return !makesIt && !isIt;
            });

        // Sacrificed (Ball Lightning) or back in hand (Viashino Sandstalker). Asked without the quotes, where
        // the drawback is another creature's (Strago and Relm).
        private static readonly Regex GoneAtEndOfTheTurn = Rx(
            @"at the beginning of (?:the (?:next )?|your )end step, (?:sacrifice this creature"
            + @"|return this creature to (?:its|their) owner'?s hand)");

        private static readonly Regex Hasty = Rx(@"\bhaste\b");

        // By keyword, because some cards print no reminder (Ziatora's Envoy).
        private static readonly HashSet<string> HastyAndGoneKeywords =
            new(["Unearth", "Encore", "Blitz", "Dash"], StringComparer.OrdinalIgnoreCase);
    }
}
