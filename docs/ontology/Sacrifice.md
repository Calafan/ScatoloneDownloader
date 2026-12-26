# Sacrifice

The rulings for `CardEffect.Sacrifice` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A place where you put YOUR OWN creatures or artifacts AGAIN AND AGAIN, at a rhythm the opponent does
not set: a cost in front of a colon, a trigger of yours that repeats (an attack, your upkeep or end
step, a spell you cast), or a card you cast again for it (2026-11-10). Ashnod's Altar is the card,
"Sacrifice a creature: Add {C}{C}." It is the half of the combo that makes a stolen creature worth
taking, read next to Steal. Out, each with its why below: a sacrifice made once; an edict; a land,
an enchantment, a creature type or the artifact token of a resource as the fuel; a price for damage
or lost life.

## The fuel

- A creature, an artifact, or anything named as a permanent: Atog and Infernal Tribute are Ashnod's
  Altar with different fuel, and so are Orcish Mechanics, The Gold Saucer and Gluttonous Troll's
  "Sacrifice another nonland permanent" (2026-09-25).
- Any count: "two", "X", "one or more" (Radiant Lotus), "any number", and "UP TO three permanents"
  (Baba Lysaga, Night Witch; 2026-11-06).
- Not a LAND: "sacrifice a land" is Harrow paying for a fetch, never an engine (Zuran Orb). Measured
  when the definition was set, 0 of 99 reviewed cards fed lands were tagged (2026-11-10). The card
  itself thrown in with the lands changes nothing, "Sacrifice two lands and this artifact"
  (Sandstone Deadfall; 2026-12-23).
- Not an ENCHANTMENT: 0 of 29 reviewed (2026-11-10).
- Not the artifact TOKEN of a resource, a Clue, a Food, a Blood, a Treasure: the card cashes the
  currency it made, not the board a Steal fills (Sophia, Dogged Detective; Feasting Troll King). 0
  of 30 reviewed cards so written were tagged (2026-11-10).
- Not an Aura "attached to this creature" (Faunsbane Troll; 2026-10-15).

## Tribes

- Fuel LIMITED to a creature TYPE is out, by the tribal rulings that hold across every tag:
  "Sacrifice a Goblin:" is no place for whatever you steal (Goblin Sledder, Mogg Raider, Siege-Gang
  Lieutenant, Kykar, Wind's Fury, Thalia's Geistcaller). The 38 reviewed cards so written were all
  untagged when it was ruled (2026-12-13).
- The same fuel is out when the card writes "creature" after the type: "Sacrifice a Goblin
  creature:" (Airdrop Condor), "a Cleric creature" (Starlit Sanctum), "an Atog creature" (Atogatog),
  "another Warrior creature" (Blood-Chin Fanatic). A type is a capitalised word before "creature";
  "an artifact creature", "a nontoken creature", a colour, "an untapped creature" and "another
  legendary creature" stay fuel (2026-12-13).
- A "non-Type" creature is not limited to a type, and a hyphenated qualifier is one word: Dreadfeast
  Demon's and Promise of Aclazotz's end-step "sacrifice a non-Demon creature", Archdemon of Unx's
  upkeep "a non-Zombie creature", Ooze Garden's "a non-Ooze creature", Extricator of Sin's "a
  non-Eldrazi creature" (2026-11-12).

## What repeats

