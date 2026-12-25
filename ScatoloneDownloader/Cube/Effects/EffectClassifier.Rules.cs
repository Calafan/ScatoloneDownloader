using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The rule table — one entry per effect, a card gets the effect if ANY of its
    /// patterns hit — and the guards that are asked outside it. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // One entry per effect; a card gets the effect if ANY of its patterns hit.
        private static readonly (CardEffect Effect, Regex[] Patterns)[] Rules;

        // All three are the SAME ARRAY the table holds, looked up once —
        // hoisted out of it for the same reason as
        // ReanimatePatterns: the vetoes that strip a tag re-ask its own patterns
        // against the text with the offending shape blanked out, so a card that
        // selects on one line and makes bodies on another keeps what it earned.
        private static readonly Regex[] FilterPatterns;

        // Sadistic Simulation's chapter III, in the Filter table (and in Cheat's
        // until 2026-11-03).
        private static readonly Regex ExileThatManyAndPlayOne = Rx(
            @"exile that many cards from the top\. you may play one of those cards without paying its mana cost");

        // A STATIC CONSTRUCTOR rather than field initialisers, and that is
        // forced by the split: initialisers run in textual order within a file but
        // in UNSPECIFIED order across the files of a partial class, so this table —
        // which reads two dozen pattern arrays that now live in the other files —
        // could be built from nulls. Every field initialiser is guaranteed to have
        // run before a static constructor body, so this is the one place the order
        // is safe.
        static EffectClassifier()
        {
            Rules =
            [
                (CardEffect.RemovePermanent, RemovePermanentPatterns),

                (CardEffect.Redirect, RedirectPatterns),

                // Drawing ONE card off a spell you cast replaces the spell — that is
                // card parity, not advantage, which is why Eject and Broadside
                // Barrage do not earn the tag for their trailing "Draw a card". The
                // tag needs a card the opponent does not get: draw two or more, or a
                // draw you can go back to. Decided 2026-09-11 after measuring that
                // firing on any bare "draw a card" cost 179 false positives, the
                // worst precision on the board at 42%.
                //
                // Repeatable means an activated ability (a cost, then a colon) or a
                // recurring trigger. "Whenever" and "At the beginning of" qualify;
                // plain "When this creature enters" does not, because an ETB fires
                // once and is therefore the same one-shot replacement as a cantrip.
                (CardEffect.CardAdvantage, [
                    Rx(@"draws? (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards"),
                    Rx(@"^[^\n:]{1,70}:[^\n]{0,100}draws? (?:a|one) card", RegexOptions.Multiline),
                    // SACRIFICING ANOTHER PERMANENT to draw is advantage (2026-09-21/
                    // 22, 10 of 10), read past the 100 window, 2026-11-13: Priest of
                    // Forgotten Gods' "{T}, Sacrifice two other creatures: Any number
                    // of target players each lose 2 life and sacrifice a creature of
                    // their choice. You add {B}{B} and draw a card" (Removal, Ramp,
                    // CardAdvantage and Burn by hand). The window is not widened for
                    // every activated draw, which was measured and rejected at 260
                    // (3 right, 3 wrong, see below); only a cost that names ANOTHER or
                    // OTHER permanent is asked, and Priest is the only card in the
                    // store that says it past the 100.
                    Rx(@"^[^\n:]{0,60}\bsacrifice [^\n:]{0,60}\b(?:another|other)\b[^\n:]{0,60}:[^\n]*\bdraws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // The station prefix is part of the anchor: a Spacecraft
                    // prints its abilities behind "3+ | " and "12+ | ", and the
                    // trigger word is no longer first on the line. Uthros
                    // Research Craft draws on every artifact you cast.
                    Rx(@"^(?:\d+\+ \| )?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card", RegexOptions.Multiline),
                    // …and two draws of YOURS that a long trigger puts past the
                    // 160: "Otherwise, you draw a card" (Gandalf, Westward
                    // Voyager) and a villainous choice whose first branch is your
                    // draw (Davros), both tagged by the human on 2026-09-29.
                    // Widening the window to 260 instead was measured the same
                    // day: 3 right and 3 wrong (Captain Howler, Charitable Levy,
                    // Finneas), because past 160 the draw is often somebody
                    // else's. (Captain Howler is this tag since 2026-11-03, through
                    // the window rule below.)
                    Rx(@"^(?:whenever|at the beginning of)[^\n]*(?:\botherwise, you draw a card|villainous choice — you draw a card)",
                        RegexOptions.Multiline),
                    // …and an ACTIVATED ability whose draw closes a punisher past
                    // the 100: the opponent chooses, and either branch pays you.
                    // Cmdr. Troi, Outgoing Empath's "{T}: Target opponent whose
                    // turn it is may cast a spell … If they do, you copy that spell
                    // … If they don't, you draw a card" — a conditional draw is
                    // decided by the repetition (2026-10-27). Read 2026-12-20.
                    Rx(@"^[^\n:]{1,70}:[^\n]*\bif they don't, you draw (?:a|one) card", RegexOptions.Multiline),
                    // The same trigger with ONE SENTENCE in front of it. Rowen
                    // says "Reveal the first card you draw each turn. Whenever
                    // you reveal a basic land card this way, draw a card", and
                    // the anchor above wants the trigger word first. Reading the
                    // trigger word ANYWHERE was measured on 2026-09-18 and loses
                    // 11, so this allows exactly one short sentence and no more.
                    Rx(@"^[^\n]{0,70}\. (?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // A WINDOW opened by a one-shot, "whenever X THIS TURN, draw a
                    // card" or "UNTIL END OF TURN (or your next turn), whenever X,
                    // draw a card", draws on every X and is this tag, ruled
                    // 2026-11-03 ("CA, si ripete", the same reading as "Si ripete =
                    // CA"): Warhost's Frenzy named, Captain Howler reached and
                    // handed back (3 of 5 reviewed were tagged before, Maeve and
                    // Summon: Leviathan through other rules). The Clone
                    // Saga stays out on the chosen card name, the trigger
                    // difficulty of 2026-09-22 (ADrawYouCannotCount). Read wherever
                    // it sits on the line, behind a kicker clause or a pump.
                    Rx(@"[.,] whenever\b[^.\n]{0,120}\bthis turn, (?:you )?draws? (?:a|one) card"
                        + @"|\buntil (?:end of turn|your next turn), whenever\b[^.\n]{0,120}, (?:you )?draws? (?:a|one) card"),
                    // The window can be a REPLACEMENT that moves the draw to you,
                    // ruled 2026-12-13 (left against the
                    // recommendation): Plagiarize, "Until end of turn, if target
                    // player would draw a card, instead that player skips that
                    // draw and you draw a card", steals every draw of the turn and
                    // is this tag, an exception to the one-shot count. It is not
                    // the replacement of ReplacesTheDraw, which spends a draw of
                    // YOURS on something else: here the card comes to you. Counted:
                    // 1 of 1 reviewed (Plagiarize), nothing else moves. The standing
                    // sibling Notion Thief ("except the first one they draw in each
                    // of their draw steps", unreviewed) is NOT read: it waits on the
                    // opponents' extra draws (ADrawYouCannotCount's opponents'
                    // choice), and the "until end of turn" anchor keeps it out.
                    Rx(@"\buntil end of turn, if target player would draw a card, instead that player skips that draw and you draw a card"),
                    // Three more shapes of the same trigger, each tagged by hand
                    // on the one reviewed card that says it (2026-10-14): an
                    // ENTERS trigger joined to a repeating one, "When this
                    // enchantment enters and whenever you cast a spell …, draw a
                    // card" (Up the Beanstalk); and a draw of YOURS past the 160,
                    // said as "and YOU draw a card" (The Toymaker's Trap) or as a
                    // closing sentence of its own, "Draw a card." (Erestor of the
                    // Council). Not the 260 window rejected above. Orcish
                    // Bowmasters' "whenever an opponent DRAWS" is not "draw a
                    // card"; Ivora's Blood reminder is kept out by the Blood
                    // guard, so a comma written in front of "draw" for it was
                    // MEASURED AND DROPPED.
                    Rx(@"^when [^\n,]{0,60} and (?:whenever|at the beginning of)[^\n]{0,160}\bdraw (?:a|one) card"
                        // …and "Then draw a card." closing a long upkeep trigger
                        // (Fisher's Talent, read 2026-10-16).
                        + @"|^(?:whenever|at the beginning of)[^\n]*(?:\band you draw (?:a|one) card|\. (?:then )?draw (?:a|one) card\.$"
                        // …and the same closing draw behind a condition, "If that
                        // creature's power is 4 or greater, draw a card." (Aradesh,
                        // the Founder, read 2026-10-27: 12 of 14 reviewed written
                        // this way are tagged; Finneas, Ace Archer was corrected by
                        // name and Nael, Avizoa Aeronaut stays Filter). Vetoes for "if
                        // you do" (a loot: the parity guard reads it) and "if you
                        // don't" (Shiko and Narset, behind an ability word) were
                        // tried and moved no card.
                        // "…, YOU draw a card." with a reminder after it is the
                        // same sentence: Anowon, the Ruin Thief's "If the player
                        // mills at least one creature card this way, you draw a
                        // card. (To mill …)", +CardAdvantage by hand (read
                        // 2026-11-28, 1 of 1 reviewed beside Freyalise's Charm).
                        + @"|\. (?:then )?if [^.\n]{0,80}, (?:you )?draw (?:a|one) card\.(?: \([^)\n]*\))?$)",
                        RegexOptions.Multiline),
                    // A combat trigger of your own whose draw sits past the 160 as a
                    // closing sentence, "Then if you control six or more Humans,
                    // draw a card." (Éowyn, Shieldmaiden), or as the vote's tied
                    // branch (Galadriel, Elven-Queen), both tagged by hand (read
                    // 2026-10-16). Oil-Gorger Troll's draw is an enters trigger.
                    Rx(@"^(?:will of the council — )?at the beginning of combat on your turn,[^\n]*(?:\. then if you control [^,\n]{0,40}, draw (?:a|one) card\.$"
                        + @"|guidance gets more votes or the vote is tied, draw (?:a|one) card\.$)",
                        RegexOptions.Multiline),
                    // Arcane Bombardment copies what it exiled and casts any number
                    // of the copies, every first spell of the turn (read 2026-10-16).
                    Rx(@"then copy each card exiled with this \w+\. you may cast any number of the copies"),
                    // An extra upkeep, draw step and everything else every turn:
                    // Shadow of the Second Sun, tagged by hand (read 2026-10-16).
                    Rx(@"there is an additional beginning phase"),
                    // "An ADDITIONAL card" is a card, ruled 2026-09-21. Howling
                    // Mine and Sylvan Library say it and are tagged; the one
                    // card that says it and is not — Anvil of Bogardan — takes
                    // the card straight back ("then discards a card") and the
                    // parity guard already reads that.
                    //
                    // "Draws UP TO n cards" joins it without the "may": that
                    // word is what separates Diminishing Returns, which is
                    // tagged, from Truce and Temporary Truce, where every player
                    // MAY decline and the two of them are not.
                    Rx(@"draws? (?:an|\w+) additional cards?|(?<!may )draws? up to \w+ cards"),
                    // "Draw a card for each creature you control" is multi-card draw
                    // written the other way round, and the count-first wording was
                    // missed entirely: Balance of Power, Baleful Stare, Become the
                    // Avalanche. Worth 24 recovered for 2 wrongly fired.
                    // Not a card for each card the DRAWER discarded, read
                    // 2026-11-06: as many back as were given is a wheel or a
                    // rummage, Filter (Change of Fortune's "you've discarded",
                    // Mishra's Command's "they may discard … then they draw a card
                    // for each card discarded this way"; see the Filter pattern
                    // beside DrawThatManyHandedBack). Syphon Mind's "you draw a
                    // card for each card discarded this way" by the others stays.
                    // A "they draw a card for each" of anything else was tried
                    // and moved no card: none is printed.
                    Rx(@"(?<!\bthey )draws? a card for each(?! card you've discarded)"
                        // …nor "equal to" the cards discarded this way (Borrowed Knowledge's wheel, 2026-12-20).
                        + @"|draws? cards equal to(?! the number of cards discarded this way)"),
                    // Mill a few and put ALL of a kind from among them into your
                    // hand: more than one card kept, a card even once (the
                    // "take more than one" reading). Tazri and Beluna Grandsquall,
                    // both tagged by the human on 2026-09-29, and the only two
                    // cards in the store written this way.
                    Rx(@"\bmills? (?:\w+|x) cards\.? (?:then )?put all [^.\n]{0,100}from among the milled cards into your hand"),
                    // …and the count-first version of the same sentence, where
                    // the "for each" opens it and the draw closes it: Mob
                    // Verdict pays a card per vote you took, Tempt with Bunnies
                    // one per opponent who accepted. Both tagged, and they are
                    // the only two reviewed cards written this way.
                    //
                    // Not "for each opponent who CAN'T, you draw a card", read
                    // 2026-10-16: it follows a discard and pays you only when an
                    // opponent has no card to give, a conditional rider
                    // (Refurbished Familiar, 0 of 1 tagged; hand: Discard alone).
                    // A mana symbol is a word here too, read 2026-10-23: "for each
                    // {U}{U} spent to cast it, draw a card" (Bladecoil Serpent).
                    Rx(@"for each (?![\w '{}]{0,40}\bcan't, )[\w '{}]{0,40}, (?:you )?draws? (?:a|one) card"),
                    // ONE trigger word covering TWO events is two cards, not
                    // one: Cryogen Relic draws when it enters and again when it
                    // leaves, so the artifact replaces itself and pays a card
                    // on the way out. One reviewed card says it, tagged.
                    Rx(@"enters or leaves the battlefield, draws? (?:a|one) card"),
                    // CUMULATIVE UPKEEP paid in CARDS draws one more every turn
                    // it survives, and the draw is written where a cost goes so
                    // no rule was looking there. Psychic Vortex is the only
                    // reviewed card that charges cards this way and it is
                    // tagged (ruled 2026-09-22).
                    Rx(@"cumulative upkeep—draws? "),
                    // BOTH PLAYERS reveal the top of their library and BOTH
                    // take it, every end step. Symmetry is not parity when
                    // everybody gains — this is Howling Mine's reading, which
                    // the human gave by name on 2026-09-22, and the guard that
                    // reads a draw for somebody else has nothing to withdraw
                    // because you are one of the somebodies. Parker Luck is the
                    // one reviewed card written this way and it is tagged.
                    // Said from YOUR side, read 2026-11-13: Keen Duelist's "you and
                    // target opponent each reveal the top card of your library …
                    // You each put the card you revealed into your hand", every
                    // upkeep, the same Howling Mine reading (CardAdvantage by
                    // hand). Counted: 2 reviewed cards, both tagged, no
                    // unreviewed card.
                    Rx(@"each reveal the top card of their library"
                        + @"[^\n]{0,140}each put the card they revealed into their hand"
                        + @"|each reveal the top card of your library"
                        + @"[^\n]{0,140}you each put the card you revealed into your hand"),
                    // A trigger hiding behind a LABEL. The anchored rule above wants
                    // "whenever" at the start of the line, and modern cards put an
                    // ability word or a Siege bullet in front of it — "Eerie —
                    // Whenever ...", "• Jeskai — Whenever ...". Same bug as the
                    // impulse had, and the same fix; reading the trigger word ANYWHERE
                    // instead was measured and loses 11.
                    Rx(@"^(?:• )?[\w' ]{1,28}— ?(?:whenever|at the beginning of)[^\n]{0,160}draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // A Saga chapter that names TWO numbers fires twice, so the card
                    // it draws was bought once and drawn again — the same reading
                    // SeveralChapters gives the put-into-hand rule. Found
                    // 2026-09-20 on Jecht, Reluctant Guardian, whose "I, II — Jecht
                    // Beam — Each opponent discards a card and you draw a card" is
                    // hand-tagged CardAdvantage and was being missed.
                    // Widened 2026-09-21 to ANY number of numbers and to the draw
                    // written without "you": "I, II, III — Pain — You draw a card"
                    // (Summon: Anima), "I, II — Scry 2, then draw a card" (The
                    // Legend of Kuruk), "II, III — Until end of turn, whenever a
                    // Kraken ... attacks, draw a card" (Summon: Leviathan).
                    //
                    // A chapter naming ONE number stays out. "A Saga chapter that
                    // draws is CardAdvantage" was measured whole on 2026-09-21 and
                    // REJECTED at 7 tagged out of 13 — Founding of Omashu, Leaves
                    // from the Vine, Summon: G.F. Ifrit, The Clone Saga, The Tale
                    // of Tamiyo and Vault 11 all draw a chapter's worth and none is
                    // tagged. So it is the REPETITION that earns the tag here, the
                    // same as everywhere else, and not the chapter.
                    //
                    // And the draw has to be UNCONDITIONAL, which is why the
                    // window forbids the word "if" rather than allowing any
                    // character. A chapter that draws only when something else
                    // went its way is the conditional rider the tag has no
                    // ruling on yet, and both reviewed cards written that way
                    // are untagged: The Tale of Tamiyo draws when two milled
                    // cards happen to share a type, and Vault 11 draws only
                    // when a vote produced no creature — and pays every player
                    // when it does.
                    Rx(@"^[ivx]+(?:, [ivx]+)+ (?:(?!\bif\b)[^\n]){0,140}\b(?:you )?draws? (?:a|one) card",
                        RegexOptions.Multiline),
                    // The top of your library is a second hand, ruled 2026-09-16:
                    // Fblthp, Glarb and the Traveling Chocobo never run out of cards
                    // to play even though they never draw one.
                    // Removed 2026-11-24: every card the pattern here read (two
                    // alternatives, "you may play/cast … top card of your library"
                    // and "play lands/cards … from the top of your library") is
                    // read by SecondHandOnTop below (measured: no proposal moves).
                    // Looking at N and taking MORE THAN ONE is a draw with selection.
                    // Taking exactly one is Filter, which the Filter rules say and
                    // this deliberately does not contradict. Ruled 2026-09-16.
                    // Widened 2026-09-21: the count can be X, the cards can be
                    // named "from among them", and the look can be written the
                    // other way round — Stargaze says "Look at TWICE X cards
                    // FROM THE TOP of your library. Put X cards from among them
                    // into your hand". "Put UP TO two of them" is the same, read
                    // 2026-10-23 (The Mana Rig).
                    Rx(@"look at (?:the top \w+ cards?|twice \w+ cards?) (?:of|from the top of) your library"
                        + @"[^\n]{0,60}put (?:up to )?(?:two|three|four|five|x|\d+) "
                        + @"(?:of them|of those cards|cards? from among them) into your hand"),
                    // …and taking ALL of a kind is more than one too, however many
                    // that turns out to be: Marina Vendrell reveals seven and keeps
                    // every enchantment. Added 2026-09-27, when milling and
                    // revealing to keep one became Filter and this card with it.
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}"
                        + @"put all [\w ]{1,30}cards from among them into your hand"),
                    // …said "revealed this way", RULED 2026-11-28 ("CA, salvo solo
                    // terre"): every card of a card type, or of the type chosen
                    // first, is this tag even when two are revealed. Winding Way
                    // named (+CardAdvantage by hand on 11-28); Alrund, God of the
                    // Cosmos reached (Filter alone by hand on 11-05, handed back).
                    // LANDS ALONE are not: Wrenn and Seven's +1 is its Ramp, and
                    // Mulch stays out. The type is a card type from a list, so a
                    // printed creature type stays the tribe's (Goblin Ringleader,
                    // Kavu Howler, the tribal ruling of 2026-10-16); a creature
                    // type CHOSEN first is no tribe (Brass Herald, 2026-10-30).
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,60}put all "
                        + @"(?:(?:nonland |noncreature )?(?:artifact|creature|enchantment|instant|sorcery|planeswalker|permanent)"
                        + @"[\w ]{0,30}? )?cards (?:of the chosen type )?revealed this way into your hand"),
                    // So is "up to two" or "any number of", revealed rather than
                    // looked at (Torsten, Pieces of the Puzzle, Kruphix's Insight):
                    // no reviewed card says it, and without this they would read
                    // as the keep-one shape the same day made Filter.
                    Rx(@"(?:look at|reveal) the top \w+ cards of your library[^\n]{0,80}"
                        + @"put (?:up to (?:two|three|four|five|x|\d+)|any number of) [\w /,'-]{0,60}cards? "
                        + @"from among them into your hand"),
                    // The same thing counted one card at a time. Memories Returning
                    // says "Put one of them into your hand", then "Then you put one
                    // into your hand", then "Put the other into your hand" — three
                    // cards for a spell, which is advantage by the count and not by
                    // repetition. Written narrowly against the second "Then YOU":
                    // every other reviewed card that reaches into its hand twice
                    // does it CONDITIONALLY ("put two of those cards into your hand
                    // INSTEAD if this spell was kicked" — Consult the Star Charts,
                    // Accumulate Wisdom), and those are Filter and stay Filter.
                    Rx(@"into your hand[^\n]{0,120}then you put one into your hand"),
                    // The top of your library kept as a second hand, and several
                    // cards off a top that you may then play. See SecondHandOnTop
                    // and ExileSeveralAndPlayThem for the measurements.
                    SecondHandOnTop]),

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
                (CardEffect.Filter, [Rx(@"\bempowers? jace\b"),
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
                    ExileThatManyAndPlayOne]),

            ];

            FilterPatterns = Rules.First(rule => rule.Effect == CardEffect.Filter).Patterns;
        }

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

        //   A LAND KEPT IN HAND out of the few milled, revealed or looked at is
        //   ManaFixing, ruled 2026-09-27 — "in caso di terre è ManaFix". Ainok
        //   Wayfarer, Ostrich-Horse and Town Greeter mill a few and keep a land,
        //   the land fetched to hand the ManaFixing ruling already names.
        //   The keep said "THIS WAY" with no "from among" was not read until
        //   2026-12-08 ("MF a tutte"): Mulch's
        //   "put all land cards revealed this way into your hand", tagged, said
        //   word for word by Wrenn and Seven's +1, untagged on 11-06, and Sparring
        //   Dummy's repeating "put a land card milled this way into your hand",
        //   CardAdvantage alone on 10-16 — both handed back with the tag. A basic
        //   type counts as the land search to hand does (Merfolk Wayfinder's
        //   "Island cards", unreviewed); "all creature and land cards" stays out,
        //   a tutor like Archdruid's Charm (Lair Delve, unreviewed).
        private static readonly Regex LandFromAmongThemToHand = Rx(
            @"(?:\bmill|reveal the top|look at the top) (?:\w+|x) cards?[^\n]{0,120}?"
            + @"(?:put|reveal) (?:a|up to \w+|any number of) (?:basic )?land cards? from among (?:them|the cards milled this way|the milled cards)"
            + @"(?: and put (?:it|them))? into your hand"
            + @"|\bput (?:all|a) (?:basic )?(?:land|plains|island|swamp|mountain|forest) cards? (?:revealed|milled) this way into your hand");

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

        //   AND A LOOT THAT IS NOT YOURS. "Each opponent discards a card AND YOU
        //   DRAW a card" is two different players doing two different things,
        //   not one player trading. Jecht, Reluctant Guardian is Discard and
        //   CardAdvantage and nothing else. The carve-out is deliberate and
        //   matches the one CardAdvantage already makes: "TARGET player" and
        //   "EACH player" stay in, because you can point Forget at yourself and
        //   because Flux loots everybody including you — both were put to the
        //   human on 2026-09-20 and both keep the tag.
        private static readonly Regex TheirDiscardYourDraw = Rx(
            @"(?:each opponent|target opponent|an opponent|each other player|each player other than you)"
            + @"[\w ,'-]{0,30}discards?[\w ,'-]{0,40}(?:and|then) you draw");
    }
}
