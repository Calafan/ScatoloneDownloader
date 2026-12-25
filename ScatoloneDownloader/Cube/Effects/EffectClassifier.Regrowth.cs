using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Regrowth"/>. The rulings are in
    /// docs/ontology/Regrowth.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The sibling of Reanimate: same origin, different destination.
        // A land out of the graveyard rebuilds a mana base; it reanimates
        // nothing. Done by BLANKING the phrase and asking whether the rule
        // still matches, so a card that returns a creature AND a land keeps
        // its tag. See LandOutOfTheGraveyard. The card's ways of bringing
        // ITSELF back are blanked for both tags (SelfRecursionWording,
        // ruled 2026-10-13), and a creature put back for somebody else for
        // Reanimate (ReanimatedForSomebodyElse), and one only a creature TYPE
        // can use (WithoutTribalRecursion), and for Regrowth a card of a
        // creature type returned TO HAND (2026-11-06) or cast out of a
        // graveyard (2026-11-08): WithoutTribalRegrowth.
        private static bool IsRegrowth(Card card, string text)
        {
            string yourOwnCards = OpponentsCardsBackToTheirHand.Replace(WithoutItsOwnRecursion(card, text), " ");
            return RegrowthPatterns.Any(p => p.IsMatch(text))
                && RegrowthPatterns.Any(p => p.IsMatch(WithoutTribalRegrowth(yourOwnCards)));
        }

        private static string WithoutItsOwnRecursion(Card card, string text) =>
            WithoutSelfRecursion(card, LandOutOfTheGraveyard.Replace(text, " "));

        // "Exchange your hand and graveyard" is a card from the graveyard for
        // every card of the hand, and the card is played when the graveyard is
        // the bigger one: CardAdvantage and Regrowth by hand (ruled
        // 2026-11-24, "CA + Regrowth", 1 of 1: no other card exchanges the two).
        // Declared above RegrowthPatterns, which reads it (static init order).
        private static readonly Regex ExchangesHandAndGraveyard = Rx(@"\bexchange your hand and graveyard\b");

        private static readonly Regex[] RegrowthPatterns =
        [
            // 90, not 70: Krile Baldesion's "return target creature card WITH MANA
            // VALUE EQUAL TO THAT SPELL'S MANA VALUE from your graveyard" runs to
            // 72 (2026-09-29).
            // 150 since 2026-10-13 for Rise from the Wreck's four targets, and
            // "graveyard OR exiled card with flashback you own" before the hand
            // (Sorceress's Schemes). A return that is the PRICE of keeping the
            // card is not this: Harvest Wurm is sacrificed "unless you return a
            // basic land card", untagged.
            // 180 since 2026-11-12 for Reconstruct History's five targets
            // ("up to one target artifact card, … and up to one target
            // planeswalker card from your graveyard to your hand", Regrowth by
            // hand; Rise from the Wreck's four were the longest before).
            // "graveyards" plural since 2026-12-12 (Saprazzan Bailiff's
            // "return all artifact and enchantment cards from all graveyards to
            // their owners' hands", Regrowth by hand, confirmed: any graveyard
            // counts, yours being among them). Counted broad: 1 reviewed
            // tagged, none unreviewed. Infernal Caretaker's "all Zombie cards"
            // stays out through the tribal guard (WithoutTribalRegrowth).
            Rx(@"(?<!unless you )return[\w ,'\-/]{0,180}from[\w ,'\-/]{0,30}graveyards?(?: or [\w ]{0,40})? to[\w ',]{0,20}hand"),
            // The instant an Aura holds in a graveyard, copied and cast again and
            // again, read 2026-12-23 (Spellweaver Volute).
            Rx(@"\bcopy the enchanted instant card\. you may cast the copy\b"),
            // The hand named BEFORE the card, read 2026-12-20: Desecrator Hag's
            // "return to your hand the creature card in your graveyard with the
            // greatest power", Storrev, Devkarin Lich's card "that wasn't put
            // there this combat". Not a card put there THIS TURN: bringing back
            // what just died is a save (No Rest for the Wicked, Protection).
            Rx(@"\breturn to your hand [\w ,'\-/]{0,80}cards? (?:in|from) your graveyard(?! that (?:was|were) put there\b[^.\n]{0,30}this turn)"),
            // Cards exiled out of a GRAVEYARD and later returned to their owners'
            // HANDS (Aurelia's Vindicator, The Spot — ruled Regrowth and Bounce
            // on 2026-09-29). Read 2026-10-13 for one card returned: "the
            // exiled card" (The Aesir Escape Valhalla), "target card exiled
            // with Nyla" (Nyla, Shirshu Sleuth).
            // One of them AT RANDOM put back, read 2026-11-12 on Gorex, the
            // Tombshell ("exile any number of creature cards from your
            // graveyard … choose a card at random exiled with Gorex and put that
            // card into its owner's hand", Regrowth by hand, 1 of 1).
            Rx(@"cards? from (?:a |your |their )?graveyards?[\s\S]{0,250}return [^.\n]{0,40}\bexiled\b[^.\n]{0,30} to (?:its|their) owners?'?s?'? hands?"
                + @"|cards? from your graveyard[\s\S]{0,250}\bchoose a card at random exiled with [^.\n]{0,30} and put that card into its owner's hand"
                // …and the card a DELVE exiled out of your graveyard, returned
                // later, read 2026-11-24 (the definition of 2026-11-08:
                // "also out of the exile the card moved it to"): Ethereal
                // Forager's "Whenever this creature attacks, you may return an
                // instant or sorcery card exiled with this creature to its
                // owner's hand", the delve cost having exiled it from the yard
                // (Regrowth by hand, 1 of 1: the only card that delves and
                // returns what it exiled).
                + @"|\bdelve\b[\s\S]{0,200}return [^.\n]{0,40}\bexiled with this [\w ]{1,20} to its owner's hand"),
            // The hand and the graveyard EXCHANGED, read 2026-11-24:
            // Harness Infinity's "Exchange your hand and graveyard" puts every card
            // of your graveyard into your hand, the definition of 2026-11-08 (a
            // card of your graveyard back to the hand), Regrowth and CardAdvantage
            // by hand (1 of 1: no other card exchanges the two zones).
            ExchangesHandAndGraveyard,
            // Removed 2026-11-24: "put … card from … graveyard into … hand"
            // matched 0 of 32580 store cards.
            // The rest of the wordings of 10-06..10-11, each tagged by hand on
            // every reviewed card that says it (2026-10-13): one of the top two
            // cards of your graveyard to hand (Phyrexian Grimoire); a pile of
            // them (Split the Spoils); a card on top of your library without a
            // target (Halo-Charged Skaab).
            // Read 2026-10-16, each the one reviewed card that says it and
            // tagged: a card CHOSEN in your graveyard and then cast (Conduit of
            // Worlds) or put into your hand when it does not go to the
            // battlefield (Cosmic Rebirth); the top card of a graveyard put on
            // top of the library (Guiding Spirit).
            //
            // The card may be chosen first and the d20 rolled after it, the
            // table's row doing the return: Aberrant Mind Sorcerer's "choose
            // target instant or sorcery card in your graveyard, then roll a d20.
            // / 1—9 | You may put that card on top of your library. / 10—20 |
            // Return that card to your hand" (Regrowth by hand, read 2026-11-06,
            // the same hand-or-top-of-library return as the line above and the
            // top-of-library ruling of 2026-09-19). Counted broad, a card in a
            // graveyard followed by "roll a d20": 1 reviewed card, tagged, none
            // unreviewed.
            Rx(@"target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,80}\byou may cast that card"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\bput it into your hand"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard, then roll a d20\.[\s\S]{0,200}?\breturn that card to your hand"
                // …and two cards chosen, the roll its own sentence, read
                // 2026-11-12 on Song of Inspiration ("Choose up to two target
                // permanent cards in your graveyard. Roll a d20 … Return those
                // cards to your hand" on every row, Regrowth by hand, 1 of 1).
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\. roll a d20\b[\s\S]{0,200}?\breturn those cards to your hand"
                // …and with no roll, the return a sentence or two later, read
                // 2026-11-29 on Deliver Unto Evil ("Choose up to four target
                // cards in your graveyard. If you control a Bolas planeswalker,
                // return those cards to your hand", Regrowth by hand) and ruled
                // the same day on Wake to Slaughter ("… An opponent chooses one
                // of them. Return that card to your hand. Return the other to
                // the battlefield", Reanimate by hand, "+Regrowth": the
                // definition of 2026-11-08, and 7 of the 8 reviewed Reanimate
                // cards that also put a graveyard card into the hand carry it).
                // Counted broad, "it" and "them" too: the same 2 reviewed cards,
                // none unreviewed.
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\breturn (?:that card|those cards) to your hand"
                // …and the card an OPPONENT chooses in your graveyard, returned
                // a sentence or more later, read 2026-12-20 as Wake to Slaughter:
                // Shrouded Lore's "Then put the last chosen card into your hand",
                // O-Kagachi Made Manifest's "defending player chooses a nonland
                // card in your graveyard. Return that card to your hand".
                + @"|\bchooses (?:a|an) [\w ,'\-/]{0,40}card in your graveyard\.[^\n]{0,250}?\b(?:return that card to your hand|put the last chosen card into your hand)"
                // A permanent card PLAYED from your graveyard this turn, read
                // 2026-11-12 on Kaldring, the Rimestaff ("{T}: You may play
                // target snow permanent card from your graveyard this turn",
                // Regrowth by hand; the casts from your graveyard say it, 6 of 7
                // reviewed tagged, Zul Ashur's tribe the seventh).
                + @"|\byou may play target [\w ]{0,30}permanent card from your graveyard this turn"
                + @"|the top card of [\w' ]{0,25}graveyard is [^,\n]{0,30}, put that card on top of"),
            Rx(@"cards? of your graveyard\.[^.\n]{0,60}put the other (?:one )?into your hand"
                + @"|from your graveyard[^\n]{0,120}put that pile into your hand"
                + @"|put (?:a|an) [\w ,'\-/]{0,40}cards? from your graveyard on top of your library"
                // Every creature of yours that dies goes back on top, read
                // 2026-12-08 on Mortuary ("Whenever a creature is put into your
                // graveyard from the battlefield, put that card on top of your
                // library", Regrowth by hand 12-06, 1 of 1). The card that puts
                // only ITSELF back ("When this creature dies, put it on top of
                // its owner's library": Undying Beast, untagged 09-08; Dark
                // Revenant) is a second life for itself and stays out.
                + @"|\bwhenever an? (?:nontoken )?creature (?:you control )?(?:dies|is put into your graveyard from the battlefield), (?:you may )?put that card on top of your library"),
            // A card EXILED out of your graveyard and then cast or played — the
            // card or its copy. Ruled 2026-10-13 ("Sì", 17 tagged: Kaervek,
            // Arcane Bombardment, Capricious Hellraiser, Scholar of Combustion,
            // Tersa, Quintorius Loremaster, The Tale of Tamiyo …); Nashi, Jacob
            // Frye, Storm of Memories and Containment Construct reached. Shiko,
            // Paragon of the Way, named as the exception that day (its copy is a
            // Reanimate), is Regrowth AND Reanimate since 2026-11-08 ("+Regrowth,
            // come Counterpoint"): its copy of a nonland card is a cast out of
            // the graveyard whatever lands. Out of "A graveyard" when the card is
            // copied there and then (Narset, Enlightened Exile, Psionic Ritual),
            // or cast later from among the cards YOU OWN exiled with it, which
            // are your own cards back (Dawnhand Dissident, read 2026-12-20).
            // Intrepid Paleontologist and Boiling Rock Rioter cast that way only
            // a tribe (Dinosaur, Ally) and stay out (WithoutTribalRegrowth).
            //
            // The exile has to be OF the graveyard card: no colon between it and
            // the card, because "Exile a creature you control: Return target
            // creature card from your graveyard to the battlefield" (Altar of
            // Bhaal // Bone Offering, Reanimate by hand, 2026-11-03) pays the
            // exile as a COST and let the Adventure's reminder "You may cast the
            // artifact later from exile" stand for the cast. Counted broad, an
            // exile cost followed by "card from your graveyard to the
            // battlefield": 3 reviewed cards, none tagged Regrowth (Altar of
            // Bhaal, Onakke Oathkeeper and Tomb Fortress, the last two
            // Reanimate and already not proposed Regrowth), and 5 unreviewed.
            // MEASURED AND REJECTED: leaving the reminder text out instead of
            // barring the colon ("(?<!\([^)\n]*)you may cast") fixes Altar of
            // Bhaal as well, but loses the cast of Desdemona, Freedom's Edge
            // (Regrowth by hand) and of Doom's Time Platform (unreviewed): 1
            // reviewed card wrong.
            //
            // The copy may come in a SENTENCE of its own, and the any-graveyard
            // exile is read as the line above reads it (Mnemonic Deluge's "Exile
            // target instant or sorcery card from a graveyard. Copy that card
            // three times. You may cast the copies", Wizard's Spellbook's d20
            // rows "Copy that card. You may cast the copy"; Regrowth by hand,
            // read 2026-11-06, under CASTING ANOTHER CARD out of a graveyard
            // and the any-graveyard ruling of 2026-10-16). Counted broad,
            // "exile ... card from a graveyard. [...] copy it / that card":
            // 2 reviewed cards, both tagged, none unreviewed. Reenact the
            // Crime ("target nonland card IN a graveyard that was put there
            // from anywhere this turn", untagged 09-23) stays out, ruled
            // 2026-12-13: a copy of what was put there this turn is an answer
            // of the moment, not a card bought back. Its "in" keeps it unread.
            Rx(@"exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from (?:your|each) graveyards?\b[\s\S]{0,200}?"
                + @"(?:you may (?:cast|play) (?!this card)|cast the cop(?:y|ies))"
                + @"|exile[^.\n]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b(?:[^.\n]{0,10}|\.[\s\S]{0,120}?)(?:and )?copy (?:it|them|that card)\b"
                // …and the card exiled as it reaches your graveyard: Mazzy,
                // Truesword Paladin's Auras (read 2026-10-30, 1 of 1).
                + @"|is put into your graveyard from the battlefield, exile it\.[^\n]{0,60}you may cast that card"
                + @"|exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b[\s\S]{0,200}?\bcast [^.\n]{0,60}\bfrom among cards you own exiled with\b"),
            // A token COPY of a NONCREATURE card exiled out of your graveyard,
            // ruled 2026-10-30 on Anikthea, Hand of Erebos's "non-Aura
            // enchantment card" (Regrowth kept by name), OVERTURNED for every
            // permanent card on 2026-11-06 ("Reanimate al posto di Regrowth"):
            // what enters is a nonland permanent back from the graveyard, which
            // is Reanimate's definition (APermanentCardType). The regex went with
            // it: narrowed to "noncreature|instant|sorcery card", it matched none
            // of the 32053 cards of the store.
            // …and cast from among the cards a collect-evidence or escape cost
            // exiled from it (Kylox's Voltstrider, Skyway Robber).
            Rx(@"(?:collect evidence|escape)[\s\S]{0,300}cast [^.\n]{0,60}from among cards exiled with (?:it|this)"),
            // The TOP OF A LIBRARY is a hand you have to wait one turn for, so
            // a card lifted out of a graveyard and put there is recursion.
            // Ruled 2026-09-19; all 5 reviewed cards written this way are
            // tagged. The BOTTOM is not in it — putting a card on the bottom of
            // a library is graveyard hate, which is why Barkform Harvester and
            // Chrome Companion stay out. Nor is an OPPONENT'S graveyard, which
            // is Misinformation shuffling their answers back in, not recursion
            // for you.
            Rx(@"put (?:up to |any number of )?(?:\w+ )?target[\w ,'\-/]{0,40}cards? (?:from|in)"
                + @"[\w ,'\-/]{0,30}(?<!an opponent's )graveyard[\w ,'\-/]{0,20}on top of"),
            // CASTING ANOTHER CARD out of a graveyard, ruled 2026-09-19. It is
            // reanimation for spells: the card never reaches your hand, but it
            // is bought back from the same place and for the same reason.
            //
            // The card that gives ITSELF a second cast is NOT this, which is
            // what splits a family that first measured at 10% and looked like
            // noise. Flashback, escape, harmonize, unearth and the rest are
            // printed ON the card they apply to: 54 reviewed cards carry one
            // and exactly one is tagged Regrowth — Sorceress's Schemes, which
            // earns it on a different line by returning a card to hand. Read
            // apart from that, the aimed family is 12 cards and 5 were tagged.
            //
            // Three shapes wrecked earlier drafts and each is excluded here.
            // "Costs {1} less to cast FOR EACH creature card IN your graveyard"
            // is cost reduction, so the cast must say FROM. "As an additional
            // cost to cast THIS SPELL, exile X cards from your graveyard" is a
            // price, so the pronoun list refuses "this spell" too. And
            // "WHENEVER YOU CAST a spell from your graveyard" only watches one
            // happen, the shape that keeps "whenever you draw a card" out of
            // CardAdvantage.
            //
            // The card may be DESCRIBED between its noun and "from", ruled
            // 2026-10-13 ("Regrowth sempre", once or every turn): Halo
            // Forager's "card with mana value X from a graveyard", Daring
            // Waverider, Wishing Well, Invoke Calamity; Seifer Almasy, Sword of
            // Once and Future and Gale, Waterdeep Prodigy, CardAdvantage alone
            // by hand, reached. A keyword's reminder is not a cast ("You may
            // cast cards with retrace from your graveyard": Deeproot
            // Historian, untagged).
            // "IF YOU'VE cast a spell from a graveyard" only watches one happen,
            // as "whenever you cast" does (Laboratory Drudge's "draw a card if
            // you've cast a spell from a graveyard or activated an ability of a
            // card in a graveyard this turn", CardAdvantage alone by hand, read
            // 2026-11-06). Counted broad, "you've / you have cast ... from a
            // graveyard": 1 reviewed card, untagged, no unreviewed. The wider
            // lookbehind "(whenever|when|if|after|each time) you('ve| have)?" was
            // MEASURED AND NOT SHIPPED: a full Dump with it moves no card
            // against this one, and "you have" alone says nothing in the store,
            // so the extra words would be dead alternatives.
            Rx(@"(?<!whenever you )(?<!you've )(?:may )?cast (?!this card\b|this spell\b|it\b)"
                + @"(?!cards with (?:retrace|flashback|escape|harmonize|jump-start|mayhem)\b)"
                + @"(?!(?:[\w ,'\-/]{0,40})?for each)[\w ,'\-/]{0,50}(?:spells?|cards?)\b[\w ,'\-/]{0,80}? "
                + @"from (?:among )?(?:cards in )?(?:your|a|any) graveyard"),
            // A card cast out of an OPPONENT'S graveyard — "that player's", "their"
            // — is never Regrowth, ruled 2026-10-16 ("solo Steal"): Tinybones, the
            // Pickpocket by hand, Deluxe Dragster changed by name. The two
            // possessives were in the list above until then. No Steal either
            // since 2026-11-08: a card of theirs played is CardAdvantage at most.
            //
            // A free cast of a card that can be a PERMANENT is Reanimate as well,
            // read 2026-10-16 from Counterpoint and Shiko, Paragon of the Way:
            // what lands may be a creature. See ReanimatePatterns.
            // "From ANY graveyard" is the same cast, ruled 2026-10-16: Urabrask //
            // The Great Work's chapter III ("Until end of turn, you may cast
            // instant and sorcery spells from any graveyard") is Regrowth like
            // Forgotten Cellar's one-turn "you may cast spells from your
            // graveyard this turn", and it is not CardAdvantage.
            //
            // MEASURED AND DROPPED 2026-10-13: the card described between
            // "graveyard" and "gains" (Desdemona, Freedom's Edge) and the keyword
            // given in quotes (The Grim Captain's Locker's "Escape—") reached no
            // card the cast patterns above do not already reach through the
            // escape cost and its reminder.
            Rx(@"target[\w ,'\-/]{0,50}cards? in (?:your|a) graveyard gains? "
                + @"(?:flashback|escape|harmonize|jump-start)"),
            // GAINS as well as HAS since 2026-10-13: Past in Flames, Will of the
            // Jeskai ("each instant and sorcery card in your graveyard gains
            // flashback"), reached.
            //
            // The permission can be spelled out instead of named: Kethis, the
            // Hidden Hand's "each legendary card in your graveyard gains 'You may
            // play this card from your graveyard'" (Regrowth by hand, 2026-10-20;
            // read 2026-11-06 as the flashback Otaria grants). Counted broad, a
            // graveyard card "gains" the permission: 1 reviewed card, tagged, none
            // unreviewed.
            Rx(@"(?:each|all|any number of) [\w ,'\-/]{0,40}cards? in your graveyard (?:ha(?:s|ve)|gains?) "
                + @"(?:flashback|escape|harmonize|mayhem|""you may play this card from your graveyard)"
                // …and in EVERY graveyard, yours among them (Otaria), which the
                // cast above read through the reminder's "their graveyard" until
                // that left its list on 2026-10-16.
                + @"|\b(?:instant|sorcery|instant and sorcery) cards in graveyards (?:ha(?:s|ve)|gains?) flashback"),
            // Removed 2026-11-24: "spells or cards … can be cast / may be cast
            // from your graveyard" matched 0 of 32580 store cards.
        ];

        // A land out of the graveyard was Ramp, ruled 2026-09-18 and read here
        // 2026-09-19; since 2026-10-13 only if the card filled that graveyard
        // itself (Ramp.md, LandsBackAfterFillingTheGraveyard). 7 reviewed cards
        // put one back and only 1 is tagged Reanimate. Summon: Titan and Will of
        // the Sultai rebuild a mana base; they do not reanimate anything.
        private static readonly Regex LandOutOfTheGraveyard = Rx(
            @"land cards? (?:from|in)[\w ,'\-/]{0,30}graveyard[\w ,'\-/]{0,20}(?:on)?to the battlefield[^\n.]{0,40}");

        // A card that brings ITSELF back from the graveyard reanimates nothing,
        // ruled 2026-10-13 ("mai Reanimate"): unearth, escape, sarcophagus,
        // "return this card from your graveyard to the battlefield", a death
        // trigger that returns it (Helbrute, Wave of Rats, Lunar Hatchling
        // named; 23 more reviewed cards realigned). It overturns the 09-19
        // measurement that rejected this veto. A card returning itself to
        // HAND is not Regrowth either, ruled 2026-10-13 ("Mai Regrowth (come
        // Reanimate)"): 16 reviewed cards tagged so (Hammer of Bogardan,
        // Furious Forebear, Ringwraiths …) reached and handed back, against the
        // 6 the hand had left untagged (Abzan Devotee, Whiteout, Curious
        // Cadaver …).
        private static readonly Regex SelfRecursionWording = Rx(
            // "returns this Aura from its owner's graveyard" since 2026-12-12
            // (Traveling Plague, Removal alone by hand 12-10: "that creature's
            // controller returns this Aura from its owner's graveyard to the
            // battlefield"), the card bringing itself back.
            @"[^.\n]*returns? (?:this card|this creature|this permanent|this Aura|SELFNAME) from (?:your|its owner's) graveyard to "
            + @"(?:the battlefield|your hand|its owner's hand)[^.\n]*"
            + @"|^(?:unearth|escape|sarcophagus|embalm|eternalize)\b[^\n]*"
            + @"|[^.\n]*you may cast (?:this card|SELFNAME) from your graveyard[^.\n]*"
            + @"|[^.\n]*when (?:this creature|SELFNAME) dies[^.\n]{0,80}return it to the battlefield[^.\n]*",
            RegexOptions.Multiline);

        /// <summary>The text without the card's ways of bringing ITSELF back,
        /// its old wording naming itself (ShortName: Akuta, Born of Ash writes
        /// "return Akuta", read 2026-11-01). See SelfRecursionWording.</summary>
        private static string WithoutSelfRecursion(Card card, string text)
        {
            string name = Regex.Escape(ShortName(card));
            string pattern = SelfRecursionWording.ToString().Replace("SELFNAME", name.Length > 0 ? name : "(?!)");
            return Regex.Replace(text, pattern, " ", SelfRecursionWording.Options);
        }

        // A return TO HAND limited to a creature TYPE is not Regrowth, ruled
        // 2026-11-06 ("Tribale non è Regrowth", asked on Ashcoat of the Shadow
        // Swarm against the 8 tagged tribal returns: Elderfang Ritualist,
        // Gallifrey Stands, Kami of Restless Shadows, Mirkwood Elk, Mtenda
        // Griffin, Mudflat Village, Spawnbed Protector, Tombstone). Scope:
        // Regrowth only — a tribal return to the BATTLEFIELD stays Reanimate
        // (WithoutTribalRecursion above). It is the same TribalCard, applied to
        // the sentences that put a card INTO YOUR HAND, and it blanks the
        // sentence so a card with another Regrowth on it keeps the tag.
        // A CAST of a tribal card out of the graveyard, left out on 2026-11-06,
        // is not Regrowth either, RULED 2026-11-08 ("tribale mai Regrowth"):
        // Zul Ashur's "cast target Zombie creature card from your graveyard",
        // Rivaz of the Claw's Dragon creature spell, Zask's Insect spells and
        // Jacob Frye's exiled and copied "Assassin card or card with
        // freerunning" lose the tag by name, as Deeproot Historian's Merfolk
        // and Druid cards with retrace were already untagged. So every sentence
        // that names a graveyard is asked, not only the ones into the hand.
        // Counted 2026-11-08: 6 reviewed casts of a tribal card from a
        // graveyard, all tagged; the 4 tribe-only ones lose it, Arcade Gannon
        // ("an artifact or Human spell") and Nashi, Moon's Legacy ("legendary
        // or Rat card") keep it, being open to any artifact or legend.
        // Not a tribe, besides what TribalCard refuses
        // (Aura, Equipment, Vehicle, Spacecraft, Cave, Saga since 2026-11-06, the
        // card types; the Saga was here first: Satsuki, hand Regrowth) and an
        // Arcane card (Hana Kami, The Unspeakable, unreviewed) — the ruling's "card types and supertypes
        // and the like". "Lesson" was in the count and moves no card (none
        // returns one from a graveyard), so it is not written. A sentence that
        // names a plain type besides the tribe keeps the tag, as UnrestrictedCard
        // does for Reanimate but wider: Rise from the Wreck's "creature card, ...
        // Mount card" is Regrowth by hand, and "a land card or Elf card" (Roots
        // of Wisdom), "creature or Food card" (Ragamuffin Raptor), "Dragon
        // creature card or Ugin planeswalker card" (Haven of the Spirit Dragon)
        // are left to the human as questions. Counted broad, every reviewed card
        // that puts a tribal card from a graveyard into the hand: 8 tagged and
        // reached (7 lose the tag, Kami of Restless Shadows keeps it on its
        // other mode), 1 untagged (Ashcoat), plus 44 unreviewed.
        private static readonly Regex TribalCardForRegrowth = new(
            @"(?!Arcanes?\b)" + TribalCardWording, RegexOptions.CultureInvariant);

        // creature, land and planeswalker are the plain types that stand beside
        // a tribe in a return to the hand; the casts add artifact (Arcade
        // Gannon's "artifact or Human spell") and legendary (Nashi, Moon's
        // Legacy's "legendary or Rat card"), 2026-11-08. ("artifact spell" was
        // tried beside "card" and moved no card of the store: removed.)
        private static readonly Regex APlainTypeBesidesTheTribe = new(
            @"\b(?:creature|land|planeswalker|artifact|legendary) (?:cards?\b|or\b)", RegexOptions.CultureInvariant);

        // …and the cast from among the cards you own exiled out of a graveyard
        // (Intrepid Paleontologist's Dinosaur spells), 2026-12-20.
        private static readonly Regex IntoYourHandOrAGraveyard = new(
            @"\b(?:to|into) (?:your|its owner's|their owner's) hand\b|\bgraveyards?\b|\bcards you own exiled with\b", RegexOptions.CultureInvariant);

        /// <summary>The text without the sentences that return a tribal card
        /// to the hand or cast one out of a graveyard. See TribalCardForRegrowth.</summary>
        private static string WithoutTribalRegrowth(string text) =>
            OneSentence.Replace(text, sentence =>
                IntoYourHandOrAGraveyard.IsMatch(sentence.Value) && TribalCardForRegrowth.IsMatch(sentence.Value)
                    && !APlainTypeBesidesTheTribe.IsMatch(TribalCardForRegrowth.Replace(sentence.Value, " ")) ? " " : sentence.Value);

        // A card taken out of an OPPONENT'S graveyard and put into THEIR hand is
        // not Regrowth: nothing is bought back, the opponent is handed their
        // answers again (Regrowth.md, "an opponent's graveyard alone" is out,
        // and "any graveyard counts" only when yours is among them). Read
        // 2026-12-12 on the three Advocates of 12-10 (Shieldmage
        // Advocate "Togliere Regrowth"): Forcemage Advocate (Buff),
        // Pulsemage Advocate (Reanimate through its other sentence, which
        // keeps it) and Shieldmage Advocate (Protection) were proposed
        // Regrowth, 0 of 3 reviewed tagged. Blanked, and the patterns asked
        // again, so a card with another Regrowth on it keeps the tag. Counted
        // broad ("from an opponent's graveyard to their hand"): the same 3
        // reviewed, and 2 unreviewed that lose the proposal with them (Nullmage
        // Advocate, Spurnmage Advocate).
        private static readonly Regex OpponentsCardsBackToTheirHand = Rx(
            @"\breturn [\w ,'\-/]{0,60}from an opponent's graveyard to their hands?\b");
    }
}
