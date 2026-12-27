# GraveyardHate

The rulings for `CardEffect.GraveyardHate` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A graveyard that can be another player's emptied, never filled or made useless (2026-12-25).
Tormod's Crypt is the card. It answers Reanimate and Regrowth. Out: your own graveyard spent as a
price; a card of theirs cast or put onto the battlefield, which is a use of it; one creature exiled
as it dies, which is Removal's.

## In

- Cards EXILED from any graveyard, one at a time too, as a cost or beside something else (Scavenging
  Ooze, Withered Wretch, Carrion Imp, Night Soil), and the whole of it (Bojuka Bog, Farewell)
  (2026-12-25). Also when the card is then copied or can be cast from exile (Dimir Doppelganger,
  Dire Fleet Daredevil): it has left the graveyard.
- The card chosen from "graveyard or hand" (Memory Leak), and the same-name search that STARTS from
  a graveyard (Surgical Extraction, Extirpate) (2026-12-25).
- Exiled BEFORE it gets there, always: a replacement (Leyline of the Void, Kalitas, Dryad Militant)
  or a trigger (Planar Void, Patron of the Vein) (2026-12-25), also when the card then uses what it
  took (Koh, the Face Stealer; 2026-12-27).
- Cards there that CANNOT BE USED (Ground Seal, Yixlid Jailer, Ashes of the Abhorrent, Grafdigger's
  Cage; 2026-12-25).
- Back into the LIBRARY, target player's or a card of any graveyard (Gaea's Blessing, Junktroller;
  2026-12-25).

## Out

- Your own graveyard, exiled or shuffled (delve, Feldon's Cane, Yawgmoth's Agenda; 2026-12-25).
- A spell exiled as it is countered (Dissipate), a creature that would die THIS TURN (Anger of the
  Gods), a card put on TOP of the library (Noxious Revival) (2026-12-25).
- Creatures exiled as they die when the ones exiled before go back to the graveyard: one is out at a
  time (Mimic Vat; 2026-12-27).
- A price the others MAY pay with their graveyard (Carrion Rats, Grip of Amnesia; 2026-12-25).
- The same-name search that starts elsewhere (Eradicate, Cranial Extraction, Slaughter Games;
  2026-12-26).
- Hands and graveyards shuffled together, for everybody (Timetwister, Day's Undoing; 2026-12-26).
- Their card cast from the graveyard, or reanimated (Memory Plunder, Wrexial; 2026-12-26).
