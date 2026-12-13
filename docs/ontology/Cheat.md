# Cheat

The rulings for `CardEffect.Cheat` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The mana cost of a card the player CHOSE is skipped (2026-11-03): a NONLAND permanent put onto the
battlefield out of your HAND (Sneak Attack, Elvish Piper, Show and Tell) or SEARCHED out of a
library (Natural Order), or a spell cast under a STANDING permission or a real alternative cost
(Omniscience, Dream Halls, Leyline of Mutation). Tooth and Nail is the card. Out, each with its why
below: anything off the TOP of a library; anything under a cap of any kind; a cheat only a creature
type can use; a creature sent back to the hand; a graveyard, which is Reanimate; a land, which is
Ramp.

## Out of the hand

- Any nonland permanent card put from your hand onto the battlefield, by an ability or a spell, one
  or "any number of" (Quicksilver Amulet; Ghalta, Stampede Tyrant; Ugin, the Spirit Dragon's −10),
  and when every player may, you among them (Show and Tell, Hypergenesis; Braids, Conjurer Adept's
  "at the beginning of each player's upkeep, that player may put") (2026-11-05).
- A noun list that ends in a land, the land being Ramp's (Court of Bounty's "a creature or land
  card"; 2026-10-25).
- A card CHOSEN from the hand and cast free (Great Intelligence's Plan, The Seventh Doctor), and the
  card a loot discarded, cast free (Malcolm, Alluring Scoundrel) (2026-10-16).
- SUSPEND granted to a card from your hand, cast free when its time counters run out (The Eleventh
  Doctor; Alaundo the Seer's suspend spelled out with time counters; 2026-10-25). Not suspend
  granted to the card itself (Rory Williams) or to the spell just cast and paid for (Taigam; Gandalf
  of the Secret Fire's "spell from your hand"; 2026-11-03).
- An OPPONENT putting a card from their own hand is not this tag (Wumpus Aberration; Divine Gambit's
  "That player may put a permanent card from their hand"; Hunted Wumpus's "each other player may put
  a creature card", Charmed Griffin's "artifact or enchantment"; 2026-12-12).

## Searched out of a library

- A creature or artifact card SEARCHED out of your library and put onto the battlefield (Natural
  Order; Tinker, Natural Order for artifacts; 2026-12-12). Only when the spell's own line is the
  search: the same words after a cost are Tutor alone (Vexing Puzzlebox, Dyfed, Templar Knight,
  Transmutation Font; 4 of 4 reviewed).
- A creature card searched out of an OPPONENT's library and put onto the battlefield under your
  control, the card chosen and its cost skipped as Natural Order's (Inevitable Betrayal, Bribery;
  2026-11-08).
- Tooth and Nail is Tutor and Cheat and not CardAdvantage: two creatures tutored to the hand are
  Tutor, two put from the hand are this tag (2026-11-03).
- A search for a copy of a creature already on the battlefield is Tutor alone (March of Burgeoning
  Life, Bifurcate, Mask of the Mimic; 2026-10-25).

## Free casts and alternative costs

- A STANDING permission to cast your spells without paying (Omniscience; One with the Multiverse's
  spell from your hand; Jin-Gitaxias's The Great Synthesis) (2026-11-03).
- ANOTHER spell's cost paid otherwise, out of the hand (Dream Halls, Cramped Vents; Anrakyr the
  Traveller's artifact spell paid with life; Marshland Bloodcaster) (2026-11-03).
- A real FIXED alternative cost for the spells the player chooses: Leyline of Mutation's, Fist of
  Suns' and Jodah's five colours, Nissa, Worldsoul Speaker's eight energy, Conspiracy Unraveler's
  collect evidence 10, Darksteel Monolith's colorless spell from the hand, Demon of Fate's Design's
  enchantment spell paid with life (2026-11-03).
- Out: a {0} permission over spells cast from EXILE (Charred Foyer, Tlincalli Hunter; 2026-11-03); a
  card casting ITSELF that way (Squee, Worldheart Phoenix) and a copy (Arcane Bombardment, Blue
  Mage's Cane) (2026-10-25); a pile the card filled itself (Forger's Foundry, Goliath Daydreamer,
  Tasha, the Witch Queen; 2026-10-16); the whole mana value paid another way (Hama, the
  Bloodbender's waterbending {X}, Mill alone by hand; 2026-11-10).

## Off the top

- Nothing that comes off the TOP of a library is this tag, yours or an opponent's, whatever happens
  to it (2026-11-03): cast free once or again and again (Caves of Chaos Adventurer, Gríma, Saruman's
  Footman, Sarevok's Tome); a pile cast free under an X cap or none (Kotis, the Fangkeeper,
  Villainous Wealth, Etali, Primal Conqueror, Dance with Calamity); paid otherwise (Xander's Pact,
  Bismuth Mindrender, Bolas's Citadel, Eye of Duskmantle's surveilled cards); revealed until a type
  and put onto the battlefield (Aspiring Champion, Atla Palani, Polymorph, Oath of Druids); looked
  at, revealed or milled and one chosen (Aetherworks Marvel, Ojer Kaslem, Owlbear Cub, Vorinclex,
  Kinnan, Bonder Prodigy, Djeru and Hazoret, Perception Bobblehead); suspended (Sibylline
  Soothsayer, The Parting of the Ways); an opponent's top card played (Fishing Gear, Curse of
  Unbinding). They are CardAdvantage or Filter, by those tags' own rules.
- A creature off the top put for one turn is not this tag either: Killer Instinct is Burn alone, the
  sacrifice leaving no card for CardAdvantage (2026-11-03).

## Caps

EVERY cap keeps a card out, whatever sets it (2026-12-13).

- A FIXED cap: Aluren's 3, Marvo's 8 out of the hand, Primal Prayers' 3, Emergency Powers, Origin of
  Iron Man, Nick Fury, Spymaster (2026-11-03).
- A LESSER or "less than" cap (Arni Metalbrow, Kodama of the East Tree's "equal or lesser";
  2026-10-25).
- A cap the BOARD sets: the damage dealt (Covert Technician, Broodcaller Scourge), the lands you
  control (Anticausal Vestige), a creature's power (Minn, Wily Illusionist, Paladin Elizabeth
  Taggerdy), the counters in an X or an "equal to" (Jhoira, Ageless Innovator, Aether Vial), the
  attackers (Kinscaer Sentry) (2026-11-03).
- An X the player PAYS or CHOOSES: a capped tutor is Tutor alone (Green Sun's Zenith, Chord of
  Calling, Nature's Rhythm, Rocco, Protean Hulk's total, Woodland Bellower's 3; 2026-11-03), and so
  is a creature card "with mana value X" from the hand, X the counters removed or the mana paid
  (Mercadian Lift, Metathran Aerostat), or a {0} cost for a spell of mana value X or less (As
  Foretold) (2026-12-13).
- A cap on something other than the mana value: Shadowfax, Lord of Horses's "creature card with
  lesser power", Meek Attack's "total power and toughness 5 or less" (2026-12-13).

## Tribes

- A cheat only a creature TYPE can use is not this tag (2026-10-15): a type card or spell (Goblin
  Wizard, Dracogenesis, Kaalia of the Vast), a creature card sharing a type with another creature
  (Call to the Kindred; Descendants' Fury's dig, Filter and Sacrifice), one behind a tribal trigger
  (Kiora, Sovereign of the Deep), and one behind a cost only OTHER members of the type pay
  (Shadow-Rite Priest's "sacrifice another Cleric"). A list of creature types is a tribe (Dr.
  Eggman's "a Construct, Robot, or Vehicle card"; 2026-11-03).
- Not a tribe: a type CHOSEN as the card enters, which is any creature (Belbe's Portal; 2026-10-30);
  a tribal trigger the card fires ITSELF (The Ur-Dragon; 2026-10-15); an exclusion ("non-Human"), an
  Aura or an Equipment card (2026-10-15); "a noncreature or Robot spell from your hand", since every
  noncreature spell is in it (Vision, Spectral Synthezoid; 2026-12-12).

## Borrowed creatures

- A creature put onto the battlefield and RETURNED to its owner's or your hand at the next end step
  or at end of combat is borrowed, not cheated in, wherever it came from (Arthur, Marigold Knight,
  Nahiri, the Harbinger's −8, Swift Warkite, Ilharg, the Raze-Boar, Surprise Deployment;
  Aethermage's Touch, whose creature is GRANTED a quoted "At the beginning of your end step, return
  this creature to its owner's hand") (2026-11-03). The line that returns it is blanked and the card
  asked again, so Cauldron Dance keeps the tag through its other sentence (a creature from the hand,
  sacrificed at the end step), and so does every "sacrifice it" or "exile it" card (Sneak Attack). A
  creature that returns ITSELF is untouched (Dermoplasm).

## Other borders

- The GRAVEYARD is Reanimate: the same trick from a different zone, with an archetype of its own
  (2026-09-18). Winter, Cynical Opportunist's pile out of the graveyard is Reanimate (2026-11-03).
- A LAND put onto the battlefield is Ramp (Skyshroud Ranger, PuPu UFO; 2026-09-18).

## Measured and rejected

Recorded so that they are not measured again.

- The bare "without paying its mana cost": it is on 624 cards in the bulk and almost all of them are
  the impulse rider on one exiled card, against 119 for the hand-to-battlefield wording
  (2026-09-18).

## Open

Ruled 2026-12-13 and not read by the code yet: four cards the Caps section keeps out. They move with
the store in the tag's next ontology session.

- Mercadian Lift, "Remove X winch counters from this artifact: You may put a creature card with mana
  value X from your hand onto the battlefield", Cheat by hand on 2026-12-06, to be untagged and
  handed back.
- Metathran Aerostat, "{X}{U}: You may put a creature card with mana value X from your hand onto the
  battlefield", and As Foretold, "{0} rather than pay the mana cost for a spell you cast with mana
  value X or less, where X is the number of time counters", both unreviewed and proposed.
- Meek Attack, "a creature card with total power and toughness 5 or less from your hand", unreviewed
  and proposed Cheat and Burn.
