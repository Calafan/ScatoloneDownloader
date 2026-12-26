# Tutor

The rulings for `CardEffect.Tutor` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The player who searches CHOOSES one card out of their whole library, or out of the sideboard
("outside the game"), and takes it out to wherever the card says: hand, top, battlefield, graveyard,
exile (2026-11-08). Demonic Tutor is the card. Out, each with its why below: what turns up at
random; the top N cards, which are Filter or CardAdvantage; a search only the other players make; a
BASIC land, a basic land TYPE or a nonbasic land SUBTYPE, which are Ramp or ManaFixing; a land the
search exiles, which is Filter; learn's Lesson.

## What the search asks for

- Anything the game names, not only "a card" and the card types (Green Sun's Zenith's creature;
  2026-09-19): a SUBTYPE (Equipment, Demon, Vehicle, Dragon), a COLOUR ("a black card, a green card,
  and a blue card"), a COUNT ("three cards"), a NEGATION ("a nonland permanent card"), a second ZONE
  ("your library and/or graveyard").
- A NAME you picked, the purest form of the tag, whether it finds another copy of itself, a combo
  piece or somebody else's payoff (Demonic Consultation, Raven Clan War-Axe, Dragonstorm Forecaster;
  2026-09-19; Spoils of the Vault; 2026-12-23), a land's name included (Tower Winder's "a card named
  Command Tower"; 2026-11-10).
- A land on one side of an "or" does not make the whole search a land search (Starfield Shepherd;
  2026-09-19): "a creature or land card" is Tutor (Analyze the Pollen, Traverse the Ulvenwald;
  2026-10-16).
- What the search asks for is read after "library … for", not anywhere on the line: a condition that
  counts "instant and/or sorcery cards in your graveyard" is no second thing searched for (Nissa's
  Pilgrimage fetches basic Forests alone and stays Ramp and ManaFixing; 2026-11-25).
- A creature TYPE or a name keeps the tag, though only a tribal deck uses it, the exception to the
  tribal rule of the other tags; a tutor behind a cost only the tribe pays does not (Shadow-Rite
  Priest, Lifespinner) (2026-12-26).

## Who searches

- You; a player you target; every player, each choosing for themselves (2026-11-08): "each player
  may search" (Noble Benefactor), "each of them searches" (Scheming Symmetry), "target player
  searches" (Varragoth, Bloodsky Sire; Auditore Ambush's "a card named Ezio, Blade of Vengeance"),
  every player tutoring instead of drawing (Maralen of the Mornsong, Mornsong Aria). A search you
  share with the opponents keeps the tag (Tempt with Discovery).
- Not a search only the OTHER players make: it is a gift, not a tutor, "each other player may
  search their library for a land card" (Hired Giant), "each opponent may search their library for
  a creature card" (Boldwyr Heavyweights), as the same gift is no Cheat and no Reanimate
  (2026-12-13).
- The target player who is yourself: "Search target player's library for up to three cards with
  flashback and put them into that player's graveyard" (Quiet Speculation; 2026-12-12). Not a search
  of an opponent's library, which hands you nothing of yours (Jester's Cap, Haunting Echoes;
  2026-12-12), nor Bribery's creature card out of an opponent's library, which is Cheat
  (2026-11-08).

## Where the card goes

- Not only to the HAND (2026-09-19): Ugin, Eye of the Storms exiles and casts them free, Goblin
  Recruiter stacks the top of the library, Foresight just exiles them.
- Not a card found, revealed and shuffled back, which goes nowhere (Grim Reminder; 2026-12-23).
- Cards searched out and exiled with nothing more thin the library: Foresight's three are Tutor and
  Filter, and so is Manipulate Fate, the same words with the draw now instead of at the next upkeep
  (2026-12-12). One card exiled to be had later is Tutor and selects nothing (Hoarding Dragon,
  Distant Memories; 2026-11-10).

## Lands

- A land that may be NONBASIC is chosen and counts, beside the Ramp or ManaFixing it already has
  (2026-11-10): "a land card" not qualified as basic (Elvish Reclaimer, Golos, Tireless Pilgrim,
  Elemental Teachings, Urza's Cave, World Map, Kura, the Boundless Sky, Wight of the Reliquary,
  Sowing Mycospawn, Primeval Titan, Expedition Map, Knight of the Reliquary, Scapeshift, Sylvan
  Scrying), an artifact landcycling's reminder (Sojourner's Companion), a land by its name (Tower
  Winder).
- Not a BASIC land ("a basic land card", "a basic Forest card"), nor a basic land TYPE, the fetch
  wording, which also finds the typed duals but is there to fix ("an Island or Swamp card"), nor "a
  land card WITH / OF EACH basic land type" (Boseiju's consolation, Gaea's Balance) and "land cards
  THAT EACH HAVE a basic land type" (Slimefoot's Survey) (2026-11-10).
- Not a nonbasic SUBTYPE: "a Desert card", "a Cave card", "basic land cards and/or Gate cards"
  search a pool as narrow as a basic type; they clean the deck, but the land is no card in use
  (Colossal Rattlewurm, Sand Scout, Cosmium Confluence, Map the Frontier, Dance of the Tumbleweeds,
  Spinewoods Armadillo, The Cave of Two Lovers, Maze's End, Gatecreeper Vine, District Guide, Open
  the Gates; 2026-11-10).
- Not a land the search EXILES, which nobody gains: it thins the library and is Filter (Mana
  Severance, Strata Scythe, Trench Gorger; 2026-11-10).

## Outside the game

- The sideboard is a library the card searches: the Wishes are Tutor (Burning Wish, Ring of Ma'rûf,
  Vivien, Arkbow Ranger, The Raven's Warning; 2026-11-08).
- LEARN is not, by its one word "Lesson": the card it fetches is a rider with a fallback (the
  rummage), and a Lesson is a pool the cube has only if you drafted it on purpose (Gnarled
  Professor, Igneous Inspiration, Academic Dispute, Cram Session, Field Trip, Guiding Voice;
  2026-11-08).

## At random

- REVEALING UNTIL a type turns up hands you whichever card was nearest the top, not one you chose
  (The Regalia, House Cartographer, Yuna's Whistle, Hei Bai, Forest Guardian, Sacred Guide;
  2026-09-19). Demonic Consultation digs for a NAME you picked and counts.
