# Regrowth

The rulings for `CardEffect.Regrowth` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A card of YOUR graveyard, not the card itself, comes back to you as a CARD to play again
(2026-11-08): into the hand, onto the top of the library, or cast from there, also out of the exile
the card moved it to, or as a copy. Regrowth is the card. It hands back a card you still have to pay
for, where Reanimate cheats the cost: different speeds, different decks. Out, each with its why
below: the card itself; the bottom of a library; an opponent's graveyard alone; a land played; a
return only a creature type can use; a return that is a price; a card that only counts, exiles or
watches; what was put there this turn, as a copy or back to the hand.

## Where it comes back

- To the HAND (Regrowth, Raise Dead, Eternal Witness), lands included (Druidic Ritual; 10 of 11
  reviewed tagged; 2026-11-08).
- To the TOP of the library, a hand you wait one turn for (2026-09-19): the top card of your
  graveyard (Guiding Spirit; 2026-10-16), every creature of yours that dies (Mortuary's "Whenever a
  creature is put into your graveyard from the battlefield, put that card on top of your library";
  2026-12-08).
- Not to the BOTTOM: putting a card there is graveyard hate (Barkform Harvester, Chrome Companion;
  2026-09-19).
- CAST from the graveyard: reanimation for spells, bought back from the same place for the same
  reason (Edgar, Master Machinist; Festival of Embers; Noctis, Prince of Lucis; Iroh, Grand Lotus's
  flashback for every card there; 2026-09-19), a cast card DESCRIBED before "from" (Seifer Almasy,
  Sword of Once and Future; 2026-10-13), a target card you may then cast (Conduit of Worlds;
  2026-10-16), flashback granted to the instants and sorceries in graveyards (Otaria; 2026-10-16),
  the permission to play granted in quotes to the cards in your graveyard (Kethis, the Hidden Hand;
  2026-11-06), and a permanent card PLAYED from your graveyard this turn (Kaldring, the Rimestaff;
  2026-11-12).
- Not a LAND played from the graveyard: a land drop is not a cast (Icetill Explorer; 0 of 4 reviewed
  tagged; 2026-11-08).
- Out of the EXILE the card moved it to (2026-10-13): a card exiled out of your graveyard and then
  cast or played (Kaervek, the Punisher; Arcane Bombardment; Tersa Lightshatter), a card of yours
  put into the graveyard from the battlefield, exiled and then cast (Mazzy, Truesword Paladin's
  Auras; 2026-10-30), one card at random of those it exiled from your graveyard put into its owner's
  hand (Gorex, the Tombshell; 2026-11-12), the card a delve exiled returned later (Ethereal
  Forager's "return an instant or sorcery card exiled with this creature to its owner's hand";
  2026-11-24), a card exiled from any graveyard and cast later "from among cards you own exiled
  with this creature", your own cards back (Dawnhand Dissident; 2026-12-20).
