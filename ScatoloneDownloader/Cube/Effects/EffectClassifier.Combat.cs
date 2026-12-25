using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Patterns for the tags that act on the BOARD and on mana: Ramp, Removal,
    /// Buff, Protection, Pacify and ManaFixing, plus the Wipe and Tokens fields
    /// that read board text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The one land shape that IS Ramp, ruled 2026-09-15. A land tapping for
        // its own single mana is just a land, but Ancient Tomb and Mishra's
        // Workshop produce more than they cost EVERY turn. (The Karoo lands were
        // read here until 2026-10-13, when the 09-30 ruling was coded — see
        // LandThatDoesNotGainEveryTurn.) The "{T}, Sacrifice this land: Add
        // {R}{R}" family is deliberately NOT caught — it spends itself for
        // the extra mana once, which is why Dwarven Ruins and Ebon Stronghold
        // are hand-tagged as nothing while Crystal Vein is not.
        //
        // Three more shapes of the same land, read 2026-09-29, each a reviewed
        // land tagged Ramp and never proposed: the two-mana tap behind an
        // ability word (Muraganda Raceway's "Max speed —"); a STATION land
        // that pays one mana for one per creature or artifact (Evendo, Uthros
        // — "12+ | {G}, {T}: Add {G} for each …"); and a land that pays for an
        // AMOUNT counted by the board (Three Tree City). And, ruled 2026-10-13,
        // "X mana of any one color" counted on a land — Baldur's Gate for its
        // Gates, The Core for the permanents in your graveyard — which is Ramp
        // and ManaFixing both.
        private static readonly Regex LandTapsForMoreThanOne = Rx(
            @"^(?:[\w' ]+ — )?\{t\}: add \{[wubrgc]\}\{"
            + @"|^\d+\+ \| [^\n:]*: add \{[wubrgc]\} for each"
            + @"|^[^\n:]*\{t\}: (?:choose a colou?r\. )?add an amount of mana"
            + @"|^[^\n:]*\{t\}: add x mana of any one colou?r",
            RegexOptions.Multiline);

        // A land that COUNTS the board for its mana is the amount counted of
        // Three Tree City and Nykthos above, written "for each": read 2026-12-08
        // off Gaea's Cradle, Serra's Sanctum and
        // Tolarian Academy, Ramp by hand and never proposed; 10 of 11 reviewed
        // "{T}: Add {G} for each" lines are Ramp. Paid as well ("{2}, {T}: Add
        // {B} for each Swamp you control"), as the station lands Evendo and
        // Uthros are by hand: Cabal Coffers, Cabal Stronghold and Crypt of
        // Agadeem follow among the unreviewed. Not behind an ability word: Urza's
        // Workshop's "Metalcraft — {T}: Add {C} for each Urza's land" is untagged
        // by hand (10-16). Asked of lands only and not of a land FACE, which
        // WithoutALandFace reads with LandTapsForMoreThanOne: Jurassic Park's
        // "{T}: Add {G} for each Dinosaur you control" is untagged by hand
        // (10-26), the one reviewed line of the family without Ramp.
        private static readonly Regex LandCountsTheBoard = Rx(
            @"^(?:\{\d+\}, )?\{t\}: add \{[wubrgc]\} for each", RegexOptions.Multiline);

        // A STORAGE land is Ramp, ruled 2026-12-06 ("Ramp a tutte le
        // storage"): the burst of mana it saves up is the card's point, though it
        // does not make more than it costs EVERY turn as the 2026-09-15 land does.
        // The four Masques ones (Mercadian Bazaar, Rushwood Grove, Saprazzan Cove,
        // Subterranean Hangar) are Ramp by hand; the five Fallen Empires ones
        // (Bottomless Vault, Dwarven Hold, Hollow Trees, Icatian Store, Sand
        // Silos) and City of Shadows, untagged on 09-04, took it and went back for
        // review on 12-07. The Time Spiral ones (Calciform Pools …), Mage-Ring
        // Network and Fountain of Cho follow among the unreviewed, and so does
        // Crucible of the Spirit Dragon, whose mana only Dragons may spend: mana
        // for a tribe is not a tribe's discount (2026-10-24), and 9 of 9 reviewed
        // non-lands whose mana only a tribe may spend are Ramp. City of Shadows's
        // "{T}: Add {C} for each storage counter" is LandCountsTheBoard.
        private static readonly Regex StorageLand = Rx(
            @"^[^\n:]*\bremove (?:any number of|x) storage counters from this land: add ", RegexOptions.Multiline);

        // A transformed LAND FACE that taps for more than one is kept, as
        // well as one the rule above reads: Gold-Forge Garrison's "two mana
        // of any one color". Not asked of lands themselves — Lotus Vale gives
        // two lands for its three and is untagged (2026-10-15).
        private static readonly Regex LandFaceTapsForSeveral = Rx(
            @"^[^\n:]*\{t\}: add (?:two|three) mana of any one colou?r", RegexOptions.Multiline);

        // Mana that arrives without a {T} on a permanent you keep: Black Lotus and
        // Lotus Petal and Blood Pet spend THEMSELVES, Dark Ritual and Songs of the
        // Damned are the same trade written as a spell. Ruled 2026-09-15.
        //
        // This family was measured a round earlier and filed as noise. That was
        // wrong, and wrong for an instructive reason: the pattern was sweeping in
        // the five lands that enter tapped, and they were poisoning the number.
        // Separated, it is the largest Ramp win found — 133 errors to 118.
        // …but not a land that costs ONE untapped land to enter (the Ice Age
        // Balduvian Trading Post and Soldevi Excavations, 0 of 2 tagged — where
        // Scorched Ruins sacrifices two for four and is Ramp), nor one that
        // PHASES out every other turn (Teferi's Isle, untagged): neither makes
        // more than it costs EVERY turn. Nor a KAROO, a land that hands a land
        // back as it enters (Karoo, Coral Atoll, Dormant Volcano, Everglades,
        // Jungle Basin, Arid Archway), ruled 2026-09-30 ("togliamo Ramp ai
        // Karoo").
        private static readonly Regex LandThatDoesNotGainEveryTurn = Rx(
            @"sacrifice an untapped [\w ]{1,20} instead|^phasing\b"
            + @"|enters, (?:sacrifice it unless you )?return (?:a land|an untapped \w+) you control to its owner's hand",
            RegexOptions.Multiline);

        // A LAND whose one tap adds TWO DIFFERENT colours at once fixes, as a
        // dual does: the ten Ravnica Karoos (Azorius Chancery, Dimir Aqueduct …),
        // ruled ManaFixing 2026-10-13 once their Ramp went. Guildless Commons
        // ({C}{C}) and the older Karoos ({C}{U}) carry one colour and are just
        // lands. Only the bare tap is asked, so the Invasion lands that
        // sacrifice themselves for two colours once are not reached.
        private static readonly Regex LandTapsForTwoColours = Rx(
            @"^\{t\}: add \{([wubrg])\}\{(?!\1)[wubrg]\}\.", RegexOptions.Multiline);

        private static readonly Regex SacrificesForMana = Rx(
            @"^[^\n:]{0,50}sacrifice[^\n:]{0,40}: add ", RegexOptions.Multiline);

        // …but a LAND that sacrifices something ELSE for ONE mana is a land
        // tapping for one: Lazotep Quarry's creature for a colour is
        // ManaFixing alone by hand, read 2026-10-15. Blanked on lands before
        // the rule above is asked.
        private static readonly Regex LandSacrificesAnotherForOne = Rx(
            @"^\{t\}, sacrifice an? (?:creature|artifact)[^\n:]{0,20}: add one mana[^\n]*", RegexOptions.Multiline);

        // A card TYPED Treasure is a Treasure: its "{T}, Sacrifice this
        // artifact: Add one mana of any color" fixes once and ramps nothing.
        // Buried Treasure and Courier's Briefcase are ManaFixing alone by
        // hand, read 2026-10-15; Glittering Stockpile taps for {R} every turn
        // as well and stays Ramp, and the untyped Lotus Petal is Ramp alone.
        // A CREATURE typed Treasure too, ruled 2026-11-09 ("-Ramp +ManaFixing"):
        // Goldhound, the Treasure Dog, is one Treasure at a time, colour.
        private static readonly Regex TreasureItself = Rx(
            @"^\{t\}, sacrifice this (?:artifact|creature): add one mana of any colou?r\.?$", RegexOptions.Multiline);

        private static readonly Regex RitualAddsMana = Rx(@"(?:^|\n|\. )add [\w ]{0,20}\{[wubrgc]");

        // A LAND that fetches a land onto the battlefield — sacrificing itself
        // (the Landscapes, the Mirage fetches, Escape Tunnel, Vibrant
        // Cityscape) or for a price (Thawing Glaciers, Urza's Cave) — is a
        // fetch land, which fixes: 18 of 18 reviewed cards written this way are
        // ManaFixing, Shire Terrace the latest (2026-09-29), and none was read,
        // because the land search rules ask where the land goes and a land is
        // never Ramp for it.
        // The Capenna lands that sacrifice themselves AS THEY ENTER and fetch
        // on the reflexive trigger are the same, read 2026-10-15 (Brokers
        // Hideout, Obscura Storefront, Riveteers Overlook, 3 of 3).
        // Two lands of DIFFERENT types fetched at once fix as well (Krosan
        // Verge's Forest and Plains, 2026-12-17); two that share a type fix
        // nothing (Myriad Landscape, Ramp alone).
        private static readonly Regex LandFetchesALand = Rx(
            @"^[^\n:]{0,70}\{t\}[^\n:]{0,40}: search your library for [^.\n]{0,60}\bcard[^.\n]{0,40}put (?:it|that card) onto the battlefield"
            + @"|^when this land enters, sacrifice it\. when you do, search your library for [^.\n]{0,60}\bcard[^.\n]{0,40}put it onto the battlefield"
            + @"|^[^\n:]{0,40}\{t\}, sacrifice this land: search your library for an? \w+ card and an? \w+ card\b"
            + @"[^.\n]{0,60}put them onto the battlefield",
            RegexOptions.Multiline);

        // …but a land that sacrifices itself for TWO lands is Ramp, one land for
        // two like Harrow, even when it enters tapped: the two lands outlast the
        // turn it loses (Myriad Landscape, Krosan Verge; 2026-12-20).
        private static readonly Regex LandFetchesTwoLands = Rx(
            @"^[^\n:]{0,40}\{t\}, sacrifice this land: search your library for "
            + @"(?:up to two|two|an? \w+ card and an? \w+ card)\b[^.\n]{0,60}put them onto the battlefield",
            RegexOptions.Multiline);

        // One land of yours destroyed for one land token is a swap, as one land
        // sacrificed for one land is (Genesis Effect, 2026-12-20). Asked late,
        // because the token's own mana line would grant the tag again.
        private static readonly Regex LandTokenForYourLand = Rx(
            @"\bdestroy target land you control\. create a tapped [^.\n]{0,40}\bland token\b");

        // A LAND that makes the colour — or is the basic land type — chosen as
        // it enters is a land that fixes: Crossroads Village, Mirage Mesa,
        // Night Market, Tarnation Vista, Valgavoth's Lair and Multiversal
        // Passage, all ManaFixing by hand and never read, because no line says
        // "any color" or names two. On a rock the same words are a bare tap,
        // a source, and are not asked (Coldsteel Heart).
        // Read 2026-10-15 beside a fixed colour (Citadel Gate's "{W} or one
        // mana of the chosen color") and for the colours of what it exiled
        // (Pit of Offerings), both ManaFixing by hand.
        private static readonly Regex LandOfAChosenColour = Rx(
            @"add (?:\{[wubrg]\} or )?one mana of the chosen colou?r|this land is the chosen type"
            + @"|add one mana of any of the exiled cards' colou?rs");

        // Lands made EVERY basic land type fix every colour: Leyline of the
        // Guildpact, Energybending and Omo, Queen of Vesuva, ManaFixing by
        // hand (3 of 3), read 2026-10-15. "The basic land type of your choice"
        // was split 1 to 1 (Mystic Compass tagged, Jinx not) and not read until
        // 2026-10-16 ("MF a entrambe"): the ManaFixing table in the Rules file
        // reads "target land becomes the basic land type of your choice" now.
        private static readonly Regex LandsOfEveryType = Rx(
            @"\blands? you control (?:are|gain) (?:every|all) basic land types?\b|\bis every land type\b");

        // ONE basic land type ADDED to every land, ruled 2026-11-10 ("MF a
        // tutte"): the colour lands on all your lands, symmetric or not —
        // Yavimaya, Cradle of Growth (tagged), Blanket of Night and Swampbenders
        // (named), Urborg and Stormtide Leviathan unreviewed. "In addition" is
        // the point: Blood Moon's "Nonbasic lands are Mountains" and Celestial
        // Dawn's "Lands you control are Plains" take colours away. One TARGET
        // land of a fixed type stays out, 0 of 2 reviewed (Xolatoyac, The Flood
        // of Mars), where the type of your CHOICE is in the Rules table.
        private static readonly Regex LandsGainABasicType = Rx(
            @"\b(?:each land is an?|(?:all lands|lands you control) are) "
            + @"(?:plains|islands?|swamps?|mountains?|forests?) in addition to (?:its|their) other");

        // "Spend mana AS THOUGH it were mana of any type" rides on what the
        // card does — a stolen card you may cast (Abstruse Appropriation,
        // Outrageous Robbery), a Case spell (Case File Auditor), a Celestial
        // Dawn — and fixes no mana base: 4 of the 5 reviewed cards that say it
        // are untagged. The fifth is NORTH STAR, whose whole activation is the
        // permission, and it stays. Any colour of mana, read 2026-11-10 from
        // Grell Philosopher's "spend BLUE mana as though it were mana of any
        // color to activate those abilities", untagged by hand. And mana of one
        // SOURCE, read 2026-11-12: Draugr Necromancer's "spend mana from snow
        // sources as though it were mana of any color to cast those spells"
        // rides on the creatures it steals (Reanimate alone by hand).
        private static readonly Regex SpendAsThoughAny = Rx(
            @"(?:you may )?spend (?:(?:white|blue|black|red|green|colorless) )?mana(?: from snow sources)? as though it were mana of any (?:type|colou?r)");

        private static readonly Regex SpendAsThoughIsTheAbility = Rx(
            @"^[^\n:]{1,40}: for one spell this turn, you may spend mana as though", RegexOptions.Multiline);

        // A SPELL's mana in the wordings the ritual rule could not read: after
        // a comma ("If you do, add an amount of {C}" — Energy Tap, Channel,
        // Spoils of Evil) or counted before the symbol ("Add X mana in any
        // combination of {B} and/or {R}" — Burnt Offering, Metamorphosis). All
        // five are Ramp by hand, read 2026-09-29, asked of spells only.
        // A spell's MODE that adds mana too, "• Add {R} for each card in target
        // opponent's hand" (Jeska's Will, Ramp by hand, read 2026-10-24). Of a
        // spell only: Zuko, Conflicted's one-time "• Add {R}." on a permanent's
        // trigger is untagged.
        // After "then" as well (Mana Seism's "Sacrifice any number of lands, then
        // add that much {C}", 2026-12-20).
        private static readonly Regex SpellAddsMana = Rx(
            @", (?:then )?(?:you )?add (?:\{|x mana|an amount of|that much|one mana|two mana|three mana)"
            + @"|\badd (?:x|\w+) mana (?:in any combination|of any)"
            + @"|(?:^|\n)• add [\w ]{0,20}\{[wubrgc]");

        // …and a spell's mana that RIDES ON AN ANSWER is not Ramp: Narset's
        // Rebuke, Sorceress's Schemes, Mana Drain and Reckless Blaze add mana
        // beside a kill, a counter, a sweep or a regrowth and are untagged —
        // 4 of 5 reviewed. The fifth, The Last Agni Kai's excess damage as {R},
        // lost its hand Ramp on 2026-11-09 (the mana rides on the fight).
        // A THREATEN is another action the mana rides on (the 11-09
        // definition): Traitorous Greed's "Gain control of target creature
        // until end of turn … Add two mana of any one color" lost Ramp by hand,
        // the one reviewed spell that steals and adds.
        private const CardEffect AnswersARitualRidesOn =
            CardEffect.Removal | CardEffect.Counter | CardEffect.Wipe | CardEffect.Regrowth
            | CardEffect.RemovePermanent | CardEffect.Burn | CardEffect.Steal;

        // …and so is the mana a spell adds in the sentence after it destroys a
        // permanent, whatever the permanent: an artifact, an Equipment or a land
        // is a kill too (Deconstruct, Turn to Dust, Seismic Spike; 2026-12-20).
        private static readonly Regex ManaAfterADestroy = Rx(
            @"(?:^|\n)destroy target [^.\n]*\. add ");

        // The table's Ramp rule, named so the land-face strip can ask it again.
        private static readonly Regex TapAddsMana = Rx(@"\{t\}: add ");

        // The LAND FACE of a modal double-faced card is a land, whose mana is
        // just a land's: the four "you may pay 3 life, else it enters tapped"
        // backs the human reviewed on 2026-09-23/25 (Boggart Bog, Garden of
        // Freyalise, Hydroelectric Laboratory, Mystic Peak) were proposed Ramp
        // off the land's "{T}: Add" and none is tagged — 9 of the 10 reviewed
        // pay-3-life MDFCs are untagged, Witch Enchanter the one handed back.
        // The faces are joined by a newline with no marker, so the land face
        // is read from its first "this land enters" line down.
        // A TRANSFORMED land back is read from its "(Transforms from …)"
        // reminder down since 2026-10-15: the Ojer gods die into a Temple
        // that taps for one, and Ojer Axonil, Pakpatiq and Taq are untagged —
        // as every artifact or enchantment front with the same Temple back is
        // (Dowsing Device, The Everflowing Well, Twists and Turns).
        private static readonly Regex LandFaceStarts = Rx(
            @"^(?:as this land enters|this land enters tapped|\(transforms from)", RegexOptions.Multiline);

        // Mana a PERMANENT adds on a TRIGGER is Ramp — Electro, Rodeo
        // Pyromancers, Muerra, Eladamri's Vineyard, Karn, Legacy Reforged, 10
        // of the 12 reviewed permanents written this way, never read because
        // no rule looked past a colon or a spell. Two limits, both measured:
        // a SPELL's trigger is a rider on what the spell does (Mana Drain,
        // Reckless Blaze, untagged), and mana from an ATTACK or combat damage
        // is not Ramp, ruled 2026-09-29 — "mai Ramp dall'attacco" (Tesak stays
        // untagged) — the same reading as the Treasure one Jolene got, UNLESS
        // the mana stays: see AttackManaKeptTheTurn.
        // The mana may come a sentence later, "IF YOU DO, add three mana in any
        // combination of its colors" (Omnath, Locus of All, Ramp by hand;
        // 2026-10-16), also behind another verb, "If you do, draw that many
        // cards AND ADD THAT MUCH {R}" (Neheb, Dreadhorde Champion, Ramp by hand:
        // its attack mana stays the turn, the 11-12
        // ruling; the one reviewed card worded so).
        private static readonly Regex TriggeredMana = Rx(
            @"(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^.\n]*?\b(?:you |that player |target player |each player )?adds? "
            + @"(?:\{|one mana|two mana|three mana|x mana|an amount|that much|\w+ mana of|mana)"
            + @"|(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^\n]{0,200}?\bif you do, (?:[^.\n]{0,80}\band )?(?:you )?adds? (?:\{|\w+ mana\b|that much)"
            // …or after any "IF …," in a later sentence, the mana conditioned on
            // what the trigger did or counted. First read on 2026-11-24 for
            // Klothys, God of Destiny's "exile target card from a graveyard. If it
            // was a land card, add {R} or {G}" alone ("mana ogni turno,
            // condizionato a una terra in un cimitero"): the broad "If …, add"
            // was rejected that day because no hand tag had read it beyond
            // Klothys. Widened 2026-11-29 once one did: Omnath, Locus of
            // Creation's "If it's the second time, add {R}{G}{W}{U}" on a landfall,
            // Ramp by hand. 5 of 5 reviewed trigger lines
            // with the wording are Ramp (Klothys, Omnath twice, Ashling, Flame
            // Dancer, Megatron); Koth, the Geomancer and Exploratory Mission,
            // unreviewed, follow.
            + @"|(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^\n]{0,200}?\. if [^,.\n]{0,80}, (?:you )?adds? (?:\{|\w+ mana\b)");

        // The words of an attack or combat-damage trigger line.
        private const string AttackTriggerWords = @"\bwhenever [^,.\n]*\b(?:attacks?|attack with|deals? combat damage)\b";

        private static readonly Regex OnAnAttack = Rx(AttackTriggerWords);

        // Mana from an attack that STAYS the turn is Ramp, ruled 2026-11-12
        // ("Resta = Ramp", superseding "mai Ramp dall'attacco" of 09-29 for this
        // shape): Kessig Naturalist and Klauth, Unrivaled Ancient, Ramp by
        // hand, and Brazen Collector and Tanuki Transplanter, untagged before,
        // handed back — 2 of 4 reviewed attack lines that keep the mana. Not
        // mana kept only "until end of combat" (Avatar Roku, Fire Lord Ozai,
        // 0 of 2), nor mana that is lost (Tesak).
        private static readonly Regex AttackManaKeptTheTurn = Rx(
            @"\buntil end of turn, you don't lose this mana\b");

        // An INSTANT's "-N/-0 until end of turn" on one target, N of 5 or more,
        // is Pacify, ruled 2026-11-12 (P1, "Instant e -5 o più", superseding
        // "Pacify solo se dura" of 2026-10-13 in part): Twisted Reflection's
        // -6, tagged by hand, and Shrink's -5, untagged before and handed back;
        // Disorient, Hydrosurge, Icy Reception and Protect // Serve follow
        // among the unreviewed. Under 5 stays a trick (Deceive the Messenger,
        // Desperate Parry, 12 reviewed instants untagged). A variable X on an
        // INSTANT stayed out with it until 2026-11-24 (see below). Silvergill
        // Douser's is an activation, read elsewhere.
        // Every creature of theirs at once is the same stop from -4/-0 up,
        // ruled 2026-12-20 (Hysterical Blindness): under that it is a trick
        // (Bewildering Blizzard, Turn the Tide), and Sea Hag's enters trigger
        // is no instant.
        // Asked of the card in EffectClassifier.Classify, which checks it is
        // an instant.
        private static readonly Regex BigShrinkOnAnInstant = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -(?:[5-9]|[1-9]\d)/-0 until end of turn"
            + @"|creatures (?:you don't control|your opponents control) get -(?:[4-9]|[1-9]\d)/-0 until end of turn");

        // A variable -X/-0 from a card with FLASH is Pacify, ruled 2026-11-24
        // ("Pacify, il flash vale istantaneo"), which overturns P1 of
        // 2026-11-12 for this shape: Threnody Singer's "target creature an
        // opponent controls gets -X/-0 until end of turn, where X is your
        // devotion to blue" (Pacify by hand, 1 of 1 reviewed). The flash is
        // what lets it be cast on their attack, so it is asked of any card that
        // can be cast in response, a creature included. Yuriko, Hope from the
        // Shadows is reached, unreviewed. Escaped Experiment, an attack trigger
        // with no flash, stays out.
        private static readonly Regex VariableShrinkAtFlashSpeed = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -X/-0 until end of turn");

        // A BASE 0-2 FOR THE TURN at instant speed stops an attacker like the
        // shrink above, ruled 2026-11-24 ("Base 0-2 istantanea = Pacify"):
        // Obscura Confluence's "Until end of turn, target creature loses all
        // abilities and has base power and toughness 1/1", named; Turn to Frog,
        // Snakeform and Diminish, unreviewed, follow. Asked of a card that can
        // be cast in response, so Storvald's enter-or-attack trigger and
        // Eccentric Apprentice's beginning of combat stay out, and Hostile
        // Takeover, a sorcery. The same base on the card's own attack trigger
        // is a trick: see ShrinksOnItsOwnAttack.
        private static readonly Regex SmallBaseForTheTurn = Rx(
            @"target creature(?! you control)[^.\n]{0,60}(?:has|becomes an? [^.\n]{0,40}with) base power and toughness [0-2]/[0-2][^.\n]{0,40}until end of turn"
            + @"|until end of turn, (?:up to one )?target creature(?! you control)[^.\n]{0,80}base power and toughness [0-2]/[0-2]");

        // A blink that puts the target back TAPPED is a tap, Pacify, ruled
        // 2026-11-12 (P2, "Torna tappato = Pacify"): Disorder in the Court and
        // Eldrazi Confluence, 2 of 2 reviewed, Pacify by hand. A flicker that
        // returns it untapped is FlickerOfAnyCreature below, and your own stays
        // out (Golden Argosy's crew, Gandalf's lands). Read as a tap,
        // with the tap's speed (BareTap, 2026-10-27): asked only of a card
        // deployed at instant speed (Morningtide's Light, a sorcery, and The
        // Mighty Thor, Jane Foster's attack trigger stay out, unreviewed). A
        // guard against "whenever ... attacks" was tried and moved no card on
        // 2026-11-13: the speed already keeps Thor out.
        private static readonly Regex BlinkBackTapped = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another )?target "
            + @"(?![^.\n]{0,40}\byou control\b)[^\n]{0,160}?\breturn (?:it|them|that card|those cards|the exiled cards?) to the battlefield tapped "
            // Back to its OWNER: Vindictive Triumph's "tapped under your
            // control" is a theft for the turn, Removal by hand.
            + @"under (?:its|their) owner(?:'s|s') control");

        // A FLICKER of any creature at instant speed takes it out of combat, and
        // it comes back only at the next end step: Pacify, ruled 2026-11-24
        // ("Come il phasing: Pacify+Protection"), which overturns the 2026-10-16
        // reading that kept the untapped flicker out (Parting Gust, Phelia).
        // Twining Twins' Swift Spiral named; Parting Gust, Getaway Glamer,
        // Astral Drift, Blizzard Strix and Touch the Spirit Realm, reviewed
        // without the tag, reached. Asked line by line with the line's speed:
        // see FlickersSomebodyAtInstantSpeed. A target "you control" or "you
        // own" is your own blink (Koya, Abuelo).
        private static readonly Regex FlickerOfAnyCreature = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another |other )?target "
            + @"(?![^.\n]{0,40}\b(?:you control|you own)\b)(?:[\w ,/-]{0,40})?\b(?:creatures?|permanents?)\b(?! cards?\b)[^.\n]{0,60}\."
            + @"(?: if [^,\n]{0,40},)? "
            + @"(?:at the beginning of the next end step, return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control"
            + @"|return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control[^.\n]{0,40} at the beginning of the next end step)");

        // The opener of the card's own attack trigger: a flicker there clears a
        // blocker for the swing (Phelia, Galepowder Mage, Identity Thief), like
        // TapsOnItsOwnAttack. "Attacks YOU" is the other side's attack.
        // "Whenever this creature BECOMES TAPPED" is the same trigger, ruled
        // 2026-11-24 ("Fuori, come Phelia"): on its own the card taps only by
        // attacking (Mistmeadow Vanisher, reviewed untagged, the one card).
        private static readonly Regex OwnAttackTrigger = Rx(
            @"(?:whenever|when)[^,\n]{0,60}\battacks?\b(?! you\b)|(?:whenever|when) this creature becomes tapped\b");

        // An enchantment of yours entering is sorcery speed, as for the tap of
        // TapOnAnEnchantmentEntering (Rimefur Reindeer, 2026-10-13): Skybind's
        // constellation flicker, unreviewed, read 2026-11-24.
        private static readonly Regex AnEnchantmentOfYoursEnters = Rx(
            @"^(?:[\w ]+ — )?whenever (?:this enchantment or )?(?:an|another) enchantment you control enters\b");

        // A MODE that adds mana on a permanent's trigger that fires again, the
        // modes coming back every turn: Galadriel, Light of Valinor's "choose
        // one that hasn't been chosen this turn — • Add {G}{G}{G}", Ramp by hand
        // (10-26), read 2026-11-09. Not a mode chosen ONCE for good (Zuko,
        // Conflicted's "choose one that hasn't been chosen and you lose 2 life",
        // untagged). A spell's mode is SpellAddsMana. Family: 1 reviewed
        // permanent each way, and Galadriel is the only store card the rule
        // reaches — an attack guard ("mai Ramp dall'attacco") was tried and
        // removed, no card has a mana mode on an attack trigger.
        private static readonly Regex ModeAddsManaOnATrigger = Rx(
            @"^(?:[^\n—]{1,30} — )?(?:whenever|at the beginning of)\b"
            + @"[^\n]*\bchoose (?:one|two)(?: that hasn't been chosen this turn)? —(?:\n• [^\n]*)*?"
            + @"\n• (?:[^\n—]{1,30} — )?add (?:\{|one mana|two mana|three mana|x mana)",
            RegexOptions.Multiline);

        // LANDS UNTAPPED by an attack or by combat damage are Ramp, ruled
        // 2026-12-13 (Ramp.md, "Attacks and combat damage": from an attack
        // what outlasts the combat counts — several Treasures, mana that stays
        // the turn, and lands untapped). They were blanked until then, with
        // the modes under their trigger, as "spent that turn": Pip-Boy 3000's
        // "Whenever equipped creature attacks, choose one — … • Check Map —
        // Untap up to two target lands", Bumi, Unleashed's "Whenever Bumi deals
        // combat damage to a player, untap all lands you control", Sword of
        // Feast and Famine, Bear Umbra, Nature's Will. UntapsLands now reads
        // the whole card, trigger lines included.

        // …but not a SAGA CHAPTER's burst of mana, ruled 2026-09-29 ("non è
        // Ramp"): 4 of the 6 reviewed chapters that add mana are untagged
        // (Maximum Carnage, Esper Origins, Clive's Ifrit, Terra), the newest
        // among them, and Summon: G.F. Ifrit and Esper Valigarmanda went back
        // for review. A chapter that GRANTS a mana ability for good (Huatli's
        // "Creatures you control have '{T}: Add …'") is not a burst and is not
        // blanked by this — it is read by the tap rule.
        private static readonly Regex SagaChapterLine = Rx(@"^[ivx]+(?:, [ivx]+)* — [^\n]*", RegexOptions.Multiline);

        // The exact line the hand-tagging draws. Crystal Vein cracks for two and is
        // tagged; Dwarven Ruins, Ebon Stronghold, Havenwood Battleground, Ruins of
        // Trokair and Svyelunite Temple do the same thing and are not — because
        // entering tapped costs the turn the extra mana was meant to buy.
        private static readonly Regex LandEntersTapped = Rx(@"this land enters tapped\.");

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

        // THIS creature is never the victim, read 2026-10-16. Goblin Vandal's
        // "destroy target artifact defending player controls AND THIS CREATURE
        // ASSIGNS no combat damage" found its creature at the far end of the
        // sentence, in both the table's destroy rules and KillsAcrossCommas.
        // Blanked and the card asked again, so one guard serves all three.
        // Floral Spuzzem, which breaks the sentence with a full stop, never
        // had the problem.
        private static readonly Regex AndThisCreatureAssigns = Rx(
            @"and this creature assigns no combat damage");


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

        // An exile that ends when the card UNTAPS is a tapper's lock and
        // Pacify's, not Removal — read 2026-10-16 with the 10-14 reading that
        // "for as long as it remains tapped" is Pacify's (Tawnos's Coffin:
        // "When this artifact leaves the battlefield or becomes untapped,
        // return that exiled card to the battlefield"). An O-Ring that gives
        // the card back only when it LEAVES stays Removal.
        private static readonly Regex ExileEndsOnUntap = Rx(
            @"exile target [\w ,-]{0,30}creature[^\n]*?\bwhen [^.\n]*\bbecomes untapped\b[^.\n]*, return "
            + @"(?:it|that exiled card|that card)\b");

        // An O-Ring on a SAGA gives the creature back within a few turns, when
        // the Saga is sacrificed after its last chapter: Pacify ALONE, not
        // Removal, ruled 2026-10-16 ("Sì, solo Pacify") on Summon: Ixion
        // (Removal and Pacify by hand) against Trial of a Time Lord (Removal
        // alone), both corrected by name. An O-Ring on any other permanent stays
        // Removal — 23 reviewed, none tagged Pacify.
        // The same Saga that gives the creature back at a LATER CHAPTER, ruled
        // 2026-11-24 ("Come il 10-16: Pacify"): The
        // Princess Takes Flight's "I — Exile up to one target creature. … III —
        // Return the exiled card to the battlefield under its owner's control"
        // (Removal by hand since 10-08, handed back); The Measure of a Man is the
        // only other card written so. Only the exile sentence is matched, so the
        // chapters between keep what they earn.
        private const string ExileReturnedAtALaterChapter =
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature\.(?=[^\n]*(?:\n[^\n]*){0,2}\n[IV, ]+ — return the exiled card to the battlefield)";

        private static readonly Regex ExileEndsWithTheSaga = Rx(
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature[^.\n]{0,40}until this saga leaves the battlefield|"
            + ExileReturnedAtALaterChapter);

        // The later-chapter form alone is not Disenchant either, ruled 2026-11-25
        // ("Solo Pacify") on The Measure of a Man, which exiles "target nontoken
        // artifact or creature" and gives it back at III. "Until this Saga
        // leaves" stays Disenchant: Vault 13: Dweller's Journey, Disenchant by
        // hand on 2026-10-16, returns two of the exiled and puts the rest on the
        // bottom of their libraries, which is for good (measured: the whole
        // ExileEndsWithTheSaga took Disenchant from it).
        private static readonly Regex SagaGivesTheExiledBack = Rx(ExileReturnedAtALaterChapter);

        // An exile with TIME COUNTERS, "exile target creature and put two time
        // counters on it. If it doesn't have suspend, it gains suspend", is
        // Bounce and not Removal, ruled 2026-11-24 (Suspend, Bounce by hand): the
        // owner casts it again for free when the last counter comes off. Sinister
        // Concierge's "exile UP TO ONE target creature and put three time counters
        // on it" goes with it, ruled the same day ("Concierge Bounce", Removal by
        // hand since 2026-10-11); the two are the only cards worded so.
        // Blanked and the card asked again, so a card that does more keeps the tag.
        private static readonly Regex ExileWithTimeCounters = Rx(
            @"exile (?:up to one )?target (?:creature|nonland permanent) and put \w+ time counters on it");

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

        // Pacify's own version of the self-versus-other question, and the largest
        // single source of noise on the board: "this creature can't attack" is
        // DEFENDER, printed on the card, and the reminder text spells it out —
        // which is why every Wall was being proposed as pseudo-removal. So is
        // "can't attack unless defending player controls an Island". A card that
        // only restrains ITSELF neutralises nobody. 115 wrong -> 54.
        private static readonly Regex SelfCantAttack = Rx(
            @"th(?:is|e) (?:creature|permanent)[\w ']{0,30}can'?t attack|\(this creature can'?t attack\.?\)");

        private static readonly Regex OutwardCantAttack = Rx(
            @"can'?t attack or block|tap target[\w ,]*creature|\bdetain\b|target creature can'?t attack"
            + @"|creatures? (?:your opponents control|they control)[\w ']{0,20}can'?t attack");

        // A creature body does not have to arrive as a token. Earthbend turns a
        // land into one, and Nature's Revolt turns every land into one; the user
        // ruled on 2026-09-15 that anything GENERATING creatures is Tokens,
        // because a go-wide deck cares about the bodies rather than the rules
        // wording that produced them. Worth 22 recovered against 20 wrongly
        // fired — near enough a wash on total error, but recall 85.8% -> 91.6%,
        // which is the half that matters when a human confirms every proposal.
        private static readonly Regex Earthbend = Rx(@"\bearthbends?\b");

        // Read wider 2026-10-15, where the land animations were tagged 11 to 2
        // by hand: an X/X (Jolrael, Sage of the Maze — the two, reached and
        // handed back), an Aura's "enchanted land IS a 3/3" (Crackling
        // Emergence), "It becomes" after the land is named (Silvanus's
        // Invoker), and lands becoming a copy of a creature (March from Velis
        // Vel). Not an X sized by your COMMANDERS, which a cube has none of
        // (Cactus Preserve, untagged; the Lieutenant ruling of the same day).
        // A basic land TYPE is lands all the same (Ambush Commander's "Forests
        // you control are 1/1 green Elf creatures", Living Lands' "All
        // Forests"), and so are the lands of a TARGET PLAYER, who may be you
        // (Jolrael, Empress of Beasts), read 2026-12-20.
        private static readonly Regex LandsBecomeCreatures = Rx(
            @"(?:lands?|forests?|islands?|mountains?|plains|swamps?) (?:you control |target player controls )?(?:are|is|become)"
            + @"[\w ]{0,20}(?:\d+|x)/(?:\d+|x)[\w ]{0,30}creatures?(?![^.\n]*\bcommanders?\b)"
            + @"|target land you control\. it becomes an? (?:\d+|x)/(?:\d+|x)"
            + @"|lands? you control[\w ]{0,20} becomes? a copy of target creature");

        // "Its controller creates a 1/1 white Spirit" (Afterlife), "target
        // opponent creates a 1/1 green Hippo" (Phelddagrif): the body is real,
        // but it is not on your side of the table.
        //
        // Blanked SENTENCE BY SENTENCE since 2026-10-13, not asked of the
        // whole card: Oath of the Grey Host hands an opponent a Food in
        // chapter I and makes three Spirits of its own in chapter III, Eiganjo
        // Uprising makes X Samurai before each opponent gets X minus one, and
        // Blink's Clue reminder says "They create" — all three tagged, none
        // proposed while one such sentence vetoed the card.
        //
        // EACH PLAYER includes you, read 2026-10-15: every reviewed card on
        // which each player creates a creature token is tagged (Liege of the
        // Hollows, The War Games, Tombstone Stairwell, Waiting in the Weeds),
        // and the Treasures, Food and Landers each player gets are still no
        // body. And the controller of the creature just DESTROYED or EXILED
        // gets its consolation body on their side (Ovinomancer, Rapid
        // Hybridization: 14 reviewed, none tagged); "that creature's
        // controller" anywhere else may be you (Bramble Sovereign).
        //
        // YOU AND that player each create is one for you too, read 2026-10-24:
        // Master of Ceremonies' Citizens, tagged by hand; the Food, Treasures
        // and Powerstones handed over the same way (Oath of the Grey Host,
        // Bloodroot Apothecary, Thran Spider) are still no body.
        //
        // A MASS destroy or exile that hands every controller a body is "each
        // player creates" again, ruled 2026-11-28 on Rampage of the Clans ("è di
        // massa"): "destroy all artifacts and enchantments. For each permanent
        // destroyed this way, its controller creates a 3/3". It reaches The
        // Phasing of Zhalfir's chapter III and March of Souls. A TARGETED one
        // stays the victim's even with several targets (Rowan's −7, Soul of
        // Emancipation, The Curse of Fenric: 0 of 3 reviewed tagged), and so
        // does a board of ONE target player, whose bodies all go to "that
        // player" (Mogg Infestation, unreviewed).
        //
        // The controller of ANY creature, read 2026-12-20, is each player again:
        // "Whenever a nontoken creature enters, its controller creates a token
        // that's a copy" (Dual Nature) and "For each creature token on the
        // battlefield, its controller creates" (Parallel Evolution), both
        // Tokens by hand. So is the controller of the creature an Aura
        // enchants, put on your own (Druid's Call's Squirrels).
        private const string SomebodyElseCreatesWording =
            @"(?<!\byou and )(?:(?<!\b(?:destroy|exile) (?:all|each)\b[^\n]{0,80}\.\s+for each [\w ]{1,30} this way,\s)"
            + @"(?<!\b(?:whenever an? (?:nontoken )?creature enters|for each [\w ]{1,40} on the battlefield"
            + @"|whenever enchanted creature [\w ]{1,40}),\s)"
            + @"its controller|that player|each opponent|target opponent|an opponent"
            + @"|the exiled card's owner|they|opponents?)\s+(?:may have you |each )?creates?\b"
            + @"|(?<=(?:destroy|exile)[^\n]{0,120}\.\s)that (?:creature|permanent)'s controller creates\b"
            + @"|have an opponent create";

        private static readonly Regex WhatSomebodyElseCreates = Rx(
            @"[^.\n]*(?:" + SomebodyElseCreatesWording + @")[^.\n]*");

        // A trigger on EVERY player's turn or spell hands its body to "that player",
        // who is you as well: "At the beginning of each player's upkeep, that player
        // mills a card. Then they create X 1/1 Minion creature tokens" (Infernal
        // Genesis) and "Whenever a player casts a spell, that player creates X 1/1
        // Squirrel creature tokens" (Nantuko Shrine), tagged by hand on 12-10 and
        // read 2026-12-12 under the 2026-10-15 ruling that EACH PLAYER includes you.
        // Rewritten to "each player" before the somebody-else blanking is asked.
        // Counted: 2 of 2 reviewed tagged, none untagged among the creature tokens
        // (Gonti and Pain Distributor make a Treasure, no body). Not "that player" after
        // a TARGET (Relic Robber, Mogg Infestation, 0 of 2 tagged), nor after a plain
        // "whenever an opponent". Pure Reflection, Dovescape and Rite of the Raging
        // Storm, unreviewed, are reached.
        private static readonly Regex EveryPlayersOwnCreation = Rx(
            @"(?<=^(?:at the beginning of each player's|whenever a player)\b[^\n]*?)\b(?:that player|they)\b(?= creates?\b)",
            RegexOptions.Multiline);

        // Declared before BuffPatterns, which holds it, and also read by
        // EveryPumpIsBesideThePoint below.
        private static readonly Regex PumpDoubles = Rx(
            @"double (?:target creature's|that creature's|the) power|double the number of \+1/\+1 counters");

        // Declared before BuffPatterns, which holds it, and also read by
        // OnlyPumpsATribe.
        private static readonly Regex CreaturesYouControlGet = Rx(@"creatures you control get \+");

        // Hoisted out of the rule table: the beneficiary guard
        // re-walks their matches to see WHO the effect lands on.
        private static readonly Regex[] BuffPatterns =
        [
            Rx(@"gets? \+\d+/\+\d+"),
            CreaturesYouControlGet,
            // Removed 2026-11-24: every card "+N/+N until end of turn" read is
            // read by the first pattern of this array (measured: no proposal
            // moves).
            // A pump sized by X or by a count is still a pump; the rules only
            // read digits. Added to THIS array rather than OR'd in later, which
            // matters: half the cards it reaches are self-pumps ("this creature
            // gets +1/+0 for each artifact you control") and only the beneficiary
            // guard below can tell those apart. Added 2026-09-18.
            Rx(@"gets? \+[xX]/\+[xX\d]|gets? \+\d+/\+[xX]|gets? \+[xX]/\+\d|gets? \+\d+/\+\d+ for each"),
            // DOUBLE STRIKE is the one keyword that is a pump: it doubles the
            // damage, which is doubling power by another name. Ruled 2026-09-18,
            // and it is the ONLY exception — granting flying, deathtouch,
            // lifelink or even first strike is not Buff, because none of them
            // changes what the numbers are. Measured: any double-strike grant
            // scores 117, this one 107 before the five cards it disagreed with
            // were realigned to match.
            Rx(@"target [\w -]{0,25}creature[\w ' -]{0,25}gains? [\w ,]{0,30}double strike"
                // The beneficiary is a LOOKBEHIND so the subject guard reads it in
                // front of the match: "When this creature enters, creatures you
                // control gain double strike" (Terror of Mount Velus, Buff by hand)
                // matched from "creatures you control" and left the guard only the
                // trigger's "this creature", which it read as a self-pump. Ruled
                // 2026-11-24 ("doppio attacco a squadra / più creature", family 3 of
                // 3: Terror of Mount Velus, Sigarda's Vanguard, both Buff by hand).
                + @"|(?<=(?:creatures you control|equipped creature|enchanted creature))[\w ,]{0,30}(?:gains?|have|has) [\w ,]{0,30}double strike"
                // SEVERAL creatures chosen first (Sigarda's Vanguard's "choose any
                // number of creatures with different powers. Those creatures gain
                // double strike").
                + @"|\b(?:those|these) creatures gain [\w ,]{0,30}double strike"),
            // SETTING base power and toughness is the third vocabulary for
            // raising them, ruled 2026-09-21. Written narrowly: an Aura or an
            // Equipment setting the body of the thing it is attached to, or a
            // card setting somebody's base to X/X. The BARE phrase is not here
            // and was measured — of the 30 reviewed cards that say "base power
            // and toughness", only 6 are tagged, because most of them SHRINK
            // (Turn to Frog, Sorceress Queen, Humility) or animate a land. The
            // two halves split on the NUMBER, and a threshold on the number is
            // exactly the shape this project has refused before, so Sephiroth
            // and Atomic Microsizer stay misses rather than get a guessed rule.
            // NB the second alternative is written as a LOOKBEHIND so the match
            // starts after the beneficiary. The guard below reads the text in
            // FRONT of a match for its subject, and "the base power and
            // toughness OF ANOTHER TARGET CREATURE YOU CONTROL become X/X" puts
            // that subject in the middle — matching from the start of the phrase
            // leaves the guard looking at the trigger and calling it a self-buff.
            // A base that comes with DEFENDER or the loss of every ability is the
            // creature locked away, not raised: Stasis Field's 0/2 is Pacify
            // alone (2026-10-14).
            Rx(@"(?:enchanted|equipped) creature has base power and toughness(?![^.\n]*\b(?:has defender|loses all))"
                + @"|(?<=base power and toughness of [\w ,'-]{0,60})becomes? [xX]/[xX]"),
            // DOUBLING is multiplication where the rest of this tag is addition,
            // and it lands in the same place. Ruled 2026-09-21: Bulk Up doubles
            // a creature's power, Double Trouble doubles everyone's, and Seismic
            // Tutelage doubles the counters already on the enchanted creature.
            PumpDoubles,
        ];

        // The one base the bare phrase's split leaves readable: a creature YOU
        // control made bigger for the turn. Asked in Classify, only when it is
        // the whole card.
        private static readonly Regex BaseForOneOfYours = Rx(
            @"target creature you control becomes [^.\n]{0,60}with base power and toughness \d+/\d+");

        // Scale Up's form again, spelled "it has": Double Jump's "Put a flying
        // counter on target creature you control. Until end of turn, it has base
        // power and toughness 5/5." (Buff and Removal by hand, 2026-12-12). Not a
        // broad rule on "base power and toughness 5/5": the family is 4 tagged /
        // 5 untagged (Allosaurus Shepherd, Brokers Initiate, Risen Riptide, Timber
        // Paladin, Tenth District Hero are self-animations or the Elves, none of them "target creature you
        // control … until end of turn"). Double Jump is a FUSED card, whose other
        // half is a bite (Flying Kick, Removal), so the whole-card question of
        // BaseForOneOfYours is asked of the half and not of the card: see
        // FusedCard. Counted: this form is written by 1 reviewed card, tagged.
        private static readonly Regex BaseItHasForOneOfYours = Rx(
            @"target creature you control[^.\n]{0,60}\. until end of turn, it has base power and toughness \d+/\d+");

        private static readonly Regex FusedCard = Rx(@"^fuse\b", RegexOptions.Multiline);

        // …and the same for ANY target creature when the new base is BIG: a base
        // POWER of three or more is a pump for whoever it lands on, ruled
        // 2026-11-05 ("Buff se forza >= 3") on Serpentine Ambush (tagged), with
        // Suit Up (untagged 2026-10-23, its cantrip no other effect) reached.
        // A shrink stays out (Metamorphic Blast's 0/1, Eccentric Apprentice's
        // 1/1): a power under three is the creature taken down, not raised.
        // The base may be HAD rather than become, read 2026-11-12 under the same
        // ruling: Square Up's instant "Target creature has base power and
        // toughness 4/4 until end of turn" (Buff by hand), which reaches
        // Dreadful as the Storm's 5/5 and Zhalfirin Shapecraft's 4/3 (untagged
        // 2026-10-08/09, before the ruling, and handed back).
        private static readonly Regex BigBaseForAnyCreature = Rx(
            @"target creature(?: or vehicle)? becomes [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+"
            + @"|\btarget creature has base power and toughness (?:[3-9]|\d{2,})/\d+");

        // …but not when a CREATURE hands it every turn, ruled 2026-12-13 (Bases,
        // Buff.md): Omnibian's "{T}: Target creature becomes a Frog with base
        // power and toughness 3/3 until end of turn" is an extra of the body,
        // like its small repeated pump. Read as an activation cost in front of
        // the base on a creature card. Counted: 0 reviewed cards say it, and
        // Omnibian (unreviewed) is the only card in the store that does; the
        // other reviewed big bases (11 tagged) are all spells or one-shot
        // triggers.
        private static readonly Regex BaseHandedByActivation = Rx(
            @"^[^\n""]{0,60}:\s*(?:until end of turn, )?(?:up to one )?target creature(?: or vehicle)? (?:becomes|has) [^.\n]{0,60}?base power and toughness");

        // The big base said in one MODE, asked in BigBaseInAMode.
        private static readonly Regex BigBaseSaidInAMode = Rx(
            @"^\s*•[^\n]*\btarget creature(?: you control)? (?:has|becomes [^.\n]{0,60}with) base power and toughness (?:[3-9]|\d{2,})/\d+",
            RegexOptions.Multiline);

        // A creature that fills itself with +1/+1 counters again and again and
        // moves them onto other creatures hands out counters every turn, ruled
        // Buff 2026-12-20: Forgotten Ancient's counter at every spell, moved at
        // upkeep, and Tester of the Tangential's increment, moved at combat. A
        // fixed stock moved away stays out (Steel Dromedary's two counters,
        // Scrounging Bandar's). Asked late in Classify, because the pump
        // reading blanks the refill as a pump on itself.
        private static readonly Regex MovesCountersItRefills = Rx(
            @"(?:^increment\b|whenever [^\n]*put an? \+1/\+1 counter on this creature)[\s\S]*"
            + @"\bmove (?:any number of|x) \+1/\+1 counters from this creature onto (?:other|another target) creatures?",
            RegexOptions.Multiline);

        // The counters a card puts on what it has just ANIMATED are that body's
        // size, not a pump, read 2026-11-12: Rise and Shine's "becomes a 0/0
        // artifact creature. Put four +1/+1 counters on each artifact that
        // became a creature this way" is Tokens alone by hand, as are the three
        // other reviewed cards that animate a 0/0 and fill it with counters
        // (Animating Faerie, Emergent Sequence, Workshop Elders; 0 of 4 Buff).
        private static readonly Regex CountersOnWhatItAnimated = Rx(
            @"becomes? an? 0/0 [\w ]{0,30}creature[^\n]{0,80}?\bput \w+ \+1/\+1 counters? on (?:each [\w ]{0,30}that became a creature this way|it|that \w+)");

        // A +1/+1 COUNTER is Buff, ruled 2026-09-15: it is the second vocabulary
        // for raising power and toughness. What ONE counter is worth is the size
        // question of 2026-09-25 (see PumpCounts): a single counter as a one-shot
        // counts only on a spell that is only the pump (Honor), while one put
        // again and again on another creature is an engine (Galadriel).
        // See OnlyPumpsInsideQuotes.
        private static readonly Regex Quoted = Rx("\"[^\"\\n]*\"");
        private static readonly Regex PumpInsideQuotes = Rx("\"[^\"\\n]{0,120}gets? \\+[\\dXx]");

        // A pump in quotes HANDED TO the creature you equip or enchant, or to
        // your team, is the card's own pump with one step in between: the
        // creature carries it and pumps itself (2026-10-14, four reviewed cards
        // to one — Idolized, Well Rested, Conformer Shuriken and Astrologian's
        // Planisphere tagged, Red Mage's Rapier handed back to agree; Tale of
        // Katara and Toph is the team form). A token's quoted pump stays the
        // token's: no token is equipped or enchanted as it is made.
        // An enchanted LAND's "{T}: Target creature gets +2/+2 until end of
        // turn" is Buff as well, ruled 2026-10-16 ("Buff a entrambe") on Mystic
        // Might and Forbidden Lore. That OVERTURNS the 2026-09-21 reading, which
        // took Forbidden Lore as the quoted-target case and kept it untagged:
        // the land is yours and pumps every turn, like the Aura's own pump.
        // Read 2026-11-05, the same ruling for two more hands the team's pump
        // comes through: a BACKGROUND's "Commander creatures you own have
        // \"This creature gets +X/+0…\"" (Criminal Past, tagged by hand
        // 2026-11-03 beside Hardy Outlander and Master Chef, which were
        // already read through their own pumps) and an EMBLEM that pumps the
        // team (Ellywick Tumblestrum's −7, tagged 2026-11-05): the emblem is
        // the permanent anthem, the player carrying it what the equipped
        // creature is above. A tribe's emblem is no part of it (Kaito's
        // Ninjas, Invasion of New Phyrexia's Knights): "creatures you
        // control" is what the emblem has to say.
        private static readonly Regex GrantsAQuotedPump = Rx(
            // A keyword may stand between the verb and the quote (Eternal
            // Thirst's "has lifelink and", read 2026-12-23).
            @"(?:(?:enchanted|equipped) creature|creatures you control) (?:[^.""\n]{0,60}\band )?(?:has|have|gains?) (?:[^.""\n]{0,60}\band )?"
            + @"""[^""\n]*(?:gets? \+[\dXx]|\+1/\+1 counters? on (?:this creature|it)\b)"
            + @"|enchanted land (?:has|gains?) ""[^""\n]*\btarget creature gets? \+[\dXx]"
            // A Background hands the commander ONE pump that counts: the static
            // "This creature gets +X/+0" (Criminal Past). Its other quoted hands
            // stay the commander's own business: a counter on itself (Agent of
            // the Shadow Thieves, Clan Crafter) and a pump that begins with a
            // trigger (Tavern Brawler's upkeep, Haunted One's tap) are no anthem.
            + @"|commander creatures you own (?:has|have|gains?) (?:[^.""\n]{0,60}\band )?""this creature gets? \+[\dXx]"
            + @"|emblem with ""creatures you control [^.""\n]{0,80}?\bgets? \+[\dXx]");

        // Reminder text, and the three rulings of 2026-09-21 that read it. A
        // pump printed inside PARENTHESES is explaining a keyword, not doing
        // anything: rampage, melee and prowess all say "it gets +N/+N" in their
        // reminder and none of the four cards carrying one is tagged Buff
        // (Gabriel Angelfire, Depthshaker Titan, Aligned Heart, Otterball
        // Antics).
        private static readonly Regex Parenthetical = Rx(@"\([^)\n]*\)");

        // An AURA that pumps the creature it just stole or reanimated is paying
        // for that creature, not buffing one of yours: Dance of the Dead gives
        // +1/+1 and takes the untap step away, Binding Grasp gives +0/+1 and
        // takes the creature. The pump is the contour of the effect.
        // A new BASE on the creature it took is the same contour, and usually a
        // shrink: Coerced to Kill steals and makes it a 1/1 deathtouch Assassin.
        private static readonly Regex PumpsWhatItTook = Rx(
            @"enchanted creature gets \+[\dXx]+/\+[\dXx]+|enchanted creature has base power and toughness");

        private static readonly Regex TookThatCreature = Rx(
            @"you control enchanted creature|put enchanted creature card onto the battlefield"
            + @"|enchant creature card in a graveyard|gain control of enchanted creature");

        // And a pump bundled with an ANSWER or a SHIELD is a rider on that, not
        // a Buff of its own. Ruled 2026-09-21, the same reading the damage rider
        // on a removal spell got the day before: Gurmag Rakshasa shrinks one of
        // theirs and pumps one of yours, Magic Damper and Octopus Form pump and
        // grant hexproof, Rhino's Rampage pumps and fights. Asked of the LINE,
        // so a card that pumps on one ability and kills on another keeps both.
        private static readonly Regex AnswerOrShieldOnTheSameLine = Rx(
            // "OTHERWISE, IT GETS -1/-2" is the same creature under a condition,
            // not a second victim: Phyrexian Boon and Tahngarth's Rage pump or
            // shrink the one thing they enchant and are hand-tagged both Removal
            // and Buff, so the shrink must not blank the pump beside it.
            @"(?<!otherwise, it )gets? -[\dXx]+/-[\dXx]|\bfights?\b|prevent all (?:combat )?damage");

        private static readonly Regex CounterOnSomebodyElse = Rx(
            // Widened 2026-09-21 under the human's ruling on counters — "i put
            // se il target non è se stesso sì". Four wordings were unreadable:
            // the count can be spelled out between the counter and its
            // destination ("put a number of +1/+1 counters EQUAL TO JENOVA'S
            // POWER on up to one other target creature"), the counter need not
            // be a +1/+1 (Living Armor puts +0/+1), the destination can be the
            // enchanted or the just-named creature (Sadistic Glee, Sphere Grid),
            // and a card can hand the counter over at ENTRY rather than put it
            // (Thunderous Velocipede, Tromell). The last is restricted to OTHER
            // creatures, because "this creature enters with an additional +1/+1
            // counter" is the self-pump this tag has always refused.
            // The keyword counters beside it can be joined by "and" alone (Guide
            // of Souls' "two +1/+1 counters and a flying counter on target",
            // 2026-10-16).
            // Not the counters a TRIGGER waits for: Omarthis's "whenever you put
            // one or more +1/+1 counters on another colorless creature" pays
            // Omarthis, and the human took Buff off it on 2026-10-29 (read
            // 10-30; 0 of 4 reviewed with Earth Kingdom General, Stocking the
            // Pantry and Terrasymbiosis).
            @"(?<!\bwhenever you put (?:one or more|a|an) )"
            + @"\+[\dX]+/\+[\dX]+ counters?(?:,? (?:and )?an? [\w ]{0,20}counter,?(?: and an? [\w ]{0,20}counter)?)?"
            + @" ?(?:equal to [\w' ]{0,30} )?on "
            + @"(?:target|another|each|up to|one or more|enchanted)"
            // "That creature" when it is the one just CAST (Communal Brewing,
            // Yuna) — not the one a reanimation spell brought back (Necromantic
            // Summons), which is the contour of the reanimation.
            + @"|(?:(?:each other|other|another) [\w ,'-]{0,40}|\bcast\b[^\n]{0,120}that creature )enters? with "
            + @"(?:an additional|\w+ additional) \+1/\+1 counter"
            // The Aura's counter on the creature it enchants (Ordeal of Erebos).
            + @"|\benchanted creature attacks, put an? \+1/\+1 counter on it\b"
            + @"|distribute [\w ]{0,20}\+1/\+1 counters"
            // "Support X" as readily as "support 2" — Blitzball Stadium says the
            // X form, and once reminder text stopped vouching for a pump
            // (2026-09-21) the keyword itself is all that is left to read.
            + @"|\bsupport [\dxX]"
            // SCAVENGE handed to a whole graveyard (Young Deathclaws) is a
            // counter engine the human tagged Buff on 2026-09-25; only the
            // GRANT is here, because a creature's own scavenge is one use.
            + @"|\b(?:has|have) scavenge\b"
            // "On A creature you control" is the same counter without a target
            // (Season of Gathering), written as an effect and not a trigger.
            + @"|\bput (?:a|an|one|two|three) \+1/\+1 counters? on a creature you control"
            // An ACTIVATION that names its target and then puts the counter
            // "on it", read 2026-11-12 on Tyrite Sanctum ("{2}, {T}: Target
            // legendary creature becomes a God in addition to its other types.
            // Put a +1/+1 counter on it", Buff by hand, the one reviewed card
            // written so): the repeated counter of 2026-09-25.
            + @"|(?m:^)[^\n:]{1,40}: target [\w ]{0,30}creature[^.\n]{0,60}\. put an? \+1/\+1 counter on it\b"
            // Seven more wordings read 2026-10-14, every one a counter the
            // human had tagged: a count spelled as a NUMBER OF (Arwen, Weaver of
            // Hope), a player CHOSEN to put them (Gluntch), the creature that
            // just entered called "it" (Tribute to the World Tree), each of two
            // targets called "it" (Jared Carthalion), BOLSTER (Sandsteppe War
            // Riders), RIOT handed to the team (Uncivil Unrest) and MENTOR,
            // whose counter is only ever written in its reminder (Iroh, Dragon
            // of the West; Ordruun Mentor). Mentor is the repeated small counter
            // ruled Buff the same day; Danny Pink and Tributary Instructor were
            // handed back with it.
            + @"|\ba number of additional \+1/\+1 counters"
            + @"|choose a player\. they put (?:a|an|one|two|three) \+1/\+1 counters? on a creature they control"
            // Widened 2026-10-16 from "enters" to any trigger of the creature
            // and to "that creature" (Sphere Grid and Experimental Lab count the
            // creature that connected, both tagged by hand), and joined by the
            // creature named in the sentence before (The Aetherspark's "target
            // creature you control. Put a +1/+1 counter on that creature").
            // "You control" may be missing: Anointer of Valor pays {3} for a
            // counter on ANY attacking creature (tagged 2026-10-20). A token is
            // still a tribe (Securitron Squadron, untagged). "Either of those
            // creatures" is the pair the trigger before named (Love on the
            // Battlefield's two attackers, read 2026-12-20).
            + @"|whenever (?:(?:a|another) (?:nontoken )?creature(?! token)(?: you control)?|either of those creatures) [^\n]{0,80}put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            // The creature CHOSEN in the sentence before, mill or keyword
            // counters in between (Dig Deep, Elspeth Resplendent's +1, both
            // tagged 2026-10-16/23).
            + @"|\bchoose (?:up to one )?target creature(?: you control)?\. [^\n]{0,60}?\+1/\+1 counters?[^.\n]{0,100} on (?:it|that creature)\b"
            // The EQUIPPED creature, like the enchanted one, and "it" after its
            // own trigger (Lost Jitte's mode, Greatsword of Tyr's attack).
            + @"|\+1/\+1 counters? on equipped creature\b"
            + @"|\bequipped creature [^.\n]{0,40}, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            // Not the creature an opponent has just been handed (Jon Irenicus).
            + @"|(?<!control of (?:up to one )?)target creature you control\. put (?:a|an|one|two|three) \+1/\+1 counters? on (?:it|that creature)\b"
            + @"|for each of them, put [\w ]{0,20}\+1/\+1 counters? on it\b"
            + @"|\bbolster (?:\d|x)\b"
            + @"|\b(?:have|has) riot\b"
            + @"|(?:^|\n|, )mentor\b"
            // MOVING a counter off an artifact or an enchantment onto a creature
            // is the counter arriving, ruled Buff 2026-10-14 (Explorer's Cache,
            // Agent's Toolkit; Costume Closet and Afiya Grove handed back). Only
            // off THIS card: Tidus moves one between two of your creatures,
            // which adds nothing to the board.
            + @"|\bmove (?:a|an|one) (?:\+1/\+1 )?counters? from this (?:artifact|enchantment) onto"
            // REINFORCE, whose counters are only ever written in its reminder
            // like mentor's (Fowl Strike, tagged 2026-09-23).
            + @"|\breinforce (?:[2-9]|x)\b"
            // Its own counters COPIED onto the creature that enters (Denry Klin,
            // tagged 2026-10-27, read 10-30; the only card that says it).
            + @"|\bput the same number of each kind of counter on (?:that creature|it)\b");

        // DOUBLE STRIKE handed to another creature in three wordings the
        // subject gate cannot read, all tagged by hand (2026-10-16): the
        // creature named in the sentence before and then called "it" (Kayla's
        // Command), a mode of the equipped creature's attack trigger (The Spear
        // of Leonidas's "• Bull Rush — It gains double strike"), and the team's
        // list of keywords (Bleeding Effect's "The same is true for first
        // strike, double strike, …").
        private static readonly Regex DoubleStrikeForAnother = Rx(
            @"(?:target|a|another) creature you control\. (?:it|that creature) gains [\w ,]{0,30}double strike"
            + @"|(?:equipped|enchanted) creature attacks\b[^\n]*(?:\n•[^\n]*){0,4}?(?:\n• (?:[^—\n]{1,30}— )?|, )it gains [\w ,]{0,30}double strike"
            + @"|creatures you control gain [^.\n]{0,80}\. the same is true for [\w ,]{0,80}double strike");

        // A +N/-M is Buff only on YOUR creatures, ruled 2026-10-16 ("Solo sulle
        // tue creature"): Ashnod's Battle Gear's "target creature you control
        // gets +2/-2" is tagged, an Aura's +N/-M is not (Grave Servitude, which
        // can kill an X/1 of theirs, is Removal). Tourach's Gate's attackers
        // already were. An EQUIPMENT goes only on your creatures, so its +N/-M
        // is Buff, ruled 2026-11-13 (Barbed Batterfist's +1/-1, named).
        private static readonly Regex PlusMinusOnYours = Rx(@"\b(?:creatures? you control|equipped creature) gets? \+[1-9]\d*/-[1-9]\d*");

        // Same question Buff always asks, in the one place this wording can point
        // the wrong way: a counter on THEIR creatures helps them, not you.
        // Read 2026-12-12: the creature the
        // DEFENDING PLAYER chooses is theirs, not yours (Erithizon's "put a +1/+1
        // counter on target creature of defending player's choice", untagged by
        // hand after a Buff proposal, 0 of 1; the only card written so).
        private static readonly Regex CounterForAnOpponent = Rx(
            @"\+1/\+1 counters? on [\w ]{0,30}(?:each |an |target )?opponent"
            + @"|\+1/\+1 counters? on target creature of defending player's choice");

        // The Aura that pumps its creature either way, read 2026-12-12:
        // Pemmin's Aura's "{1}: Enchanted creature gets +1/-1 or -1/+1 until end of
        // turn" (Buff and Removal by hand, the one card written so). The Aura's
        // +N/-M alone stays out (Grave Servitude, Removal alone, 2026-10-16): it
        // can only kill; this one's controller picks the direction every time,
        // like the Equipment's +1/-1 of 2026-11-13. Endling's own "{1}: This
        // creature gets +1/-1 or -1/+1" is a self-pump, untagged, and is not read
        // here (the subject is the enchanted creature).
        private static readonly Regex PlusMinusEitherWayOnTheEnchanted = Rx(
            @"enchanted creature gets \+[1-9]\d*/-[1-9]\d* or -[1-9]\d*/\+[1-9]\d*");

        // A counter that MAKES another creature a big base, read 2026-12-12:
        // Sauron, Dino Devotee's "Put a saurian counter on another target
        // creature. It's a green Dinosaur with base power and toughness 5/5 for as
        // long as it has a saurian counter on it" (Buff by hand, the one card
        // written so, on enters and attacks). A base of three or more is the
        // 2026-11-05 ruling's, here written as the counter's.
        private static readonly Regex CounterMakesABigBase = Rx(
            @"put an? [\w-]+ counter on (?:another )?target creature\. it's an? [^.\n]{0,60}with base power and toughness (?:[3-9]|\d{2,})/\d+");

        // A pump restricted to one creature TYPE is not Buff, ruled 2026-09-15:
        // "Minotaur creatures get +1/+0" helps a Minotaur deck, and this cube has
        // none, so the tag would promise a payoff the card cannot deliver. A
        // COLOUR is not a tribe — Crusade and Bad Moon keep the tag; COLORLESS is,
        // ruled 2026-09-25, and is read at the end of TribalPump — and neither
        // is a state, which is why Castle's "untapped creatures you control" and
        // Weakstone's "attacking creatures" stay in.
        //
        // The test is capitalisation, because oracle text capitalises a creature
        // type and nothing else in this slot, minus the English words that can
        // stand there. Scored against a version built from every creature subtype
        // in the Scryfall bulk: this one agrees everywhere and does better on the
        // irregular plurals the type list cannot form (Elves, Allies).
        // NB a CARD TYPE opening the clause is capitalised too, so "Artifact
        // creatures you control get +2/+2" (Urza, Prince of Kroog, Tempered
        // Steel) and "Land creatures you control" (Blossoming Tortoise) read as
        // a tribe, while "Other artifact creatures you control get" (7 of 7
        // reviewed tagged) does not. Ruled 2026-12-13 ("A CARD TYPE is no tribe
        // either: an anthem for artifact, enchantment or land creatures is Buff
        // like the team's, however it is written", Buff.md) and read here, in
        // NotATribe: Artifact, Enchantment and Land are no tribe, whatever
        // their place in the clause. Measured: 7 reviewed cards gain Buff, all
        // 7 untagged by hand before the ruling: the five it names (Urza, Prince
        // of Kroog, Class-4 Tactical Cube, The Best of Both Worlds, Blossoming
        // Tortoise, Toph, Greatest Earthbender) and two it does not
        // (Artificer's Dragon's "{R}: Artifact creatures you control get +1/+0
        // until end of turn", Supplementation Node's quoted counter). Seven
        // unreviewed cards gain it too: Tempered Steel and six Borg.
        // A STATE may stand in front of the tribe without making it any less
        // one: Gornog's "Attacking Warriors you control get +X/+0" pumps
        // Warriors. Ruled not Buff 2026-09-25. The state alone is still not a
        // tribe — Weakstone's "attacking creatures" keeps the tag, because
        // NotATribe refuses the word when it is the only one there.
        private const string StateBeforeATribe = @"(?:[Aa]ttacking |[Bb]locking |[Uu]ntapped |[Tt]apped )?";

        private const string NotATribe =
            @"(?!(?:All|Each|Other|Those|These|Target|Attacking|Blocking|Untapped|Tapped|Enchanted|Equipped"
            + @"|Then|When|Whenever|If|And|But|Your|Their|Creature|Permanent|Token|Legendary|Multicolored"
            + @"|Colorless|White|Blue|Black|Red|Green|Artifact|Enchantment|Land|Non[\w-]*)s?\b)";

        // NB case-SENSITIVE, unlike everything else here. The clause openers were
        // widened on 2026-09-17: a lord can sit behind an activation cost
        // ("{T}: Other Faerie creatures get +2/+0") or inside a condition ("As
        // long as enchanted land is a basic Mountain, Goblin creatures get
        // +1/+2"), and the word "creatures" is optional — Lord of Atlantis says
        // "Other Merfolk get +1/+1".
        // An ABILITY WORD's dash opens a clause too, read 2026-11-12 on
        // Scuttletide's "Delirium — Crabs you control get +1/+1" (Tokens alone
        // by hand: the Crabs are the tokens it makes, the tribe of 2026-09-25).
        private const string ClauseStart = @"(?:^|\n|\. |: |, |— )";

        private static readonly Regex TribalPump = new(
            ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? (?:you control )?(?:get|have)\b"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? (?:you control )?(?:get|have)\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+ creature gets"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe + @"[A-Z][\w']+s? creatures? get \+"
            // More ways a card names a tribe, found 2026-09-21 when the human
            // ruled that a lord is never this tag: several types can be listed
            // (The Swarmweaver's "Insects and Spiders", Spider-Ham's eighteen),
            // or the "tribe" can be one card NAME (Rohgahh's Kobolds of Kher
            // Keep, Gary Clone's other Gary Clones). A type CHOSEN as the card
            // enters (Patchwork Banner) was one of them until 2026-10-30, when
            // the human ruled a chosen type no tribe in any tag ("Se scegli tu
            // il tipo quando gioco la carta è diverso da un tribale fisso"): its
            // anthem is Buff like any other, as Lifecraft Engine and Shared
            // Triumph already were.
            // NB every letter of these is case-SENSITIVE like the rest of this
            // pattern, so the leading noun needs both spellings: the phrase is
            // capitalised when it opens a line and lower-case mid-sentence.
            + @"|[Cc]reatures? you control named [\w' ,-]{1,40} gets? \+"
            + @"|each creature you control named [\w' ,-]{1,40} gets? \+"
            // …and the tribe as a clause after the noun (Skeleton Crew's "each
            // other creature you control that's a Skeleton or Pirate gets
            // +1/+1"), which the human took off Buff on 2026-10-06.
            + @"|[Cc]reatures? you control that's an? " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)* gets? \+"
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?" + StateBeforeATribe + NotATribe
            + @"[A-Z][\w']+s?(?:, [A-Z][\w']+s?){0,20},? and [A-Z][\w']+s?(?: creatures?)? you control (?:get|have)\b"
            // Three more read 2026-10-14: the list with "creatures" after it
            // (Silver-Fur Master's "Ninja and Rogue creatures"), "each Rat you
            // control gets" mid-sentence (Ogre Chitterlord), and the counter on
            // a tribe written without "you control" or with "or" (Treebeard's
            // "target Halfling or Treefolk", The War Games' "each Warrior
            // creature").
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ you control gets\b"
            // …and the counter a tribe's SPELL enters with (Torgal's first
            // Human each turn, Jade Orb's Dragons).
            + @"|cast (?:a|an|your first) " + NotATribe + @"[A-Z][\w']+ creature spell[^.\n]{0,60}enters with\b"
            // …and the counter only a creature OF the tribe gets (Aunt May's
            // "if it's a Spider, put a +1/+1 counter on it"), and the bigger
            // count only the tribe gets INSTEAD (Wakandan Royal Guard's "If that
            // creature is another Hero, put two +1/+1 counters on it instead",
            // read 2026-11-13: its one counter on entry is what is judged).
            + @"|[Ii]f (?:it's|(?:that creature|it) is) (?:an?|another) " + NotATribe + @"[A-Z][\w']+, put [\w ]{0,20}\+1/\+1 counters? on it\b(?: instead)?"
            // …and the pump only (Goatnap's "if that creature is a Goat, it also
            // gets +3/+0"), read 2026-10-27.
            + @"|[Ii]f (?:that creature|it) is an? " + NotATribe + @"[A-Z][\w']+, it (?:also )?gets \+"
            // The same lord in the two other vocabularies, ruled not Buff when
            // the human re-reviewed 2024 on 2026-09-25: COUNTERS on a tribe
            // (Camellia's "a +1/+1 counter on each other Squirrel you control",
            // Kastral's Birds, Sophia's Dogs, Good King Mog's "two … on each
            // other Moogle"), a counter the tribe ENTERS with (Slinza's Beasts,
            // Dragonstorm Globe's Dragons), and a TARGET that must belong to
            // the tribe (Inside Source's "target Detective you control gets",
            // Rockface Village's "target Lizard, Mouse, Otter, or Raccoon").
            // A hyphen may stand in the type (Autonomous Assembler's "target
            // Assembly-Worker you control"), and two more shapes were read
            // 2026-10-27: the tribe as a clause after "each creature you
            // control" (Kibo's "that's an Ape or a Monkey") and the counters
            // distributed among a plural tribe (Numa's "target Elves").
            // A count may follow the tribe (Go-Shintai of Boundless Vigor's
            // "target Shrine for each Shrine you control", untagged 2026-10-29,
            // read 10-30; a counter on "target" and a capitalised type is 0 of
            // 11 reviewed Buff).
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?" + NotATribe
            + @"[A-Z][\w'-]+s?(?: or [A-Z][\w'-]+s?)?(?: creatures?)?(?: you control\b|(?=[.,])|(?= for each\b))"
            + @"|\+1/\+1 counters? on each (?:other )?creature you control that's an? " + NotATribe
            + @"[A-Z][\w']+(?:,? or (?:an? )?[A-Z][\w']+)*"
            + @"|\+1/\+1 counters among (?:any number of |up to \w+ )?target " + NotATribe + @"[A-Z][\w']+\b"
            + @"|" + ClauseStart + @"[Ee]ach (?:other )?" + NotATribe + @"[A-Z][\w']+ (?:creature )?you control enters? with\b"
            + @"|[Tt]arget " + NotATribe + @"[A-Z][\w']+(?:, [A-Z][\w']+)*,?(?: or [A-Z][\w']+)? you control gets\b"
            // And TOKENS are a tribe by another name, ruled the same day: a
            // pump only tokens get is a payoff for the go-wide deck, already
            // named by Tokens (Hildibrand's "creature tokens you control get
            // +1/+1", Sandstorm Salvager's counter "on each creature token you
            // control").
            + @"|[Cc]reature tokens you control (?:get|have)\b"
            + @"|\+1/\+1 counters? on each (?:creature )?token you control\b"
            // DOUBLING a tribe's power is a pump restricted to one creature
            // type like any other (2026-09-15, Buff.md): Thrakkus the
            // Butcher's "double the power of each Dragon you control" is
            // untagged by hand (2026-11-03), where Double Trouble's "each
            // creature you control" stays Buff. Read 2026-11-05; the type is
            // printed on Thrakkus, so the 2026-10-30 chosen-type exception
            // does not apply.
            + @"|\bdouble the power of each " + NotATribe + @"[A-Z][\w']+(?: or [A-Z][\w']+)? you control\b"
            // COLORLESS is the one colour that IS a tribe — the Eldrazi deck's
            // word for itself. Ruled 2026-09-25 on Kozilek, the Broken Reality
            // ("other colorless creatures you control get +3/+2"), which took
            // It That Heralds the End's older Buff with it. Crusade and Bad
            // Moon's colours still are not.
            + @"|" + ClauseStart + @"(?:[Aa]ll |[Oo]ther |[Ee]ach )?(?:other )?[Cc]olorless creatures? (?:you control )?(?:gets?|have|has|enters? with)\b"
            + @"|\+1/\+1 counters? on (?:each |target |up to one target |another target )(?:other )?colorless creatures?\b"
            + @"|[Tt]arget colorless creature (?:you control )?gets\b",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // PHASING OUT is both tags at once, ruled 2026-09-22: "puoi usarlo sia
        // sull'opponent per prendere tempo che su di te per salvare qualcosa".
        // The permanent has to be a CREATURE — Vision Charm phases an artifact
        // and is Mill and Protection — and an O-RING phase-out that lasts until
        // the enchantment leaves is Removal instead (Oubliette; a nonland
        // permanent so, The Phasing of Zhalfir, is RemovePermanent since
        // 2026-11-08): a phasing that lasts as long as the card does, settled in
        // Removal.md and read in the Removal table; the "until" look-ahead
        // below keeps it out of this tag. (Until 2026-10-14 this read "no
        // ruling yet".)
        //
        // DECLARED HERE, above ProtectionPatterns, and that placement is load
        // bearing: field initialisers run in textual order within a file, so a
        // pattern array that reads this one further down the file is built from
        // a null. The same hazard the static constructor in the Rules file
        // exists to avoid, and it threw the moment it was written the other way
        // round.
        private static readonly Regex PhasesSomethingOut = Rx(
            @"target [\w ,]{0,35}creature[\w ,]{0,25} phases out(?![^\n]{0,20}until)"
            // …and target creatures in the PLURAL with no controller named,
            // ruled 2026-10-25 on March of Swirling Mist ("Up to X target
            // creatures phase out"), given Pacify by hand beside its
            // Protection: 1 of 1 reviewed, no unreviewed card. Not the plural
            // YOU CONTROL (Gallifrey Falls // No More, Guardian of Faith), a
            // save of your own that PhasesOthersOut reads for Protection alone.
            // …the same plural when creatures are one of several types, read
            // 2026-11-05: Spectral Adversary's "up to that many other target
            // artifacts, creatures, and/or enchantments phase out", Pacify and
            // Protection by hand (2 of 2 with March of Swirling Mist; the
            // others written with a plural list — Clever Concealment, Gallifrey
            // Falls, Vronos — name "you control" and are the save of your own).
            // It replaces the bare "target creatures phase out" alternative that
            // stood here, which it reads whole (a pattern that matches the old
            // one's every wording would only contradict it if kept beside it).
            + @"|\btarget (?:\w+s, )*creatures(?:,? (?:and/or|or|and) \w+)? phase out(?![^\n]{0,20}until)");

        // A target creature (or planeswalker) only an OPPONENT controls phased
        // out takes their time and saves nothing of yours, read 2026-11-12 on
        // Divine Smite ("Target creature or planeswalker an opponent controls
        // phases out", Removal and Pacify by hand, no Protection): the mirror
        // of the target YOU CONTROL, which is Protection alone. Pacify reads
        // it; the Protection block blanks it before asking PhasesSomethingOut
        // (Sapphire Charm's "target creature an opponent controls phases out",
        // Protection and Pacify by hand on 2026-09-08 before the 09-22 ruling,
        // loses Protection and is handed back).
        private static readonly Regex PhasesTheirsOut = Rx(
            @"target [\w ,]{0,35}creature(?: or planeswalker)? (?:an opponent controls|you don't control) phases out(?![^\n]{0,20}until)");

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

        // A shield handed to ONE TRIBE — or to TOKENS, which the Buff ruling of
        // 2026-09-21 calls a tribe by another name — belongs to that deck's
        // payoff and not to this tag: Basri's Cats, Azlask's Scions and Spawns,
        // Ainok Strike Leader's creature tokens, Goblin Wizard's "target
        // Goblin". None of the four is tagged. Case-SENSITIVE like TribalPump,
        // and neither a CARD TYPE opening the sentence ("Artifacts you control
        // gain hexproof") nor a PRONOUN ("It gains indestructible" — Lightfoot
        // Technique) is a tribe.
        private const string NotACardType =
            @"(?!(?:Artifact|Land|Planeswalker|Enchantment|Battle|It|They|This|That|He|She|You)s?\b)";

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

        // RULED 2026-11-12 ("Solo Protection"): what died THIS TURN brought back
        // from your graveyard by a card you HOLD UP is a save after the fact and
        // nothing else — not Reanimate, though it returns to the battlefield.
        // Brought Back, Othelm, Gerrard's Hourglass Pendant and Salvager of Ruin
        // were Protection alone by hand; Revivify (Reanimate and Protection, 11-11)
        // is reached and handed back, and Faith's Reward, proposed both, loses
        // Reanimate. A TRIGGER is not held up, so it stays Reanimate: Gerrard,
        // Weatherlight Hero's "When Gerrard dies" and Moira, Urborg Haunt's
        // "Whenever Moira deals combat damage" (the line starts with when,
        // whenever or at). Nor are the cards in ANOTHER graveyard put under your
        // control (Thrilling Encore, Grim Return: "your
        // graveyard" is not in their line). Blanked for Reanimate's re-ask: the
        // line, and, on a card that has one, a line returning "those cards",
        // "them" or "it" to the battlefield (Revivify's 15-20 row).
        private static readonly Regex HeldUpUndoOfThisTurn = Rx(
            @"^(?!(?:when|whenever|at)\b)[^\n]*\bin your graveyard that (?:was|were) put there from the battlefield this turn\b[^\n]*",
            RegexOptions.Multiline);

        private static readonly Regex ThoseCardsBackToTheBattlefield = Rx(
            @"^[^\n]*\breturn (?:those cards|them|it|that card)\b[^\n]*\bto the battlefield\b[^\n]*",
            RegexOptions.Multiline);

        private static string WithoutHeldUpUndo(string text) =>
            HeldUpUndoOfThisTurn.IsMatch(text)
                ? ThoseCardsBackToTheBattlefield.Replace(HeldUpUndoOfThisTurn.Replace(text, " "), " ")
                : text;

        // Three returns to hand that answer nobody, found 2026-09-29, each
        // untagged on every reviewed card: a permanent YOU CONTROL or own (0 of
        // 7 — Exosuit Savior, Stickytongue Sentinel, Essence Reliquary, the
        // Auras on Scarab of the Unseen's own permanent; saving it in response is
        // Protection's, Sunpearl Kirin), a LAND (0 of 5 — Active Volcano and
        // Flash Flood's "return target Island", which the human tags
        // RemovePermanent alone, as Omen of Fire's every Island), and a card
        // EXILED WITH the card coming back (Nyla), which is no permanent at all.
        // The "you control" must sit between the verb and the hand, so "return
        // target creature to its owner's hand, then return a land you control"
        // still bounces the first; and the clause must not ALSO name one of
        // theirs ("target permanent you control and target permanent you DON'T
        // control" — Aether Tradewinds) nor be about the AURAS you own on it
        // (Word of Undoing). Measured over the broad reading: 3 of 31 reviewed
        // cards that return your own permanent are tagged, and those three are
        // taken to the human as probable slips. Blanked and the Bounce patterns
        // asked again.
        // Two more read 2026-11-08 under the definition (a PERMANENT goes back,
        // docs/ontology/Bounce.md): every card exiled with the card, "return ALL
        // cards exiled with" (Bag of Holding, untagged by hand; Asmodeus,
        // Northampton Farm), and a CARD from a graveyard (Disturbing Plot, Pulse
        // of Murasa, Saprazzan Bailiff: Regrowth, not this; 10 proposed, none
        // reviewed). "All creatures ON THE BATTLEFIELD and all creature cards in
        // graveyards" (Soulquake) still returns the board.
        private static readonly Regex NotAnAnswerToHand = Rx(
            @"\breturn (?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?|auras? you (?:control|own))[^.\n]){0,60}"
            + @"\byou (?:control|own)\b"
            + @"(?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?)[^.\n]){0,60}to (?:its|their) owners?'?s? hands?"
            + @"|\breturn target (?:island|swamp|mountain|forest|plains|land)\b[^.\n]*"
            + @"|\breturn (?:target|all|each other) cards? exiled with[^.\n]*"
            + @"|\breturn (?:(?!battlefield)[^.\n]){0,50}?\bcards? (?:from|in) [^.\n]{0,30}?graveyards?[^.\n]{0,20}?to (?:its|their) owners?'?s? hands?"
            // …and a SPELL the owner puts back in the library is a counter, ruled
            // 2026-11-24 (Subtlety, Counter by hand): "choose up to one target
            // creature spell or planeswalker spell. Its owner puts it on their
            // choice of the top or bottom". Aether Gust's "target spell or
            // PERMANENT that's red or green" can be a permanent and stays Bounce.
            + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it[^.\n]*");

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

        // Pacify split in two so the guard below can tell the shapes apart. An
        // untap lock is the one Pacify wording a card routinely aims at ITSELF —
        // Basalt Monolith, Mana Vault and Time Vault all read "this artifact
        // doesn't untap during your untap step", which is a price they pay, not a
        // lock on anybody. Everything in PacifyOutward names a victim by
        // construction and needs no such check.
        // The PLURAL was missing, and with it the whole classic lock: "CreatureS
        // don't untap during their controllerS' untap steps" is how Meekstone,
        // Marble Titan, Mudslide, Dream Tides, Magnetic Mountain, Thelon's
        // Curse, An-Zerrin Ruins and Wrath of Marit Lage all write it, and the
        // rule only knew the singular "doesn't". Found 2026-09-22.
        // "Can't become untapped" is the same lock, read 2026-11-28 on Frozen
        // in Ice ("Enchanted creature loses all abilities and can't become
        // untapped", Pacify by hand; the Auras that keep a creature tapped are
        // 26 of 28 tagged).
        private static readonly Regex AnyUntapLock = Rx(@"do(?:es)?(n'?t| not) untap|can'?t become untapped");

        // …and the lock must not be on LANDS ALONE. Ruled 2026-09-22, "per le
        // terre niente Pacify": Choke and Curse of Marit Lage stop Islands
        // untapping and Winter's Night stops a snow land, and none of the three
        // is tagged — a mana lock denies a resource, it does not neutralise a
        // threat. Asked per LINE and phrased as "names a land and nothing
        // else", not as "fails to name a creature", because an Aura says
        // "enchanted PERMANENT doesn't untap" and names neither (Flood the
        // Engine, Tractor Beam, Stuck in Summoner's Sanctum). Exhaustion stops
        // "creatures and lands" and keeps the tag on the creatures.
        private static readonly Regex UntapLockNamesALand = Rx(
            @"\b(?:lands?|islands?|swamps?|mountains?|forests?|plains)\b");

        private static readonly Regex UntapLockNamesAVictim = Rx(@"\b(?:creature|permanent)s?\b");

        // The lock on ONE land the card taps, confirmed 2026-12-24 (Stensia Innkeeper, Chandra's
        // Revolution). Blanked before the line is asked for a victim, because the creature it
        // names there is the card itself or what another sentence hits.
        private static readonly Regex TapsALandThatStaysTapped = Rx(
            @"\btap target land\b[^.\n]*\. that land doesn't untap\b[^.\n]*");

        // NEUTRALISING WITHOUT KILLING is this tag's other half, ruled
        // 2026-09-22 ("inseriscila"): the creature stays on the board and stops
        // mattering. Four wordings, each measured. BASE POWER 0 is the oldest
        // (Island of Wak-Wak, Singing Tree, Sorceress Queen). Becoming a small
        // NAMED BODY is the modern one — Spider-Man No More turns it into a 1/1
        // Citizen with defender, Honest Work into a 1/1 Humble Merchant, Unable
        // to Scream into a 0/2 Toy; 2 fire and 2 are tagged, and the [0-2] is
        // what keeps Lizard, Connors's Curse (a 4/4) and Titania's Song out.
        // A shrink that also strips the abilities is Fresh Start. And
        // "ATTACKING CREATURES GET -1/-0" is Weakstone, the only card in the
        // reviewed set that taxes the swing itself.
        //
        // A bare "-5/-0" is NOT here and was measured and rejected at 2 tagged
        // out of 12 — Cryoshatter is the one card this costs. It came back
        // SPLIT on 2026-10-13, ruled "Pacify solo se dura": a shrink that LASTS
        // — an Aura (Cryoshatter, Morgul-Knife Wound, Disturbing Conversion,
        // 4 of 4 reviewed) or an ACTIVATED one you can aim every turn (Jace,
        // the Perfected Mind's +1, Pradesh Gypsies; not one that sacrifices
        // itself, Cabal Trainee, which is once) — while a one-shot until
        // end of turn is not (Desperate Parry, Deceive the Messenger, Sea Hag,
        // Unagi's Spray), and nor is one on a repeating TRIGGER (Spring
        // Splasher; 0 of 6 on 2026-10-13). An Aura on a creature that becomes
        // YOURS shrinks your own (Animate Dead, Duskmourn's Domination). The
        // one-shot came back in part: an instant's -5 or more on 2026-11-12
        // (Shrink, see BigShrinkOnAnInstant) and a variable -X with flash on
        // 2026-11-24 (VariableShrinkAtFlashSpeed). A shrink until YOUR NEXT
        // TURN lasts whatever fires it (Fear of Falling, 2026-10-27).
        //
        // Read 2026-10-16: a base 0 set on a creature YOU cast or control is
        // a trick of yours (Cycle of Life, untagged; 0 of 8 reviewed say it).
        // The plural is a filter on your own creatures, read 2026-12-20
        // (Primo, the Unbounded's "creatures you control with base power 0").
        // So is the card's own shape, read 2026-11-24 on Skinshifter ("this
        // creature becomes a Plant with base power and toughness 0/8",
        // unreviewed): only "this creature becomes", since "other than this
        // creature has" is somebody else's (Sorceress Queen).
        private static readonly Regex NeutralisesWithoutKilling = Rx(
            @"(?<!creatures? you (?:cast|control)[^.\n]{0,60})(?<!\bthis creature becomes [^.\n]{0,40})base power (?:and toughness )?0"
            // The name may be long: Witness Protection's "is a green and white
            // Citizen creature with base power and toughness 1/1" runs 33
            // characters before "with" (read 2026-11-05 under the 2026-09-22
            // small NAMED body: 8 of 8 reviewed cards written so are tagged,
            // the seven that fitted 25 characters and Witness Protection).
            + @"|is an? [\w ]{0,45}with base power and toughness [0-2]/"
            // Three more read 2026-10-16, one reviewed card each, tagged and
            // never proposed: an Aura's "OTHERWISE, it has base power and
            // toughness 1/1" (Burden of Proof, a pump only for your own
            // Detectives); a target of theirs that "loses all abilities UNTIL
            // YOUR NEXT TURN" (Azure Beastbinder, whose attack trigger outlasts
            // the swing); and an Aura turning the creature into a noncreature
            // artifact (Sugar Coat's Food, ruled the same day "Aura = +Pacify":
            // it comes back when the Aura goes — Vraska, Betrayal's Sting's
            // Treasure is for good and stays Removal alone).
            // An Aura for an "artifact or creature" says "AS LONG AS ENCHANTED
            // PERMANENT IS A CREATURE, it has base power and toughness 1/1"
            // (Awakened Awareness, Buff and Pacify by hand), read 2026-10-27.
            + @"|(?:otherwise|as long as enchanted permanent is a creature), it has base power and toughness [0-2]/"
            // An Aura that strips the abilities and HAS the small base rather
            // than IS a named body, read 2026-11-12 (Kasmina's Transmutation,
            // "Enchanted creature loses all abilities and has base power and
            // toughness 1/1", Pacify by hand: 8 of 10 reviewed Auras that take
            // the abilities and set a base are tagged, the other two being
            // Utter Insignificance's exile and Trickster's Elk's 3/3).
            // Utter Insignificance says the same sentence and can exile the
            // creature later ("{2}{C}: Exile enchanted creature"): Removal alone
            // by hand on 2026-09-23 and kept out by a lookahead until 2026-11-24,
            // ruled then "Removal + Pacify" — the Aura neutralises it until the
            // exile is paid for, and the exile is Removal besides.
            + @"|^enchanted creature loses all abilities and has base power and toughness [0-2]/"
            + @"|target (?![^.\n]{0,60}\byou control\b)[^.\n]{0,60}loses all abilities until your next turn"
            // The abilities may stay: Swift Reconfiguration's Vehicle "loses
            // all other card types" and is no creature until crewed (Pacify by
            // hand, read 2026-10-30, 2 of 2 with Sugar Coat), and the same Aura
            // turning it into an ENCHANTMENT, ruled 2026-11-24 (One with the
            // Stars, Pacify by hand: "Enchanted permanent is an enchantment and
            // loses all other card types"; no other Aura says it).
            // …and the Aura that makes it a Clue, a Food or a Treasure and
            // "loses all other ABILITIES", ruled 2026-11-24 ("Pacify a tutte":
            // an Aura that turns the creature into a noncreature artifact holds
            // it only while the Aura stays). In Too Deep's Clue keeps its
            // Removal besides, and Minimus Containment's Treasure, an Aura for
            // any nonland permanent, its RemovePermanent (no Removal).
            + @"|^enchanted (?:creature|permanent) is an? [^\n]{0,60}(?:artifact|enchantment)\b[^\n]{0,200}loses all other (?:card types|abilities)"
            // A target creature that BECOMES an enchantment is One with the
            // Stars from an activation, read 2026-12-06 (Soul Sculptor, "Target
            // creature becomes an enchantment and loses all abilities until a
            // player casts a creature spell", Pacify by hand, 1 of 1).
            + @"|target creature becomes an enchantment and loses all abilities"
            + @"|attacking creatures get -"
            + @"|(?<!(?:under your control|you control enchanted creature)[\s\S]*)"
            + @"(?:gets? -[\dX]+/-0 and loses all abilities|^enchanted creature gets -[\dX]+/-0)"
            // An activation's -X/+X is the same shrink with the toughness raised,
            // read 2026-12-20 (Belbe's Armor, "{X}, {T}: Target creature gets
            // -X/+X until end of turn").
            + @"|^(?![^\n:]*sacrifice this)[^\n:]{0,40}: [^\n]{0,40}target creature(?! you control)[^\n]{0,40}gets? -[\dX]+/(?:-0|\+[\dX]+)"
            // A shrink UNTIL YOUR NEXT TURN lasts into theirs whatever fires
            // it, ruled 2026-10-27 ("durano fino al prossimo turno quindi
            // funzionano sull'attacco avversario"), with no threshold on N:
            // All-Seeing Arbiter's discard trigger (tagged), Fear of Falling's
            // attack trigger and Wasp, Shrinking Savior's; Blue Dragon writes
            // "until your next turn" first. A shield written "until your next
            // turn, whenever a creature attacks you, it gets -1/-0 until end of
            // turn" names no target and is not this (Tamiyo, Inquisitive
            // Student; Tamiyo Meets the Story Circle, untagged).
            + @"|target creature(?! you control)[^.\n]{0,60}gets? -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|until your next turn, [^.\n]{0,40}target creature(?! you control)[^.\n]{0,40}gets? -[\dX]+/-0"
            // …and on every creature of theirs: Behold the Unspeakable's
            // "Creatures you don't control get -2/-0 until your next turn"
            // (tagged 2026-10-27), which reaches Mouth of the Storm's -3/-0,
            // reviewed untagged on 2026-09-11 before the ruling and handed back.
            // Until end of turn the same words are a trick, except -4/-0 or more
            // on an instant (see BigShrinkOnAnInstant).
            + @"|creatures (?:you don't control|your opponents control) get -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|loses all abilities and (?:doesn'?t untap|can'?t attack)"
            // A CURSED ROLE ("Enchanted creature is 1/1") put on an opponent's
            // creature is the same small body in token form: Diminisher Witch,
            // tagged by the human on 2026-09-29. On your own creature it is a
            // drawback (Cursed Courtier, untagged the same day), hence the owner.
            // Read 2026-10-13 without naming one (Gadwick's First Duel, "up to
            // one target creature") and on each of theirs (Asinine Antics,
            // "attached to that creature"): 3 of 3 reviewed.
            + @"|cursed role token attached to (?:that creature|(?:up to one )?target creature(?! you control))"
            // Four more read the same day, one reviewed card each, tagged and
            // never proposed: a creature that BECOMES a 1/1 and loses all
            // abilities (Hunted by The Family); one exiled until ITS
            // CONTROLLER's next end step, a whole turn of theirs (The Eternal
            // Wanderer's +1 — "the next end step" is a flicker, and Protection);
            // an Aura's untap that costs a counter (Bewitching Leechcraft); and
            // a permanent phased out for as long as the card stays tapped (The
            // Pandorica), the phasing twin of Amber Prison and Ice Floe — kept
            // out of PhasesSomethingOut, which Protection reads too.
            + @"|becomes an? [0-2]/[0-2] [^.\n]{0,40}creature[^.\n]{0,20}and loses all abilities"
            + @"|return (?:that card|it) to the battlefield under its owner's control at the beginning of that player's next end step"
            + @"|^enchanted creature has ""if this creature would untap during your untap step, remove"
            + @"|target [\w ]{0,30}permanent, then it phases out\. it can'?t phase in for as long as [^.\n]{0,40}remains tapped"
            // …and a permanent phased out for as long as you control a Saga,
            // ruled 2026-12-20 (The Phasing of Zhalfir, beside its
            // RemovePermanent): it phases back in when the Saga is sacrificed,
            // like the O-ring on a Saga.
            + @"|target [\w ]{0,30}permanent phases out\. it can'?t phase in for as long as you control this saga",
            RegexOptions.Multiline);

        // A TAP fired by an enchantment of yours entering happens at sorcery
        // speed, when it stops nobody: ruled 2026-10-13 on Rimefur Reindeer,
        // untagged ("gli incantesimi si giocano come sorcery"). Kept to the
        // enchantment — a creature's own ETB tap is Pacify 20 of 22 reviewed,
        // and so are landfall and cast triggers (Grappling Kraken, Lossarnach
        // Captain). A bare tap on a CAST trigger is instant speed, ruled
        // 2026-11-24 ("Istantaneo: Pacify") on Devoted Grafkeeper's "Whenever
        // you cast a spell from your graveyard, tap target creature you don't
        // control", untagged by hand on 2026-11-06 and named.
        private static readonly Regex TapOnAnEnchantmentEntering = Rx(
            @"^(?:[\w ]+ — )?whenever (?:an|another) enchantment you control enters, tap [^\n]*", RegexOptions.Multiline);

        // PREVENTING DAMAGE TO THE PLAYER ALONE is this tag and not Protection,
        // ruled 2026-09-22: "le prevenzioni al solo giocatore mettiamole come
        // solo Pacify" — nothing of yours is being saved, the attack simply
        // stops mattering. A prevention that also covers your creatures or
        // permanents is not the player alone (PreventsDamageToThePlayerAlone).
        // The words are shared with PreventsDamageToYouOnce and
        // PreventsDamageToThePlayerAlone.
        // The SOURCE-FIRST wording to you alone is the same, ruled 2026-12-06
        // ("Regole scritte"): "The next time a source of your choice would deal
        // damage to you this turn, prevent that damage" on a permanent is Pacify
        // alone (Rune of Protection x7 and Cho-Arrim Alchemist named; the
        // Circles of Protection, Seasoned Tactician and the rest reached, and
        // Forcefield's "unblocked creature of your choice"), and from a spell a
        // Fog with no tag (Reverse Damage; Invulnerability's buyback repeats it
        // and is Pacify, 2026-12-12). "This creature"
        // is Mercenaries' own damage, and Nine Lives' "If a source would" was
        // ruled out by name on 2026-12-07.
        private const string PreventsDamageToYouText =
            // "You and/or PERMANENTS you control" is not you alone (Divine Deflection).
            @"(?:prevent (?:all|the next)[\w \d]{0,25}damage that would be dealt to you(?! and/or permanents you control)"
            + @"|\bthe next time (?!(?:this|it)\b)[^.\n]{0,60}would deal (?:combat )?damage to you this turn, prevent (?:that|all))";

        private static readonly Regex PreventsDamageToYouAlone = Rx(PreventsDamageToYouText);

        // …but a prevention for "you AND CREATURES you control" is not a lock on
        // anybody, ruled 2026-11-24 (Blessed Sanctuary, Tokens alone by hand:
        // "Prevent all noncombat damage that would be dealt to you and creatures
        // you control"). Being static over your creatures it is the area of
        // Protection, ruled 2026-12-13 (with The Wanderer) and read as AreaShield.
        // So the Pacify table reads this narrower pattern; Protection keeps the
        // one above, which is what holds a Fog spell for you and yours out of
        // it (Eerie Interference, untagged). The Wanderer and Gideon's
        // Intervention, unreviewed, say it the same way and lose Pacify.
        // Rejected 2026-11-24: narrowing PreventsDamageToYouAlone itself, which
        // moved 5 cards onto Protection (Eerie Interference, reviewed untagged,
        // Safe Passage, Endure, Channel Harm, Divine Deflection).
        private static readonly Regex PreventsDamageToThePlayerAlone = Rx(
            PreventsDamageToYouText + @"(?! and(?:/or)? (?:other )?(?:creatures|permanents)\b)");

        // Nobody untaps at all, which is the mass version of the untap lock and
        // says neither "doesn't" nor "don't" (Stasis, Sands of Time).
        private static readonly Regex NobodyUntaps = Rx(
            @"(?:players|each player) skips? their untap step");

        // Preventing what a creature DEALS neutralises it without killing it,
        // which is this tag's whole job. The reading was ruled on 2026-09-05 and
        // written into Protection as an EXCLUSION — "not preventing the damage a
        // creature deals, that is Pacify" — but was never added on this side, so
        // Maze of Ith and Gaseous Form were only ever tagged by accident, through
        // the untap bug above. Fixing that bug is what exposed the hole.
        // The subject after "by" is the whole test, and it has to NAME somebody:
        // Mtenda Lion's "prevent all combat damage that would be dealt by THIS
        // CREATURE" blunts its own attack, which is a price and not a lock.
        //
        // A bare pronoun is deliberately not in the list, and that is a decision
        // rather than an oversight. "Dealt by IT" points back at the card itself
        // in Goblin Snowman and at a creature YOU untapped in Elvish Scout, and
        // both of those are out; nothing in the reviewed set uses the pronoun for
        // somebody else's creature. Adding it bought one card and cost another.
        // A target INSTANT OR SORCERY is a spell, not a creature, read 2026-12-06
        // (Hidden Retreat, Protection alone by hand; the one card written so).
        private static readonly Regex PreventsWhatACreatureDeals = Rx(
            @"damage that would be dealt (?:to and dealt )?by (?:target|enchanted|that|all|each)(?! (?:instant|sorcery)\b)");

        // And the creature has to be theirs. Ebony Horse and Foxfire say the same
        // sentence, but Ebony Horse unhorses one of YOURS — that is vigilance
        // bought at instant speed, and it neutralises nobody.
        private static readonly Regex PreventionAimedAtYourOwn = Rx(
            @"target [\w ]{0,20}creature you control");

        // A lock the OPPONENT can buy out of is a tax, not a lock: Heroism and
        // Winter's Chill let the attacker pay and come through anyway, so whether
        // anything is neutralised is their decision rather than yours. Ruled
        // 2026-09-16 — "non c'è certezza". The reason was restated 2026-11-24
        // ("Tassa che dura sì, una tantum no"): what keeps these two out is that
        // the tax is paid ONCE, for one combat. A tax that lasts is a lock
        // (Propaganda, Sivitri's +1 until your next turn), and so is Mangara's
        // Equity's lasting deterrent.
        private static readonly Regex TheyCanPayToIgnoreIt = Rx(
            @"unless (?:its|their) controller pays|unless that player pays"
            + @"|(?:may|doesn'?t|does) pay \{");

        // An untap lock GIVEN to the creature a Wall blocked, in the words of
        // the creature itself — "the creature gains 'This creature doesn't
        // untap during your untap step if it has a fungus counter on it'". The
        // quoted "this creature" made it read as the card taxing itself. Ruled
        // 2026-10-16, "entrambe Pacify": Mindbender Spores (tagged) and Glyph of
        // Delusion (untagged, handed back), the instant that does it once.
        // Declared before PacifyOutward, which holds it.
        private static readonly Regex GrantsAnUntapLock = Rx(
            @"(?:that|the) creature gains ""this creature does(?:n'?t| not) untap");

        // The word boundary in front of "tap" is load-bearing: UNTAP target
        // creature contains the letters of tap target creature, and without it
        // every untapper in the library — Fyndhorn Brownie, Jandor's Saddlebags,
        // Elder Druid, Quirion Ranger — was proposed as a tap-down. Found
        // 2026-09-15 by bucketing the over-tags; it was a quarter of them.
        private static readonly Regex[] PacifyOutward =
        [
            // "Can't attack or block ALONE" is a statline's price, printed on
            // the card or on its token (Toby's 4/4 Beast, Pipsqueak; Mogg
            // Flunkies and Wojek Bodyguard among the unreviewed), read
            // 2026-10-16: 0 of 2 reviewed.
            Rx(@"can'?t attack or block(?! alone)"),
            // "Creatures can't attack YOU unless their controller pays" is the
            // Propaganda tax, and the rule could not read it because it wanted
            // the punctuation immediately after the verb. Propaganda, Koskun
            // Falls and Elephant Grass all say it, and all three are tagged
            // (2026-09-22).
            // "OTHER creatures can't attack" is Oracle en-Vec forcing the
            // chosen ones in, untagged (2026-10-16).
            // "…attack you OR PLANESWALKERS YOU CONTROL unless" is the same tax,
            // read 2026-11-24 under the tax that lasts (Sivitri, Dragon
            // Master's +1, "until your next turn"; Nils, Discipline Enforcer).
            // Only with "unless": the same words with a full stop or a comma
            // were measured and rejected the same day, 0 of 5 reviewed (Vow of
            // Torment's Aura on your own creature, Combat Calligrapher's
            // Inklings, Eriette, Promise of Loyalty, Unstable Glyphbridge).
            Rx(@"(?<!other creatures )can'?t attack(?: you)?(\.|,| unless)|can'?t attack you or planeswalkers you control unless"),
            // An AURA that says it with no pump in front, at the start of the
            // line, ruled 2026-11-25 ("Solo Spectral Grasp"): the twin of Fealty
            // to the Realm's "can't attack you." (Pacify by hand). The Vows'
            // "gets +2/+2, has …, and can't attack you" stay Buff, and Sandwurm
            // Convergence's "Creatures with flying can't attack you or
            // planeswalkers you control." stays out by the same answer.
            Rx(@"^enchanted creature can'?t attack you or planeswalkers you control\.", RegexOptions.Multiline),
            // A target creature that "can't attack this turn" is a stop at
            // instant speed, read 2026-12-06 (Change of Heart, Pacify by hand,
            // 1 of 1 reviewed). The mass form stays out (Festival's "Creatures
            // can't attack this turn", untagged; Peace in Our Time's "they
            // can't attack this turn" is the drawing player's own choice), and so
            // does "can't BLOCK this turn", your own trick (1 of 59 tagged).
            Rx(@"target creature can'?t attack this turn"),
            // The opponent's creatures kept from attacking YOU by a permanent that
            // asks again every turn, read 2026-12-12 (Web of Inertia, "At the
            // beginning of combat on each opponent's turn, that player may exile a
            // card from their graveyard. If the player doesn't, creatures they
            // control can't attack you this turn", Pacify by hand; the one card in
            // the store written so). It is a lock that lasts like Propaganda's tax,
            // not Festival's one-shot "Creatures can't attack this turn".
            Rx(@"creatures they control can'?t attack you this turn"),
            // A TAP, in every shape the game prints it. Ruled 2026-09-22 after
            // the hand tags were found contradicting themselves on identical
            // wording — Twiddle against Twitch, Riptide against Blinding Light,
            // Word of Binding against Crashing Wave, Storm Elemental against
            // Sterling Keykeeper. The human resolved all six pairs the same
            // way and rejected both proposed lines: it does not matter how long
            // the lock lasts ("altrimenti saltano il punto e tutti i tappini"),
            // and it does not matter whether tapping is the card's main job.
            // What matters is only that it points at somebody else, which the
            // guards below already ask. 25 reviewed entries were realigned onto
            // the tag the same day.
            //
            // The shapes, in order: a counted or qualified target ("tap up to
            // three target creatures", "tap X target creatures", "tap another
            // target creature"), a bare target, a mass tap, and the tap-or-
            // untap twiddle. A PERMANENT or an ARTIFACT counts as much as a
            // creature — Ring of the Lucii taps a nonland permanent and Sunstar
            // Chaplain an artifact or creature, and both are tagged.
            // The tap has to be able to land on a CREATURE. "Tap target
            // artifact" alone is mana denial and neutralises nobody: Relic
            // Barrier, Touchstone and Phyrexian Gremlins all say it and none is
            // tagged, while Sunstar Chaplain says "artifact OR creature" and
            // Ring of the Lucii "nonland permanent", and both are.
            // "One or two" counts the same (Gaze in Wonder, read 2026-12-20).
            Rx(@"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) target[\w ,'-]{0,35}"
                + @"(?:creature|permanent)"),
            // A tap that makes the creature DEAL damage is the price of the
            // shot, not a lock: Deadshot's "Tap target creature. It deals
            // damage equal to its power to another target creature", Removal
            // alone by hand (2026-10-16).
            Rx(@"\btaps? target[\w ,'-]{0,35}(?:creature|permanent)(?!\. it deals damage)"),
            // The mass tap names CREATURES on purpose: "tap all Islands" is the
            // land lock of ruling 7, which is not this tag. All PERMANENTS take
            // the creatures with them, read 2026-12-06 (Turnabout's "Tap all
            // untapped permanents of the chosen type target player controls",
            // an instant, and Dovin, Architect of Law's −9: 2 of 2 reviewed).
            // Not in BareTap: tried there and no card moved, none taps all
            // permanents at sorcery speed.
            //
            // …but not the tap of the creatures that DIDN'T ATTACK, read
            // 2026-12-12 (veto: Angel's Trumpet's "At the beginning of each
            // player's end step, tap all untapped creatures that player controls
            // that didn't attack this turn", Burn alone by hand, Pacify removed on
            // 2026-12-09; the one card in the store written so). It taps at the
            // end step, which stops nobody, and charges a price for not attacking.
            Rx(@"\btaps? all [\w ,'-]{0,35}creatures(?![^.\n]{0,50}\bdidn'?t attack this turn)"
                + @"|\btaps? all (?:untapped )?permanents\b"),
            // The twiddle has to reach a creature too: Hyperion Blacksmith taps
            // or untaps an ARTIFACT an opponent controls and is untagged, while
            // Twiddle, Twitch, Jolt and Elder Druid all say "artifact,
            // creature, or land".
            Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent|land)"),
            Rx(@"detain"),
            // A creature taken OUT OF COMBAT stops mattering for that combat, ruled
            // 2026-11-24 (Labyrinth of Skophos, Pacify by hand, 1 of 1 reviewed:
            // "{4}, {T}: Remove target attacking or blocking creature from
            // combat"). Balduvian Warlord, unreviewed, is reached.
            Rx(@"remove target (?:attacking|blocking)(?: or blocking)? creature from combat"),
            // An Aura that sends its creature home after every attack, read
            // 2026-12-06 (Contempt, "When enchanted creature attacks, return it
            // and this Aura to their owners' hands at end of combat", Pacify by
            // hand; the one card in the store written so).
            Rx(@"when(?:ever)? enchanted creature attacks, return it and this aura to their owners'? hands"),
            NeutralisesWithoutKilling,
            PhasesSomethingOut,
            PhasesTheirsOut,
            // A target PERMANENT phased out reaches a creature of theirs as much
            // as a "target creature" does, ruled 2026-11-24 ("Pacify +
            // Protection", Unite the Coalition's "Target permanent phases
            // out"). Kept here, not in PhasesSomethingOut, which Protection
            // reads too; phased out for as long as you control the card is
            // RemovePermanent (Phasing of Zhalfir, ruled 2026-11-08).
            Rx(@"\btarget (?:nonland )?permanent phases out(?!\. it can'?t phase in)(?![^\n]{0,20}until)"),
            PreventsDamageToThePlayerAlone,
            NobodyUntaps,
            PreventsWhatACreatureDeals,
            // A STUN COUNTER is an untap lock that travels with the creature,
            // and it is how every card printed since 2021 writes one. 24
            // reviewed cards carry the word and 18 are tagged; of the six that
            // are not, three put the counter on THEMSELVES as a drawback
            // (Tonberry, Baloth Prime, Ambling Stormshell — see
            // StunsItselfAsADrawback), one was a stun bought on its own attack
            // (Vengeful Villagers, Pacify since 2026-11-24, see
            // TapsOnItsOwnAttack), and two hang it off a bigger effect as a
            // rider (Kitnap steals the creature it stuns, Magmatic Hellkite
            // stuns the land it just made an opponent fetch).
            Rx(@"stun counters? on (?!it\b|this )"),
            // "On it" is the victim too when the card named one first, read
            // 2026-10-13: Trap the Trespassers ("a creature you don't control …
            // put that many stun counters on it"), Shackle Slinger ("target
            // creature an opponent controls. If it's tapped, put a stun counter
            // on it"), both tagged.
            Rx(@"(?:target creature(?! you control)|creature you don'?t control)[^\n]{0,120}stun counters? on it\b"),
            GrantsAnUntapLock,
            ExileEndsWithTheSaga,
            // Three more read 2026-10-16, one reviewed card each, tagged and
            // never proposed: an attacker made BLOCKED (Dazzling Beauty), an
            // Aura that taps its creature and REMOVES IT FROM COMBAT whenever it
            // attacks or blocks (Imprison), and damage dealt to you sent back to
            // the creature that dealt it (Mangara's Equity — Backfire's Aura
            // sends it to the CONTROLLER, which is Burn).
            Rx(@"target unblocked attacking creature becomes blocked"
                + @"|whenever enchanted creature attacks or blocks[^\n]{0,60}tap the creature, remove it from combat"
                + @"|deals damage to you\b[^.\n]{0,60}, this enchantment deals that much damage to that creature"),
        ];

        // …and the drawback version, which is the same counter aimed inward:
        // the card enters already stunned, or stuns itself to pay for
        // something. Nothing is neutralised but the card itself.
        private static readonly Regex StunsItselfAsADrawback = Rx(
            @"enters tapped with [\w ]{0,12}stun counter"
            + @"|attacks, put [\w ]{0,10}stun counters? on it\b");

        // PREVENTING DAMAGE TO YOU ONCE, from a SPELL, is a Fog and not this
        // tag, ruled 2026-10-13 ("Ultimate Magic: Holy errore"): Eerie
        // Interference, Take the Bait and Ultimate Magic: Holy untagged, Deep
        // Wood realigned and handed back. The permanent that does it again
        // and again stays (Al-abara's Carpet, Conservator, Scarecrow).
        private static readonly Regex PreventsDamageToYouOnce = Rx(
            @"[^.\n]*" + PreventsDamageToYouText + @"[^.\n]*");

        // …unless the spell BUYS ITSELF BACK, which makes it a prevention that
        // repeats like the permanent's: Invulnerability's "Buyback {3}" and "the
        // next time a source of your choice would deal damage to you this turn,
        // prevent that damage", Pacify by hand on 2026-12-09 (1 of 1 reviewed;
        // the only buyback spell that prevents damage to you in the store —
        // Constant Mists prevents combat damage to everybody, Anoint's is aimed
        // at a creature). Read 2026-12-12, one reading under the 2026-12-06 ruling
        // that a Fog cast once is no tag.
        private static readonly Regex BuybackSpell = Rx(@"^buyback\b", RegexOptions.Multiline);

        // Tapping a creature as an ATTACK TRIGGER is a combat trick, not a
        // lock: it pushes one blocker out of the way for the swing that is
        // already happening, and by the defender's next untap step it is gone.
        // Six reviewed cards do exactly this — Seasoned Marshal, Sidar
        // Jabari, Conformer Shuriken, Thunder Lasso, Web-Shooters, Vengeful
        // Villagers — and none is tagged for the tap (Vengeful Villagers is
        // Pacify by its stun, below). (Wayspeaker Bodyguard was
        // listed here as a seventh; its tap is a Flurry CAST trigger, which is
        // Pacify like Grappling Kraken's landfall, and it was handed back
        // +Pacify on 2026-10-16.)
        //
        // "At the beginning of combat on your turn" is the same trigger written
        // from the other side (Kimahri), and a card may name the victim first
        // and tap it in the next sentence (Vengeful Villagers: "choose target
        // creature an opponent controls. Tap it").
        //
        // …unless the same tap also STUNS, ruled 2026-10-13: Mjölnir taps and
        // puts a stun counter every time it attacks, which outlasts the swing
        // (Pacify). Vengeful Villagers stuns only behind a sacrifice, and that
        // price kept it out from 2026-10-13 ("Mjölnir lo fa sempre, i Villagers
        // solo dietro un costo") until 2026-11-24, ruled then "Pacify, il costo
        // è tuo": a price YOU pay does not undo the lock. Its tap is blanked
        // here and its "stun counter on the chosen creature" keeps the tag.
        // "Attacks ALONE" is the same trigger (Imperial Subduer, untagged; read
        // 2026-10-27). So is a tap of UP TO TWO, read 2026-12-06 (Cho-Arrim
        // Bruiser's "you may tap up to two target creatures", untagged; the one
        // card in the store written so).
        private static readonly Regex TapsOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?(?: alone)?,[^\n]{0,40}tap (?:up to \w+ )?target[\w ,'-]{0,40}creature"
            + @"(?![^.\n]{0,40}\band put a stun counter on it)"
            + @"|at the beginning of combat on your turn,[^\n]{0,90}tap target[\w ,'-]{0,40}creature"
            // "Whenever you attack a player" is the same trigger said of the
            // whole attack, read 2026-11-12 on Karazikar, the Eye Tyrant ("tap
            // target creature that player controls and goad it", untagged by
            // hand on 2026-11-06; the one reviewed card written so).
            + @"|(?:whenever|when) you attack(?: a player| an opponent)?,[^\n]{0,40}tap (?:up to one )?target[\w ,'-]{0,40}creature"
            + @"|(?:whenever|when)[^\n]{0,60}attacks?, choose target[\w ,'-]{0,40}creature"
            + @"[^\n]{0,20}tap it\b"
            // The twiddle of any permanent, whoever swings at the cursed player (Curse of Inertia).
            + @"|\battacks?(?: enchanted player[^,\n]{0,40})?,[^\n]{0,40}\btap or untap target permanent");

        // A small base for the turn on the card's own attack trigger is the same
        // trick as the tap above, read 2026-11-24 under the base 0-2 ruling
        // (Warkite Marauder, "Whenever this creature attacks, target creature
        // defending player controls loses all abilities and has base power and
        // toughness 0/1 until end of turn", unreviewed, loses Pacify).
        private static readonly Regex ShrinksOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?,[^\n]{0,80}base power and toughness [0-2]/[0-2] until end of turn");

        // A BARE TAP AT SORCERY SPEED is not this tag either, ruled 2026-10-27
        // on Harrier Strix: "Se tappa e basta è un Pacify ma deve essere
        // instant. Se è sorcery o sull'attacco (senza mettere uno stun counter)
        // non è Pacify". A tap on your own turn only clears a blocker, like the
        // attack trigger above; one at instant speed stops an attacker. The hand
        // tags already said so on the creatures' own single-target ETB taps:
        // the three bare ones on a card without flash (Harrier Strix, untagged
        // twice, the second time after a hand-back; Network Disruptor; Oceanus
        // Dragon) are untagged, and each of the 25 tagged has flash (Chrome
        // Prowler, Eddymurk Crab) or a lock on the line (Referee Squad's stun).
        // Sorcery speed here is the card's own ETB without flash, a sorcery, a
        // Saga chapter, and a land of yours entering (Tiller Engine, untagged).
        // A LOCK on the same line keeps the tag at any speed (Summon: Shiva's
        // stun, Abominable Treefolk's untap, Croaking Curse's Cursed Role). The
        // nine tagged before the ruling were shown to the human, who untagged
        // them by name: the sorceries Blinding Light, Falling Star, Tidal Surge,
        // Winter Blast and Word of Binding, the mass ETB taps of Assassin
        // Gauntlet, Thundermare and Ultimecia, Temporal Threat, and Crystal
        // Fragments' chapter III. See OnlyATapAtSorcerySpeed.
        private static readonly Regex BareTap = Rx(
            @"\btaps? (?:(?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) )?target[\w ,'-]{0,35}(?:creature|permanent)"
            + @"|\btaps? all [\w ,'-]{0,35}creatures");

        // "Can't attack or block", "can't be activated", "loses all abilities",
        // "phases out" and "remains tapped" were tried here too and removed: no
        // card has one on the line of a bare tap at sorcery speed (2026-10-27).
        // A twiddle on a SORCERY is the same stop at sorcery speed: the sorcery
        // half of a prepared card, read 2026-12-12 (Elite Interceptor //
        // Rejoinder, "You may tap or untap target creature"), and a plain
        // sorcery, ruled 2026-12-20 (Hidden Strings, whose cipher casts it again
        // only on the encoded creature's own attack).
        private static readonly Regex TapOrUntapTarget = Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent)");

        private static readonly Regex TapWithALock = Rx(
            @"stun counters?|do(?:es)?(?:n'?t| not) untap|cursed role");

        private static readonly Regex LandOrChapterTrigger = Rx(
            @"^(?:[\w' ]+ — )?whenever (?:a|another|one or more) (?:[\w ]{1,20} )?lands? (?:you control )?enters?"
            + @"|^[ivx]+(?:, [ivx]+)* —");

        // An ability that can be activated only while the card is ATTACKING is
        // the attack trigger's sibling, read 2026-11-05 under Pacify.md's ruling
        // that tapping on your own attack trigger is a combat trick and not a
        // lock: a BOAST ("activate only if this creature attacked this turn",
        // Goldmaw Champion's "Tap target creature", untagged by hand, the one
        // boast tap in the store) and "Activate only if <this creature / its
        // name> is attacking" (Gerrard Capashen's "{3}{W}: Tap target creature",
        // unreviewed, so its stored Pacify is an old proposal and not a hand tag).
        private static readonly Regex ActivatedOnlyOnItsOwnAttack = Rx(
            @"^boast — |\bactivate (?:this ability )?only if [^.\n]{0,40}\bis attacking\b");

        // A tap that in practice comes only on YOUR turn is the same trick,
        // ruled 2026-11-28 on Zhalfirin Decoy ("Le creature entrano per la
        // maggior parte dei casi a velocità sorcery quindi non funzionano come
        // Pacify"): "{T}: Tap target creature. Activate only if you had a
        // creature enter the battlefield under your control this turn",
        // untagged by hand, the one reviewed card written so. Read the same
        // day, unreviewed: a creature of yours entering as the trigger (Court
        // Street Denizen's white creature, Binding Mummy's Zombie), and your
        // own upkeep (Harrier Griffin), which is Piercing Rays' forecast of
        // 2026-10-27. An ARTIFACT of yours entering was ruled the same day
        // ("Fuori, come gli altri": Lumengrid Sentinel, unreviewed). A land or
        // an enchantment of yours entering was already out (Makindi Ox,
        // Rimefur Reindeer); "activate only as a sorcery" has no bare tap in
        // the store, each of the three stuns.
        // A CREATURE SPELL you cast is the same, ruled 2026-12-06 ("Nessun
        // Pacify", Onslaught's "Whenever you cast a creature spell, tap target
        // creature", untagged by hand): the exception to the cast trigger of
        // 2026-11-24 (Devoted Grafkeeper), because a creature is cast at
        // sorcery speed. The other cast triggers keep the tag, and so does a
        // creature cast "during an opponent's turn" (Breath of the Sleepless,
        // Pacify by hand), hence the comma.
        private static readonly Regex OnlyOnYourTurn = Rx(
            @"\bactivate (?:this ability )?only if [^.\n]{0,40}\bcreatures? enter(?:ed)?\b[^.\n]{0,40}\bthis turn\b"
            + @"|^(?:[\w' ]+ — )?whenever you cast a creature spell,"
            + @"|^(?:[\w' ]+ — )?at the beginning of your upkeep\b"
            + @"|^(?:[\w' ]+ — )?whenever (?:an?|another|one or more) (?:[\w-]+ ){0,2}"
            + @"(?:creatures?|artifacts?|(?-i:[A-Z][a-z]+)) you control enters?\b");

        private static readonly Regex OwnEntering = Rx(@"^(?:[\w' ]+ — )?when(?:ever)? (?<subject>[^,\n]{1,40}?) enters\b");

        // "This creature can't attack or block UNLESS <condition>" is a price
        // the card pays for its own statline, which is the same reading
        // SelfCantAttack already gives a Wall — it just could not see this
        // wording, because the sentence names the card and then goes on for
        // another forty characters before the verb. Six reviewed cards say it
        // (Hazoret Godseeker, Ketramose, Sab-Sunen, Patchwork Beastie,
        // Tiger-Dillo, The Lion-Turtle) and none is tagged.
        // "Can't ATTACK unless" alone is the same price, read 2026-11-24: Gadrak,
        // the Crown-Scourge's "can't attack unless you control four or more
        // artifacts" (ManaFixing alone by hand, ruled a self restriction).
        // "…IF <condition>" is the same price, read 2026-12-06 (Wirecat's "This
        // creature can't attack or block if an enchantment is on the
        // battlefield"; 0 of 5 reviewed cards written so are tagged).
        private static readonly Regex CantAttackOrBlockUnless = Rx(@"can'?t attack(?: or block)? (?:unless|if)\b");

        // …but the quoted "this creature" is the VICTIM's when the card hands it to
        // a target, read 2026-12-12 (Whipgrass Entangler's "target creature gains
        // 'This creature can't attack or block unless its controller pays {1} for
        // each Cleric on the battlefield'", Pacify by hand; the one card in the
        // store that grants the restriction — Cowed by Wisdom and Oppressive Rays
        // are Auras and say "enchanted creature"). CantAttackIsItsOwnPrice reads
        // the line up to the restriction.
        private static readonly Regex GrantsTheRestrictionToATarget = Rx(@"target creature gains ""[^""\n]*$");

        // Tapping a creature YOU control is a cost — Energy Tap and Arena buy
        // something with it. Same question as everywhere else: whose creature?
        private static readonly Regex TapsACreatureYouControl = Rx(
            @"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ )?target[\w ,'-]{0,30}"
            + @"(?:creature|permanent|artifact)s? you control"
            // All of a tribe of yours at once (Master of the Wild Hunt's Wolves).
            + @"|\btaps? all [\w '-]{0,35}creatures you control");

        // And "creatures you control can't attack" (Akron Legionnaire, Evil Eye of
        // Orms-by-Gore) is a drawback the card charges you, not a lock on them.
        // So is the creature the card has just reanimated for you, read
        // 2026-10-13 (Extraction Specialist: "That creature can't attack or
        // block for as long as you control this creature", Reanimate alone).
        // A TRIBE of yours held back is the same drawback (Doomed Artisan's
        // "Sculptures you control can't attack or block", Tokens alone by hand;
        // read 2026-10-27).
        private static readonly Regex YourOwnCreaturesCantAttack = Rx(
            @"\b[\w-]+s you control can'?t attack"
            + @"|from your graveyard to the battlefield\. that creature can'?t attack");

        // And a creature of YOURS phased out is a save, Protection alone: the
        // plural was ruled on 2026-10-25 (Gallifrey Falls // No More, Guardian
        // of Faith), and Haystack's singular, Protection alone by hand, is read
        // the same way (2026-10-27). PhasesSomethingOut, which Protection reads
        // too, is left as it is.
        private static readonly Regex PhasesOutYourOwn = Rx(@"target creatures? you control phases? out");

        private static readonly Regex[] PacifyPatterns = [AnyUntapLock, .. PacifyOutward];

        // See the two guards these feed, down in Classify.
        // Shared by Wipe and Removal: an answer that can only ever touch what is
        // already fighting the card is a combat trick. "Destroy all creatures
        // blocking or blocked by this creature" reads like a sweeper (Abu Ja'far,
        // the Glyph cycle) and "destroy target creature blocking it" reads like a
        // kill (Knight of Dusk, Flowstone Salamander, Urborg Panther). Neither
        // answers anything you were not already in combat with.
        // Widened 2026-09-19 for the active voice. The rule read the victim's
        // side of the sentence ("target creature BLOCKING IT") and the game just
        // as often writes the card's ("target creature IT'S BLOCKING" — Goblin
        // Snowman, Tinder Wall; "this creature is blocking" — Wall of Corpses),
        // or puts the restriction in the trigger instead ("WHENEVER THIS CREATURE
        // BLOCKS, it deals 1 damage to target attacking creature" — Elite
        // Javelineer, Sawtooth Ogre).
        private static readonly Regex OnlyWhatIsInCombatWithIt = Rx(
            @"blocking or blocked by|blocking (?:this creature|it)\b|blocked by (?:this creature|it)\b"
            + @"|it'?s blocking\b|this creature is blocking\b"
            + @"|whenever this creature blocks\b|whenever this creature becomes blocked\b"
            // …or looks back at the block once the card has died (Cathedral Membrane, no tag,
            // ruled 2026-12-24).
            + @"|\bit blocked this combat\b");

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

        private static readonly Regex RestrictedMana = Rx(@"spend this mana only");

        // Every LAND flavour of cycling, ruled 2026-09-18. "Basic landcycling" is
        // printed on 125 cards — more than all five named types put together —
        // and was missed entirely. The others (slivercycling, wizardcycling,
        // halflingcycling, affinitycycling) fetch a creature, not a colour, and
        // stay out. NB "islandcycling" contains "landcycling" but no word
        // boundary in front of it, so \b keeps the two apart.
        private static readonly Regex TypeCycling = Rx(
            @"\b(?:basic )?landcycling\b|\b(?:plains|island|swamp|mountain|forest|desert)cycling\b");

        // ---- Ramp, the families ruled 2026-09-18 ----

        // Cost reduction is mana you never had to make. Only for OTHER spells:
        // "this spell costs {1} less to cast" is a discount on itself and was
        // hand-tagged Ramp on 0 of 40 cards, against 20 of 40 for the rest.
        // A COLOURED discount (the Defilers' "{B} less", Eluge's "{U} (or
        // {1}) less") is the same, read 2026-10-15, and so is {X}, ruled the
        // same day ("Ramp tutte"): Will, Scion of Peace and Elminster were
        // Ramp by hand, Rowan, Scion of War — Will's very words — Samut,
        // Golden-Tail Trainer and Commander Liara Portyr were not, and went
        // back for review. Seven "this spell costs {X} less" stay out, and so
        // do the coloured ones on itself (Khalni Hydra, Demilich, Ertai's Scorn).
        // A RUN of coloured symbols is the same discount, ruled 2026-11-03
        // ("Morophon è Ramp"): Morophon, the Boundless's chosen type costs
        // {W}{U}{B}{R}{G} less (a CHOSEN type is no tribe, 2026-10-30), Bard
        // Class's legendary spells {R}{G}, Avatar Aang's every spell. The run is
        // read on the itself pattern too, so a self-discount stays out, and the
        // tribal blank below reads it so Edgewalker's "{W}{B}" and Ragemonger's
        // "{B}{R}" stay nothing.
        private const string CostSymbols = @"(?:\{(?:\d+|x)\}|(?:\{[wubrg]\})+)";
        private static readonly Regex CostsLessToCast = Rx(@"costs? " + CostSymbols + @"(?: \(or \{\d+\}\))? less to cast");
        private static readonly Regex CostsLessForItself = Rx(@"this spell costs " + CostSymbols + @" less to cast");

        // Any activated ability on a NON-LAND that adds mana, whatever it asks
        // for: a tap (Llanowar Elves), a counter (Wall of Roots), a card out of
        // hand (Elvish Spirit Guide), charge counters (the Mana Batteries). The
        // land exclusion is the existing structural one — a land making mana is
        // just a land.
        //
        // "Add ONE MANA of any color" behind a cost that is not mana is read
        // too since 2026-09-29 ("solo il mana converte": that price leaves a
        // mana SOURCE, which is Ramp) — Supportive Parents, The Cabbage
        // Merchant, The Warring Triad, Molt Tender, all Ramp by hand and never
        // proposed, because the pattern wanted a mana symbol after "add". A
        // price in mana is still withdrawn by EveryManaAbilityIsPaidAndPoor.
        // The same ability GRANTED in quotes is read from the quote (Lotus
        // Ring's equipped creature "{T}, Sacrifice this creature: Add three
        // mana of any one color", Ramp by hand) — but not a TOKEN's own ("this
        // token"), which is the token's: a Treasure's reminder, and an Eldrazi
        // Spawn or Scion, read as a Treasure since 2026-11-09
        // (SpawnOrScionToken) — nor what a
        // permanent turned into a Treasure keeps ("sacrifice this artifact":
        // Kitesail Larcenist, Minimus Containment and Vraska make the victim's
        // creature a Treasure, and the mana is its controller's).
        //
        // Read 2026-10-15 as TapAddsMana is: a colour chosen first (Radiant
        // Lotus), mana handed to "target player" (The Warring Triad, named
        // above and still never proposed), a count past five (The
        // Aetherspark's "−10: Add ten mana") and "an amount of mana" (Nyx
        // Lotus).
        // Read 2026-10-24, Ramp by hand: mana for EACH PLAYER (Yurlok of Scorch
        // Thrash's "{1}, {T}: Each player adds {B}{R}{G}"), and X mana a
        // sentence after a charge counter (Empowered Autogenerator).
        private static readonly Regex ActivatedManaAbility = Rx(
            @"(?:^[^\n:]{1,70}|""(?![^""\n:]*\b(?:this token|sacrifice this artifact)\b)[^""\n:]{1,70}): "
            // "For each color among permanents you control, add one mana of that
            // color" (Faeburrow Elder, Ramp and ManaFixing by hand, read
            // 2026-11-12; Bloom Tender says the same).
            // Read 2026-12-12: the mana counted off a MILLED card, "{T}, Mill a
            // card: For each colored mana symbol in the milled card's mana cost,
            // add one mana of that color" (Charmed Pendant, Ramp by hand; 1 of 1
            // reviewed with this wording, as Millikin and The Warring Triad, whose
            // "{T}, Mill a card: Add" are 2 of 2 tagged and already read).
            + @"(?:choose a colou?r\. |for each colou?r among [\w ]{0,40}, |for each colou?red mana symbol in the milled card's mana cost, )?"
            + @"(?:target player adds|each player adds|add) "
            + @"(?:[\w ]{0,20}\{|(?:one|two|three|four|five|six|seven|eight|nine|ten|x|\d+|an amount of) mana\b)"
            // …and the mana at the END of the ability, "{T}: Goad target
            // creature … That player draws a card. YOU ADD {R}" (Red Death,
            // Shipwrecker, Ramp by hand; 2026-10-16), behind a sacrifice too:
            // "{T}, Sacrifice two other creatures: … You add {B}{B} and draw a
            // card" (Priest of Forgotten Gods, Ramp by hand, read 2026-11-12).
            + @"|^(?:[^\n:—]{1,40} — )?\{t\}(?:, [^\n:]{1,40})?: [^\n]{0,150}?\. you add \{"
            + @"|^\{t\}: put a charge counter on this \w+\. add (?:x|\w+) mana\b"
            // …and the mana after "IF YOU DO" in the ability, "0: You may
            // sacrifice a creature. If you do, add {B}{B}{B}" (Thomil, the
            // Destroyer, Ramp by hand; the one store card
            // worded so). Not any mana a sentence later: Tamiyo, Seasoned
            // Scholar's "If it's a green card, add one mana" rides on a regrowth
            // and is untagged (a later "add" on an ability: 15 Ramp, 5 not, the
            // other four lands).
            + @"|^[^\n:]{1,70}: [^\n]{0,80}?\bif you do, (?:you )?adds? (?:\{|\w+ mana\b)",
            RegexOptions.Multiline);

        // A NONLAND of yours that taps as a land is a mana source, read
        // 2026-11-29 from two cards tagged Ramp by hand:
        // creatures that ARE a basic land type, "Nontoken creatures you control
        // are Forest lands in addition to their other types" (Ashaya, Soul of the
        // Wild), and a permanent with the abilities of the lands ON THE
        // BATTLEFIELD, "This artifact has all activated abilities of all lands
        // on the battlefield" (Manascape Refractor). The basic type is what
        // carries the mana: Toph, the First Metalbender's artifacts are lands
        // that "don't gain the ability to {T} for mana" and are untagged. Lands
        // in a graveyard are not asked: Mirran Safehouse and Steward of the
        // Harvest borrow the abilities of land cards there and are untagged, the
        // 2026-10-13 reading of a graveyard's lands.
        private static readonly Regex NonlandTapsAsALand = Rx(
            @"\b(?:creatures?|artifacts?|permanents?)[\w ]{0,20} you control are (?:forest|plains|island|swamp|mountain)s?(?: lands?)? in addition to their other types"
            + @"|\bhas all activated abilities of all lands on the battlefield\b");

        // A token with a mana ability of its own, made by an ACTIVATED ability:
        // the Treasure's reading for a token not named Treasure (Kibo, Uktabi
        // Prince's "{T}: Each player creates … Banana with '{T}, Sacrifice this
        // token: Add {R} or {G}'", Ramp by hand, read 2026-10-24).
        private static readonly Regex ActivatedManaTokenMaker = Rx(
            @"^[^\n:""]{1,70}: (?:each player|you) creates? [^\n""]{0,80}\btoken[^\n""]{0,40} with ""\{t\}, sacrifice this token: add ",
            RegexOptions.Multiline);

        // A token whose own mana is MORE than one is the mana itself, however
        // it is made: Kwia Vigorbloom's Lotus, "{T}, Sacrifice this token: Add
        // three mana of any one color", made once a turn on a trigger, is Ramp
        // by hand (read 2026-11-29, 1 of 1). The one Treasure per trigger
        // of 2026-09-29 is one mana that fixes; Black Lotus is Ramp.
        private static readonly Regex ManaRichToken = Rx(
            @"\btoken[^\n""]{0,60} with ""\{t\}, sacrifice this token: add (?:(?:two|three|four|five|x) mana\b|\{[^}]+\}\{)");

        // Mana KEPT from one step to the next for good is more mana, ruled
        // 2026-10-24 ("Ramp se è standing"): Horizon Stone, tagged by hand, and
        // Kruphix, Upwelling and Omnath, Locus of Mana with it. Mana from
        // attacking kept this way counts too since 2026-11-12 ("Resta = Ramp"):
        // Fangorn, Tree Shepherd and Ozai, the Phoenix King, untagged under
        // "mai Ramp dall'attacco", handed back; the attack veto that kept them
        // out is gone. Not the one turn a spell or a death keeps it ("until end
        // of turn, you don't lose"): The Last Agni Kai's mana rides on the fight,
        // Su-Chi Cave Guard's comes once, as it dies. An attack's mana kept the
        // turn is AttackManaKeptTheTurn.
        private static readonly Regex ManaKeptForGood = Rx(
            @"^(?:if you would lose unspent mana, that mana becomes \w+ instead"
            + @"|(?:you|players) don't lose unspent (?:\w+ )?mana as steps and phases end)",
            RegexOptions.Multiline);

        // A cost reduction for a TRIBE's spells is nothing, ruled 2026-10-24 ("No
        // Ramp, è tribale", the free cast of a tribe of 2026-10-16): Gargos's
        // Hydras and Herald of Slaanesh's Demons untagged by hand, and Nogi,
        // Sarkhan, Soul Aflame, Slinza, Tombstone and The Eleventh Hour, tagged
        // before that ruling, handed back. A spell's own subtype is no tribe:
        // Uncle Iroh's Lesson spells stay Ramp, and so do face-down creature
        // spells (Dream Chisel). Blanked before CostsLessToCast is asked;
        // case-sensitive, like TribalCard.
        // The NEXT spell of a tribe too, read 2026-11-09 under the same ruling:
        // Invasion of the Giants' chapter III, "The next Giant spell you cast
        // this turn costs {2} less to cast", Filter alone by hand (11-06).
        private static readonly Regex TribalCostReduction = new(
            NotASpellSubtype + ACreatureType + @" (?:creature )?spells you cast cost (?:\{\d+\}|(?:\{[WUBRG]\})+) less to cast"
            + @"|\bnext " + NotASpellSubtype + ACreatureType
            + @" (?:creature )?spell you cast this turn costs (?:\{\d+\}|(?:\{[WUBRG]\})+) less to cast",
            RegexOptions.CultureInvariant);

        private const string NotASpellSubtype =
            @"(?!(?:Instant|Sorcery|Lesson|Arcane|Adventure|Historic|Aura|Equipment|Vehicle|Kicked|Spells|Face-down)\b)";

        private static readonly Regex ExtraLandDrop = Rx(
            @"play an additional land|play any number of lands|play up to \w+ additional lands"
            + @"|additional lands? on each of your turns");

        // "Produces three times as much" is Virtue of Strength, Ramp by hand,
        // read 2026-10-15.
        private static readonly Regex ManaMultiplier = Rx(
            @"adds? an additional \{|for mana, (?:that player|its controller|they)[\w ]{0,12}adds?"
            + @"|tapped for mana[^\n]{0,40}adds?|\bproduces? (?:twice|three times) as much\b");

        // …unless the extra mana may only pay CUMULATIVE UPKEEP: Snowfall's
        // Islands pay for Snowfall and nothing else (untagged; 2026-10-16).
        private static readonly Regex ManaOnlyForUpkeep = Rx(@"spend this mana only to pay cumulative upkeep");

        // A land that puts ITSELF onto the battlefield from your hand is a land
        // drop you did not spend: Talon Gates of Madara's "{4}: Put this card
        // from your hand onto the battlefield", Ramp by hand (2026-10-16). For
        // MANA alone: Urban Retreat pays by returning a creature, and is
        // ManaFixing alone.
        private static readonly Regex LandPutsItselfFromHand = Rx(
            @"^\{\d+\}: put this card from your hand onto the battlefield", RegexOptions.Multiline);

        // ONE mana in quotes that is not yours to use as a source, read
        // 2026-10-16 from three cards proposed Ramp and untagged by hand: an
        // Aura on an OPPONENT'S creature (Honest Work's Humble Merchant), the
        // reminder of a Blood Moon (Zhao, the Moon Slayer's "nonbasic lands
        // are Mountains … and have '{T}: Add {R}'"), and a card that becomes a
        // LAND tapping for one (Princess Yue's Moon). Blanked with
        // OneManaGrantedToLands, so the table's tap rule is asked again.
        private static readonly Regex OneManaNotASource = Rx(
            @"(?<=\benchant creature an opponent controls\b[\s\S]{0,300})""\{t\}: add \{[wubrgc]\}\.?"""
            + @"|(?<=\blose all other land types and abilities and have )""\{t\}: add \{[wubrgc]\}\.?"""
            + @"|(?<=\ba land named [^.\n]{1,30}\. \w+ gains )""\{t\}: add \{[wubrgc]\}\.?"""
            // A land made to tap for ONE mana IN PLACE of everything it had is a
            // land tapping for one, ruled 2026-11-24 (Lithoform Blight, -Ramp: "una
            // terra che tappa per uno"): "loses all land types and abilities and has
            // '{T}: Add {C}' and '{T}, Pay 1 life: Add one mana of any color'". The
            // Auras that hand TWO mana stay Ramp (Grafted Growth, Find the Path,
            // Discreet Retreat: 3 of 3 reviewed), and so does Wild Growth's extra one.
            + @"|(?<=\benchanted land loses all land types and abilities and has (?:""[^""\n]*"" and )?)"
            + @"""\{t\}(?:, pay \d+ life)?: add (?:\{[wubrgc]\}|one mana of any colou?r)\.?""");

        private static readonly Regex LandFromHandToPlay = Rx(
            @"(?<!non)lands? cards? from your hand[\w \/]{0,30}onto the battlefield");

        // …but not on a trigger only SOMEBODY ELSE's explore can fire: ruled
        // 2026-10-13 on Nicanzil, Current Conductor, untagged ("dipendono da
        // condizioni esterne, la carta di suo non è in grado di generarle"),
        // as Merfolk Cave-Diver is. (No card in the store explores on its own
        // AND carries this trigger, so no exception for one is written.)
        private static readonly Regex OnSomebodyElsesExplore = Rx(
            @"^whenever a creature you control explores[^\n]*", RegexOptions.Multiline);

        // The same principle for a mana ability GRANTED TO TOKENS on a card that
        // makes none: Jaheira, Friend of the Forest ("Tokens you control have
        // '{T}: Add {G}.'") untagged, ruled 2026-10-13. Insidious Roots and
        // Springleaf Parade make their own tokens and keep it.
        private static readonly Regex GrantedToTokens = Rx(@"\btokens you control have ""[^""\n]*""");
        private static readonly Regex MakesTokens = Rx(@"\bcreates?\b|\bamass\b|\bincubate\b|\bpopulate\b");

        // ONE mana granted to LANDS is a land's colour and fixes (see
        // ManaGrantedToLands); it ramps nothing, since the land already
        // tapped for one. Read 2026-10-15: Dune Chanter, Greenhouse, Preston
        // Garvey's Settlement, Wrenn and Realmbreaker and Spara's
        // Adjudicators are ManaFixing alone by hand, 5 of 5. TWO or three
        // mana granted (Grafted Growth, Discreet Retreat, Tectonic Split) is
        // Ramp, 3 of 3, and is not this.
        // "ALL lands have" is the same grant (Toxicrene, ManaFixing alone by
        // hand, read 2026-10-24).
        private static readonly Regex OneManaGrantedToLands = Rx(
            LandsGranted + @" [""']\{t\}: add " + OneManaOfAChoice + @"\.?[""']");

        // The lands a grant is handed to, and the one mana of a choice of
        // colours, shared by OneManaGrantedToLands (the whole quoted ability)
        // and ManaGrantedToLands (anywhere on the line).
        private const string LandsGranted =
            @"(?:\blands? you control have|\ball lands have|\benchanted land has|\btarget land gains)";

        private const string OneManaOfAChoice =
            @"(?:one mana of any colou?r|\{[wubrg]\}(?:, \{[wubrg]\})*,? or \{[wubrg]\})";

        // Lands out of a GRAVEYARD the card has just FILLED itself are Ramp,
        // ruled 2026-10-13: Blossoming Tortoise and Deeproot Wayfinder mill or
        // surveil and then return a land on every trigger, and Lumra mills four
        // and returns them all (3 of 3 reviewed). Without the self-fill the
        // graveyard's lands stay out — see LandOntoTheBattlefield.
        private static readonly Regex LandsBackAfterFillingTheGraveyard = Rx(
            @"\b(?:mill|surveil)[^.\n]{0,25}[,.] then (?:you may )?return [^.\n]{0,30}land cards? from your graveyard to the battlefield");

        // (?<!non) because "untap all NONLAND permanents" ends in the same
        // letters — the same word-boundary trap as islandwalk and noncreature.
        // Not the land you are about to ANIMATE ("untap target land you
        // control. It becomes an 8/8"): Silvanus's Invoker and Woodcaller
        // Automaton, untagged by hand, read 2026-10-15.
        // Nor lands untapped at the END STEP for a price of "you can't cast
        // spells until your next turn" (Innocuous Researcher, untagged; read
        // 2026-10-16): the mana is for instants you may not cast.
        // Nor a target that may as well be a CREATURE: Civic Gardener's attack
        // trigger "untap target creature or land" is untagged by hand, and so
        // is every reviewed "creature or land" (read 2026-10-30, 0 of 8 with
        // "target permanent"). A bare "untap target land" stays, 6 of 9.
        // "Untap TWO target lands" is the same, read 2026-12-08: Argothian Elder,
        // Ramp by hand and never proposed, the one reviewed card so worded;
        // Garruk Wildspeaker's +1 and Ley Weaver follow among the unreviewed. And
        // so is Turnabout's "untap all tapped permanents of that type" when land
        // is one of the types to choose (Ramp and Pacify by hand, the one card in
        // the store).
        private static readonly Regex UntapsLands = Rx(
            @"untap (?:target|all|x target|up to \w+ target|(?:two|three|four|five) target)"
            + @"(?! (?:creature or land|land or creature)\b)[\w ]{0,20}(?<!non)"
            + @"(?:lands?|forests?|islands?|swamps?|mountains?|plains)\b(?![\w ]{0,15}\. it becomes)"
            + @"(?![^\n]{0,40}\byou can't cast spells\b)"
            + @"|untaps all basic lands"
            + @"|\bchoose [^.\n]{0,30}\bland\.[^\n]{0,120}\buntap all tapped permanents of (?:that|the chosen) type");

        // THEIR lands tapped for your mana is a burst of mana that is the
        // card's point (the 2026-11-09 definition), read 2026-12-08: Piracy, Ramp
        // by hand and never proposed, the one card in the store worded so.
        private static readonly Regex TheirLandsTappedForYou = Rx(@"\byou may tap lands you don't control for mana");

        // A land out of an OPPONENT'S HAND is not Ramp, read 2026-11-10:
        // Rona, Tolarian Obliterator's "that source's
        // controller exiles a card from their hand at random. If it's a land
        // card, you may put it onto the battlefield under your control" is
        // Filter alone by hand — the card of theirs you get to play is a
        // hand attack at most, as Steal.md has a card of theirs played. The
        // same "if it's a land card" off YOUR library stays Ramp (8 of 8
        // reviewed: Risen Reef, Nadu, Lantern of Revealing). Counted broad,
        // a land from their hand put onto the battlefield: 1 reviewed,
        // untagged, none unreviewed. Oblivion Sower's lands from THEIR
        // LIBRARY are not this sentence and stay proposed.
        private static readonly Regex LandOutOfTheirHand = Rx(
            @"\bfrom (?:their|that player's|an opponent's) hand(?: at random)?\. if it's a land card, (?:you may )?put it onto the battlefield");

        // (?<!non) again, and for the third time this session: "search your
        // library for a NONLAND permanent card, put it onto the battlefield" is
        // Guardian Sunmare, and it is a tutor, not a fetch.
        private static readonly Regex LandOntoTheBattlefield = Rx(
            @"(?<!non)lands? cards?[\w ,'\/]{0,60}onto the battlefield"
            // Any PERMANENT card out of every hand includes the lands (Eureka).
            + @"|\beach player may put a permanent card from their hand onto the battlefield"
            // A search for a land SUBTYPE ALONE is not Ramp, RULED 2026-11-10
            // evening ("L'ho tenuto sulle carte che prendono anche terre base"),
            // which overturns the reading of that morning that counted "a Desert
            // / Cave / Gate card" as the word land: Colossal Rattlewurm and
            // Cosmium Confluence untagged, Sand Scout reached and
            // handed back. The subtype BESIDE a land stays, through the word
            // land: "basic land card or a Desert card" (Dance of the Tumbleweeds,
            // Map the Frontier, Navigation Orb, Scampering Surveyor, Explore the
            // Underdark: 5 of 5 reviewed put onto the battlefield are Ramp),
            // "basic land cards and/or Gate cards".
            + @"|search your library for[\w ,'\/]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain)"
            // Gap 60 -> 110 on 2026-11-05: "up to X basic land cards, where X is the
            // number of creatures attacking you, put those cards onto the battlefield
            // tapped" (Jaheira's Respite, Ramp by hand; Ramp.md: a land onto the
            // battlefield by any wording is Ramp). Measured as a family: 7 cards have
            // a gap of 61-110 characters, all the land put onto the battlefield.
            + @"[\w ,'\/]{0,110}onto the battlefield"
            // Three more wordings of the same land, read 2026-09-29, each a
            // reviewed card tagged Ramp and never proposed: the land DUG UP and
            // put onto the battlefield in a second sentence (Clifftop Lookout,
            // The Regalia); the search whose "put those / two of them onto the
            // battlefield" comes after a full stop (Point the Way, Viewpoint
            // Synchronization, Flourishing Bloom-Kin), the put coming straight
            // after the stop so a fallback "If you control a Dragon, put that
            // card onto the battlefield instead" stays out (Embermouth Sentinel,
            // ManaFixing — an "instead" lookahead was tried and turned nothing
            // red); and a LAND TOKEN made (Overlord of the Hauntwoods' Everywhere).
            //
            // NOT the lands of a GRAVEYARD returned "to the battlefield":
            // measured the same day at 1 reviewed card tagged Ramp (Lumra) out
            // of 8 — the human files them under Regrowth (Undergrowth Recon,
            // Pull Through the Weft), Reanimate (Sandman) or nothing (Aftermath
            // Analyst, Summon: Titan, Will of the Sultai). Lumra stopped being
            // the exception on 2026-10-13: a card that FILLS the graveyard
            // first is Ramp — see LandsBackAfterFillingTheGraveyard.
            // "Until you EXILE a land card" too (Venture Forth, Ramp by hand,
            // read 2026-10-24). And the put behind "If you do", read 2026-12-08:
            // Avenging Druid's land on damage to an opponent stays, as 9 of 9
            // reviewed lands put onto the battlefield on a hit are Ramp (the
            // 2026-11-12 ruling); it was the one never proposed.
            + @"|until you (?:reveal|exile) a land card\. (?:if you do, )?put that card onto the battlefield"
            // Lands searched, the opponent's pick binned, and "the REST onto the
            // battlefield tapped" (Elemental Teachings, +Ramp ruled 2026-11-10 on
            // the 11-09 definition: two lands in play; family of one).
            + @"|search your library for [^.\n]{0,80}\bland cards?\b[^\n]{0,200}\bthe rest onto the battlefield"
            // Gap 60 -> 80 and "both cards", read 2026-11-12, each the one
            // reviewed card that says it, Ramp by hand: "up to X basic land
            // cards, where X is the number of different powers among creatures
            // you control. Put those cards" (Celebrate the Harvest); a creature
            // exiled and a basic land searched, "Put both cards onto the
            // battlefield" (Sword of Hearth and Home, on combat damage: a land
            // outlasts the turn, and 21 of 21 reviewed lands put onto the
            // battlefield on an attack or a hit are Ramp).
            + @"|search your library for [^.\n]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain) cards?[^.\n]{0,80}\. "
            + @"put (?:those cards|them|one of them|two of them|both cards|that card|it) onto the battlefield"
            // …and the same put behind a CONDITION, "If an opponent controls more lands
            // than you, you may put that card onto the battlefield tapped" (Scholar of
            // New Horizons, Stoic Farmer: Ramp by hand, ruled 2026-11-05). Embermouth
            // Sentinel's "put that card onto the battlefield tapped INSTEAD" is the
            // fallback of a put on top and stays ManaFixing alone, so the "instead"
            // lookahead is needed here (the plain rule above has no condition to
            // lean on). Family: 2 tagged Ramp, 1 untagged (Embermouth, excluded).
            + @"|search your library for [^.\n]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain) cards?[^.\n]{0,60}\. "
            + @"(?:if [^.\n]{0,80}, )?(?:you may )?put (?:those cards|them|one of them|two of them|that card|it) "
            + @"onto the battlefield(?![^.\n]*\binstead\b)"
            // Read 2026-10-24, one reviewed card each, Ramp by hand: the lands
            // searched and then a d20 rolled, two of whose results put them onto
            // the battlefield (Druid of the Emerald Grove), and the lands each
            // OPPONENT searches and puts "onto the battlefield tapped under your
            // control" (Rootweaver Druid).
            + @"|search your library for [^.\n]{0,80}\bland cards?[^.\n]{0,40}, then roll a d20\.[\s\S]{0,200}"
            + @"\bput (?:those cards|one of those cards) onto the battlefield"
            + @"|\bthey each put [^.\n]{0,30}onto the battlefield tapped under your control"
            // A land CREATURE token is a land too (Awaken the Woods' Forest
            // Dryads), and so are the copies of a target land (Rebuild the
            // City); both Ramp by hand, read 2026-10-15. Not one counted by
            // COMMANDER casts, which a cube never makes (Jyoti, Moag Ancient,
            // untagged), as for Redirect.
            + @"|\bcreate [^.\n]{0,40}\bland (?:creature )?tokens?\b(?! for each time you've cast your commander)"
            + @"|\btarget land\. create [^.\n]{0,20}\btokens that are copies of it"
            // Lands searched out and EXILED, then put onto the battlefield one
            // at a time from exile (Omenpath Journey, Ramp by hand; 2026-10-16).
            + @"|search your library for [^.\n]{0,60}\bland cards?[^.\n]{0,40}, exile them[\s\S]{0,200}"
            + @"\bexiled with this \w+ and put it onto the battlefield");

        // …but the land handed to the player a removal spell was aimed at is
        // their consolation, not your ramp: Emergency Eject, Price of Freedom,
        // Sandworm, Divert Disaster all say "its controller creates a Lander".
        // TARGET player is not in it: you point the fetch at yourself, and the
        // one reviewed card written that way is Ramp (Fertilid's Favor, tagged
        // by the human on 2026-09-29), while "its controller" is 0 of 12.
        // Read 2026-10-24, untagged by hand: the land the OWNER of a
        // shuffled-away permanent finds on top (Audacious Swap, Removal alone).
        // NOT the lands EACH PLAYER short of them may search for after a sweep:
        // read here on 2026-10-24, overturned 2026-11-09 ("+Ramp"), Natural
        // Balance is Ramp — whoever casts it is usually the one under five
        // lands, and the lands are theirs, as Veteran Explorer's are.
        // Nor the lands an OPPONENT alone may put from their hand (Metamorphose,
        // Tempting Wurm, 2026-12-20); "each player" includes you and stays
        // (Show and Tell).
        private static readonly Regex LandForSomebodyElse = Rx(
            @"its controller (?:creates|may search|searches|puts)"
            + @"|(?:that|defending) player (?:creates|may search|searches|puts)"
            + @"|\bif it's a land card, they put it onto the battlefield"
            + @"|\b(?:that|each) opponent may put [^.\n]{0,80}\bland cards? from their hand onto the battlefield");

        // A Treasure is a Lotus Petal in token form, so it always FIXES. Whether
        // it also RAMPS is a question of how many you get: one, once, is a rider
        // — the same line already drawn for the Clue. Ruled 2026-09-18.
        // A GOLD token is the same Lotus Petal, ruled 2026-12-24 (Gild, King Macar).
        private static readonly Regex MakesATreasure = Rx(@"(?:treasure|gold) token");

        // A POWERSTONE is Ramp however many and however made — 11 of 11
        // reviewed cards that make one carry the tag, one at a time included
        // (Powerstone Engineer, Horned Stoneseeker), unlike the Treasure. Read
        // 2026-10-13 without its reminder text, where Mishra, Lost to
        // Phyrexia's mode, The Brothers' War's chapter and Hall of Tagsin (a
        // land, after the land strip) print it bare. Not one handed to the
        // controller of something destroyed (Cityscape Leveler).
        private static readonly Regex MakesAPowerstone = Rx(@"\bcreates? [^.\n]{0,30}\bpowerstone tokens?");
        private static readonly Regex PowerstoneForSomebodyElse = Rx(@"(?:its|their) controller creates [^.\n]{0,30}powerstone");

        // …but a Treasure a created TOKEN makes is the token's, ruled 2026-09-29
        // on There and Back Again ("non crea Treasure ma li crea il token che
        // viene creato solo quando muore"): Smaug's fourteen Treasures are
        // Smaug's, as a token's damage and a token's drain already were (Burn,
        // see DamageFromSomethingItMade). The quotes of a token created "with"
        // an ability are blanked before either Treasure question is asked.
        // Three cards in the store are written this way — There and Back
        // Again, Fable of the Mirror-Breaker, Diabolical Salvation — and none
        // makes a Treasure outside the token's quotes.
        private static readonly Regex TreasureATokenMakes = Rx(
            @"\btokens? with [^""\n]{0,60}""[^""]*\btreasure\b[^""]*""");

        // An ELDRAZI SPAWN or SCION is a Treasure, ruled 2026-11-09 ("Come i
        // Treasure"): a token whose point is "Sacrifice this token: Add {C}".
        // So the Treasure's line holds for it — several at once or made by an
        // activation is Ramp, one once is a rider, one per trigger never — and
        // Spawnbed Protector's two Scions at every end step are Ramp, as
        // Spawn-Gang Commander's three when cast are. Before this they were
        // read as the token's own mana and never the card's (Chittering
        // Dispatcher, 2026-09-29; 2 of 21 reviewed tagged). Rewritten to a
        // Treasure token, with its quoted ability, before TreasureAlsoRamps is
        // asked; Tokens is not touched, the Spawn is still a creature.
        private static readonly Regex SpawnOrScionToken = Rx(
            @"\b(?:\d+/\d+ )?colorless eldrazi (?:spawn|scion) creature (tokens?)"
            + @"(?: with ""sacrifice this token: add \{c\}\.?"")?");
        // Past five as well: Ancient Adamantoise dies into ten, Ramp by hand.
        private static readonly Regex SeveralTreasures = Rx(
            @"creates? (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) (?:tapped )?treasure tokens"
            + @"|creates? (?:that many|a number of) (?:tapped )?treasure tokens"
            + @"|(?:two|three|four|\d+) (?:tapped )?treasure tokens");

        // A Treasure handed to SOMEBODY ELSE is their mana, not yours: An
        // Offer You Can't Refuse ("Its controller creates two Treasure
        // tokens"), Erestor of the Council ("each opponent who voted … creates
        // a Treasure token") and Blooming Blast's gift, all three without
        // Ramp or ManaFixing by hand, read 2026-10-15 — the Lander's reading
        // (LandForSomebodyElse). "You and target opponent each create" is
        // yours too, and Gonti's "that player" is whoever casts your stolen
        // cards; neither is here. The reminder that follows goes with it.
        // "Target opponent creates X Treasure tokens, where X is …" too (Vazi,
        // Keen Negotiator, CardAdvantage and Buff by hand, read 2026-10-24).
        // "AN opponent creates two Treasure tokens" too (Ingenious Mastery,
        // CardAdvantage alone by hand, read 2026-11-12).
        private static readonly Regex TreasureForSomebodyElse = Rx(
            @"(?:\bits controller|\beach opponent [^.,\n]{0,50}?) creates? [^.\n]{0,20}\btreasure tokens?\.(?: \([^)\n]*\))?"
            + @"|\b(?:target|an) opponent creates [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?"
            + @"|\bgift an? treasure\b(?: \([^)\n]*\))?"
            // A sentence that opens "They create a Treasure token" hands it to the
            // opponent the sentence before it named (Vraska, the Cutting Glare:
            // "destroy target permanent an opponent controls. They create a
            // Treasure token.", RemovePermanent alone by hand 12-09, ruled
            // 2026-12-12). Only a sentence of its own: Pain Distributor's ", they
            // create" is the player who cast the spell, each player's, and is
            // ManaFixing by hand.
            + @"|(?<=\. )they create [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?");

        // A Treasure in a quoted ability a creature has UNTIL END OF TURN is
        // the borrowed creature's, for one attack: Furnace Reins steals a
        // creature and hands it "whenever this creature deals combat damage
        // …, create a Treasure token", Steal alone by hand (2026-10-16). The
        // reminder that follows goes with it.
        private static readonly Regex TreasureForATurn = Rx(
            @"until end of turn, it gains [^""\n]{0,30}""[^""\n]*\bcreate a treasure token\.?""\.?(?: \([^)\n]*\))?");

        // Mana that fixes no colour, read 2026-10-16 from two cards proposed
        // ManaFixing and untagged by hand: an ability that makes the very
        // colour it is PAID in (Sunken Palace's "{1}{U}, {T}, Exile seven cards
        // from your graveyard: Add {U}", whose point is the copy), and one mana
        // of any colour as a RIDER on a recursion (Tamiyo, Seasoned Scholar's
        // "If it's a green card, add one mana of any color"). Blanked and the
        // card asked again.
        private static readonly Regex NoColourFixed = Rx(
            @"^[^\n:]*\{([wubrg])\}[^\n:]*: add \{\1\}[^\n]*"
            + @"|\bif it's an? \w+ card, add one mana of any colou?r\.?",
            RegexOptions.Multiline);

        // "A Treasure FOR EACH" is several at once on a spell or an enters
        // trigger (Covetous Elegy), and one per trigger on a trigger that
        // fires again (Edward Kenway, whose Ramp the human took off on 09-23).
        // …and the count first, "FOR EACH of those cards that has the same mana
        // value as another card revealed this way, create a Treasure token"
        // (Vault 21: House Gambit's chapter III, Ramp by hand). Read 2026-10-16,
        // on a CHAPTER only: a spell's "for each mana from a Desert spent …,
        // create a tapped Treasure token" is Cataclysmic Prospecting's rider,
        // and Tivit's "for each bribery vote" a vote's, both untagged.
        private static readonly Regex TreasureForEach = Rx(
            @"treasure tokens? for each"
            + @"|^[ivx]+(?:, [ivx]+)* — [^\n]*\bfor each [^.\n]{0,100}, create (?:a|one) (?:tapped )?treasure token",
            RegexOptions.Multiline);

        // Treasures counted by the EXCESS DAMAGE a removal spell dealt are the
        // spell's rider, however many: Bottle-Cap Blast and Hell to Pay, both
        // left without Ramp by the human on 2026-09-23.
        private static readonly Regex TreasuresForExcessDamage = Rx(
            @"[^.\n]*(?:\bexcess\b[^.\n]*\btreasure tokens?|\btreasure tokens?[^.\n]*\bexcess\b)[^.\n]*");

        // An ACTIVATED ability that makes a Treasure: a cost, then a colon, on
        // the same line as the token — or the same ability GRANTED in quotes
        // (Bootleggers' Stash's lands "{T}: Create a Treasure token"). See
        // TreasureAlsoRamps.
        // Not one that SACRIFICES the card: it makes its one Treasure once,
        // a rider (Volatile Fault, Contested Game Ball, untagged by hand),
        // ruled 2026-10-15 ("No Ramp") against Pictures of Spider-Man and
        // Reckless Lackey, tagged by hand before the 09-18 families ruling.
        // Read 2026-10-24 by the same ruling, ManaFixing alone by hand: one that
        // EXILES the card from the graveyard (Halo Scarab), and the one Treasure
        // made when the last counter is gone (Reckoner Bankbuster).
        // Read 2026-11-05 by the same ruling: one that DISCARDS the card itself,
        // "{U/R}{U/R}, Discard this card: Create a Treasure token" (Magma Opus,
        // untagged for Ramp by hand: the Treasure is the rider of a card cast for
        // its other halves). Family: Magma Opus reviewed untagged; Creative
        // Outburst and Elemental Masterpiece, unreviewed, lose the proposal.
        private static readonly Regex ActivatedTreasureMaker = Rx(
            @"^(?![^\n]*\b(?:sacrifice (?:this (?:land|artifact|creature|enchantment)|it)|exile this card from your graveyard|discard this card"
            + @"|if there are no \w+ counters on this \w+, create a treasure)\b)[^\n:""]{1,70}:[^\n]*\btreasure tokens?\b"
            + @"|""[^""\n:]{1,60}:[^""\n]*\btreasure tokens?\b",
            RegexOptions.Multiline);

        // The Treasure's own reminder text carries "{T}, Sacrifice this token:",
        // which would make every Treasure card read as repeatable.
        private static readonly Regex TreasureReminderText = Rx(@"\(it's an artifact with[^)]*\)");

        // Mana that costs mana converts colour, it does not add any — unless it
        // hands back more than it took. See EveryManaAbilityIsPaidAndPoor.
        //
        // The cost is any MANA symbol, generic or coloured: Fire Sprites asks
        // {G} for its {R} and is the plainest card in the family, so a pattern
        // that only read {2} would have missed the whole point. {X} is mana
        // too, read 2026-10-13: Wizard's Rockets pays X for X in any
        // combination of colours, and is ManaFixing alone by hand.
        // Two for {2} is not more: Guild Globe's "{2}, {T}, Sacrifice this
        // artifact: Add two mana of different colors" is ManaFixing alone by
        // hand (read 2026-10-30, the only reviewed card paying {2} for two).
        // "{B} for each" is X written another way, read 2026-12-08 with
        // LandCountsTheBoard: Cabal Coffers and Magus of the Coffers, whose one
        // mana ability is "{2}, {T}: Add {B} for each Swamp you control"
        // (unreviewed); the paid station lines of Evendo and Uthros are Ramp by
        // hand.
        private static readonly Regex PaidManaAbility = Rx(
            @"^[^\n:]*\{[\dwubrgx]\}[^\n:]*: add ", RegexOptions.Multiline);
        private static readonly Regex PaidManaGivesBackMore = Rx(
            @"^(?![^\n:]*\{2\}[^\n:]*: add two )[^\n:]*\{[\dwubrg]\}[^\n:]*: add "
            + @"(?:(?:two|three|four|five|x|\d+) |\{[wubrgc]\} for each )",
            RegexOptions.Multiline);

        // The symbols a paid ability adds, set against what it costs: more symbols
        // than mana paid is more mana (Signets, Eggs that pay {1} for two); the SAME
        // number is a trade and adds none, read 2026-11-05 under the 2026-10-30
        // ruling (Guild Globe) for Jenson Carthalion, Druid Exile's "{5}, {T}: Add
        // {W}{U}{B}{R}{G}" (reviewed 11-03 without Ramp). Until then any run of two
        // symbols counted as more. Family measured: the equal-cost lines are Jenson,
        // Coal Golem (reviewed 09-04 Ramp + ManaFixing, handed back), five Eggs
        // (Darkwater, Mossfire, Shadowblood, Skycloud, Sungrass), Kaleidostone and
        // Crystal Quarry (a land, ManaFixing alone); the lines that cost LESS than
        // they add stay Ramp (Signets, Codie, Cormela).
        private static readonly Regex PaidManaSymbolRun = Rx(
            @"^([^\n:]*\{[\dwubrg]\}[^\n:]*): add ((?:\{[wubrgc]\}){2,})", RegexOptions.Multiline);

        // Swapping ONE land for ONE land moves no mana: Renewal sacrifices a
        // land to fetch a land and was hand-tagged ManaFixing alone. The count
        // is the whole test — Harrow pays one land for TWO and is Ramp, so a
        // veto that only read the cost would have thrown it out.
        //
        // The Lander token is NOT in this family and is deliberately left alone:
        // it fetches a real land onto the battlefield, and the 17 reviewed cards
        // that make one are all hand-tagged Ramp. Blanking the token's reminder
        // text was tried on 2026-09-18 and lost every one of them.
        //
        // The swap is the colour, though: Renewal's one land for one is
        // ManaFixing, read as such 2026-10-15.
        // …and a land sacrificed by an ACTIVATION for one land (Elvish Reclaimer,
        // Tutor and ManaFixing by hand, read 2026-10-24).
        // Any land card, by a spell as by an activation (Crop Rotation, keeping
        // Tutor; 2026-12-20), and five lands for one of each basic type
        // (Gaea's Balance, 2026-12-13) fix the same way.
        private static readonly Regex PaysALandForTheLand = Rx(
            @"as an additional cost to cast this spell, sacrifice a land"
            + @"[\s\S]{0,140}search your library for an? (?:basic )?land card"
            + @"|\bsacrifice an? land: search your library for an? (?:basic )?land card, put it onto the battlefield"
            + @"|\bsacrifice five lands\.\s*search your library for a land card of each basic land type");

        // …and lands sacrificed for the lands among the cards they reveal is
        // the same swap, X for at most X: Hew the Entwood, Cheat alone by
        // hand, read 2026-10-15.
        // So are lands sacrificed for as many lands searched, Scapeshift's "up
        // to that many" (2026-12-20), which fixes as well (the ManaFixing
        // table). Genesis Device says it after a colon and keeps the Ramp of
        // the land it fetches as it enters.
        private static readonly Regex SwapsLandsForLands = Rx(
            @"^sacrifice any number of lands\.[^\n]*\bland cards chosen this way onto the battlefield"
            + @"|^sacrifice any number of lands\. search your library for up to that many land cards"
            // Every permanent shuffled away and as many cards revealed (Warp World).
            + @"|^each player shuffles all permanents they own into their library, then reveals that many cards",
            RegexOptions.Multiline);

        // See the ManaFixing rule-table entry for the ruling these two carry.
        // Read 2026-10-15 to "put it on top" (Silver Deputy, ManaFixing by
        // hand). Read across a full stop as well, for Aang's Journey's
        // "…and a Shrine card. Reveal those cards, put them into your hand",
        // and rejected the same day: it reached Tithe and Analyze the Pollen,
        // both reviewed without the tag, for the one card. Read again
        // 2026-10-16 with "REVEAL THOSE CARDS" only: Tithe's two Plains to
        // hand fix like Gift of Estates' three, and Tithe was handed back with
        // it, while Analyze the Pollen's "creature or land card. Reveal THAT
        // card" stays out. Then ruled 2026-12-13 (ManaFixing.md): "Analyze the
        // Pollen, 'Search your library for a basic land card. If evidence was
        // collected, instead search your library for a creature or land card.
        // Reveal that card, put it into your hand', Tutor by hand: the basic
        // land to the hand is this tag, as on Stoic Farmer's other branch" (and
        // it keeps Tutor): the last alternative below reads it. Measured
        // 2026-12-14: the wording "a basic land card. If …, instead search your
        // library for …" matches Analyze the Pollen alone, 0 of 1 tagged.
        // A NONLAND card searched is a tutor, never a land (Night Dealings,
        // 2026-12-17).
        private static readonly Regex LandSearchToHand = Rx(
            @"search your library for[\w ,'-]{0,60}(?:(?<!non)land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,40}card[\w ,'-]{0,40}put (?:it|that card|those cards|them) into your hand"
            + @"|search your library for[\w ,'-]{0,60}(?:land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,40}cards?\. reveal those cards, put them into your hand"
            // The land that goes to HAND on the other branch of a condition: "Search
            // your library for a Plains card and reveal it. If an opponent controls
            // more lands than you, put it onto the battlefield tapped. Otherwise,
            // put it into your hand" (Stoic Farmer, named 2026-11-05: ManaFixing
            // as well, a basic or a "Plains card" alike; ManaFixing.md, a land
            // searched to hand). Only a land, never "creature or land card"
            // (Archdruid's Charm is Ramp and Tutor). Family: 2 cards, both tagged
            // (Scholar of New Horizons the other). The split of Boreas Charger is
            // LandSearchSplitToHand, below.
            + @"|search your library for an? (?:basic )?(?:land|plains|island|swamp|mountain|forest) card(?: and reveal it)?\."
            + @"(?: [^.\n]{0,100}\.)? (?:otherwise|if you don't put[^.\n]{0,60}),? put (?:it|that card) into your hand"
            // The basic land of the FIRST branch, when the other branch is a wider
            // search that also ends in the hand (Analyze the Pollen, 2026-12-13).
            + @"|search your library for an? basic land card\. [^.\n]{0,60}, instead search your library for [^.\n]{0,60}\."
            + @" reveal that card, put it into your hand");
        // Several basic lands put on top fix as one does (Scouting Trek, 2026-12-15).
        private static readonly Regex LandSearchToTop = Rx(
            @"search your library for[\w ,'-]{0,60}(?:land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,60}put (?:that card|it|them) on top");

        // The CULTIVATE split, ruled 2026-11-10 ("Ramp+MF a tutte"): "put one
        // onto the battlefield tapped and the other into your hand" is Ramp for
        // the land in play and ManaFixing for the land in hand, as the land to
        // hand has been since 2026-09-18. Before the ruling the reviewed cards
        // were 1 of 6 (Druid of the Emerald Grove the one; Flare of Cultivation,
        // Navigation Orb and Bloomvine Regent named, Flourishing Bloom-Kin and
        // Viewpoint Synchronization handed back). "The rest" too (Boreas
        // Charger, Nissa's Pilgrimage), and "two of them onto the battlefield".
        // Only a LAND search: Nissa, Nature's Artisan's "put all land cards
        // from among them onto the battlefield and the rest into your hand"
        // sends the rest that are not lands, and stays out. The middle may
        // cross into a d20 table (Druid's "9 or less | Put those cards into
        // your hand"), and nowhere else past a line.
        private static readonly Regex LandSearchSplitToHand = Rx(
            @"search your library for[\w ,'/-]{0,60}(?:land|plains|island|swamp|mountain|forest)[\w ,'/-]{0,40}cards?\b"
            + @"(?:[^\n]|\n(?=[^\n|]{1,12}\| )){0,200}?"
            + @"(?:\bput (?:those cards|them) into your hand|\bonto the battlefield[^.\n]{0,60}\band the (?:other|rest) into your hand)");

        // A mana ability that costs nothing but the tap is a mana SOURCE: the
        // card is Ramp, and the colour it happens to make is a property of the
        // source rather than a service it performs for you. Pay MANA on top and
        // it converts colour instead of making it, which IS the job: Celestial
        // Prism, Mana Prism, Standing Stones. (Until 2026-09-29 any price on
        // top converted — a life, the tap of another permanent, Gene Pollinator;
        // ruled that day "solo il mana converte", ManaFixing.md, and
        // ActivatedAdd below enforces it.) Measured 2026-09-18 over the 5,035
        // reviewed cards: a bare {T} for any colour was tagged 2 of 28 (7.1%),
        // the same line behind a cost 11 of 12 (91.7%); for a choice of two
        // colours, 0 of 3 against 6 of 6. Worth 21 on its own.
        //
        // LANDS are exempt and never asked — "{T}: Add one mana of any color" on
        // a land was tagged 17 of 17, because a land makes no mana you did not
        // already have and the colour is the only thing it gives you.
        private static readonly Regex FixesColourOnThisLine = Rx(
            @"mana of any (?:one )?color|add \{[wubrg]\} or \{[wubrg]\}|add \{[wubrg]\}, \{[wubrg]\}"
            + @"|mana in any combination of colou?rs"
            // …and of TWO named colours from a STORAGE land, read 2026-12-12 off the
            // Time Spiral ones ("Remove X storage counters from this land: Add X
            // mana in any combination of {W} and/or {U}"): Calciform Pools,
            // Dreadship Reef, Fungal Reaches, Molten Slagheap and Saltcrusted Steppe,
            // ManaFixing and Ramp by hand on 12-09 (5 of 5, none untagged). The
            // wording alone, off a storage land, was measured and rejected: it
            // gave ManaFixing to Burnt Offering (a sacrifice) and Vivi Ornitier
            // ({0}), Ramp by hand without it (0 of 2 tagged).
            + @"|storage counters from this land: add x mana in any combination of \{[wubrg]\} and/or \{[wubrg]\}");

        // Mana a TRIGGER adds for nothing is a source too, ruled 2026-10-13
        // ("free any colour = source"): Nissa, Resurgent Animist's landfall
        // mana is Ramp alone, as Lotus Cobra's is, and Muerra's was untagged by
        // hand; Outcaster Trailblazer, tagged on 09-23, went back for review.
        // (A guard for a trigger that charges mana on the same line was
        // written and dropped: no card in the store says it.)
        // "Its controller adds an additional one mana of any color" when the
        // enchanted land is tapped is the same free trigger, read 2026-10-15:
        // Blighted Burgeoning and Buried in the Garden are Ramp alone by hand.
        // The mana may open the trigger's next sentence, read 2026-11-10 from
        // Coalition Relic's "remove all charge counters from this artifact. Add
        // one mana of any color for each": counters stored by a bare tap.
        private static readonly Regex FreeTriggeredAdd = Rx(
            @"^(?:[\w' ]+ — )?(?:when|whenever|at the beginning)\b[^\n:]*?(?:, |\. )(?:its controller adds|add) ");

        // Anchored at the start of the line, or at the start of a QUOTED ability
        // granted to something else ("Other permanents you control have \"{T}:
        // Add one mana of any color.\"") — which is the same bare tap, one step
        // removed. A cost in front of the tap defeats both, which is the point:
        // "{1}, {T}: Add one mana of any color" contains no such opening.
        // An ABILITY WORD in front of the tap changes nothing — Glistening
        // Sphere's "Corrupted — {T}: Add three mana of any one color" is the
        // same bare tap behind a condition, and the human took ManaFixing off it
        // on 2026-09-29.
        private static readonly Regex BareTapAdds = Rx("^(?:[\\w' ]+ — )?\\{t\\}: add |\"\\{t\\}: add ");

        // Any activation that adds mana — a cost, a colon, "add" — at the start
        // of the line (behind an ability word) or of a quoted ability. Whether
        // its cost holds mana is PaidManaAbility's question. Ruled 2026-09-29
        // ("solo il mana converte"): the human had taken ManaFixing off Haunted
        // Screen (a life), Solar Transformer (energy) and Lotus Ring (a
        // sacrifice), and Supportive Parents, The Cabbage Merchant, The Warring
        // Triad and Molt Tender were Ramp alone, against the 2026-09-18 reading
        // that ANY price on top converts colour (Gene Pollinator, Baylen).
        // "Target player adds" is the same add, read 2026-10-15: Bigger on the
        // Inside and The Warring Triad are Ramp alone by hand.
        private static readonly Regex ActivatedAdd = Rx(
            "^(?:[\\w' ]+ — )?[^\\n:\"]{1,70}: (?:target player adds|add) |\"[^\"\\n:]{1,70}: (?:target player adds|add) ");

        // …except a mana ability GRANTED TO LANDS, which is a land's colour and
        // always fixes (Dune Chanter, Greenhouse, Preston Garvey's Settlement,
        // all three ManaFixing by hand) — the land exemption one step removed.
        // ONE mana of any colour: Tectonic Split hands the lands "three mana of
        // any one color", which triples them and is Ramp alone by hand.
        // A choice of colours granted to "target land" is the same, read
        // 2026-10-15: Spara's Adjudicators' "{T}: Add {G}, {W}, or {U}",
        // ManaFixing by hand.
        private static readonly Regex ManaGrantedToLands = Rx(LandsGranted + @"\b[^\n]*\badd " + OneManaOfAChoice);

        private static readonly Regex SacrificesATokenForMana = Rx(@"sacrifice an? (?<token>[\w-]+) token: add ");

        // The untap lock written about the card itself. "Target creature doesn't
        // untap during its controller's next untap step" (Frozen Solid) does NOT
        // match, so a real lock keeps the tag.
        // "During YOUR untap step" is the tell that settles the rest: a real lock
        // reads "during ITS CONTROLLER'S next untap step" (Frozen Solid), so it
        // still keeps the tag. The pronoun form — Apes of Rath's "whenever this
        // creature attacks, IT doesn't untap" — and the card naming itself —
        // Merieke Ri Berit — are the same self-tax written two other ways.
        // Read 2026-10-16: an EQUIPMENT's lock holds down the creature it is
        // equipped to, which is yours (T-45 Power Armor, untagged; Cement Shoes,
        // Vulshok Gauntlets and Heavy Arbalest among the unreviewed), and so
        // does an Aura's once the creature is put under your control (Dance of
        // the Dead). Shield of the Righteous locks the creature equipped one
        // BLOCKS and is not this. Nor is the pronoun when the sentence names the
        // ENCHANTED or the COPIED creature first (Stunning Strike's "as long as
        // enchanted creature isn't legendary, it doesn't untap", Wall of Stolen
        // Identity's "tap the copied creature and it doesn't untap"), both
        // tagged; read 2026-10-27.
        // Nor is the pronoun the sentence after "Tap THAT CREATURE.", read
        // 2026-11-05 on Scion of Stygia's d20 table row ("10—20 | Tap that
        // creature. It doesn't untap during its controller's next untap
        // step", Pacify by hand): the victim was named by the card's own
        // earlier choice, as "Tap target creature. It doesn't untap" names it
        // (Chill of the Grave, whose bare tap in front of the pronoun already
        // kept the tag). The one reviewed card written so. The combat-damage
        // trigger "tap that creature AND it doesn't untap" (Kashi-Tribe
        // Warriors, unreviewed; Frostwalk Bastion, Tokens alone by hand) is
        // NOT read here.
        // …unless "that creature" is a TARGET the card named before, read
        // 2026-11-12 on Code of Constraint ("Target creature gets -4/-0 until
        // end of turn. … Addendum — … tap that creature and it doesn't untap
        // during its controller's next untap step", Pacify by hand; the one
        // reviewed card written so). Still not when the tap follows the card's
        // own COMBAT damage (Matsu-Tribe Decoy's lure names a target creature
        // first, and its lock is Kashi-Tribe Warriors' trigger).
        private static readonly Regex SelfUntapClause = Rx(
            @"th(?:is|e) (?:artifact|creature|permanent|enchantment|land|vehicle)[\w ]{0,25}does(?:n'?t| not) untap"
            + @"|(?<!(?:enchanted|copied) creature[^.\n]{0,40})(?<!\btap that creature\. )"
            + @"(?<!\btarget creature\b[\s\S]{0,200}(?<!combat damage to a creature, )\btap that creature and )\bit does(?:n'?t| not) untap"
            + @"|does(?:n'?t| not) untap during your (?:next )?untap step"
            + @"|(?m:^)equipped creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap"
            + @"|under your control[\s\S]*\nenchanted creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap");

        // ---- Buff: how big, how often, and whether it is the point ----------
        //
        // Ruled 2026-09-25, from the human's own rule of the day before: "Buff
        // only if repeated, or static/permanent (not tribal), or at instant
        // speed, or over an area, or +5/+5 or more; a single one has to be
        // bigger than +1/+1 or have more than one target." The last clause
        // meant ONE-SHOT, not one target — the human's re-review of Buff that
        // day kept Expanding Ooze and Sample Collector (one counter, one target,
        // every attack) and Fae Flight (+1/+0, permanent). Three rulings then
        // settled what "small" covers, all of them asking what the card is FOR:
        //
        //   B1  a one-shot at sorcery speed, +1/+1 or one counter, is not Buff
        //       when the card does anything else. "La carta non ha quello
        //       scopo" — most are creatures entering. A spell that is only the
        //       pump keeps it (Honor; see the end of PumpCounts).
        //   B2  at instant speed it is Buff only when the pump IS the card:
        //       Gift of the Viper and Guided Strike, but not Magic Damper or
        //       Lightfoot Technique, which are Protection with a rider. Read as
        //       "the card carries no other effect tag".
        //   B3  a small REPEATED pump on a CREATURE is not Buff either — "an
        //       extra of a creature you judge as a whole". On a noncreature the
        //       pump is the card (Firebreathing, Innkeeper's Talent) and stays.
        //
        // And a BITE is Removal alone at any size: the pump in Felling Blow and
        // Bite Down on Crime is how the removal is aimed, not a Buff of its own.
        //
        // 105 hand tags moved with the ruling (64 B3, 27 B1, 8 B2, 5 bites, and
        // one self-pump found on the way).
        // Asked per ability, with modal bullets read on their own when they
        // carry their own trigger (Hollowmurk Siege's "Abzan — Whenever you
        // attack"). Only the pumps THIS reading recognises are judged: a double
        // strike grant or a base P/T is left standing, and the strip-and-re-ask
        // at the end lets it keep the tag.
        private static readonly Regex PumpNumbers = Rx(
            @"\bgets? \+(?<a>\d+|x)/\+(?<b>\d+|x)|\bgets? \+(?<a>\d+|x)/[-+]0\b|\bgets? [-+]0/\+(?<b>\d+|x)");

        // "Until end of turn" can stand between the pump and its count: Hunger
        // of the Nim's "gets +1/+0 until end of turn for each artifact you
        // control" read as a lone +1/+0 until 2026-09-25. No reviewed card moved
        // with it; five unreviewed proposals did.
        private static readonly Regex PumpForEach = Rx(@"\bgets? \+\d+/\+(?:\d+|0)(?: until end of turn)? for each");

        // BOLSTER is the same counters with the target chosen for you
        // (Sandsteppe War Riders, 2026-10-14).
        private static readonly Regex PumpCounters = Rx(
            @"\b(?:put|puts|distribute|with)(?: an additional| additional)? "
            + @"(?<n>a|an|one|two|three|four|five|six|seven|x|that many|\d+)(?: additional)? \+1/\+1 counters?"
            + @"|\bbolster (?<n>\d+|x)\b");

        // A ROLE is an Aura that pumps, made already attached: Monster, Royal,
        // Sorcerer, Virtuous, Wicked and Young Hero all give +1/+1 or better.
        // The CURSED Role sets a 1/1 base and is Pacify's. Read like a small
        // permanent pump on whatever it is attached to (2026-10-14): Become
        // Brutes, Gylwain, Ellivere and Spellbook Vendor tagged, the one-shots
        // on a creature entering (Charmed Clothier, Redtooth Genealogist) not.
        private static readonly Regex GivesARole = Rx(
            @"create (?:a|an) (?:monster|royal|sorcerer|virtuous|wicked|young hero) role tokens? attached to");

        // "Enters with" is bare on purpose: the card's own counters are written
        // "Ghave enters with five +1/+1 counters on it" as often as "this
        // creature enters with", and the area form ("each other creature …
        // enters with") never reaches here as a single-target pump. The one
        // subject it must refuse is the creature just CAST: Communal Brewing's
        // "whenever you cast a creature spell, THAT CREATURE enters with X
        // additional +1/+1 counters" is the whole card, and was blanked as a
        // self-pump until 2026-09-25.
        private static readonly Regex PumpOnItself = Rx(
            @"\bthis (?:creature|permanent|vehicle|spacecraft) gets\b|\+1/\+1 counters? on this\b|(?<!\bthat creature )\benters with");

        // "It gets" is the card only when the CLAUSE in front of it is about the
        // card: Slimy Piper's "whenever THIS CREATURE attacks, it gets +1/+1",
        // Leonin Den-Guard's "as long as this creature is equipped, it gets",
        // valiant's "whenever this creature becomes the target …, put a +1/+1
        // counter on it", and exert's "when you do, it gets". The same pronoun
        // is somebody else in "whenever ENCHANTED CREATURE becomes blocked, it
        // gets +4/+0" (Bestial Fury), "whenever A CREATURE you control attacks
        // alone" (Team Avatar) and "target creature gets +3/+3 … It gets an
        // additional +2/+2" (Growth Cycle). Read by clause because two looser
        // tries each broke a different set: the bare pronoun took the tag off
        // seven reviewed cards, and "the card is mentioned and nobody else is"
        // gave it to every equipped-only self-pump in the store.
        // Also "… you may pay {E}. IF YOU DO, it gets +2/+2" (Riparian Tiger)
        // and a cost paid out of the card itself: "Remove two +1/+1 counters
        // FROM THIS CREATURE: It gets +4/+4" (Sawtooth Thresher). The same cost
        // written with the card's NAME is asked in EveryPumpIsBesideThePoint.
        private static readonly Regex PronounIsTheCard = Rx(
            @"(?:whenever|when|as long as|if) this (?:creature|permanent|vehicle|spacecraft)(?! or )[^.,]{0,120},\s*"
            + @"(?:you may [^.]{0,60}\.\s*if you do,\s*)?(?:it gets|put [^.]{0,40}counters? on it\b)"
            + @"|exert this (?:creature|vehicle)[^.]{0,60}\.\s*when you do, it gets"
            + @"|from this (?:creature|permanent|vehicle|spacecraft)[^:\n]{0,20}:\s*it gets");

        // The area has to be what GETS the pump. A bare "creatures you control"
        // was in here and read Hundred-Battle Veteran's condition ("three kinds
        // of counters among creatures you control") as the beneficiary of the
        // +2/+4 it gives itself.
        private static readonly Regex PumpOverAnArea = Rx(
            @"\b(?:[\w-]+ )?creatures(?: [\w' ,-]{0,40})? get\b|\beach (?:other )?[\w -]{0,25}creature\b|\bon each\b"
            + @"|\ball creatures\b");

        private static readonly Regex PumpOnSeveral = Rx(
            @"\b(?:two|three|one or two|up to two|up to three|up to x|any number of|x|each of up to \w+) (?:other )?target|\ba third target"
            + @"|\beach of up to\b|\bdistribute\b");

        private static readonly Regex PumpIsPermanent = Rx(@"\b(?:enchanted|equipped) (?:creature|permanent)s? (?:gets?|has)\b");

        // Whole words: "Otherwise" is not "other" (Lily Bowen's upkeep doubles
        // its own counters, 2026-10-16).
        private static readonly Regex PumpNamesSomebody = Rx(@"\b(?:target|another|other)\b");

        // The pump that aims a removal spell: "it deals damage equal to its power
        // to target creature", "then it fights".
        private static readonly Regex Bite = Rx(@"deals? damage equal to (?:its|their|that creature's) power|\bfights?\b");

        // The NAME of a mode is no fight: You're Ambushed on the Road's
        // "• Stand and Fight — Target creature gets +1/+3 until end of turn"
        // read as a bite and lost its pump (Buff and Protection by hand,
        // 2026-11-05; the two other cards with the word in a mode label are
        // unmoved: Summon: Magus Sisters, whose "Fight!" bullet IS a fight and
        // whose Buff comes from another, and School Daze, which has no pump).
        // Blanked for Bite and for AnswerOrShieldOnTheSameLine, which share
        // the word.
        private static readonly Regex ModeLabel = Rx(@"^\s*•[^—\n]{1,40} — ");

        // Counters that ARE a body rather than a pump on one, ruled Tokens and
        // not Buff on 2026-09-25: Case of the Filched Falcon puts four on a
        // noncreature artifact that "becomes a 0/0 Bird creature", and
        // Valgavoth's Onslaught puts X on the bodies it has just manifested.
        // "Those creatures" has to be bodies the same sentence MADE: the bare
        // phrase also ends Biogenic Upgrade and Omnivorous Flytrap ("distribute
        // … then double the counters on those creatures") and Smile at Death,
        // which returns two creatures and pumps them — all three Buff.
        private static readonly Regex CountersMakeTheBody = Rx(
            @"(?:manifest dread|\bcloak|\bcreate)[^.\n]{0,80}counters? on (?:each of )?(?:those|these) (?:creatures|tokens)\b"
            + @"|counters? on target noncreature [\w ]{0,20}\. it becomes an? 0/0\b"
            // …and on a LAND that the next sentence turns into the body
            // (Rootwise Survivor, 2026-09-25).
            + @"|counters? on (?:up to one )?target land you control\. (?:it|that land) becomes an? 0/0\b");

        private static readonly Regex ModeChosenAgain = Rx(@"choose the same mode more than once");

        private static readonly Regex TemporaryAtSorcerySpeed = Rx(@"until end of turn[^\n]{0,40}activate only as a sorcery");

        private static readonly Regex EntersTrigger = Rx(@"^when [^,\n]{1,60}\benters\b");

        private static readonly Regex WarpKeyword = Rx(@"^warp \{", RegexOptions.Multiline);

        // "A creature WITH a +1/+1 counter on it" names who triggers, not a
        // counter being put: Rayblade Trooper's death trigger and Urdnan's
        // first strike are not a second pump.
        private static readonly Regex CounterAsACondition = Rx(@"\bwith (?:a|one or more) \+1/\+1 counters? on (?:it|them)\b");

        private static readonly Regex AbilityWordPrefix = Rx(@"^[^—\n]{1,40}— ");
        private static readonly Regex OwnTrigger = Rx(@"^(?:when|whenever|at the beginning|at end of combat)|^[^:\n]{1,60}:");
        // A Saga line with several chapter numerals ("I, II —"): asked per line
        // here, and on the whole ability by AbilityRepeats and
        // WithoutAFewMilledOnce, hence Multiline.
        private static readonly Regex SeveralChapters = Rx(@"^[ivx]+(?:, [ivx]+)+ —", RegexOptions.Multiline);
        private static readonly Regex OneChapter = Rx(@"^[ivx]+ —");
        private static readonly Regex LoyaltyCost = Rx(@"^\[?[+−-]?[\dx]+\]?:");
        private static readonly Regex PaidCost = Rx(@"\{|\btap\b|sacrifice|discard|pay|exile|remove|equip");
        private static readonly Regex CostSpendsTheCard = Rx(@"sacrifice this|exile this card from your graveyard");
        private static readonly Regex RepeatingTrigger = Rx(@"^(?:whenever|at the beginning|at end of combat)|\band whenever\b|\benters or attacks\b");
        private static readonly Regex UntilEndOfTurn = Rx(@"until end of turn");
        private static readonly Regex PutsCounters = Rx(@"\bput\b|\bdistribute\b|\bbolster\b");
        private static readonly Regex GetsPlus = Rx(@"\bgets? \+|\bget \+");
        private static readonly Regex PumpBesideAShield = Rx(
            // The return may come from EXILE too, as SavesFromDeathOrDamage
            // reads it (Ashnod's Intervention, Protection alone, 2026-10-27).
            @"\bgets? \+[\dx]+/[-+][\dx]+ and gains? (?:indestructible|hexproof|shroud|protection from"
            + @"|""when this creature dies(?: or is put into exile from the battlefield)?, return)");
        private static readonly Regex PumpWithLifelink = Rx(@"\bgets? \+[\dx]+/[-+][\dx]+ and gains? lifelink\b");
        // The keyword counters may be a list without "and" in front of the
        // first (Scavenged Brawler's four +1/+1, flying, vigilance, trample
        // and lifelink, untagged; 2026-10-27).
        private static readonly Regex CounterWithAKeywordCounter = Rx(@"\+1/\+1 counters?,? (?:and )?an? [\w ]{1,20}counter\b");

        private enum PumpTiming { Once, Instant, Repeat, Static }

        private static PumpTiming TimingOfPump(Card card, string head, string? bullet)
        {
            foreach (string raw in bullet != null ? [bullet, head] : new[] { head })
            {
                string line = raw.Trim().TrimStart('•').Trim().ToLowerInvariant();

                // Read BEFORE the ability word is stripped, because "I, II, III —"
                // has the same shape as one: Long List of the Ents counted as a
                // single chapter until 2026-10-14.
                if (SeveralChapters.IsMatch(line)) { return PumpTiming.Repeat; }

                if (!line.StartsWith("when") && !line.StartsWith("at "))
                {
                    line = AbilityWordPrefix.Replace(line, string.Empty);
                }

                // A bullet without a trigger of its own takes its head's.
                if (ReferenceEquals(raw, bullet) && !OwnTrigger.IsMatch(line))
                {
                    continue;
                }

                if (LoyaltyCost.IsMatch(line)) { return PumpTiming.Repeat; }
                if (OneChapter.IsMatch(line)) { return PumpTiming.Once; }

                int colon = line.IndexOf(':');
                if (colon > 0 && !line.StartsWith("when") && !line.StartsWith("at the")
                    && PaidCost.IsMatch(line[..colon]))
                {
                    // The card can be sacrificed by NAME as well (Hajar's
                    // "Sacrifice Hajar:", 2026-10-16).
                    string cost = line[..colon];
                    string name = ShortName(card).ToLowerInvariant();
                    bool spendsTheCard = CostSpendsTheCard.IsMatch(cost)
                        || (name.Length >= 3 && cost.Contains("sacrifice " + name, StringComparison.Ordinal));
                    return spendsTheCard ? PumpTiming.Once : PumpTiming.Repeat;
                }

                if (RepeatingTrigger.IsMatch(line)) { return PumpTiming.Repeat; }
                if (line.StartsWith("when")) { return PumpTiming.Once; }

                string whole = (head + " " + bullet).ToLowerInvariant();
                if (!UntilEndOfTurn.IsMatch(whole) && !PutsCounters.IsMatch(whole) && GetsPlus.IsMatch(whole))
                {
                    return PumpTiming.Static;
                }

                string front = (card.TypeLine ?? string.Empty).Split("//")[0];
                bool flash = card.Keywords?.Contains("Flash", StringComparer.OrdinalIgnoreCase) == true;
                return front.Contains("Instant", StringComparison.OrdinalIgnoreCase) || (flash && !FrontFaceIsACreature(card))
                    ? PumpTiming.Instant
                    : PumpTiming.Once;
            }

            return PumpTiming.Once;
        }

        private static int SizeOfPump(string piece, bool countsEach)
        {
            int best = 0;
            foreach (Match m in PumpNumbers.Matches(piece))
            {
                foreach (Group g in new[] { m.Groups["a"], m.Groups["b"] })
                {
                    if (g.Success)
                    {
                        best = Math.Max(best, int.TryParse(g.Value, out int v) ? v : 9);
                    }
                }
            }

            foreach (Match m in PumpCounters.Matches(piece))
            {
                best = Math.Max(best, m.Groups["n"].Value.ToLowerInvariant() switch
                {
                    "a" or "an" or "one" => 1,
                    "two" => 2,
                    "three" => 3,
                    "four" => 4,
                    "five" => 5,
                    "six" => 6,
                    "seven" => 7,
                    string d when int.TryParse(d, out int v) => v,
                    _ => 9,
                });
            }

            if ((PumpForEach.IsMatch(piece) && countsEach) || PumpDoubles.IsMatch(piece))
            {
                best = Math.Max(best, 9);
            }

            return best;
        }

        private static readonly Regex PreparedOnEveryTrigger = Rx(
            @"^(?:whenever|at the beginning of)[^\n]{0,80}\bbecomes prepared\b", RegexOptions.Multiline);

        /// <summary>Does this one pump earn Buff under the 2026-09-25 rule? See
        /// the block comment above for B1, B2, B3 and the bite.</summary>
        private static bool PumpCounts(Card card, string head, string piece, string line, PumpTiming timing, CardEffect otherTags)
        {
            bool single = !PumpOverAnArea.IsMatch(piece) && !PumpOnSeveral.IsMatch(piece);
            bool creature = FrontFaceIsACreature(card);

            // A creature's one-shot "for each" is judged by the number it
            // prints, not counted as an engine: Eastfarthing Farmer's +1/+1 per
            // Food lasts the turn it enters (2026-10-14).
            bool entersOnce = creature && timing == PumpTiming.Once && EntersTrigger.IsMatch(head.Trim());

            // The size is the pump everybody gets: what only a tribe gets is
            // judged below, on its own (Wakandan Royal Guard, 2026-11-13).
            int size = SizeOfPump(TribalPump.Replace(piece, " "), countsEach: !entersOnce);

            if (Bite.IsMatch(ModeLabel.Replace(piece, " ")) && timing is PumpTiming.Once or PumpTiming.Instant)
            {
                return false;
            }

            // The tribe is judged on its own: Take to the Streets pumps the
            // whole team and then Citizens a little more, and the team is Buff.
            // A tribe the card makes itself is none (Beorn, PumpsATribeItMakes).
            if ((TribalPump.IsMatch(piece) && !PumpsATribeItMakes(card.OracleText ?? string.Empty)
                    && !PumpNumbers.IsMatch(TribalPump.Replace(piece, " "))
                    && !PumpCounters.IsMatch(TribalPump.Replace(piece, " ")))
                || CountersMakeTheBody.IsMatch(piece))
            {
                return false;
            }

            // A one-shot pump said in the same breath as a SHIELD is the
            // shield's rider when the card is Protection already. Ruled
            // 2026-10-16 ("Solo Protection", Presumed Dead against Fake Your Own
            // Death): Dark Endurance's +2/+0 beside indestructible, Hajar's
            // +1/+0 beside the team's. Read on the line WITH its quotes, because
            // "When this creature dies, return it" is a shield in quotes. A
            // +5/+5 is a pump of its own (Stonewood Invocation), a repeated one
            // an engine (Endurance Bobblehead), and a creature's entry trigger
            // that is not Protection keeps it (Rampaging Spiketail).
            // Only when no other pump is on the line: Flare of Faith's +2/+2
            // stands alone, and the shield is for Humans.
            if (timing is PumpTiming.Once or PumpTiming.Instant && otherTags.HasFlag(CardEffect.Protection)
                && PumpBesideAShield.IsMatch(line) && !PumpNumbers.IsMatch(PumpBesideAShield.Replace(line, " "))
                && size < 5)
            {
                return false;
            }

            // A ONE-SHOT counter that comes with a keyword counter is the
            // keyword handed out, measured 2026-10-16: the three reviewed cards
            // whose only pump it is are untagged (Sagu Pummeler, Kheru
            // Goldkeeper, Champion of Dusan), while Agent of Kotis's renew,
            // the same without the reach counter, was tagged the same day as
            // Sagu Pummeler. Repeated it is an engine (Guide of Souls).
            // A SPELL that is only the counters is B2's own example and keeps
            // the tag (Gift of the Viper, 2026-09-25); the three above and
            // Scavenged Brawler are creatures.
            // Filter does not count as "something else": a scry or a surveil is
            // the rider the human called saturating, and Storm Strike is Guided
            // Strike with a scry 1 on it — the pump is still the card.
            // Nor does the shield a pump grants WITH LIFELINK: Return to Action's
            // "+1/+0 and gains lifelink and \"When this creature dies, return
            // it…\"" is Buff and Protection by hand (2026-10-27, read 10-30), as
            // Scales of Shale's +2/+0, lifelink and indestructible is, while
            // the same shield beside a bare pump is Protection alone (Presumed
            // Dead, Ashnod's Intervention; see PumpBesideAShield).
            CardEffect riders = CardEffect.Filter | (PumpWithLifelink.IsMatch(line) ? CardEffect.Protection : CardEffect.None);
            bool pumpIsTheCard = (otherTags & ~riders) == CardEffect.None;
            bool spell = timing == PumpTiming.Instant
                || (card.TypeLine ?? string.Empty).Split("//")[0].Contains("Sorcery", StringComparison.OrdinalIgnoreCase);

            if (timing is PumpTiming.Once or PumpTiming.Instant && CounterWithAKeywordCounter.IsMatch(piece)
                && !(spell && pumpIsTheCard))
            {
                return false;
            }

            if (!single || timing == PumpTiming.Static)
            {
                return true;
            }

            // A mode the card lets you pick again is a pump at least twice over:
            // Season of Gathering's "{P} — put a +1/+1 counter" can be bought
            // five times. Put back by the human on 2026-09-25.
            if (ModeChosenAgain.IsMatch(card.OracleText ?? string.Empty))
            {
                size *= 2;
            }

            if (timing == PumpTiming.Repeat)
            {
                if (size >= 2)
                {
                    return true;
                }

                // B3 narrowed 2026-10-14: a creature that hands ANOTHER creature
                // a counter or a Role every turn is Buff after all — "tutti
                // Buff" for Galadriel, Gift-Giver, the Role makers, Haliya and
                // Haazda Vigilante. What stays out is the small pump that wears
                // off at end of turn. Prowler and Scurry of Squirrels, which
                // grow another when they connect, were the first two of these.
                if (creature)
                {
                    return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " ")) || GivesARole.IsMatch(piece);
                }

                // "+1/+1 a velocità sorcery è irrilevante come effetto": a
                // noncreature engine whose small pump lasts one turn and can
                // only be made at sorcery speed is not Buff when the card does
                // anything else — Starnheim Memento is Ramp (2026-09-25).
                return !TemporaryAtSorcerySpeed.IsMatch(piece) || pumpIsTheCard;
            }

            // COUNTERS a creature hands out as it ENTERS meet the same bar as a
            // temporary pump on entry, ruled 2026-11-13 ("Basta 2 per
            // entrambi"): Apothecary Stomper's two counters against
            // Toucan-Puffin's +2/+0 (10 of 10 tagged). This OVERTURNS the bar
            // of three of 2026-09-25 ("come se fosse un 6/6"), under which a
            // permanent +2/+2 counted for less than a temporary +2/+0.
            bool countersOnEntry = creature && PutsCounters.IsMatch(piece)
                && EntersTrigger.IsMatch(head.Trim());

            // Unearth and encore SUM the entries, ruled 2026-11-05 (see
            // EntriesOf): Simian Simulacrum's two counters are four with its
            // unearth, Kinsbaile Courier's one is three with its encore
            // ("x 3 entrate in 2vs2"). Counters only. Hypothesis measured and
            // not shipped: the entries multiplied for EVERY pump an enters
            // trigger makes, the temporary ones too, moved no card at all
            // (11356 exact either way, the same moves line for line), so it is
            // a rule with nothing to read and is left out.
            // WARP sums them too, ruled 2026-11-13 ("Warp somma le entrate"):
            // the card enters for its warp cost and again when it is cast from
            // exile, as Tokens and CardAdvantage already read it. Drix Fatemaker's
            // one counter is two (tagged 2026-09-10), and so is Rayblade
            // Trooper's (untagged 09-25, named). Asked here and not in
            // EntriesOf, which CardAdvantage reads with its own warp rule
            // (WarpPaysOnTheWayOutTwice).
            if (countersOnEntry)
            {
                size *= EntriesOf(card.OracleText ?? string.Empty) + (WarpKeyword.IsMatch(card.OracleText ?? string.Empty) ? 1 : 0);
            }

            if (size >= 2)
            {
                return true;
            }

            // A creature PREPARED again on every trigger casts its spell face
            // again each time, so a counter there is the repeated one B3 counts
            // for a creature (Galadriel). Read 2026-11-29 (1 of 1):
            // Abigale, Poet Laureate's "Whenever you cast a creature spell,
            // Abigale becomes prepared" with Heroic Stanza's one counter, Buff
            // by hand. Prepared once as it enters, the same counter stays a
            // creature's small rider: Adventurous Eater, Emergency Phytomedic
            // and Vigorbloom Vanguard (3 of 3 untagged, 11-28/29).
            if (creature && PreparedOnEveryTrigger.IsMatch(card.OracleText ?? string.Empty))
            {
                return PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " "));
            }

            // B2 at either speed: a SPELL that is only the pump is Buff however
            // small — "se la carta fa solo quello … che diventi Buff anche se fa
            // schifo" (Honor, 2026-09-25).
            return spell && pumpIsTheCard;
        }

        /// <summary>True when every pump this reading recognises fails the rule,
        /// and nothing else on the card still reads as one once they are gone.
        /// </summary>
        private static bool EveryPumpIsBesideThePoint(Card card, CardEffect otherTags)
        {
            string withQuotes = Parenthetical.Replace(card.OracleText ?? string.Empty, " ");
            string own = Quoted.Replace(withQuotes, " ");
            string rest = own;

            // Line for line the same text with its quotes kept: neither pattern
            // crosses a line break, so the two split alike.
            string[] ownLines = own.Split('\n');
            string[] quotedLines = withQuotes.Split('\n');
            bool judged = false;
            bool sawItself = false;

            // Older printings call the card by NAME where newer ones say "this
            // creature": "Rashka gets +1/+2", "counters on Lily Bowen".
            string shortName = (card.Name ?? string.Empty).Split(" //")[0].Split(',')[0].Trim();

            // …and a legendary goes by its FIRST name as often as its full one:
            // Rashka the Slayer says "Rashka gets +1/+2".
            List<string> ownNames = [shortName];
            if ((card.TypeLine ?? string.Empty).Contains("Legendary", StringComparison.OrdinalIgnoreCase)
                && shortName.Split(' ')[0] is { Length: >= 3 } firstName && firstName != shortName)
            {
                ownNames.Add(firstName);
            }

            List<(string Head, List<string> Bullets)> blocks = [];
            foreach (string line in own.Split('\n'))
            {
                if (line.TrimStart().StartsWith('•') && blocks.Count > 0)
                {
                    blocks[^1].Bullets.Add(line);
                }
                else
                {
                    blocks.Add((line, []));
                }
            }

            foreach ((string head, List<string> bullets) in blocks)
            {
                foreach ((string piece, string? bullet) in bullets.Select(b => (b, (string?)b)).Prepend((head, null)))
                {
                    // A counter WITH which a creature is named is a condition,
                    // not a pump: Duskshell Crawler's "Each creature you control
                    // with a +1/+1 counter on it has trample" (untagged 2026-11-11)
                    // read as a pump over an area.
                    if (!PumpNumbers.IsMatch(piece) && !PumpCounters.IsMatch(CounterAsACondition.Replace(piece, " "))
                        && !PumpDoubles.IsMatch(piece) && !GivesARole.IsMatch(piece))
                    {
                        continue;
                    }

                    bool single = !PumpOverAnArea.IsMatch(piece) && !PumpOnSeveral.IsMatch(piece);
                    bool namesItself = ownNames.Any(n => n.Length > 2
                        && (piece.Contains(n + " gets", StringComparison.OrdinalIgnoreCase)
                            || piece.Contains("counters on " + n, StringComparison.OrdinalIgnoreCase)
                            || piece.Contains(n + ": it gets", StringComparison.OrdinalIgnoreCase)));
                    bool pronounIsItself = PronounIsTheCard.IsMatch(piece);
                    bool onItself = single && !PumpIsPermanent.IsMatch(piece)
                        && (((PumpOnItself.IsMatch(piece) || namesItself) && !PumpNamesSomebody.IsMatch(piece))
                            || pronounIsItself);

                    sawItself |= onItself;

                    if (!onItself)
                    {
                        PumpTiming timing = TimingOfPump(card, head, bullet);
                        if (PumpIsPermanent.IsMatch(piece) && timing != PumpTiming.Repeat)
                        {
                            timing = PumpTiming.Static;
                        }

                        // A double strike handed out in the same piece is a Buff
                        // of its own, whatever the size of the counter beside it
                        // (Kayla's Command, 2026-10-16).
                        if (DoubleStrikeForAnother.IsMatch(piece))
                        {
                            return false;
                        }

                        int at = Array.IndexOf(ownLines, piece);
                        string line = at >= 0 ? quotedLines[at] : piece;
                        if (PumpCounts(card, head, piece, line, timing, otherTags))
                        {
                            return false;
                        }

                        judged = true;
                    }

                    rest = rest.Replace(piece, " ");
                }
            }

            // A pump on ITSELF was refused long before this rule (2026-09-18);
            // the gate that asks it earlier reads the subject in front of the
            // numbers and misses "it gets", a name, and "counters on this
            // creature". Blanked here with the rest, so a card whose only pumps
            // were on itself is left with nothing that reads as one.
            return (judged || sawItself)
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }
    }
}
