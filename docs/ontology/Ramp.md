# Ramp

The rulings for `CardEffect.Ramp` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

Mana of YOURS beyond the land of the turn, given by the card: one more land on the battlefield, a
source that adds mana (or discounts your OTHER spells) every turn, or a burst of mana that is the
card's point (2026-11-09). Rampant Growth is the card. Out as consequences, not exceptions: a land
tapping for one, mana that costs mana (it fixes colour), one land for one land, mana or lands given
to somebody else, and a Treasure or mana riding on another action. Kept out as exceptions, each with
its reason below: one Treasure per trigger, a card typed Treasure, a tribe's discount. From an
attack or combat damage only what outlasts the combat counts (2026-12-13).

## Lands

- A land tapping for its own single mana is just a land. A land that makes MORE mana than it costs
  every turn is Ramp (Ancient Tomb, Mishra's Workshop; 2026-09-15), read behind an ability word
  (Muraganda Raceway), on a station land (Evendo, Uthros), for an amount counted by the board (Three
  Tree City, Nykthos; 2026-09-29), and for X mana of any one colour counted on the land (Baldur's
  Gate, The Core, which are ManaFixing too; 2026-10-13).
- A land that COUNTS the board for its mana with "for each" makes the amount of Three Tree City
  written another way (Gaea's Cradle, Serra's Sanctum, Tolarian Academy; 10 of 11 reviewed "{T}: Add
  {G} for each" lines are Ramp), paid as well, "{B} for each" being X (Cabal Coffers, Cabal
  Stronghold, Crypt of Agadeem, Cloudpost, Magus of the Coffers; 2026-12-08). Not the count behind
  an ability word AND a condition (Urza's Workshop's "Metalcraft — {T}: Add {C} for each Urza's
  land"), nor a transformed land face counting a tribe (Jurassic Park's "{T}: Add {G} for each
  Dinosaur you control"; 2026-12-08).
- Out: a land that costs ONE untapped land to enter (Balduvian Trading Post, Soldevi Excavations;
  Scorched Ruins, two lands for four mana, is Ramp) and one that phases out every other turn
  (Teferi's Isle; 2026-09-15). A KAROO hands a land back as it enters and is not Ramp (Karoo, Coral
  Atoll, Dormant Volcano, Everglades, Jungle Basin, Arid Archway; the two-colour Ravnica ones are
  ManaFixing; 2026-09-30).
- A land that sacrifices itself for more is Ramp (Crystal Vein's {C}{C}), unless it ENTERS TAPPED:
  that costs the turn the extra mana was meant to buy (Dwarven Ruins, Ebon Stronghold; 2026-09-15).
  One that sacrifices itself for TWO lands onto the battlefield is Ramp even entering tapped, one
  land for two as Harrow is: the lands outlast the turn (Myriad Landscape, Krosan Verge;
  2026-12-20).
- A STORAGE land is Ramp: the burst it saves up is the card's point, though it does not make more
  than it costs every turn (Mercadian Bazaar, Rushwood Grove, Bottomless Vault, Sand Silos, City of
  Shadows, Calciform Pools, Mage-Ring Network, Fountain of Cho; 2026-12-06). So is Crucible of the
  Spirit Dragon, whose mana only Dragons may spend: mana for a tribe is not a tribe's discount, and
  9 of 9 reviewed nonlands whose mana only a tribe may spend are Ramp (2026-12-08).
- A land that puts ITSELF from your hand onto the battlefield for mana is Ramp (Talon Gates of
  Madara); one that returns a creature for it is not (Urban Retreat; 2026-10-16).
- The LAND FACE of a modal double-faced card is a land and its mana a land's (9 of 10 reviewed
  pay-3-life MDFCs are untagged); a front that taps for mana keeps it (Tangled Florahedron;
  2026-09-29).
- A TRANSFORMED Temple tapping for one is a land (Ojer Axonil, Pakpatiq, Taq, Aclazotz); a back face
  tapping for more stays (The Core, Gold-Forge Garrison; 2026-10-15).
- A land sacrificing a creature for one mana is not Ramp (Lazotep Quarry; 2026-10-15).
- Creatures of yours that ARE a basic land type tap for mana and are Ramp (Ashaya, Soul of the
  Wild's "Forest lands"), and so is a permanent with the abilities of all lands on the battlefield
  (Manascape Refractor; 2026-11-29). Not lands without a basic type, which "don't gain the ability
  to {T} for mana" (Toph, the First Metalbender), nor the abilities of land cards in a graveyard
  (Mirran Safehouse, Steward of the Harvest; 2026-11-29).

## Mana abilities

- An activated mana ability on a nonland is Ramp whatever it charges, as long as the charge is not
  mana (2026-09-18): a tap (Llanowar Elves), a counter (Wall of Roots), a card out of hand (Elvish
  Spirit Guide), charge counters (the Mana Batteries), a milled card (Millikin; The Warring Triad;
  Charmed Pendant's mana counted off the milled card's coloured symbols; 2026-12-12). Read when the
  mana comes a sentence later: after a tap (Red Death, Shipwrecker), a tap and a sacrifice (Priest
  of Forgotten Gods' "… You add {B}{B}"), a charge counter (Empowered Autogenerator; 2026-10-24),
  and behind "If you do" (Thomil, the Destroyer's "0: You may sacrifice a creature. If you do, add
  {B}{B}{B}"; 2026-11-29). Not any mana a sentence later (Tamiyo, Seasoned Scholar's green regrowth;
  2026-11-29). Mana for each colour among your permanents is Ramp (Faeburrow Elder; 2026-11-12).
- MANA THAT COSTS MANA adds none, it converts colour, and is ManaFixing (2026-11-24): Celestial
  Prism, Fire Sprites, Guild Globe's two for {2}, Terrarion, Jenson Carthalion, Druid Exile's "{5},
  {T}: Add {W}{U}{B}{R}{G}", Coal Golem, the five Eggs (Darkwater, Mossfire, Shadowblood, Skycloud,
  Sungrass), Kaleidostone, Mystic Skull's {1} tap. The trade that comes back up is Ramp (the
  Signets, Codie, Cormela; Astrolabe pays {1} for two). It is asked of every mana line on the card,
  so one free ability beside a paid one keeps the tag (Mana Prism).
- Mana that spends its own source is Ramp: Black Lotus, Lotus Petal and Blood Pet sacrifice
  themselves, and Dark Ritual is the same trade written as a spell (2026-09-15). Not a card TYPED
  Treasure that cracks itself (Buried Treasure, Courier's Briefcase), a creature included
  (Goldhound, ManaFixing; 2026-11-09); the untyped Lotus Petal and Blood Pet stay.
- MANA MULTIPLIERS are Ramp (Mana Flare, High Tide, Wild Growth; 2026-09-18), mana tripled too
  (Virtue of Strength; 2026-10-15).
- Mana KEPT from one step to the next for good is Ramp (Horizon Stone, Kruphix, Upwelling, Omnath,
  Locus of Mana; 2026-10-24).
- A mana ability GRANTED to lands is Ramp when it is two mana or more (3 of 3 reviewed when ruled),
  an Aura on a land too (Grafted Growth, Find the Path, Discreet Retreat; 2026-11-24). ONE mana
  granted to lands fixes: Dune Chanter, Wrenn and Realmbreaker, Spara's Adjudicators, Toxicrene's
  "all lands have '{T}: Add one mana of any color'" (2026-10-24), Lithoform Blight's Aura giving a
  land one mana (2026-11-24). Not the one-mana ability handed to an opponent's creature (Honest
  Work), to a Moon's lands (Zhao, the Moon Slayer) or to the land a dead card becomes (Princess Yue;
  2026-10-16). Path of Annihilation is Ramp for the mana ability it grants its Eldrazi (2026-11-09).

## Triggers

- MANA A PERMANENT ADDS ON A TRIGGER, each time it triggers, is a source every turn and is Ramp
  (Electro, Rodeo Pyromancers, Muerra, Eladamri's Vineyard, Karn; 20 of 31 reviewed cards that add
  mana on a trigger were Ramp when ruled, against 0 of 28 for one Treasure per trigger; 2026-11-09).
  Read in a later sentence of a trigger: mana after "if you do" (Omnath, Locus of All; 2026-10-16),
  any "If ..., add" (Omnath, Locus of Creation's "If it's the second time, add {R}{G}{W}{U}", Koth,
  the Geomancer, Exploratory Mission; 5 of 5 reviewed trigger lines so worded; 2026-11-29), and mana
  every turn conditioned on a land in a graveyard (Klothys, God of Destiny's "If it was a land card,
  add"; 2026-11-24).
- A MODE that adds mana on a REPEATING trigger is a source every turn (Galadriel, Light of Valinor's
  "Add {G}{G}{G}" as each creature enters; 2026-11-09).
- A burst a permanent adds ONCE is not what the card is for: a one-time mode of a permanent's
  trigger (Zuko, Conflicted; 2026-11-09), a SAGA CHAPTER's mana (Maximum Carnage, The First
  Eruption, Esper Origins, Clive's Ifrit, Terra, Magical Adept's back face; 2026-10-16), and the
  eight {C} a creature adds as it dies, however long it keeps them (Su-Chi Cave Guard; 2026-10-24).
  A chapter that grants a mana ability for good is a source (Roar of the Fifth People, Huatli, Poet
  of Unity's back face; 2026-09-29), and a chapter's Treasure for each is several Treasures (Vault
  21: House Gambit; 2026-10-16).
- A spell's trigger riding on what the spell does is not Ramp (Mana Drain, Reckless Blaze;
  2026-09-29).

## Treasures and other mana tokens

- TREASURES are Ramp several at once or made by an ACTIVATED ability (2026-09-18). ONE Treasure per
  trigger is not: a Treasure at a time is colour, not quantity, and 0 of 28 reviewed cards carried
  Ramp for it outside an attack and 0 of 32 from one, all ManaFixing (2026-12-13): Hulking Raptor's
  "add {G}{G}" each first main phase is Ramp, Ultimate Green Goblin's Treasure each upkeep is not.
  Several from one trigger stay (Gluntch, Ziatora). "A Treasure for each" is several at once on a
  spell (Covetous Elegy) and one per trigger on a trigger (Edward Kenway); ten Treasures are Ramp
  (Ancient Adamantoise; 2026-10-15). With the count first, a spell is Ramp when it counts what you
  control (Brass's Bounty's lands), not what it has just done, which is a rider (Blood Money,
  Cataclysmic Prospecting, Visions of Ruin) (2026-12-27).
- Left on purpose: Quark, Humble Proprietor's Treasure at each upkeep (every player's) is Ramp by
  hand, a ruling on the card alone. The code proposes ManaFixing only, as for the other reviewed
  cards that make a Treasure on a shared step (Relic Retriever, Smuggler's Share; 2026-12-13).
- One Treasure made ONCE is a rider, like the Clue (2026-09-18): from an ability that sacrifices the
  card (Volatile Fault, Contested Game Ball, Pictures of Spider-Man, Reckless Lackey; 2026-10-15) or
  discards it (Magma Opus, Creative Outburst, Elemental Masterpiece; 2026-11-05), from exiling it
  from the graveyard (Halo Scarab) or when its last counter is gone (Reckoner Bankbuster;
  2026-10-24), and the Treasures a removal spell counts by its EXCESS DAMAGE (Bottle-Cap Blast, Hell
  to Pay; 2026-09-29).
- An Eldrazi SPAWN or SCION is read as a Treasure: several at once, or made by an activated ability,
  are Ramp (Spawnbed Protector's two Scions at every end step); one per trigger is not (Basking
  Broodscale; 2026-11-09).
- A token with its own mana ability made by an activation, not named Treasure, is Ramp (Kibo, Uktabi
  Prince's Bananas; 2026-10-24), a planeswalker's too (Tezzeret the Schemer's Etherium Cell;
  2026-12-27). A token whose own mana is MORE than one is the mana itself, however
  it is made (Kwia Vigorbloom's Lotus, "{T}, Sacrifice this token: Add three mana of any one color";
  Arzakon's Black Lotus; 2026-11-29).
- A POWERSTONE is Ramp however many and however made, one included (11 of 11 reviewed, unlike the
  Treasure), read without its reminder (Mishra, Lost to Phyrexia; The Brothers' War; Hall of Tagsin,
  a land; 2026-10-13).
- The LANDER token fetches a real land: all 17 reviewed cards that make one are Ramp (2026-09-18).

## Spells

- A spell's mana is Ramp when it is the spell's point, read after a comma or counted before its
  symbol (Energy Tap, Channel, Spoils of Evil, Burnt Offering, Metamorphosis; 2026-09-30), after
  ", then" (Mana Seism's lands sacrificed for that much {C}; 2026-12-20), and a spell's MODE that
  adds mana (Jeska's Will; 2026-10-24).
- Mana riding on a kill, a counter, a sweep, a regrowth or a steal is not Ramp (Narset's Rebuke,
  Mana Drain, Reckless Blaze, Sorceress's Schemes; The Last Agni Kai's excess damage as {R}, Removal
  alone; 2026-11-09; Traitorous Greed's mana riding on the threaten; 2026-11-29). The kill is of
  any permanent, the mana in the sentence after it: Deconstruct's artifact, Turn to Dust's
  Equipment, Seismic Spike's land (2026-12-20).
- Extra mana spent only on cumulative upkeep is not Ramp (Snowfall; 2026-10-16).

## Cost reductions

- A cost reduction for your OTHER spells is Ramp (the Medallions, the Crystals; 2026-09-18), in
  COLOUR (the Defilers; Eluge's "{U} (or {1})") and of {X} (2026-10-15), and written with a RUN of
  coloured symbols (Morophon, the Boundless's {W}{U}{B}{R}{G} less for spells of the chosen type,
  Bard Class's {R}{G} less for legendary spells, Avatar Aang's {W}{U}{B}{R}{G} less for every spell;
  2026-11-03).
- A self-discount is not Ramp: "this spell costs {1} less" was tagged on 0 of 40 reviewed cards
  (2026-09-18), and several symbols change nothing ("this spell costs {R}{G} less"; 2026-11-03).
- A TRIBE's discount is not Ramp: a cost reduction for a tribe's spells (Gargos, Vicious Watcher's
  Hydras, Herald of Slaanesh's Demons; 2026-10-24), written with a run of symbols too (Edgewalker's
  "Cleric spells … {W}{B} less", Ragemonger's Minotaur spells; 2026-11-03), the NEXT spell of a
  tribe (Invasion of the Giants' chapter III; 2026-11-09) and a free cast of a tribe (Dracogenesis;
  2026-10-16). A CHOSEN type is no tribe (Morophon; 2026-10-30), nor is a spell's own subtype (Uncle
  Iroh's Lesson spells) or face-down (Dream Chisel; 2026-10-24). Mana only a tribe may spend is no
  discount (Crucible of the Spirit Dragon, under Lands).
- A {0} permission over spells cast from EXILE is not Ramp (Charred Foyer // Warped Space;
  2026-10-16).

## Lands onto the battlefield

- A LAND ONTO THE BATTLEFIELD is Ramp by any wording, and so are a LAND OUT OF YOUR HAND onto it and
  EXTRA LAND DROPS (2026-09-18).
- Wordings read: a land dug up in a second sentence (Clifftop Lookout), a search whose put follows a
  full stop (Point the Way), a land token (Overlord of the Hauntwoods; 2026-09-29), a land CREATURE
  token and the copies of a target land (Awaken the Woods, Rebuild the City; 2026-10-15), lands
  searched, exiled and put onto the battlefield (Omenpath Journey; 2026-10-16), lands searched and
  then a d20 rolled (Druid of the Emerald Grove), "until you EXILE a land card" (Venture Forth;
  2026-10-24).
- A put far from its search (Jaheira's Respite's "up to X basic land cards, where X is the number of
  creatures attacking you, put those cards onto the battlefield tapped"; Harvest Season, Sylvan
  Primordial), or behind a condition with the hand as the other branch (Scholar of New Horizons,
  Stoic Farmer, Ruin in Their Wake, Boreas Charger; 2026-11-05), past 60 characters (Celebrate the
  Harvest) or as "both cards" (Sword of Hearth and Home; 2026-11-12). "The rest" of the lands
  searched, put onto the battlefield after an opponent bins two, is two lands in play (Elemental
  Teachings; 2026-11-10).
- "If it's a land card" off YOUR library stays (Risen Reef, Nadu, Lantern of Revealing; 8 of 8
  reviewed); a land out of an OPPONENT'S HAND put onto the battlefield is a card of theirs played,
  not Ramp (Rona, Tolarian Obliterator; 2026-11-10). Lands off their LIBRARY put under your control
  are Ramp (Oblivion Sower; Rootweaver Druid, the lands each opponent searches; 2026-10-24).
- A search for a land SUBTYPE ALONE is not Ramp ("a Desert card", "a Cave card": Colossal
  Rattlewurm, Cosmium Confluence, Sand Scout). Beside the word land it is ("basic land card or a
  Desert card": Dance of the Tumbleweeds, Map the Frontier, Navigation Orb, Scampering Surveyor,
  Explore the Underdark, 5 of 5 put onto the battlefield; "basic land cards and/or Gate cards";
  2026-11-10). Maze's End's Gate, fetched by a land that returns itself, is a fetch land.
- A GRAVEYARD's lands returned are not Ramp (1 of 8 reviewed), unless the card FILLED that graveyard
  itself (Blossoming Tortoise, Deeproot Wayfinder and Lumra mill or surveil first; Undergrowth
  Recon, Altanak and Floral Evoker do not; 2026-10-13).
- Mana or a land that waits on something the card cannot do itself is not Ramp (Jaheira, Friend of
  the Forest grants mana to tokens it never makes; Nicanzil puts a land onto the battlefield on
  somebody else's explore; 2026-10-13), nor are land tokens counted by commander casts (Jyoti, Moag
  Ancient; 2026-10-15).
- ONE land sacrificed for ONE land is a swap, whatever land is searched (Renewal, Elvish
  Reclaimer's activation, Crop Rotation), and so are lands sacrificed for as many (Gaea's Balance's
  five for one of each basic type, Scapeshift's "up to that many"), for the lands revealed (Hew the
  Entwood) and a land of yours destroyed for one land token (Genesis Effect; 2026-12-20). One for
  TWO is Ramp (Harrow; 2026-09-18), a land that sacrifices itself for two included (under Lands).
  Genesis Device's lands for as many keep the Ramp of the land it fetches as it enters.
- The fallback of a put on top is ManaFixing alone (Embermouth Sentinel's "put that card onto the
  battlefield tapped instead"; 2026-11-05).

## Untapping lands

- UNTAPPING LANDS is Ramp (2026-09-18): "untap two target lands" (Argothian Elder, Garruk
  Wildspeaker, Ley Weaver) and Turnabout's untap of the chosen type when land is one of the types
  (2026-12-08).
- Not "untap target creature or land" (Civic Gardener; 0 of 8 reviewed cards with "target
  permanent"; 2026-10-30), a land untapped to be animated (Silvanus's Invoker, Woodcaller Automaton;
  2026-10-15), nor lands untapped beside "you can't cast spells" (Innocuous Researcher; 2026-10-16).

## Attacks and combat damage

- From an ATTACK or combat damage only what outlasts the combat counts: several Treasures
  (Prosperous Bandit's "that many", 11 of 11 reviewed; Rapacious One's Spawn; 2026-11-09), a land
  put onto the battlefield (Avenging Druid's land revealed behind "If you do"; 2026-12-08), mana
  that stays the turn (Kessig Naturalist, Klauth, Unrivaled Ancient, Brazen Collector, Tanuki
  Transplanter, Photon, Mighty Marvel, Sakiko, Mother of Summer, Colossal Plow, Grand Warlord Radha,
  Savage Ventmaw; Neheb, Dreadhorde Champion's "If you do, draw that many cards and add that much
  {R}"; 2026-11-29) or for good (Fangorn, Tree Shepherd's unspent green, Ozai, the Phoenix King's
  firebending turned red; 2026-11-12), and LANDS UNTAPPED (Bumi, Unleashed; Sword of Feast and
  Famine; Bear Umbra; Nature's Will; Pip-Boy 3000's "Untap up to two target lands"; 2026-12-13).
- Out: one Treasure per trigger (under Treasures), mana kept only until end of COMBAT (Avatar Roku,
  Fire Lord Ozai) and mana that is lost as the step ends (Tesak, Judith's Hellhound; 2026-11-12).

## Whose mana

- Mana handed to "target player", who may be you, is Ramp (Radiant Lotus, The Warring Triad, Bigger
  on the Inside; 2026-10-15), and so is mana or lands for EACH player, symmetric (Yurlok of Scorch
  Thrash; 2026-10-24; Veteran Explorer, Mana Flare; Natural Balance's lands for each player with
  four or fewer, yours when you cast it short of five, beside its LandDestruction; 2026-11-09), and
  their lands tapped for your mana (Piracy, a burst that is the card's point; 2026-12-08).
- Mana or lands given to somebody else are theirs, not your Ramp: the land handed to the player a
  removal spell was aimed at, their consolation (Emergency Eject, Price of Freedom; 2026-09-18), the
  land the owner of a shuffled permanent finds on top (Audacious Swap; 2026-10-24), a Treasure
  handed to somebody else (An Offer You Can't Refuse; 2026-10-15), Treasures a TARGET OPPONENT or an
  opponent creates (Vazi, Keen Negotiator; Ingenious Mastery; neither Ramp nor ManaFixing;
  2026-11-12), a Powerstone handed to the controller of what was destroyed (Cityscape Leveler;
  2026-10-13), and lands an opponent alone may put from their hand (Metamorphose, Tempting Wurm;
  2026-12-20). "Each player" includes you and stays (Show and Tell).
- Lands that only replace the ones shuffled away are no gain (Warp World; 2026-12-25).

## Other borders

- Lands searched into the HAND are ManaFixing (Gift of Estates, Tithe; 2026-10-16).
