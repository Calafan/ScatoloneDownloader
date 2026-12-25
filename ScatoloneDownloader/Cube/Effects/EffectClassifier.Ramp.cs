using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Ramp"/>. The rulings are in
    /// docs/ontology/Ramp.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A land tapping for its own mana is not Ramp (it is just a land —
        // structural, tracked by MacroType). Its ManaFixing, if any, still stands.
        // …and mana that costs mana adds nothing. Late, so it can withdraw
        // the tag whichever rule above granted it, and asked of the whole
        // card so that one free ability elsewhere keeps it.
        // The one mana GRANTED to lands is not a line of the card's own mana
        // (Mystic Skull's paid tap beside "Lands you control have '{T}: Add
        // one mana of any color'", ruled 2026-11-24, see EveryManaAbilityIsPaidAndPoor).
        // …nor a card typed Treasure cracking itself. See TreasureItself;
        // the card is asked again without that line.
        // …nor a land of yours traded for one land token. See LandTokenForYourLand.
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

        // Added AFTER the land strip, because Crystal Vein is a land and is
        // exactly the card this rule is for. See SacrificesForMana (Combat.cs).
        // A spell's mana counts when it is the spell's point, not when it
        // rides on an answer. See SpellAddsMana, AnswersARitualRidesOn and
        // ManaAfterADestroy.
        // A land sacrificing something else for one mana is not asked. See
        // LandSacrificesAnotherForOne.
        // Nor is the reminder of a Gold token, whose mana is the token's; the activated abilities
        // below are asked without it too (The First Iroan Games).
        // The eight families ruled 2026-09-18, all after the land strip for
        // the same reason. Each is documented on its own pattern in Combat.cs.
        // A trigger or a grant the card cannot fire itself is asked
        // without it (OnSomebodyElsesExplore, GrantedToTokens).
        // The table's tap rule is asked again without the grant, as it is
        // without a land face above. One mana granted to lands is blanked
        // the same way (OneManaGrantedToLands).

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

        private static readonly Regex SacrificesForMana = Rx(
            @"^[^\n:]{0,50}sacrifice[^\n:]{0,40}: add ", RegexOptions.Multiline);

        // …but a LAND that sacrifices something ELSE for ONE mana is a land
        // tapping for one: Lazotep Quarry's creature for a colour is
        // ManaFixing alone by hand, read 2026-10-15. Blanked on lands before
        // the rule above is asked.
        private static readonly Regex LandSacrificesAnotherForOne = Rx(
            @"^\{t\}, sacrifice an? (?:creature|artifact)[^\n:]{0,20}: add one mana[^\n]*", RegexOptions.Multiline);

        private static readonly Regex RitualAddsMana = Rx(@"(?:^|\n|\. )add [\w ]{0,20}\{[wubrgc]");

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

        // A POWERSTONE is Ramp however many and however made — 11 of 11
        // reviewed cards that make one carry the tag, one at a time included
        // (Powerstone Engineer, Horned Stoneseeker), unlike the Treasure. Read
        // 2026-10-13 without its reminder text, where Mishra, Lost to
        // Phyrexia's mode, The Brothers' War's chapter and Hall of Tagsin (a
        // land, after the land strip) print it bare. Not one handed to the
        // controller of something destroyed (Cityscape Leveler).
        private static readonly Regex MakesAPowerstone = Rx(@"\bcreates? [^.\n]{0,30}\bpowerstone tokens?");

        private static readonly Regex PowerstoneForSomebodyElse = Rx(@"(?:its|their) controller creates [^.\n]{0,30}powerstone");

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

        /// <summary>True when the card's Treasures are extra mana rather than a
        /// rider: several at once, or made by an ACTIVATED ability you can use
        /// again and again (Fountainport, Treasure Dredger, Warren Soultrader).
        /// ONE Treasure per TRIGGER is never Ramp, ruled 2026-09-29 — "un
        /// Treasure per trigger mai" — which overturns the "over and over" half
        /// of the 2026-09-18 ruling: on 09-23 the human had taken Ramp off
        /// Jolene, Orochi Soul-Reaver, Sword of Wealth and Power and Edward
        /// Kenway, whose triggers each make one. "A Treasure for each" on a
        /// trigger is still one per trigger (Edward Kenway). The reminder text
        /// is blanked first, because it carries a colon and would read as an
        /// activation. An Eldrazi Spawn or Scion is read as a Treasure since
        /// 2026-11-09, see SpawnOrScionToken.</summary>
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

        /// <summary>True when EVERY line that adds mana charges mana for it and
        /// hands back no more than it took, so the card converts colour without
        /// adding any. Per line for the same reason as
        /// <see cref="AllManaIsRestricted"/>: one free ability is enough to make
        /// the card ramp, however many paid ones sit beside it.</summary>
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

        /// <summary>True when the line adds a run of mana symbols and the mana it
        /// costs is not at least as large. A cost symbol that is not a number or a
        /// plain colour ({X}, a hybrid) counts as "more", as the run did before.</summary>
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
