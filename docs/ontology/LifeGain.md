# LifeGain

The rulings for `CardEffect.LifeGain` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

YOU GAIN LIFE again and again, even one, or four or more at once, or an amount that grows
(2026-12-25). Soul Warden is the card: the tag looks for what feeds a life gain deck. Out: a rider
of one to three life; life an opponent gains; a card that only rewards the gain.

## In

- AGAIN AND AGAIN, one included: a trigger, an activation, a loyalty ability that adds, a drain
  (Soul Warden, Honden of Cleansing Fire, Queza, Augur of Agonies; 2026-12-25). Extort too, whose
  gain is in the reminder text alone (Syndic of Tithes; 2026-12-25).
- ONCE, four or more (Sacred Nectar, Ribbons of Night), or an amount that grows (Dwarven Priest,
  Martyr of Sands) (2026-12-25).
- LIFELINK printed on the card or given for good (Vampire Nighthawk, Basilisk Collar, Teysa Karlov),
  or of a big TOKEN that stays, three power or more (Mechtitan Core) (2026-12-26).

## Out

- One to three life ONCE, also when the card is used up or dies for it (Lightning Helix;
  2026-12-25).
- Lifelink for a TURN (Swift Justice), of a SMALL token (Queen's Commission) or of one that leaves
  at the end step (Hungry for More) (2026-12-26). Food (2026-12-25).
- Life the VICTIM's controller gains (Swords to Plowshares) and life for each player (Fall to Earth)
  (2026-12-25).

## Tribes

- Life only a tribe brings is out: when another member does something or is cast (Righteous
  Valkyrie, Bishop of Wings, Circle of Confinement), and lifelink lent only to a tribe (Sokka's
  Charge, Valko Indorian) (2026-12-26).
- In: a card that makes the tribe (Ardyn, the Usurper's Demons), or is of it and says "a" (Sanctum
  Seeker) (2026-12-26).
