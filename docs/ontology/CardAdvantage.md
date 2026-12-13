# CardAdvantage

Canonical record of the rulings for `CardEffect.CardAdvantage`. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

The card's NET COUNT of cards is more than zero. The card itself costs one, every card it charges
from the hand costs one more, and every card it gains is one back: drawn, put into your hand, or
played from the top of a library, from exile or from a graveyard. Ancestral Recall is the card:
minus one, plus three. An ability you can go back to pays its price once and gains on every
repetition. The rest follows from the count: a permanent paid is no card of the hand (Soldevi Sage,
Falkenrath Pit Fighter), nor is a card paid out of the graveyard (Osteomancer Adept); only your own
part of a draw counts, whatever the opponent draws beside it (The Legend of Yangchen); how hard a
draw is to bring about sits inside the count (Avatar Aang, Lich), unless the card cannot bring it
about by itself at all, because it waits on chance, on a second card of yours aimed at it, or on the
opponents' choice, and in the 2vs2 cube the opponents are a team (Karazikar). A net of zero is
parity, which is Filter when the card chooses and nothing when it does not; a certain gain on the
same ability is this tag alone (2026-09-27), a gain that depends on a condition or on which price is
paid is both tags (2026-11-06). Redefined 2026-11-07, the answers at the end; every earlier
paragraph is history where it disagrees with the count.

a card the opponent does not get: draw two or more, a draw you can go back to (an activated ability
or a recurring trigger — an ETB fires once and is a cantrip), or "draw a card for each X", which is
the same thing counted the other way round.

PARITY is not advantage, and it wears three disguises: a loot draws and discards in one breath (that
is Filter alone, ruled 2026-09-04), cycling pays a card to replace itself, and an ability that
sacrifices its own permanent runs once.

The CLUE and the IMPULSE are the borderline cases and both answer the same question: one card, once?
A single Clue has to be cashed for {2} and a single impulse replaces the card that made it, so each
is a rider — they earn the tag when the card makes them REPEATEDLY, and an impulse earns it outright
when it takes more than one card off the top, which is a draw two wearing a different coat.

Ruled 2026-09-11, parity carved out 2026-09-15, the one-for-one line drawn 2026-09-15.

Parity is COUNTED, from 2026-09-16: a loot that draws three and discards one is a Careful Study with
a bonus, so only a provable gain rescues the tag and anything unreadable stays parity. The same day
closed four more ways the card is handed back without the word "discard" — Dream Cache puts it on
top, Lat-Nam's Legacy shuffles it in, Jandor's Ring pays back the card just drawn.

Three more shapes ruled 2026-09-16: the TOP OF YOUR LIBRARY is a second hand (Fblthp, Glarb, the
Traveling Chocobo never run out even though they never draw); LOOK AT N AND TAKE MORE THAN ONE is a
draw with selection, while taking exactly one is Filter; and CASTING OUT OF A GRAVEYARD OR EXILE
counts only when you can go back to it every turn (Festival of Embers, Edgar), never for one
flashback card.

Ruled again 2026-09-19 and this time the count is symmetric: ANY net gain is CardAdvantage, a net of
zero is Filter and was never advantage. The first cut also took Filter off every card that gained;
the same day that was corrected, and a card that selects AND comes out ahead carried both
(OVERTURNED 2026-09-27: the two tags are exclusive, see Filter). Four more ways a card arrives were
measured and added the same day.

WHOSE DRAW IS IT: a card that only ever draws for somebody else gives nothing away (Sibilant Spirit,
Harbor Guardian, Phelddagrif) and 8 of those 10 cards are untagged, but "TARGET player" and "EACH
player" are deliberately not in that list because you point Ancestral Recall and Braingeyser at
yourself.

TRIGGERING OFF a draw is not drawing (Underworld Dreams, Clinquant Skymage), 9 of 10 untagged. A
draw that EXILES THE CARD ITSELF out of your graveyard runs once, the sibling of the one-shot
sacrifice, and four of the fifty over-fires were identical Surveyors printed with that line.

And the second-hand rule written on 2026-09-16 had a window too short for the very cards it named —
Glarb puts 44 characters between "play lands" and "from the top of your library" where 40 were
allowed, and Fblthp plots rather than plays — so it was widened to 15 cards of which 14 are tagged.
Several Clues in one breath now count too, the reading the Treasure got the day before.

THE CARD ITSELF IS A CARD, ruled later the same day, and it completes a count that had been
half-done since 2026-09-16: Ponder is -1 for the Ponder and +1 for the draw, which is nothing, and
Grab the Prize is -1 for the spell, -1 for the discard it charges and +2, which is also nothing and
makes it Abandon Attachments with the discard moved into the cost line. So does every card the
effect charges, including a discard paid as a COST and the lands Soldevi Sage feeds itself.

A ONE-SHOT therefore has to draw two more than it pays before it has gained anything, while a
REPEATABLE ability paid for the card once and never again and needs only one — which is the whole
difference between Emmessi Tome and Racers' Scoreboard, two cards that print the same words on an
activated ability and on an enters trigger. Repeatability and cost are read PER LINE, because they
belong to the ability that loots: reading the colon in Uthros Scanship's Station text as its loot's
activation cost made a one-shot look repeatable and handed it a card it never got.

Four rulings on 2026-09-20 and they are one ruling read four ways.

