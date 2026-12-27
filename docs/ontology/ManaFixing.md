# ManaFixing

The rulings for `CardEffect.ManaFixing` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The card CONVERTS what you already have (the land drop, a land, a card, mana you pay) into the
COLOUR you lack, without more mana (2026-11-10, "Colore, non quantità"): a land of several colours
or one that fetches a land, a land searched to the hand or to the top, every landcycling, mana PAID
that comes back in another colour, a Treasure of yours, a basic land type or a colour given to
lands. Evolving Wilds is the card. A card can be Ramp as well. Out, each with its why below: mana of
any colour for nothing but a tap, or for a price that is not mana, on a nonland, which is a mana
source and Ramp alone; a permission riding on what the card does; a land type that replaces instead
of adding. Kept with their reasons: the Treasure, and a card typed Treasure; restricted mana on a
land; a land is never asked whether its mana is free.

## Lands

- A land is never asked whether its mana is free: "{T}: Add one mana of any color" on a land fixes,
  since a land makes no mana you did not already have and the colour is the only thing it gives you
  (17 of 17 reviewed tagged; 2026-09-18).
- A land with TWO mana abilities of different colours, the whole modern cycle (Bleachbone Verge;
  2026-09-15), and a land whose one tap adds two different colours, the ten Ravnica Karoos (Azorius
  Chancery; 2026-10-13). The one-colour Karoos and Guildless Commons are just lands.
