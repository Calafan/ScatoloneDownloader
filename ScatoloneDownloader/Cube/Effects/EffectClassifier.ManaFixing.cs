using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.ManaFixing"/>. The rulings are in
    /// docs/ontology/ManaFixing.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Mana you may only spend on one thing is not fixing — it buys the one
        // card the designer had in mind. The test is per LINE, because a card
        // with one restricted ability and one free one (Hermitic Herbalist)
        // still fixes. A LAND is exempt, ruled 2026-10-13: Great Hall of the
        // Citadel, Secluded Courtyard, White Lotus Hideout and the other
        // restricted lands are ManaFixing by hand (8 of 8), where every
        // restricted non-land is not (0 of 8) — a land's colour is all it
        // gives you, whatever it may be spent on.
        // …and neither is mana you get for nothing but a tap, or for any
        // price that is not mana. See BareTapAdds and EveryFixerIsASource.
        // …nor a permission to spend mana as though it were any type,
        // beside what the card does. See SpendAsThoughAny.
        // …nor a Treasure a token the card creates will make: that is the
        // token's. Blanked and asked again, so a card that also fixes on a
        // line of its own keeps the tag. See TreasureATokenMakes, and
        // TreasureForSomebodyElse for one handed to another player.
        // …nor mana of the very colour the ability is paid in, nor one mana
        // of any colour tacked on as a rider. See NoColourFixed.
        // A land kept out of the few you looked at fixes the mana base. Added
        // here, after the bare-tap guard, because nothing on the card taps.
        // The permission to spend mana as any type IS the fixing when it is
        // the whole activation (North Star). See SpendAsThoughAny.
        // A land that fetches a land fixes, and so does one of a chosen
        // colour, and one tapping for two colours at once. See
        // LandFetchesALand, LandOfAChosenColour and LandTapsForTwoColours.
        // Lands made every type, one land swapped for one, and a card
        // typed Treasure fix too. See LandsOfEveryType,
        // PaysALandForTheLand and TreasureItself.
        private static bool IsManaFixing(Card card, string text)
        {
            bool land = card.MacroType == MacroType.Land;
            return FixesAColour(card, text, land)
                || (land && LandFixes(text))
                || LandFromAmongThemToHand.IsMatch(text)
                || SpendAsThoughIsTheAbility.IsMatch(text)
                || LandsOfEveryType.IsMatch(text) || LandsGainABasicType.IsMatch(text) || PaysALandForTheLand.IsMatch(text)
                || (IsATreasure(card) && TreasureItself.IsMatch(text));
        }

        // …and so is the LAND FACE of a modal double-faced card. See
        // WithoutALandFace. The table's tap rule is asked again without it.
        private static bool FixesAColour(Card card, string text, bool land)
        {
            string ownTreasures = TreasureForATurn.Replace(
                TreasureForSomebodyElse.Replace(TreasureATokenMakes.Replace(text, " "), " "), " ");
            return StillFixes(text)
                && (land || (!AllManaIsRestricted(text) && !EveryFixerIsASource(WithoutALandFace(card, text))))
                && StillFixes(SpendAsThoughAny.Replace(text, " "))
                && StillFixes(ownTreasures)
                && StillFixes(NoColourFixed.Replace(text, " "));
        }

        private static bool StillFixes(string text) => ManaFixingPatterns.Any(p => p.IsMatch(text));

        private static bool LandFixes(string text) =>
            LandFetchesALand.IsMatch(text) || LandOfAChosenColour.IsMatch(text) || LandTapsForTwoColours.IsMatch(text);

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

        // A LAND dug up to the hand, ruled 2026-12-06 ("CA + ManaFixing"):
        // Hermit Druid's "{G}, {T}: Reveal … until you reveal a basic land card.
        // Put that card into your hand and all other cards revealed this way
        // into your graveyard", named, is House Cartographer's dig (11-27) on an
        // activation that pays mana and a tap, no card: CardAdvantage when the
        // ability repeats without paying a card, and ManaFixing always (the
        // rule of 2026-10-16, which reads this field). Counted: 2 reviewed cards
        // dig a land into the hand, both CardAdvantage and ManaFixing.
        private static readonly Regex LandDugUpIntoHand = Rx(
            @"until you reveal an? (?:basic )?land card\. put that card into your hand");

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

        // A Treasure is a Lotus Petal in token form, so it always FIXES. Whether
        // it also RAMPS is a question of how many you get: one, once, is a rider
        // — the same line already drawn for the Clue. Ruled 2026-09-18.
        // A GOLD token is the same Lotus Petal, ruled 2026-12-24 (Gild, King Macar).
        private static readonly Regex MakesATreasure = Rx(@"(?:treasure|gold) token");

        // Every LAND flavour of cycling, ruled 2026-09-18. "Basic landcycling" is
        // printed on 125 cards — more than all five named types put together —
        // and was missed entirely. The others (slivercycling, wizardcycling,
        // halflingcycling, affinitycycling) fetch a creature, not a colour, and
        // stay out. NB "islandcycling" contains "landcycling" but no word
        // boundary in front of it, so \b keeps the two apart.
        private static readonly Regex TypeCycling = Rx(
            @"\b(?:basic )?landcycling\b|\b(?:plains|island|swamp|mountain|forest|desert)cycling\b");

        // The one-line fixers are FixesColourOnThisLine (Combat.cs): any
        // colour, a choice of two, and "mana in any combination of colours",
        // read 2026-10-13 from Great Hall of the Citadel and Wizard's
        // Rockets, both ManaFixing by hand; a free source that says it is
        // withdrawn by EveryFixerIsASource like any other.
        private static readonly Regex[] ManaFixingPatterns =
        [
            FixesColourOnThisLine,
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
            Rx(@"^\{t\}: add \{([wubrg])\}\.?$[\s\S]{0,120}?^\{t\}: add \{(?!\1)([wubrg])\}", RegexOptions.Multiline),
        ];

        // A LAND whose one tap adds TWO DIFFERENT colours at once fixes, as a
        // dual does: the ten Ravnica Karoos (Azorius Chancery, Dimir Aqueduct …),
        // ruled ManaFixing 2026-10-13 once their Ramp went. Guildless Commons
        // ({C}{C}) and the older Karoos ({C}{U}) carry one colour and are just
        // lands. Only the bare tap is asked, so the Invasion lands that
        // sacrifice themselves for two colours once are not reached.
        private static readonly Regex LandTapsForTwoColours = Rx(
            @"^\{t\}: add \{([wubrg])\}\{(?!\1)[wubrg]\}\.", RegexOptions.Multiline);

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

        private static readonly Regex RestrictedMana = Rx(@"spend this mana only");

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

        /// <summary>True when EVERY line that fixes colour is a mana SOURCE — a
        /// bare tap, since 2026-10-13 a trigger that charges no mana (Nissa,
        /// Resurgent Animist), or since 2026-09-29 any activation whose cost holds no mana
        /// ("solo il mana converte": a life, energy, a sacrifice, the tap of
        /// other permanents, a mill leave it a source). Per line for the same
        /// reason as <see cref="AllManaIsRestricted"/>: one ability paid in
        /// mana is enough to make the card fix, however many free ones sit next
        /// to it (Mana Prism taps for {C} and pays {1} for the colour).
        /// <para>
        /// Typecycling backs out first: it vouches for the tag on its own, from a
        /// line that mentions no mana at all, and the loop below would not see it.
        /// So does a TREASURE, which fixes however it is paid for (2026-09-18) —
        /// its own reminder is an activation with no mana in the cost.
        /// </para>
        /// </summary>
        private static bool EveryFixerIsASource(string text)
        {
            if (TypeCycling.IsMatch(text) || MakesATreasure.IsMatch(TreasureATokenMakes.Replace(text, " ")))
            {
                return false;
            }

            bool sawFixer = false;
            foreach (string line in text.Split('\n'))
            {
                if (!FixesColourOnThisLine.IsMatch(line))
                {
                    continue;
                }

                sawFixer = true;
                bool source = BareTapAdds.IsMatch(line)
                    || (ActivatedAdd.IsMatch(line) && !PaidManaAbility.IsMatch(line))
                    || FreeTriggeredAdd.IsMatch(line);
                if (!source || ManaGrantedToLands.IsMatch(line) || SpendsATokenBoughtWithMana(text, line))
                {
                    return false;
                }
            }

            return sawFixer;
        }

        /// <summary>True when the line sacrifices a TOKEN for its mana and the
        /// card makes that token with an ability paid in mana — Diamond
        /// Kaleidoscope pays {3} for the Prism it later cracks for any colour,
        /// so the mana is paid, one line up.</summary>
        private static bool SpendsATokenBoughtWithMana(string text, string line)
        {
            Match spent = SacrificesATokenForMana.Match(line);
            return spent.Success
                && Rx(@"^[^\n:]*\{[\dwubrg]\}[^\n:]*: create [^\n]*\b" + Regex.Escape(spent.Groups["token"].Value) + @"\b",
                    RegexOptions.Multiline).IsMatch(text);
        }

        /// <summary>True when EVERY line that adds mana restricts what it may be
        /// spent on. A card with one restricted ability and one free one still
        /// fixes, which is why this is per line rather than a match anywhere.
        /// </summary>
        private static bool AllManaIsRestricted(string text)
        {
            bool addsAny = false;
            foreach (string line in text.Split('\n'))
            {
                if (!line.Contains("add ", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                addsAny = true;
                if (!RestrictedMana.IsMatch(line))
                {
                    return false;
                }
            }

            return addsAny;
        }
    }
}
