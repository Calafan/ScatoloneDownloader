# Filter

The rulings for `CardEffect.Filter` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

YOU choose which cards you will have without having more of them: you see more cards than you keep
(one at most), or you hand back as many as you take (2026-11-06). Brainstorm is the card. It counts
when the selection is what the card is FOR — a spell or a spell's mode, an ability that comes again,
a land, an ability paid with the card itself — and not when it is made once beside something else.
An ability that leaves you with more cards than it took is CardAdvantage instead, unless the gain
comes only sometimes, which is both. The cards and the choice are yours: a pick made by an opponent
selects nothing for you (2026-12-13).

## The shapes

- LOOK AT N AND TAKE ONE — scry, surveil, look at the top three and keep one — and HAND BACK WHAT
  YOU DREW — discard two and draw two, every rummage ("you may discard a card. If you do, draw a
  card") (2026-09-19). Scroll Rack and Horrid Shadowspinner hand back as many as they take
  (2026-09-27).
- SCRY and SURVEIL in every printed form: "scry X", "surveil X", and "scries" or "surveils" when the
  subject is a player. The count is required, so that "whenever you scry or surveil", a trigger that
  watches one happen, stays out (2026-09-19).
- A CLASH is a scry 1 of your own top card: on an ability that repeats it is this tag (Sentry Oak,
  Springjack Knight, and Marvo, Deep Operative beside the card a won clash draws); made once it is
  the rider (Woodland Guidance) (2026-12-20).
- EMPOWER JACE N: the Jace token it makes exists to "[-1]: Surveil 1" and "[-3]: Draw a card", so
  the keyword filters by itself. The token is a planeswalker and earns nothing from Tokens
  (2026-09-19).
- HIDEAWAY looks at four and exiles one you may play later (Clive's Hideaway) (2026-09-20).
- EXPLORE is a land into your hand, or a counter and the choice to bin the top card (Subterranean
  Schooner); an explore made X times is a look at X (Jadelight Spelunker) (2026-10-14). A payoff
  that watches others explore selects nothing (Wildgrowth Walker).
- BLOOD and MAP tokens made again and again are a rummage and a look: Blood on every hit, "that
  many" included (Jaws, Relentless Predator, Olivia's Attendants), a Map on every attack (Sentinel
  of the Nameless City). Made once they are a rider, however many tokens (Odric, Blood-Cursed), the
  line 31 of the 32 reviewed Blood cards already followed (2026-11-12). Blood is a rummage and never
  CardAdvantage (Moonstone Eulogist).
- A WHEEL of your own hand, a draw for each card discarded, hands back as many as it takes: Change
  of Fortune, Mishra's Command's mode, Winds of Change, Decaying Time Loop, Path of the Pyromancer,
  "discard all the cards in your hand. If you do, draw that many" on a trigger (Forgotten Creation,
  Book Devourer; 2026-12-23), and Balin, Loremaster's "Draw X cards, where X is the number of cards
  discarded this way" on a trigger that comes back, and Borrowed Knowledge's mode (2026-11-29). A
  draw counted on anything else is a card (Narset, Jeskai Waymaster, Jackdaw: 9 of 9 reviewed
  CardAdvantage), and so is a draw for the cards ANOTHER player discarded (Syphon Mind).
- An EXCHANGE with the hand at a level count: Valakut Awakening's "put any number of cards from your
  hand on the bottom of your library, then draw that many cards plus one", the spell itself spent,
  and Into the Fire's mode with the same words (2026-11-24); Credit Voucher's "Shuffle any number of
  cards from your hand into your library, then draw that many cards", the card paying itself
  (2026-12-12).
- The PUT-BACK that pays for a draw (Brainstorm, Dream Cache) is the only card from the hand put on
  top that is read. One put there as the COST of an activation selects nothing: Hidden Retreat and
  Penance pay for a prevention (Protection alone, 2 of 2 reviewed), and Leashling is not this tag
  (2026-12-08). Nor is the one card put back after drawing the whole library (Enter the Infinite,
  CardAdvantage; 2026-12-23).
- A LOOT SPREAD OVER TWO TRIGGERS, neither of which can see the other (Teferi's Imp discards as it
  phases out and draws as it phases in), and a loot bullet on every attack (Pip-Boy 3000, Oracle of
  Tragedy) (2026-10-27).
- A DISCARD COST that names its card by a word, one card for one, is a loot (Chandra's Regulator's
  "Discard a Mountain card or a red card: Draw a card"); only one card is read, so Sphinx of the
  Chimes' two for four is not (2026-10-24).
- A LAND THE SEARCH EXILES thins the library and chooses what you draw: Foresight, Mana Severance,
  Trench Gorger, and one land exiled too (Strata Scythe) (2026-11-10). Only for a land: a card of
  another type exiled to be had later is Tutor (Hoarding Dragon, Distant Memories).
- LEARN, whose rummage is a loot, follows the rules of every selection with no card in it
  (2026-11-24): a spell that only draws and learns (Pop Quiz) and an ability paid with the card
  itself (Overgrown Arch) keep the tag; beside anything else it is the rider.

## Parity and CardAdvantage

- The border is the count CardAdvantage is decided by: the card costs one, every card it charges
  from the hand one more, every card it gains is one back. A choice at zero is this tag, above zero
  CardAdvantage (2026-11-07). A count that cannot be read stays at parity, and the card stays here
  (2026-09-19).
- A discard charged as an ADDITIONAL COST beside a draw of two is level: Grab the Prize, Laughing
  Mad, Sazacap's Brew (2026-09-22).
- A repeating ability that discards one and draws two nets one each time and is CardAdvantage
  (Niambi, Esteemed Speaker); Pumpkin Bombs discards two for three and gives itself away, and
  Krovikan Sorcerer draws two and discards one of them, both level (2026-11-07).
- A sacrifice that pays for one card ONCE is minus one, plus one: a creature that, as it enters or
  exploits, sacrifices "a creature", itself included, to draw one (Crypt Lurker, Stitched
  Assistant). Two cards drawn stay CardAdvantage (Fell Stinger, Unscrupulous Contractor), and so
  does a sacrifice that can be paid again and again (Soulreaper of Mogis, Gibbering Barricade, Spark
  Reaper, Kels, Thalia and The Gitrog Monster) (2026-11-24).
- A CERTAIN gain on the same ability is CardAdvantage ALONE: there the two tags are exclusive
  (2026-09-27). Casting of Bones, Browse, Plan the Heist and every loot that comes out ahead; a scry
  in front of the draw (Mirror of Galadriel's and Serum Sovereign's "Scry 1, then draw a card", 33
  of 33 reviewed); Waterbending Lesson's draw three and discard one, a card either way.
- A gain that depends on a CONDITION is BOTH tags, because the selection happens every time and the
  card only sometimes (2026-11-06): the top card into your hand only if it is a kind, and binned or
  bottomed by choice if not (Kellan, Daring Traveler, Territory Culler, Traveling Botanist,
  Cabaretti Ascendancy, Sarinth Steelseeker, Ajani, Sleeper Agent, Bison Whistle, Bucolic Ranch); a
  scry or surveil every time with the card on a condition (Rumor Gatherer, Weatherlight Compleated,
  Saheeli, Filigree Master, Sword of Once and Future, Palantír of Orthanc). A top card that MUST go
  where it goes chooses nothing (Bloodline Shaman, Garruk, Savage Herald).
- "DRAW, THEN DISCARD UNLESS", anywhere, a planeswalker's included, is a loot when the condition
  fails and a card when it holds: both tags, read by rewriting the ability met and failed (Shoreline
  Looter, Wonderscape Sage, Chakra Meditation, Arm-Mounted Anchor, Tainted Indulgence, Kaito
  Shizuki, Tezzeret, Betrayer of Flesh, Winternight Stories, Rush of Inspiration) (2026-11-06). So
  is a loot that draws three INSTEAD under a condition (Rix Maadi Reveler, The Destined Thief, Ceta
  Sanctuary; 2026-11-28), and a choice between paying a permanent or a card (Highway Robbery,
  Chandra, Spark Hunter, Reckless Detective; 2026-11-07), and the spell that loots level as printed
  and a card ahead when its condition is met (Compulsive Research, Careful Consideration;
  2026-12-24), and the loyalty rummage that draws one more for the right type discarded (Lord
  Windgrace, Lukka, Wayward Bonder; 2026-12-25).
- A selection and a gain on SEPARATE abilities are both tags: a repeatable loot beside a draw
  (Qiqirn Merchant's loot beside its sacrifice for three, Dimir Strandcatcher, Veronica, Dissident
  Scribe, Glarb, Calamity's Augur, Arcade Gannon, Conspiracy Theorist, Suspicious Stowaway, Kianne,
  Dean of Substance, Plargg, Dean of Chaos), a hideaway beside a draw (Wiretapping). ONE ability
  that looks and keeps more than one is CardAdvantage alone (Tapping at the Window) (2026-11-24).
  So are a selection and a gain on separate MODES of a spell, each an effect of its own: Borrowed
  Knowledge's wheel beside its draw counted on an opponent's hand (2026-12-20).

## What the card is for

- THE RIDER is a selection with NO CARD in it — scry, surveil, loot, rummage, connive, explore,
  learn — made ONCE beside what the card is for, and it is not this tag (2026-12-20): a creature's
  or an artifact's enters trigger, at any count (Kiora, the Rising Tide's draw two and discard two;
  Nantuko Cultivator's lands discarded for as many cards; Merfolk Traders, Owl Familiar, Revel
  Ruiner, Echo Inspector, Merfolk Branchwalker); a noncreature's enters scry (Candy Trail, Invasion
  of Pyrulea, Lembas: 1 of 6 such reviewed cards was tagged); a spell's sentence beside its effect
  (Refute, Deny Entry, Broadside Barrage, Transpose); a connive beside a bounced spell (Obscura
  Interceptor) or handed out by a spell's convoke (Lethal Scheme). An enters loot at parity draws no
  card either, so it is neither tag (Steamcore Scholar, Alpharael, Dreaming Acolyte, Splitskin
  Doll). The same with the draw first, "you may draw a card. If you do, discard a card", as the
  creature enters or dies (Lamplighter of Selhoff, Salvage Drone), behind an ability word (Shipwreck
  Looter), and for each player on your team (Azra Bladeseeker) (2026-12-25).
