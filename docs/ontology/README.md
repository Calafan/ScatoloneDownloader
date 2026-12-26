# Effect ontology

One file per `CardEffect` member, in declaration order: the rulings of the tag as they stand today,
its definition, how it counts, which cards are in and out, its borders with the other tags, what was
measured and rejected, what is still open. Each rule carries the date of its latest decision; how it
got there is in the git history. These files are the canonical record of the rulings. Rulings that
cut across every tag (a card earns a tag only for what it does on its own; the effects deliberately
absent) are in the `<summary>` of [`CardEffect.cs`](../../ScatoloneDownloader/Mtg/CardEffect.cs).
The one-line tooltips are in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

- [Tokens](Tokens.md)
- [Removal](Removal.md)
- [Counter](Counter.md)
- [RemovePermanent](RemovePermanent.md)
- [Wipe](Wipe.md)
- [Bounce](Bounce.md)
- [Ramp](Ramp.md)
- [Disenchant](Disenchant.md)
- [Discard](Discard.md)
- [CardAdvantage](CardAdvantage.md)
- [Filter](Filter.md)
- [Reanimate](Reanimate.md)
- [Buff](Buff.md)
- [Protection](Protection.md)
- [Burn](Burn.md)
- [Sacrifice](Sacrifice.md)
- [Steal](Steal.md)
- [Tutor](Tutor.md)
- [ManaFixing](ManaFixing.md)
- [Pacify](Pacify.md)
- [LandDestruction](LandDestruction.md)
- [Mill](Mill.md)
- [Regrowth](Regrowth.md)
- [Redirect](Redirect.md)
- [Fog](Fog.md)
- [Cheat](Cheat.md)
- [Clone](Clone.md)
- [ExtraTurn](ExtraTurn.md)
- [DeathAffinity](DeathAffinity.md)
- [LifeGainAffinity](LifeGainAffinity.md)
- [LifeGain](LifeGain.md)
- [Tax](Tax.md)
- [GraveyardHate](GraveyardHate.md)
