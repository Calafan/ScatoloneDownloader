# LandDestruction

The rulings for `CardEffect.LandDestruction` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A LAND that may be somebody else's leaves the battlefield because of your card: destroyed, exiled,
sacrificed, or put back in its owner's library (2026-11-24), or back in their hand when all of them
go (2026-12-13). It is taken by a TARGET that names it a land (in a type list, by basic type,
nonbasic), by an EDICT that has to take a land, by a RULE that takes them all, even one that never
says "land" (Balance, Apocalypse), or by the Aura on it that destroys it. Stone Rain is the card
(Sinkhole, Wasteland). The tag attacks the mana base by removing lands: mana denial that leaves the
land where it is stays out. Out, each with its why below: mana denial; "target permanent"; a land
taken by Steal; your own lands; a land card in a graveyard; an Aura destroyed while attached to a
land; a choice of types left to the victim; one land back in its owner's hand.

## Targets

- The land is almost never alone in the sentence (2026-09-19). It sits in a TYPE LIST ("destroy
  target artifact, creature, or land": Aftershock, Creeping Mold), behind a COUNT ("destroy up to
  one target artifact, up to one target creature, and up to one target land": Boom Box), beside a
  SECOND TARGET (Fumarole), or closes a list of "up to one target" after "and/or" (Chaotic
  Transformation's five; 2026-10-30).
- A BASIC LAND TYPE is a land by another name (Boil, Acid Rain, Reign of Chaos, Volcanic Eruption;
  2026-09-19), and so is "nonbasic land" (Ray of Ruin).
- A land put on top of its owner's library answers it without destroying it (Fallow Earth), and so
  do several at once (Plow Under) (2026-12-23).
- Not one land returned to its owner's HAND: they play it again next turn, which costs them a land
  drop and is tempo, not destruction (Active Volcano's "Return target Island to its owner's hand",
  Flash Flood, Glowing Anemone, Aven Fogbringer; 2026-12-13). Every land back in hand is this tag
  (Sunder).
- Not "target permanent" (Generous Gift, Despark, Vindicate), which is RemovePermanent (2026-11-24).
- Not a "land creature", which is a creature answered and Removal (Consuming Sinkhole; 2026-12-24).

## Edicts and counts

- A land EDICT, the victim clause in between included (Desolation; 2026-09-19), after "sacrifices
  all" in a type list (Wave of Vitriol), after "an artifact and" (Structural Collapse), and
  following a creature edict, ", then sacrifices a land" (Din of the Fireherd, Smallpox)
  (2026-10-16), and one permanent of each type, the land among them (Catch // Release; 2026-12-25).
- A land edict on the controller of the creature that died (Burning Sands, Earthlink) or on the
  defending player (Thresher Beast) (2026-12-23). Not a land they MAY sacrifice, the price of a copy
  (Chain of Vapor).
- "Chooses six lands they control, then sacrifices the rest" (Planetary Annihilation; 2026-09-19).
- Lands an opponent controls destroyed by count, not by target (Krenko's Buzzcrusher; 2026-10-16),
  and "for each land, destroy that land" (Cleansing; 2026-09-19).
- Not a land that closes a CHOICE, "an artifact, creature, or land of their choice": it never has to
  be a land, and the land is the victim's way out of the other types too (Braids, Cabal Minion,
  Tainted Aether; 2026-12-13).

## Sweeps

- EVERY SWEEP THAT TAKES THE OPPONENTS' LANDS is this tag, whether or not it says "land"
  (2026-10-16): all lands destroyed (Armageddon, Jokulhaups, Devastation's "destroy all creatures
  and lands"), all the PERMANENTS destroyed, exiled or returned (Apocalypse, Upheaval, Worldfire,
  Urza's Sylex, Worldslayer), and a pile kept that may hold lands or is lands, the rest sacrificed
  (Balance, Cataclysm, Global Ruin, Balancing Act, Liliana, Dreadhorde General, Natural Balance). A
  sweep of lands alone is this tag alone; one that takes the creatures too is Wipe as well
  (2026-10-17).
- A basic offered back is consolation, not a reason to drop the tag: Sandworm, Price of Freedom,
  Magmatic Hellkite and Natural Balance kill lands and hand basics back (2026-10-16).
- Not what a NAME, a COLOUR, a mana value or a chosen type picks (Wirefly Hive, Wash Out, Celestial
  Kirin, Season of Gathering), a pile of NONLAND permanents (Cataclysmic Gearhulk), all permanents
  EXCEPT FOR LANDS (Cyclone Summoner, Elspeth Tirel) (2026-10-16).

## Auras on the land

- An AURA that destroys the land it enchants is a Stone Rain on a delay (2026-11-24): when the land
  is tapped (Blight, Kudzu: "when enchanted land becomes tapped, destroy it"; Spreading Algae, Steam
  Vines, Uncontrolled Infestation), when its counters run out (Orcish Mine), at your command
  (Pooling Venom's "{3}{B}: Destroy enchanted land"), or unless its controller pays every upkeep
  (Erosion, as Cleansing's "unless any player pays 1 life"). "Whenever a player taps a land for
  mana, if it's not that player's turn, destroy that land" is a Blight on every land (Price of
  Glory; 2026-12-12).
- Not an Aura destroyed while ATTACHED TO a land, "all Auras attached to" included: that protects
  the land and is Disenchant (Savaen Elves, Pyramids, Street Sweeper; 2026-10-16).

## Whose land

- Not your OWN: it denies nobody anything (Rats of Rath; 2026-09-19), nor a sweep of your own
  (Glimpse of Tomorrow; Return of the Nightstalkers's "destroy all Swamps you control"; 2026-10-16).
- A COMPARISON names nobody as the victim, since a tag is what the card aims at somebody, never what
  it pays: "if you have more cards in hand than each opponent, you may sacrifice a Swamp" sacrifices
  its own land (Akuta, Born of Ash; 2026-11-03).
- Not exiling THIS CARD from your hand as a cost, whatever land it then names (Spara's Adjudicators;
  2026-10-16).
- Not a land taken by Steal, which stays on the battlefield (2026-11-24).

## Other borders

- MANA DENIAL that leaves the land on the battlefield is not this: making a land a basic type,
  keeping it from untapping or tapping it (Winter Orb, Blood Moon, Choke; 2026-11-24).
- Not a land card already IN A GRAVEYARD, which is fuel (Steward of the Harvest; 2026-09-19). Land
  cards there that are only COUNTED take nothing from a land destroyed in the same sentence (Roiling
  Terrain; 2026-12-23).