- A FILTER LAND, paid one mana of either of two colours and giving back two in any pairing of them
  (Mystic Gate's "{W/U}, {T}: Add {W}{W}, {W}{U}, or {U}{U}", the ten of the cycle; 2026-12-27).
- A land of the colour or basic land type CHOSEN as it enters (Mirage Mesa, Night Market,
  Multiversal Passage; 2026-09-29), a chosen colour beside a fixed one, and the colours of what the
  land exiled (Citadel Gate, Pit of Offerings; 2026-10-15).
- A LAND THAT FETCHES A LAND onto the battlefield, sacrificing itself or paying for it (Evolving
  Wilds, the Landscapes, Thawing Glaciers; 2026-09-29), and the Capenna lands that sacrifice
  themselves as they enter and fetch (Brokers Hideout; 2026-10-15).
- A land that sacrifices itself for TWO lands of different types fixes and ramps (Krosan Verge's
  Forest and Plains; 2026-12-17); two that share a type ramp alone (Myriad Landscape).
- Restricted mana on a land is never asked (Great Hall of the Citadel; the restricted lands 8 of 8
  reviewed tagged; 2026-10-13).
- A STORAGE land that pays X mana "in any combination of {W} and/or {U}" fixes the two colours it
  names, as the lands of any combination of colours do (Calciform Pools, Dreadship Reef, Fungal
  Reaches, Molten Slagheap, Saltcrusted Steppe, Crucible of the Spirit Dragon; Ramp as well;
  2026-12-12).

## Land searches

- A land searched to the HAND fixes the colour you are short of and ramps nothing, since it still
  has to be played off your one land drop (28 of 30 reviewed tagged); put onto the BATTLEFIELD it is
  the extra mana and Ramp (8 of 51 tagged) (2026-09-18). Lands searched, revealed and put into your
  hand (Gift of Estates, Tithe, Land Tax, Aang's Journey; 2026-10-16), the count set by "where X is
  …" (Oreskos Explorer, Prismatic Undercurrents; 2026-11-10), and basic lands put on TOP, one or any
  number (Silver Deputy, Scouting Trek; 2026-12-15).
- On the other branch of a condition: "search your library for a Plains card and reveal it. If an
  opponent controls more lands than you, put it onto the battlefield tapped. Otherwise, put it into
  your hand", a basic land or a "Plains card" alike (Stoic Farmer, Scholar of New Horizons, Ruin in
  Their Wake; Ramp as well; 2026-11-05). The basic land of a first branch whose other branch
  searches wider for the hand is this tag too, and the card keeps Tutor (Analyze the Pollen:
  "Search your library for a basic land card. If evidence was collected, instead search your
  library for a creature or land card"; 2026-12-13).
- The CULTIVATE split, "put one onto the battlefield tapped and the other into your hand", is Ramp
  for the land in play and this tag for the land in hand (2026-11-10): "the rest" (Boreas Charger,
  Nissa's Pilgrimage), "two of them onto the battlefield" (Viewpoint Synchronization, Verdant
  Mastery), a basic Forest only (Bloomvine Regent), and the same in a d20 table (Druid of the
  Emerald Grove); Flare of Cultivation, Navigation Orb, Flourishing Bloom-Kin.
- A reveal until a land card goes to the hand (House Cartographer; 2026-10-16), or a BASIC land card
  (Hermit Druid, CardAdvantage too; 2026-12-08).
- Only a LAND search: "a creature or land card" is a tutor (Archdruid's Charm; 2026-11-05), and the
  cards Nissa, Nature's Artisan sends to the hand are the ones that are not lands (2026-11-10). A
  NONLAND card searched is a tutor (Night Dealings; 2026-12-17).
- One land swapped for ONE land, a basic or any land card, is this tag and ramps nothing, by a
  spell or an activation (Renewal; Elvish Reclaimer and Crop Rotation, Tutor too; 2026-12-20). So
  are five lands paid for a land of each basic type (Gaea's Balance; 2026-12-13), and any number of
  lands paid for as many land cards (Scapeshift; Genesis Device, which keeps the Ramp of its first
  land; 2026-12-20).

## Cycling

- EVERY LAND FLAVOUR OF CYCLING, basic landcycling and the named types alike (2026-09-18), and
  typecycling, which fetches the colour you are short of (2026-09-15). Slivercycling and
  wizardcycling fetch a body and stay out.

## Kept out of a few

- A LAND KEPT out of a few cards milled, revealed or looked at is this tag and not Filter
  (2026-09-27): Ainok Wayfarer, Ostrich-Horse, Town Greeter, Satyr Wayfinder.
- So is the land kept "this way", with no "from among them" (2026-12-08): Mulch's "put all land
  cards revealed this way into your hand", Wrenn and Seven's +1, Sparring Dummy's repeating "put a
  land card milled this way into your hand" (CardAdvantage too). A basic type counts, as it does in
  the search (Merfolk Wayfinder's "Island cards"). "All creature and land cards" is a tutor and
  stays out (Lair Delve).
- A land card of an opponent's, chosen out of the cards exiled from their library, that you may
  play (Ensign Pavel Chekov; 2026-12-13).

## Paid mana

- MANA THAT COSTS MANA adds none, it converts colour (2026-11-24): Celestial Prism, Mana Prism,
  Standing Stones, Guild Globe, Kaleidostone, Chromatic Sphere's "{1}, {T}, Sacrifice this artifact:
  Add one mana of any color". One that gives back more than it took is Ramp as well (the Signets).
- Mana paid one line up still counts: Diamond Kaleidoscope's {3} for the Prism it then sacrifices
  for any colour (2026-09-29).
- The COLOUR FILTER (2026-09-18): you feed it mana and it hands back a colour you did not have.
  Generic in and a colour out always counts (Farrelite Priest's "{1}: Add {W}", Sea Scryer, Coal
  Golem); a colour in counts only when a DIFFERENT colour comes out (Fire Sprites' "{G}, {T}: Add
  {R}", Agent of Stromgald). The same colour back is Ramp (Evendo, Waking Haven) or nothing (Sunken
  Palace; 2026-10-16), and colourless out fixes nothing.
- "Two mana in any combination of colors" (Great Hall of the Citadel, Wizard's Rockets; 2026-10-13)
  and "add two mana of different colors" (Interplanar Beacon, Guild Globe; 2026-10-30).
- Not the colour handed back "FOR EACH" thing, which is more mana and not the same mana in another
  colour: Cabal Coffers's "{2}, {T}: Add {B} for each Swamp you control" is Ramp alone, and so are
  Magus of the Coffers, Cabal Stronghold and Crypt of Agadeem (2026-12-12).
- Mana you may ONLY SPEND on one thing, on a nonland, buys the card the designer had in mind and is
  not fixing (restricted nonlands 0 of 8 reviewed tagged; 2026-10-13). It is judged per line, so a
  card with one restricted ability and one free one still counts.

## Sources

Mana of any colour you get for nothing is a mana SOURCE: the card is Ramp, and the colour is a
property of the source rather than a service.

- For nothing but a TAP on a nonland (Birds of Paradise, Mox Jasper, Solar Array; a bare {T} for any
  colour tagged on 2 of 28 reviewed; 2026-09-18).
- For a price that is NOT MANA, "solo il mana converte" (2026-09-29): a life, energy, a sacrifice,
  the tap of other permanents, a mill (Haunted Screen, Solar Transformer, Lotus Ring, Supportive
  Parents, The Cabbage Merchant, Gene Pollinator, Baylen, the Haymaker, Dragonbroods' Relic, Lion's
  Eye Diamond, Lotus Petal).
- Added by a TRIGGER for nothing (Nissa, Resurgent Animist; Muerra, Trash Tactician; Outcaster
  Trailblazer; 2026-10-13), and the counters a bare tap stores and a trigger cashes for any colour
  (Coalition Relic; 2026-11-10).
- The free extra mana of an enchanted land (Blighted Burgeoning, Buried in the Garden), and free
  mana handed to "target player" (Bigger on the Inside, The Warring Triad) (2026-10-15).
- Nor one mana of any colour only when the card returned is green (Tamiyo, Inquisitive Student;
  2026-10-16).

## Treasures

- A TREASURE of yours is a Lotus Petal in token form and fixes however many you get; the count
  decides only whether it also ramps (2026-09-18). So does a card TYPED Treasure that cracks itself
  (Buried Treasure, Courier's Briefcase; 2026-10-15), a creature included (Goldhound; 2026-11-09).
- A GOLD token is a Treasure by another name (Gild, King Macar, the Gold-Cursed, The First Iroan
  Games, Curse of Opulence; 2026-12-24).
- Not a Treasure a TOKEN the card creates will make: it is the token's (There and Back Again's
  Smaug; Fable of the Mirror-Breaker's Goblin Shaman; 2026-09-29).
- Not a Treasure handed to somebody else (An Offer You Can't Refuse, Erestor of the Council,
  Blooming Blast's gift; 2026-10-15), a Treasure maker lent for a turn (Furnace Reins; 2026-10-16),
  Treasures an opponent creates (Ingenious Mastery; 2026-11-12), or a sentence of its own, "They
  create a Treasure token", after an effect aimed at an opponent (Vraska, the Cutting Glare;
  2026-12-12). "Whenever a player casts their first spell each turn, they create a Treasure token"
  is each player's, yours among them, and keeps the tag (Pain Distributor).

## Lands given colours or types

- ONE mana of any colour GRANTED TO LANDS is a land's colour and fixes (Dune Chanter, Greenhouse,
  Preston Garvey, Minuteman; 2026-09-29), and so does a choice of colours granted to a target land
  (Spara's Adjudicators; 2026-10-15). Three of one colour is Ramp (Tectonic Split).
- Lands made EVERY basic land type (Leyline of the Guildpact, Energybending, Omo, Queen of Vesuva;
  2026-10-15); a target land made the basic land type OF YOUR CHOICE, any land or one of yours
  (Mystic Compass, Jinx, Unstable Frontier; 2026-12-18); ONE basic land type ADDED to every land,
  "Each land is a Swamp in addition to its other land types", symmetric or yours alone (Yavimaya,
  Cradle of Growth; Blanket of Night; Swampbenders; Urborg, Tomb of Yawgmoth; Stormtide Leviathan;
  2026-11-10).
- An Aura that makes its land the basic type chosen as it enters (Phantasmal Terrain, Convincing
  Mirage; 2026-12-20), or several basic types at once (Lush Growth's "Mountain, Forest, and
  Plains"; 2026-12-17).
- A land tapped for mana that produces the colour OF YOUR CHOICE instead (Harvest Mage, Pulse of
  Llanowar; 2026-12-17).
- Not a type that REPLACES, which takes colours away (Blood Moon's "Nonbasic lands are Mountains",
  Celestial Dawn's "Lands you control are Plains"), nor ONE land made a fixed type, by a target or
  an Aura (Xolatoyac, the Smiling Flood; The Flood of Mars; Evil Presence), nor one fixed colour
  produced instead (Deep Water) (2026-12-20).

## Permissions

- A permission to SPEND MANA AS THOUGH it were any type or colour, riding on what the card does, is
  not this tag (Abstruse Appropriation, Outrageous Robbery, Case File Auditor, Ixhel, Scion of
  Atraxa; 2026-09-29), of one colour as any (Grell Philosopher, Quicksilver Elemental; 0 of 3
  reviewed tagged; 2026-11-10), or of snow sources on the cards the card itself exiled (Draugr
  Necromancer; 2026-11-12).
- Unless the permission is the whole activation, paid in mana (North Star; 2026-09-29).

## Other borders

- RAMP is the mana you did not have: a land onto the battlefield, a free source, a Treasure several
  at a time. A card that does both carries both.
- FILTER does not take a land kept out of a few: that is this tag.
- The name is ManaFixing, not Fixing, which read as "fixing what?" (mana or hand); old "Fixing" tags
  still parse.

## Measured and rejected

- The storage wording "X mana in any combination of {W} and/or {U}" off a storage land: it added
  Burnt Offering (a sacrifice) and Vivi Ornitier ({0}), Ramp by hand without this tag (0 of 2
  tagged; 2026-12-12).
