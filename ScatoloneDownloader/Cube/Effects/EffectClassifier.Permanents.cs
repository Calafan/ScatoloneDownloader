using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Patterns for Tokens and Sacrifice. Part of
    /// <see cref="EffectClassifier"/>; the pipeline that uses them is in
    /// EffectClassifier.cs and the rule table in EffectClassifier.Rules.cs.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The token has to be a CREATURE, and it has to be yours. A Treasure, a
        // Clue, a Food or a Lander is a resource the card hands you on the way
        // past — the tag is for the cards that put bodies on the board, which is
        // what a deck builds around. "Or a copy" covers the token that never
        // says "creature token" because it is a copy of one.
        private static readonly Regex[] TokenPatterns =
        [
            Rx(@"create[s]?\b.*\btoken"),
            // Removed 2026-11-24: the one store card that "put[s] … token …
            // onto the battlefield" says is read by the rule above (measured: no
            // proposal moves).
            // The same sentence with the verb at the END, which the rule
            // above cannot read: Stridehangar Automaton says "those tokens plus
            // an additional 1/1 Thopter … ARE CREATED instead".
            Rx(@"tokens?[\w ,'\-/]{0,80}(?:are|is) created"),
        ];

        // A token names a CREATURE in one of three ways, and only the first was
        // being read. The second is a token with a proper name whose creature
        // type lives in the reminder text — "Create a Spellgorger Weird token.
        // (It's a {2}{R} 2/2 Weird creature with …)" never says "creature
        // token" anywhere. The third is a COPY.
        // (?<!non): "an opponent sacrifices a NONCREATURE token" makes nothing
        // (Bloodroot Apothecary, The Third Doctor), read 2026-10-13.
        private static readonly Regex CreatureTokenWording = Rx(@"(?<!non)creature token");

        // Also inside a QUOTED grant, with the power left to the reminder's
        // own quote: Tarmogoyf Nest's land has "{1}{G}, {T}: Create a
        // Tarmogoyf token." (It's a {1}{G} Lhurgoyf creature with …), tagged,
        // read 2026-10-15. And the same Tarmogoyf printed with no reminder at
        // all: Disa the Restless "create[s] a Tarmogoyf token" on every combat
        // hit, tagged by hand, the one named token in the store that says no
        // type anywhere, read 2026-10-27.
        private static readonly Regex NamedTokenIsACreature = Rx(
            @"create[s]? (?:a|an|two|three|four|five|x|\d+)[\w ,'\-]{0,30} tokens?"
            + @"(?:\. \(it'?s? [\w ,'\-{}/]{0,40}\d+/\d+[\w ,'\-]{0,30}creature"
            + @"|\."" \(it's an? [\w ,'\-{}/]{0,40}creature)"
            + @"|\bcreates? an? tarmogoyf token");

        private static readonly Regex AnyTokenCopy = Rx(
            @"token that's a copy|token cop(?:y|ies)|tokens that are copies");

        // A PERMANENT CARD copied without asking for a creature is no body
        // either, ruled 2026-10-24 ("No Tokens se non chiede creature"):
        // Tamiyo, Compleated Sage copies a "nonland permanent card" from your
        // graveyard, untagged by hand; Nahiri's "creature or Equipment card"
        // names a creature and keeps the tag. Not a permanent on the
        // battlefield: "permanent" alone took the tag from Doppelgang,
        // Extravagant Replication and Moonlit Meditation, all tagged.
        private static readonly Regex NoncreatureBeingCopied = Rx(
            @"\b(?:artifact|equipment|enchantment|land|vehicle|clue|treasure|food|permanent card)\b");

        // Four keywords that put a BODY on the board and never say "token" in a
        // shape the rules above can read. Ruled 2026-09-19. Cloak and manifest
        // dread turn a card face down as a 2/2; living weapon and job select
        // hand the Equipment a Germ or a Hero to carry it. 29 reviewed cards
        // carry one of these and 24 were already tagged by hand. Plain MANIFEST
        // was left out then, being one card and untagged, and is read since
        // 2026-10-15 (FaceDownFromYourSide). Not "cloak THEM" (Expose the
        // Culprit re-cloaks creatures already yours), nor a trigger that only
        // WATCHES a manifest dread (Paranormal Analyst), 2026-10-15. "Cloak
        // THOSE CARDS" is a pile with library cards in it: Become Anonymous
        // exiles your creature and the top two cards of your library and
        // cloaks all three, tagged by hand like the other 7 reviewed cards
        // that cloak a card, read 2026-10-27.
        // MYRIAD printed bare, with no reminder to say "create": a temporary
        // body is a body, ruled 2026-11-10 ("Contano tutti"), and myriad's
        // copies come on every attack (BodiesOnEveryAttack). 22 of the 25
        // reviewed myriad cards are tagged; Battle Angels of Tyr and The
        // Master, Multiplied, untagged and printing no other body, are handed
        // back, and Ironwill Forger stays out as a Lieutenant. Asked as the
        // keyword, not the word: The Everflowing Well's land face is The
        // Myriad Pools.
        private static readonly Regex MakesABodyByKeyword = Rx(
            @"\bcloaks? (?:the|two|three|four|\w+ of them|up to|those cards)\b|(?<!whenever you )manifest dread"
            + @"|\bliving weapon\b|\bjob select\b|(?:(?m:^)|, |\b(?:has|have|gains?) )myriad\b"
            // AWAKEN animates a land for good, ruled 2026-12-24 (Ruinous Path).
            + @"|(?m:^)awaken \d+—");

        // MANIFEST is a body like cloak, ruled 2026-10-15 ("Tokens come
        // cloak"): Orochi Soul-Reaver and Kozilek, the Broken Reality tagged by
        // hand, Guardian of the Forgotten reached. Asked with reminder text
        // blanked, which says "To manifest a card" on every one of them, and
        // with the cloak Vannifar does from hand ("Cloak a card from your
        // hand", tagged). Not the body an exiled creature's controller gets
        // (Reality Shift), nor a trigger watching one, nor a card's NAME
        // (O-Kagachi Made Manifest), nor cards out of a GRAVEYARD, which are
        // reanimated as FaceDownBodiesFromALibrary says (Ghastly Conscription).
        private static readonly Regex FaceDownFromYourSide = Rx(
            @"(?<!whenever you |its controller |\bthey |\bmade |graveyard[^.\n]{0,100})\b(?:manifests?|cloaks? a card)\b(?! dread)");

        // A NONCREATURE permanent turned into a 0/0 creature and sized with
        // counters is a body made, the same shape as earthbend: Case of the
        // Filched Falcon "put four +1/+1 counters on target noncreature
        // artifact. It becomes a 0/0 Bird creature". Ruled Tokens 2026-09-25.
        // The same with the counters put on the card ITSELF (Haunted Screen's
        // "seven +1/+1 counters on this artifact. It becomes a 0/0 Spirit") or
        // on a permanent of yours named by type (Cosmium Confluence's Cave),
        // both tagged, read 2026-10-15.
        private static readonly Regex AnimatesANoncreature = Rx(
            @"counters? on (?:target noncreature [\w ]{0,20}|this (?:artifact|enchantment|land)|an? [\w ]{1,15} you control)"
            + @"\. it becomes an? 0/0\b[\w ,]{0,40}creature"
            // …and the counters put on a target permanent that may not be a creature
            // yet: "Put two +1/+1 counters on target artifact, creature, or land you
            // control. Untap that permanent. If it isn't a creature, it becomes a 0/0
            // creature in addition to its other types" (Tawnos's Tinkering, Tokens +
            // Buff by hand, reviewed 11-03; ruled 2026-09-25 above). Reached with it:
            // Donatello, Mutant Mechanic, Pizza Face, Gastromancer and Does Machines,
            // unreviewed, which keep Buff and gain the body. Buff stays
            // (CountersMakeTheBody is not touched).
            + @"|\bcounters? on (?:up to one )?(?:other )?target [^.\n]{0,60}\.(?: untap [^.\n]{0,30}\.)? "
            + @"if it isn't a creature, it becomes an? 0/0\b[\w ,]{0,40}creature");

        // A LAND or an ARTIFACT that animates ITSELF is a body made too,
        // ruled 2026-10-13: the Restless lands, Cavernous Maw, Stalking Stones
        // (13 of 14 reviewed lands), Levitating Statue and Eye of Malcator;
        // Mishra's Factory, Jade Statue, Xanthic Statue and Chimeric Sphere,
        // untagged before the ruling, were realigned. An ENCHANTMENT joined on
        // 2026-10-15 ("Tokens, come terre e artefatti"): Reverberating Summons,
        // Emergent Haunting and Case of the Gorgon's Kiss tagged by hand, Ride
        // the Shoopuf reached. A VEHICLE is not here: it says "this Vehicle",
        // and the 13 reviewed ones that animate themselves other than by crew
        // are untagged, against 3 (Kylox's Voltstrider, War Balloon, Phoenix
        // Fleet Airship, handed back).
        // Read 2026-11-05 under the same ruling, three wordings the rule did not
        // read, each an artifact that animates ITSELF: "you may have this artifact
        // BECOME an X/X Insect artifact creature" (Ebony Fly, Tokens by hand); an X/X
        // body whose size is the X (Chimeric Staff, unreviewed); and the base
        // power and toughness AFTER the word creature, "becomes a Shapeshifter
        // artifact creature with base power and toughness 3/3" (Mimic, Tokens by
        // hand; Dire Mimic, reviewed 11-03 without the tag, has the identical
        // wording at 5/5 and is handed back with it). NOT an X that is the number of
        // your COMMANDERS, which a cube never has (Cactus Preserve, reviewed
        // untagged, as LandsBecomeCreatures reads it).
        private static readonly Regex SelfAnimates = Rx(
            @"\bthis (?:land|artifact|enchantment|case) (?:becomes?|is) (?![^.\n]*\bcommanders?\b)an? [^.\n]{0,40}"
            + @"(?:\d+|x)/(?:\d+|x)[^.\n]{0,60}creature"
            + @"|\bthis (?:land|artifact|enchantment) isn't a creature, it becomes an? \d+/\d+"
            + @"|\bthis (?:land|artifact|enchantment|case) becomes an? [^.\n]{0,60}creature with base power and toughness \d+/\d+"
            // The land that names itself in the sentence BEFORE, ruled 2026-11-24
            // ("terra animata", Crawling Barrens, Tokens by hand): "Put two +1/+1
            // counters on this land. Then you may have IT become a 0/0 Elemental
            // creature until end of turn". Counted broad, "on this land/artifact.
            // Then you may have it become": 1 reviewed, tagged, no unreviewed.
            + @"|\bon this (?:land|artifact)\. then you may have it become an? [^.\n]{0,40}\d+/\d+[^.\n]{0,60}creature"
            // The enchantment that calls itself "this PERMANENT", read 2026-12-06
            // under the 2026-10-15 enchantment ruling: "if this permanent is an
            // enchantment, it becomes a 5/5 Treefolk creature" (the Hidden, Opal
            // and Veiled cycles and Veil of Birds, 17 of 17 reviewed tagged by
            // hand; Hidden Gibbons, Lurking Jackals, Lurking Skirge and Opal
            // Champion reached). Veiled Sentry's body has no printed size. The
            // broad "this permanent becomes/is a … creature" is NOT here: it adds
            // Flywheel Racer and Triton Wavebreaker, reviewed untagged.
            + @"|\bif this permanent is an enchantment, it becomes an? [^.\n]{0,60}\bcreature\b"
            // The enchantment that animates itself with NO printed size, its power and
            // toughness set by a characteristic ("This enchantment becomes a Bear
            // creature in addition to its other types and gains 'This creature's power
            // and toughness are each equal to the number of lands you control'"):
            // Beorn's Hospitality, Tokens and Buff by hand on 12-09, read 2026-12-12
            // under the 2026-10-15 enchantment ruling. Counted broad, "this
            // enchantment becomes a … creature" of any size: 5 of 5 reviewed tagged
            // (Beorn's Hospitality, Cacophony Unleashed, Lurking Evil, Reverberating
            // Summons, Ride the Shoopuf), 0 untagged; Myth Realized, unreviewed, is
            // reached.
            + @"|\bthis enchantment becomes an? [^.\n]{0,60}\bcreature\b");

        // A PLANESWALKER that becomes a creature is the same body as the land that animates itself:
        // by a loyalty ability (Gideon Jura), during your turn (Gideon Blackblade), or while it has
        // its loyalty counters (Kaito, Bane of Nightmares; Grand Master of Flowers). Not a COPY of a
        // creature you already have (Oko, the Trickster).
        private static readonly Regex PlaneswalkerAnimatesItself = Rx(
            @"^[+−-]?\d+: until end of turn, [\w' ]{1,40} becomes an? (?!copy\b)[^.\n]{0,60}\bcreature\b"
            + @"|\bis an? [^.\n]{0,40}\bcreature\b[^.\n]{0,40} that's still a planeswalker"
            + @"|\bloyalty counters on (?:him|her|it|them), (?:he|she|it|they)(?:'s| is|'re| are) an? [^.\n]{0,60}\bcreature\b",
            RegexOptions.Multiline);

        // An ARTIFACT animated by the card is a body like the land, ruled
        // 2026-10-15 ("Tokens, come le terre"): the hand tags were split 6 to
        // 7 on identical wordings — Majestic Metamorphosis tagged, Relic's
        // Roar not; Katsumasa tagged, Tough Cookie not. Target or enchanted,
        // until end of turn or for good. A creature that does it once as it
        // enters is still taken back by the few-bodies rule (Unctus's
        // Retrofitter), which counts it in OneBodyByKeyword.
        // Any TOKEN of yours made a creature is the same body, ruled 2026-10-27
        // on Halsin, Emerald Archdruid's 4/4 Bear ("Tokens, niente Buff"): a
        // Treasure or a Clue is an artifact by another name. Not a creature
        // token, which is a body already. "Target NONTOKEN artifact" is the
        // same artifact, read 2026-11-10 (The Blackstaff of Waterdeep, tagged).
        private static readonly Regex AnimatesAnArtifact = Rx(
            @"\b(?:target|enchanted) (?:non(?:creature|token) )?(?:artifacts?(?: token| or creature)?|(?:(?!creature\b)\w+ )?tokens?)"
            + @"(?: you control)? (?:becomes?|is|are) (?!a copy\b)(?:an? )?[\w ,/]{0,40}?\bcreatures?\b"
            // EVERY enchantment or artifact made a creature, ruled 2026-12-08 ("anche
            // artefatti"), after Opalescence's "Each other non-Aura enchantment is a
            // creature" was tagged by hand on 2026-12-06 ("come gli artefatti"). The
            // global form, counted broad: Opalescence tagged and Titania's Song
            // untagged (reviewed 09-04, before the 10-15 artifact ruling, handed back
            // with the tag); March of the Machines and Starfield of Nyx reached.
            + @"|\b(?:each|all) (?:other )?(?:non-?[\w-]+ )?(?:artifacts?|enchantments?)(?: you control)? "
            + @"(?:is|are|(?:loses all abilities and )?becomes?) (?:an? )?(?:artifact |enchantment )?creatures?\b");

        // STORM on a creature card puts its copies on the board as tokens,
        // one for each spell cast before it (Stormscale Scion, tagged,
        // 2026-10-15). Not on an Aura (Tempest Technique, Amphibian Downpour,
        // untagged), and not a creature copying itself once (Sage of the
        // Skies), which the reminder words differently.
        private static readonly Regex StormCopiesBecomeTokens = Rx(
            @"copy it for each spell cast before it this turn\. copies become tokens");

        // A LAND cast face down is a 2/2 creature the land makes of itself,
        // the 2026-10-13 ruling on self-animating lands (Branch of Vitu-Ghazi,
        // tagged, 2026-10-15). Any NONCREATURE card too, ruled 2026-10-24
        // ("Tokens, come le terre"): Gift of Doom tagged, Concealed Weapon and
        // True Identity realigned.
        private static readonly Regex NoncreatureCastFaceDown = Rx(@"^(?:disguise|morph)\b", RegexOptions.Multiline);

        // DASH returns the creature to hand every turn it is cast that way, so
        // its enters trigger repeats, ruled 2026-10-13 on Riders of Rohan
        // (Tokens). The one dash card that makes bodies; warp casts it again
        // only once (Knight Luminary, untagged) and is not here.
        private static readonly Regex DashRepeatsTheEntry = Rx(@"^dash\b", RegexOptions.Multiline);

        // A copy of a CREATURE spell becomes a token, and that is how the human
        // tags it, ruled 2026-09-28: "copia una magia creature è Token" (Case of
        // the Shifting Visage, Jackal, The Clone Saga). Never says "create", so
        // the token wording above cannot see it. Copying any OTHER spell of
        // yours is Redirect. A copied PERMANENT spell is no body, ruled
        // 2026-12-13 ("No, come Tamiyo e Iron Man": it asks for no creature,
        // as Tamiyo's copy of a nonland permanent card does): the reading of
        // 2026-10-13 that took "permanent spell" here is out. Measured: it
        // moves no card in the store, the one that prints the wording
        // (Archmage of Echoes) being a tribe's spell, untagged by hand and
        // blanked by BlankTribalBodyTriggers already, so no real oracle text
        // turns a test red on it. "You may copy it" is the same copy, read
        // 2026-11-10 (Donal, Herald of Wings).
        // A TRIBE's spell copied is the 2026-10-27 tribal rule, ruled
        // 2026-11-10 ("Fuori, come 10-27"): the card does not make the body by
        // itself (Thurid, Archmage of Echoes, Double Down, Tawnos, the
        // Toymaker), so the rule is asked of the text BlankTribalBodyTriggers
        // leaves, and "outlaw" is not read here.
        // Asked without reminder text too: demonstrate's reminder says "you
        // may copy it" and hands an opponent a copy (Silverquill Lecturer,
        // untagged; Redirect's demonstrate ruling of 2026-11-09).
        // A creature spell OR another kind still asks for a creature, as
        // Nahiri's "creature or Equipment card" does: The Everforger's "artifact
        // creature or Equipment spell", Tokens by hand, read 2026-12-20.
        private static readonly Regex CopiesYourCreatureSpell = Rx(
            @"(?:whenever|when) you (?:next )?cast [^.\n]{0,60}\bcreature (?:or \w+ )?spells?\b[^.\n]{0,60}, "
            + @"(?:you may )?copy (?:it|that spell)\b"
            // "…that doesn't share a creature type with a creature you control or a
            // creature card in your graveyard, copy that spell" (Volo, Guide to
            // Monsters, Tokens by hand): the condition on what is already in play is
            // no tribe, ruled 2026-11-24 ("doesn't share a creature type is not
            // tribal"), and runs past the 60 characters above. Written for that
            // wording alone: widening the gap to 140 for every copy was counted, 5
            // reviewed tagged (Volo, Case of the Shifting Visage, Donal, Jackal,
            // The Clone Saga) against 3 untagged (Archmage of Echoes, Tawnos,
            // Thurid), the tribal ones the 2026-11-10 blank keeps out; Volo is the
            // only card moved either way, so the narrow one ships.
            + @"|(?:whenever|when) you (?:next )?cast a creature spell that doesn't share a creature type"
            + @"[^.\n]{0,100}, (?:you may )?copy (?:it|that spell)\b");

        // ---- A CREATURE that makes one or two bodies, once ------------------
        //
        // Ruled 2026-09-24: a NONCREATURE card that puts creature bodies on the
        // board is Tokens, always, and a CREATURE card is Tokens only when it
        // makes THREE OR MORE at once or the effect REPEATS. The reason is how
        // the cube is built rather than how the card plays: a spell that makes
        // bodies is filed among the creatures, and a creature already is one,
        // so one Ally or one Spirit on the way in or the way out adds nothing
        // the card was not already counted for.
        //
        // It also settled a split nobody had ruled on. "When this creature
        // enters, create a 1/1 white Ally creature token" was tagged on Katara
        // and Invasion Reinforcements and not on Kyoshi Warriors or Treetop
        // Freedom Fighters — the identical sentence, 2 to 4 among the reviewed
        // cards printing it.
        //
        // Read per ability, and WITH reminder text, because that is where half
        // of these keywords keep their body: offspring, afterlife, fabricate,
        // mobilize, myriad, squad and encore all say "create" only inside the
        // brackets. Quoted text is blanked instead, since it is what the TOKEN
        // does ("with 'Whenever a land you control enters, this token gets
        // +1/+0'"), and a trigger the token carries does not make the card
        // repeat. A card on which nothing here can be read keeps the tag —
        // Stridehangar Automaton and Quina add a body to every token made and
        // say so as a replacement, which this reading has no count for.
        private static readonly Regex CreatesBodies = Rx(
            @"\bcreates? (?<n>a|an|one|two|three|four|five|six|seven|eight|nine|ten|x|\d+|that many|twice that many|a number of)\b"
            + @"(?<rest>[^.\n]{0,160})");

        // A token with a proper name: "create Beau, a legendary blue Ox creature
        // token", "create Primo, the Indivisible, a legendary 0/0 … creature
        // token". Always exactly one.
        private static readonly Regex CreatesANamedBody = Rx(
            @"\bcreates? [^.\n]{1,40}?, a legendary [^.\n]{0,80}creature token");

        // Bodies that never say "create": each mention is ONE body — earthbend
        // animates one land, manifest dread turns one card face down, and to
        // endure is to take the counters or one Spirit.
        private static readonly Regex OneBodyByKeyword = Rx(
            @"\bearthbends?\b|\bmanifest dread\b|\bendures? (?:\d+|x)\b|\bcloaks? (?:the|a)\b|\bincubate (?:\d+|x)\b"
            // An amass printed bare, once (Grishnákh, Sauron, Lord of the Rings,
            // untagged), 2026-10-13.
            + @"|\bamass(?: \w+)? (?:\d+|x)\b"
            // A manifest, and a land or an artifact animated — ONE target
            // (Unctus's Retrofitter as it enters), 2026-10-15; a basic land type
            // is one land too (Awakener Druid's target Forest), 2026-12-20.
            + @"|\bmanifests? (?:the top card|a card|one)\b"
            + @"|\b(?:up to one )?target (?:noncreature )?(?:land|artifact|forest|island|mountain|plains|swamp)"
            + @"(?: token| or creature)?(?: you control)? becomes\b");

        // …but an incubate REPEATED is as many bodies as it says, read
        // 2026-10-13: Progenitor Exarch incubates "X times" and Elesh Norn's
        // Saga "five times", both tagged, both vetoed as one body once.
        private static readonly Regex IncubatesSeveralTimes = Rx(
            @"\bincubate (?:\d+|x) (?:x|two|three|four|five|six|\d+) times\b");

        // AMASS puts an Army on the board, or grows the one there, and on a
        // card printed bare it never says "token" for the body check to read:
        // Barad-dûr, Gríma Wormtongue and Sauron, the Dark Lord, tagged, read
        // 2026-10-13 (amass is tagged on 25 of the 32 reviewed cards that say
        // it; a creature that amasses once is still taken off by the
        // few-bodies veto).
        private static readonly Regex AmassesAnArmy = Rx(@"\bamass\b");

        // Cards put onto the battlefield FACE DOWN as 2/2s, out of a LIBRARY
        // or a fresh mill, are new bodies (Cybership, The Cyber-Controller,
        // tagged); out of exile or a graveyard they are Reanimate (Death in
        // Heaven, Missy, untagged for this). Read 2026-10-13.
        private static readonly Regex FaceDownBodiesFromALibrary = Rx(
            @"(?:library|milled this way) onto the battlefield face down under your control\. they're 2/2");

        // INCUBATE makes an Incubator that becomes an artifact creature, and
        // never says "token" outside its reminder text. Ruled 2026-09-29 after
        // the human tagged Eyes of Gitaxias Tokens and left Furnace Gremlin
        // untagged the same evening: from a spell or as something enters it is
        // a body made ("solo da magia/ingresso"), while the one a creature
        // leaves when it DIES only replaces it. That second half needs no rule
        // of its own: the four cards that incubate on death are creatures making
        // one body once, which OnlyAFewBodiesOnce (2026-09-24) already takes
        // back — so is a creature that incubates once as it enters (Converter
        // Beast). A dies-exclusion was written and neutralising it turned
        // nothing red, and no card moved without it.
        private static readonly Regex Incubates = Rx(@"\bincubate (?:\d+|x)\b");

        private static readonly Regex CloaksSeveral = Rx(@"\bcloaks? (?:two|three|four|\w+ of them)\b");

        // NOT here: "each manifest" (Kozilek, the Broken Reality) and "any number
        // of target artifacts/lands" (Depthshaker Titan) read as reaching three
        // were tried on 2026-10-15 — both cards keep the tag by other rules,
        // nothing went red without them and no card moved, so they were removed.

        // "Instead create X of those tokens" counts the creature tokens the
        // sentence before named (Adipose Offspring), 2026-10-15.
        private static readonly Regex OfThoseTokens = Rx(@"^\s*of (?:those|these) tokens\b");

        // The count sits right after the token when it is a count at all:
        // "create a 1/1 green Insect creature token FOR EACH artifact" (Aatchik).
        // Asked of the FIRST token word only, because Outlaw Stitcher makes ONE
        // Zombie and then puts counters "on that token for each spell".
        private static readonly Regex CountFollowsTheToken = Rx(
            @"^[^.\n]*?\btokens?(?: [\w ,'-]{0,40})? (?:for each|equal to)\b(?! opponent)");

        private static readonly Regex CountComesFirst = Rx(@"\bfor each\b(?! opponent\b)");

        // What makes an ability run more than once, on top of AbilityRepeats:
        // "at end of combat" (Kjeldoran Home Guard), a trigger on entering OR
        // attacking (Inspirited Vanguard), and exert, which is asked "as it
        // attacks" (Sandstorm Crasher).
        private static readonly Regex BodyEveryCombat = Rx(
            @"\bat end of combat\b|\benters or attacks\b|\bas it attacks\b"
            // …and a REPLACEMENT that answers every death: "If a nontoken
            // creature an opponent controls would die, exile it instead. When
            // you do … create a 1/1 Pest" (Valentin, Dean of the Vein).
            + @"|\bif (?:a|an|another) [\w ,-]{0,40} would die\b");

        // Two keywords that make bodies on EVERY attack and are often printed
        // bare, with no reminder text for the rule above to read: Chittering
        // Dispatcher says only "Myriad".
        private static readonly Regex BodiesOnEveryAttack = Rx(@"\b(?:myriad|mobilize)\b");

        // …and what makes a cost line run ONCE: the card pays with itself.
        // "{2}{B}{B}, Exile this card from your graveyard: Create two tapped 1/1
        // Bats" (Leering Onlooker), and encore, which says the same inside its
        // reminder text.
        private static readonly Regex BodyCostSpendsItself = Rx(
            @"(?:sacrifice this (?:creature|permanent|artifact|card)|exile this card from your graveyard)[^:\n]{0,40}:");

        /// <summary>How many creature bodies one ability makes: null when it
        /// makes none, <see cref="int.MaxValue"/> when the count is X or "for
        /// each", which can always reach three.</summary>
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

                // …or the count comes FIRST, earlier in the same sentence:
                // "for each nontoken creature you controlled that died this
                // turn, create a 2/2 black Zombie" (Tobias). Encore's "for each
                // opponent, create a token copy" stays one here: its two copies
                // never reach three alone (2026-11-10), and what they make again
                // is counted in OnlyAFewBodiesOnce.
                int sentenceStart = Math.Max(
                    ability.LastIndexOfAny(['.', '\n', '•'], Math.Max(m.Index - 1, 0)) + 1, 0);
                if (CountComesFirst.IsMatch(ability[sentenceStart..m.Index]))
                {
                    n = int.MaxValue;
                }

                // A LIST of bodies in one sentence is each of them: Somberwald
                // Beastmaster makes "a 2/2 green Wolf creature token, a 3/3 green
                // Beast creature token, and a 4/4 green Beast creature token".
                n = Math.Max(n, CreatureTokenWording.Count(rest));

                bodies = Math.Max(bodies ?? 0, n);
            }

            if (CreatesANamedBody.IsMatch(ability))
            {
                bodies = Math.Max(bodies ?? 0, 1);
            }

            // Counted OUTSIDE the brackets: earthbend's reminder text names the
            // keyword again ("(To earthbend 1, target land …)"), which made Dai
            // Li Agents' two earthbends three.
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

        // A DELAYED trigger fires once: Rukh Egg dies and makes its Bird "at the
        // beginning of THE NEXT end step", which the repeat rule would read as
        // an upkeep engine.
        private static readonly Regex DelayedOnce = Rx(@"at the beginning of (?:the|your) next [\w ]{0,20}");

        // The reminder of DECAYED, "(It can't block. When it attacks, sacrifice it at
        // end of combat.)", is the token's own life and no repeat of the card's
        // ability: left in, its "at end of combat" read a creature making ONE decayed
        // Zombie as an engine. Read 2026-11-05 under the 2026-09-24 rule (a creature
        // card is Tokens for three or more bodies or an effect that repeats): Falcon
        // Abomination, reviewed untagged. Family: 2 cards make one decayed token once,
        // Falcon Abomination and Hobbling Zombie (unreviewed, loses the tag); the
        // decayed makers on a repeating trigger (Poppet Stitcher, Jadar) keep it.
        private static readonly Regex DecayedReminder = Rx(
            @"\(it can't block\. when it attacks, sacrifice it at end of combat\.\)");

        private static bool BodyAbilityRepeats(string ability)
        {
            string asked = DecayedReminder.Replace(DelayedOnce.Replace(ability, " "), " ");

            return (AbilityRepeats(asked) || BodyEveryCombat.IsMatch(asked))
                && !BodyCostSpendsItself.IsMatch(asked);
        }

        private static bool FrontFaceIsACreature(Card card) =>
            (card.TypeLine ?? string.Empty).Split("//")[0]
                .Contains("Creature", StringComparison.OrdinalIgnoreCase);

        // The SPELL face of an Adventure or an Omen is cast on its own, and its
        // bodies count as a sorcery's do, ruled 2026-10-30 ("l'avventura conta
        // a sé") on Animating Faerie's Bring to Life, Tokens by hand, against
        // Ratcatcher Trainee's Pest Problem, Riling Dawnbreaker's Signaling
        // Roar and Hildibrand Manderville's Zombie, untagged before the ruling
        // and handed back. The face is the type line's second, and its text the
        // last line: the faces are joined in order, and Bring to Life prints no
        // reminder to find it by.
        // Any INSTANT or SORCERY face is cast on its own the same way, read
        // 2026-11-10: a modal double-faced card's back (Extus, Oriq Overlord's
        // Awaken the Blood Avatar, Tokens by hand) and a prepared creature's
        // spell. An Adventure or an Omen is one of them.
        private static bool SpellFaceMakesABody(Card card, string text)
        {
            if (SpellFaceTypeLine(card) is null)
            {
                return false;
            }

            string face = text[(text.LastIndexOf('\n') + 1)..];
            return BodiesMadeBy(Parenthetical.Replace(Quoted.Replace(face, " "), " ")) is not null;
        }

        /// <summary>The type line of the card's second face when that face is an
        /// instant or a sorcery, else null.</summary>
        private static string? SpellFaceTypeLine(Card card)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            bool castOnItsOwn = faces.Length >= 2
                && (faces[1].Contains("Instant", StringComparison.Ordinal) || faces[1].Contains("Sorcery", StringComparison.Ordinal));

            return castOnItsOwn ? faces[1] : null;
        }

        /// <summary>True when the card makes creature bodies and EVERY ability
        /// that does makes one or two of them, once. Asked only of a card whose
        /// FRONT face is a creature — see the call site for why the whole type
        /// line will not do.</summary>
        private static bool OnlyAFewBodiesOnce(string text)
        {
            bool makesAny = false;

            // A quote that ENDS its sentence keeps the full stop, or the next
            // sentence reads as part of the token's: Twisted Sewer-Witch's Rat
            // "with \"This creature can't block.\" Then for each Rat you
            // control, create a Wicked Role" read as a Rat for each, 2026-10-15.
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

                // Counted on your side only: Amphin Mutineer's exiled creature
                // comes back as its controller's 4/3 (untagged).
                int yours = BodiesMadeBy(WhatSomebodyElseCreates.Replace(ability, " ")) ?? 0;
                switch (EntersOrDies.Match(ability).Groups["event"].Value.ToLowerInvariant())
                {
                    case "enters": entering += yours; break;
                    case "dies": dying += yours; break;
                    case "enters or dies": entering += yours; dying += yours; break;
                }
            }

            if (EncoreKeyword.IsMatch(own) && 3 * (entering + dying) >= 3)
            {
                return false;
            }

            if (UnearthKeyword.IsMatch(own) && 2 * entering >= 3)
            {
                return false;
            }

            // The bodies of ONE life are counted together as encore's are, read
            // 2026-11-12: Specimen Collector makes a Squirrel and a Crab as it
            // enters and copies a token as it dies, three bodies (Tokens by hand,
            // 1 of 1 reviewed creature whose entry and death both make bodies
            // and that had no other reason for the tag).
            if (entering + dying >= 3)
            {
                return false;
            }

            return makesAny;
        }

        // A body made on a TRIBE's trigger counts only when the card sets the
        // trigger off by itself, ruled 2026-10-27 ("i tribali contano solo se
        // generano da soli"), as Cheat and Reanimate did on 2026-10-15 and
        // Burn's drain on a tribe on 2026-10-13. Out: a trigger on ANOTHER or a
        // NONTOKEN member (Siege Veteran, Baboon Spirit, Knightfisher, Miirym),
        // one on a tribe the card neither is nor makes (Bishop of Wings'
        // Angels), and every cast of a tribe's SPELL, since the tokens are no
        // spells (Rohgahh, Urtet, Rin and Seri). In: a card of the tribe that
        // says "a" or "one or more" (General Kreat, Zeriam), or one that makes
        // the tribe's tokens itself (Origin of the Hidden Ones). A land type
        // is no tribe (Hazezon's and Yuma's Deserts, Titania's Forests).
        // Blanking the modes such a trigger chooses among ("•" lines) too was
        // tried and moved no card: Black Panther, Vanguard loses its bodies to
        // OnlyAFewBodiesOnce once the trigger line is gone.
        // A LIST of tribes ends its first name with a comma: "a Pegasus,
        // Unicorn, or Horse creature spell" (Thurid), read 2026-11-10.
        private const string NotACreatureType =
            @"Desert|Forest|Plains|Island|Swamp|Mountain|Gate|Cave|Shrine|Sphere|Town|Lair|Locus|Aura|Equipment"
            + @"|Vehicle|Saga|Treasure|Clue|Food|Blood|Map|Powerstone|Arcane|Lesson|Adventure";

        private static readonly Regex BodyOnATribe = Rx(
            @"^(?:[^—\n]{1,40}— )?whenever (?:(?<another>another|a|an|one or more(?: other)?) (?<nontoken>nontoken )?"
            + @"|(?<cast>you cast (?:a|an|another)) )"
            // Two tribes joined by "and/or" set it off alike: the card may be of
            // either (Boss Uramon, a Rogue beside "Ninjas and/or Rogues").
            + @"(?!(?-i:" + NotACreatureType + @")\b)(?<tribe>(?-i:[A-Z])[a-z]+?)(?:s|es)?"
            + @"(?: and/or (?<second>(?-i:[A-Z])[a-z]+?)(?:s|es)?)?[ ,][^\n]*",
            RegexOptions.Multiline);

        // A COST that sacrifices ANOTHER member of a tribe is the trigger on
        // another in a cost's clothes, read 2026-11-12: Cleaver Skaab's "{3},
        // {T}, Sacrifice another Zombie: Create two tokens that are copies of
        // the sacrificed creature", untagged by hand, 1 of 1. "Sacrifice a
        // Goblin" can be paid with the card itself and stays (Pashalik Mons,
        // Tokens by hand), as do "a Treasure" and "a Desert", which are no tribe.
        private static readonly Regex BodyCostOnAnotherOfATribe = Rx(
            @"^[^\n:]*\bsacrifice another (?!(?-i:" + NotACreatureType + @")\b)(?-i:[A-Z])[a-z]+[^\n:]{0,30}:[^\n]*",
            RegexOptions.Multiline);

        /// <summary>The text with every body-making line on a tribe the card
        /// cannot set off by itself blanked. See BodyOnATribe.</summary>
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

        // ENCORE and UNEARTH bring the creature back, and what it makes as it
        // enters is made again: the bodies of every entry are counted
        // together, and three or more is Tokens, ruled 2026-10-27 on Broodmate
        // Tyrant ("Sì, se le due entrate fanno 3+"). The cube is played 2vs2,
        // so encore makes a copy for EACH of two opponents ("encore vale
        // doppio"): the card enters three times, and dies three times, its
        // copies sacrificed at the end step — Exquisite Huntmaster's Elf on
        // death is "1 + 2 token", tagged by name. Unearth returns the card once
        // and exiles it, so only its entry counts: Royal Warden's two Necrons
        // are four. Warp casts it again once too, and no warp card makes two as
        // it enters (Knight Luminary makes one, untagged).
        // The copies ARE bodies, ruled 2026-11-10 ("Contano tutti": a temporary
        // body attacks and can be sacrificed), which overturns "le copie non
        // contano" of 2026-10-27. A card's own encore makes two, under three
        // alone, so no card of its own moves; ENCORE GRANTED to every card of a
        // kind in your graveyard repeats (GrantsEncore): Graywater's Fixer,
        // Wire Surgeons and Sliver Gravemother tagged by name.
        private static readonly Regex EncoreKeyword = Rx(@"^encore\b", RegexOptions.Multiline);

        private static readonly Regex GrantsEncore = Rx(@"\bin your graveyard ha(?:s|ve) encore\b");

        private static readonly Regex UnearthKeyword = Rx(@"^unearth\b", RegexOptions.Multiline);

        // The same ruling for the other two tags, 2026-11-05 (Scrapwork Rager
        // against First-Sphere Gargantua, identical text and one tagged;
        // Simian Simulacrum, Kinsbaile Courier): UNEARTH and ENCORE SUM the
        // entries of the card for CardAdvantage and Buff as they do for
        // Tokens. The card enters once, +1 for unearth, +2 for encore (a copy
        // for each of two opponents, "encore vale doppio"); each copy is one
        // more entry of the card. Asked of the text WITHOUT its reminder, which
        // names both keywords again.
        private static int EntriesOf(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            return 1 + (UnearthKeyword.IsMatch(own) ? 1 : 0) + (EncoreKeyword.IsMatch(own) ? 2 : 0);
        }

        // An ability word may come first: "Phalanx Commander — When this
        // creature enters" (Royal Warden).
        // ONE trigger on both events makes its bodies twice, read 2026-12-06 under
        // the 2026-11-12 reading: Goblin Marshal's "When this creature enters or
        // dies, create two 1/1 red Goblin creature tokens" is four (Tokens by
        // hand, 1 of 1 reviewed). "Create a" stays two and out (Mogg War Marshal,
        // and 5 of 5 reviewed untagged: Aerid Konstrari, Patron of the Arts,
        // Sanguine Evangelist, Vinereap Mentor, Cynette). The gap is lazy so the
        // first event is the one read, with "or dies" after it.
        private static readonly Regex EntersOrDies = Rx(@"^(?:[^—\n]{1,40}— )?when [^,\n]{1,60}?\b(?<event>enters or dies|enters|dies)\b");

        // Diabolic Edict and Flare of Malice make the OTHER player sacrifice,
        // which empties their board rather than giving you a place to put yours.
        private static readonly Regex SomebodyElseSacrifices = Rx(OtherPlayer + @"[\w ,]{0,40}sacrifices?\b");

        // …but not the opponent's reply to YOUR sacrifice: Braids, Arisen
        // Nightmare's "at the beginning of your end step, you may sacrifice an
        // artifact, creature, enchantment, land, or planeswalker. If you do, each
        // opponent may sacrifice a permanent of their choice that shares a card
        // type with it" is an outlet for your own permanents with a punisher
        // riding on it, and empties nobody's board (Sacrifice by hand, 2026-10-23;
        // read 2026-11-06 under "NOT an edict, which empties somebody else's
        // board"). Blanked before SomebodyElseSacrifices is asked, so a card that
        // also makes an opponent sacrifice outright still is an edict. Counted
        // broad, "if you do, <an opponent> may sacrifice": 1 reviewed card,
        // tagged, none unreviewed; the 4 other reviewed cards where "each
        // opponent / target player may sacrifice" appears (Fandaniel, Osseous
        // Sticktwister, Rakdos, Braids's Frightful Return) do not say "if you do"
        // and are untagged, so they stay vetoed.
        private static readonly Regex OpponentSacrificesInReturn = Rx(
            @"\bif you do, " + OtherPlayer + @"[\w ,]{0,40}sacrifices?\b[^.\n]*");

        // Destroying or exiling your OWN permanent at will is an outlet by
        // another verb, ruled 2026-09-25: Despotic Scepter's "{T}: Destroy target
        // permanent you own", Rats of Rath's "… you control", City of Shadows'
        // "{T}, Exile a creature you control:" — all three hand-tagged, none read.
        // Not an Aura ATTACHED to your creature (Miracle Worker saves it), and not
        // the price of a HARNESS, which is paid once (The Soul Stone).
        private const string SacrificesYourOwnByAnotherVerb =
            @"^[^\n:]{0,40}:\s*destroy target (?![\w ]*attached)[\w ,]{0,40}(?:you control|you own)"
            + @"|^[^\n:]{0,40}exile (?:a|another) (?:creature|artifact)[\w ]{0,20}you control[^\n:]{0,20}:(?!\s*harness)";

        // One of YOUR creatures that has just dealt combat damage, every time
        // it happens (Descendants' Fury, Sacrifice by hand, read 2026-10-30;
        // the one card that says it).
        private const string SacrificesOneOfThem = @"\bcreatures you control [^.\n]{0,60}, you may sacrifice one of them\b";

        // Exploit, casualty, devour and bargain sacrifice ONCE, as the card is
        // cast or enters — and their reminder text is all the classifier sees
        // of them, which is blanked. HANDED ON, the same keyword comes round
        // again: Colonel Autumn gives exploit to every other legendary creature,
        // Anhelo gives casualty to the first spell of each turn. Dragon
        // Broodmother's upkeep token arrives "with flying and devour 2", which
        // this does not read (unreviewed, not proposed).
        private const string SacrificeKeywordGranted = @"\b(?:have|has|gains?|with) (?:exploit|casualty|devour|bargain)\b";

        // A hyphenated qualifier is one word, read 2026-11-12: Dreadfeast Demon's
        // end-step "sacrifice a non-Demon creature" (Sacrifice by hand, the
        // hyphen stopped the reading).
        //
        // Fuel LIMITED to a creature TYPE is out, ruled 2026-12-13 (Sacrifice.md,
        // "Tribes"): "Fuel LIMITED to a creature TYPE is out, by the tribal
        // rulings that hold across every tag: 'Sacrifice a Goblin:' is no place
        // for whatever you steal". The bare "Sacrifice a Goblin:" was never
        // read, since the pattern asks for "creature", "artifact" or
        // "permanent" after the qualifier; the lookahead makes the same fuel
        // out when the card writes "creature" after the type, which is the
        // same fuel in longer words: Airdrop Condor "a Goblin creature",
        // Starlit Sanctum "a Cleric creature", Blood-Chin Fanatic "another
        // Warrior creature", Atogatog "an Atog creature". A type is a
        // CAPITALISED word right before "creature" (oracle text writes types
        // so, and nothing else in that slot): "an artifact creature", "a
        // nontoken creature", colours, "a legendary creature", "an attacking
        // creature" and the hyphenated "a non-Demon creature" stay fuel.
        private const string WhatAnOutletEats =
            @"sacrifices? (?:a|an|another|two|three|\d+|x|any number of|one or more|up to \w+) "
            // Nor LANDS with the card itself thrown in, "two lands and this
            // artifact": the fuel is the lands, and the card pays once (Sandstone
            // Deadfall, read 2026-12-23).
            + @"(?!(?-i:[A-Z][a-z]+) creatures?\b)(?!lands? and this\b)[\w -]*(?:creature|artifact|permanent)";

        // Only a REPEATABLE outlet is this tag, ruled 2026-09-25: "sì, togliamo
        // Sacrifice alle carte una tantum". The human had tagged one-shots 36
        // times up to 2026-09-23 and none of the 50 they met on the 25th. So a
        // sacrifice counts only in one of these shapes, and the one-shots —
        // an additional cost to cast, kicker, "rather than pay", an entering
        // "you may sacrifice another creature", a sorcery's "sacrifice a
        // creature. If you do" — do not:
        //   - a COST in front of a colon, including one usable only in your
        //     upkeep (Ebon Praetor, Marjhan: "anche se c'è un sacrificio ad ogni
        //     mantenimento"). What it eats is a creature or an ARTIFACT
        //     ("Sacrifice = creature o artefatti": Orcish Mechanics, Ezrim), but
        //     not an artifact TOKEN, which is Sophia cashing in her own Clues —
        //     the resource tokens are never tagged (0 of 5);
        //   - a REPEATING trigger that sacrifices in its effect, optional or
        //     forced: Shadow's "whenever … you may sacrifice", Kylox's "whenever
        //     Kylox attacks, sacrifice any number", Lord of the Pit's upkeep.
        //     The trigger's own condition is not it — "whenever you sacrifice a
        //     creature, draw" is a payoff, so the sacrifice has to follow the
        //     comma;
        //   - a card that can be CAST AGAIN for it: buyback on an additional cost
        //     (Worthy Cause), "cast … by sacrificing" (Wickerfolk Indomitable,
        //     Into the Pit);
        //   - an EQUIP cost (Dissection Tools), exploit handed to other creatures
        //     (Colonel Autumn), and the other verbs above.
        // Asked of the text with reminder text blanked: exploit's and kicker's
        // reminders both say "you may sacrifice".
        private static readonly Regex SacrificeOutlet = Rx(
            @"^(?!\W*(?:when|whenever|at the|as an additional|kicker))[^\n:]{0,60}" + WhatAnOutletEats + @"(?! token)[^\n:]{0,60}:"
            // In a trigger the sacrifice must be YOURS: Grave Pact's "each other
            // player sacrifices" and Tomb Blade's "unless they sacrifice" are
            // edicts the card-wide guard does not reach. And the trigger must be
            // one you fire: losing life is the opponent's doing, so Oath of
            // Lim-Dûl's "whenever you lose life, … sacrifice a permanent" is a
            // price the card makes you pay, not an outlet — "è un effetto extra
            // non è a comando", ruled 2026-09-25. Lich's Tomb is the same card,
            // and damage is the same price (Phyrexian Negator, Lich, Phyrexian
            // Totem: "whenever … is dealt damage, sacrifice that many") — not
            // guarded here only because "that many" is not read at all yet.
            + @"|^(?:[^—\n]{1,40}— )?(?:whenever(?! you lose life\b)|at the beginning of)[^,\n]*,[^\n]*?"
            + @"(?<!\b(?:they|player|players|opponent|opponents|controller) )\b" + WhatAnOutletEats
            // A LOYALTY ability is used again every turn (Chandra, Spark Hunter),
            // and so is an activated ability whose EFFECT sacrifices (Joo Dee:
            // "{B}, {T}: … then sacrifice an artifact or creature").
            + @"|^\[?[+−-]?[\dx]+\]?:[^\n]*?\b" + WhatAnOutletEats
            + @"|^[^\n:]{0,40}\{[^\n:]{0,40}:[^\n]*?\bthen sacrifice (?:a|an|another) [\w ]*(?:creature|artifact)"
            + @"|\bequip\W{1,3}sacrifice (?:a|an) (?:creature|artifact)"
            + @"|" + SacrificeKeywordGranted + @"|\bcast [^\n.]{0,60}\bby [^\n.]{0,30}sacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
            + @"|" + SacrificesYourOwnByAnotherVerb
            + @"|" + SacrificesOneOfThem,
            RegexOptions.Multiline);

        private static readonly Regex Buyback = Rx(@"^buyback\b", RegexOptions.Multiline);

        private static readonly Regex SacrificeAsAdditionalCost = Rx(@"as an additional cost to cast this spell,[^\n]{0,40}sacrifice");

        // A cost in front of a colon is paid ONCE when its effect turns the card
        // into something else: Ecstatic Awakener's "{2}{B}, Sacrifice another
        // creature: Draw a card, then transform this creature" is gone after the
        // first time (untagged by hand 2026-11-06; read 2026-11-10 under the
        // 09-25 "una tantum"). Pious Evangel ("Sacrifice another permanent:
        // Transform this creature", unreviewed) is the other card. Not Hostile
        // Hostel's "Then if there are three or more soul counters on it, …
        // transform it": three sacrifices first, so it repeats (a guard for
        // "if" was tried and moved no card, so it is not here). Counted broad
        // 2026-11-10, a cost whose effect transforms, sacrifices, exiles or
        // returns the card itself: 0 reviewed tagged, 1 untagged (Ecstatic
        // Awakener); the sacrifice/exile/return shapes matched no such card.
        // The transform is TransformsItselfAway, the same reading CardAdvantage
        // asks of a draw (2026-09-22), asked here of each sacrifice-cost line.
        private static readonly Regex SacrificeCostLine = Rx(@"^[^\n:]*sacrifices? [^\n:]*:[^\n]*", RegexOptions.Multiline);

        /// <summary>Can you feed your own creatures or artifacts to this card
        /// again and again? See <see cref="SacrificeOutlet"/>.</summary>
        private static bool IsSacrificeOutlet(string text)
        {
            string own = SacrificeCostLine.Replace(
                Parenthetical.Replace(text, " "),
                line => TransformsItselfAway.IsMatch(line.Value) ? " " : line.Value);
            return SacrificeOutlet.IsMatch(own)
                || (Buyback.IsMatch(own) && SacrificeAsAdditionalCost.IsMatch(own));
        }
    }
}
