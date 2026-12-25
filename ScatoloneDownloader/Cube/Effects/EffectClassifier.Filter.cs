using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Filter"/>. The rulings are in
    /// docs/ontology/Filter.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Shapes that look like selection and are not. Asked by STRIPPING and
        // re-asking, the same way the draw guard is, so that a card which
        // cloaks on one line and surveils on another keeps the tag it earned
        // on the second. See WithoutFalseSelection for the patterns, the
        // rulings and the cards each was read from.
        // Blood made again and again is a stream of rummages. See MakesBlood.
        // Explore is selection. See Explores.
        // A scry or surveil made once, beside what the card is for, is noise.
        // Asked once every other tag is known, because a spell is judged by
        // whether it does anything else. See SelectsOnlyInPassing.
        // A dig until a card type turns up, made once, is a card for a card.
        // Added after the in-passing gate, which only blanks a scry or a
        // loot, so it is not asked again. See RevealsUntilATypeIntoHand.
        // The exile form and the mutate trigger: see ExilesUntilATypeAndTakesIt.
        // A clash that comes again, after the in-passing gate: see ClashesWith.
        // The two tags are EXCLUSIVE, ruled 2026-09-27 — "se ha CardAdvantage
        // non ha Filter" — overturning 2026-09-19, which had a card that
        // selects AND comes out ahead carry both. The hand tags had split on
        // it: every such card was tagged both up to 09-22, and on 09-23 the
        // human moved eight of them to CardAdvantage alone (Meat Locker,
        // Overlord of the Floodpits, Polygraph Orb, Star Charter …) while
        // Focus the Mind still carried both on the same words. Asked last,
        // after every rule that adds the draw. Asked PER ABILITY since
        // 2026-09-29, see SelectsAndGainsOnDifferentAbilities.
        private static bool IsFilter(Card card, string text, CardEffect otherTags)
        {
            bool gains = otherTags.HasFlag(CardEffect.CardAdvantage);
            if (GainsACardAndSelects(card, text) || (gains && SelectsEveryTimeGainsSometimes(text)))
            {
                return true;
            }

            bool selects = (Selects(text) && !SelectsOnlyInPassing(card, text, otherTags & ~CardEffect.CardAdvantage))
                || TakesTheFirstOfAType(text) || ClashesAgainAndAgain(text);

            return selects
                && (!gains || Hideaway.IsMatch(text)
                    || SelectsAndGainsOnDifferentAbilities(card, text) || SelectsAndGainsOnDifferentModes(card, text));
        }

        private static bool Selects(string text)
        {
            string selecting = WithoutFalseSelection(text);
            return FilterPatterns.Any(p => p.IsMatch(selecting)) || KeepsOneOfSeveralExiled(text)
                || OneChosenFromAMillOrReveal.IsMatch(text) || PhasingLoot.IsMatch(text)
                || DrawsForWhatItDiscarded.IsMatch(text) || MakesBloodAgainAndAgain(text)
                || MakesMapsAgainAndAgain(text) || Explores.IsMatch(Parenthetical.Replace(text, " "));
        }

        private static bool TakesTheFirstOfAType(string text) =>
            Abilities(text).Any(a => (RevealsUntilATypeIntoHand.IsMatch(a) || ExilesUntilATypeAndTakesIt.IsMatch(a))
                && !AbilityRepeats(MutateTrigger.Replace(Quoted.Replace(Parenthetical.Replace(a, " "), " "), " ")));

        private static bool ClashesAgainAndAgain(string text) =>
            Abilities(text).Any(a => ClashesWith.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // Exiling several and playing only one is a count of zero. Asked of
        // the whole card rather than of the ability, because it has to
        // withdraw the several-cards claim that ImpulseOfSeveralCards and
        // ExileSeveralAndPlayThem both make on those same words; no reviewed
        // card carries this shape and a real multi-card impulse as well.
        // Read 2026-10-16: unless the ability that says it comes round again
        // (Fireglass Mentor, every second main phase) — one of two, every
        // turn, is a card each time. A "whenever" trigger too, modal or not,
        // read 2026-11-28: Tectonic Giant's attack trigger, CardAdvantage
        // alone by hand (+CardAdvantage -Filter); 3 of 3 reviewed that repeat
        // are tagged (Fireglass Mentor, Tectonic Giant, and Jaya, Fiery
        // Negotiator, whose +1 keeps its Filter here and gets its card
        // elsewhere), 5 of 5 that run once are not (Heroes' Hangout, Riverwheel
        // Sweep, Strongbox Raider, and the two that sacrifice themselves).
        // Until then only an upkeep trigger with no bullet counted. Asking
        // only RepeatsWithoutPayingACard was MEASURED AND REJECTED: it read
        // "Solved — Sacrifice this Case:" (Case of the Burning Masks) and
        // the "whenever" granted by Feral Encounter as a repeat, and took
        // Jaya's Filter.
        private static bool KeepsOneOfSeveralExiled(string text) =>
            Abilities(text).Any(a => ExileSeveralAndChooseOne.IsMatch(a)
                && !((a.StartsWith("At the beginning of", StringComparison.OrdinalIgnoreCase)
                        || a.StartsWith("Whenever", StringComparison.OrdinalIgnoreCase))
                    && !a.Contains("discard", StringComparison.OrdinalIgnoreCase)));

        //   And five more ways the same card is handed back, which the loot
        //   pattern above does not cover because none of them says "discard"
        //   in the loot's order: putting cards from your hand on top (Dream
        //   Cache), shuffling one in (Lat-Nam's Legacy), paying back the card
        //   you just drew (Jandor's Ring), a discard unless something else is
        //   paid ("then discard N cards unless"), and a discard split across two
        //   sentences (Green Goblin, Alpharael). Added 2026-09-16.
        //   Not the card put on top as the COST of an activation, read
        //   2026-12-08: Hidden Retreat's and
        //   Penance's "Put a card from your hand on top of your library:" pay
        //   for a prevention and select nothing (Protection alone by hand, 2 of
        //   2; Leashling, unreviewed, loses the Filter it had from it).
        //   The bottom of the library is the same price as the top after a draw
        //   (Sawtooth Loon); put there first, before the draw, it is a rider of
        //   the removal spell and not Filter (Fire Prophecy, Volcanic Spite).
        private static readonly Regex DrawPaidForWithACard = Rx(
            // Nor the one card put back after drawing the WHOLE library (Enter
            // the Infinite, read 2026-12-23): the gain is all the others.
            @"(?<!\bnumber of cards in your library, then )put \w+ cards? from your hand[^\n]{0,30}on top(?! of your library:)"
            + @"|draws? \w+ cards?, then put \w+ cards? from your hand on the bottom of your library"
            + @"|shuffle (?:a|\w+) cards? from your hand into your library\. if you do, draw"
            + @"|discard the last card you drew"
            + @"|then discard \w+ cards? unless"
            + @"|discards? a card\. then draws? a card");

        // Sadistic Simulation's chapter III, in the Filter table (and in Cheat's
        // until 2026-11-03).
        private static readonly Regex ExileThatManyAndPlayOne = Rx(
            @"exile that many cards from the top\. you may play one of those cards without paying its mana cost");

        private static readonly Regex LearnWord = Rx(OneLearn, RegexOptions.Multiline);

        // Filter is selection at NO net gain: look at some and take one, or
        // hand back exactly what you drew. The rummage family — "you may
        // discard a card. If you do, draw a card" — is the plainest shape
        // there is and had never been read: 14 cards fired on the "you may
        // discard a card. If you do, draw" pattern and 12 of them were
        // already tagged by hand. The activated version ("Discard a card:
        // Draw a card") is the anchored pattern with the colon; its
        // lookahead is what keeps CYCLING reminder text out, because
        // cycling pays a card to replace itself and attacks nobody.
        // Added 2026-09-19.
        // Scry and surveil ARE Filter, ruled 2026-09-19 unconditionally —
        // overturned 2026-09-27 for one made once in passing, see
        // SelectsOnlyInPassing. Read across every printed form, which "scry \d" was
        // not: the bulk carries "scry X" on 17 cards and "surveil X" on 6,
        // and a handful say "scries"/"surveils" because the subject is a
        // player. The count is required so that "whenever you scry OR
        // surveil" — a trigger that watches one happen — stays out.
        // EMPOWER JACE N makes a Jace planeswalker token whose whole job is
        // "[-1]: Surveil 1" and "[-3]: Draw a card", so the keyword is a
        // Filter by itself. Ruled 2026-09-19. Thirty-five cards print it and
        // 31 carry the reminder text, which the surveil rule below already
        // reads; this is for the four that do not — Sanctum Lurker,
        // Theorist's Sanctum, Jace Reality Sculptor and Fatehold Charm.
        // The token is a PLANESWALKER, so Tokens stays out of it.
        private static readonly Regex[] FilterPatterns =
        [
            Rx(@"\bempowers? jace\b"),
            Rx(@"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b"),
            // LEARN is this tag, ruled 2026-11-12 ("Learn = Filter"):
            // the rummage it offers is a loot. Pop Quiz, tagged by hand;
            // the other 14 reviewed learn cards (Divide by Zero, Cram
            // Session, Field Trip, Study Break …) handed back. None of
            // them is CardAdvantage, which would exclude it (09-27). Not
            // You Find the Villains' Lair's mode NAMED "Learn Their
            // Secrets", whose loot is read by its own words.
            // OVERTURNED IN PART 2026-11-24 ("Learn è Filter ma con le
            // stesse regole. Se assieme ad altro no, se è su un permanente
            // solo se ripetuto"): beside another effect it is a rider and
            // loses the tag: of the 21 reviewed learn cards of the store, 14
            // are tagged Filter and 12 of them lose it (to be handed back),
            // while the 7 untagged ones are now right; Pop Quiz and
            // Overgrown Arch keep it.
            // The word is asked in OneScryOrSurveil and
            // LearnBesideAnotherEffect (Cards.cs), not here.
            // Read through LearnWord (the same 21 cards as the pattern
            // it replaced, measured 2026-11-24).
            LearnWord,
            Rx(@"look at the top \w+ cards? of your library"),
            // An EXPLORE said in its own words, read 2026-11-13 (explore =
            // Filter, 2026-09-29): Kianne, Dean of Substance's "{T}: Exile
            // the top card of your library. If it's a land card, put it into
            // your hand. Otherwise, put a study counter on it", a land into
            // the hand or a counter on the card, every tap (Tokens,
            // CardAdvantage and Filter by hand). Counted: it is the only card
            // in the store that exiles the top card and keeps it only if it
            // is a land; no other reviewed card says it.
            Rx(@"exile the top card of your library\. if it's a land card, put it into your hand\. otherwise, put an? \w+ counter on it"),
            // SEVERAL UNDER A CAP, ONCE, is still this tag (United
            // Battlefront, read 2026-11-06), said as a dig: Aurora
            // Awakener's "reveal cards … until you reveal X permanent cards
            // … Put any number of those permanent cards onto the
            // battlefield, then put the rest … on the bottom" as it enters,
            // Filter by hand (2026-11-28, 1 of 1). The dig that puts ALL of
            // them in chooses nothing (Auspicious Starrix, untagged), and a
            // land dug for is Ramp (Open the Way, Will Riker).
            Rx(@"reveal cards from the top of your library until you reveal (?:x|two|three|\d+) permanent cards\b[^.\n]{0,80}\. "
                + @"put any number of those permanent cards onto the battlefield"),
            // A dig for a creature of the SACRIFICED creature's type, which
            // TribalCard keeps from being Cheat: Descendants' Fury, Filter
            // by hand like Call to the Kindred's look at five (read
            // 2026-10-30). Not widened to a printed type: Hei Bai's
            // "Shrine card" is Filter by hand and Tom Bombadil's "Saga
            // card" untagged, 1 to 1 (until 2026-11-24: Tom Bombadil is
            // Filter since then, by its own pattern below).
            //
            // GENERALISED 2026-11-24 ("la definizione 1 è corretta":
            // reveal or exile from the top until a hit, the rest to the
            // bottom, at zero net balance is Filter): what makes it level
            // is the PERMANENT sacrificed to pay for it, whatever the card
            // dug for. Audacious Reshapers ("{T}, Sacrifice an artifact:
            // reveal … an artifact card"), Dreamshaper Shaman ("pay … and
            // sacrifice a nonland permanent. If you do, reveal …") and the
            // old Descendants' Fury are Filter by hand, and Kethek,
            // Crucible Goliath ("sacrifice another creature. If you do,
            // reveal … a nonlegendary creature card with lesser mana
            // value") is REACHED (+Filter, handed back). Counted, "sacrifice
            // a/an/another/one of … reveal cards … until … onto the
            // battlefield … the rest on the bottom": 4 reviewed cards, 3
            // tagged Filter and Kethek the reached one.
            // WIDENED THE SAME DAY ("Filter a entrambe"): the
            // definition counts only the zero balance, so WHERE THE REST
            // GOES (exiled, shuffled, the bottom) and WHERE THE CARD GOES
            // (the battlefield or the hand) do not matter, and the
            // permanent sacrificed may be the card ITSELF: Sacred Guide's
            // "Sacrifice this creature: Reveal … a white card. Put that card
            // into your hand and exile all other cards" (untagged by hand)
            // and Aspiring Champion's "sacrifice it. If you do, reveal …
            // shuffle the rest" (Burn by hand, which it keeps) are REACHED,
            // +Filter. This replaces the note that kept Aspiring Champion
            // out for shuffling. Spinner of Souls, Rohirrim Chargers and
            // House Cartographer pay nothing and repeat, which is
            // CardAdvantage: none of them says "sacrifice" before the dig.
            Rx(@"\bsacrifice (?:a|an|another|one of|this \w+|it)\b[^\n]{0,150}?\breveal cards from the top of your library until you reveal [^.\n]{0,100}[.,]"
                + @"[^\n.]{0,40}\b(?:onto the battlefield|into your hand)\b"),
            // …and Tom Bombadil's dig for a Saga on the final chapter of one:
            // that Saga then leaves, one out and one in, zero balance
            // (2026-11-24, "… definizione 1: il permanente pagato"), REACHED
            // (untagged by hand), 1 of 1: no other card says it.
            Rx(@"whenever the final chapter ability of a saga you control resolves, reveal cards from the top of your library until you reveal a saga card\. put that card onto the battlefield"),
            // …and an ARTIFACT's polymorph, the dig paid with the target's
            // sacrifice: the artifact is almost always your own (2026-12-20,
            // Shape Anew). A creature's polymorph stays Removal (Polymorph,
            // Proteus Staff, Transmogrify).
            Rx(@"the controller of target artifact sacrifices it, then reveals cards from the top of their library until they reveal an artifact card"),
            // A creature that ONCE (it enters, it exploits) sacrifices "a
            // creature" — itself included — to draw ONE card is -1 +1, zero
            // balance, Filter and no CardAdvantage (ruled 2026-11-24,
            // "Filter"): Crypt Lurker's "you may sacrifice a creature or
            // discard a creature card. If you do, draw a card" (the discard
            // is parity anyway) and Stitched Assistant's "when this creature
            // exploits a creature, scry 1, then draw a card", both Filter by
            // hand. Two cards stay CardAdvantage (Fell Stinger, Unscrupulous
            // Contractor) and a sacrifice that repeats does too (Soulreaper
            // of Mogis, Gibbering Barricade, Spark Reaper, Kels, Thalia and
            // The Gitrog Monster). The scry may be blanked first (the rider
            // veto), hence the loose gap before "draw". Not "ANOTHER
            // creature": it cannot be the card itself, so the one card is a
            // gain (a permanent paid is no card, 2026-11-07); no card in the
            // store says it on entering (2026-11-24).
            Rx(@"^when this creature enters, you may sacrifice a creature(?: or discard a creature card)?\. if you do, draw a card\."
                + @"|^when this creature exploits a creature,\s*(?:scry \d+)?,?\s*(?:then\s+)?draw a card\.", RegexOptions.Multiline),
            // The same level swap with the dig EXILED and CAST: Unpredictable
            // Cyclone makes a cycling ability exile cards "until you exile a
            // card that shares a card type with the cycled card", cast it
            // free and put the rest on the bottom — the draw it replaces
            // for a card (Filter by hand, read 2026-11-24, 1 of 1:
            // no other card says "shares a card type with the cycled card").
            Rx(@"exile cards from the top of your library until you exile a card that shares a card type with the cycled card\."
                + @"[^\n]{0,80}\bthen put the exiled cards that weren't cast this way on the bottom of your library"),
            // Removed 2026-11-24: "discard … then draw" matched 0 of 32580
            // store cards.
            Rx(@"draws? [\w ]{0,20}cards?[.,] ?(?:then |and )?(?:you may )?discards?"),
            // The same exchange written discard-first WITH a count:
            // "Discard a card, then draw two cards" (Romantic Rendezvous,
            // Summon: Kujata's third chapter), which the pattern above
            // misses (it wants the draw first; the "discard … then draw"
            // pattern removed above could not cross the comma). The
            // lookahead keeps CYCLING out, which is what an earlier and
            // looser version of this pattern swallowed: it fired
            // on 45 cards of which only 4 were tagged.
            // Not THEIR loot: Memory Worm makes the player it hit discard
            // and draw (untagged Filter by hand, 2026-10-14). "Target
            // player" can be you, and Forget is Filter by hand.
            Rx(@"(?<!\bthat player )discards? (?!this card)(?:a|one|two|three|four|five|x|\d+) cards?,? (?:then |and )(?:you )?draws?"),
            Rx(@"you may discard (?:a|one|up to \w+|any number of) cards?\.? ?(?:if you do, )?draws?"),
            Rx(@"discards? (?:a|one|up to \w+|any number of|that many) cards?, then draws? that many"),
            // The card discarded may be NAMED by a word — "Discard a
            // Mountain card or a red card: Draw a card" (Chandra's
            // Regulator, tagged 2026-10-20). One card only: Sphinx of the
            // Chimes discards two named cards for four. A veto for a LAND
            // card (Soul of Windgrace, CardAdvantage alone) was tried and
            // moved no card.
            Rx(@"^[^\n:]{0,50}discard (?!this card)(?:(?:a|an|one) [\w-]+ card|(?:a|one|\w+) cards?)[^\n:]{0,30}: ?draw",
                RegexOptions.Multiline),
            // The two halves change hands without the word "discard": you may
            // draw and then hand one back (Oblivious Bookworm, Rook Turret),
            // or pay the card by some other verb — Brainstorm and Dream Cache
            // put cards back on top, Lat-Nam's Legacy shuffles one in,
            // Jandor's Ring hands back exactly what it just drew. Each is a
            // card changing places at no net gain, which is Filter exactly.
            //
            // Loot is not reused wholesale, which was tried and measured:
            // Loot's middle alternative reads CYCLING reminder text as a loot
            // and fires on 45 cards of which 4 are tagged, costing 42 false
            // positives on its own. DrawPaidForWithACard (Cards.cs) is the
            // part that was kept: its five alternatives fire on 3, 1, 1, 5
            // and 1.
            Rx(@"(?:you may )?draws? (?:a|one|\w+) cards?\. if you do, discard"),
            // The card can be a LAND instead, either way round: Highway
            // Robbery's "discard a card or sacrifice a land. If you do,
            // draw two cards" is level with the spell counted, and was
            // read as a draw two. Named Filter by the human 2026-09-27.
            Rx(@"(?:sacrifice[\w ]{0,25}or )?discard (?:a|one|\w+) cards?(?: or sacrifice (?:a|an) \w+)?\. if you do, draw"),
            // N for N: Horrid Shadowspinner draws its power and hands the
            // same number back, which is a rummage however big.
            Rx(DrawThatManyHandedBack),
            // N for N plus ONE, with the spell itself spent: Valakut
            // Awakening's "put any number of cards from your hand on the
            // bottom of your library, then draw that many cards plus one"
            // is the count of 2026-11-07 ("the card itself is a card", -1
            // +1 for the spell) and the put-back-and-draw of Brainstorm
            // and Dream Cache (DrawPaidForWithACard): Filter by hand,
            // 2026-11-24, 1 of 1. Into the Fire's second mode says
            // the same words (Wipe by hand, 10-09) and is REACHED, +Filter.
            Rx(@"put any number of cards from your hand on the bottom of your library, then draw that many cards plus one"),
            // …and the other way round, a card back FOR EACH card
            // discarded, read 2026-11-06: Change of
            // Fortune's wheel of your hand and Mishra's Command's "they
            // may discard up to X cards. Then they draw a card for each
            // card discarded this way" (Filter by hand, 11-05 and 11-03).
            Rx(@"\bdiscard (?:your hand|up to \w+ cards)[.,] then (?:they |you )?draws? a card for each card "
                + @"(?:you've |they've )?discarded"
                // The same wheel counted "equal to": Borrowed Knowledge's mode (2026-12-20).
                + @"|\bdiscard your hand, then draw cards equal to the number of cards discarded this way"),
            DrawPaidForWithACard,
            // A discard charged as an ADDITIONAL COST is still a card
            // changing places — Grab the Prize pays one to draw two, which
            // with the spell itself is exactly level, and is functionally
            // Abandon Attachments with the discard moved into the cost line.
            // Ruled 2026-09-19.
            Rx(@"as an additional cost to cast this spell,[^\n.]{0,60}discard"
                + @"[\s\S]{0,120}draws? (?:a|one|two|three|four|five|x|\d+) cards?"),
            // SOMEBODY ELSE'S TOP, rearranged or trimmed, ruled 2026-09-27
            // ("sì, guardare e basta no"), overturning the 2026-09-19
            // measurement that had it out at 2 of 8. What counts is doing
            // something to the cards — back in any order, one into their
            // graveyard, one to the bottom, one exiled: Natural Selection
            // and Elemental Augury print the same words and were tagged
            // both ways. Only LOOKING is not this (Orcish Spy, Visions).
            // A card that then lets you CAST from that pile is not this
            // either: their cards played are CardAdvantage at most (Black
            // Cat, Laughing Jasper Flint; Steal until 2026-11-08, and three
            // or more are Mill too since 2026-11-28). Not inside brackets: manifest
            // dread's reminder has the victim look at their own library.
            // Only a top YOU could be the owner of, ruled 2026-11-06 ("Fuori:
            // solo le tue carte"): Filter is choosing the cards you will have,
            // so "TARGET OPPONENT's" and "EACH OPPONENT's" left (Cruel Fate,
            // Sealed Fate, Precognition, 3 of 3 by hand, named), and "target
            // player" stays because you can point it at yourself, like Forget.
            Rx(@"(?<!\([^()\n]*)looks? at the top (?:\w+ )?cards? of "
                + @"(?:target player's|their|that player's) library"
                + @"(?![^\n]{0,300}\byou may (?:play|cast))[^\n]{0,200}"
                + @"(?:in any order|into (?:their|that player's) graveyard|on the bottom of (?:their|that player's) library"
                + @"|exile (?:one|any number) of (?:them|those cards)|puts? one of them back)"),
            // The top card looked at every upkeep until ONE of a kind is
            // taken, and then the card transforms: one card chosen, even
            // once (Filter, 2026-11-06). Sidequest: Catch a Fish,
            // Filter by hand since 2026-09-25 with no rule reading it.
            Rx(@"look at the top card of your library\. if it's an? [\w ]{0,30}card, you may reveal it and put it "
                + @"into your hand\. if you put a card into your hand this way, [^.\n]{0,60}\btransform"),
            // MILL OR REVEAL N AND KEEP ONE is the look-at-N shape, ruled
            // 2026-09-27: "sì, ma in caso di terre è ManaFix". Cache Grab,
            // Malevolent Rumble, Rosheen and Wood Sage were tagged, Eerie
            // Gravestone was the human's slip. A LAND kept this way is
            // ManaFixing instead — see LandFromAmongThemToHand. "From among
            // the MILLED CARDS" is the same words (Seed of Hope, Picklock
            // Prankster, Wrenn and Realmbreaker's −2, 2026-10-14).
            // "Put up to one enchantment card MILLED THIS WAY into your
            // hand" (Terra, Magical Adept, 2026-10-16). "Then RETURN a
            // creature card milled this way to your hand" (Monster
            // Manual's Zoological Study, 2026-10-23).
            Rx(@"(?:\bmill|reveal the top) (?:\w+|x) cards?[^\n]{0,120}?"
                + @"(?:put [^\n]{0,60}from among (?:them|the cards milled this way|the milled cards) into your hand"
                + @"|put all of them with that name into your hand"
                + @"|put (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way into your hand"
                + @"|return (?:up to one|a|an|one) [\w ,'\-]{0,40}cards? milled this way to your hand)"),
            // …and the one kept CAST free or put ONTO THE BATTLEFIELD, read
            // 2026-10-16, each the one reviewed card that says it: "mill X
            // cards. You may cast an instant or sorcery spell … from among
            // them without paying" (Summons of Saruman), "mill seven cards.
            // Then put a creature, enchantment, or land card from among the
            // milled cards onto the battlefield" (Bramble Familiar), and
            // "reveal the top X cards … put any number of Aura cards … from
            // among them onto the battlefield" (Knickknack Ouphe; the
            // look-at form of it is 7 of 7 reviewed). Not a LAND alone,
            // which is Ramp (Shigeki, the 2026-09-20 ruling below).
            // Without the "may" and with a long cap: Smelting Vat puts
            // "up to two noncreature artifact cards with total mana value
            // less than or equal to the sacrificed artifact's mana value"
            // (tagged 2026-10-22). Not ALL of a kind, which is no choice
            // (Animist's Awakening's lands, Muxus's Goblins), nor A
            // RANDOM one (Getaway Barrel).
            Rx(@"\bmill (?:\w+|x) cards?\. you may cast [^.\n]{0,80}from among them without paying"
                + @"|\bmill (?:\w+|x) cards?\. then put [^.\n]{0,60}from among the milled cards onto the battlefield"
                + @"|reveal the top (?:\w+|x) cards? of your library\. (?:you may )?put (?!all\b|a random\b|(?:a|up to one) (?:basic )?land cards?\b)"
                + @"[^.\n]{0,120}from among them onto the battlefield"),
            // …and CHOSEN from among them before they go to hand: Green
            // Sun's Twilight reveals X plus one and keeps a creature
            // and/or a land (Filter by hand, 2026-10-14).
            Rx(@"reveal the top (?:\w+|x)(?: plus one)? cards? of your library\. choose [^.\n]{0,60}from among them\. "
                + @"put (?:it|that card|those cards) into your hand"),
            // …and said as "put one of them" (Reviving Vapors, 2026-12-20).
            Rx(@"reveal the top (?:\w+|x) cards? of your library and put one of them into your hand"),
            // A DIG that offers each card in turn until you keep one: you see
            // more than you keep (Tainted Pact, 2026-12-20).
            Rx(@"exile the top card of your library\. you may put that card into your hand unless[^.\n]{0,80}\. "
                + @"repeat this process until you put a card into your hand"),
            // Four more shapes named Filter by the human on 2026-09-27, one
            // card each in the reviewed set: a WHEEL that gives back what
            // it took (Winds of Change), a search that EXILES what it finds
            // to thin the library (Foresight, Mana Severance), and Scroll
            // Rack trading cards from hand with the top.
            Rx(@"shuffles? (?:the cards from )?(?:their|your) hand into (?:their|your) library, then draws? that many cards"),
            // …and the same exchange with a CHOICE of how many cards go back:
            // Credit Voucher's "Shuffle any number of cards from your hand into
            // your library, then draw that many cards" (Filter by hand,
            // 2026-12-10; the paid, sacrificed card itself, as the wheel above:
            // 1 of 1 reviewed with this wording).
            Rx(@"shuffle any number of cards from your hand into your library, then draw that many cards"),
            // NOT a top revealed with the OPPONENT choosing the card that
            // goes onto the battlefield, ruled 2026-12-13 ("perde
            // Filter"): Animal Magnetism's "An opponent chooses a creature
            // card from among them" selects nothing for you, as the
            // definition says (you choose). Read 2026-12-12 on its hand tag
            // and taken out again with the tag.
            // The same wheel through the graveyard: Decaying Time Loop
            // discards your hand and draws that many, Path of the
            // Pyromancer that many plus one (both Filter by hand,
            // 2026-10-14). YOUR hand only — Shocker and Sycorax Commander
            // make the OPPONENT do it, and are Discard.
            // "If you do" in place of "then" is the same wheel, read
            // 2026-12-23 (Forgotten Creation).
            Rx(@"discard all the cards in your hand[^\n]{0,60}(?:then|if you do,) draw that many"),
            // The same wheel for a TARGET player, who can be you, or for EACH one
            // (Collective Defiance, Incendiary Command). "That player" was hit by the card
            // and is never you (Shocker), and "minus one" is a loss (Dark Deal).
            Rx(@"\b(?:target|each) player discards all the cards in their hand, then draws that many cards(?! minus)"),
            // …but not cards exiled to be CAST, which is no thinning of
            // the library (Ugin, Eye of the Storms' −11, 2026-09-29).
            // ONE land exiled thins the same way: Strata Scythe, named
            // Filter with Mana Severance and Trench Gorger on 2026-11-10
            // ("puliscono il mazzo ma poi la terra non è in uso"). Only a
            // land: Distant Memories and Hoarding Dragon exile ONE card
            // to have it later, and are Tutor.
            Rx(@"search your library for [^.\n]{0,40}cards?, exile them, then shuffle"
                + @"(?!\.[^\n]{0,30}you may (?:cast|play) (?:those cards|them))"
                + @"|search your library for [^.\n]{0,40}\bland card, exile it, then shuffle"),
            Rx(@"put that many cards from the top of your library into your hand"),
            // Vault 112: Sadistic Simulation's chapter III exiles that
            // many off the top and lets you play ONE of them free: a
            // look and one kept, so Filter, and also Cheat (next to
            // the Cheat patterns). Ruled 2026-10-16; the one card
            // written this way, 0 of 1 tagged by rule.
            ExileThatManyAndPlayOne,
        ];

        // N for N, in Loot above and in the Filter table (Rules.cs), the wheel
        // of a hand into as many cards included (Laquatus's Creativity).
        private const string DrawThatManyHandedBack =
            @"(?:draw cards equal to [^.\n]{1,40}\. if you do, discard that many cards"
            + @"|draws? cards equal to [^.\n]{1,60}, then discards? that many cards)";

        // …and the shape that takes several off the top and lets you play only
        // ONE of them. Ruled 2026-09-20: you looked at two and played one, which
        // is the count of a Filter and not of a card gained — the same answer
        // the repeatable put-into-hand rule gives for a one-shot. All three
        // reviewed cards say it the same way: Riverwheel Sweep, Heroes' Hangout
        // and Case of the Burning Masks, the last of which prints it behind
        // "Sacrifice this Case" and so cannot repeat either.
        // The same count LOOKED at first and one of them exiled to be cast,
        // once: Feral Encounter (Filter by hand, 2026-10-14). Anchored to the
        // line, so the attack trigger of Djeru and Hazoret, which looks again
        // every combat and is tagged, stays out. The one exiled may be written
        // "Exile one of them face down" (Discover the Impossible, Filter by
        // hand, read 2026-10-30); Ashiok, Wicked Manipulator's "Exile one of
        // them and put the other into your hand" casts nothing and stays out.
        private static readonly Regex ExileSeveralAndChooseOne = Rx(
            @"exiles? the top \w+ cards? of your library[^\n]{0,60}choose one of them"
            + @"|^look at the top \w+ cards? of your library\. (?:you may exile [^.\n]{0,40}\bcard from among them|exile one of them)"
            + @"[^\n]{0,160}you may cast the exiled card",
            RegexOptions.Multiline);

        // A scry or a surveil made ONCE, beside what the card is really for, is
        // not selection — ruled 2026-09-27, overturning the "unconditionally" of
        // 2026-09-19: "Scry o Surveil come effetto secondario non li voglio come
        // Filter, generano troppo rumore". The hand tags had followed the old
        // ruling to the letter — every one of the 39 reviewed cards whose Filter
        // came from nothing but a one-shot scry or surveil carried it — which is
        // exactly the noise the human meant.
        //
        // ONCE is asked per ability, the way the repeatable draw is: Veteran
        // Guardmouse's valiant trigger and Clandestine Meddler's attack trigger
        // scry again and again and keep the tag (both named as slips the same
        // day). SECONDARY means a creature, artifact or enchantment — the body or
        // the Saga is what the card is for — or a spell that earns another tag;
        // Opt selects and does nothing else, and keeps it (Dreams of Laguna did
        // too, until its flashback made it CardAdvantage alone on 2026-11-10).
        // A LAND keeps it too, ruled the same day after the first cut had taken
        // it off the 20 surveil lands: "Surveil e scry land, teniamole. Mi serve
        // come filtro sulle terre doppie" — the tag is how the dual lands that
        // select are told apart from the ones that do not.
        // The reminder text goes with the keyword, because "(To scry 2, look at
        // the top two cards of your library …)" is itself a look at the top.
        private const string OneScryOrSurveil =
            @"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b\.?(?: ?\((?:to (?:scry|surveil) \w+, )?look at the top[^()]*\))?"
            // …and an EXPLORE, the same selection, since 2026-09-29 (see
            // Explores), with its reminder.
            // Not one explored X TIMES, which is a look at X (Jadelight
            // Spelunker, Filter by hand, 2026-10-14).
            + @"|(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b(?! x times)(?:, then it explores again)?\.?(?: ?\((?:to have it explore, )?reveal the top card[^()]*\))?"
            // …and LEARN, the same selection, since 2026-11-24 ("Learn è
            // Filter ma con le stesse regole"): made once beside what the card is
            // for it is noise, with its reminder. See LearnBesideAnotherEffect
            // for the spell that does nothing else (Pop Quiz).
            + @"|" + OneLearn;

        // The word as the Filter table reads it (Rules.cs): at the start of a
        // sentence, a clause or an ability's cost. "Learn Their Secrets", the
        // name of a mode, is not the keyword.
        private const string OneLearn =
            @"(?<=^|[.,:] )learn\b(?! their)\.?(?: ?\(you may reveal a lesson[^()]*\))?";

        private static readonly Regex JustACantrip = Rx(@"^draw a card\.?\s*$", RegexOptions.Multiline);

        // LEARN follows the rules of every selection with no card in it, ruled
        // 2026-11-24 (overturning 2026-11-12, "Learn = Filter"): "se
        // assieme ad altro no, se è su un permanente solo se ripetuto. Pop Quiz
        // fa solo quello, direi Filter". A spell is judged by the TAGS it earns
        // beside it everywhere else (SelectsOnlyInPassing), but learn sits
        // beside an effect no tag names — Cram Session's four life, Academic
        // Dispute's "blocks this turn", Arcane Subtraction's -4/-0 — and all of
        // those lost the tag. So for learn "something else" is any text left
        // once the keyword, its reminder and a bare "Draw a card." are gone:
        // Pop Quiz's cantrip is part of what a rummage is.
        private static bool LearnBesideAnotherEffect(string text)
        {
            if (!LearnWord.IsMatch(text))
            {
                return false;
            }

            string rest = JustACantrip.Replace(LearnWord.Replace(Parenthetical.Replace(text, " "), " "), " ");

            return rest.Any(char.IsLetterOrDigit);
        }

        // A LOOT tacked onto a SPELL that does something else is the same rider,
        // ruled 2026-09-27 on Refute — "non ha Filter, solo counter" — which is
        // Deny Entry, Broadside Barrage and Transpose written the same way.
        private const string OneLoot =
            @"draw (?:a|one) card,? then discard a card\.?|discard a card, then draw a card\.?";

        // …and a loot, a rummage or a CONNIVE made once by a PERMANENT, ruled
        // 2026-10-24 — "No Filter, come lo scry singolo" — on Revel Ruiner and
        // Echo Inspector, untagged on 10-23 the day Raffine's Informant kept
        // the tag on the same words. The body (or the artifact, the Saga) is
        // what the card is for, the scry ruling of 2026-09-27. Counted before
        // it was ruled: 6 of 10 reviewed connives on entering were tagged, 16
        // of 18 loots, 6 of 6 rummages, all from before the question was put.
        // A loot that COMES AGAIN keeps the tag (Dreadwing Scavenger's "enters
        // or attacks", Prowler's connive on every Villain). Any count, since
        // the scry ruling read any number: Kiora, the Rising Tide's "draw two
        // cards, then discard two cards". A connive selects only through its
        // reminder, which is a loot the first alternative blanks wherever it
        // sits on the line; blanking the keyword too was tried and moved
        // nothing.
        // Only on a TRIGGER that fires once (OnceTrigger): a bare loot line on
        // a creature card is its Adventure or Omen spell (Tempest Hart's Scan
        // the Clouds, tagged), an activated loot repeats (Oracle of Dust), and
        // a connive in quotes is one the card hands over to come again
        // (Copycrook, Security Bypass, both tagged). Nor a trigger on TWO
        // events, which loots twice: Oracle of Tragedy's "when this creature
        // enters or dies" (tagged 2026-09-29).
        private static readonly Regex OnceTrigger = Rx(
            @"^\s*(?:when\b(?![^,\n]* or (?:dies|leaves|attacks|is put into)\b)|[ivx]+ —)");

        // Also printed with a full stop, read 2026-11-06 ("Conta +
        // rumore"): Steamcore Scholar's and Alpharael's "draw two cards. Then
        // discard two cards unless you discard an artifact card" on entering
        // is no card met or not — "draw two, then discard a card" once is
        // untagged on Racers' Scoreboard, Roiling Dragonstorm and Uthros
        // Scanship (10-26) — so it is the loot made once, and both are named
        // -Filter. The condition after it need not be matched: an optional
        // "( at random)?( unless …)?" was tried and moved no card.
        private const string OneLootOnAPermanent =
            @"\bdraws? (?:a|one|two|three|x|\d+) cards?[.,]? then discards? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\bdiscards? (?:a|one|two|x|\d+) cards?, then draws? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\byou may discard a card\. if you do, draw a card\.?";

        // Whatever sits in QUOTES belongs to something else — Transpose's Wizard
        // token carries its own "Whenever you cast …" — so it neither makes the
        // line repeatable nor gets blanked: the quoted alternative is matched
        // first and handed back untouched.
        private static readonly Regex QuotedOrOneScry = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil);

        private static readonly Regex QuotedOrOneScryOrPermanentLoot = Rx(
            "\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLootOnAPermanent);

        private static readonly Regex QuotedOrOneScryOrLoot = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLoot);

        private static string BlankOutsideQuotes(Regex quotedOrPhrase, string text) =>
            quotedOrPhrase.Replace(text, m => m.Value.StartsWith('"') ? m.Value : " ");

        // A SPELL whose own sentence is the connive: "Each of X target creatures you
        // control connive" (Change of Plans, Filter and Protection by hand, read
        // 2026-11-05). The connive is what the spell does, not a rider tacked on
        // like Lethal Scheme's "each creature that convoked this spell connives"
        // (Removal alone by hand). Written for the X-target form only: "up to one
        // target creature you control connives" is a rider again (Trickster's
        // Stratagem, a Bounce sorcery, whose second sentence it is; the broader
        // "target creatures? you control connives?" gave it Filter, unreviewed).
        // 1 card. Read under the 09-27 rider ruling, not against it: X targets
        // each connive is X loots, not a selection made once in passing.
        private static readonly Regex ConniveAimedAtTargets = Rx(
            @"\beach of x target creatures you control connive\b");

        // The SPELL face of an Adventure or an Omen is cast on its own ("l'avventura
        // conta a sé", 2026-10-30, see SpellFaceMakesABody), so a face that only
        // selects is a spell that does nothing else, Opt: Bilbo Baggins, Burglar's
        // Take a Glance, "Scry 2." (Filter by hand, 2026-11-28), read like Tempest
        // Hart's Scan the Clouds (10-24). Its creature's enters trigger is another
        // card's business. Asked of the face alone, classified as the spell it is.
        private static string? SelectingSpellFace(Card card, string text)
        {
            string? faceTypeLine = SpellFaceTypeLine(card);
            if (card.MacroType == MacroType.Spell || faceTypeLine is null)
            {
                return null;
            }

            string face = text[(text.LastIndexOf('\n') + 1)..];
            CardEffect alone = Classify(new OneAbility(card, face, faceTypeLine));

            return alone.HasFlag(CardEffect.Filter) && (alone & ~CardEffect.Filter & ~CardEffect.CardAdvantage) == CardEffect.None
                ? face
                : null;
        }

        // EVOKE makes the creature a spell, ruled 2026-11-28 ("Filter: evoke =
        // spell"): cast for its evoke cost it is sacrificed as it enters, so what
        // its enters triggers do is what the card is for, like an Adventure's
        // spell. Wistfulness's "draw two cards, then discard a card" when {U}{U}
        // was spent keeps the tag beside its Disenchant; without evoke the same
        // loot on entering is the rider ruled 2026-11-06 (Steamcore Scholar). 1 of 1
        // reviewed evoke creature selects as it enters, no unreviewed one.
        private static readonly Regex EvokeKeyword = Rx(@"^evoke\b", RegexOptions.Multiline);

        private static bool SelectsOnlyInPassing(Card card, string text, CardEffect others)
        {
            bool spell = card.MacroType == MacroType.Spell;

            if (card.MacroType == MacroType.Land || (spell && others == CardEffect.None && !LearnBesideAnotherEffect(text))
                || (spell && ConniveAimedAtTargets.IsMatch(text)))
            {
                return false;
            }

            // A SPELL's MODE is an effect of its own and not a rider on the
            // others, ruled 2026-09-27 on Kozilek's Command — "è una spell,
            // quindi conta l'effetto secco (come Ponder)": its "scries X, then
            // draws a card" is a Ponder you can choose, so a bullet line of a
            // spell is left alone.
            // An ability PAID WITH THE CARD ITSELF is what the card is for, ruled
            // 2026-11-06 ("Pagata con la carta = Filter"): a scry it sacrifices
            // itself for (Grim Bauble, Found Footage, Cryptex, Surtland
            // Frostpyre, 4 of 4 by hand) and one it exiles itself out of the
            // GRAVEYARD for (Survivor of Korlis, named), which from 2026-10-14
            // had run once and been noise (the exile out of the graveyard was
            // subtracted from AbilityRepeats here; that helper is gone).
            string? selectingFace = SelectingSpellFace(card, text);
            bool evoke = EvokeKeyword.IsMatch(text);

            bool IsWhatTheCardIsFor(string a) =>
                AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " "))
                || a == selectingFace
                || (evoke && EntersTrigger.IsMatch(a));

            string repeating = string.Join('\n', Abilities(text).Select(a =>
                IsWhatTheCardIsFor(a) ? a
                : spell ? string.Join('\n', a.Split('\n').Select(line =>
                    line.TrimStart().StartsWith('•') ? line : BlankOutsideQuotes(QuotedOrOneScryOrLoot, line)))
                : BlankOutsideQuotes(OnceTrigger.IsMatch(a) ? QuotedOrOneScryOrPermanentLoot : QuotedOrOneScry, a)));

            if (repeating == text)
            {
                return false;
            }

            // Re-asked through the same vetoes the tag already passed.
            string selecting = WithoutFalseSelection(repeating);

            return !FilterPatterns.Any(p => p.IsMatch(selecting))
                && !ExileSeveralAndChooseOne.IsMatch(selecting)
                && !PhasingLoot.IsMatch(selecting)
                && !Explores.IsMatch(Parenthetical.Replace(selecting, " "));
        }

        // A SELECTION EVERY TIME AND A CARD SOMETIMES, the other shape, asked
        // only of a card already CardAdvantage. Measured before it was ruled:
        // 12 reviewed cards, 3 with both tags (Kellan, Daring Traveler, Rumor
        // Gatherer, Sword of Once and Future, kept by NAME since 2026-10-13)
        // and 9 CardAdvantage alone; the ruling put Filter on all twelve. The
        // top card into your hand only if it is a kind, and binned or bottomed
        // if not: Kellan, Territory Culler, Traveling Botanist, Cabaretti
        // Ascendancy, Sarinth Steelseeker, Ajani, Sleeper Agent, Bison Whistle,
        // Bucolic Ranch. A "may" is the choice — Bloodline Shaman's and Garruk,
        // Savage Herald's top card goes where it must.
        private static readonly Regex TopCardKeptOnlyIfAKind = Rx(
            @"\b(?:look at|reveal) the top card of your library\.[^\n]*?\binto your hand\. "
            + @"(?:otherwise|if you don't put [^.\n,]{0,20} into your hand), (?:you may )?put "
            + @"(?:it|that card|the card) (?:into your graveyard|on the bottom of your library)");

        // And a scry or surveil every time with the card on a condition: Rumor
        // Gatherer's "draw a card instead" the second time, Weatherlight
        // Compleated's draw at seven counters or its scry, Saheeli, Filigree
        // Master's draw if you tap an artifact, Sword of Once and Future's
        // "then you may cast" from the graveyard, and Palantír of Orthanc's
        // draw the opponent may grant.
        private static readonly Regex SelectionWithACardOnACondition = Rx(
            @"\b(?:scry|surveil) (?:\d+|x)\.[^\n]*?\b(?:draw a card instead|if you do, draw|may have you draw"
            + @"|then you may cast [^.\n]* from your graveyard)"
            + @"|\bdraw a card if [^.\n]*\. if (?:it|you) (?:doesn't|don't), (?:scry|surveil) (?:\d+|x)\b");

        // NOT a look whose one card has to be of a TYPE ("You may reveal a
        // creature card from among them and put it into your hand"): tried
        // 2026-11-12 for Tapping at the Window (CardAdvantage and Filter by
        // hand) and rejected, 17 reviewed cards that repeat the same look are
        // CardAdvantage alone (Duskwatch Recruiter's kin, Vivien's Talent,
        // Search for Dagger…).

        private static bool SelectsEveryTimeGainsSometimes(string text) =>
            Abilities(Parenthetical.Replace(text, " ")).Any(a =>
                TopCardKeptOnlyIfAKind.Match(a) is { Success: true } m && m.Value.Contains(" may ", StringComparison.OrdinalIgnoreCase)
                || SelectionWithACardOnACondition.IsMatch(a));

        // A selection written as its own verb inside the ability that gains
        // (a scry, a surveil) was measured the same day as both tags, as asked
        // of Rumor Gatherer and Sword of Once and Future: it reached 18
        // reviewed cards, 2 right and 16 against the hand (Mirror of
        // Galadriel's "Scry 1, then draw a card", Serum Sovereign, Saheeli,
        // Sludge Titan — CardAdvantage alone) and went back as a question:
        // ruled "solo CA", with Rumor Gatherer, Sword of Once and Future and
        // Kellan, Daring Traveler keeping Filter as NAMED cards, no rule.

        private static bool SelectsAndGainsOnDifferentAbilities(Card card, string text)
        {
            List<string> abilities = [.. Abilities(text).Where(a => a.Trim().Length > 0)];

            if (abilities.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. abilities.Select(a => Classify(new OneAbility(card, a)))];

            return abilities.Where((a, i) => each[i].HasFlag(CardEffect.Filter) && !each[i].HasFlag(CardEffect.CardAdvantage))
                       .Any(a => AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " ")))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        // A spell's MODE is an effect of its own, so a mode that selects beside a
        // mode that gains is both tags (Borrowed Knowledge's wheel beside its
        // draw, 2026-12-20). Abilities() keeps the bullets on their "Choose one"
        // line, so the modes are read here one by one.
        private static bool SelectsAndGainsOnDifferentModes(Card card, string text)
        {
            if (card.MacroType != MacroType.Spell)
            {
                return false;
            }

            // Two modes at least, which also keeps a mode read alone from asking itself.
            List<string> modes = [.. text.Split('\n').Where(line => line.TrimStart().StartsWith('•'))];
            if (modes.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. modes.Select(mode => Classify(new OneAbility(card, mode)))];

            return each.Any(e => e.HasFlag(CardEffect.Filter) && !e.HasFlag(CardEffect.CardAdvantage))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        // BLOOD, ruled 2026-09-27 under the scry ruling: "Blood Token rientra
        // nel punto …, se ripetuti sì se singoli no". The token is a rummage —
        // discard a card, draw a card — so one is a rider and a stream of them
        // is selection. Both reviewed cards that make Blood again and again carry
        // the tag (Ivora, Moonstone Eulogist). And being a rummage it is never a
        // CARD: the reminder's "Draw a card" had been read as a repeatable draw,
        // which is what handed Moonstone Eulogist CardAdvantage.
        // "Create THAT MANY Blood tokens" too, read 2026-11-06: Jaws, Relentless
        // Predator and Olivia's Attendants make them on every hit (both Filter
        // by hand, 10-26 and 11-05).
        private static readonly Regex MakesBlood = Rx(@"\bcreate (?:a|one|two|three|x|that many|\d+) blood tokens?");

        // EXPLORE is selection, not a card, ruled 2026-09-29 ("explore =
        // Filter") on Subterranean Schooner, which the human moved from
        // CardAdvantage: a land off the top into your hand, or a counter and the
        // choice to bin the card — the look-and-keep-one of the top card. Its
        // reminder text says "Put that card into your hand", which the
        // repeated look-and-keep rule read as a card on every attack, so the
        // reminder is blanked before that rule is asked. Read outside brackets
        // (a Map token's explore is the token's), never in a PAYOFF's trigger
        // ("whenever a creature you control explores" — Wildgrowth Walker,
        // Lurking Chupacabra), and like scry and surveil subject to the one-shot
        // guard: an explore made once beside what the card does is noise. A
        // check in that guard for a REPEATED explore beside a one-shot scry was
        // written, turned nothing red and moved no card, and was removed.
        private static readonly Regex Explores = Rx(@"(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b");

        private static bool MakesBloodAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesBlood.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // A MAP token is an explore in a bottle, so the Blood reading holds for
        // it: one is a rider, a stream of them is selection — Sentinel of the
        // Nameless City and Restless Anchorage make one on every attack (both
        // Filter by hand, 2026-10-14). The Explores rule does not see them,
        // because the explore sits in the token's reminder.
        private static readonly Regex MakesMap = Rx(@"\bcreate (?:a|one) map token");

        private static bool MakesMapsAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesMap.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // ONE chosen from a MILL or an opponent's REVEAL put onto the battlefield
        // is selection ("Filter per le singole"): Vastlands Scavenger and Guild
        // Feud, unreviewed; Mole Module's, on every hit, is CardAdvantage since the
        // later answer the same day (OneChosenOffTheTop). The look is Filter by the older rules already
        // (Owlbear Cub, Web of Life and Destiny, Armored Skyhunter); a random
        // card is no choice (Getaway Barrel's "a random creature card").
        // The top X EXILED and one of them put in, read 2026-11-06
        // (one card taken out of several, even once): Anzrag's Rampage's "you
        // may put a creature card exiled this way onto the battlefield" (Filter
        // by hand, 2026-10-27).
        // An OPPONENT's reveal is theirs to choose (2026-11-06), but a
        // "(?<!opponent )" here was tried and moved no card: Guild Feud, the
        // only one printed, is CardAdvantage on its own half ("you do the
        // same", OneChosenOffTheTop), which keeps Filter off it anyway.
        private static readonly Regex OneChosenFromAMillOrReveal = Rx(
            @"\b(?:mill|reveals?) (?:the top )?\w+ cards[^.\n]{0,40}[.,] (?:then |you may |may )*put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker)[\w ]{0,20} card from among (?:them|those cards|the milled cards)"
            + @"[^.\n]{0,40}onto the battlefield"
            + @"|\bexile the top (?:x|\w+) cards of your library[^.\n]{0,120}\. you may put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker) card exiled this way onto the battlefield");

        // HIDEAWAY is Filter on every reviewed card that has it, 5 of 5, and
        // that includes Wiretapping, which also draws a card every turn: the
        // card it hides is the one it means to play, so the look is not a
        // rider beside the draw. It is kept through the CardAdvantage
        // exclusivity (2026-10-14).
        private static readonly Regex Hideaway = Rx(@"^hideaway \d", RegexOptions.Multiline);

        // A CLASH is a scry 1 of your own top card; on an ability that repeats it
        // is this tag, once it is the rider (2026-12-20: Sentry Oak, Springjack
        // Knight, Marvo).
        private static readonly Regex ClashesWith = Rx(@"\bclash with\b");

        // A LOOT SPLIT ACROSS TWO TRIGGERS is still a loot, ruled 2026-09-22:
        // Teferi's Imp discards when it phases out and draws when it phases
        // back in, which is one card for one card on a timer. Filter, and not
        // CardAdvantage. One reviewed card is written this way.
        private static readonly Regex PhasingLoot = Rx(
            @"phases (?:out|in), discards? a card[\s\S]{0,120}phases (?:in|out), draws? a card");

        // A dig until a card TYPE turns up, made ONCE, the one card into your
        // hand and the rest to the bottom: a card for a card, so Filter by the
        // count (Yuna's Whistle, a spell, and Artificer Class's level 2, tagged
        // 2026-09-10 and 2026-10-23 — 2 of 2 reviewed). The same dig AGAIN is a
        // card each time (Vivien, Nature's Avenger's −3 is CardAdvantage; see
        // LoyaltyRevealsUntilIntoHand), so the caller asks the ability whether
        // it repeats. That gate is also what keeps out the LAND dug for (House
        // Cartographer, ManaFixing) and the TRIBE's (Nissa, Resurgent Animist):
        // both repeat, and vetoes for a land and a chosen type were tried and
        // moved no card.
        // Ruled 2026-11-06: ONE card taken out of several, a look at
        // N or a dig until a type, is this tag even once, and the dig that MAY
        // put its card onto the battlefield is the same choice (Hei Bai, Forest
        // Guardian's Shrine, Filter by hand and kept by name until then). Only
        // with the "may": Aspiring Champion's creature that must go in is a
        // card for the card it sacrificed (Burn alone by hand) — SUPERSEDED
        // on 2026-11-24 ("Filter a entrambe"): that one is Filter too, through the sacrifice.
        // Read 2026-11-24 ("la definizione 1 è corretta": reveal or exile from
        // the top until a hit, the rest to the bottom, at zero net balance is
        // Filter): the kind may be CHOSEN first, Abundant Harvest's "Choose land
        // or nonland. Reveal cards … until you reveal a card of the chosen kind",
        // Filter by hand (1 of 1, a spell, once).
        // Read 2026-12-08: the rest may be "ALL
        // OTHER CARDS REVEALED THIS WAY" put on the bottom, Abundance's draw
        // replaced by the dig (Filter by hand, 1 of 1; Pavel Chekov, First
        // Posting, unreviewed, says the same).
        private static readonly Regex RevealsUntilATypeIntoHand = Rx(
            @"reveal cards from the top of your library until you reveal "
            + @"(?:an? [\w ]{0,30}card|a card of the chosen kind)\. (?:put (?:that|the revealed) card into your hand and "
            + @"(?:the rest|put all other cards revealed this way) on the bottom of your library"
            + @"|you may put that card onto the battlefield)");

        // …and the same dig said with EXILE, its one card onto the battlefield or
        // into your hand: Illuna, Apex of Wishes's "exile cards from the top of
        // your library until you exile a nonland permanent card. Put that card
        // onto the battlefield or into your hand" (Filter by hand, 2026-11-28, the
        // dig of 2026-11-06). Its trigger, "whenever this creature mutates",
        // comes again only when another creature card is cast onto it, one card
        // in for each card out, the zero balance of 2026-11-24: MutateTrigger
        // is subtracted before the repeat gate. The mutate dig that puts ALL of X
        // cards in chooses nothing (Auspicious Starrix, untagged); a dig that
        // casts its card is Cheat's (Nico Minoru, Kang Prime, CardAdvantage).
        private static readonly Regex ExilesUntilATypeAndTakesIt = Rx(
            @"exile cards from the top of your library until you exile an? [\w ]{0,30}card\. "
            + @"put that card (?:onto the battlefield or )?into your hand");

        private static readonly Regex MutateTrigger = Rx(@"^whenever this creature mutates\b");

        // A draw counted by what the card made you DISCARD as it entered is the
        // rummage of Fable (RummagesThatMany): Indominus Rex, Alpha discards any
        // number of creature cards and draws one per keyword counter they gave
        // it (Filter by hand, read 2026-10-27, 1 of 1).
        // …and the wheel of your own hand written with an X: Balin, Loremaster's
        // "you may discard your hand. Draw X cards, where X is the number of
        // cards discarded this way" is Change of Fortune's (2026-11-06), on a
        // trigger that comes back (Filter by hand, read 2026-11-29; 2 of 2 with
        // Change of Fortune). A count tied to anything else stays a card:
        // Narset, Smellerbee, Jackdaw (9 of 9 reviewed tagged).
        private static readonly Regex DrawsForWhatItDiscarded = Rx(
            @"discard any number of [^.\n]{0,40}cards\b[\s\S]{0,400}\bdraw a card for each counter on it"
            + @"|\bdiscard your hand\. draw x cards, where x is the number of cards discarded this way"
            // The hand turned into counters as the card enters and back into
            // as many cards as it leaves (Thought Gorger).
            + @"|\bput a \+1/\+1 counter on it for each card in your hand\. if you do, discard your hand\."
            + @"[\s\S]{0,200}\bdraw a card for each \+1/\+1 counter on it");

        // Shapes that look like selection and are not. The first three were ruled
        // 2026-09-20 off the nine cards where the classifier said Filter and the
        // hand did not; the others follow, each dated where it is declared, and
        // WithoutFalseSelection blanks them all.
        //
        //   CLOAK AND MANIFEST DREAD turn what you picked FACE DOWN into a 2/2.
        //   Nothing is selected as a card — what the ability gave you is a body,
        //   which is why Curator Beastie and Hide in Plain Sight are Tokens
        //   alone. Named by the keyword rather than by "onto the battlefield",
        //   because a card put onto the battlefield AS ITSELF is still a choice
        //   made: Aang, Gilgamesh, Jet, United Battlefront and Web of Life and
        //   Destiny all do that and all five are tagged Filter.
        //   Both this veto and the land one refuse to fire when the SAME LINE
        //   also puts a card into your hand, because then the card really did
        //   select: Planar Genesis looks at four, takes a land if there is one
        //   and a CARD if there is not, and it is tagged Ramp and Filter both.
        private static readonly Regex LooksAtTopAndMakesBodies = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"(?:\bcloaks?\b|onto the battlefield face down)"
            + @"|manifest dread\.? \(look at the top");

        //   A LAND out of the top few is Ramp, ruled 2026-09-20 on Famished
        //   Worldsire and Ignis Scientia — the same rail that makes a land
        //   search Ramp or ManaFixing rather than Tutor. What you looked at
        //   bought mana, not a choice.
        private static readonly Regex LooksAtTopForALand = Rx(
            @"look at the top [\w ,']{0,40} of your library(?![^\n]{0,200}into your hand)[^\n]{0,80}"
            + @"put (?:a|any number of|up to \w+|\w+) (?:basic |snow )*land cards? from among them");

        //   A card looked at and CAST FOR FREE was vetoed here from 2026-09-27,
        //   on Perception Bobblehead (Ramp and Cheat by hand). Withdrawn
        //   2026-10-16: the 10-13 ruling on Kiora, Sovereign of the Deep made
        //   the same words Cheat AND Filter ("Kiora Cheat+Filter"; the tribal
        //   ruling later took only the Cheat), and Bobblehead was handed back.
        //   The exile-and-cast form stays CardAdvantage (Djeru and Hazoret,
        //   Keldon Flamesage).

        //   A connive on the enters trigger that also sends a SPELL back is the
        //   rider Refute's loot is (2026-09-27): Obscura Interceptor is Counter
        //   alone by hand (2026-10-16). The whole line goes, reminder and all.
        private static readonly Regex ConniveBesideACounter = Rx(
            @"^[^\n]*\bconnives\b[^\n]*\breturn up to one target spell\b[^\n]*", RegexOptions.Multiline);

        // A SORCERER ROLE's scry was the Role's, not the card's, from 2026-10-13
        // (Unassuming Sage, Spellbook Vendor and Living Lectern untagged) until
        // 2026-11-06, ruled the other way: "Role = Filter come Equipment". The
        // Role's "whenever this creature attacks, scry 1" comes again on every
        // attack like Candlestick's surveil (10 of 11 such Equipment tagged), and
        // Buff already reads the Role's +1/+1 (10-14). The veto that blanked it
        // (SorcererRoleScry) is gone; the four are named +Filter.

        // An OPPONENT's loot, read 2026-10-24: Balor makes "target opponent
        // draw three cards, then discard three cards at random" (untagged by
        // hand, 2026-10-23) — Memory Worm's reading of 2026-10-14 with the
        // victim named. "Target PLAYER" can still be you (Forget).
        private static readonly Regex TheirLoot = Rx(
            @"\b(?:target|each) opponent draws [^.\n]{0,20}cards?, then discards [^.\n]*");

        // A scry only a TRIBE's spell pays out, the tribal ruling of 2026-10-16:
        // Lapis Orb of Dragonkind's "when you spend this mana to cast a Dragon
        // creature spell, scry 2" (untagged by hand, 2026-10-22). Case-sensitive
        // on the type, as TribalCard is.
        private static readonly Regex ScryForATribe = new(
            @"\b[Ww]hen you spend this mana to cast an? " + ACreatureType
            + @" (?:creature )?spell, (?:scry|surveil) \d+\.?(?: ?\([^()]*\))?",
            RegexOptions.CultureInvariant);

        // Every shape above blanked, for the tag to be asked again.
        private static string WithoutFalseSelection(string text) =>
            ScryForATribe.Replace(TheirLoot.Replace(
            ConniveBesideACounter.Replace(LandFromAmongThemToHand.Replace(TheirDiscardYourDraw.Replace(
                LooksAtTopForALand.Replace(LooksAtTopAndMakesBodies.Replace(text, " "), " "), " "), " "), " "), " "), " ");
    }
}
