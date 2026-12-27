using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.ManaFixing"/>: a colour you were short of. The rulings
    /// are in docs/ontology/ManaFixing.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Some fixers vouch for themselves: the lines below are not asked whether the card is a mana source.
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

        // A nonland that taps for a colour is a source, Ramp's, and mana for one purpose fixes nothing. A
        // land is asked neither: its colour is all it gives (Secluded Courtyard). What does not count is
        // blanked and the card asked again.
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
            LandFetchesALand.IsMatch(text) || LandOfAChosenColour.IsMatch(text) || LandTapsForTwoColours.IsMatch(text)
            || LandFiltersTwoColours.IsMatch(text);

        private static readonly Regex FixesColourOnThisLine = Rx(
            @"mana of any (?:one )?color|add \{[wubrg]\} or \{[wubrg]\}|add \{[wubrg]\}, \{[wubrg]\}"
            + @"|mana in any combination of colou?rs"
            // Two named colours only off a storage land (Calciform Pools): elsewhere it is a burst (Burnt
            // Offering).
            + @"|storage counters from this land: add x mana in any combination of \{[wubrg]\} and/or \{[wubrg]\}");

        // Hermit Druid.
        private static readonly Regex LandDugUpIntoHand = Rx(
            @"until you reveal an? (?:basic )?land card\. put that card into your hand");

        // One land into play and one to the hand (Cultivate). The search must be for lands (not Nissa,
        // Nature's Artisan), and a line may break only inside a d20 table (Druid of the Emerald Grove).
        private static readonly Regex LandSearchSplitToHand = Rx(
            @"search your library for[\w ,'/-]{0,60}(?:land|plains|island|swamp|mountain|forest)[\w ,'/-]{0,40}cards?\b"
            + @"(?:[^\n]|\n(?=[^\n|]{1,12}\| )){0,200}?"
            + @"(?:\bput (?:those cards|them) into your hand|\bonto the battlefield[^.\n]{0,60}\band the (?:other|rest) into your hand)");

        // To the hand, not into play: that is Ramp's. In the order of the lines below:
        // - at once; a nonland searched is a tutor's (Night Dealings);
        // - in the next sentence, "those cards" only (Tithe);
        // - on the other branch of a condition (Stoic Farmer);
        // - on the first branch, before a wider search (Analyze the Pollen).
        private static readonly Regex LandSearchToHand = Rx(
            @"search your library for[\w ,'-]{0,60}(?:(?<!non)land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,40}card[\w ,'-]{0,40}put (?:it|that card|those cards|them) into your hand"
            + @"|search your library for[\w ,'-]{0,60}(?:land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,40}cards?\. reveal those cards, put them into your hand"
            + @"|search your library for an? (?:basic )?(?:land|plains|island|swamp|mountain|forest) card(?: and reveal it)?\."
            + @"(?: [^.\n]{0,100}\.)? (?:otherwise|if you don't put[^.\n]{0,60}),? put (?:it|that card) into your hand"
            + @"|search your library for an? basic land card\. [^.\n]{0,60}, instead search your library for [^.\n]{0,60}\."
            + @" reveal that card, put it into your hand");

        private static readonly Regex LandSearchToTop = Rx(
            @"search your library for[\w ,'-]{0,60}(?:land|plains|island|swamp|mountain|forest)"
            + @"[\w ,'-]{0,60}put (?:that card|it|them) on top");

        // A Treasure and a Gold token fix, one or many (Gild).
        private static readonly Regex MakesATreasure = Rx(@"(?:treasure|gold) token");

        // Only what fetches a land: slivercycling fetches a creature. There is no word boundary before the
        // "landcycling" of "islandcycling".
        private static readonly Regex TypeCycling = Rx(
            @"\b(?:basic )?landcycling\b|\b(?:plains|island|swamp|mountain|forest|desert)cycling\b");

        private static readonly Regex[] ManaFixingPatterns =
        [
            FixesColourOnThisLine,
            // Guild Globe.
            Rx(@"add two mana of different colou?rs"),
            TypeCycling,
            LandSearchToHand, LandSearchToTop, LandSearchSplitToHand,
            LandDugUpIntoHand,
            // As many lands as were sacrificed (Scapeshift). Not in PaysALandForTheLand, which would take
            // Ramp off Genesis Device.
            Rx(@"\bsacrifice any number of lands(?: you control)?(?:\.|, then) search your library for up to that many land cards"),
            // The type you choose, on a land (Mystic Compass) or by an Aura, also several at once (Phantasmal
            // Terrain, Lush Growth). One fixed type takes a colour away (Evil Presence).
            Rx(@"\btarget land (?:you control )?becomes the basic land type of your choice"),
            Rx(@"\benchanted land is the chosen type"),
            Rx(@"\benchanted land is an? (?:plains|island|swamp|mountain|forest)"
                + @"(?:, (?:an? )?(?:plains|island|swamp|mountain|forest))+,? and "),
            // The colour of your choice (Harvest Mage), not a fixed one (Deep Water).
            Rx(@"produces (?:one )?mana of a colou?r of your choice instead"),
            // Ensign Pavel Chekov.
            Rx(@"choose a land card [^.\n]{0,40}exiled this way\. you may play the chosen cards"),
            // A filter: mana in, a colour out. Generic in (Farrelite Priest), or a colour in and a different
            // one out (Fire Sprites), hence the backreference. "For each" is more mana, not another colour
            // (Cabal Coffers).
            Rx(@"^[^\n:]*\{\d+\}[^\n:]*: add [\w ]{0,20}\{[wubrg]\}(?! for each)", RegexOptions.Multiline),
            Rx(@"^[^\n:]*\{([wubrg])\}[^\n:]*: add [\w ]{0,20}\{(?!\1)[wubrg]\}", RegexOptions.Multiline),
            MakesATreasure,
            // Two abilities of one colour each (Bleachbone Verge).
            Rx(@"^\{t\}: add \{([wubrg])\}\.?$[\s\S]{0,120}?^\{t\}: add \{(?!\1)([wubrg])\}", RegexOptions.Multiline),
        ];

        // The bare tap only (Azorius Chancery): a land that sacrifices itself for two colours does it once.
        private static readonly Regex LandTapsForTwoColours = Rx(
            @"^\{t\}: add \{([wubrg])\}\{(?!\1)[wubrg]\}\.", RegexOptions.Multiline);

        // Either colour in, any pair of the two out (Mystic Gate). The hybrid cost is no single colour, so the
        // filter patterns above cannot compare it with what comes out.
        private static readonly Regex LandFiltersTwoColours = Rx(
            @"^\{([wubrg])/([wubrg])\}, \{t\}: add \{\1\}\{\1\}, \{\1\}\{\2\}, or \{\2\}\{\2\}", RegexOptions.Multiline);

        // By a tap (Thawing Glaciers), as it enters (Brokers Hideout), or two lands of different types
        // (Krosan Verge); two of one type fix nothing (Myriad Landscape).
        private static readonly Regex LandFetchesALand = Rx(
            @"^[^\n:]{0,70}\{t\}[^\n:]{0,40}: search your library for [^.\n]{0,60}\bcard[^.\n]{0,40}put (?:it|that card) onto the battlefield"
            + @"|^when this land enters, sacrifice it\. when you do, search your library for [^.\n]{0,60}\bcard[^.\n]{0,40}put it onto the battlefield"
            + @"|^[^\n:]{0,40}\{t\}, sacrifice this land: search your library for an? \w+ card and an? \w+ card\b"
            + @"[^.\n]{0,60}put them onto the battlefield",
            RegexOptions.Multiline);

        // Asked of lands only (Crossroads Village, Pit of Offerings): on a rock it is a bare tap (Coldsteel
        // Heart).
        private static readonly Regex LandOfAChosenColour = Rx(
            @"add (?:\{[wubrg]\} or )?one mana of the chosen colou?r|this land is the chosen type"
            + @"|add one mana of any of the exiled cards' colou?rs");

        // Leyline of the Guildpact.
        private static readonly Regex LandsOfEveryType = Rx(
            @"\blands? you control (?:are|gain) (?:every|all) basic land types?\b|\bis every land type\b");

        // Added to every land (Urborg). "In addition" is the point: without it colours are taken away (Blood
        // Moon).
        private static readonly Regex LandsGainABasicType = Rx(
            @"\b(?:each land is an?|(?:all lands|lands you control) are) "
            + @"(?:plains|islands?|swamps?|mountains?|forests?) in addition to (?:its|their) other");

        // The permission rides on a card you may cast (Outrageous Robbery). It fixes when it is the whole
        // activation (North Star), read by the next pattern.
        private static readonly Regex SpendAsThoughAny = Rx(
            @"(?:you may )?spend (?:(?:white|blue|black|red|green|colorless) )?mana(?: from snow sources)? as though it were mana of any (?:type|colou?r)");

        private static readonly Regex SpendAsThoughIsTheAbility = Rx(
            @"^[^\n:]{1,40}: for one spell this turn, you may spend mana as though", RegexOptions.Multiline);

        private static readonly Regex RestrictedMana = Rx(@"spend this mana only");

        // The borrowed creature's, for one attack (Furnace Reins).
        private static readonly Regex TreasureForATurn = Rx(
            @"until end of turn, it gains [^""\n]{0,30}""[^""\n]*\bcreate a treasure token\.?""\.?(?: \([^)\n]*\))?");

        // The very colour it is paid in (Sunken Palace), or one mana that rides on a recursion (Tamiyo,
        // Seasoned Scholar).
        private static readonly Regex NoColourFixed = Rx(
            @"^[^\n:]*\{([wubrg])\}[^\n:]*: add \{\1\}[^\n]*"
            + @"|\bif it's an? \w+ card, add one mana of any colou?r\.?",
            RegexOptions.Multiline);

        // Mana for nothing on a trigger (Nissa, Resurgent Animist), in its next sentence too (Coalition
        // Relic).
        private static readonly Regex FreeTriggeredAdd = Rx(
            @"^(?:[\w' ]+ — )?(?:when|whenever|at the beginning)\b[^\n:]*?(?:, |\. )(?:its controller adds|add) ");

        // A tap with no other cost, behind an ability word (Glistening Sphere) or granted in quotes.
        private static readonly Regex BareTapAdds = Rx("^(?:[\\w' ]+ — )?\\{t\\}: add |\"\\{t\\}: add ");

        // Any activation that adds mana. PaidManaAbility tells whether its cost holds mana.
        private static readonly Regex ActivatedAdd = Rx(
            "^(?:[\\w' ]+ — )?[^\\n:\"]{1,70}: (?:target player adds|add) |\"[^\"\\n:]{1,70}: (?:target player adds|add) ");

        // It becomes the land's colour (Dune Chanter). One mana only: three are Ramp (Tectonic Split).
        private static readonly Regex ManaGrantedToLands = Rx(LandsGranted + @"\b[^\n]*\badd " + OneManaOfAChoice);

        private static readonly Regex SacrificesATokenForMana = Rx(@"sacrifice an? (?<token>[\w-]+) token: add ");

        // Line by line: one ability paid in mana is enough to fix (Mana Prism). Typecycling and Treasures fix
        // however they are paid.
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

        // The mana was paid one line up, for the token (Diamond Kaleidoscope).
        private static bool SpendsATokenBoughtWithMana(string text, string line)
        {
            Match spent = SacrificesATokenForMana.Match(line);
            return spent.Success
                && Rx(@"^[^\n:]*\{[\dwubrg]\}[^\n:]*: create [^\n]*\b" + Regex.Escape(spent.Groups["token"].Value) + @"\b",
                    RegexOptions.Multiline).IsMatch(text);
        }

        // Line by line: one free ability is enough to fix (Hermitic Herbalist).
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
