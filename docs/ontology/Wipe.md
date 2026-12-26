# Wipe

The rulings for `CardEffect.Wipe` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

SEVERAL creatures of somebody else's, or the permanents that include them, leave the battlefield AT
ONCE, taken by a RULE and not target by target (2026-11-08). Wrath of God is the card. The rule is
all or each whatever the adjective, damage or -X/-X to each, a return to hand, a shuffle into the
library, a phasing that holds, or two or more creatures, half or a third of them, sacrificed by each
player or by each opponent. One side or every side alike (Plague Wind, Wrath of God). Out, each with
its why below: X or "any number of" TARGET creatures; ONE creature each, the edict; your own
creatures; creature cards in a graveyard; lands alone; artifacts or enchantments alone; an edict of
PERMANENTS of the victim's choice. Kept as exceptions: the same edict every turn, one creature type,
the two combat shapes.

## The rule

- ALL or EACH, whatever the adjective: a colour, a mana value, tapped, non-Dragon (Anarchy's white
  permanents, Perish's green creatures, Evaporate's white and/or blue ones; 2026-09-15). EACH is all
  by another word (Wave of Terror, Wrath of the Skies, Selective Obliteration; 2026-09-27).
- A TYPE LIST with a comma before the noun (Jokulhaups, Nevinyrral's Disk; 2026-09-27), the
  creatures after another type (Ajani, Strength of the Pride's "exile Ajani and each artifact and
  creature your opponents control"; 2026-11-08), and the card itself named first, exiled together
  with the board (Fraying Line's "exile this artifact and each creature without a rope counter on
  it", Gideon, the Oathsworn's −9, 2026-10-30; Sphere of Annihilation's "exile this artifact, all
  creatures and planeswalkers with mana value …", 2026-11-12).
- Every creature TOKEN: the tokens are all the creatures it reaches and all of them die, and tokens
  are no creature type (Bloodline Culling's "creature tokens get -2/-2 until end of turn", Illness
  in the Ranks, Virulent Plague; 2026-11-05).
- Everything printed in one EXPANSION (Golgothian Sylex, City in a Bottle, Apocalypse Chime), and a
  permanent sacrificed FOR EACH permanent of a kind, which is all of them (Omen of Fire)
  (2026-09-28).
- Out to the HAND, the library or a phasing, as much as dead: the board returned (Evacuation,
  Desynchronization; Cyclonic Rift overloaded), the hand counted before the board it sweeps (Noetic
  Scales' "return to its owner's hand each creature that player controls with power greater than the
  number of cards in their hand", Engulf the Shore, Profaner of the Dead; 2026-12-08); shuffled into
  the libraries (Collision of Realms, Warp World; 2026-11-08), the hand with it (The Great Aurora,
  Sway of the Stars; 2026-12-25), or put on their bottom (Terminus, Hallowed Burial; 2026-11-29);
  airbend all, which is exile all (2026-09-27).
- PHASED OUT for as long as the card stays (Out of Time, Removal's lasting phasing spread over the
  whole board; 2026-11-12), or while "permanents can't phase in" holds it there (The City on the
  Edge of Forever's chapter I, Disciple of Caelus Nin, which leaves each player five permanents as
  Cataclysm leaves four; 2026-11-29). Not for a turn: Teferi, Timeless Voyager's −8, "until the end
  of your next turn, they can't phase in", is Bounce and CardAdvantage (2026-11-29); nor is a
  board exiled and returned at the next end step (Planar Guide, Protection; 2026-12-15).
- OVERLOAD read as cast for its overload cost too, "target" changed to "each", so a creature kill
  overloaded is a sweeper (Damn, Winds of Abandon; Cyclonic Rift, Electrickery, Mizzium Mortars,
  Street Spasm; 2026-11-29). Removal stays from the printed text. Only this tag reads the overload:
  Vandalblast (artifacts), Break the Ice (lands) and Blustersquall (a tap) sweep no creature.

## Damage and shrinks

- Damage to EACH creature in any amount: "equal to its power", "that much", "divided among all
  creatures", a player "AND EACH CREATURE THAT PLAYER CONTROLS" (2026-09-27), with the planeswalkers
  beside them too (Chandra, Bold Pyromancer; 2026-12-26); a SECOND amount, "and
  n damage to each … creature", whoever controls the creatures (Seismic Wave's "1 damage to each
  nonartifact creature target opponent controls", The Fall of Kroog's "1 damage to each creature
  they control"), and "X PLUS 2" (Let the Galaxy Burn) (2026-11-03); "TWICE X damage to each
  creature with flying" (Nylea's Intervention; 2026-11-29).
- Damage to EACH CREATURE AND EACH PLAYER is this tag and Burn, however small and however often
  (Pestilence, Withering Wisps, Winter Sky, Dry Spell; 2026-09-27).
- RADIANCE that deals damage, "to target creature and each other creature that shares a color with
  it": the target only picks the colour that is swept. Removal as well, for the target (Brightflame,
  Cleansing Beam, Wojek Embermage; 2026-12-23).
- Every creature, or every creature of a kind, dealing damage equal to its power to itself (Solar
  Blaze, Wave of Reckoning, 2026-11-12; The Akroan War's chapter III, "each tapped creature deals
  damage to itself equal to its power", 2026-11-24).
- A SHRINK needs neither all nor each ("white creatures get -1/-1", "creatures your opponents
  control get -1/-1", "other creatures get -2/-2"), comes singular ("each non-Dragon creature gets
  -X/-X") or as a -1/-1 COUNTER on each creature (2026-09-27). The power may go up as the toughness
  goes down, "All creatures get +X/-X" (Flowstone Slide, Rollick of Abandon, Sulfur Elemental's
  white creatures; 2026-12-23).

## Sacrifices

- ALL, the rest, HALF or a THIRD of the creatures, or TWO or more of them, sacrificed by each
  player, a Wrath the players perform (Living Death, Zodiark, Umbral God, Pox, Balance; "each player
  sacrifices all but one"; the rest of a pile that includes creatures; 2026-09-27; one pile of
  three, Whims of the Fates; 2026-12-25), or by each opponent alone (Portal to Phyrexia's "each
  opponent sacrifices three creatures", Jecht's two, Rush of Dread's half, Make an Example's pile;
  2026-11-08), or by a target player who loses a pile of all their permanents (Liliana of the Veil's
  −6; 2026-12-25). Removal keeps the single creature.
- EVERY creature sacrificed "unless they pay" (Killing Wave; 2026-12-25): each one on the table is
  asked for, where Tariff asks for one creature a player and is Removal.
- "Each opponent sacrifices THAT MANY creatures" (Ravenous Rotbelly, up to three Zombies sacrificed
  first; 2026-11-24).
- Balance's line the other way round, "sacrifice creatures and discard cards the same way" (Restore
  Balance), and X creatures each closing a list of what each player loses (Death Cloud)
  (2026-10-17).
- The two creatures each player chooses, one of theirs and one not, "destroy each creature chosen
  this way" (Call to the Void; 2026-11-08).
- Not ONE creature each, the edict, which is Removal (Abyssal Gatekeeper, Wasteland Raider, Season
  of Loss, Tariff, Accursed Marauder; 2026-09-27): The Horus Heresy's one each (2026-11-08), and one
  creature chosen per opponent before "destroy those creatures" (Highcliff Felidar; 2026-10-27).
- Not an edict of PERMANENTS of the victim's choice, annihilator's: the victim gives lands or tokens
  (2026-11-08).

## Every turn

- The SAME EDICT EVERY TURN for every player is this tag, an exception to "at once": no creature
  outlives the turns, each player losing one of theirs at each of their own upkeeps, a Wrath by
  instalments, even where the words say "target" for the victim's choice (Dystopia, this tag alone;
  The Abyss; Woebringer Demon, Magus of the Abyss, Smokestack; 2026-12-15). At each upkeep of YOURS
  it is the same Wrath at half the speed, this tag and Removal: a creature from every player
  (Anowon, the Ruin Sage), the weakest creature of anybody's destroyed (Drop of Honey, Porphyry
  Nodes) (2026-12-25). Two damage to it are not (Purging Scythe, Removal alone), nor is one
  PERMANENT a round, the cheapest of anybody's (Culling Scales, RemovePermanent alone).
- The same edict at each player's END STEP on a turn with no attack is this tag alone (Keldon
  Twilight; 2026-12-19): it asks whether the player attacked, not which creatures stayed home, the
  combat shape below.
- An edict that only ever lands on the OPPONENTS is Removal however often it comes back (Sothera,
  the Supervoid's, on every creature of yours that dies; 2026-09-28), and so is one player's edict
  every turn (2026-11-29).
- One land, or one land or coloured permanent, sacrificed whenever a turn comes round or one enters
  is LandDestruction alone (Nature's Wrath, Mana Vortex; 2026-10-17); one artifact a turn is not
  this tag either.

## Combat

- Both COMBAT shapes stay out (2026-11-08): what fights THIS card, the card's own block and not the
  board (Abu Ja'far, Kjeldoran Frostbeast, the Glyph cycle, Coils of the Medusa, Defiant Vanguard's
  "destroy it and all creatures it blocked this turn", Cathedral Membrane's "each creature it
  blocked this combat"; 0 of 28 reviewed tagged), and what DIDN'T
  ATTACK, a rule the victim dodges by attacking (Season of the Witch, Total War; 0 of 14). Out with
  them: what was BLOCKED BY that Wall and what blocks ENCHANTED creature (2026-09-27).
- A whole SIDE of the combat stays this tag: damage to EACH attacking or EACH blocking creature
  (Lava Storm, Hail Storm; Hezrou's "each blocking creature"; 2026-11-08).

## Tribes

- ONE CREATURE TYPE is a tribal card's business, not the board (Goblin Shrine, Scorch the Fields; 0
  of 5 reviewed; 2026-11-08). It is read case-sensitively, because the game capitalises a type and
  never an adjective: a "non-Type" is still a sweeper (Ruthless Winnower, Genesis of the Daleks,
  "non-Dragon").
- The type named in a COST is the creatures you sacrifice, not the ones they lose (Ravenous
  Rotbelly's Zombies; 2026-11-24).

## Not a board

- X or "any number of" TARGET creatures, picked one by one (Illithid Harvester's "any number of
  target tapped nontoken creatures", Pacify alone; Phyrexian Purge, V.A.T.S.; 27 of the 29 reviewed
  with that phrase not tagged, the other 2 through another line; 2026-11-08), and "X target
  creatures … each of those creatures" (Choking Vines, Winter Blast; 2026-09-27).
- Your OWN creatures (Cinder Giant, Vampirism; 2026-09-27), returned to hand as well (Denizen of the
  Deep's "return each other creature you control to its owner's hand"; 2026-12-08).
- Creature CARDS in a graveyard (Zombie Mob, Yggdrasil) (2026-09-27).
- A DEXTERITY flip (Chaos Orb, Falling Star), Auras or Equipment ATTACHED to one thing (Scarab of
  the Unseen, Blastfire Bolt), and a NAME or a VOTE that picks one thing (Eye of Singularity, Bile
  Blight, Council's Judgment, Vault 11) (2026-09-27). Nor the creatures that share a creature TYPE
  with one (Crown of Suspicion; 2026-12-23).

## Other borders

- LANDS alone are LandDestruction: a sweep that takes only lands answers no creature (Armageddon,
  Ravages of War, Boil, Flashfires, Sunder, Ajani Vengeant's "all lands target player controls",
  Wake of Destruction, Natural Balance's pile of lands kept, Global Ruin, Tectonic Break, Wave of
  Vitriol, Thoughts of Ruin; 2026-10-17). A sweep that takes the creatures WITH the lands keeps both
  tags through the creatures' own line (Jokulhaups, Apocalypse, Balance, Wildfire's damage, Omen of
  Fire).
- ARTIFACTS or ENCHANTMENTS alone are Disenchant, and so is a CHOSEN type that can only be one of
  them (Season of Gathering; 2026-09-27).
