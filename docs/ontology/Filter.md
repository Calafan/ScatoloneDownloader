# Filter

Canonical record of the rulings for `CardEffect.Filter`. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

YOU choose which cards you will have without having more of them: you see more cards than you keep
(one at most), or you hand back as many as you take. Brainstorm is the card. It counts when the
selection is what the card is FOR — a spell or a spell's mode, an ability that comes again, a land,
an ability paid with the card itself — and not when it is made once beside something else. An
ability that leaves you with more cards than it took is CardAdvantage instead, unless the gain comes
only sometimes, which is both (redefined 2026-11-06, the last rulings below; every earlier paragraph
marked "overturned" is history, and no card is kept in or out of this tag by name).

Two shapes, ruled 2026-09-19: LOOK AT N AND TAKE ONE (scry, surveil, look at the top three and keep
one), and HAND BACK WHAT YOU DREW (discard two draw two, and every rummage — "you may discard a
card. If you do, draw a card"). The second was the tag's biggest hole: the rummage is the plainest
Filter shape printed and the classifier had never read a single one of the 14 cards that carry it,
12 of which were already tagged by hand. The boundary with CardAdvantage is COUNTED, but the two
tags are NOT EXCLUSIVE (OVERTURNED 2026-09-27 — they are, and limited to one ability on 2026-09-29,
see the end), ruled 2026-09-19 after a first cut of the count, which had stripped Filter from every
profitable loot, got that wrong: a card that selects AND comes out ahead carries both, because
it really did both — Casting of Bones draws three and keeps two, which is a card gained and a choice
made. Nothing withdrew this tag then (it is withdrawn today, see the end). Measured before the count
was ruled: of the 41 reviewed cards that net zero, 38 were tagged Filter and 3 advantage. Anything
whose count cannot be parsed stays parity and therefore stays here. Two things that look like this
and are NOT: a card that pays a card as a COST to do something else (cycling, madness, blitz) — the
discard is the price, not the selection — and looking at an OPPONENT'S library, which is only 2 of 8
reviewed cards and was measured and rejected (OVERTURNED 2026-09-27 for a top that is rearranged or
trimmed, and back on 2026-11-06: only a top you could own, see the end).

SCRY AND SURVEIL ARE THIS TAG UNCONDITIONALLY (OVERTURNED 2026-09-27 for one made once in passing,
see the end), ruled 2026-09-19: it does not matter how small the number is or what else the card
does, so a surveil 1 tacked onto a bounce spell counts. That was measured before it was ruled and
the opposite theory — that a small one is a mere rider — distinguishes nothing, because Filter is
tagged on 88 of the ~103 reviewed cards that scry or surveil whether or not the card does something
else.

Read across every printed form, which "scry \d" was not: 17 cards say "scry X", 6 say "surveil X",
and a handful say "scries" or "surveils" because the subject is a player. The count is required so
that "whenever you scry OR surveil" — a trigger that watches one happen — stays out, the same
reading that keeps "whenever you draw a card" out of CardAdvantage.

EMPOWER JACE N joins them, ruled 2026-09-19: the Jace planeswalker token it makes exists to "[-1]:
Surveil 1" and "[-3]: Draw a card", so the keyword filters by itself. 35 cards print it and 31 carry
reminder text the surveil rule already read; the rule is for the other four. The token is a
PLANESWALKER, so it earns nothing from Tokens.

Looking at the top few and taking exactly one is still this tag, and from 2026-09-20 it is ALSO
CardAdvantage when the ability repeats — Browse selects and gains, so it carried both, exactly as a
profitable loot did (OVERTURNED 2026-09-27: Browse is advantage alone, see the end). Two shapes were
ruled INTO this tag the same day and out of CardAdvantage: EXILE SEVERAL AND PLAY ONE OF THEM
(Riverwheel Sweep, Heroes' Hangout, Case of the Burning Masks), which is the impulse with a Filter's
count, and a repeatable loot that lets you SACRIFICE A PERMANENT INSTEAD of discarding (Chandra,
Spark Hunter, Reckless Detective) — repeatable or not, one thing goes for one card. And three were
ruled OUT, from the nine cards where the classifier said Filter and the hand did not.

CLOAK AND MANIFEST DREAD turn what you picked FACE DOWN into a 2/2, so what the ability gave you is
a body and not a choice: Curator Beastie and Hide in Plain Sight are Tokens alone. The keyword is
what names them, not "onto the battlefield", because a card put into play AS ITSELF is still a
choice made — Aang, Gilgamesh, Jet, United Battlefront and Web of Life and Destiny all do that and
all five are tagged here.

A LAND off the top is Ramp (Famished Worldsire, Ignis Scientia), the same rail that makes a land
search Ramp rather than Tutor.

AND A LOOT THAT IS NOT ONE PLAYER'S: "each opponent discards a card AND YOU DRAW a card" is two
players doing two different things, so Jecht, Reluctant Guardian is Discard and CardAdvantage and no
more. Both of the first two vetoes stand down when the SAME LINE also puts a card into your hand,
because then the card really did select — Planar Genesis takes a land if there is one and a CARD if
there is not. The carve-out CardAdvantage already makes for "TARGET player" and "EACH player" holds
here too: you can point Forget at yourself and Flux loots everybody including you, and both keep the
tag.

HIDEAWAY is certified Filter, ruled 2026-09-20 on Clive's Hideaway: you look at four and exile one
you may play later, which is a hand you wait for.

A LOOT SPREAD OVER TWO TRIGGERS is this tag, ruled 2026-09-22: Teferi's Imp discards when it phases
out and draws when it phases back in, and neither line can see the other, so it is asked of the
whole card after everything that could have called it advantage. Two more cards were realigned INTO
this tag the same day and out of CardAdvantage, on the count that was already ruled rather than on
anything new — Laughing Mad and Sazacap's Brew each pay a discard as an ADDITIONAL COST and draw
two, which with the spell itself is exactly level, the reading Grab the Prize has carried since
2026-09-19.

FIVE RULINGS ON 2026-09-27 turned the tag round, taken from the 43 cards where hand and classifier
disagreed and from the human's own 09-23 edits, which had pulled the other way.

THE TWO TAGS ARE EXCLUSIVE — "se ha CardAdvantage non ha Filter": a card that selects and comes out
ahead is advantage alone, so Casting of Bones, Browse, Plan the Heist and every profitable loot lose
this tag, 54 reviewed cards with them; the hand had tagged every such card both up to 09-22, then
moved Meat Locker to advantage alone on 09-23 while Focus the Mind, the same words, still carried
both.

That exclusivity was LIMITED TO ONE ABILITY on 2026-09-29 — "sono due abilità diverse. Es. looter
che se si sacrifica peschi 3": a selection that REPEATS on an ability of its own, beside a separate
one that gains, carries both (Qiqirn Merchant's loot beside its sacrifice for three, Dimir
Strandcatcher, Veronica, Arcade Gannon, Glarb), while a selection inside the ability that draws
(True Identity, Champions from Beyond) or made once beside a draw engine (Case of the Crimson Pulse)
is advantage alone.

A SCRY OR SURVEIL MADE ONCE, BESIDE WHAT THE CARD IS FOR, IS NOT THIS — "non li voglio come Filter,
generano troppo rumore": a creature's or an artifact's enters trigger, a bounce spell's rider. What
keeps the tag is a spell that selects and does nothing else (Opt; Dreams of Laguna until its
flashback made it CardAdvantage alone, 2026-11-10, see CardAdvantage.md) and a scry that
COMES AGAIN (Veteran Guardmouse's valiant, Clandestine Meddler's attacks, both named as slips). 55
reviewed cards, every one tagged under the old ruling.

A LAND keeps it, ruled later the same day — "Surveil e scry land, teniamole. Mi serve come filtro
sulle terre doppie": the tag is how the dual lands that select are told apart, and the 14 surveil
lands the first cut had taken it from were restored as reviewed.

BLOOD follows the same line — "se ripetuti sì se singoli no" — and, being a rummage, is never
advantage: Moonstone Eulogist had been read as a repeatable draw off its reminder.

(Overturned 2026-11-06 for a top that can only be an opponent's.) SOMEBODY ELSE'S TOP, REARRANGED OR
TRIMMED, IS THIS — "sì, guardare e basta no": Natural Selection and Elemental Augury print the same
words and were tagged both ways, while Orcish Spy only looks.

MILLING OR REVEALING A FEW AND KEEPING ONE is the look-at-N shape — "sì, ma in caso di terre è
ManaFix": a LAND kept that way is ManaFixing instead (Ainok Wayfarer, Ostrich-Horse, Town Greeter),
and keeping ALL of a kind, or keeping one on every attack, is advantage by the count (Marina
Vendrell, Sludge Titan). Named one card at a time the same day: Highway Robbery (a land may stand in
for the discard), Winds of Change (a wheel), Foresight and Mana Severance (a search that exiles to
thin the library), Scroll Rack and Horrid Shadowspinner are this tag; Pitiless Carnage, Monument to
Endurance and Make Your Own Luck are advantage; Caradora is Tutor alone and Hei Bai keeps this tag
by hand, the classifier reading no rule for it (read from 2026-11-06, one card taken out of several
even once). Perception Bobblehead casts what it looks at for
free and is Cheat, not a choice ("lo mettiamo Cheat"), and the Cheat rules read it from the same
day (OVERTURNED 2026-10-16: it is Filter, see below). The last questions were answered that evening.
Arcade Gannon, Case File Auditor, Jace Reawakened, Squad Rallier, Bucolic Ranch and Resonance
Technician, Filter alone by hand, are CardAdvantage as the advantage rules read them ("correggi").
Thundertrap Trainer, which had both, is CardAdvantage alone ("solo CA"), because offspring fires its
enters trigger twice. Shoreline Looter and Wonderscape Sage, answered "solo CA" the same way, were
put back to Filter an hour later — "lasciamoli Filter che è lo stato base" — which is what the rules
read in "then discard a card unless", the count Chakra Meditation and Katara were ruled on
(OVERTURNED 2026-11-06: a conditional gain is both tags, see the end).

A LOOT tacked onto a spell that does something else is the one-shot rider too — "Refute non ha
Filter, solo counter" — which takes Deny Entry, Broadside Barrage and Transpose with it; a creature
that loots as it enters was not asked about and kept the tag (OVERTURNED 2026-10-24, see below).

A SPELL'S MODE is an effect of its own and not a rider, ruled that evening after a first answer the
other way: "Kozilek's Command: ho sbagliato io. È una spell, quindi conta l'effetto secco (come
Ponder)" — its "scries X, then draws a card" is a Ponder you can choose, and a Charm's loot mode is
the same (Treva's Charm), so the bullet lines of a spell are never taken for riders.

(All three overturned or widened 2026-11-06, see the end.) A scry HANDED to something that repeats
it stayed (Unassuming Sage's Sorcerer Role) until 2026-10-13, ruled the other way: a Sorcerer Role's
scry is the Role's (Unassuming Sage, Spellbook Vendor, Living Lectern untagged; Splashy Spellcaster
handed back). A planeswalker's "draw, then discard unless" is this tag AND CardAdvantage (Kaito
Shizuki, Teferi Akosa, Tezzeret, Betrayer of Flesh, 2026-10-13). A scry or surveil inside the
ability that draws stays CardAdvantage alone (Mirror of Galadriel, Serum Sovereign, Saheeli —
measured 2 of 18 the other way and ruled "solo CA"); Rumor Gatherer, Sword of Once and Future and
Kellan, Daring Traveler keep both as named cards.

EXPLORE is this tag and not CardAdvantage, ruled 2026-09-29 ("explore = Filter") on Subterranean
Schooner, which the human moved from CardAdvantage: a land into your hand or a counter and the
choice to bin the top card is selection.

Read like a scry — made once beside what the card does it is noise (Merfolk Branchwalker), and a
payoff that watches others explore selects nothing (Wildgrowth Walker).

The 2026-10-14 pass read the sitting's shapes: mill N and keep one "from among the MILLED CARDS"
(Seed of Hope, Wrenn and Realmbreaker's −2; a land kept that way is still ManaFixing, Patient
Naturalist), a card CHOSEN from among the revealed (Green Sun's Twilight), a WHEEL of your own hand
through the graveyard (Decaying Time Loop, Path of the Pyromancer — not Shocker's, which is the
opponent's), a MAP token made on every attack like Blood (Sentinel of the Nameless City; one Map
once is a rider), an explore made X TIMES (Jadelight Spelunker), and HIDEAWAY kept beside a card, 5
of 5 by hand (Wiretapping). Not this tag: THAT player's loot (Memory Worm — "target player" can be
you, Forget), and a scry the card exiles itself out of the graveyard for, which runs once (Survivor
of Korlis; one it SACRIFICES itself for still counts, Grim Bauble; OVERTURNED 2026-11-06, paid with
the card is what the card is for).

Withdrawn 2026-10-16: the veto that kept a LOOK AND A FREE CAST out of this tag, written from
Perception Bobblehead in September. The 2026-10-13 answer made Kiora Cheat AND Filter, and the
tribal ruling later took only its Cheat, so a look and a free cast is both: Perception Bobblehead is
handed back with Filter, and Aetherworks Marvel, Svella and Genesis Wave, unreviewed, gain it. Read
the same day: a milled card put into your hand (Terra, Magical Adept), one cast free or put onto the
battlefield from among the milled (Summons of Saruman, Bramble Familiar) and one put onto the
battlefield from among the revealed (Knickknack Ouphe), but not a land alone, which is Ramp
(Shigeki, Jukai Visionary). A connive beside a spell bounced is the rider of a counterspell (Obscura
Interceptor). Handed back without the tag: Thrill-Kill Disciple, Candy Trail and Invasion of
Pyrulea.

Ruled 2026-10-24 (the Filter pass, 488 reviewed: 5 proposed wrongly and 12 missed before, 0 and 7
after the 28 cards the ruling reaches were handed back): A LOOT, A RUMMAGE OR A CONNIVE A PERMANENT
MAKES ONCE is the rider a one-shot scry is — "No Filter, come lo scry singolo" — which answers what
the 09-27 ruling had left open for a creature that loots as it enters. Revel Ruiner and Echo
Inspector were untagged on 10-23 while Raffine's Informant kept the tag on the same words; counted
before the question was put, 6 of 10 reviewed connives on entering carried it, 16 of 18 loots and
6 of 6 rummages, every one tagged before anyone had asked. At any count (Kiora, the Rising Tide
draws two and discards two) and on a Saga's chapter (Founding of Omashu). Only on a trigger that
fires ONCE: a loot on two events (Oracle of Tragedy's "enters or dies"), a loot activated or paid
from the graveyard (Oracle of Dust, Merfolk Pupil), a connive handed over in quotes to come again
(Copycrook, Security Bypass) and an Adventure's spell (Tempest Hart's Scan the Clouds) keep it.

Read the same day: a discard cost that names its card by a word (Chandra's Regulator — one card
only, since Sphinx of the Chimes discards two for four), the revealed put onto the battlefield
without a "may" (Smelting Vat
— not ALL of a kind, Animist's Awakening, nor a RANDOM one, Getaway Barrel), a creature card milled
this way RETURNED to hand (Monster Manual's Zoological Study), and a dig until a card type turns up,
made once, its one card to hand and the rest to the bottom (Artificer Class's level 2, Yuna's
Whistle, 2 of 2 by hand — the same dig again is CardAdvantage, Vivien, Nature's Avenger, and a land
dug for is ManaFixing, House Cartographer). Not this tag: an OPPONENT's loot (Balor, the Memory
Worm reading with the victim named) and a scry only a TRIBE's spell pays out (Lapis Orb of
Dragonkind). Seven stay against the rules, each known: Hei Bai, Kellan, Rumor Gatherer and Sword of
Once and Future by name, Sidequest: Catch a Fish, and Candy Trail and Invasion of Pyrulea, put back
by hand after the 10-16 hand-back — a noncreature's one-shot scry on entering is 1 of 6 tagged
(Lembas, the same Food, is not). All seven settled 2026-11-06, see the end.

Read 2026-10-30: look at the top cards, EXILE ONE OF THEM and cast it (Discover the Impossible,
Filter alone by hand; Ashiok, Wicked Manipulator stays out), and a dig until a creature card that
shares a type with the creature just sacrificed, put onto the battlefield (Descendants' Fury, Filter
and Sacrifice by hand), which TribalCard keeps from being Cheat. Not widened to a printed type: Hei
Bai, Forest Guardian's "Shrine card" is Filter by hand and Tom Bombadil's "Saga card" untagged (both
read 2026-11-06, see the end; Tom Bombadil is Filter since 2026-11-24).
Sparkshaper Visionary's granted repeating scry is Filter as proposed, its missing tag a slip
("svista", 2026-10-30).

Read 2026-11-03 with CardAdvantage (see there): one card discarded and two drawn by a repeating
ability is no longer Filter (Niambi, Esteemed Speaker); two paid for two or three, or a draw of two
with one card put back, stay here (Falkenrath Pit Fighter, Pumpkin Bombs, Krovikan Sorcerer).

Ruled 2026-11-03 with the Cheat redefinition ("3. Filter per le singole, CA per le multiple"; see
Cheat): ONE card chosen out of the top few and put onto the battlefield is selection, so a look, a
reveal or a mill that puts one card from among them is this tag and no longer Cheat. A look was this
tag by the older rules already (Owlbear Cub, Web of Life and Destiny, Armored Skyhunter, Kinnan,
Aetherworks Marvel); the MILL and an opponent's REVEAL were not, and are read now
(OneChosenFromAMillOrReveal: Mole Module, Vastlands Scavenger's Bind to Life, Guild Feud, named;
the opponent's reveal OVERTURNED 2026-11-06, only your own cards). A
RANDOM card is no choice (Getaway Barrel's "a random creature card", untagged). More than one card
is CardAdvantage (see there), and the exclusivity keeps the card out of this tag (Gilgamesh,
Master-at-Arms, Doors of Durin, reached and handed back). So is ONE card chosen by an ability that
REPEATS, ruled later the same day ("Si ripete = CA"): Owlbear Cub, Web of Life and Destiny, Armored
Skyhunter, Kinnan and Mole Module left this tag; a single look, reveal or mill stays here.

Read 2026-11-05: a spell whose own sentence is the connive with X targets, Change of Plans' "Each
of X target creatures you control connive" (Filter and Protection by hand, 1 of 1), is not the
rider of 2026-09-27 that Lethal Scheme's "each creature that convoked this spell connives" is
(Removal alone by hand): X targets each connive is X loots and not a selection made once in
passing, and once the card earns Protection the rider rule would take Filter off it. Written for
that form only; Trickster's Stratagem's "up to one target creature you control connives" stays a
rider.

REDEFINED 2026-11-06 from Brainstorm, the Filter card: "TU scegli quali carte avrai senza averne
di più: vedi più carte di quante ne tieni (al più una) o ne restituisci quante ne prendi; conta
quando è il mestiere della carta (spell o modo, abilità che torna, terra); se l'abilità lascia più
carte = CA". Before it, 535 reviewed cards carried the tag, 2 proposed wrongly and 16 missed. Every ruling
above was put against it: most are the principle read on one wording, and the ones that contradicted
it were asked one at a time, the answers below. Every card kept against the rules BY NAME (Kellan,
Daring Traveler, Rumor Gatherer, Sword of Once and Future, Hei Bai, Forest Guardian, Sidequest:
Catch a Fish, Candy Trail, Invasion of Pyrulea) is now read by a rule or untagged by one.

Coherent with it and not asked, each with its reason: CLOAK and MANIFEST DREAD give a body, not the
card picked; a LAND taken is the land rail's (Ramp, ManaFixing), not a choice of the cards you will
have; a WHEEL of your own hand hands back as many as it takes; a search that exiles to THIN the
library (Foresight) chooses what you draw; HIDEAWAY keeps one of four; EXPLORE is a land or the
choice to bin the top; BLOOD and MAP made again and again are a rummage and a look, once a rider; an
OPPONENT's loot is their selection, not yours; and Descendants' Fury's creature dug for the one just
sacrificed is one for one.

Ruled 2026-11-06 (Q1): THE RIDER is a selection with NO card in it — scry, surveil, loot, rummage,
connive, explore — made once beside what the card is for. ONE card TAKEN out of several, a look at N
that keeps one or a dig until a type, is what the card does, so it is this tag even once: 11 of 11
reviewed creatures with such an enters trigger carried it. It reads Hei Bai, Forest Guardian's dig
that MAY put its Shrine onto the battlefield and Anzrag's Rampage's "you may put a creature card
exiled this way onto the battlefield" (both Filter by hand with no rule reading them); without the
"may" the card is no choice (Aspiring Champion). Sidequest: Catch a Fish's upkeep look that keeps an
artifact or creature card and then transforms is the same one card taken, read the same day.

Corrected the same day as slips ("svista", Q2): Merfolk Traders and Owl Familiar, an enters loot
made once. And Candy Trail and Invasion of Pyrulea, put back by hand after the 10-16 hand-back, are
a noncreature's one-shot scry on entering and lose the tag (Q3).

Ruled 2026-11-06 (Q4): a SAGA's single chapter that selects is the rider ("rumore"), so Battle of
Frost and Fire and Urza Assembles the Titans lose the tag; a selection on more than one chapter
comes again and keeps it (The Modern Age, G.F. Ifrit, Vault 21).

Ruled 2026-11-06 (Q5): A CONDITIONAL GAIN is both tags — "Guadagno condizionato = CA+Filter",
"Filter c'è sempre, ogni tanto c'è CA" — because the selection happens every time and the card only
sometimes, so the 09-27 exclusivity does not take this tag away. Two shapes: the top card into your
hand only if it is a kind, and MAY be binned or bottomed if not (Kellan, Territory Culler, Traveling
Botanist, Cabaretti Ascendancy, Sarinth Steelseeker, Ajani, Sleeper Agent, Bison Whistle, Bucolic
Ranch); and a scry or surveil every time with the card on a condition (Rumor Gatherer, Weatherlight
Compleated, Saheeli, Filigree Master, Sword of Once and Future, Palantír of Orthanc). Measured
before it was ruled: 12 reviewed cards, 3 with both tags (the named ones) and 9 CardAdvantage alone, the 9
handed back. A CERTAIN gain stays CardAdvantage alone (Mirror of Galadriel's and Serum Sovereign's
"Scry 1, then draw a card", 33 of 33 reviewed), and a top card that MUST go where it goes chooses
nothing (Bloodline Shaman, Garruk, Savage Herald). Overturns the 10-13 "solo CA" for Saheeli.

Ruled 2026-11-06 (Q6): ONLY YOUR OWN CARDS — "Fuori: solo le tue carte". A look at TARGET
OPPONENT'S or EACH OPPONENT'S top chooses their cards, so Cruel Fate, Sealed Fate and Precognition
lose the tag; TARGET PLAYER'S top stays, because you can point it at yourself as Forget does (Ashnod's Cylix,
Natural Selection, Portent, Elemental Augury). Overturns 09-27's "somebody else's top" and the 11-03
reading of an opponent's reveal.

Ruled 2026-11-06 (Q7): A SORCERER ROLE's scry is the card's — "Role = Filter come Equipment": the
Role's "whenever this creature attacks, scry 1" comes again on every attack, like Candlestick's
surveil (10 of 11 such Equipment tagged). Overturns 10-13: Unassuming Sage, Spellbook Vendor, Living
Lectern and Splashy Spellcaster carry the tag. Gylwain's Role, one chosen out of three, stays out.

Ruled 2026-11-06 (Q8): AN ABILITY PAID WITH THE CARD ITSELF is what the card is for — "Pagata con la
carta = Filter": a scry it sacrifices itself for (Grim Bauble, Found Footage, Cryptex, Surtland
Frostpyre, 4 of 4 by hand) and one it exiles itself out of the graveyard for (Survivor of Korlis).
Overturns 10-14.

Ruled 2026-11-06 (Q9): "DRAW, THEN DISCARD UNLESS" anywhere — "Ovunque, come la Q5": a loot when
the condition fails and a card when it holds, so both tags on any card whose ability gains when the
condition is met, read by rewriting the ability met and failed. The planeswalker exception of 10-13
is gone into it. Shoreline Looter, Wonderscape Sage, Chakra Meditation, Arm-Mounted Anchor and
Tainted Indulgence gain CardAdvantage, Winternight Stories and Rush of Inspiration this tag.
Waterbending Lesson's draw three, discard one is a card either way: CardAdvantage alone.

Ruled 2026-11-06 (Q9 bis, "Conta + rumore"): an ENTERS loot met at parity — Steamcore Scholar's and
Alpharael, Dreaming Acolyte's draw two, discard one, parity on a creature like Racers' Scoreboard
(10-26) — is no card, and is the loot made once: neither tag. Splitskin Doll's draw one, discard
one is the same and loses the tag too.

Ruled 2026-11-06 (Q12, "Niente: condizione esterna"): Tom Bombadil's dig for a Saga card stays
untagged. It comes again, but only when another card's last chapter resolves, and its Saga goes in
without a choice.

Read 2026-11-06, no question asked: a DISCARD THEN A DRAW FOR EACH CARD DISCARDED is a wheel and not
a card (Change of Fortune, Mishra's Command's mode), while a draw for each card ANOTHER player
discarded is (Syphon Mind). "Create THAT MANY Blood tokens" on every hit is Blood again and again
(Jaws, Relentless Predator, Olivia's Attendants). SEVERAL under a cap, off the top onto the
battlefield, on an ability that REPEATS keeps more than one and is CardAdvantage (Ayesha Tanaka,
Armorer); once, a cap is still this tag (United Battlefront, and a loyalty ultimate is once:
Ajani, Outland Chaperone). "Put UP TO TWO of them into your hand" keeps more than one (Shadow
Prophecy, CardAdvantage). Guild Feud's own half, "you do the same with the top three cards of your
library" every upkeep, is one chosen again, CardAdvantage by "Si ripete = CA" (11-03); its
opponent's half is theirs.

RULED 2026-11-10 under Q4 ("-Filter, Q4 regge"): Invasion of the Giants' Scry 2 is the one chapter
that selects, and chapter II's draw selects nothing by itself, so the Saga carries the rider and not
the tag. It was Filter by hand on 11-06 and is corrected, with no rule of its own.

RULED 2026-11-10 ("puliscono il mazzo ma poi la terra non è in uso"): a land the search EXILES
thins the library and is this tag, not Tutor — Mana Severance (Filter by hand), Trench Gorger, and
ONE land exiled too (Strata Scythe, the only card the new reading moves). Only for a land: one card
of another type exiled to be had later selects nothing (Hoarding Dragon, Distant Memories, Tutor).

RULED 2026-11-12, "Com'è, Odric -Filter": Blood made once stays a rider, however many tokens.
Odric, Blood-Cursed's "When Odric enters, create X Blood tokens", Filter by hand on 11-10, is
corrected and stays reviewed; the other 31 of the 32 reviewed Blood cards already followed the line
(17 Blood made again and again tagged, 14 made once untagged).

Ruled 2026-11-12 (F1, "Learn = Filter"): LEARN is this tag, the rummage it offers being a loot. Pop
Quiz, tagged by hand; the other 14 reviewed learn cards, untagged here (Divide by Zero, Cram Session,
Field Trip, Study Break, Dream Strix, Overgrown Arch …), handed back; Academic Dispute, Arcane
Subtraction, Enthusiastic Study, Eyetwitch, Poet's Quill and Sparring Regimen follow, unreviewed.
None of them is CardAdvantage, which would exclude it (2026-09-27). You Find the Villains' Lair's mode
NAMED "Learn Their Secrets" is not the keyword.

Read the same evening, not ruled: four cards tagged CardAdvantage and Filter by hand (Conspiracy
Theorist, Suspicious Stowaway, Kianne, Dean of Substance, Plargg, Dean of Chaos) keep both, because
the selection and the gain are separate abilities (Qiqirn Merchant, 2026-09-29). The answer to C4
(Tapping at the Window, CardAdvantage alone) is the same-ability case.

Ruled 2026-11-24 (Q1, overturning F1 of 2026-11-12): LEARN follows the rules of every selection with
no card in it — "Learn è Filter ma con le stesse regole. Se assieme ad altro no, se è su un
permanente solo se ripetuto. Pop Quiz fa solo quello, direi Filter." A spell that does nothing but
draw a card and learn (Pop Quiz) keeps the tag, and so does the ability paid with the card itself
(Overgrown Arch: "Pagata con la carta = Filter", 2026-11-06). A learn beside another effect — a
sentence, a dies or enters trigger, a modal spell — is a rider and loses it: the seven cards of the
session (Eyetwitch, Gnarled Professor, Igneous Inspiration, Poet's Quill, Retriever Phoenix, Rise of
Extus, Study Break) stay untagged, and the twelve reviewed ones the rule of 11-12 had reached
(Divide by Zero, Dream Strix, Sparring Regimen, Field Trip, Academic Dispute, Arcane Subtraction,
Cram Session, Enthusiastic Study, First Day of Class, Guiding Voice, Hunt for Specimens, Professor
of Symbology) go back to review. Measured: 19 reviewed cards lose the tag, no unreviewed card moves,
false positives 8 to 1. The existing rider test does not read it alone: Cram Session, Academic
Dispute and Arcane Subtraction earn no other tag, which made them "a spell that does nothing else",
so for learn the test asks whether any text remains once the keyword, its reminder and a bare "Draw
a card." are gone.

Ruled 2026-11-24 (Q2, "Secondo me la definizione 1 è corretta"): a reveal or an exile from the top
until a hit, the rest to the bottom, at ZERO net balance is this tag. What makes it level is the
permanent sacrificed to pay for it, whatever the card dug for: Audacious Reshapers, Dreamshaper
Shaman and Descendants' Fury are Filter by hand, so the Descendants' Fury reading (the creature type
of the sacrificed creature, 10-30) is generalised to "sacrifice a/an/another/one of … reveal cards …
until … onto the battlefield … the rest on the bottom", and Kethek, Crucible Goliath is REACHED
(+Filter, handed back). The kind may be chosen first (Abundant Harvest, a spell), and the dig may be
exiled and cast free as the replacement for a cycling draw (Unpredictable Cyclone). Yuna's Whistle
keeps the tag (the pump depends on the reveal), and Artificer Class stays Filter and Ramp (Q2 bis:
"In teoria sta carta la giochi anche per usare il potere 2", the level is what the card is for, even
once). NOT this tag, left to CardAdvantage (repeated gain at no cost): Spinner of Souls, Rohirrim
Chargers and House Cartographer, none of which says "sacrifice" before the dig (Tom Bombadil and
Aspiring Champion were left out here and ruled Filter later the same day, see the end). Of the 24 reviewed cards that say "no" in the
family only Kethek moves; Jalira, Master Polymorphist ("Sacrifice another creature: Reveal … a
nonlegendary creature card", unreviewed) follows the same rule.

Read 2026-11-24 (rows 3 and 7, no new ruling): Valakut Awakening "put any number of cards from your
hand on the bottom of your library, then draw that many cards plus one" is level with the spell
itself spent (the count of 2026-11-07, the put-back of Brainstorm), Filter by hand; Into the Fire's
second mode says the same words (Wipe by hand, 10-09) and is REACHED, +Filter. Waker of Waves
"Discard this card: Look at the top two cards … one into your hand and the other into your
graveyard" is paid with the card itself (Q8, 2026-11-06), -1 +1 and once: Filter and no longer
CardAdvantage, the repeat test now counting a discard of itself as a cost to itself; Visionary's
Dance, unreviewed, says the same and moves with it. Asked instead, and ruled the same day (A1,
below): Crypt Lurker and Stitched Assistant, Filter by hand on a sacrifice that draws, against the
same shape CardAdvantage and Filter (Chandra, Spark Hunter, Reckless Detective) or CardAdvantage
alone (Fell Stinger, Vulturous Aven).

Ruled 2026-11-24 (A1, "Filter"): a creature that ONCE (it enters, it exploits) sacrifices "a
creature", itself included, to draw ONE card is -1 +1, zero balance: Filter and no CardAdvantage.
Crypt Lurker ("you may sacrifice a creature or discard a creature card. If you do, draw a card"; the
discard is parity anyway) and Stitched Assistant ("when this creature exploits a creature, scry 1,
then draw a card") get the tag, both Filter by hand. The limit: two cards stay CardAdvantage (Fell
Stinger, Unscrupulous Contractor) and so does a sacrifice that can be paid again and again
(Soulreaper of Mogis, Gibbering Barricade, Spark Reaper, Kels, Thalia and The Gitrog Monster). No
other reviewed card moves.

Ruled 2026-11-24 (A3, "proposta accettata"): Tom Bombadil digs for a Saga whenever the final chapter
of a Saga you control resolves, and that Saga then leaves: one out, one in, zero balance, the
definition 1 of Q2 with the permanent paid. Filter, not CardAdvantage, REACHED (untagged by hand,
handed back). This replaces the reading of 2026-11-06 (Q12), which kept it untagged. The other three
digs that repeat at no cost (Spinner of Souls, House Cartographer, Rohirrim Chargers) are
CardAdvantage.

Ruled 2026-11-24 (A4, "Filter a entrambe"): the definition 1 of Q2 counts only the zero balance, so
where the rest of the revealed cards goes (exiled, shuffled, the bottom) does not matter, and the
permanent sacrificed may be the card itself. Sacred Guide ("{1}{W}, Sacrifice this creature: Reveal
… a white card. Put that card into your hand and exile all other cards", untagged by hand) and
Aspiring Champion ("sacrifice it. If you do, reveal … then shuffle the rest", Burn by hand, which it
keeps) are Filter, both REACHED and handed back. This overturns the note that kept Aspiring Champion
out because it shuffles, and the "may" clause of Q1 (2026-11-06) that kept it out because the
creature must go in. The rule reads "sacrifice a/an/another/one of/this creature/it … reveal cards …
until … onto the battlefield or into your hand".

Ruled 2026-11-28 (Q2, "Filter: evoke = spell"): an EVOKE creature is a spell. Cast for its evoke
cost it is sacrificed as it enters, so what its enters triggers do is what the card is for, like an
Adventure's spell (10-24). Wistfulness's "draw two cards, then discard a card" when {U}{U} was spent
keeps the tag beside its Disenchant: an exception to Q9 bis, where the same loot on an enters
trigger is the rider (Steamcore Scholar). Counted: 1 of 1 reviewed evoke creature selects as it
enters, and no unreviewed one.

Read 2026-11-28, from the sitting of 11-27/28 (reviewed: 715 of 720 found and 1 proposed wrongly
before, 720 and 1 after, that 1 the card handed back below). AN ADVENTURE'S SPELL FACE that only
selects is a spell that does nothing else, Opt ("l'avventura conta a sé", 2026-10-30): Bilbo
Baggins, Burglar's Take a Glance, "Scry 2.", Filter by hand, while its creature's enters draw is
another card's business. Young Blue Dragon's Sand Augury, "Scry 1, then draw a card.", untagged on
10-23 before both readings, is REACHED (+Filter, handed back). A DELAYED trigger fires once:
Charming Prince's flicker mode, back "at the beginning of the next end step", does not make its
enters Scry 2 come again, so the scry is the one-shot rider (untagged by hand).

Read the same day: Illuna, Apex of Wishes's "exile cards from the top of your library until you
exile a nonland permanent card. Put that card onto the battlefield or into your hand" is the Q1 dig
of 2026-11-06 said with exile, and its "whenever this creature mutates" comes again only for a
creature card cast onto it, one card in for each card out (Q2, 2026-11-24); the mutate dig that
puts ALL of X cards in chooses nothing (Auspicious Starrix, untagged). Aurora Awakener's dig until
X permanent cards, any number of them onto the battlefield as it enters, is several under a cap
once (United Battlefront, 2026-11-06). And the conditional gain of Q9 said with INSTEAD — a loot,
then "if …, instead draw three cards" — is both tags: Rix Maadi Reveler's spectacle (CardAdvantage
and Filter by hand) and The Destined Thief's full party (Filter alone on 10-26, before Q5: REACHED,
+CardAdvantage, handed back); Ceta Sanctuary, unreviewed, follows.

Read 2026-11-29: Balin, Loremaster's "Whenever Balin or another Dwarf you control enters, you may
discard your hand. Draw X cards, where X is the number of cards discarded this way" is the wheel of
2026-11-06 written with an X, on a trigger that comes back: Filter by hand and no card (2 of 2 with
Change of Fortune). A count tied to anything else stays a card: Narset, Jeskai Waymaster,
Smellerbee, Rebel Fighter, Jackdaw (9 of 9 reviewed CardAdvantage).

Read 2026-12-08 (R9 of the 2026-12-06 sitting): a card from your hand put on top of your library
as the COST of an activation selects nothing. Hidden Retreat's and Penance's "Put a card from your
hand on top of your library:" pay for a prevention (Protection alone by hand, 2 of 2), and the
put-back of Brainstorm and Dream Cache, which pays for a draw, is the only one read. Leashling,
unreviewed, loses the Filter it had from it.

Ruled 2026-12-06 (Q6, Q7 of that sitting), written 2026-12-08: Hermit Druid's basic land dug up to
the hand on "{G}, {T}:" and Oath of Druids' creature put in every upkeep are CardAdvantage, which
keeps Filter off them (the exclusivity of 2026-09-27; see CardAdvantage.md). Both named, both Filter
by hand before.

Confirmed 2026-12-08 ("A4 resta"): a dig paid with a sacrificed permanent stays at zero balance and
stays this tag, the A4 of 2026-11-24. The -Filter of 2026-12-07 on Aspiring Champion and
Descendants' Fury ("forma Oath, niente CA: creatura data per creatura") came from the CardAdvantage
question, where Oath of Druids lost Filter by becoming CardAdvantage, not because the dig chooses
nothing; Kethek, Crucible Goliath, Descendants' Fury's shape, is Filter by hand since 11-27. The two
cards get the tag back in the store and stay handed back. The code had never stopped proposing it.

Read 2026-12-08 (R16 of the 2026-12-06 sitting): Abundance's "If you would draw a card, you may
instead choose land or nonland and reveal … until you reveal a card of the chosen kind. Put that
card into your hand and put all other cards revealed this way on the bottom" is Abundant Harvest's
dig (2026-11-24) in place of every draw, Filter by hand (1 of 1); the rest may be "all other cards
revealed this way". Pavel Chekov, First Posting, unreviewed, says the same and is proposed with it.

Read 2026-12-12: the exchange with a CHOICE of how many cards go back, "Shuffle any number of cards
from your hand into your library, then draw that many cards" (Credit Voucher, Filter by hand, 1 of 1
reviewed; the card pays itself, as the wheel of Winds of Change and Whirlpool Drake already read).

Read 2026-12-12: "Reveal the top five cards of your library. An opponent chooses a creature card
from among them. Put that card onto the battlefield and the rest into your graveyard" (Animal
Magnetism, Filter by hand, 1 of 1 reviewed). The chooser is the opponent, which the definition does
not say; the card is read as the human tagged it, and Guided Passage's "an opponent chooses ... from
among them" (CardAdvantage alone) is not read.

Overturned 2026-12-13 (Q10, "perde Filter"): the pick made by the OPPONENT selects nothing for you,
as the definition says. Animal Magnetism loses Filter by name and the reading above is taken out of
the code.
