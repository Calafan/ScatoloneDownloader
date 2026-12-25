using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Reanimate"/>. The rulings are in
    /// docs/ontology/Reanimate.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // The [\w ] runs still cannot cross a FULL STOP, which is what keeps
        // a card that exiles from a graveyard in one sentence and bounces a
        // creature in the next from reading as recursion. But they could not
        // cross a COMMA or a SLASH either, and that is where modern cards
        // put their card-type lists: "one or two target creature AND/OR
        // planeswalker cards", "non-Assassin historic card", "up to one
        // target creature card, up to one target Mount card, …". Widened
        // 2026-09-19 to allow punctuation inside the run but not a stop —
        // worth 4 more Regrowth and 2 more Reanimate, at no cost.
        // The two Cheat lines on a card off the TOP of a library that stood
        // here, the 2026-11-03 "Mai Cheat" veto on one cast once and the Caves
        // and Gríma rule adding one cast again and again, went the same day
        // with the redefinition ("1. CA"): nothing off the top is Cheat, so
        // neither question is asked any more.
        // Added after that guard. See ExiledCardOntoTheBattlefield for why it cannot live in the table.
        private static bool IsReanimate(Card card, string text) =>
            (ReanimatePatterns.Any(p => p.IsMatch(text)) && ReanimatesSomethingElse(card, text))
            || (ExiledCardOntoTheBattlefield.IsMatch(text) && ExiledFromTheDead.IsMatch(text));

        private static bool ReanimatesSomethingElse(Card card, string text)
        {
            string ownRecursion = WithoutHeldUpUndo(WithoutItsOwnRecursion(card, text));
            string forYou = WithoutTribalRecursion(ReanimatedForSomebodyElse.Replace(ownRecursion, " "));
            return ReanimatePatterns.Any(p => p.IsMatch(forYou));
        }

        // The NONLAND PERMANENT card of the definition of 2026-11-06 (Reanimate.md,
        // "un ALTRO permanente non-terra"), by any of the type names a card writes
        // it with: the hand had 30 of 35 artifact, enchantment and Vehicle
        // returns tagged, and the 5 left were rulings or readings that day
        // (Danitha's "Aura or Equipment card", Grasping Tentacles' "artifact
        // card", Push the Limit's Mounts). A land is LandOutOfTheGraveyard's.
        private const string APermanentCardType =
            @"(?:creature|permanent|artifact|enchantment|planeswalker|battle|aura|equipment|vehicle|saga)";

        // Hoisted out of the rule table: the guard below re-runs
        // them against the card with the un-aimable recursion blanked out.
        private static readonly Regex[] ReanimatePatterns =
        [
            // 90, not 70, as Regrowth's: Carmen, Cruel Skymarcher's "return up to
            // one target permanent card WITH MANA VALUE LESS THAN OR EQUAL TO
            // CARMEN'S POWER from your graveyard" runs to 86, and the human
            // tagged it Reanimate on 2026-09-29.
            // 130 and "OF your graveyard" read 2026-10-13, with every card
            // tagged by hand: Relive the Past lists three targets before its
            // "from" (Fiendish Panda describes one at length), Shallow Grave and
            // Corpse Dance take "the top creature card OF your graveyard", and
            // Bringer of the Last Gift's cards "that weren't put there this way"
            // stand between the graveyard and the battlefield.
            Rx(@"return[\w ,'\-/]{0,130}(?:from|of)[\w ,'\-/]{0,30}graveyards?(?: that [\w ']{0,40})? to the battlefield"),
            // The targets chosen first and "put them" two sentences on, read
            // 2026-11-12 on Command the Dreadhorde ("Choose any number of target
            // creature and/or planeswalker cards in graveyards. … Put them onto
            // the battlefield under your control", Reanimate by hand, 1 of 1).
            Rx(@"target [\w ,'\-/]{0,60}cards? in (?:a |your |their )?graveyards?\.[^\n]{0,160}\bput them onto the battlefield under your control"),
            // The same effect written PUT instead of RETURN, with the graveyard
            // named any of the ways the game names it — "from a graveyard", "in
            // that player's graveyard", "from an opponent's graveyard". All six
            // reviewed cards written this way are tagged.
            // Read 2026-10-13: the card DESCRIBED before its zone (Coalstoke
            // Gearhulk's "with mana value 4 or less", Staff of Eden's "not
            // named …"), "creature or Vehicle card" (Fire Nation Salvagers), a
            // PERMANENT card (Nezumi Freewheeler, Staff of Eden) and "the top
            // creature card OF defending player's graveyard" (Bone Dancer) —
            // 6 of 6 reviewed, all tagged. Whole words, or the IN of
            // "defending" would stand in for the OF.
            // Every nonland permanent card since 2026-11-06 (APermanentCardType):
            // Danitha, Benalia's Hope's "Aura or Equipment card from your hand or
            // graveyard", Vault 101: Birthday Party and Liberated Livestock the
            // same, RULED that day ("+Reanimate a tutte e 3"); Grasping Tentacles'
            // "artifact card from that player's graveyard" read under it.
            Rx(@"put[\w ,'\-/]{0,60}\b" + APermanentCardType + @"\b[\w ,'\-/]{0,40}?\bcards?\b[\w ,'\-/]{0,50}?\b(?:from|in|of)\b"
                + @"[\w ,'\-/]{0,40}graveyards?[\w ,'\-/]{0,40}onto the battlefield"),
            // The card picked AT RANDOM there, whoever's graveyard it is (Tariel, Reckoner of Souls).
            Rx(@"\bcreature card at random from (?:target|an) opponent's graveyard\. put that card onto the battlefield"),
            // A token COPY of a creature card in a graveyard. Not the card
            // itself, but what lands on the table is the same. Ruled
            // 2026-09-19; 4 reviewed cards, 3 already tagged.
            // Widened 2026-10-13 the same way, and for a PERMANENT card copied
            // (Sin, Spira's Punishment, Lazotep Quarry) and the creature card
            // "exiled this way" out of a graveyard (Espers to Magicite).
            //
            // …of THE CARD, not of something else: Uchuulon's "exile up to one
            // target creature card from an opponent's graveyard. If you do,
            // create a token that's a copy of THIS CREATURE" and Selesnya
            // Eulogist's populate reminder, "a copy of a creature token YOU
            // CONTROL", bring nobody back (Tokens alone by hand, 11-03 and
            // 09-12; read 2026-11-06, under the premise above: what lands on the
            // table is the same thing). Counted broad, a creature card in a
            // graveyard and a token that is a copy of "this ..." or of a token
            // you control: 2 reviewed cards, both untagged, no unreviewed.
            //
            // A copy of ANY nonland permanent card since 2026-11-06: Anikthea,
            // Hand of Erebos's "non-Aura enchantment card", RULED that day
            // ("Reanimate al posto di Regrowth", against Tamiyo, Compleated Sage's
            // "nonland permanent card", tagged), and read under it Nahiri, the
            // Unforgiving's "creature or Equipment card with mana value less than
            // Nahiri's loyalty" (60, not 40, for that) and Leonardo da Vinci's
            // discarded "artifact card, exile it from your graveyard".
            Rx(@"\b" + APermanentCardType + @" cards?\b[\w ,'\-/]{0,60}?(?:from|in)[\w ,'\-/]{0,40}graveyard"
                + @"[\s\S]{0,140}(?:token that's a copy(?! of (?:this \w+|a creature token you control))|token cop|tokens that are copies)"
                + @"|graveyards?\b[\s\S]{0,80}creature cards? exiled this way[\s\S]{0,60}token that's a copy"),
            // The other wordings of 10-06..10-11 and the older
            // ones they brought up, each tagged by hand on every reviewed card
            // that says it (2026-10-13): the Aura that brings back the card it
            // enchants (Animate Dead, Dance of the Dead); the verb first,
            // "return to the battlefield target … card in your graveyard"
            // (Squirming Emergence, Moira) and "put onto the battlefield … all
            // creature cards in all graveyards" (Myojin of Grim Betrayal); a
            // card returned to hand that may go to the battlefield instead
            // (Zuko's Conviction, Back for Seconds, Cosmic Rebirth); the mass
            // swap (Living Death); cards chosen in a graveyard and then put
            // (Afterlife from the Loam, Rejoin the Fight, Coin of Fate); a
            // library-and/or-graveyard search (Invasion of Ikoria); and every
            // creature of yours that dies (Valkyrie's Call).
            Rx(@"(?:return|put) enchanted creature card (?:on)?to the battlefield"),
            //
            // Read 2026-11-06, each tagged by hand on the one reviewed card that
            // says it: ALL the cards of a kind, verb first (Gerrard, Weatherlight
            // Hero's "return to the battlefield all artifact and creature cards in
            // your graveyard that were put there from the battlefield this turn",
            // counted broad as "return to the battlefield all ... cards in your
            // graveyard": 1 reviewed tagged, 1 unreviewed, Faith's Reward, the same
            // mass return, which loses the tag on 2026-11-12 because it is held up
            // — WithoutHeldUpUndo); several cards chosen first and returned "each of them"
            // or "two of them at random" (Sinister Waltz, The War in Heaven: 2
            // reviewed, both tagged, none unreviewed; Bortuk Bonerattle, whose
            // return goes to the hand otherwise, is Regrowth and not matched);
            // and a PERMANENT card put from among the cards the card exiled from
            // your graveyard (Winter, Cynical Opportunist's delirium, 1 of 1 tagged:
            // Yggdrasil's put of a card exiled with it, ruled 2026-09-19).
            Rx(@"return to the battlefield (?:up to \w+ )?(?:another )?target[\w ,'\-/]{0,60}cards? (?:in|from)[\w ' ]{0,25}graveyard"
                + @"|return to the battlefield all [\w ,'\-/]{0,60}cards? in your graveyard"
                + @"|choose [^.\n]{0,80}creature cards?[^.\n]{0,60}graveyard\. return (?:each of them|\w+ of them(?: at random)?) to the battlefield"
                + @"|exile [^.\n]{0,60}cards? from your graveyard[^.\n]*\. if you do, put (?:a|an|one) [^.\n]{0,30}(?:card|permanent)[^.\n]{0,20}from among them onto the battlefield"
                // Not cards that come back as Food artifacts, ruled 2026-12-23:
                // no creature returns (Supper for Spiders).
                + @"|put onto the battlefield[\w ,'\-/]{0,40}creature cards? (?:in|from)[\w ,'\-/]{0,20}graveyards?(?![^\n]*\bthey are food artifacts\b)"),
            Rx(@"(?:target|up to \w+ target) [\w ,'\-/]{0,40}cards? (?:from|in) your graveyard\b[^\n]{0,160}?"
                + @"\bput (?:it|that card|one of those cards)\b[^.\n]{0,60}onto the battlefield"),
            Rx(@"exiles? all creature cards from their graveyards?[^.\n]{0,100}puts? all cards they exiled this way onto the battlefield"),
            // Any permanent card chosen there, read 2026-11-08 with the ruling
            // that the graveyard's owner does not matter ("Solo Reanimate,
            // anche i 4"): Breach the Multiverse's "creature or planeswalker
            // card in that player's graveyard" and Captain N'ghathrod's
            // "artifact or creature card in an opponent's graveyard THAT WAS PUT
            // THERE from their library this turn", both named. Counted broad: 3
            // reviewed, Afterlife from the Loam already tagged; 4 unreviewed.
            // NOT a card MILLED and then put onto the battlefield, at once or
            // later in the turn: ruled 2026-12-13 ("Not a card MILLED and put onto
            // the battlefield, at once or later in the turn: it comes off the
            // library and never died, whoever was milled and however the sentence
            // is written", Reanimate.md, From the dead). Captain N'ghathrod's "card
            // in an opponent's graveyard THAT WAS PUT THERE FROM THEIR LIBRARY this
            // turn" is that card, so the graveyard may not be followed by it
            // ("from your/their library" only). Counted: 3 reviewed cards say it,
            // Captain N'ghathrod the only one this pattern read (Reanimate by hand,
            // to be untagged by the ruling). Both guards together move exactly
            // these three cards and no unreviewed one. Breach the Multiverse keeps
            // the tag: nothing says the card was milled.
            // RETURNED instead of put, read 2026-11-29 on Drana, the Last
            // Bloodchief ("defending player chooses a nonlegendary creature card
            // in your graveyard. You return that card to the battlefield",
            // Reanimate by hand, 11-27). Counted broad, 1 reviewed tagged and 3
            // untagged: Bortuk Bonerattle's return "if its mana value is …
            // Otherwise, put it into your hand" is Regrowth (the "if" stops it),
            // and Brought Back and Othelm, Sigardian Outcast bring back what died
            // this turn, Protection alone (11-12, WithoutHeldUpUndo).
            Rx(@"\b" + APermanentCardType + @"\b[\w ,']{0,30}?cards? in [\w ']{0,30}graveyard(?! that was put there from (?:their|your|that player's) library)(?: that [\w ']{0,60})?\. "
                + @"(?:put (?:those cards|that card|them|it) onto the battlefield|(?:you )?return (?:those cards|that card|them|it) to the battlefield(?! if\b))"
                // …"the chosen cards" read 2026-12-12 on Victimize ("Choose two
                // target creature cards in your graveyard. Sacrifice a creature.
                // If you do, return the chosen cards to the battlefield tapped",
                // Reanimate by hand 12-06, 1 of 1; counted broad, "return
                // the chosen cards to the battlefield": the same one card).
                + @"|creature cards? (?:in|from) your graveyard[^\n]{0,160}\breturn (?:each card chosen this way|the other|the chosen cards) to the battlefield"),
            // A creature card PUT INTO a graveyard and then put onto the
            // battlefield, the same ruling: Lorcan, Warlock Collector takes each
            // that reaches an opponent's graveyard "from anywhere", named.
            // NOT a card MILLED and put onto the battlefield ("it comes off the
            // library and never died, whoever was milled and however the sentence
            // is written", ruled 2026-12-13, Reanimate.md, From the dead, as
            // Gyruda's "from among the milled cards"). Read as the graveyard
            // followed by "this way", which is the mill that put the cards there
            // (Helm of Obedience's "put into that graveyard this way"), or by
            // "from your/their library" (Colossal Grave-Reaver). Lorcan, whose
            // card reaches the graveyard "from anywhere", keeps the tag: dying is
            // among the ways (Reanimate.md, same section, 2026-11-08).
            Rx(@"creature cards? (?:is|are|were) put into [\w ']{0,30}graveyard(?! this way\b| from (?:your|their|that player's) library\b)"
                + @"[^\n]{0,120}?\bput (?:it|one of them|that card) onto the battlefield"),
            Rx(@"search your library and/or graveyard for[^.\n]{0,60}creature card[^.\n]{0,80}put it onto the battlefield"),
            Rx(@"whenever (?:a|another) [^.\n]{0,40}creature you control dies, return that card to the battlefield"),
            // …and the one creature an Aura is on, "when enchanted creature dies,
            // return that card to the battlefield under your control" (Necrogen
            // Communion, False Demise), or any creature of yours, the enchantment
            // sacrificed for it (Angelic Renewal). Read 2026-10-16. Under YOUR
            // control: Abduction hands the stolen creature back to its owner.
            // "return IT" read 2026-12-12 ("Reanimate a tutta la famiglia"):
            // Changing Loyalty (flash, replicate: "When enchanted creature dies,
            // return it to the battlefield under your control", Reanimate and
            // Protection by hand) was the one Aura of the family the pattern did
            // not read; Shade's Form ("return that card") was already proposed.
            // The family counted broad, "when enchanted creature dies, return
            // that card or it to the battlefield": 7 reviewed tagged Reanimate
            // (False Demise, Minion's Return, Necrogen Communion, Unhallowed
            // Pact, Unholy Indenture, Shade's Form, Changing Loyalty) and 2
            // untagged that stay out through "under your control" (Abduction,
            // Fungal Fortitude: back to its owner).
            Rx(@"when(?:ever)? enchanted creature dies, return (?:that card|it) to the battlefield under your control"
                + @"|whenever a creature is put into your graveyard from the battlefield[^\n]{0,80}return that card to the battlefield"),
            // A FREE cast out of your graveyard of a card that may be a creature
            // or another permanent — Counterpoint's "creature, instant, sorcery,
            // or planeswalker spell", Shiko's "nonland card" and its copy — puts
            // a permanent on the battlefield for nothing, read 2026-10-16. The
            // instant-and-sorcery casts stay Regrowth alone (Daring Waverider,
            // Wishing Well, Seifer Almasy, Sword of Once and Future: 0 of 6).
            //
            // The definition of 2026-11-06 counts a real ALTERNATIVE cost as a
            // cost skipped, as Cheat does (Leyline of Mutation): Anrakyr the
            // Traveller's "cast an artifact spell from your hand or graveyard by
            // paying life equal to its mana value rather than paying its mana
            // cost", Reanimate and Cheat by hand. Counted narrow, a graveyard cast
            // "rather than paying" its mana cost: 3 reviewed, Anrakyr tagged, and
            // Squee, Dubious Monarch and Raffine's Guidance cast THEMSELVES
            // (SelfRecursionWording). Noctis pays "in addition to" and stays
            // Regrowth. Never "cast THIS creature": Scourge of Nel Toth's "by
            // paying {B}{B} and sacrificing two creatures rather than paying its
            // mana cost" is the card casting itself (unreviewed, moved by the
            // alternative cost).
            // NOT a spell cast free from among the cards an opponent exiled
            // from three zones at once, read 2026-11-10:
            // Crabomination's "the top card of their library, a card at random
            // from their graveyard, and a card at random from their hand. You may
            // cast a spell from among cards exiled this way without paying its
            // mana cost" is Discard alone by hand, which overturns the reading of
            // 11-06 (Reanimate, 1 of 1) and removes its alternative: no other
            // card says it.
            Rx(@"cast (?!this\b)(?:a |an |target )?[\w ,'\-/]{0,40}\b(?:creature|permanent|nonland|artifact|enchantment|planeswalker)\b[\w ,'\-/]{0,60}"
                + @"from your (?:hand or )?graveyard[^.\n]{0,80}(?:without paying|rather than paying (?:its|their) mana costs?)"
                + @"|\b(?:creature|permanent|nonland) card[\w ,'\-/]{0,40}from your graveyard\. copy it, then you may cast the copy without paying"),
            // The zone AFTER the battlefield, with the hand as the other choice:
            // Nissa of Shadowed Boughs' "put a creature card with mana value less
            // than or equal to the number of lands you control onto the battlefield
            // from your hand or graveyard", Reanimate by hand (11-14). Ruled
            // 2026-11-24 ("dal cimitero in campo, il tetto MV non conta"): a return
            // from the graveyard counts under any cap (62 of 62 capped returns, the
            // definition above), and the hand beside it takes nothing away.
            // Counted broad, "onto the battlefield from your hand or graveyard": 1
            // reviewed, tagged, no unreviewed.
            Rx(@"\bput (?:a |an |up to \w+ )?(?:creature|permanent) cards?[\w ,'\-/]{0,80}onto the battlefield from your hand or (?:your )?graveyard"),
        ];

        // MEASURED AND REJECTED 2026-09-19, OVERTURNED 2026-10-13: the veto is
        // SelfRecursionWording below. Kept for the numbers.
        // A card that claws ITSELF back out of the graveyard — unearth, "{B}:
        // Return this card from your graveyard to the battlefield", the
        // discard-me-and-I-come-back cycle — looks like the self-pump that Buff
        // refuses and the self-shield that Protection refuses, and 16 of the 21
        // reviewed cards written that way carry no recursion tag. Vetoing them
        // anyway makes things WORSE: it buys 9 false positives for 5 true ones
        // but costs 7 points of recall across the two tags, and the exact
        // tag-set match falls. Hammer of Bogardan is tagged Regrowth and the
        // veto would have taken it. The split was a ruling nobody had made then;
        // the human made it on 2026-10-13 (SelfRecursionWording).

        // A card THIS CARD exiled, put onto the battlefield under your control.
        // Ruled 2026-09-19: the graveyard is not the only place a creature
        // comes back from, and Purgatory, The Darkness Crystal and Ghost Vacuum
        // all take one that died or was already dead.
        //
        // Kept OUT of ReanimatePatterns and asked separately, because the two
        // halves live on different lines and the strip-and-re-ask guard blanks
        // the wrong one: what matches is the RETURN, and what qualifies it is
        // the EXILE a line earlier (ExiledFromTheDead).
        private static readonly Regex ExiledCardOntoTheBattlefield = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield"
            + @"|put the exiled cards onto the battlefield");

        // …and the exile has to be OF THE DEAD, which is the definition of
        // 2026-11-06 ("dal cimitero, o dall'esilio in cui la carta l'ha messo
        // uscendo da lì"): a card exiled from a graveyard, or a creature exiled
        // as it dies or instead of dying (The Darkness Crystal, Gisa). That one
        // test takes the place of four guards, each a card that exiled nothing
        // dead: blinking your own creature (Cold Storage, Safe Haven, ruled
        // 09-19), a permanent handed back to its owner (Mysterious Limousine,
        // Vault 13, Mechtitan Core, 10-13 and 11-06), the top of a library
        // (Journey to the Lost City, ruled 11-06), and the graveyard half that
        // kept Savior of Ollenbock (read 11-05) — which now simply passes.
        // Counted on every card the route reaches: 19 reviewed, the 12 tagged
        // all pass but Sothera (ruled below) and the 7 untagged all fail; of the
        // 14 unreviewed, Synod Sanctum and Northampton Farm (your own permanent)
        // and Profane Procession and Sisters of Stone Death (a creature off the
        // battlefield) lose the proposal, as the definition says.
        private static readonly Regex ExiledFromTheDead = Rx(
            @"\bexiles? [^.\n]{0,100}\bfrom\b[^.\n]{0,40}\bgraveyards?\b"
            + @"|\bexiles? (?:target player's|their|your|each opponent's|each player's|its controller's|that player's|all) graveyards?"
            // (A third graveyard form, "exile … cards IN a graveyard", was tried
            // and matched none of the 31 cards the route reaches: removed.)
            + @"|(?:\bdies|is put into (?:a|your|an opponent's|its owner's) graveyard(?: from the battlefield)?"
            + @"|you sacrifice (?:another|a) (?:nontoken )?creature)[^.\n]{0,40}\bexile (?:it|that card|that creature|them)\b"
            + @"|\bwould die, (?:instead )?exile it");

        // A creature put back for SOMEBODY ELSE reanimates nothing for you:
        // Immortal Obligation returns one "from an opponent's graveyard to the
        // battlefield under their control", Reincarnation "from its owner's
        // graveyard … under the control of that creature's owner", both
        // untagged (read 2026-10-13). Blanked with the self-recursion.
        // The other players' own creatures too, read 2026-12-12 on Enslaved
        // Horror ("When this creature enters, each other player may return a
        // creature card from their graveyard to the battlefield", untagged by
        // hand 12-06): the creature goes to THEM. "Each other player"
        // only: "each player" puts one back for you as well (Exhume, All
        // Hallow's Eve, tagged), counted broad 1 untagged of 1 reviewed.
        // Aether Rift's random discard, returned "unless any player pays 5
        // life", is Burn alone by hand: any player can buy the creature off.
        private static readonly Regex ReanimatedForSomebodyElse = Rx(
            @"[^.\n]*(?:an opponent's|its owner's|that player's) graveyard to the battlefield under "
            + @"(?:their|its owner's|the control of)[^.\n]*"
            + @"|[^.\n]*\beach other player (?:may )?returns?[^.\n]{0,60}graveyard to the battlefield[^.\n]*"
            + @"|[^.\n]*\breturn it from your graveyard to the battlefield unless any player pays[^.\n]*");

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
    }
}