- It is this tag when the selection is what the card DOES: a spell that selects and does nothing
  else (Opt), and a spell's MODE, which is an effect of its own (Kozilek's Command's "scries X, then
  draws a card", Treva's Charm's loot) (2026-09-27); an Adventure's spell face (Tempest Hart's Scan
  the Clouds, Bilbo Baggins, Burglar's Take a Glance, Young Blue Dragon's Sand Augury) and an EVOKE
  creature, cast as a spell and sacrificed as it enters (Wistfulness's loot) (2026-11-28).
- It is this tag when the selection COMES AGAIN: valiant (Veteran Guardmouse), every attack
  (Clandestine Meddler), two events on one trigger (Oracle of Tragedy's "enters or dies"), an
  activation or a graveyard ability (Oracle of Dust, Merfolk Pupil), a connive or a scry handed over
  in quotes (Copycrook, Security Bypass, Sparkshaper Visionary), and a Sorcerer Role's scry on every
  attack, like an Equipment's (Unassuming Sage, Spellbook Vendor, Living Lectern, Splashy
  Spellcaster; 10 of 11 such Equipment tagged) (2026-11-06). Gylwain's Role, one chosen out of
  three, stays out. X targets that each connive are X loots (Change of Plans), and "up to one
  target" is still once (Trickster's Stratagem) (2026-11-05).
- It is this tag when the ability is PAID WITH THE CARD ITSELF: a scry it sacrifices itself for
  (Grim Bauble, Found Footage, Surtland Frostpyre, Aang's Iceberg), one it exiles itself out of the
  graveyard for (Survivor of Korlis), and a look it discards itself for, which is then no longer
  CardAdvantage (Waker of Waves, Visionary's Dance) (2026-11-24).
- A SAGA's single chapter that selects is the rider (Urza Assembles the Titans, Invasion of the
  Giants, Founding of Omashu); a selection on more than one chapter comes again (The Modern Age,
  G.F. Ifrit, Vault 21) (2026-11-10).
- A DELAYED trigger fires once: Charming Prince's flicker, back "at the beginning of the next end
  step", does not make its enters scry come again (2026-11-28).
- LEARN beside another effect is the rider, even when that effect earns no tag of its own (Cram
  Session's life, Academic Dispute's block): Igneous Inspiration, Rise of Extus, Divide by Zero,
  Eyetwitch, Dream Strix, Gnarled Professor, Poet's Quill, Retriever Phoenix (2026-11-24).
- ONE CARD TAKEN out of several is what the card does, so it is this tag even once: a look at N that
  keeps one, a dig until a type (11 of 11 reviewed creatures with such an enters trigger carried
  it): Hei Bai, Forest Guardian's Shrine, Anzrag's Rampage's creature card, Sidequest: Catch a
  Fish's upkeep look, Reviving Vapors, and Tainted Pact's top card offered again until you keep one
  (2026-11-06).

## Off the library

- MILL OR REVEAL A FEW AND KEEP ONE (2026-10-24): "from among the milled cards" (Seed of Hope, Wrenn
  and Realmbreaker's −2), chosen from among the revealed (Green Sun's Twilight), a milled card into
  your hand (Terra, Magical Adept), a creature card milled and returned (Monster Manual's Zoological
  Study). Keeping ALL of a kind is a card (Marina Vendrell).
- ONE CARD CHOSEN off the top ONTO THE BATTLEFIELD or CAST is selection (2026-11-03): looked at
  (United Battlefront, Discover the Impossible's exiled card), milled (Summons of Saruman, Bramble
  Familiar, Vastlands Scavenger's Bind to Life), revealed (Knickknack Ouphe, and Smelting Vat
  without a "may"). Not a RANDOM card (Getaway Barrel), nor ALL of a kind (Animist's Awakening,
  Auspicious Starrix).
- A card put into play AS ITSELF is a choice; CLOAK and MANIFEST DREAD give a body and not the card
  picked (Curator Beastie, Hide in Plain Sight, Tokens alone) (2026-09-20).
- SEVERAL UNDER A CAP off the top onto the battlefield once is still this tag (United Battlefront's
  "up to two", Aurora Awakener, and a loyalty ultimate, which is once: Ajani, Outland Chaperone); on
  an ability that repeats it is CardAdvantage (Ayesha Tanaka, Armorer) (2026-11-06). A mana value
  cap on each card is a cap (Knickknack Ouphe, Kamahl's Druidic Vow, Genesis Wave). Into the hand,
  "up to two" is CardAdvantage (Shadow Prophecy), and so is more than one card onto the battlefield
  without a cap (Gilgamesh, Master-at-Arms, Doors of Durin; 2026-11-03).
- ONE CARD CHOSEN BY AN ABILITY THAT REPEATS is CardAdvantage, which keeps it out of this tag
  (2026-11-03): Browse, Owlbear Cub, Web of Life and Destiny, Armored Skyhunter, Kinnan, Mole
  Module, Guild Feud's "you do the same" every upkeep, and an enters trigger fired twice by
  offspring (Thundertrap Trainer). EXILE SEVERAL AND PLAY ONE is this tag once (Riverwheel Sweep,
  Heroes' Hangout, Case of the Burning Masks) and CardAdvantage when it repeats (2026-11-28). So is
  a LOOK WITH ONE CARD CAST FREE that repeats (Velomachus Lorehold, Svella, Ice Shaper, Kiora,
  Sovereign of the Deep, Perception Bobblehead, Aetherworks Marvel; 2026-12-20).
- A DIG UNTIL A CARD TYPE made once, its card to hand and the rest to the bottom, is this tag
  (Yuna's Whistle, and Artificer Class's level 2, which is what the card is for beside its Ramp)
  (2026-11-24). The same dig made again at no cost is CardAdvantage (Vivien, Nature's Avenger,
  Spinner of Souls, Rohirrim Chargers, House Cartographer, Hermit Druid's land, Oath of Druids'
  creature) (2026-12-12).
- A DIG AT ZERO BALANCE, a reveal or an exile from the top until a hit paid for with a sacrificed
  permanent, is this tag whatever the card dug for, wherever the rest go, and with the card itself
  as the permanent (2026-12-08): Audacious Reshapers, Dreamshaper Shaman, Descendants' Fury's
  creature sharing a type with the one sacrificed, Kethek, Crucible Goliath, Jalira, Master
  Polymorphist, Sacred Guide, Aspiring Champion. Also at zero: the kind chosen first (Abundant
  Harvest), the dig in place of every draw (Abundance, Pavel Chekov, First Posting), the dig cast
  free in place of a cycling draw (Unpredictable Cyclone), a mutate dig with one card in for each
  card out (Illuna, Apex of Wishes; 2026-11-28), and Tom Bombadil's Saga for the Saga that has just
  left (2026-11-24). An ARTIFACT's polymorph is this dig too, its controller sacrificing the
  target, which is almost always yours (Shape Anew); a creature's polymorph stays Removal
  (Polymorph, Proteus Staff, Transmogrify) (2026-12-20).
- A REPLACEMENT draw adds nothing; the card is tagged for what it swaps the draw for (Aladdin's
  Lamp; 2026-09-21).

## Lands

- A LAND that scries or surveils keeps the tag: it is how the dual lands that select are told apart
  (2026-09-27).
- A LAND TAKEN is the land rail, not a choice of the cards you will have (2026-10-16): off the top
  onto the battlefield it is Ramp (Famished Worldsire, Ignis Scientia, Shigeki, Jukai Visionary),
  kept out of a mill or a reveal it is ManaFixing (Ainok Wayfarer, Ostrich-Horse, Town Greeter,
  Patient Naturalist). A line that takes a land if there is one and a CARD if not still selects
  (Planar Genesis; 2026-09-20).

## Whose cards

- ONLY YOUR OWN CARDS (2026-11-06): a look at TARGET OPPONENT'S or EACH OPPONENT'S top chooses their
  cards (Cruel Fate, Sealed Fate, Precognition). TARGET PLAYER'S top stays, because you can point it
  at yourself (Ashnod's Cylix, Natural Selection, Portent, Elemental Augury). Looking alone is not
  (Orcish Spy).
- THE PICK is yours: one made by an opponent selects nothing for you (Animal Magnetism; Guided
  Passage is CardAdvantage alone) (2026-12-13).
- SOMEBODY ELSE'S LOOT is theirs (2026-10-24): "each opponent discards a card and you draw a card"
  is Discard and CardAdvantage (Jecht, Reluctant Guardian), and the loot or the wheel of "that
  player" after it is dealt damage is theirs (Memory Worm, Balor, Shocker). "Target player" and
  "each player" keep the tag, because you can be the one (Forget, Flux; Mog, Moogle Warrior's loot
  for each player at every end step of yours; 2026-12-25).

## Other borders

- A card paid as a COST to do something else is the price, not the selection: cycling, madness,
  blitz (2026-09-19).
- A trigger ON A DISCARD that draws or impulses is CardAdvantage (Inti, Seneschal of the Sun,
  Monument to Endurance; 2026-10-13).
- A scry only a TRIBE's spell pays out is not this tag (Lapis Orb of Dragonkind; 2026-10-24).