LOOK AT THE TOP FEW AND PUT ONE INTO YOUR HAND earns the tag when the ability REPEATS, which
overturns the 2026-09-16 line that taking exactly one is Filter alone: Browse, Beastrider Vanguard
and Water Tribe Rallier charge a cost you can pay again, while Morbius the Living Vampire prints the
same words behind "Exile this card from your graveyard" and Lupinflower Village behind "Sacrifice
this land", and those run once. The same question settles the IMPULSE — Elkin Bottle, Bruse Tarl and
Cait Sith repeat, Equilibrium Adept's enters trigger does not — and it settles a repeatable draw
whose COST IS A CARD OR A PERMANENT, which is advantage even so, because the ability bought that
card once: Ahriman was the only untagged card among the twelve written that way. And a loot that
only breaks even is Filter and nothing else however the halves are worded, which is why Brainstorm
is not here (draw three, put two back) and neither are Rook Turret and Oblivious Bookworm ("you may
draw a card. If you do, discard a card"), while Tersa Lightshatter earns it on a different line
entirely — an attack trigger that exiles a card from your graveyard and lets you play it.
Repeatability is now read PER ABILITY rather than per card, and that is what makes those splits
possible: a modal bullet belongs to the trigger that introduced it, because Parapet Thrasher prints
"Whenever one or more Dragons you control deal combat damage" three lines above its impulse, and a
Saga chapter that names two numbers fires twice (Rediscover the Way's "I, II —"). Two of those were
put to the human and RULED later the same day.

EXILE SEVERAL AND PLAY ONLY ONE is Filter and not this: you saw two and played one, which is a count
of zero — Riverwheel Sweep, Heroes' Hangout and Case of the Burning Masks all say it in the same
words, and the last prints it behind "Sacrifice this Case" so it cannot repeat either.

A REPEATABLE LOOT THAT LETS YOU PAY A PERMANENT INSTEAD of the card is Filter too (Chandra, Spark
Hunter and Reckless Detective) — the ability is repeatable, but each use still trades one thing for
one card, and that is selection. Three one-offs were recovered rather than left as known misses,
because a ruling that does not reach the odd card has not been applied: Three Wishes puts 108
characters between exiling three cards and letting you play them where the rule allowed 80; Memories
Returning reaches into your hand three times, one card at a time, and is advantage by the COUNT and
not by repetition; and Mnemonic Sliver's "{2}, Sacrifice this permanent: Draw a card" is printed
INSIDE QUOTES and handed to every Sliver, so the body that pays is a different one each time and the
one-shot veto does not apply, the same reading OnlyPumpsInsideQuotes gives Buff.

The LOOT guard is asked of the card with somebody else's discard blanked out, ruled 2026-09-20:
parity means ONE player trading, and "each opponent discards a card AND YOU DRAW a card" is not a
loot at all — it is their Discard beside your draw, which is what Jecht, Reluctant Guardian is
hand-tagged.

A SAGA CHAPTER THAT NAMES TWO NUMBERS fires twice, so the card it draws was bought once and drawn
again; same reading SeveralChapters gives the put-into-hand rule.

Six more rulings on 2026-09-21.

A REPLACEMENT draw — "the next time you would draw a card this turn, INSTEAD …" — adds nothing at
all, it spends the draw you were going to have: all three reviewed cards are untagged and each is
tagged for what it swaps the draw for (Aladdin's Lamp Filter, Mangara's Tome and Ring of Ma'rûf
Tutor).

A DELAYED cantrip ("draw a card at the beginning of the next turn's upkeep") is still a cantrip: 2
of the 48 reviewed cards that say it were tagged and both are slips.

CYCLING is parity and always was: 2 of 45, same answer. A card that gives ITSELF A SECOND CAST is
not one card, so the loot that nets zero on one cast comes out ahead over both — Welcome the Dead is
-3 +4 with its flashback, Winternight Stories the same behind harmonize, Whispers of the Muse behind
buyback.

NB this is the OPPOSITE of what those same keywords mean for Regrowth, deliberately: there a card
rebuying itself fetched nothing, here it really is a second helping of the draw. And a REPEATABLE
DRAW WHOSE TRIGGER YOU CANNOT COUNT ON is not advantage. The human's words were "il punto è proprio
la difficoltà di trigger"; there is no wording that means "this rarely happens", but the four cards
each NAME their own difficulty and none has a counterexample — a coin flip (Goblin Artisans),
becoming the target of an AURA SPELL or an ACTIVATED ABILITY, which needs a second card before the
draw happens at all (Fugitive Druid, Professor Hojo), and a draw bought by handing an opponent a
permanent (Stiltzkin; overturned 2026-10-14, below). The line it does NOT cross is Surrak, Elusive
Hunter: his trigger is ANY spell or ability an opponent aims at your creatures, which happens by
itself, and he keeps the tag (OVERTURNED 2026-11-12, C1: the opponent's choice, see the end).
Recorded as four cards read one at a time rather than a principle.
Four wordings were simply unreadable and are now read: an ADDITIONAL card (Howling Mine, Sylvan
Library), "draws UP TO n cards" without the "may" that separates Diminishing Returns from Truce, a
trigger with one sentence in front of it (Rowen), and "that many cards FROM THE TOP of your library"
(Symbiote Spider-Man, Choco, Stargaze).

EXILE AND PLAY IT FROM THERE was confirmed as this tag on 2026-09-21 and was the single biggest hole
left: twenty reviewed cards, every one tagged by hand, every one missed, because each writes the
same idea differently. Five wordings now read — dig until a nonland card turns up and play it, which
is what DISCOVER spells out (Territorial Bruntar, Solstice Revelations, Breaching Dragonstorm) —
though a discover is ONE card and counts only when its ability repeats, ruled 2026-09-29 when the
human took the tag off Geological Appraiser's enters trigger and Hidden Volcano's self-sacrifice,
against Long-Range Sensor, Monstrous Vortex and Caparocti Sunborn; a standing permission over a
growing pile ("you may play cards exiled with this creature" — Evendo Brushrazer, Urianger, Triple
Triad); that pile going to your HAND instead (Necropotence, Duplicity, Knowledge Vault); casting for
free from among the exiled cards (Kefka, Portent of Calamity); and the top of SOMEBODY ELSE'S
library (Vaan, Outrageous Robbery). The one line inside it: when the pile is THEIRS ALREADY the card
is Steal and not this (no Steal either since 2026-11-08, Steal.md: a card of theirs played) — Azula exiles a creature an opponent controls and a card from their
graveyard, Crabomination does it in three zones, and both are hand-tagged without CardAdvantage,
while Vaan and Outrageous Robbery take cards nobody had yet. Esoteric Duplicator was put to the
human as the one card standing against the self-sacrifice rule and RULED to keep the tag: the
trigger above its draw turns the sacrifice into a token copy of the same artifact, so the ability is
on the table again and the card was never really paid.

The tag was worked a SECOND TIME on 2026-09-21 and closed at 20 wrong out of 381 (precision 97.6%,
recall 97.1%), and almost all of it was reading rather than ruling. Seven wordings joined the ones
already read.

The COUNT IS OPTIONAL in "look at the top few and put one into your hand": a single card off the
top, every upkeep, is the same second hand the plural is (Darkstar Augur, Traveling Botanist, Bison
Whistle, and Phyrexian Portal, which digs ten and says "LOOKS at" because an opponent does the
looking) — 13 reviewed cards, 11 tagged. The same hand reached with a SEARCH counts when the ability
repeats, which is exactly what separates Land Tax from Gift of Estates. A card SACRIFICED FOR MORE
THAN ONE CARD is a trade it wins (Blitzball, Qiqirn Merchant, Reverberating Summons), which corrects
the one-shot-sacrifice rule rather than overturning it — that rule was written for the one-card case
and reads Preferred Selection right. Two exclusions were measured, not assumed: the count has to be
READABLE (All-Fates Scroll draws "X cards, where X is the number of differently named lands" and is
Ramp alone, the same answer an unreadable loot gets; this tag since 2026-10-23, below) and the line
must not hand a card back (Conch Horn draws two and puts one from your hand on top, which with the
artifact is level).

EMPTYING YOUR HAND and drawing a fixed number back is not a loot, because the hand you paid can be
empty — Case of the Crimson Pulse solves itself on "You have no cards in hand" and then draws two
for nothing every upkeep; 3 cards, all 3 tagged.

A TRIGGERED DRAW PRINTED INSIDE QUOTES has been handed to a body that keeps it (Thief's Knife writes
it onto the Hero it makes, Herd Heirloom lends it for a turn), the same reading Mnemonic Sliver got
— 5 cards, 4 tagged, and it must not be a loot, because Ninja's Blades hands out "draw a card, then
discard a card".

THE MONARCHY is a card at the end of every turn with no draw written down anywhere, and it outlives
the permanent that granted it, so it is asked after the guards (Coin of Fate sacrifices itself to
hand the crown over).

ONE TRIGGER WORD COVERING TWO EVENTS is two cards: "when this artifact enters OR LEAVES the
battlefield, draw a card" (Cryogen Relic). And three more were simply the same sentence backwards —
"for each vote you received, draw a card" (Mob Verdict, Tempt with Bunnies), granting FLASHBACK to a
whole graveyard rather than naming a cast (Iroh), and looking at the top and casting it after rather
than before (Planetarium of Wan Shi Tong).

The SAGA CHAPTER rule now reads any number of numbers ("I, II, III — Pain — You draw a card") and
requires the draw to be UNCONDITIONAL, because a chapter that draws only when something else went
its way is the conditional rider this tag has no ruling on: The Tale of Tamiyo draws when two milled
cards happen to share a type, Vault 11 only when a vote produced no creature, and neither is tagged.
Two boundaries were drawn.

THE PILE IS THEIRS reaches their GRAVEYARD as well as their hand — six reviewed cards exile from a
named opponent's graveyard and not one is CardAdvantage (Hama, Ashen Powder, Fire Nation Salvagers),
because the card was already somebody's. And PARITY ACROSS THE TABLE is parity: "you draw a card AND
target opponent may draw a card" (Tataru Taru), "you may have target opponent draw three cards. If
you do, draw three" (The Legend of Yangchen), a loot every player may take (Mog) — three cards, none
tagged, and the carve-out for "TARGET player" and "EACH player" still holds. Four guards were asked
of the wrong thing and are now asked of the right one.

The SELF-SACRIFICE guard must be the line that DRAWS (Cryogen Relic sacrifices itself to stun a
creature on a different ability and was losing the tag to it).

The EXILE-FROM-GRAVEYARD guard must ignore REMINDER TEXT, since encore and flashback both spell
their cost as "Exile this card from your graveyard:" inside brackets (Eumidian Wastewaker). "Draw
that many cards" is added back after the guards, so it has to ask the one that reads whose
misfortune it counts (Kain hands himself to the player he hit; Mister Negative draws only if the
life he swapped left him worse off). And the self-cost pattern had never fired at all: its "\b" had
been written into the source as a literal BACKSPACE character by an earlier tool, invisible in every
diff since. Four hypotheses were MEASURED AND REJECTED and are recorded so they are not re-derived.
"A Saga chapter that draws is advantage" splits 7 to 13. "A modal bullet that draws under a trigger"
buys Teval's Judgment and costs Monument to Endurance and Zuko, Conflicted — 1 to 2 (OVERTURNED
2026-10-13: a draw mode under a repeating trigger is read, below). "A card paid
for with ANOTHER permanent is not free" is backwards: 9 of the 10 reviewed cards that sacrifice
something else to draw ARE tagged, and Susur Secundi is the lone exception, left as a known miss
rather than written into a rule. And "you may cast it from the top" must say LOOK or REVEAL, never
EXILE, because "exile the top card, you may play it" is the one-card impulse this tag already calls
a rider (Equilibrium Adept, Haste Magic, Summon: Brynhildr).

AN ANTE CARD carries no tags at all, ruled by measurement on 2026-09-21: every one of them opens by
telling you to take it out of the deck, so none is ever cast and none of their effects ever happens
— nine are reviewed and all nine are untagged. That is a veto on the WHOLE classifier and not on
this tag, and it lives at the top of Classify.

The tag was CLOSED on 2026-09-22 at 2 wrong out of 380 — precision 99.7%, recall 99.7% — and the
twelve questions that got it there were answered by the human in one sitting. Four answers were the
tag already being right and the HAND TAG being realigned.

The CONDITIONAL DRAW is not a principle at all: Haliya, Guided by Light and Stormbeacon Blade earn
the tag because they REPEAT (an end step, an attack), not because of the "if", and Beza and Summon:
Fenrir were the human's own slips and lost it.

A DISCARD CHARGED AS AN ADDITIONAL COST is parity once the spell itself is counted — that is Grab
the Prize's reading from 2026-09-19, and Laughing Mad and Sazacap's Brew now follow it and are
Filter alone.

"THEN DISCARD A CARD UNLESS …" is decided by the COUNT and never by the condition: Waterbending
Lesson is -1 +3 -1 and comes out ahead even when the waterbend goes unpaid, Winternight Stories is
the same behind harmonize, while Chakra Meditation and Katara draw one and hand one back and are
Filter. Four more were the HAND TAG being right and the reading extended to say so.

CASTING FROM THE TOP OF YOUR LIBRARY is the second hand whatever you pay for the card — Madame Web,
Clairvoyant had been left untagged on a reading of "Spider spells" alone and is this tag.

EMPTYING YOUR HAND TO REDRAW is advantage (Smellerbee, Rebel Fighter).

SACRIFICING ANOTHER PERMANENT to draw is advantage, which closes the 9-of-10 measurement of
2026-09-21 at 10 of 10 (Susur Secundi). And a REPEATABLE INVESTIGATE is advantage, which takes that
rule to 15 of 15 (Sophia, Dogged Detective) — the one card it was recorded as costing was not a
cost.

A LOOT SPREAD OVER TWO TRIGGERS is Filter and not this, ruled the same day: Teferi's Imp discards
when it phases out and draws when it phases back in, which is one card for one card on a timer. Five
more wordings joined the tag, each measured: CUMULATIVE UPKEEP PAID IN CARDS, which draws one more
every turn the permanent survives and is written where a cost goes so nothing was looking there
(Psychic Vortex); BOTH PLAYERS revealing the top and BOTH taking it, because symmetry is not parity
when everybody gains — Howling Mine's reading, given by name (Parker Luck); SEVERAL TOKENS THAT EACH
DRAW, which is the Clue count in a costume the Clue rules could not read and which the human put as
"-1 +2 = +1" (Niko, Nyla); WARP as a second cast, so a card that pays you on the way OUT pays you
twice (Anticausal Vestige) — deliberately not folded into the flashback family, which would reprieve
32 warp cards of which only 5 are tagged; and COPYING YOUR OWN SPELL, which is a second copy of a
card paid for once (Taigam). The copy has to follow the trigger IMMEDIATELY, which is what separates
Taigam from Mendicant Core, Guidelight, whose copy sits behind Max speed and a further {1} and which
carries no tag.

MAX SPEED is NOT a blanket difficulty: 34 reviewed cards print it and 4 are tagged. A third way an
ability runs ONCE was added to the repeat gate: it TRANSFORMS the permanent the moment it succeeds,
and the other face does something else. That is the whole difference between Sidequest: Catch a Fish
and Traveling Botanist, which print the same sentence word for word — the Botanist looks every time
it taps, the Sidequest turns into a land the first time it finds anything. Six reviewed cards
transform themselves this way and five are untagged. And the trigger-difficulty family took two
more, still read one at a time rather than as a principle: BENDING, a keyword action a deck has to
be built to perform (Avatar Aang), and a CHOSEN CARD NAME, which asks you to name a card and then
meet it that same turn (The Clone Saga, Demonic Consultation).

TWO CARDS ARE LEFT and both are recorded rather than chased. Lich replaces lifegain with draws and
the human called it "carta particolare, difficile da taggare"; it carries no tag at all and the
classifier proposes this one. And Teval's Judgment offers a draw as a MODAL BULLET under a trigger,
which was measured and rejected the day before: the shape buys that one card and costs Monument to
Endurance and Zuko, Conflicted (the shape was adopted 2026-10-13, below).

Explained on 2026-09-22, and the three do not disagree — each falls to a rule this tag already has.
Teval's Judgment says "hasn't been chosen THIS TURN", so the choice returns every turn and the
second iteration is a card. Monument to Endurance triggers ON A DISCARD, so the draw is paid for
with a card and is Filter (OVERTURNED 2026-09-27: the human named it advantage, and "hasn't been
chosen THIS TURN" is now read, which takes Teval's Judgment with it — see Filter). Zuko, Conflicted
says "hasn't been chosen" with no reset, so the mode runs once in the game. The distinction is
readable — "this turn" is there in the words — but the family was ruled too card-specific to encode,
so no rule was written and Teval's Judgment stayed a known miss (OVERTURNED 2026-10-13, below).

An OMEN is not a second cast, corrected 2026-09-29: its "(Then shuffle this card into its owner's
library.)" sends the card away rather than handing it back, so Flush Out's "discard a card. If you
do, draw two cards" nets zero like Abandon Attachments and is Filter alone.

Filter is withdrawn from a card that gains only when both come from the SAME ability, 2026-09-29: a
repeatable loot beside a separate draw is both (Qiqirn Merchant) — see Filter.

Ruled 2026-10-13: a DRAW MODE under any trigger that repeats is this tag (Glissa Sunslayer, Hylda of
the Icy Crown, Black Market Connections — 7 of 9, Kastral, the Windcrested handed back), but not
when the mode is bought with a permanent (Gorbag of Minas Morgul) or each mode runs once a game
(Zuko, Conflicted, Silent Hallcreeper) — which reads the "this turn" distinction above after all,
Teval's Judgment included. A trigger ON A DISCARD that draws or impulses is this tag and not Filter
(Inti, Seneschal of the Sun; Monument to Endurance). A planeswalker's "draw, then discard unless" is
this tag and Filter both (Kaito Shizuki).

Ruled 2026-10-14: a draw bought by HANDING another player a permanent of yours is this tag ("Tutti e
due CA": Discerning Financier, Stiltzkin, Moogle Merchant — overturning 09-21 — and Kain, Traitorous
Dragoon, who hands over himself like Yes Man), and a COPY of your own spell is this tag when the
spell can be anything (Storm of Saruman, like Taigam) but not when it is historic or colorless,
which copies a permanent as a token as often as not (The Sixth Doctor, Echoes of Eternity — "Dipende
dal tipo copiato"; an Adventure is narrow like a tribe since 2026-11-12, C2). The same pass read the sitting's shapes: a PILE off your library into your hand
(Fact or Fiction, not Split the Spoils' graveyard pile), SEVERAL kept from one look, saga chapters
and Junk that repeat, a draw mode you may choose more than once, rebound granted, the monarch given
to any player, "that many" exiled and played, and three late-draw trigger shapes. Not this tag:
their draw after a shuffle (The End), a rummage for as many as were discarded (Fable of the
Mirror-Breaker, Filter), a card sacrificing itself BY NAME for one card (Stone of Erech), a card
tutored into exile (Beseech the Mirror), and a one-shot look that exiles ONE card to cast (Feral
Encounter, Filter).

Ruled 2026-10-16 (the CardAdvantage pass, 969 reviewed: 19 proposed wrongly and 31 missed before, 14
and 3 after, every one of them a ruling below or a known disagreement): a card off the top of an
OPPONENT's library that you may play is this tag when the ability REPEATS ("CA se ripete":
Dream-Thief's Bandana, Edward Kenway, Rev, Tithe Extractor — the family stood 9 tagged to 6), and so
is a card out of THEIR graveyard (3 to 3: Saruman of Many Colors), while the one that fires once
stays Steal alone (Azula, Cunning Usurper; Crabomination; no Steal since 2026-11-08); a sacrifice that buys TWO modes, one of
them a draw, is this tag (Caesar, Legion's Emperor) and a choose-one is not (Gorbag); a graveyard
cast for ONE turn is not this tag but Regrowth ("Una volta = no CA": Urabrask // The Great Work);
exiling that many and playing one is Filter, not this tag (Vault 112: Sadistic Simulation; Cheat
too until 2026-11-03, see Cheat); and a graveyard ability granted to, or a cast limited to, a
creature TYPE is not this tag ("Tribale = niente CA": Solemn Doomguide, Zul Ashur, Deeproot
Historian, Rivaz of the Claw), unless a card type stands beside the type (Arcade Gannon).

Read the same day — not this tag: a draw when the card ITSELF becomes the target of an opponent's
spell (Altanak, Cactarantula: 0 of 2, where "a creature you control" was 2 of 2, Surrak and Elrond,
until C1 of 2026-11-12)
or of your OWN, which needs a second card to fire (Nadu); "that player draws" after combat damage
(Red Death, Shipwrecker); THEIR spell exiled and cast, Steal until 2026-11-08 (Smirking Spelljacker);
"Activate only once" (Thought Shucker); a look at the top any time with no leave to play it (Vesuvan
Drifter: the other 24 reviewed looks all play it); a card sacrificing itself by its short name
(Vohar); a graveyard cast paid by exiling OTHER graveyard cards, forage and escape (Osteomancer
Adept, The Grim Captain's Locker: 0 of 11; Tarrian's Journal keeps it); a one-turn impulse that
fires once (Waltz of Rage); your own creature exiled and played back (Norin); a draw for each
opponent who can't (Refurbished Familiar); combat damage to its owner (The Beast, Deathless Prince);
a flashback bought by sacrificing a Clue (The Fugitive Doctor). This tag: a draw-then-put-back
counted like a loot (Brainsurge -1 +4 -2 = +1; Brainstorm nets 0 and stays Filter; a REPEATABLE
"draw two, then discard or put back one" is this tag, 4 of 6 reviewed, the two others paying a card
or lands); a draw and an investigate (Deduce); investigate four times (Carnage Interpreter: the
family is 8 of 8); a pile exiled with the card put into its owners' hands (Connecting the Dots,
Expert-Level Safe); exile two and choose one at the beginning of a phase, each turn (Fireglass
Mentor, where the one-shots stay Filter: 4 to 5, split by the repeat); a closing "Then draw a card."
(Fisher's Talent); discard your hand, then draw cards equal to a count (Hoarder's Overflow); a mill
that hands back more than one, or again (Leyline Dowser, Nashi, Searcher in the Dark, Ripples of
Undeath, Greenhouse // Rickety Gazebo: 9 to 15, split by the repeat); an ETB sacrifice that draws
(Selfcraft Mechan); an additional beginning phase (Shadow of the Second Sun); reveal-until into your
hand on every attack (Songbirds' Blessing); an attack that investigates (The Seventh Doctor);
cascade granted beside mana (Bigger on the Inside; the Vehicles, Smoldering Stagecoach and TARDIS,
stay out); gravestorm and a Clue (Follow the Bodies); "that many" exiled by its controller and
played (Expedited Inheritance); a combat trigger closing on a draw (Éowyn, Shieldmaiden; Galadriel,
Elven-Queen); the copies Arcane Bombardment casts; a Token card that draws on entering (Sicarian
Infiltrator, 1 of 1 — WITHDRAWN 2026-10-23: it read the token printing the store held until the
set-aware re-key of 2026-10-20, and a printed token now carries no tags at all, see `CardEffect`).
Left as known disagreements: Lich, Innocent Bystander.

Ruled 2026-10-23 (the CardAdvantage pass, 1181 reviewed: 17 proposed wrongly and 24 missed before, 2
and 5 after, 2 and 1 once the named cards were corrected): CASCADE is one card, once, like a
discover ("No CA, come discover"). The human had untagged 11 of the 14 reviewed cards that cascade
once, and the three left (Forceful Denial, Sakashima's Protege, Heralds of Tzeentch) were corrected
by name; it had been tagged by accident, the cascade reminder read as a second hand. Cascade that
comes round again stays this tag: printed more than once (Apex Devastator), beside a second cast of
the card (Into the Time Vortex, Bloodbraid Challenger), handed to your spells (Abaddon the
Despoiler, Flamekin Herald, Bigger on the Inside), or the same exile-until on every legendary spell
(Jodah, the Unifier); "this spell has cascade as long as" is once (Bloodbraid Marauder). Diviner's
Lockbox, which names a card and draws three when the top one matches, was ruled here not this tag:
difficulty, like the other guessed draws ("No CA, è difficoltà") — OVERTURNED 2026-12-12 ("Mettiamo
CA ad entrambe", asked with Scrying Glass, Q1 of the 12-09/10 sitting): a guessed draw IS this
tag, see the end. Forging the Anchor, kept as
CardAdvantage and Filter, is CardAdvantage alone by the ruling of 2026-09-27 ("Solo CA").

Read the same day — this tag: a self-sacrifice for X cards or for "you draw two" (All-Fates Scroll,
Infernal Idol: 8 of 10 reviewed, the two others handing a card back, Conch Horn and Starting
Column); "for each {U}{U} spent" (Bladecoil Serpent); the top card of each opponent's library
(Breeches, Brazen Plunderer); a cantrip that splices (Everdream); an impulse on entering and on
leaving (Experimental Synthesizer); every card of a card type kept from a look (Forging the Anchor,
where Rat cards stay Filter: Karumonix); a graveyard card on every hit (Ghost of Ramirez DePietro);
a draw the spell repeats (Invoke Despair); four exiled every upkeep with one played (Journey to the
Lost City); each player drawing on a repeating trigger (Master of Ceremonies); squad copies that
each draw (Sicarian Infiltrator, the real card this time); a mill handed back by an activation
(Sivriss, Nightmare Speaker); a land card paid for a draw by a card that brings lands back (Soul of
Windgrace); a card off the top per target, all playable (Soulfire Eruption); a token that taps to
draw (Tamiyo, Compleated Sage); up to two kept from a look (The Mana Rig); a death draw that encore
repeats (Trove Tracker); the same mode chosen for a target player (Unite the Coalition); a loyalty
reveal-until into the hand (Vivien, Nature's Avenger); a life cost before a land's draw (War Room).
Not this tag: a curse watching the enchanted player draw (Curse of Fool's Wisdom); a tutor into
exile cast from there (Evolving Door); ANY target spell exiled and cast, Steal until 2026-11-08 (Gale's
Redirection); a draw an opponent pays for to free their creature (Hold for Ransom); an impulse only
a Goblin may be cast from (Rundvelt Hordemaster, the tribal ruling of 2026-10-16), where an Otter
spell that triggers it (Harnesser of Storms) or a Hero card that pumps (Daredevil) is no tribe.
Measured and rejected: a repeated MANIFEST of the top card as this tag, 1 tagged of 9 (Cryptic
Pursuit against Abhorrent Oculus and Hauntwoods Shrieker). Left as known disagreements: Lich,
Innocent Bystander, Cryptic Pursuit.

Read 2026-10-27, from the sitting of 2026-10-26 (the CardAdvantage pass, 1259 reviewed: 5 proposed
wrongly and 10 missed before, 3 and 1 after, every one a known disagreement or Finneas below), no
ruling asked: each card writes a shape this tag already has. This tag: a closing conditional draw
on a repeating trigger, "If that creature's power is 4 or greater, draw a card." (Aradesh, the
Founder: 12 of 14 reviewed cards written this way are tagged, Nael, Avizoa Aeronaut stays
Filter); the BOTTOM card of each opponent's library
every end step (Arvinox, the Mind Flail, the ruling of 2026-10-16); an activated draw closing a
move, "If one or more +1/+1 counters are moved this way, you gain that much life and draw a card"
(Black Panther, Wakandan King); a land and a spell out of ANY graveyard every turn (Coram, the
Undertaker); "you may look at and play that card" every upkeep (Headliner Scarlett); your spell
exiled as it resolves and plotted, every time, rebound's reading (Lilah, Undefeated Slickshot); a
d20 result that draws, on every cast (Mathise, Surge Channeler); a number of cards off the top on
every attack, all playable (Neriv, Crackling Vanguard); "each draw half that many cards" granted
on a tap (Sokrates, Athenian Teacher). Not this tag: a second hand on top that only a creature
TYPE may be cast from (Hakoda, Selfless Commander, the tribal ruling of 2026-10-16; a land beside
the type stays, Traveling Chocobo, and so does a supertype, Isu the Abominable's snow spells); a
loot bullet on every attack, which is Filter (Pip-Boy 3000, like Oracle of Tragedy); a draw
counted by what the card made you discard as it entered, Fable's rummage and Filter (Indominus
Rex, Alpha). Measured and rejected: every activated draw past the 100 window, 5 tagged and 4 not
(Kogla and Yidaro, Aladdin's Lamp, Jeweled Bird, Vikya, Scorching Stalwart). Corrected by name:
Finneas, Ace Archer, untagged on 2026-09-23 before Éowyn, Shieldmaiden's identical "Then if …, draw
a card" was read as this tag, is this tag and stays reviewed ("Assegnagli CA e basta").

Read 2026-10-30 with the chosen-type ruling (Buff.md): "reveal any number of creature cards of the
chosen type … put them into your hand" is CardAdvantage like any other (For the Ancestors);
Karumonix's printed Rats stay Filter. Read the same day: a loot on one ability beside a draw of
several on another, by the 2026-09-29 two-abilities ruling (The Royal Scions' +1 and −8, 2 of 2 with
Qiqirn), and a standing permission to play a land or cast from elsewhere (Kagha, Shadow Archdruid; 9
of 10 reviewed, The Eighth Doctor the exception). Not a cycling reminder's "Discard this card: Draw
a card", nor a draw that spends the card.

Ruled 2026-11-03 ("CA", on Niambi, Esteemed Speaker): a REPEATABLE activated ability whose cost
discards ONE card and that draws TWO — "{1}{W}{U}, {T}, Discard a legendary card: Draw two cards" —
nets a card each activation, "a draw you can go back to", and is this tag, not Filter. Key to the
Side-Door, the same ability with a longer noun, was CardAdvantage already. The cost is mana, a tap
and that single discard and nothing else, and the draw is two and no more: Falkenrath Pit Fighter
also sacrifices a Vampire (two paid for two, Filter, unreviewed), Krovikan Sorcerer draws two and
discards one (2026-09-19, Filter), Pumpkin Bombs discards two for three (Filter by hand 2026-10-26),
and Reverberating Summons, a one-shot, was this tag already. Niambi is the only card in the store
with the shape.

Ruled 2026-11-03 with the Cheat redefinition (see Cheat: nothing off the top of a library is Cheat
any more): what left Cheat is a CARD ("1. CA", "2. CA", "3. CA per le multiple", "4. CA se si
ripetono"), in shapes this tag never read because Cheat had them. A PILE off the top cast free,
yours or an opponent's (FreePileOffTheTop, 7 of 10 reviewed CardAdvantage before; Dance with
Calamity, Plargg and Nassari and Wand of Wonder named, Wand pinned the other way since 2026-10-16),
not cards from outside the game (Spawnsire of Ulamog's wish). An exile or a reveal UNTIL a nonland
card cast free (3 of 4; Neera, Wild Mage and Nicol Bolas, God-Pharaoh's +2 named). A card off the
top SUSPENDED for you (Sibylline Soothsayer and The Parting of the Ways named, The Tenth Doctor by
hand). ONE card off the top cast or played free by an ability that repeats (Temporal Aperture named;
Urza, Lord High Artificer), not one only a creature type may cast (Descendants' Path, Leaf-Crowned
Elder: the tribal impulse of 10-23). MORE THAN ONE nonland card off the top put onto the battlefield
(Majestic Genesis, Over the Top, Hew the Entwood, Vorinclex, Tezzeret, Master of the Bridge's −8
named; Gilgamesh, Master-at-Arms reached), not lands, which are Ramp, nor under a cap, Filter, nor a
MASS SWAP of your own permanents for as many off the top (Mass Polymorph, Synthetic Destiny, Glimpse
of Tomorrow: a card for a card). A creature or another permanent off the top put onto the
battlefield by an ability that repeats (Call of the Wild and Atla Palani named, Hans Eriksson by
hand; Doors of Durin's "revealed this way" reached), not once (Aspiring Champion, Gamekeeper, Madcap
Experiment) and not in exchange for one of your own (Identity Echo, Fireflux Squad, Audacious
Reshapers, Jace, Multiverse Architect's −3), nor SACRIFICED at the next end step, which leaves no
card behind (Killer Instinct, "Solo Burn", unreviewed).

Ruled 2026-11-03 later the same day ("Si ripete = CA", asked with Arthur, Marigold Knight: "il
potere lo attiva più volte -> Filter diventa CA, no?"): ONE card CHOSEN off the top and put onto the
battlefield by an ability that repeats is this tag, as the random one above is, and the exclusivity
takes it out of Filter (OneChosenOffTheTop). Web of Life and Destiny, Owlbear Cub and Armored
Skyhunter named, Filter by hand; Ureni of the Unwritten reached and handed back; Mole Module,
Muzzio, Kinnan, Nick Fury, Agent of S.H.I.E.L.D. and Winota unreviewed. Arthur's creature also comes
back to the hand at end of combat, and Arthur kept its hand tags. Not a land (Freestrider Lookout,
Ramp), not after a sacrifice (Industrial Advancement), and not Guild Feud's, which the opponent is
offered first (unreviewed, not read, left Filter).

Ruled 2026-11-03 ("CA, si ripete"): a WINDOW opened by a one-shot draws on every event in it and is
this tag, as an ability that repeats is: "whenever X THIS TURN, draw a card" and "UNTIL END OF TURN
(or your next turn), whenever X, draw a card", wherever they sit on the line (behind a kicker
clause, a pump, a chapter's first sentence). Warhost's Frenzy named, Captain Howler, Sea Scourge
reached and handed back (Buff alone by hand since 09-10); Benefactor's Draught, Kang Dynasty and
Subira, Tulzidi Caravanner unreviewed. 3 of 5 reviewed were tagged before. The Clone Saga stays out
on the chosen card name, the trigger difficulty of 2026-09-22.

RULED 2026-11-05 (asked on Scrapwork Rager against First-Sphere Gargantua, the same text with one
tagged): UNEARTH and ENCORE SUM the entries of a card for this
tag, as for Tokens (2026-10-27) and Buff. ONE card drawn when the card enters, or when it
sacrifices itself, is a cantrip alone and two cards with an unearth, three with an encore (the cube
is played 2vs2, "encore vale doppio"). Scrapwork Rager and Combat Courier ("{2}, Sacrifice this
creature: Draw a card", with unearth) are tagged by hand beside Burn; First-Sphere Gargantua is
reached, and its Burn alone (10-20) is to be handed back CardAdvantage. Eumidian Wastewaker and
Trove Tracker (encore, tagged) were read through other paths and stay. Not a loot: Scrapwork Mutt
discards for the card it draws, parity however many times it enters; and not a draw FOR EACH. The
unearth family has no other card in the store: 4 tagged to 2 untagged before, the 2 being the
Gargantua and the Mutt.

Read 2026-11-05 under the one-shot rules above. A draw bought by EXILING THE PERMANENT ITSELF is the
sibling of the self-sacrifice: Lantern of the Lost ("{1}, {T}, Exile this artifact: Exile all cards
from all graveyards, then draw a card") is untagged by hand, and Relic of Progenitus and Cranial
Archive (unreviewed) lose the proposal, 3 of 3. Lost Isle Calling's "draw a card for each verse
counter" exiles itself too and stays tagged. The OPTIONAL self-sacrifice with no colon ("sacrifice
this Aura. If you do, draw a card", Curse of Silence untagged, Dreamcatcher unreviewed) is the same
parity, 2 of 2. The broader "sacrifice X. If you do, draw" splits 6 tagged to 6 untagged, the tagged
ones sacrificing OTHER permanents (Benthic Criminologists, Vampire Gourmand, Sephiroth), so only
"this <permanent>" is read.

Ruled 2026-11-05 ("Svista, è CardAdvantage"): Vivien's Stampede's "draw a card for each player who
was dealt combat damage this turn" is this tag like its family, 7 tagged to 1 (Kaito, Season of
Loss, Body Count, Cut a Deal, Deadly Embrace, Smuggler's Share, Voice of Many). No code change: the
card is named, and its hand tags are to become CardAdvantage alone (its Buff is melee, see Buff.md).

Ruled 2026-11-06 with the Filter redefinition (see Filter.md): a CONDITIONAL GAIN is both tags. A
"draw, then discard unless" on any card whose ability gains when the condition holds (Shoreline
Looter, Wonderscape Sage, Chakra Meditation, Arm-Mounted Anchor and Tainted Indulgence gain this
tag; the planeswalker exception of 10-13 is gone into it), and a selection made every time with the
card only sometimes (Territory Culler, Weatherlight Compleated, Saheeli, Filigree Master and
Palantír of Orthanc gain Filter). Read the same day: a discard then a draw FOR EACH CARD DISCARDED
by the same player is a wheel and not this tag (Change of Fortune, Mishra's Command), while Syphon
Mind's draw for the other players' discards stays; several under a cap on an ability that repeats
(Ayesha Tanaka, Armorer), "put up to two of them into your hand" (Shadow Prophecy) and Guild Feud's
"you do the same" every upkeep are this tag and not Filter.

Redefined 2026-11-07 as the NET COUNT (the paragraph at the head), each question asked one at a
time. A PERMANENT PAID is no card ("No, conta la mano", overturning 2026-09-19): Soldevi Sage nets
one (minus one, plus three, minus one) and Falkenrath Pit Fighter discards one for two, so both are
this tag and lose Filter by the 2026-09-27 exclusivity; a choice between a permanent and a card
(Highway Robbery, Demand Answers, Reckless Detective, Chandra, Spark Hunter) gains with the one and
not with the other, so it is both tags. ONLY YOUR PART of a draw counts: The Legend of Yangchen
draws you three and is this tag, Tataru Taru draws you one for itself and Mog trades one for one, so
neither is; the parity across the table (EverybodyDrawsTheSame) is withdrawn, and Karazikar's draw
waits on an opponent attacking another, which in the 2vs2 cube does not happen ("In 2vs2 non
scatta"). The DIFFICULTY sits inside the count ("Dentro il conto"): Avatar Aang, whose firebending 2
meets its own bending trigger on every attack, is this tag ("CA"), and so is Lich ("CA"); The Clone
Saga's chosen name stays out. A GRAVEYARD CAST every turn is this tag, and the graveyard cards it
charges cost nothing ("Tutti CA"): forage (Osteomancer Adept) and escape (The Grim Captain's Locker)
no longer veto it, and "play a land or cast a spell" from the graveyard (Serra Paragon, The Eighth
Doctor) is the stream. A WINDOW of one turn on the graveyard is the same ("CA come la finestra"):
Gaea's Will, Urabrask's third chapter, Backdraft Hellkite, Past in Flames, Yawgmoth's Will, Mizzix's
Mastery. A scry in front of a self-sacrifice that draws several belongs to the draw (Cryptex, "CA,
via Filter").

Read the same day, no ruling asked: storm copying an impulse draw (Galvanic Relay); a card the card
exiled put into the hand on a repeating trigger (Wall of Mourning); the top of an opponent's library
playable every upkeep (Xanathar, Guild Kingpin); creature cards milled onto the battlefield and
returned to the hand (Random Encounter); a draw from a second ability beside the self-sacrifice
(Investigator's Journal); a face-down creature that dies and is cast as itself, every time (Cryptic
Pursuit): all this tag. A draw that transforms the card at once runs once (Ecstatic Awakener) and is
not. Rejected by measurement: recounting the card with the opponent's draw blanked out took the tag
from The Council of Four and Wiretapping, both reviewed CardAdvantage, so the guard blanks a
one-shot draw of yours instead (Tataru Taru); the manifest itself is a body, not a card (Tokens, 1
of 11 tagged), and only the cast that follows counts. Innocent Bystander stays a known disagreement.

Ruled 2026-11-07 later the same day ("Non è CA perché poi lo passi ad un avversario e ne perdi il
controllo"): an ability that HANDS ITS PERMANENT to an opponent runs once for you, whatever it
costs. Pumpkin Bombs discards two for three and then gives itself away, minus one, minus two, plus
three: parity, Filter as tagged on 2026-10-26. The count holds on both sides of it: Humble Defector
gives itself away too but draws two for the card alone and nets one, while Ormos, Archive Keeper
keeps its three-for-five and nets two on every activation; both stay this tag. No code: Pumpkin
Bombs is the only card of its shape in the store, and the shape already keeps it out.

Read 2026-11-10, from the sitting of the same day (13 cards tagged by hand and missed, each a
card of an OPPONENT's played by you, which the count at the head already counts one): on every
hit, "you may cast target … card from that player's graveyard" (Tinybones, the Pickpocket;
Deluxe Dragster; Memory Vampire behind its collect evidence; Wrexial, the Risen Deep reached),
"looks at the top card … and exiles it face down. They may play that card" (Gonti, Night
Minister), a permanent off their top put onto the battlefield (Fishing Gear), the same cast
inside the quotes an Equipment hands its creature (Blue Mage's Cane, read like a granted draw), a
copy from THEIR graveyard (Soundwave, Sonic Spy), a spell from among what each player milled
(Locke, Treasure Hunter), one card of a pile cast at random every upkeep (River Song's Diary). A
ONE-SHOT counts when it takes several: every creature card of a graveyard (Shadow of the Enemy), a
spell from EACH opponent's graveyard (Flotsam // Jetsam), a villainous choice put to EACH opponent
(Ensnared by the Mara, like the villainous draws, 5 of 5; pinned out on 2026-10-16 as a one-shot
single card), because each opponent is two in the 2vs2 cube, as Xander's Pact's top cards were.
ONE card of theirs cast once is parity and no tag (Hama, the Bloodbender; Kotose, the Silent
Spider; Chancellor of the Spires and Memory Plunder unreviewed), where the 2026-10-16 paragraph
said Steal alone.

Ruled 2026-11-10 ("Solo Reanimate", asked on Nautiloid Ship against Virtue of Persistence): a
creature card put onto the battlefield out of a graveyard, even on every turn, is Reanimate alone,
not this tag. The count says PLAYED from a graveyard; Reanimate owns the battlefield, and 0 of 8
reviewed repeated reanimations were tagged (Virtue of Persistence, Portal to Phyrexia, Chorale of
the Void, Archpriest of Shadows, Kroxa and Kunoros, Terror of Towashi, Scavenger's Talent, The
Falcon). Nautiloid Ship -CardAdvantage, named. Off the TOP of a library onto the battlefield on
every hit stays this tag (Fishing Gear, the ruling of 2026-11-03).

Ruled 2026-11-10 ("Sì, cipher ripete", asked on Arcane Heist against Deluxe Dragster): CIPHER is a
second cast, and a third, like flashback: the card is encoded on a creature and cast again on every
hit, the same wait on a creature that an Equipment's trigger has. Arcane Heist +CardAdvantage,
named (minus one, plus one now, plus one each hit); Last Thoughts reached. A card fetched back to
the hand beside a second cast was first held out on Inspiration from Beyond and Charred Graverobber
(0 of 2), then ruled in the same day, below.

Ruled 2026-11-10 ("CA ok"): ONE CARD FETCHED BACK to the hand by a card that casts itself a second
time is this tag, the count a one-card draw makes beside flashback (minus one, plus one, plus one).
Inspiration from Beyond +CardAdvantage, named; Disturbed Burial (buyback, the twin of Whispers of
the Muse) +CardAdvantage, handed back; Midnight Recovery's cipher, Mystic Retrieval, Dryad's
Revival, Morgue Theft, Crawl from the Cellar and Fantastic Elasticity's rebound reached. Not a
creature TYPE fetched back: Charred Graverobber's "outlaw card" beside its escape stays Regrowth
alone (the tribal ruling of 2026-10-16).

Ruled 2026-11-10 ("Solo CA", asked on Scour All Possibilities against Unending Whisper): a
SELECTION BEFORE THE ONE CARD, cast twice, is the same count, a certain gain, so this tag alone and
Filter goes (2026-09-27). "Scry 2, then draw a card" or one of the top few into the hand, beside
flashback or rebound: Scour All Possibilities, Dreams of Laguna and Resentful Revelation
-Filter +CardAdvantage, named; Flash of Insight, Forbidden Alchemy and Sight Beyond Sight reached.
Read the same day, the net count of 2026-11-07: JUMP-START pays a card from the hand for the second
cast, so one card cast twice is parity (Start the TARDIS Filter alone by hand; Radical Idea, "Draw
a card." and jump-start, loses the tag).

Ruled 2026-11-10 ("La tua analisi è corretta, correggi"): a trigger on DAMAGE AT LEAST THE
CREATURE'S TOUGHNESS fires once, because the creature dies of it, so it is read as "When". Innocent
Bystander, a 2/1 that investigates when dealt 3 or more, makes one Clue, a rider: untagged, as the
hand left it on 09-23. "Whenever this creature is dealt damage" with no threshold still repeats
(Ripjaw Raptor, Body of Knowledge).

Ruled 2026-11-10 ("Thief of Sanity è CA"): ONE of the several cards looked at off an opponent's top,
exiled for you to cast, on a trigger that repeats is the C1 stream of 2026-10-16 — "look at the top
three cards of that player's library, exile one of them face down, then put the rest into their
graveyard. You may cast that card". It is Mill too, for the rest. The same words once (Gonti, Lord
of Luxury on entering; Siphon Insight) are one card once, outside the C1 gate, unreviewed.

Read 2026-11-12: the top of "their" library exiled and yours to cast (Robber of the Rich), the card
a curse exiles played by "that creature's controller" (Curse of Hospitality), any number of a look
put into your hand (Search for Blex, CardAdvantage alone, no Filter), and one typed card of a look
on a spell with flashback (Tapping at the Window; Arcane Infusion among the unreviewed). Out: a draw
when a creature becomes the target of a spell YOU control (Stormchaser Drake), a draw on a creature
TOKEN's combat damage (Curiosity Crafter), and a nonland card revealed, exiled and cast free once
(Creative Technique). Measured and rejected the same day: the type-reveal of a look as both tags (17
reviewed cards that say it are CardAdvantage alone).

Ruled 2026-11-12, the evening's answers, under the definition of 2026-11-07:

- C1: a draw that waits for an opponent's spell or ability to TARGET something of yours is their
  choice, not a card the card can count on — the board as much as the card itself. Battle Mammoth
  ("a permanent you control") and Fey Steed ("a creature or planeswalker"), untagged by hand; Surrak,
  Elusive Hunter and Elrond, Master of Healing, tagged under the 2026-10-16 reading that the board
  "happens by itself", handed back; Leovold, Rayne and Shapers' Sanctuary lose the proposal.
- C2: a COPY of an Adventure spell is narrow like a tribe, an exception to "Dipende dal tipo copiato"
  (2026-10-14): Lucky Clover is Redirect alone by hand.
- C3 ("Tribale mai CA"): a draw on casting a TRIBE's spell is not this tag — Tyvar Kell's Elf
  emblem, untagged by hand ("l'emblema conterebbe, ma è tribale"), and Leaf-Crowned Visionary (Elf)
  and Rose Noble (Doctor), tagged before and handed back (2 of 3 reviewed were tagged, asked with the
  pair). Gilt-Leaf Archdruid, Jarvis, Emrakul's Influence and Sire of the Storm (a Spirit or Arcane)
  lose the proposal. The subtype of a SPELL is no tribe: Storyteller Pixie's Adventure and
  Pearl-Ear's Aura stay.
- C4: Tapping at the Window, CardAdvantage and Filter by hand, is CardAdvantage alone (named): one
  ability that looks and keeps the type is advantage alone (2026-09-27). Not extended to Conspiracy
  Theorist, Suspicious Stowaway, Kianne, Dean of Substance and Plargg, Dean of Chaos, whose selection
  and gain are separate abilities and keep both (Qiqirn Merchant, 2026-09-29).

Read 2026-11-13, twelve single cards, each narrowed to its hand tag set. Bag of Tricks (a reveal
until a card, with a trailing "with mana value" clause), Draugr Necromancer and Grolnok (a standing
permission to cast spells from among cards in exile with counters on them, anchored to a line of its
own), Keen Duelist (both players reveal, each puts the card into hand), Niv-Mizzet Reborn (one
chosen per colour pair, all chosen put into hand), Conspiracy Theorist (one exiled from the
graveyard and played), Florian, Voldaren Scion (a look that exiles one card to play, every
postcombat main phase: CardAdvantage alone, Filter goes), Kianne, Dean of Substance (the exile whose
card goes to hand, CardAdvantage; its land-or-counter exile is an explore in its own words, Filter
by "explore = Filter" of 2026-09-29, both kept), Plargg, Dean of
Chaos (the free cast until a nonland card now allows "mana value" after it, on an ability that
repeats), Priest of Forgotten Gods ("sacrifice two other creatures, you draw a card": sacrificing
another permanent to draw, 2026-09-21/22) and Suspicious Stowaway (a loot beside a separate
repeating draw: both, Qiqirn Merchant 2026-09-29). Old Stickfingers, whose reveal-until is "this
spell", loses the proposal. Treasure Keeper is read OUT: the same qualified free cast on a death
trigger fires once, and "one cascade is a discover" (2026-10-23) while "a discover made ONCE is not
CardAdvantage" (2026-09-29); the four reviewed cards of the unqualified rule all repeat (Breaching
Dragonstorm, Sarevok's Tome, Solstice Revelations, Neera). The older clause for a loot beside a draw
of several (The Royal Scions) is subsumed by the Stowaway reading: removed, no card moved. Measured:
14 reviewed cards right, none wrong; exact match 12758 to 12770. Rejected: the standing
exile-with-counters permission unanchored (5 reviewed right, The Dragon-Kami Reborn wrong, Goliath
Daydreamer moved); a bare "put the chosen cards into your hand" (reaches Guided Passage, Manifold
Insights, Turtles Forever, unreviewed); the graveyard-exile alternative widened from "play" to
"cast" (Tlincalli Hunter and Radiant Scrollwielder, 0 of 2 tagged); "play the exiled card" as a
whole (6 tagged, 7 untagged); the qualifier on a one-shot (moved only Treasure Keeper). Moved among
the unreviewed, to CardAdvantage: Enclave Cryptologist, Raving Visionary and Conqueror's Galleon (a
loot beside a separate repeating draw, so both tags, the reading of C4 and Qiqirn Merchant).

Read 2026-11-24 (Q3 and rows 6 and 9, readings of rulings already recorded): Selective Adaptation
takes one card per keyword out of the top seven, so what it gains depends on what the seven hold —
the conditional gain of Filter Q5 (2026-11-06), both tags, by hand. Expressive Iteration puts one of
three into the hand and exiles one to play in the same ability: "Look at N, take 2 is CardAdvantage
alone" (2026-10-13), no longer Filter. By the net count of 2026-11-07, each tagged by hand: the rest
of a reveal into your hand while an opponent exiles one (Allure of the Unknown); a land sacrificed
for two cards and some life (Gates of Istfell, only when the line says nothing more: Path to the
World Tree's finisher, untagged, stays out); a draw that is conditional on a spell with escape
(Cling to Dust, as a one-card draw cast twice); a draw that repeats for every land put down
(Cultivator Colossus). Harness Infinity ("Exchange your hand and graveyard") was CardAdvantage by
hand and not read there (the count depends on the size of the two zones); ruled the same day,
A2 below.

Ruled 2026-11-24 (A2, "CA + Regrowth"): "Exchange your hand and graveyard" also earns CardAdvantage
(1 of 1: Harness Infinity, which keeps its Regrowth). The card is played when the graveyard is the
bigger of the two zones, and the count of the two zones is not read.

Ruled 2026-11-24 (A3, "proposta accettata"): a reveal until a card that comes back at no cost is a
card every time, CardAdvantage. Spinner of Souls ("whenever another nontoken creature you control
dies, you may reveal … a creature card. Put that card into your hand") and House Cartographer ("at
the beginning of your second main phase, if this creature is tapped, reveal … a land card", which
keeps its ManaFixing) are REACHED, untagged by hand, handed back. Rohirrim Chargers ("whenever you
exert a creature, reveal … an Equipment card. Put that card onto the battlefield attached to that
creature") is REACHED too: the twin of Songbirds' Blessing, CardAdvantage by hand like Atla Palani
and Esika, a non-land onto the battlefield on a repeated free trigger is CardAdvantage 3 of 3. The
tribal exception holds: Nissa, Resurgent Animist digs for an Elf or Elemental card and stays out
("Tribale mai CA"). Tom Bombadil, which digs on a Saga's final chapter and sends that Saga away, is
Filter (Filter.md).

Ruled 2026-11-28 (Q3 of the 11-27/28 sitting, "-CA, Filter e Ramp", asked as a rule by the shape and
not by the name): a rummage "discard any number of cards. If you do, draw that many" is parity, no
CardAdvantage, even on a trigger that comes back. Neheb, Dreadhorde Champion named (Filter and Ramp
by hand); 5 of 7 reviewed rummages of any number were untagged already, and Brass's
Tunnel-Grinder's "that many cards plus one" stays a card. The same sitting corrected by name
Conciliator's Duelist (an enters draw on a creature is a cantrip) and Wisdom of Ages (a Regrowth of
several stays Regrowth alone, 36 of 38). Pestilent Cauldron // Restorative Burst keeps the tag for
its repeatable "{4}, {T}: … Draw a card", not for the Regrowth.

Ruled 2026-11-28 ("CA, salvo solo terre"): every card of a card type, or of the type chosen first,
revealed off the top and put into your hand is CardAdvantage even when only two are revealed — the
reading of Marina Vendrell (2026-09-27) said "revealed this way". Winding Way named (+CardAdvantage
by hand); Alrund, God of the Cosmos reached (Filter alone by hand on 11-05) and handed back with
CardAdvantage added: its Filter stays, from Hakka's scry 2 on every hit, a separate ability (C4,
2026-11-12). LANDS ALONE are not this tag: Wrenn and Seven's +1 is its Ramp, and Mulch stays out. A
printed creature type stays the tribe's (Goblin Ringleader, Kavu Howler, 2026-10-16); a creature
type chosen first is no tribe (Brass Herald, 2026-10-30). Before the ruling the family split 2 to 2
among the reviewed (Winding Way and Marina Vendrell against Alrund and Wrenn and Seven).

Read 2026-11-28, each tagged by hand in the 11-27/28 sitting: a draw of its own beside cycling is
not withdrawn by the cycling reminder (Boon of the Wish-Giver, Reconnaissance Mission; 2 of 2); an
enters draw and a self-sacrifice draw on two abilities sum to two cards (Spare Supplies); a closing
"…, you draw a card." before a reminder (Anowon, the Ruin Thief); a creature spell from their
graveyard on every hit (Whispersteel Dagger) and a copy written "Copy that card." every upkeep
(Wildfire Devils), the readings of Tinybones and River Song's Diary (2026-11-10); their top played on
a repeating trigger (The Madcap Jester, Dragon's Smile, 2026-10-16); one of the top two exiled to be
played on a "whenever" trigger, modal or not, comes round like Fireglass Mentor (Tectonic Giant,
CardAdvantage alone: 3 of 3 repeating tagged, 5 of 5 one-shots Filter). Out, by the same sitting:
"if the player does, they draw a card" after an opponent's discard is theirs (Skullknocker Ogre,
Red Death's reading); one card chosen from a revealed hand and cast later is Hama's one card once
(Null Summoner; 0 of 4 reviewed); a "you may play that card" followed by a mill reminder is a
one-card impulse once, not a second hand (Tablet of Discovery); two cards waiting on the opponent
targeting the card are their choice (Warden of the Woods, C1 of 2026-11-12). Measured: 17 reviewed
cards right and Alrund the one realigned; exact match 14868 to 14880. Rejected: one of two on any
ability that repeats (Case of the Burning Masks' "Solved — Sacrifice this Case:" and Feral
Encounter read as repeats, Jaya, Fiery Negotiator lost its Filter); the bare "if the player does,
they draw" (Unifying Theory and Horn of Plenty, unreviewed, deal you in like Howling Mine). Moved
among the unreviewed, to CardAdvantage: Decree of Pain and Hieroglyphic Illumination (a draw of
their own beside cycling), Metalspinner's Puzzleknot (two one-shot draws), and nine cards that keep
every card of a type (Ajani Unyielding, Beast Hunt, Brass Herald, Chromescale Drake, Enshrined
Memories, Garruk, Caller of Beasts, Lair Delve, Vigean Intuition, and Sages of the Anima, which
replaces each draw with that reveal); out: Curse of Chaos (the attacker's loot).

Read 2026-11-28 with Filter (see there): a loot followed by "if …, instead draw three cards" is the
conditional gain of Filter Q9 (2026-11-06), CardAdvantage and Filter. Rix Maadi Reveler's spectacle
is both by hand; The Destined Thief's full party, Filter alone since 10-26, is REACHED
(+CardAdvantage, handed back), and Ceta Sanctuary, unreviewed, gains Filter beside its
CardAdvantage.

Ruled 2026-11-29 (Q3 of the 11-29 sitting, "CA a entrambe"): "that player MAY draw" after "each
player's" step is Howling Mine's reading, the drawback the drawer accepts included. Peace in Our
Time's "at the beginning of combat on each player's turn, that player may draw a card. If they do,
they can't attack this turn" was CardAdvantage by hand; Academy Loremaster's "if they do, spells
they cast this turn cost {2} more", untagged on 10-16, is named (+CardAdvantage, stays reviewed).
Soldevi Sentry's "choose target opponent … that player may draw" stays theirs (untagged, 09-08).
Ludevic, Necro-Alchemist, unreviewed, follows (+CardAdvantage).

Read 2026-11-29, each by hand in the same sitting: the wheel of your own hand written with an X,
"discard your hand. Draw X cards, where X is the number of cards discarded this way", is Change of
Fortune's and Filter (Balin, Loremaster, -CardAdvantage; see Filter.md); the player the card hit
wheeling THEIR hand, "they may discard their hand. If they do, they draw seven cards", is their
draw, Red Death's reading (Miss Highwater, -CardAdvantage; 1 of 1), while Gix, Yawgmoth Praetor's
"its controller may pay 1 life. If they do, they draw a card" is your creatures' and keeps the tag;
a card drawn IN ADDITION to every connive, on a card that connives every combat, is the ADDITIONAL
card above (Leader, Super-Genius, CardAdvantage beside the connive's Filter; 1 of 1). Measured:
CardAdvantage FP 2 FN 2 to 0 0, exact match 15115 to 15119 with Academy Loremaster's ruling.

Ruled 2026-12-06 (Q6, "CA + ManaFixing"), written 2026-12-08: Hermit Druid's "{G}, {T}: Reveal
cards from the top of your library until you reveal a basic land card. Put that card into your
hand and all other cards revealed this way into your graveyard" is House Cartographer's land dig
(11-27) on an activation that pays mana and a tap, no card: CardAdvantage and ManaFixing, named
(Filter by hand before). Ruled the same day (Q7, "CardAdvantage"): Oath of Druids' creature put
onto the battlefield by the player whose upkeep it is comes back every upkeep, a creature off the
top that repeats (Atla Palani, Bag of Tricks); in an Oath deck the condition almost always holds.
Named, Filter by hand before. Measured with the Filter reading of Abundance: exact match 16230 to
16233, no reviewed card wrong.

Ruled 2026-12-12 (Q1 of the 12-09/10 sitting, "Mettiamo CA ad entrambe", against the
recommendation): a GUESSED DRAW is this tag. Scrying Glass ("Choose a number greater than 0 and a
color. Target opponent reveals their hand. If that opponent reveals exactly the chosen number of
cards of the chosen color, you draw a card", every activation) keeps it, and Diviner's Lockbox
("Choose a card name, then reveal the top card of your library. If that card has the chosen name,
sacrifice this artifact and draw three cards") gains it, overturning the 2026-10-23 sentence above
("No CA, è difficoltà"): the card is counted, the chance is not. Only the two wordings are read: the
broad "choose a card name" is 2 tagged to 14 untagged among the reviewed (Diviner's Lockbox and
Medomai's Prophecy against The Clone Saga, Demonic Consultation, Cursed Scroll, Divining Witch …),
so The Clone Saga's creature that has to connect stays out (the 2026-09-22 reading). The family of
guessed draws already read (Gollum, Scheming Guide, The Toymaker's Trap, The Celestial Toymaker,
The Seventh Doctor: 4 of 4) is this tag by the same ruling. Reached and not read, unreviewed:
Conundrum Sphinx, Liar's Pendulum (a guess by the opponent), Iterative Analysis (already proposed).

Ruled 2026-12-12 (Q6, Q7 and Q9, "CA a entrambe", "CA invece di Filter", "Ramp + CA senza Filter"):
Foster ("you may pay {1}. If you do, reveal cards … until you reveal a creature card. Put that card
into your hand and the rest into your graveyard") and Part in Friendship ("reveal … a creature card.
If its mana value is less than or equal to the number of lands you control, put it onto the
battlefield. Otherwise, put it into your hand") are this tag and not Filter, like Spinner of Souls
and Atla Palani (4 of 4 reviewed, A3 of 2026-11-24); Vulcan Mind-Meld ("you look at the top two
cards of their library, then exile them face down … may play it") is this tag and not Filter, the
family of an opponent's top exiled and playable (8 of 8 reviewed); Gate to the Aether ("that player
reveals the top card of their library. If it's an artifact, creature, enchantment, or land card,
the player may put it onto the battlefield") is Ramp and this tag, without Filter, like Deep Space 9
(the permanents off the top on every upkeep). The code proposed no Filter on any of the four. Filter.md
needs no paragraph: it says nothing that these contradict.

Read 2026-12-12 (the CardAdvantage readings of the 12-09/10 sitting and Keeper of the Mind, R16 of
2026-12-06), each card tagged by hand and never proposed, 25 reviewed, each wording the one reviewed
card that says it (1 of 1) under a ruling above, none a broad rule. On an ability that repeats at
no card ("a draw you can go back to"): Keeper of the Mind's "Choose target opponent who has at
least two more cards in hand than you do as you activate this ability. Draw a card." (the draw sat
past the 100 window); Jhoira, Weatherlight Corsair, a historic permanent off their top onto the
battlefield on enters and attacks (2026-11-03); Deep Space 9; Eye of Yawgmoth's "reveal a number of
cards … equal to the sacrificed creature's power. Put one into your hand and exile the rest"
(sacrificing another permanent to draw, 10 of 10); Itazura, Lingering Wick's exile of three every
upkeep, one cast by the opponent and one put into your hand; Planeswalker's Mischief's card at
random from their hand cast free (their card cast on an ability that repeats, 2026-10-16); Black
Widow, Super Spy's exile until a nonland card, cast if no counter is put on her; the land searched
out into the hand again, Weathered Wayfarer's tap ability and Hunting Cheetah's damage to an
opponent (Land Tax's reading for one card; Tempest Hawk, which fetches its own name, stays Tutor
alone, and the land searches that sacrifice the permanent run once). Said once or as a standing
line: Mathemagics' "draws 2ˣ cards" (the superscript was no number the draw knew); Memory Jar's
"exiles all cards from their hand face down and draws seven cards", which keeps no Discard (the
end-step discard is the hand it takes back; Magus of the Jar follows, unreviewed); Guided Passage's
three chosen cards (the bare "put the chosen cards into your hand" stays unread, 2026-11-13); Trade
Secrets' "Target opponent draws two cards, then you draw up to four" (only your part counts);
Synapse Sliver's "its controller may draw a card" (the controller is you); Sprouting Vines' basic
land with storm; Yawgmoth's Agenda's "You may play lands and cast spells from your graveyard", the
standing line (4 of 6 reviewed that cast from your graveyard are tagged; Wrenn and Realmbreaker's
emblem and Walk-In Closet say permanent spells and lands, so the line is anchored to its start);
Killian's Confidence's cantrip that returns to the hand (the wider "return this card from your
graveyard to your hand" is 4 of 50 reviewed, NOT a rule), which also keeps its Buff by hand;
Extract Power's top of every library and Shaman's Trance's window on their graveyards (the window
of 2026-11-07). Measured: CardAdvantage on the reviewed cards 2044 right, 25 missed before, 2069 and
0 after; exact match 18478 to 18502; Discard loses one wrong proposal (Memory Jar). Moved among the
unreviewed: Magus of the Jar (+CardAdvantage, -Discard) and Realm Seekers (+CardAdvantage: its
"Remove a +1/+1 counter: Search your library for a land card" is Weathered Wayfarer's repeated land,
Tutor and ManaFixing by the proposal). Left as a question: Gloryheath Lynx's "Whenever this
creature attacks while saddled, search … a basic Plains card … into your hand" (ManaFixing alone
on 2026-09-11) says what Hunting Cheetah does and is not read.

Ruled 2026-12-13 (Q1, "Lynx +CA"): the land searched out into the hand on an ATTACK is the same
repeated land as Hunting Cheetah's damage. Gloryheath Lynx is CardAdvantage and ManaFixing by name,
and the code reads "attacks (while saddled)" beside the damage: the triggered form is 2 of 2
reviewed. Trail of Mystery's face-down creature ENTERING (unreviewed) is not read. Killian's
Confidence loses its Buff (Q2, see Buff.md), so its CardAdvantage no longer keeps the pump beside
it. Realm Seekers' CardAdvantage, proposed by the reading of 2026-12-12, is confirmed (Q3): no
code, the human confirms the card in the tagger.
