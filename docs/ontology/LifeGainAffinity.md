# LifeGainAffinity

The rulings for `CardEffect.LifeGainAffinity` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The card PAYS YOU FOR GAINING LIFE (2026-12-26). Ajani's Pridemate is the card. The gain itself is
LifeGain: a card that does both has both tags (Ocelot Pride).

## In

- EACH TIME you gain life, or lose or gain it (Archangel of Thune, Lyra, Archangel of Dawn;
  2026-12-26).
- IF YOU GAINED life this turn, or as much as you gained (Resplendent Angel, Gumdrop Poisoner;
  2026-12-26).
- MORE LIFE than what is written, or something else instead of it (Boon Reflection, Lich;
  2026-12-26).
- A LIFE TOTAL nobody has without gaining some: twenty-five or more, above the starting one, or a
  price that high (Felidar Sovereign, Ayli, Eternal Pilgrim, Aetherflux Reservoir; 2026-12-26).

## Out

- Life gained with NO PAYOFF (Soul Warden): LifeGain alone (2026-12-26).
- What the OPPONENTS gain, punished or used (Tainted Remedy, Kavu Predator, Punishing Fire;
  2026-12-26).
- An amount EQUAL TO YOUR LIFE TOTAL (Serra Avatar): it is already large at the start of the game
  (2026-12-26).
