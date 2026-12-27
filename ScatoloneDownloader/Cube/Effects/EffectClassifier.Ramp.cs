using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Ramp"/>: more mana or more lands than a land each turn
    /// gives. The rulings are in docs/ontology/Ramp.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A land that taps for one mana is only a land. Mana that costs as much mana adds nothing, asked last
        // and of the whole card, so that one free ability keeps the tag.
        private static bool IsRamp(Card card, string text, CardEffect otherTags)
        {
            bool ramps = CostsLessToCast.IsMatch(TribalCostReduction.Replace(CostsLessForItself.Replace(text, " "), " "))
                || AddsMana(card, text) || BurstsOfMana(card, text, otherTags)
                || PutsLandsIntoPlay(card, text) || MakesManaTokens(text);

            return ramps
                && !EveryManaAbilityIsPaidAndPoor(OneManaGrantedToLands.Replace(text, " "))
                && !(IsATreasure(card) && !RampsWithoutItsOwnTreasure(card, text, otherTags))
                && !LandTokenForYourLand.IsMatch(text);
        }

        private static bool RampsWithoutItsOwnTreasure(Card card, string text, CardEffect otherTags)
        {
            if (!TreasureItself.IsMatch(text))
            {
                return true;
            }

            string rest = TreasureItself.Replace(text, " ");
            return IsRamp(new OneAbility(card, rest), rest, otherTags);
        }

        private static bool AddsMana(Card card, string text)
        {
            string itsOwn = WithoutALandFace(card, text);
            bool adds = card.MacroType == MacroType.Land ? LandAddsExtraMana(itsOwn) : NonlandAddsMana(text, itsOwn);
            return adds
                || (ManaMultiplier.IsMatch(text) && !ManaOnlyForUpkeep.IsMatch(text))
                || (card.MacroType != MacroType.Spell && (TriggersManaThatStays(text) || ModeAddsManaOnATrigger.IsMatch(text)))
                || UntapsLands.IsMatch(text)
                || TheirLandsTappedForYou.IsMatch(text)
                || ManaKeptForGood.IsMatch(text);
        }

        private static bool LandAddsExtraMana(string text) =>
            (LandTapsForMoreThanOne.IsMatch(text) || LandCountsTheBoard.IsMatch(text) || StorageLand.IsMatch(text))
            && !LandThatDoesNotGainEveryTurn.IsMatch(text);

        private static bool NonlandAddsMana(string text, string itsOwn)
        {
            string ownMana = OneManaNotASource.Replace(OneManaGrantedToLands.Replace(
                MakesTokens.IsMatch(itsOwn) ? itsOwn : GrantedToTokens.Replace(itsOwn, " "), " "), " ");

            return TapAddsMana.IsMatch(ownMana)
                || ActivatedManaAbility.IsMatch(TreasureReminderText.Replace(ownMana, " "))
                || NonlandTapsAsALand.IsMatch(text);
        }

        private static bool TriggersManaThatStays(string text) =>
            Quoted.Replace(text, " ").Split('\n').Any(line =>
                TriggeredMana.IsMatch(line) && (!OnAnAttack.IsMatch(line) || AttackManaKeptTheTurn.IsMatch(line)));

        private static bool BurstsOfMana(Card card, string text, CardEffect otherTags)
        {
            bool spell = card.MacroType == MacroType.Spell;
            if (LandEntersTapped.IsMatch(text)
                || (spell && ((otherTags & AnswersARitualRidesOn) != CardEffect.None || ManaAfterADestroy.IsMatch(text))))
            {
                return false;
            }

            string sacrificedFor = TreasureReminderText.Replace(
                card.MacroType == MacroType.Land ? LandSacrificesAnotherForOne.Replace(text, " ") : text, " ");
            return SacrificesForMana.IsMatch(sacrificedFor)
                || RitualAddsMana.IsMatch(SagaChapterLine.Replace(text, " "))
                || (spell && SpellAddsMana.IsMatch(Quoted.Replace(Parenthetical.Replace(text, " "), " ")));
        }

        private static bool PutsLandsIntoPlay(Card card, string text)
        {
            string ownLandDrops = OnSomebodyElsesExplore.Replace(text, " ");
            bool itself = card.MacroType == MacroType.Land
                ? LandPutsItselfFromHand.IsMatch(text) || LandFetchesTwoLands.IsMatch(text)
                : LandOntoTheBattlefield.IsMatch(ownLandDrops)
                    && !LandForSomebodyElse.IsMatch(text) && !PaysALandForTheLand.IsMatch(text)
                    && !SwapsLandsForLands.IsMatch(text) && !LandOutOfTheirHand.IsMatch(text);
            return itself
                || ExtraLandDrop.IsMatch(text)
                || LandFromHandToPlay.IsMatch(ownLandDrops)
                || LandsBackAfterFillingTheGraveyard.IsMatch(text);
        }

        private static bool MakesManaTokens(string text) =>
            (MakesAPowerstone.IsMatch(text) && !PowerstoneForSomebodyElse.IsMatch(text))
            || TreasureAlsoRamps(text)
            || ActivatedManaTokenMaker.IsMatch(text)
            || ManaRichToken.IsMatch(text);

        // "For each" on a land (Gaea's Cradle), paid too (Cabal Coffers). Not behind an ability word (Urza's
        // Workshop).
        private static readonly Regex LandCountsTheBoard = Rx(
            @"^(?:\{\d+\}, )?\{t\}: add \{[wubrgc]\} for each", RegexOptions.Multiline);

        // The burst it saves up is its point (Bottomless Vault).
        private static readonly Regex StorageLand = Rx(
            @"^[^\n:]*\bremove (?:any number of|x) storage counters from this land: add ", RegexOptions.Multiline);

        // It costs a land to enter (Balduvian Trading Post, Karoo) or phases out every other turn (Teferi's
        // Isle).
        private static readonly Regex LandThatDoesNotGainEveryTurn = Rx(
            @"sacrifice an untapped [\w ]{1,20} instead|^phasing\b"
            + @"|enters, (?:sacrifice it unless you )?return (?:a land|an untapped \w+) you control to its owner's hand",
            RegexOptions.Multiline);

        private static readonly Regex SacrificesForMana = Rx(
            @"^[^\n:]{0,50}sacrifice[^\n:]{0,40}: add ", RegexOptions.Multiline);

        // Another permanent for one mana is a land that taps for one (Lazotep Quarry).
        private static readonly Regex LandSacrificesAnotherForOne = Rx(
            @"^\{t\}, sacrifice an? (?:creature|artifact)[^\n:]{0,20}: add one mana[^\n]*", RegexOptions.Multiline);

        private static readonly Regex RitualAddsMana = Rx(@"(?:^|\n|\. )add [\w ]{0,20}\{[wubrgc]");

        // One land for two, tapped too: they outlast the turn it loses (Krosan Verge).
        private static readonly Regex LandFetchesTwoLands = Rx(
            @"^[^\n:]{0,40}\{t\}, sacrifice this land: search your library for "
            + @"(?:up to two|two|an? \w+ card and an? \w+ card)\b[^.\n]{0,60}put them onto the battlefield",
            RegexOptions.Multiline);

        // One land for one (Genesis Effect).
        private static readonly Regex LandTokenForYourLand = Rx(
            @"\bdestroy target land you control\. create a tapped [^.\n]{0,40}\bland token\b");

        // A spell's mana after a comma (Energy Tap, Mana Seism), counted before the symbol (Burnt Offering),
        // or in a mode (Jeska's Will).
        private static readonly Regex SpellAddsMana = Rx(
            @", (?:then )?(?:you )?add (?:\{|x mana|an amount of|that much|one mana|two mana|three mana)"
            + @"|\badd (?:x|\w+) mana (?:in any combination|of any)"
            + @"|(?:^|\n)• add [\w ]{0,20}\{[wubrgc]");

        // Beside one of these the mana is a rider (Mana Drain, Traitorous Greed).
        private const CardEffect AnswersARitualRidesOn =
            CardEffect.Removal | CardEffect.Counter | CardEffect.Wipe | CardEffect.Regrowth
            | CardEffect.RemovePermanent | CardEffect.Burn | CardEffect.Steal;

        // The same beside any kill, an Equipment or a land too (Turn to Dust, Seismic Spike).
        private static readonly Regex ManaAfterADestroy = Rx(
            @"(?:^|\n)destroy target [^.\n]*\. add ");

        private static readonly Regex TapAddsMana = Rx(@"\{t\}: add ");

        // Mana on a permanent's trigger (Eladamri's Vineyard), at once, after "if you do" (Omnath, Locus of
        // All), or on a condition in a later sentence (Klothys, God of Destiny).
        private static readonly Regex TriggeredMana = Rx(
            @"(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^.\n]*?\b(?:you |that player |target player |each player )?adds? "
            + @"(?:\{|one mana|two mana|three mana|x mana|an amount|that much|\w+ mana of|mana)"
            + @"|(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^\n]{0,200}?\bif you do, (?:[^.\n]{0,80}\band )?(?:you )?adds? (?:\{|\w+ mana\b|that much)"
            + @"|(?:\bwhenever\b|\bat the beginning of\b)[^.\n]*?,[^\n]{0,200}?\. if [^,.\n]{0,80}, (?:you )?adds? (?:\{|\w+ mana\b)");

        private const string AttackTriggerWords = @"\bwhenever [^,.\n]*\b(?:attacks?|attack with|deals? combat damage)\b";

        private static readonly Regex OnAnAttack = Rx(AttackTriggerWords);

        // Mana from an attack is spent in that combat (Tesak), unless it stays the turn (Kessig Naturalist).
        private static readonly Regex AttackManaKeptTheTurn = Rx(
            @"\buntil end of turn, you don't lose this mana\b");

        // The modes come back every turn (Galadriel, Light of Valinor), not once for good (Zuko,
        // Conflicted).
        private static readonly Regex ModeAddsManaOnATrigger = Rx(
            @"^(?:[^\n—]{1,30} — )?(?:whenever|at the beginning of)\b"
            + @"[^\n]*\bchoose (?:one|two)(?: that hasn't been chosen this turn)? —(?:\n• [^\n]*)*?"
            + @"\n• (?:[^\n—]{1,30} — )?add (?:\{|one mana|two mana|three mana|x mana)",
            RegexOptions.Multiline);

        // A chapter gives its mana once (Summon: G.F. Ifrit). A mana ability it grants for good is read by
        // the tap rule (Huatli).
        private static readonly Regex SagaChapterLine = Rx(@"^[ivx]+(?:, [ivx]+)* — [^\n]*", RegexOptions.Multiline);

        // Entering tapped costs the turn the extra mana was meant to buy (Dwarven Ruins, against Crystal
        // Vein).
        private static readonly Regex LandEntersTapped = Rx(@"this land enters tapped\.");

        // A discount for other spells, a number, {X} or a run of colours (Morophon, the Boundless). One on
        // the card itself is not mana (Khalni Hydra).
        private const string CostSymbols = @"(?:\{(?:\d+|x)\}|(?:\{[wubrg]\})+)";

        private static readonly Regex CostsLessToCast = Rx(@"costs? " + CostSymbols + @"(?: \(or \{\d+\}\))? less to cast");

        private static readonly Regex CostsLessForItself = Rx(@"this spell costs " + CostSymbols + @" less to cast");

        // Any activation on a nonland that adds mana, whatever it asks for (Wall of Roots, Elvish Spirit
        // Guide), or the same granted in quotes (Lotus Ring). Not a token's own ("this token"), nor a
        // permanent turned into a Treasure ("this artifact", Kitesail Larcenist). In the order of the lines
        // below, the mana may also come:
        // - after a colour chosen first or counted (Radiant Lotus, Faeburrow Elder, Charmed Pendant), or for
        //   a player (The Warring Triad, Yurlok of Scorch Thrash);
        // - at the end of the ability (Priest of Forgotten Gods);
        // - after a charge counter (Empowered Autogenerator);
        // - after "if you do" (Thomil, the Destroyer), but not any later "add", which may ride on something
        //   else (Tamiyo, Seasoned Scholar).
        private static readonly Regex ActivatedManaAbility = Rx(
            @"(?:^[^\n:]{1,70}|""(?![^""\n:]*\b(?:this token|sacrifice this artifact)\b)[^""\n:]{1,70}): "
            + @"(?:choose a colou?r\. |for each colou?r among [\w ]{0,40}, |for each colou?red mana symbol in the milled card's mana cost, )?"
            + @"(?:target player adds|each player adds|add) "
            + @"(?:[\w ]{0,20}\{|(?:one|two|three|four|five|six|seven|eight|nine|ten|x|\d+|an amount of) mana\b)"
            + @"|^(?:[^\n:—]{1,40} — )?\{t\}(?:, [^\n:]{1,40})?: [^\n]{0,150}?\. you add \{"
            + @"|^\{t\}: put a charge counter on this \w+\. add (?:x|\w+) mana\b"
            + @"|^[^\n:]{1,70}: [^\n]{0,80}?\bif you do, (?:you )?adds? (?:\{|\w+ mana\b)",
            RegexOptions.Multiline);

        // Your creatures are a basic land type (Ashaya, Soul of the Wild), or the card has the abilities of
        // the lands on the battlefield (Manascape Refractor). The type carries the mana: Toph's lands do not
        // tap for any.
        private static readonly Regex NonlandTapsAsALand = Rx(
            @"\b(?:creatures?|artifacts?|permanents?)[\w ]{0,20} you control are (?:forest|plains|island|swamp|mountain)s?(?: lands?)? in addition to their other types"
            + @"|\bhas all activated abilities of all lands on the battlefield\b");

        // The Treasure's reading for another token (Kibo, Uktabi Prince; Tezzeret the Schemer). No bracket
        // before the quotes: that is the Treasure's own reminder.
        private static readonly Regex ActivatedManaTokenMaker = Rx(
            @"^[^\n:""]{1,70}: (?:(?:each player|you) )?creates? [^\n""]{0,80}\btoken[^\n""(]{0,40} with ""\{t\}, sacrifice this token: add ",
            RegexOptions.Multiline);

        // More than one mana in the token is the mana itself, however it is made (Kwia Vigorbloom's Lotus).
        private static readonly Regex ManaRichToken = Rx(
            @"\btoken[^\n""]{0,60} with ""\{t\}, sacrifice this token: add (?:(?:two|three|four|five|x) mana\b|\{[^}]+\}\{)");

        // Kept for good (Upwelling), not for one turn (Su-Chi Cave Guard).
        private static readonly Regex ManaKeptForGood = Rx(
            @"^(?:if you would lose unspent mana, that mana becomes \w+ instead"
            + @"|(?:you|players) don't lose unspent (?:\w+ )?mana as steps and phases end)",
            RegexOptions.Multiline);

        // A discount for a tribe (Edgewalker). Case-sensitive: the capital tells the tribe, and a spell's own
        // subtype is none (Uncle Iroh's Lessons).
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

        private static readonly Regex ManaMultiplier = Rx(
            @"adds? an additional \{|for mana, (?:that player|its controller|they)[\w ]{0,12}adds?"
            + @"|tapped for mana[^\n]{0,40}adds?|\bproduces? (?:twice|three times) as much\b");

        // The extra mana pays only for the card (Snowfall).
        private static readonly Regex ManaOnlyForUpkeep = Rx(@"spend this mana only to pay cumulative upkeep");

        // A land drop you did not spend (Talon Gates of Madara). For mana alone: Urban Retreat pays with a
        // creature.
        private static readonly Regex LandPutsItselfFromHand = Rx(
            @"^\{\d+\}: put this card from your hand onto the battlefield", RegexOptions.Multiline);

        // One quoted mana that is no source of yours: on an opponent's creature (Honest Work), in the
        // reminder of a Blood Moon (Zhao, the Moon Slayer), on a card that becomes a land (Princess Yue), or
        // in place of all a land had (Lithoform Blight).
        private static readonly Regex OneManaNotASource = Rx(
            @"(?<=\benchant creature an opponent controls\b[\s\S]{0,300})""\{t\}: add \{[wubrgc]\}\.?"""
            + @"|(?<=\blose all other land types and abilities and have )""\{t\}: add \{[wubrgc]\}\.?"""
            + @"|(?<=\ba land named [^.\n]{1,30}\. \w+ gains )""\{t\}: add \{[wubrgc]\}\.?"""
            + @"|(?<=\benchanted land loses all land types and abilities and has (?:""[^""\n]*"" and )?)"
            + @"""\{t\}(?:, pay \d+ life)?: add (?:\{[wubrgc]\}|one mana of any colou?r)\.?""");

        private static readonly Regex LandFromHandToPlay = Rx(
            @"(?<!non)lands? cards? from your hand[\w \/]{0,30}onto the battlefield");

        // The card cannot explore by itself (Nicanzil, Current Conductor).
        private static readonly Regex OnSomebodyElsesExplore = Rx(
            @"^whenever a creature you control explores[^\n]*", RegexOptions.Multiline);

        // The same for tokens the card does not make (Jaheira, Friend of the Forest).
        private static readonly Regex GrantedToTokens = Rx(@"\btokens you control have ""[^""\n]*""");

        private static readonly Regex MakesTokens = Rx(@"\bcreates?\b|\bamass\b|\bincubate\b|\bpopulate\b");

        // The land already tapped for one, so it only gains a colour (Dune Chanter). Two or more is Ramp
        // (Grafted Growth).
        private static readonly Regex OneManaGrantedToLands = Rx(
            LandsGranted + @" [""']\{t\}: add " + OneManaOfAChoice + @"\.?[""']");

        // The card fills the graveyard itself (Lumra). Lands from any other graveyard are Regrowth's.
        private static readonly Regex LandsBackAfterFillingTheGraveyard = Rx(
            @"\b(?:mill|surveil)[^.\n]{0,25}[,.] then (?:you may )?return [^.\n]{0,30}land cards? from your graveyard to the battlefield");

        // Not the land about to become a creature (Silvanus's Invoker), "creature or land" (Civic Gardener),
        // nor lands untapped when you can cast nothing (Innocuous Researcher). Turnabout says it as a type
        // chosen first.
        private static readonly Regex UntapsLands = Rx(
            @"untap (?:target|all|x target|up to \w+ target|(?:two|three|four|five) target)"
            + @"(?! (?:creature or land|land or creature)\b)[\w ]{0,20}(?<!non)"
            + @"(?:lands?|forests?|islands?|swamps?|mountains?|plains)\b(?![\w ]{0,15}\. it becomes)"
            + @"(?![^\n]{0,40}\byou can't cast spells\b)"
            + @"|untaps all basic lands"
            + @"|\bchoose [^.\n]{0,30}\bland\.[^\n]{0,120}\buntap all tapped permanents of (?:that|the chosen) type");

        // Their lands for your mana (Piracy).
        private static readonly Regex TheirLandsTappedForYou = Rx(@"\byou may tap lands you don't control for mana");

        // A card of theirs is an attack on the hand (Rona, Tolarian Obliterator). The same words off your
        // library stay (Risen Reef).
        private static readonly Regex LandOutOfTheirHand = Rx(
            @"\bfrom (?:their|that player's|an opponent's) hand(?: at random)?\. if it's a land card, (?:you may )?put it onto the battlefield");

        // "Nonland" ends in "land" (Guardian Sunmare). In the order of the lines below:
        // - a land put onto the battlefield, or any permanent of each player's (Eureka);
        // - searched: a land subtype alone does not count (Colossal Rattlewurm);
        // - dug up (Clifftop Lookout, Avenging Druid);
        // - the rest, after the opponent's pick (Elemental Teachings);
        // - searched, and put by the next sentence, which has to follow at once (Point the Way), or on a
        //   condition, unless "instead" makes it the fallback of another place (Scholar of New Horizons,
        //   against Embermouth Sentinel);
        // - after a d20 (Druid of the Emerald Grove), or by each opponent for you (Rootweaver Druid);
        // - a land token or the copy of a land, but not one for each time you cast your commander (Awaken the
        //   Woods, Rebuild the City, Jyoti);
        // - exiled first and put one at a time (Omenpath Journey).
        private static readonly Regex LandOntoTheBattlefield = Rx(
            @"(?<!non)lands? cards?[\w ,'\/]{0,60}onto the battlefield"
            + @"|\beach player may put a permanent card from their hand onto the battlefield"
            + @"|search your library for[\w ,'\/]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain)"
            + @"[\w ,'\/]{0,110}onto the battlefield"
            + @"|until you (?:reveal|exile) a land card\. (?:if you do, )?put that card onto the battlefield"
            + @"|search your library for [^.\n]{0,80}\bland cards?\b[^\n]{0,200}\bthe rest onto the battlefield"
            + @"|search your library for [^.\n]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain) cards?[^.\n]{0,80}\. "
            + @"put (?:those cards|them|one of them|two of them|both cards|that card|it) onto the battlefield"
            + @"|search your library for [^.\n]{0,80}(?<!non)(?:land|forest|plains|island|swamp|mountain) cards?[^.\n]{0,60}\. "
            + @"(?:if [^.\n]{0,80}, )?(?:you may )?put (?:those cards|them|one of them|two of them|that card|it) "
            + @"onto the battlefield(?![^.\n]*\binstead\b)"
            + @"|search your library for [^.\n]{0,80}\bland cards?[^.\n]{0,40}, then roll a d20\.[\s\S]{0,200}"
            + @"\bput (?:those cards|one of those cards) onto the battlefield"
            + @"|\bthey each put [^.\n]{0,30}onto the battlefield tapped under your control"
            + @"|\bcreate [^.\n]{0,40}\bland (?:creature )?tokens?\b(?! for each time you've cast your commander)"
            + @"|\btarget land\. create [^.\n]{0,20}\btokens that are copies of it"
            + @"|search your library for [^.\n]{0,60}\bland cards?[^.\n]{0,40}, exile them[\s\S]{0,200}"
            + @"\bexiled with this \w+ and put it onto the battlefield");

        // The land is the consolation of whoever lost something (Price of Freedom), or goes only to an
        // opponent (Tempting Wurm). "Target player" can be you (Fertilid's Favor), and "each player" includes
        // you (Show and Tell).
        private static readonly Regex LandForSomebodyElse = Rx(
            @"its controller (?:creates|may search|searches|puts)"
            + @"|(?:that|defending) player (?:creates|may search|searches|puts)"
            + @"|\bif it's a land card, they put it onto the battlefield"
            + @"|\b(?:that|each) opponent may put [^.\n]{0,80}\bland cards? from their hand onto the battlefield");

        // Any number, however made (Powerstone Engineer), but not for whoever lost something (Cityscape
        // Leveler).
        private static readonly Regex MakesAPowerstone = Rx(@"\bcreates? [^.\n]{0,30}\bpowerstone tokens?");

        private static readonly Regex PowerstoneForSomebodyElse = Rx(@"(?:its|their) controller creates [^.\n]{0,30}powerstone");

        // Its point is "Sacrifice this token: Add {C}", so it is read as a Treasure (Spawnbed Protector).
        private static readonly Regex SpawnOrScionToken = Rx(
            @"\b(?:\d+/\d+ )?colorless eldrazi (?:spawn|scion) creature (tokens?)"
            + @"(?: with ""sacrifice this token: add \{c\}\.?"")?");

        private static readonly Regex SeveralTreasures = Rx(
            @"creates? (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) (?:tapped )?treasure tokens"
            + @"|creates? (?:that many|a number of) (?:tapped )?treasure tokens"
            + @"|(?:two|three|four|\d+) (?:tapped )?treasure tokens");

        // Several at once on a spell or an enters trigger (Covetous Elegy). The count may come first on a
        // chapter (Vault 21: House Gambit) or when it counts what you control (Brass's Bounty): a count of
        // what the spell has just done is a rider (Cataclysmic Prospecting).
        private static readonly Regex TreasureForEach = Rx(
            @"treasure tokens? for each"
            + @"|^[ivx]+(?:, [ivx]+)* — [^\n]*\bfor each [^.\n]{0,100}, create (?:a|one) (?:tapped )?treasure token"
            + @"|^for each [^.\n]{1,60} you control, create (?:a|one) (?:tapped )?treasure token",
            RegexOptions.Multiline);

        // A removal spell's rider (Hell to Pay).
        private static readonly Regex TreasuresForExcessDamage = Rx(
            @"[^.\n]*(?:\bexcess\b[^.\n]*\btreasure tokens?|\btreasure tokens?[^.\n]*\bexcess\b)[^.\n]*");

        // Made by an activation, on the line or in quotes (Bootleggers' Stash), so it comes again. Not when
        // the ability uses the card up: sacrificed, exiled, discarded or out of counters (Volatile Fault,
        // Halo Scarab, Magma Opus, Reckoner Bankbuster).
        private static readonly Regex ActivatedTreasureMaker = Rx(
            @"^(?![^\n]*\b(?:sacrifice (?:this (?:land|artifact|creature|enchantment)|it)|exile this card from your graveyard|discard this card"
            + @"|if there are no \w+ counters on this \w+, create a treasure)\b)[^\n:""]{1,70}:[^\n]*\btreasure tokens?\b"
            + @"|""[^""\n:]{1,60}:[^""\n]*\btreasure tokens?\b",
            RegexOptions.Multiline);

        // Its own colon would read as an activation.
        private static readonly Regex TreasureReminderText = Rx(@"\(it's an artifact with[^)]*\)");

        private static readonly Regex PaidManaGivesBackMore = Rx(
            @"^(?![^\n:]*\{2\}[^\n:]*: add two )[^\n:]*\{[\dwubrg]\}[^\n:]*: add "
            + @"(?:(?:two|three|four|five|x|\d+) |\{[wubrgc]\} for each )",
            RegexOptions.Multiline);

        // More symbols than the mana paid is more mana (the Signets); as many is a trade (Jenson
        // Carthalion).
        private static readonly Regex PaidManaSymbolRun = Rx(
            @"^([^\n:]*\{[\dwubrg]\}[^\n:]*): add ((?:\{[wubrgc]\}){2,})", RegexOptions.Multiline);

        // As many lands as were sacrificed (Hew the Entwood, Scapeshift) or shuffled away (Warp World).
        private static readonly Regex SwapsLandsForLands = Rx(
            @"^sacrifice any number of lands\.[^\n]*\bland cards chosen this way onto the battlefield"
            + @"|^sacrifice any number of lands\. search your library for up to that many land cards"
            + @"|^each player shuffles all permanents they own into their library, then reveals that many cards",
            RegexOptions.Multiline);

        // Several at once, or by an activation (Treasure Dredger). One for each trigger is colour, not Ramp,
        // "for each" too when the trigger comes again (Edward Kenway).
        private static bool TreasureAlsoRamps(string text)
        {
            text = SpawnOrScionToken.Replace(text, "treasure $1");
            text = TreasuresForExcessDamage.Replace(
                TreasureReminderText.Replace(
                    TreasureForSomebodyElse.Replace(TreasureATokenMakes.Replace(text, " "), " "), " "), " ");

            return MakesATreasure.IsMatch(text)
                && (SeveralTreasures.IsMatch(text) || ActivatedTreasureMaker.IsMatch(text)
                    || text.Split('\n').Any(line => TreasureForEach.IsMatch(line) && !RecurringTrigger.IsMatch(line)));
        }

        // Line by line: one free ability is enough to make the card ramp.
        private static bool EveryManaAbilityIsPaidAndPoor(string text)
        {
            bool addsAny = false;
            foreach (string line in text.Split('\n'))
            {
                if (!line.Contains(": Add ", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                addsAny = true;
                if (!PaidManaAbility.IsMatch(line) || PaidManaGivesBackMore.IsMatch(line) || SymbolRunBeatsTheCost(line))
                {
                    return false;
                }
            }

            return addsAny;
        }

        // A cost that is neither a number nor a plain colour counts as less than the run.
        private static bool SymbolRunBeatsTheCost(string line)
        {
            Match m = PaidManaSymbolRun.Match(line);
            if (!m.Success)
            {
                return false;
            }

            int paid = 0;
            foreach (Match s in Regex.Matches(m.Groups[1].Value, @"\{([^}]+)\}"))
            {
                string symbol = s.Groups[1].Value;
                if (int.TryParse(symbol, out int generic))
                {
                    paid += generic;
                }
                else if (symbol.Length == 1 && "wubrgWUBRG".Contains(symbol[0]))
                {
                    paid++;
                }
                else if (!symbol.Equals("T", StringComparison.OrdinalIgnoreCase) && !symbol.Equals("Q", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return Regex.Matches(m.Groups[2].Value, @"\{").Count > paid;
        }
    }
}
