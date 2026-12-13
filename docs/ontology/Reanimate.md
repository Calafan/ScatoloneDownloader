# Reanimate

The rulings for `CardEffect.Reanimate` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

ANOTHER nonland PERMANENT comes back FROM THE DEAD onto the battlefield under YOUR control without
its mana cost paid (2026-11-06): out of a graveyard, or out of an exile of the dead, a card exiled
from a graveyard or a creature exiled as it dies or instead of dying. Reanimate is the card. It
counts under any cap, for one turn only, as a token copy and with a real alternative cost. Out, each
with its why below: a land; a card bringing itself back; one put under its owner's or another
player's control; a blink, a library and a milled card; a cast that pays the cost; a return only a
creature type can use; a save held up for what died this turn.

## What comes back

- Any nonland PERMANENT card, not only a creature: an artifact, an enchantment, a Vehicle (Brilliant
  Restoration, Greasefang, Okiba Boss, Argivian Restoration; 30 of 35 reviewed tagged; 2026-11-06).
- An Aura or Equipment card put onto the battlefield attached, from your hand or graveyard (Danitha,
  Benalia's Hope; Vault 101: Birthday Party; Liberated Livestock; 2026-11-06).
- A TOKEN COPY of a permanent card in a graveyard or exiled from one, since a permanent enters as
  the card would (2026-11-06): Cursecloth Wrappings' embalm, Ardyn, the Usurper, Coiling Rebirth,
  Mordor on the March, Abyssal Harvester; Anikthea, Hand of Erebos's enchantment, Tamiyo, Compleated
  Sage's nonland permanent card, the artifact card of Leonardo da Vinci and Osgir, the
  Reconstructor, the creature or Equipment card of Nahiri, the Unforgiving.
- Not a creature that BECOMES a copy of a card exiled from a graveyard: nothing enters (Mimeoplasm,
  Revered One; Lazav, Wearer of Faces; 2026-11-06).
- Not a token copy of THIS creature (Uchuulon) or of a creature token you control, populate's
  (Selesnya Eulogist): it copies nothing that was in the graveyard (2026-11-06).
- A LAND is not this tag (1 of 7 reviewed tagged; 2026-11-06). It is Ramp only when the card filled
  the graveyard itself.

## Without paying

- Under ANY CAP on the mana value or the power, whatever sets it: Cheat refuses a cap, this tag does
  not (62 of 62 reviewed capped returns tagged; Nissa of Shadowed Boughs's "mana value less than or
  equal to the number of lands you control"; 2026-11-24).
- For ONE TURN, the card given back to the hand at the end step (Greasefang, Okiba Boss; Swift
  Warkite; 2 of 2 reviewed; 2026-11-06), which Cheat refuses as a borrowed creature.
- With a real ALTERNATIVE cost paid for another card, Anrakyr the Traveller's life "rather than
  paying its mana cost" (2026-11-06); not a card casting ITSELF that way (Scourge of Nel Toth).
- A card CAST FREE from your graveyard when it lands a permanent, which is Regrowth as well
  (Counterpoint; Shiko, Paragon of the Way's copy; 2026-11-08).
- Not a cast from the graveyard that PAYS the cost: that is Regrowth (Noctis, Prince of Lucis's
  artifacts; 15 of 21 reviewed untagged, the 6 tagged returning a creature to the battlefield as
  well; 2026-11-06).

## From the dead

- Out of ANY graveyard. Out of an opponent's it is this tag alone, never Steal, because a card in a
  graveyard is no permanent (Necromancy, Coffin Queen, Ashen Powder, Geth's Summons, Grasping
  Tentacles, Thrilling Encore, Supper for Spiders; 2026-11-08).
- Out of an EXILE OF THE DEAD (2026-11-06): a card this card exiled from a graveyard (Ghost Vacuum;
  Yggdrasil, Rebirth Engine; Winter, Cynical Opportunist's permanent card; Savior of Ollenbock's
  creature card, put back when it leaves), or a creature exiled as it dies or instead of dying
  (Purgatory, The Darkness Crystal; Gisa, Glorious Resurrector).
- Not an exile OFF THE BATTLEFIELD, whatever comes back after it (2026-11-06): your own creature
  blinked (Cold Storage, Safe Haven, Synod Sanctum, Northampton Farm); an opponent's creature taken,
  which is Steal (Sothera, the Supervoid; Profane Procession; Sisters of Stone Death).
- Not a LIBRARY: cards exiled only from the top of one (Journey to the Lost City; 2026-11-06), and a
  spell cast free from among the cards an opponent exiled from their library, graveyard and hand at
  once (Crabomination, Discard alone; 2026-11-10).
- Not a card MILLED and put onto the battlefield, at once or later in the turn: it comes off the
  library and never died, whoever was milled and however the sentence is written (Gyruda, Doom of
  Depths' "from among the milled cards", The Cyber-Controller's and Random Encounter's "milled this
  way", Vorinclex // The Grand Evolution, Bramble Familiar // Fetch Quest; 2026-12-13). A card put
  into a graveyard "from anywhere", dying among the ways, and then put onto the battlefield keeps
  the tag (Lorcan, Warlock Collector; 2026-11-08).
- A creature that DIES and comes back: every creature of yours that dies (Valkyrie's Call;
  2026-10-13), a creature put into your graveyard returned (Angelic Renewal; 2026-10-16), and the
  Aura that says "when enchanted creature dies, return that card / it to the battlefield under your
  control" (False Demise, Minion's Return, Necrogen Communion, Unhallowed Pact, Unholy Indenture,
  Shade's Form, Changing Loyalty; 2026-12-12).

## Whose control

- Under YOUR control. Not a card put back under its OWNER's control or handed to an opponent
  (Immortal Obligation, Mysterious Limousine, Vault 13: Dweller's Journey, Mechtitan Core's cards
  exiled with the Vehicle and returned "tapped under their owners' control"; 2026-11-06), nor the
  Aura that returns the creature to its owner (Abduction, which is Steal; Fungal Fortitude) or a
  creature card the OTHER players return, "each other player may return a creature card from their
  graveyard to the battlefield" (Enslaved Horror) (2026-12-12).
- "Each player" returns one, you among them, and keeps the tag (Exhume, All Hallow's Eve, Living
  Death's mass swap; 2026-12-12).
- Not a return any player can buy off: Aether Rift's random discard returned "unless any player pays
  5 life" (Burn alone; 2026-12-12).

## The card itself

- A card bringing ITSELF back is never this tag, by unearth, escape, an activation from the
  graveyard or a death trigger (Helbrute, Wave of Rats, Lunar Hatchling, Balustrade Wurm,
  Bloodfeather Phoenix, Necrosavant, Skeleton Crew; 2026-10-13), an Aura returning itself from its
  owner's graveyard among them (Traveling Plague, Necrotic Plague; 2026-12-12).

## Held up

- What died THIS TURN brought back by a card you HOLD UP, an instant or an activation, is a save
  after the fact and Protection alone (Brought Back; Othelm, Sigardian Outcast; Gerrard's Hourglass
  Pendant; Revivify; Faith's Reward; 2026-11-12).
- A TRIGGER is not held up and keeps the tag: "When Gerrard dies" (Gerrard, Weatherlight Hero),
  "Whenever Moira deals combat damage" (Moira, Urborg Haunt) (2026-11-12), and the Aura of the dying
  creature, flash or not (Changing Loyalty, Protection as well; 2026-12-12). So do the cards put
  from another player's graveyard under your control, whatever died this turn (Thrilling Encore,
  Grim Return, Supper for Spiders; 2026-11-12).

## Wordings

Each read on the reviewed cards that say it, all tagged by hand:

- a long list before "from"; "OF your graveyard" (Shallow Grave); a PUT of a described or permanent
  card; the Aura that brings back the card it enchants (Animate Dead); the verb first (Squirming
  Emergence); hand or battlefield (Zuko's Conviction); cards chosen in a graveyard (Afterlife from
  the Loam); a search of the library and/or the graveyard (2026-10-13);
- several creature cards chosen and returned "each of them" or "two of them at random" in the next
  sentence (Sinister Waltz, The War in Heaven); ALL the cards of a kind, the verb first (Gerrard,
  Weatherlight Hero) (2026-11-06);
- a permanent card CHOSEN in a graveyard and then put (Breach the Multiverse's "a creature or
  planeswalker card in that player's graveyard. Put those cards", Grim Return, Scrounge; 2026-11-08)
  or RETURNED (Drana, the Last Bloodchief; 2026-11-29);
- the targets first and "put them onto the battlefield under your control" two sentences later
  (Command the Dreadhorde; 2026-11-12);
- the zone after "onto the battlefield", "from your hand or graveyard" (Nissa of Shadowed Boughs;
  2026-11-24);
- "return the chosen cards to the battlefield tapped", two chosen and a creature sacrificed
  (Victimize; 2026-12-12).
- Not a return that depends on an IF, with the hand otherwise: Bortuk Bonerattle is Regrowth alone
  (2026-11-29).

## Tribes

- A return only a creature TYPE can use is not this tag, since it needs a tribal deck (2026-10-15):
  a type card (Admiral Brass, Unsinkable's Pirate card; Kastral, the Windcrested's Bird creature
  card), an Assassin whose token copies follow it (Altaïr Ibn-La'Ahad), a cost only OTHER members of
  the type pay (Gravespawn Sovereign's five Zombies, Meanders Guide's other Merfolk), and a type
  SHARED with another creature (2026-10-30).
- Not a tribe: a type CHOSEN as the card is played, "of that type" after the choice, which is any
  creature (From the Rubble, Haunting Voyage, Bloodline Bidding; 2026-10-30); a tribal trigger the
  card fires ITSELF (Vulpine Harvester, a Phyrexian; 2026-10-15); an exclusion (Junji, the Midnight
  Sky's non-Dragon), any creature in the same sentence (Thwart the Grave), a Vehicle, Spacecraft or
  Cave card, ONE creature of the type (Slimefoot and Squee's Saproling), a type the card makes
  tokens of (Rat King, Verminister) (2026-10-15); a Saga card, an enchantment as a Vehicle is an
  artifact (Rydia, Summoner of Mist; 2026-11-06).

## Other borders

- The HAND and a LIBRARY are Cheat's, the graveyard is this tag's (2026-09-18). A card put from
  "your hand or graveyard" is this tag, and Cheat only by Cheat's own rules: Danitha, Benalia's Hope
  is both, Swift Warkite (borrowed) and Nissa of Shadowed Boughs (capped) are not.
- Back to the HAND is Regrowth, and so is a cast from the graveyard that pays the cost.

## Open

Ruled 2026-12-13 and not read by the code yet: three cards the milled-card rule in From the dead
keeps out. They move with the store in the tag's next ontology session.

- Helm of Obedience, "Target opponent mills a card, then repeats this process until a creature card
  or X cards have been put into their graveyard this way … put one of them onto the battlefield
  under your control", Reanimate and Mill by hand, to keep Mill alone and be handed back.
- Colossal Grave-Reaver, "Whenever one or more creature cards are put into your graveyard from your
  library, put one of them onto the battlefield", Reanimate by hand, to be untagged and handed back.
- Captain N'ghathrod, "At the beginning of your end step, choose target artifact or creature card in
  an opponent's graveyard that was put there from their library this turn. Put it onto the
  battlefield under your control.", Reanimate and Mill by hand, to keep Mill alone and be handed
  back.
