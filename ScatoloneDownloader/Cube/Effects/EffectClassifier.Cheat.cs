using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Cheat"/>. The rulings are in
    /// docs/ontology/Cheat.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The same tribal guard for Cheat, ruled the same day: a type card
        // or a cost only that type pays (TribalCard, TribalCost).
        // A creature that GOES BACK TO THE HAND is not cheated in, ruled
        // 2026-11-03 ("toglierei Cheat ad entrambe perché la carta torna in
        // mano", Anzrag's Rampage and Random Encounter), wherever it came
        // from. Asked by blanking the line that returns it and re-asking the
        // table, so Cauldron Dance keeps the tag through its OTHER line (a
        // creature from the hand, sacrificed at the end step). See
        // PutThenReturnedToHand for the cards.
        private static bool IsCheat(string text) =>
            CheatPatterns.Any(p => p.IsMatch(text))
            && !OnlyCheatsATribe(text)
            && CheatPatterns.Any(p => p.IsMatch(PutThenReturnedToHand.Replace(text, " ")));

        private static bool OnlyCheatsATribe(string text) =>
            (TribalCard.IsMatch(NoncreatureOrATribe.Replace(text, " ")) || TribalCost.IsMatch(text))
            && !CheatPatterns.Any(p => p.IsMatch(WithoutTribalRecursion(text)));

        // Cheat: the mana cost of a card the player CHOSE is skipped — put
        // out of the hand or SEARCHED out of the library onto the
        // battlefield, or cast under a standing permission. Ruled
        // 2026-09-18 and redefined 2026-11-03 ("1. CA 2. NO 3. Fuori"):
        // nothing that comes off the TOP of a library is this tag any more,
        // whether it is cast free, put onto the battlefield, looked at and
        // chosen, revealed until a type, milled or cascaded into, once or
        // again and again; and EVERY cap keeps a card out, whatever sets it.
        // See docs/ontology/Cheat.md for the edges and the numbers.
        private static readonly Regex[] CheatPatterns =
        [
            // Out of hand. The lookahead keeps LANDS out — "put a basic
            // Forest card from your hand onto the battlefield" is Gaea's
            // Touch and is Ramp — and "their hand" is in because Show and
            // Tell is the card the whole family is named after.
            // The window is 60 and not 40 because Show and Tell lists four
            // card types before it gets to the noun. The land lookahead is
            // narrower on purpose: it uses [\w ], which stops at the first
            // comma, so a LIST that happens to mention lands (Show and Tell
            // again) still counts while "put a basic Forest card" does not.
            // Widened 2026-10-13 to "any number of" and to a card named
            // with a cap after the noun (Ghalta, Last March of the Ents,
            // Jhoira, Paladin Elizabeth Taggerdy, Vault 101's "hand or
            // graveyard", Yuna's Decision; the caps themselves out since
            // 2026-11-03, below) — but not a LESSER cap, ruled
            // the same day (Shadowfax, untagged: "lesser = niente"), and
            // not an OPPONENT putting from their own hand (Wumpus
            // Aberration), widened 2026-11-05 to a sentence of its own, ". That player
            // may put", after an exile (Divine Gambit: the opponent's free permanent is no
            // Cheat of yours; the Cheat.md 2026-11-03 ruling. Measured as a family: "that
            // player may put ... from their hand" 3 reviewed, 0 tagged). NOT "each player's
            // upkeep, that player may put" (Braids, Conjurer Adept: it carries you too).
            // A noun LIST that ends in a land is no land
            // card either, read 2026-10-25 as Bramble Familiar's out of
            // the library: Court of Bounty's "a creature or land card",
            // the one reviewed card it moves.
            // EVERY mana-value cap keeps a card out, ruled 2026-11-03 ("Ogni
            // tetto fuori", overturning the 2026-10-25 Covert Technician
            // ruling that a cap the BOARD sets was the X cap): the damage
            // dealt (Covert Technician, Broodcaller Scourge, named), the
            // lands you control (Anticausal Vestige, untagged by hand on
            // 10-26), a creature's power (Minn; Paladin Elizabeth Taggerdy's
            // "X or less", reached), the counters (Aether Vial's "equal
            // to"), as well as the lesser cap (Arni Metalbrow, Kodama of the
            // East Tree's "equal or lesser").
            // Read 2026-12-14 from Cheat.md's Caps section (2026-12-13: "An X
            // the player PAYS or CHOOSES" is a cap, "Fuori, come Aether Vial"): a
            // creature card "with mana value X", X the counters removed or the
            // mana paid (Mercadian Lift, Cheat by hand 12-06 and to be untagged;
            // Metathran Aerostat), and a cap on total power and toughness
            // ("A cap on something other than the mana value": Meek Attack).
            // Counted as a family before writing it: "put ... mana value X ...
            // from your hand" 1 reviewed tagged (Mercadian Lift) against 4 untagged
            // that no other rule proposes (Kinscaer Sentry, Eddie Brock, Jhoira,
            // Paladin Elizabeth Taggerdy), 3 unreviewed of which 1 proposed
            // (Metathran Aerostat); "total power and toughness" from the hand
            // 0 reviewed, 1 unreviewed and proposed (Meek Attack).
            // Nor EVERY OTHER player, "each other player may put a creature
            // card from their hand onto the battlefield" (Hunted Wumpus,
            // untagged by hand 2026-12-10, a veto: 0 of 1 reviewed with the
            // creature, 0 of 2 with Charmed Griffin's "artifact or
            // enchantment"): the opponents' free permanents are no Cheat of
            // yours, as the opponent's (Wumpus Aberration) and "that player"
            // (Divine Gambit) above.
            // Nor the controller of the spell the card countered (Fold into Aether). A
            // SPACECRAFT card is a tribe's (Unification), and TribalCard does not say so:
            // it leaves that subtype out for the other tags.
            Rx(@"(?<!opponent may |\. that player may |\beach other player may |\bits controller may )put (?:an?|any number of|up to \w+|one or more) "
                + @"(?!spacecraft cards?\b)"
                + @"(?![^.\n]{0,80}\b(?:lesser\b|less than\b|total power and toughness\b|mana value (?:equal to\b|x\b|\w+ or less\b)))"
                + @"(?![\w ]{0,25}(?<!(?:creature|artifact|enchantment|planeswalker|permanent),? or )(?:land|forest|island|swamp|mountain|plains) cards? from)"
                + @"[\w ,/-]{0,60}cards?[\w ,/'-]{0,80} from (?:your|their) hand(?: or graveyard)? onto the battlefield"),
            // Out of the library by a SEARCH, the one way a library card is
            // chosen. Natural Order, and since 2026-10-13 "any number of"
            // (Bilbo). Not a copy of a creature already on the battlefield,
            // ruled 2026-10-25 on March of Burgeoning Life ("stesso nome";
            // Tutor alone by hand). Not under a cap, ruled 2026-11-03 ("3.
            // Fuori", on Green Sun's Zenith): an X the player PAYS (Green
            // Sun's Zenith, Chord of Calling, Nature's Rhythm, Rocco, Fiend
            // Artisan), a fixed one (Woodland Bellower's 3, Protean Hulk's
            // total 6) or a lesser one (Rushed Rebirth, Vivien, Monsters'
            // Advocate) is Tutor alone. An X the BOARD sets ("where X is")
            // would stay, but no tutor in the store says it, so the guard
            // does not ask (an exemption for it was written and turned
            // nothing red, 2026-11-03). Protean Hulk's "total mana value 6
            // or less" is the fixed cap's own words; a separate "total"
            // alternative moved no card.
            // Any player's library, ruled 2026-11-08 ("Cheat", Bribery,
            // when Steal stopped taking cards): the card is chosen and its
            // cost skipped all the same (Inevitable Betrayal, named, Steal
            // alone by hand until then).
            Rx(@"search (?:your|target opponent's|an opponent's|that player's) library for (?:an?|any number of|up to \w+) "
                + @"(?![^.\n]{0,60}?\b(?:mana value (?:\d+|x) or less\b|lesser mana value\b))"
                + @"[\w ]{0,30}creature cards?(?! with the same name)"
                + @"[\w ,']{0,40}put (?:it|that card|them|those cards) onto the battlefield"),
            // The same search for an ARTIFACT, read 2026-12-12 from Cheat.md's
            // "SEARCHED out of your library ... onto the battlefield" (Tinker,
            // Tutor and Cheat by hand 12-06: Natural Order for artifacts). Only
            // when the SPELL's own line is the search, anchored at the start of
            // the line. Counted broad, "search your library for an artifact
            // card ... put it onto the battlefield" anywhere: 1 reviewed card
            // tagged and 4 untagged, and all four are the same search as a COST
            // of something else (Vexing Puzzlebox's 100 charge counters, Dyfed's
            // ultimate, Templar Knight's five attackers, Transmutation Font's
            // three tokens): Tutor alone, so the anchor is what keeps them out.
            Rx(@"^search your library for an artifact card, put that card onto the battlefield", RegexOptions.Multiline),
            // GONE 2026-11-03, with the human's "2. NO" and "Fuori" on a look
            // and a choice: every card put onto the battlefield from among
            // the cards LOOKED AT, REVEALED or MILLED (the 2026-10-13 ruling:
            // Arthur, Ojer Kaslem, Majestic Genesis, Bramble Familiar,
            // Vorinclex), or revealed or exiled "this way" (Doors of Durin,
            // Eladamri, Hew the Entwood, Over the Top), or revealed UNTIL the
            // first creature or permanent (the 2026-10-25 reading: Aspiring
            // Champion, Atla Palani, Polymorph's family). They keep what the
            // look already earns them, Filter, and nothing else.
            // A STANDING permission to cast free, and the discriminator is
            // GRAMMATICAL NUMBER. A standing permission covers a class of
            // spells, so its wording is plural — "Dragon spells … without
            // paying THEIR MANA COSTS" (Dracogenesis), "creature spells with
            // mana value 3 or less" (Aluren), "spells from your hand"
            // (Omniscience). The impulse rider covers the one card this card
            // just exiled and is always singular: "you may cast a spell from
            // among them without paying ITS MANA COST". Reading the object
            // phrase instead was tried first and let ten riders through,
            // because they name the card ten different ways.
            // The plural alone still let the MULTI-card rider through — Ugin
            // and Arcane Bombardment exile several and say "cast them
            // without paying their mana costs" — so the object phrase is
            // tempered as well: anything pointing back at cards this card
            // exiled is the rider, not a permission.
            // A FIXED cap keeps it out, ruled 2026-11-03 ("3. Fuori", on
            // Aluren's "mana value 3 or less", Cheat by hand on 09-08): the
            // free-cast side of the 2026-10-16 Bobblehead ruling. And any
            // "from among" is a pile, not a class of spells: Fevered
            // Suspicion's "among those nonland cards" got past "those
            // cards" (unreviewed, found 2026-11-03).
            Rx(@"(?:you|any player|each player|players) may cast "
                + @"(?!this card\b|this spell\b)"
                + @"(?![^.\n]{0,60}?\bmana value \d+ or less\b)"
                + @"(?:(?!\bamong\b|those cards|exiled|from exile|\bthem\b|copies)[\w ,'-]){0,60}"
                + @"without paying their mana costs"),
            // A spell out of your HAND cast free (Great Intelligence's Plan,
            // One with the Multiverse), ruled 2026-10-13, under no fixed cap
            // (2026-11-03: Marvo's 8 keeps it out).
            // GONE 2026-11-03 ("1. CA"): spells from among a PILE of exiled
            // cards, mine or theirs, the 2026-10-13 "carta grossa" (Etali,
            // Dance with Calamity, Kylox, Wand of Wonder, Plargg and Nassari,
            // Ral's −8, Kotis, Villainous Wealth, Epic Experiment), and
            // Ignite the Future's pile played free: what comes off the top is
            // CardAdvantage, however big it turns out to be.
            Rx(@"cast (?:a|an|up to \w+|any number of) (?![^.\n]{0,60}?\bmana value \d+ or less\b)[^.\n]{0,40}spells? from your hand"
                + @"[^.\n]{0,40}without paying (?:its|their) mana costs?"),
            // The spell may be named by colour and type, ruled 2026-12-23
            // (World War Hulk's "next red or green creature spell"): the
            // limits that take the tag away are on the COST.
            Rx(@"the next [\w ]{0,30}spell you cast [^.\n]{0,40}can be cast without paying its mana cost"),
            // Another spell's cost paid with something else (Dream Halls,
            // Cramped Vents, 2026-10-13). The spell may be named by a type
            // and come out of the graveyard too, read 2026-10-25: Anrakyr
            // the Traveller's "an artifact spell from your hand or
            // graveyard", Cheat and Reanimate by hand. Read 2026-11-03 by the
            // same rulings, each reviewed without the tag the shape never
            // offered and handed back: a TYPED spell from the hand (Darksteel
            // Monolith's "a colorless spell you cast from your hand"), one
            // with no zone named (Demon of Fate's Design's "an enchantment
            // spell by paying life"), and the next spell paid with life
            // (Marshland Bloodcaster, unreviewed). A real FIXED price for
            // every spell is no cap, ruled 2026-11-03 ("7. OK"): Leyline of
            // Mutation's {W}{U}{B}{R}{G}, Nissa, Worldsoul Speaker's eight
            // energy, Conspiracy Unraveler's collect evidence 10, each
            // untagged by hand before 10-25; a type of two words is a
            // tribe and is not read (Rooftop Storm's "Zombie creature
            // spells"). Not a spell cast from EXILE, ruled the same day ("8.
            // OK"): Charred Foyer's exile is its own impulse, a card off the
            // top, and Tlincalli Hunter never said "a spell".
            // Read 2026-12-14 from Cheat.md's Caps section (2026-12-13): As
            // Foretold's "a spell you cast with mana value X or less", X its time
            // counters, is a cap, so the first alternative skips it ("a {0} cost
            // for a spell of mana value X or less"). Counted: 1 card, unreviewed
            // and proposed; no reviewed or other card has the wording.
            Rx(@"rather than pay the mana cost for a spell(?! you cast from exile| you cast with mana value x\b)"
                + @"|rather than pay the mana cost for (?:[\w-]+ )?spells you cast"
                + @"|rather than pay the mana cost for (?:a|an) [\w-]+ spell you cast from your hand"
                + @"|rather than pay the mana cost of the next spell you cast"
                + @"|cast (?:a|an) (?:[\w-]+ )?spell(?: from your hand(?: or graveyard)?)? by paying [^.\n]{0,40} rather than paying its mana cost"),
            // GONE 2026-11-03 ("1. CA"): the cost paid otherwise for a card
            // off the TOP of a library, the 2026-10-25 Xander's Pact ruling
            // ("Cheat a tutti") — life (Bismuth Mindrender, Nashi, Valgavoth,
            // Gwenom, Bolas's Citadel, Inside Information), a discard (The
            // Infamous Cruelclaw), {1} (Jadzi) — and Eye of Duskmantle's
            // surveilled cards out of the graveyard, which keeps Regrowth.
            // GRANTING SUSPEND to a card out of your HAND is a free cast on a
            // timer, ruled 2026-10-13 (The Eleventh Doctor; The Tenth Doctor
            // realigned). Not the card suspending ITSELF (Rory Williams), nor
            // the spell you just cast and paid for (Taigam), and since
            // 2026-11-03 not a card off the top of the library (Sibylline
            // Soothsayer, The Parting of the Ways). Taigam's spell is a
            // "spell from your hand" in Gandalf of the Secret Fire's words,
            // untagged by hand on 10-26 (read 2026-11-03).
            Rx(@"(?<!\bspells? )from your hand[^\n]{0,250}gains suspend"),
            // …and the same suspend spelled out without the keyword, read
            // 2026-10-25: Alaundo the Seer's time counters on a card from
            // the hand, cast free when the last one is removed.
            Rx(@"from your hand and put [^.\n]{0,60}time counters? on it[^\n]{0,200}"
                + @"when the last time counter is removed[^\n]{0,80}you may cast it without paying its mana cost"),
            // GONE 2026-11-03 ("Fuori" on a look and a choice, "1. CA" on the
            // rest): a look at the top few and one of them cast free (Perception
            // Bobblehead's "lo mettiamo Cheat" of 2026-09-27, Aetherworks Marvel),
            // a look that exiles the one it keeps and casts it later (Djeru and
            // Hazoret, The Dragon-Kami Reborn, 2026-10-16), and an exile until a
            // NONLAND card cast free (Sarevok's Tome, Wanda's Vision). A look stays
            // Filter; the exiled card cast free stays CardAdvantage. Vault 112:
            // Sadistic Simulation's one card of the many it exiled is Filter
            // alone (ExileThatManyAndPlayOne, in the Filter table only).
            // A card out of your HAND cast free, as Great Intelligence's
            // Plan, when it is chosen first (The Seventh Doctor), and the
            // card a loot discarded (Malcolm, named 2026-10-13). One card
            // each; the impulse rider ("exile the top card … cast it") and
            // Steal's (Hidetsugu and Kairi) say neither.
            Rx(@"choose a card in your hand\.[^\n]{0,200}you may cast it without paying its mana cost"),
            Rx(@"you may cast the discarded card without paying its mana cost"),
        ];

        // "A noncreature OR Robot spell" names a tribe beside every noncreature
        // spell there is, which no tribal deck is needed to use: Vision, Spectral
        // Synthezoid's "you may cast a noncreature or Robot spell from your hand
        // without paying its mana cost" is Cheat by hand (2026-12-09, 1 of 1
        // reviewed with the Cheat wording; Firespitter Whelp and Harnesser of
        // Storms say it without a cast from the hand and carry other tags). The
        // tribal guard for Cheat is asked without it.
        private static readonly Regex NoncreatureOrATribe = new(
            @"\bnoncreature or [A-Z][\w'-]+ (?:creature )?spells?\b", RegexOptions.CultureInvariant);

        // The LINE that puts a creature onto the battlefield and gives it back
        // to the hand at the next end step or at end of combat, ruled
        // 2026-11-03 for Cheat ("toglierei Cheat ad entrambe perché la carta
        // torna in mano", on Anzrag's Rampage and Random Encounter): the card
        // is borrowed, not cheated in. Reached, and handed back for review:
        // Arthur, Marigold Knight (a look at the top six, back "at end of
        // combat"), Nahiri, the Harbinger's −8 and Swift Warkite (which keeps
        // Reanimate through its graveyard half). Cauldron Dance keeps the tag
        // through ANOTHER line, a creature from the hand sacrificed at the end
        // step, and so does any "sacrifice it" / "exile it" card: nothing here
        // says "to hand". Read on the line and not the sentence because the
        // return is the sentence after the one that puts. The returned object
        // is the creature that was put (it, that creature, those creatures),
        // never the card's own "this creature": Metathran Aerostat and
        // Dermoplasm bounce themselves and this rule leaves them alone
        // (Metathran Aerostat's "mana value X" is a cap since 2026-12-13, and
        // Cheat's own patterns leave it out). From the HAND too, asked
        // the same day ("Sì, da qualunque zona"): Ilharg, the Raze-Boar and
        // Surprise Deployment. And the return GRANTED to the creature put, a
        // quoted "At the beginning of your end step, return this creature to
        // its owner's hand" on the line that puts it (Aethermage's Touch; the
        // "this creature" inside the quote is the creature put, not the card).
        private static readonly Regex PutThenReturnedToHand = Rx(
            @"^(?=[^\n]*\b(?:next end step|end of combat|the end step)\b)[^\n]*"
            + @"\breturns? (?:it|that creature|those creatures|them|that card|those cards|the creature|each of them) "
            + @"to (?:your|its owner's|their owner's|their owners'|its owners'|the owner's) hand[^\n]*$"
            + @"|^[^\n]*\bonto the battlefield\b[^\n]*\bgains? ""at the beginning of (?:your|the next) end step, "
            + @"return this creature to (?:its owner's|your) hand\.?""[^\n]*$",
            RegexOptions.Multiline);
    }
}