- A COST in front of a colon, whatever it buys (Ashnod's Altar, Goblin Bombardment, Viscera Seer),
  including one usable only in your upkeep (Marjhan, Ebon Praetor) (2026-09-25).
- An activated ability whose EFFECT sacrifices, "{B}, {T}: … then sacrifice an artifact or creature"
  (Joo Dee, One of Many), a LOYALTY ability (Chandra, Spark Hunter; Sarkhan the Mad's "Target
  creature's controller sacrifices it, then that player creates a 5/5", aimed at one of yours;
  2026-12-25) and an EQUIP cost (Dissection Tools) (2026-09-25).
- A TRIGGER of yours that sacrifices every time it fires, optional or forced: on an attack (Kylox's
  "whenever Kylox attacks, sacrifice any number"; 33 of 37 reviewed sacrifices on an attack are
  tagged, the four untagged are edicts), in your upkeep (Lord of the Pit, Yawgmoth Demon, Redcap
  Gutter-Dweller's "you may sacrifice"), at your end step (Ziatora, the Incinerator; Kethek,
  Crucible Goliath; Braids, Arisen Nightmare), at the beginning of combat (Sokenzan Smelter), in
  your first main phase (Cabal Therapist) (2026-11-10). A forced upkeep sacrifice counts: it comes
  every turn whatever the opponent does, and a creature stolen for a turn can be fed there.
- One of your creatures that has just dealt combat damage, every time it happens, "you may sacrifice
  one of them" (Descendants' Fury; 2026-10-30).
- The trigger's own condition is not the sacrifice: "whenever you sacrifice a creature, draw" is a
  payoff, and the sacrifice has to follow the comma (2026-09-25).
- A card CAST AGAIN for it: buyback on an additional cost (Worthy Cause), "cast … by sacrificing"
  (Wickerfolk Indomitable, Into the Pit) (2026-09-25).
- A sacrificing keyword HANDED ON comes round again: exploit given to every other legendary creature
  (Colonel Autumn), casualty to the first spell of each turn (Anhelo, the Painter) (2026-09-25).
- Destroying or exiling your OWN permanent at will is the same outlet by another verb: Despotic
  Scepter's "{T}: Destroy target permanent you own", Rats of Rath, City of Shadows' "{T}, Exile a
  creature you control:", Staff of Compleation (2026-09-25). Not an Aura attached to your creature,
  which saves it (Miracle Worker), and not the price of a harness, paid once (The Soul Stone).

## Made once

- A sacrifice made ONCE is no outlet, however it is worded (2026-09-25): as the card enters, "you
  may sacrifice another creature" (Boilerbilges Ripper); a spell's "sacrifice a creature. If you do"
  (Tip the Scales); an additional cost to cast, 1 of 52 reviewed tagged when the definition was set
  (Worthy Cause, cast again by buyback); kicker, "rather than pay", exploit, casualty, devour,
  bargain and emerge; "any number" sacrificed once (Angelic Aberration).
- A cost whose effect TRANSFORMS the card is paid once, the ability gone after it: Ecstatic
  Awakener's "{2}{B}, Sacrifice another creature: Draw a card, then transform this creature", Pious
  Evangel (2026-11-10). Not one that transforms only after three sacrifices (Hostile Hostel).
  Counted broad, a cost whose effect transforms, sacrifices, exiles or returns the card itself: no
  other card.

## Whose sacrifice

- Not an EDICT, which empties somebody else's board and is Removal's business: 0 of 28 reviewed
  cards where "each player sacrifices" were tagged (2026-11-10). Inside a trigger the sacrifice must
  be yours (Grave Pact's "each other player sacrifices", Tomb Blade's "unless they sacrifice").
- An edict BESIDE a sacrifice of yours takes nothing away: the cost in front of the colon that buys
  it is still an outlet (Priest of Forgotten Gods, Eradicator Valkyrie, Baron Vladimir Harkonnen),
  and so is your own upkeep sacrifice (Greater Harvester) (2026-12-25).
- An opponent's reply to YOUR sacrifice is no edict: Braids, Arisen Nightmare's end-step sacrifice
  whose "if you do, each opponent may sacrifice a permanent of their choice that shares a card type
  with it" empties nobody's board (2026-11-06). An opponent's "may sacrifice" with no sacrifice of
  yours before it stays an edict (Fandaniel, Osseous Sticktwister, Rakdos, Braids's Frightful
  Return; 0 of 4 reviewed tagged).

## A price

- A trigger the OPPONENT fires is a price the card makes you pay, not an outlet: "whenever you lose
  life, sacrifice" (Oath of Lim-Dûl, Lich's Tomb), and damage is the same price (Phyrexian Negator,
  Phyrexian Totem, Lich's "whenever … is dealt damage, sacrifice that many") (2026-09-25). An upkeep
  still counts: it comes every turn whatever the opponent does.

## Measured and rejected

Recorded so that they are not measured again.

- Sacrifice only at will, which takes out the forced upkeep sacrifice (Lord of the Pit and 13
  unreviewed demons), and then no upkeep trigger at all (Redcap Gutter-Dweller): the end step
  (Ziatora, Kethek, Braids, 8 reviewed), the beginning of combat (Sokenzan Smelter) and the first
  main phase (Cabal Therapist) have the same shape, all tagged by hand, and a creature stolen for a
  turn can still be fed there (2026-11-10).
