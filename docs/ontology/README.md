# Effect ontology

One file per `CardEffect` member, in declaration order: the rulings of the tag as they stand today,
its definition, how it counts, which cards are in and out, its borders with the other tags, what was
measured and rejected, what is still open. Each rule carries the date of its latest decision; how it
got there is in the git history. These files are the canonical record of the rulings. Rulings that
cut across every tag (a card earns a tag only for what it does on its own; the effects deliberately
absent) are in the `<summary>` of [`CardEffect.cs`](../../ScatoloneDownloader/Mtg/CardEffect.cs).
The one-line tooltips are in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

One more rule holds for every tag (2026-12-26). What a card does only IF YOU CONTROL a creature
type, or if the creature is one (Arterial Flow, Avacyn's Collar), and behind a COST that several
members or another one pay (Catapult Master, Shadow-Rite Priest), earns no tag. It keeps it when it
makes the tribe itself (Skystrike Officer, Chatterfang) or becomes it, or is of it and asks for no
other one (Locthwain Lancer). A planeswalker's name ("if you control a Liliana planeswalker",
Liliana's Triumph) is no tribe. Counting a tribe ("for each Elf you control") is not a condition and
stays. A pump only a tribe gets is judged by [Buff](Buff.md)'s own rule.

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
- [Cheat](Cheat.md)
- [Fog](Fog.md)
- [GraveyardHate](GraveyardHate.md)
- [Tax](Tax.md)
- [LifeGain](LifeGain.md)
- [LifeGainAffinity](LifeGainAffinity.md)
- [DeathAffinity](DeathAffinity.md)
- [ExtraTurn](ExtraTurn.md)
- [Clone](Clone.md)
- [Draft](Draft.md)