- As a COPY: the copy of a nonland card cast out of the graveyard is this tag whatever it lands, and
  Reanimate as well when it lands a permanent free (Shiko, Paragon of the Way; Counterpoint;
  2026-11-08). An exile out of any graveyard whose copy is cast in a sentence of its own counts
  (Mnemonic Deluge, Wizard's Spellbook; 2026-11-06), and so does the instant an Aura enchants in a
  graveyard, copied and cast at every sorcery (Spellweaver Volute; 2026-12-23).
- Not a token copy put onto the battlefield with no cast: that is Reanimate (Anikthea, Hand of
  Erebos; Ardyn, the Usurper; Abyssal Harvester; Lorehold Archivist; 2026-11-08).

## Whose graveyard

- YOURS, and any graveyard, since yours is among them (Urabrask // The Great Work; 2026-10-16), the
  plural included: Saprazzan Bailiff's "return all artifact and enchantment cards from all
  graveyards to their owners' hands" (2026-12-12), Soulquake's "all creature cards in graveyards",
  Bounce too for the battlefield (2026-12-25); one card from there beside one creature from the
  battlefield (Rise // Fall; 2026-12-26).
- Not an OPPONENT'S graveyard alone, which shuffles their answers back rather than rebuying your own
  (Misinformation; 2026-09-19); a card cast from it (Deluxe Dragster; Tinybones, Bauble Burglar;
  2026-10-16); and a card handed back to the opponent, "return target card from an opponent's
  graveyard to their hand" (Shieldmage Advocate, Forcemage Advocate, Pulsemage Advocate, Nullmage
  Advocate, Spurnmage Advocate; 0 of 3 reviewed tagged; 2026-12-12).

## The card itself

- A card returning ITSELF to the hand is never this tag (Hammer of Bogardan, Ringwraiths, Furious
  Forebear; 2026-10-13), nor one putting itself on top of its library as it dies (Undying Beast,
  Dark Revenant; 2026-12-08).
- Nor a card giving ITSELF a second cast, flashback and its cousins (1 of 54 reviewed tagged, and
  that one by another line; 2026-09-19).

## Not a rebuy

- A return that is the PRICE of keeping the card, "sacrifice it unless you return a basic land card
  from your graveyard to your hand" (Harvest Wurm; 2026-11-08): the card is not there to buy
  anything back.
- A keyword's reminder (Deeproot Historian's "cards with retrace"; 2026-10-13).
- A cost reduction COUNTING cards in the graveyard, and a card exiled from there as an additional
  COST (Haunting Misery; 2026-09-19), an Adventure's reminder after such a cost included (Altar of
  Bhaal // Bone Offering, Reanimate for the creature it returns; 2026-11-06).
- A trigger or a draw that only WATCHES a cast (Neerdiv, Devious Diver; 2026-09-19; Laboratory
  Drudge's "if you've cast a spell from a graveyard"; 2026-11-06).
- A copy of a card put into a graveyard THIS TURN, cast at once, "Exile target nonland card in a
  graveyard that was put there from anywhere this turn. Copy it. You may cast the copy": an answer
  of the moment, not a card bought back (Reenact the Crime; 2026-12-13).
- A card put into your graveyard THIS TURN and returned to the hand: bringing back what just died
  is a save (No Rest for the Wicked, Salvager of Ruin, Night Nurse, Healer of Heroes; 2026-12-20).
  A card that was NOT put there this combat is a rebuy (Storrev, Devkarin Lich; 2026-12-20).

## Wordings

Each read on the reviewed cards that say it, all tagged by hand:

- a card put into your hand two sentences later (Cosmic Rebirth; 2026-10-16);
- a card chosen in your graveyard and returned by a d20 row, "then roll a d20 … 10—20 | Return that
  card to your hand" (Aberrant Mind Sorcerer; 2026-11-06), two cards chosen and the d20 in its own
  sentence (Song of Inspiration; 2026-11-12);
- five targets before the graveyard (Reconstruct History; 2026-11-12);
- the hand and the graveyard exchanged, which puts every card of your graveyard into your hand
  (Harness Infinity; 2026-11-24);
- target cards chosen in your graveyard and returned to the hand a sentence or two later, with no
  d20 between, even when an opponent picks which one comes back and the other is reanimated (Wake to
  Slaughter, Deliver Unto Evil, Back for Seconds, Blood for Bones; 2026-11-29);
- a card an opponent chooses in your graveyard, with no target, put into your hand a sentence or
  more later (Shrouded Lore and Forgotten Lore's "Then put the last chosen card into your hand",
  O-Kagachi Made Manifest's "defending player chooses a nonland card in your graveyard. Return that
  card to your hand"; 2026-12-20);
- the hand named before the card, "return to your hand the creature card in your graveyard with
  the greatest power" (Desecrator Hag, Storrev, Devkarin Lich; 2026-12-20).

## Tribes

- A return only a creature TYPE can use is not this tag (2026-11-08), to the hand: one tribe
  (Elderfang Ritualist and Mirkwood Elk's Elf, Tombstone, Career Criminal's Villain, Spawnbed
  Protector's Eldrazi, Mtenda Griffin, Gallifrey Stands' Doctor, Ashcoat of the Shadow Swarm), a
  list of them (Mudflat Village's "Bat, Lizard, Rat, or Squirrel"), Soulshift's Spirit, all the
  cards of a type from all graveyards (Infernal Caretaker's Zombies; 2026-12-12); to the top of the
  library (Aphetto Vulture, Unholy Grotto); and a tribal CAST (Zul Ashur, Lich Lord; Rivaz of the
  Claw; Zask, Skittering Swarmlord; Jacob Frye), from among the cards you own exiled with it too
  (Intrepid Paleontologist's Dinosaurs, Boiling Rock Rioter's Allies; 2026-12-20).
- Not a tribe: a card type, a supertype and the like (Aura, Equipment, Vehicle, Saga: Satsuki, the
  Living Lore; Dogmeat, Ever Loyal; Imperial Recovery Unit; 2026-11-06), and a tribe joined to a
  type any card can be (Arcade Gannon's "an artifact or Human spell", Nashi, Moon's Legacy's
  "legendary or Rat card"; 2026-11-08).
- The tag stays when another Regrowth stands on the card (Kami of Restless Shadows puts a creature
  card on top of its library in its other mode; 2026-11-06).

## Other borders

- Onto the BATTLEFIELD without a cast is Reanimate; a free cast of a card that can be a permanent is
  both (Counterpoint; 2026-11-08). A return that depends on an IF, with the hand otherwise, is this
  tag alone (Bortuk Bonerattle; 2026-11-29).
