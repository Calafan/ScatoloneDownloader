using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Tokens"/>: creature bodies added to
    /// your side of the table, tokens or not.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Tokens.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A token has to be a creature and has to be yours, which is asked of the whole card because the
        // answer rarely stands next to "create". A card whose FRONT face is a creature needs three bodies
        // or a repeat; the type line as a whole would also count the Sagas that turn into a creature.
        private static bool IsTokens(Card card, string text)
        {
            string ownBodies = WithoutASelfCopyOfANoncreature(
                card, EveryPlayersOwnCreation.Replace(BlankTribalBodyTriggers(card, text), "each player"));
            bool createsABody = TokenPatterns.Any(p => p.IsMatch(text))
                && MakesACreatureBody(WhatSomebodyElseCreates.Replace(ownBodies, " "));

            return (createsABody || MakesABodyWithNoTokenNamed(card, text, ownBodies))
                && (!FrontFaceIsACreature(card) || !OnlyAFewBodiesOnce(ownBodies) || SpellFaceMakesABody(card, ownBodies));
        }

        // The bodies that never say "token". Reminder text is left out where it names the keyword again, or
        // hands a copy to an opponent (demonstrate).
        private static bool MakesABodyWithNoTokenNamed(Card card, string text, string ownBodies)
        {
            string rules = Parenthetical.Replace(text, " ");
            return Earthbend.IsMatch(text) || LandsBecomeCreatures.IsMatch(text)
                || MakesABodyByKeyword.IsMatch(text) || AnimatesANoncreature.IsMatch(text)
                || SelfAnimates.IsMatch(text) || PlaneswalkerAnimatesItself.IsMatch(text)
                || FaceDownBodiesFromALibrary.IsMatch(text)
                || AnimatesAnArtifact.IsMatch(text)
                || AmassesAnArmy.IsMatch(rules)
                || FaceDownFromYourSide.IsMatch(rules)
                || CopiesYourCreatureSpell.IsMatch(Parenthetical.Replace(ownBodies, " "))
                || (FrontFaceIsACreature(card)
                    ? StormCopiesBecomeTokens.IsMatch(text)
                    : NoncreatureCastFaceDown.IsMatch(rules))
                || Incubates.IsMatch(text);
        }

        private static readonly Regex Earthbend = Rx(@"\bearthbends?\b");

        // Lands that are or become creatures, named by type too (Living Lands), a target player's (Jolrael,
        // Empress of Beasts), or as copies (March from Velis Vel). Not sized by your commanders, which a
        // cube never has (Cactus Preserve).
        private static readonly Regex LandsBecomeCreatures = Rx(
            @"(?:lands?|forests?|islands?|mountains?|plains|swamps?) (?:you control |target player controls )?(?:are|is|become)"
            + @"[\w ]{0,20}(?:\d+|x)/(?:\d+|x)[\w ]{0,30}creatures?(?![^.\n]*\bcommanders?\b)"
            + @"|target land you control\. it becomes an? (?:\d+|x)/(?:\d+|x)"
            + @"|lands? you control[\w ]{0,20} becomes? a copy of target creature");

        // Whoever creates it is not you. The lookbehinds bring back the bodies that reach you as well:
        // "you and that player" (Master of Ceremonies), one for each permanent a MASS removal took
        // (Rampage of the Clans), and the controller of any creature or of the enchanted one (Dual
        // Nature, Druid's Call). A creature its controller sacrifices for a better body is one of yours
        // (Sarkhan the Mad). After a targeted removal the body is the victim's (Rapid Hybridization).
        private const string SomebodyElseCreatesWording =
            @"(?<!\byou and )(?:(?<!\b(?:destroy|exile) (?:all|each)\b[^\n]{0,80}\.\s+for each [\w ]{1,30} this way,\s)"
            + @"(?<!\b(?:whenever an? (?:nontoken )?creature enters|for each [\w ]{1,40} on the battlefield"
            + @"|whenever enchanted creature [\w ]{1,40}),\s)"
            + @"its controller|(?<!\btarget creature's controller sacrifices it, then )that player"
            + @"|each opponent|target opponent|an opponent"
            + @"|the exiled card's owner|they|opponents?)\s+(?:may have you |each )?creates?\b"
            + @"|(?<=(?:destroy|exile)[^\n]{0,120}\.\s)that (?:creature|permanent)'s controller creates\b"
            + @"|have an opponent create";

        private static readonly Regex WhatSomebodyElseCreates = Rx(
            @"[^.\n]*(?:" + SomebodyElseCreatesWording + @")[^.\n]*");

        // "That player" on a trigger of EVERY player is you too, so it is rewritten to "each player" before
        // the question above (Infernal Genesis).
        private static readonly Regex EveryPlayersOwnCreation = Rx(
            @"(?<=^(?:at the beginning of each player's|whenever a player)\b[^\n]*?)\b(?:that player|they)\b(?= creates?\b)",
            RegexOptions.Multiline);

        private static bool MakesACreatureBody(string text) =>
            CreatureTokenWording.IsMatch(text)
            || NamedTokenIsACreature.IsMatch(text)
            || TokenCopiesACreature(text)
            || AmassesAnArmy.IsMatch(text);

        // An Aura or an Equipment, whatever creature the line attaches the copy to (Three Dog, Galaxy News
        // DJ).
        private static readonly Regex CopiesWhatIsAttached = Rx(
            @"token that's a copy of (?:that|the|each) (?:\w+ )?(?:permanent|aura|equipment) attached\b");

        // The text without a token copy of the card itself, by its name, when the card is no creature (Jace,
        // Mirror Mage).
        private static string WithoutASelfCopyOfANoncreature(Card card, string text)
        {
            if (FrontFaceIsACreature(card))
            {
                return text;
            }

            string shortName = ShortName(card);
            if (shortName.Length < 3)
            {
                return text;
            }

            return Rx(@"tokens? that's a copy of " + Regex.Escape(shortName) + @"\b[^.\n]*").Replace(text, " ");
        }

        // Asked line by line: the type of what is copied often stands in the trigger, before the verb
        // (Esoteric Duplicator).
        private static bool TokenCopiesACreature(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                if (!AnyTokenCopy.IsMatch(line) || CopiesWhatIsAttached.IsMatch(line))
                {
                    continue;
                }

                if (line.Contains("creature", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                // With no type at all it is a copy of anything, a creature too.
                if (!NoncreatureBeingCopied.IsMatch(line))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly Regex[] TokenPatterns =
        [
            Rx(@"create[s]?\b.*\btoken"),
            // The verb at the end of the sentence (Stridehangar Automaton).
            Rx(@"tokens?[\w ,'\-/]{0,80}(?:are|is) created"),
        ];

        private static readonly Regex CreatureTokenWording = Rx(@"(?<!non)creature token");

        // A named token says its type only in the reminder, also after a quoted ability (Tarmogoyf Nest).
        // Disa the Restless makes a Tarmogoyf with no reminder at all.
        private static readonly Regex NamedTokenIsACreature = Rx(
            @"create[s]? (?:a|an|two|three|four|five|x|\d+)[\w ,'\-]{0,30} tokens?"
            + @"(?:\. \(it'?s? [\w ,'\-{}/]{0,40}\d+/\d+[\w ,'\-]{0,30}creature"
            + @"|\."" \(it's an? [\w ,'\-{}/]{0,40}creature)"
            + @"|\bcreates? an? tarmogoyf token");

        private static readonly Regex AnyTokenCopy = Rx(
            @"token that's a copy|token cop(?:y|ies)|tokens that are copies");

        // A "permanent card" asks for no creature (Tamiyo, Compleated Sage); a permanent on the battlefield
        // may be one (Doppelgang). In "exiled with this artifact" the type is the card's own (Mimic Vat).
        private static readonly Regex NoncreatureBeingCopied = Rx(
            @"(?<!\bexiled with this )\b(?:artifact|equipment|enchantment|land|vehicle|clue|treasure|food|permanent card)\b");

        // Keywords that make a body and are often printed with no reminder. Not "cloak them", creatures
        // already yours (Expose the Culprit), nor a trigger that watches a manifest dread (Paranormal
        // Analyst). Myriad is asked as a keyword, because a land is called The Myriad Pools.
        private static readonly Regex MakesABodyByKeyword = Rx(
            @"\bcloaks? (?:the|two|three|four|\w+ of them|up to|those cards)\b|(?<!whenever you )manifest dread"
            + @"|\bliving weapon\b|\bjob select\b|(?:(?m:^)|, |\b(?:has|have|gains?) )myriad\b"
            + @"|(?m:^)awaken \d+—");

        // Manifest or cloak by you. Not by an exiled creature's controller (Reality Shift), not a trigger
        // that watches one, not a name (O-Kagachi Made Manifest), and not out of a graveyard, which is
        // Reanimate (Ghastly Conscription).
        private static readonly Regex FaceDownFromYourSide = Rx(
            @"(?<!whenever you |its controller |\bthey |\bmade |graveyard[^.\n]{0,100})\b(?:manifests?|cloaks? a card)\b(?! dread)");

        // A noncreature permanent becomes a 0/0 sized by its counters (Case of the Filched Falcon), also
        // when the target may already be a creature (Tawnos's Tinkering).
        private static readonly Regex AnimatesANoncreature = Rx(
            @"counters? on (?:target noncreature [\w ]{0,20}|this (?:artifact|enchantment|land)|an? [\w ]{1,15} you control)"
            + @"\. it becomes an? 0/0\b[\w ,]{0,40}creature"
            + @"|\bcounters? on (?:up to one )?(?:other )?target [^.\n]{0,60}\.(?: untap [^.\n]{0,30}\.)? "
            + @"if it isn't a creature, it becomes an? 0/0\b[\w ,]{0,40}creature");

        // A land, artifact or enchantment that animates itself, in the order of the lines below:
        // - with its size before the word creature (the Restless lands, Chimeric Staff);
        // - or after it, as base power and toughness (Mimic);
        // - named in the sentence before (Crawling Barrens);
        // - as "this permanent" (Hidden Gibbons), or with no size printed (Beorn's Hospitality).
        // A Vehicle says "this Vehicle" and is not read: it needs crew.
        private static readonly Regex SelfAnimates = Rx(
            @"\bthis (?:land|artifact|enchantment|case) (?:becomes?|is) (?![^.\n]*\bcommanders?\b)an? [^.\n]{0,40}"
            + @"(?:\d+|x)/(?:\d+|x)[^.\n]{0,60}creature"
            + @"|\bthis (?:land|artifact|enchantment) isn't a creature, it becomes an? \d+/\d+"
            + @"|\bthis (?:land|artifact|enchantment|case) becomes an? [^.\n]{0,60}creature with base power and toughness \d+/\d+"
            + @"|\bon this (?:land|artifact)\. then you may have it become an? [^.\n]{0,40}\d+/\d+[^.\n]{0,60}creature"
            + @"|\bif this permanent is an enchantment, it becomes an? [^.\n]{0,60}\bcreature\b"
            + @"|\bthis enchantment becomes an? [^.\n]{0,60}\bcreature\b");

        // By a loyalty ability (Gideon Jura), during your turn (Gideon Blackblade), or while it has its
        // counters (Kaito, Bane of Nightmares). Not as a copy (Oko, the Trickster).
        private static readonly Regex PlaneswalkerAnimatesItself = Rx(
            @"^[+−-]?\d+: until end of turn, [\w' ]{1,40} becomes an? (?!copy\b)[^.\n]{0,60}\bcreature\b"
            + @"|\bis an? [^.\n]{0,40}\bcreature\b[^.\n]{0,40} that's still a planeswalker"
            + @"|\bloyalty counters on (?:him|her|it|them), (?:he|she|it|they)(?:'s| is|'re| are) an? [^.\n]{0,60}\bcreature\b",
            RegexOptions.Multiline);

        // An artifact, or any token that is not a creature already (Halsin, Emerald Archdruid), made one by
        // the card; and every artifact or enchantment at once (Opalescence).
        private static readonly Regex AnimatesAnArtifact = Rx(
            @"\b(?:target|enchanted) (?:non(?:creature|token) )?(?:artifacts?(?: token| or creature)?|(?:(?!creature\b)\w+ )?tokens?)"
            + @"(?: you control)? (?:becomes?|is|are) (?!a copy\b)(?:an? )?[\w ,/]{0,40}?\bcreatures?\b"
            + @"|\b(?:each|all) (?:other )?(?:non-?[\w-]+ )?(?:artifacts?|enchantments?)(?: you control)? "
            + @"(?:is|are|(?:loses all abilities and )?becomes?) (?:an? )?(?:artifact |enchantment )?creatures?\b");

        // One copy for each spell cast before it (Stormscale Scion).
        private static readonly Regex StormCopiesBecomeTokens = Rx(
            @"copy it for each spell cast before it this turn\. copies become tokens");

        // A noncreature card cast face down is a 2/2 (Gift of Doom).
        private static readonly Regex NoncreatureCastFaceDown = Rx(@"^(?:disguise|morph)\b", RegexOptions.Multiline);

        // Dash returns the creature to the hand, so its enters trigger comes back every turn (Riders of
        // Rohan). Warp casts it again only once.
        private static readonly Regex DashRepeatsTheEntry = Rx(@"^dash\b", RegexOptions.Multiline);

        // A copy of a creature spell becomes a token (Case of the Shifting Visage). Of any other spell it is
        // Redirect. The second line is for the longer condition of Volo, Guide to Monsters.
        private static readonly Regex CopiesYourCreatureSpell = Rx(
            @"(?:whenever|when) you (?:next )?cast [^.\n]{0,60}\bcreature (?:or \w+ )?spells?\b[^.\n]{0,60}, "
            + @"(?:you may )?copy (?:it|that spell)\b"
            + @"|(?:whenever|when) you (?:next )?cast a creature spell that doesn't share a creature type"
            + @"[^.\n]{0,100}, (?:you may )?copy (?:it|that spell)\b");

        private static readonly Regex CreatesBodies = Rx(
            @"\bcreates? (?<n>a|an|one|two|three|four|five|six|seven|eight|nine|ten|x|\d+|that many|twice that many|a number of)\b"
            + @"(?<rest>[^.\n]{0,160})");

        // "Create Beau, a legendary … creature token": always one.
        private static readonly Regex CreatesANamedBody = Rx(
            @"\bcreates? [^.\n]{1,40}?, a legendary [^.\n]{0,80}creature token");

        // Each mention is one body.
        private static readonly Regex OneBodyByKeyword = Rx(
            @"\bearthbends?\b|\bmanifest dread\b|\bendures? (?:\d+|x)\b|\bcloaks? (?:the|a)\b|\bincubate (?:\d+|x)\b"
            + @"|\bamass(?: \w+)? (?:\d+|x)\b"
            + @"|\bmanifests? (?:the top card|a card|one)\b"
            + @"|\b(?:up to one )?target (?:noncreature )?(?:land|artifact|forest|island|mountain|plains|swamp)"
            + @"(?: token| or creature)?(?: you control)? becomes\b");

        // As many bodies as it says (Progenitor Exarch).
        private static readonly Regex IncubatesSeveralTimes = Rx(
            @"\bincubate (?:\d+|x) (?:x|two|three|four|five|six|\d+) times\b");

        private static readonly Regex AmassesAnArmy = Rx(@"\bamass\b");

        // Out of a library or a fresh mill (Cybership). Out of exile or a graveyard it is Reanimate.
        private static readonly Regex FaceDownBodiesFromALibrary = Rx(
            @"(?:library|milled this way) onto the battlefield face down under your control\. they're 2/2");

        private static readonly Regex Incubates = Rx(@"\bincubate (?:\d+|x)\b");

        private static readonly Regex CloaksSeveral = Rx(@"\bcloaks? (?:two|three|four|\w+ of them)\b");

        // "Create X of those tokens" counts the creature tokens named before (Adipose Offspring).
        private static readonly Regex OfThoseTokens = Rx(@"^\s*of (?:those|these) tokens\b");

        // "… creature token for each artifact". Asked of the first token word only: Outlaw Stitcher makes
        // one, and puts counters "on that token for each spell".
        private static readonly Regex CountFollowsTheToken = Rx(
            @"^[^.\n]*?\btokens?(?: [\w ,'-]{0,40})? (?:for each|equal to)\b(?! opponent)");

        private static readonly Regex CountComesFirst = Rx(@"\bfor each\b(?! opponent\b)");

        // What repeats besides AbilityRepeats: every combat (Kjeldoran Home Guard), entering or attacking
        // (Inspirited Vanguard), exert, and a replacement of every death (Valentin, Dean of the Vein).
        private static readonly Regex BodyEveryCombat = Rx(
            @"\bat end of combat\b|\benters or attacks\b|\bas it attacks\b"
            + @"|\bif (?:a|an|another) [\w ,-]{0,40} would die\b");

        private static readonly Regex BodiesOnEveryAttack = Rx(@"\b(?:myriad|mobilize)\b");

        // The card pays with itself, so the ability runs once (Leering Onlooker).
        private static readonly Regex BodyCostSpendsItself = Rx(
            @"(?:sacrifice this (?:creature|permanent|artifact|card)|exile this card from your graveyard)[^:\n]{0,40}:");

        // How many creature bodies one ability makes: null for none, int.MaxValue for an X or a "for each",
        // which can always reach three. The reminder text is read, because many keywords create only
        // there; quoted text is not, being what the token does.
        private static int? BodiesMadeBy(string ability)
        {
            int? bodies = null;

            foreach (Match m in CreatesBodies.Matches(ability))
            {
                string rest = m.Groups["rest"].Value;
                bool isBody = rest.Contains("creature token", StringComparison.OrdinalIgnoreCase)
                    || AnyTokenCopy.IsMatch(rest)
                    || (OfThoseTokens.IsMatch(rest) && ability.Contains("creature token", StringComparison.OrdinalIgnoreCase));

                if (!isBody)
                {
                    continue;
                }

                int n = m.Groups["n"].Value.ToLowerInvariant() switch
                {
                    "a" or "an" or "one" => 1,
                    "two" => 2,
                    "three" => 3,
                    "four" => 4,
                    "five" => 5,
                    "six" => 6,
                    "seven" => 7,
                    "eight" => 8,
                    "nine" => 9,
                    "ten" => 10,
                    string digits when int.TryParse(digits, out int d) => d,
                    _ => int.MaxValue,
                };

                if (CountFollowsTheToken.IsMatch(rest))
                {
                    n = int.MaxValue;
                }

                // The count can come first in the sentence (Tobias, Doomed Conqueror). "For each opponent"
                // stays one: encore's two copies never reach three alone.
                int sentenceStart = Math.Max(
                    ability.LastIndexOfAny(['.', '\n', '•'], Math.Max(m.Index - 1, 0)) + 1, 0);
                if (CountComesFirst.IsMatch(ability[sentenceStart..m.Index]))
                {
                    n = int.MaxValue;
                }

                // A list in one sentence makes each of them (Somberwald Beastmaster).
                n = Math.Max(n, CreatureTokenWording.Count(rest));

                bodies = Math.Max(bodies ?? 0, n);
            }

            if (CreatesANamedBody.IsMatch(ability))
            {
                bodies = Math.Max(bodies ?? 0, 1);
            }

            // Outside the brackets, where the reminder names the keyword again (Dai Li Agents).
            int keywordBodies = OneBodyByKeyword.Count(Parenthetical.Replace(ability, " "));
            if (IncubatesSeveralTimes.IsMatch(ability))
            {
                keywordBodies = int.MaxValue;
            }

            if (keywordBodies > 0)
            {
                bodies = Math.Max(bodies ?? 0, keywordBodies);
            }

            if (CloaksSeveral.IsMatch(ability))
            {
                bodies = Math.Max(bodies ?? 0, 2);
            }

            return bodies;
        }

        // The token's own life: its "at end of combat" is no repeat of the ability (Falcon Abomination).
        private static readonly Regex DecayedReminder = Rx(
            @"\(it can't block\. when it attacks, sacrifice it at end of combat\.\)");

        private static bool BodyAbilityRepeats(string ability)
        {
            string asked = DecayedReminder.Replace(DelayedOnce.Replace(ability, " "), " ");

            return (AbilityRepeats(asked) || BodyEveryCombat.IsMatch(asked))
                && !BodyCostSpendsItself.IsMatch(asked);
        }

        // An instant or sorcery face, an Adventure or an Omen included, is cast on its own and counts as a
        // sorcery does (Animating Faerie). Its text is the last line, because the faces are joined in
        // order and not all of them print a reminder.
        private static bool SpellFaceMakesABody(Card card, string text)
        {
            if (SpellFaceTypeLine(card) is null)
            {
                return false;
            }

            string face = text[(text.LastIndexOf('\n') + 1)..];
            return BodiesMadeBy(Parenthetical.Replace(Quoted.Replace(face, " "), " ")) is not null;
        }

        // Every ability that makes bodies makes one or two of them, once. False when none is read: a
        // replacement that adds a body to every token has no count (Stridehangar Automaton).
        private static bool OnlyAFewBodiesOnce(string text)
        {
            bool makesAny = false;

            // A quote that ends its sentence leaves the full stop, or the next sentence would read as part of
            // the token's (Twisted Sewer-Witch).
            string own = Quoted.Replace(text, m => m.Value.EndsWith(".\"", StringComparison.Ordinal) ? ". " : " ");

            if (BodiesOnEveryAttack.IsMatch(own) || DashRepeatsTheEntry.IsMatch(own) || GrantsEncore.IsMatch(own))
            {
                return false;
            }

            int entering = 0;
            int dying = 0;
            foreach (string ability in Abilities(own))
            {
                if (BodiesMadeBy(ability) is not int bodies)
                {
                    continue;
                }

                makesAny = true;
                if (bodies >= 3 || BodyAbilityRepeats(ability))
                {
                    return false;
                }

                // On your side only (Amphin Mutineer).
                int yours = BodiesMadeBy(WhatSomebodyElseCreates.Replace(ability, " ")) ?? 0;
                switch (EntersOrDies.Match(ability).Groups["event"].Value.ToLowerInvariant())
                {
                    case "enters": entering += yours; break;
                    case "dies": dying += yours; break;
                    case "enters or dies": entering += yours; dying += yours; break;
                }
            }

            // Encore is a copy for each of two opponents in 2v2, so with the card itself three entries and
            // three deaths. Unearth is one more entry (Royal Warden).
            if (EncoreKeyword.IsMatch(own) && 3 * (entering + dying) >= 3)
            {
                return false;
            }

            if (UnearthKeyword.IsMatch(own) && 2 * entering >= 3)
            {
                return false;
            }

            // The bodies of one life count together (Specimen Collector).
            if (entering + dying >= 3)
            {
                return false;
            }

            return makesAny;
        }

        private const string NotACreatureType =
            @"Desert|Forest|Plains|Island|Swamp|Mountain|Gate|Cave|Shrine|Sphere|Town|Lair|Locus|Aura|Equipment"
            + @"|Vehicle|Saga|Treasure|Clue|Food|Blood|Map|Powerstone|Arcane|Lesson|Adventure";

        // A trigger on a tribe, or on two joined by "and/or" (Boss Uramon). A list ends its first name with
        // a comma (Thurid, Mare of Destiny).
        private static readonly Regex BodyOnATribe = Rx(
            @"^(?:[^—\n]{1,40}— )?whenever (?:(?<another>another|a|an|one or more(?: other)?) (?<nontoken>nontoken )?"
            + @"|(?<cast>you cast (?:a|an|another)) )"
            + @"(?!(?-i:" + NotACreatureType + @")\b)(?<tribe>(?-i:[A-Z])[a-z]+?)(?:s|es)?"
            + @"(?: and/or (?<second>(?-i:[A-Z])[a-z]+?)(?:s|es)?)?[ ,][^\n]*",
            RegexOptions.Multiline);

        // "Sacrifice another Zombie:" is a trigger on another of the tribe in a cost's clothes (Cleaver
        // Skaab). "Sacrifice a Goblin" can be paid with the card itself and stays (Pashalik Mons).
        private static readonly Regex BodyCostOnAnotherOfATribe = Rx(
            @"^[^\n:]*\bsacrifice another (?!(?-i:" + NotACreatureType + @")\b)(?-i:[A-Z])[a-z]+[^\n:]{0,30}:[^\n]*",
            RegexOptions.Multiline);

        // The text without the lines that make a body on a tribe the card cannot set off by itself. It can
        // when it is of the tribe and says "a" (General Kreat), or makes the tribe's tokens (Elvish
        // Warmaster). Never on the cast of a tribe's spell, since tokens are no spells (Rohgahh).
        private static string BlankTribalBodyTriggers(Card card, string text) =>
            BodyOnATribe.Replace(BodyCostOnAnotherOfATribe.Replace(text, " "), m =>
            {
                if (m.Groups["cast"].Success)
                {
                    return " ";
                }

                // "Elves", "Dwarves": the lazy match stops at "Elv".
                string tribe = m.Groups["tribe"].Value;
                tribe = Regex.Escape(tribe.EndsWith('v') ? tribe[..^1] + "f" : tribe);
                bool isIt = !m.Groups["another"].Value.Contains("other", StringComparison.OrdinalIgnoreCase)
                    && (Rx(@"\b" + tribe).IsMatch(card.TypeLine ?? string.Empty)
                        || (m.Groups["second"].Success && Rx(@"\b" + m.Groups["second"].Value).IsMatch(card.TypeLine ?? string.Empty)));
                bool makesIt = !m.Groups["nontoken"].Success
                    && Rx(@"\bcreate[^.\n]*\b" + tribe + @"[^.\n]*\btokens?\b").IsMatch(text);
                return isIt || makesIt ? m.Value : " ";
            });

        private static readonly Regex GrantsEncore = Rx(@"\bin your graveyard ha(?:s|ve) encore\b");

        // An ability word may come first (Royal Warden). One trigger on both events makes its bodies twice
        // (Goblin Marshal); the gap is lazy so that the first event is the one read.
        private static readonly Regex EntersOrDies = Rx(@"^(?:[^—\n]{1,40}— )?when [^,\n]{1,60}?\b(?<event>enters or dies|enters|dies)\b");
    }
}
