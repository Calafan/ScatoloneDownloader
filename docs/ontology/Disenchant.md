# Disenchant

The rulings for `CardEffect.Disenchant` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

An ARTIFACT or an ENCHANTMENT that is not a creature and can be somebody else's, named by its type
(artifact, enchantment, or Aura), leaves the battlefield for good: destroyed, exiled (also until the
card that exiled it leaves), shuffled into or put on the bottom of its owner's library, or
sacrificed to an edict; one, several or all, as long as a mass blow does not take the creatures too
(2026-11-10). The card is Disenchant, "Destroy target artifact or enchantment." Out, each with its
why below: a blow that takes the creatures with it, which is Wipe; an artifact CREATURE, which is
Removal; your own; a "target permanent"; a subtype other than Aura; a CARD in a graveyard; an exile
that comes back.

## Counts and verbs

- Any count and any verb: "destroy target artifact", "destroy UP TO ONE target artifact", "destroy X
  target artifacts", "exile TWO target artifacts", "destroy ANOTHER target artifact" (2026-09-19),
  "any number of target" artifacts (Rampaging Yao Guai; 2026-10-16).
- The mass form that leaves the creatures alone (Shatterstorm, Tranquility, Serenity, Seeds of
  Innocence; 2026-09-19). Structural Assault destroys the artifacts alone and only then deals damage
  to the creatures (2026-09-19).
- The type the card lets you CHOOSE (Season of Gathering; 2026-10-16).
- A second target after "and", "destroy up to one target planeswalker and up to one target artifact"
  (Sword of Sinew and Steel, Convert to Slime; 2026-11-06).
- The permanent every player may choose, "starting with you, each player may choose an artifact or
  enchantment you don't control. Destroy each permanent chosen this way" (Druid of Purification), as
  you choose one for each opponent (Ultimate Magic: Meteor) (2026-11-06).
- A target permanent destroyed when it turns out to be an artifact, "Tap target permanent. If it's
  an artifact, destroy it" (Topple the Statue; 2026-11-12).
- The noun after two other items, "exile target Spirit, creature with disturb, or enchantment"
  (Thraben Exorcism; 2026-11-24).
- The noun after a colour, "exile target multicolored creature or multicolored enchantment" (Radiant
  Purge; 2026-12-24).
- The SOURCE of the ability it counters, when the card names its type, "target activated ability
  from an artifact source … destroy that artifact" (Ouphe Vandals, Green Slime; 2026-12-24). Teferi's
  Response destroys any permanent whose ability it counters and names no type: it is not this.

## Edicts

- An EDICT aimed at an artifact answers one, as the creature edict is Removal (Pick Your Poison,
  Gaius van Baelsar; 2026-09-19), on "each other player" as well (Shattergang Brothers; 2026-12-23),
  and so does the edict repeated for another noun, "then repeat this process for an enchantment and
  a planeswalker" (Invoke Despair; 2026-11-06).
- The edict that EXILES is the same, "target opponent exiles an enchantment they control" (Debt to
  the Kami, Early Winter; 2026-10-15).
- An edict whose victim CHOOSES among types counts for each type it names (Mire in Misery's "a
  creature or enchantment of their choice", Pyretic Prankster's "an artifact or creature";
  2026-12-13). With a LAND among the choices no type is forced, since every player has a land to
  give, and it is not this (Braids, Cabal Minion's "an artifact, creature, or land of their
  choice"; 2026-12-13). A land sacrificed WITH the artifact is no choice (Structural Collapse).
- Not a sacrifice watched by "whenever an opponent sacrifices", which is a trigger and no edict
  (Vengeful Tracker; 2026-10-16).

## For good

- Exiled until the card that exiled it leaves the battlefield is gone for good, and the O-ring
  family splits on what it NAMES: "exile target ARTIFACT or creature … until this leaves the
  battlefield" is this tag (Mystical Tether, Detention Chariot, Trapped in the Screen, Earth Kingdom
  Jailer), "exile target nonland PERMANENT" is RemovePermanent (Web Up, Seam Rip, White Auracite)
  (2026-09-19).
- Shuffled into its owner's library (Cathartic Parting; 2026-10-16), or put on the BOTTOM of it,
  "put target enchantment on the bottom of its owner's library" (Mystic Repeal, Banishing Stroke,
  Hide // Seek, Natural Obsolescence; 2026-11-24).
- Not a SAGA that exiles an artifact and RETURNS it at a later chapter, which is Pacify alone: "I —
  Exile up to one target nontoken artifact or creature. … III — Return the exiled card" (The Measure
  of a Man; 2026-11-25). A Saga that keeps some of what it exiled stays (Vault 13: Dweller's
  Journey, which returns two and puts the rest on the bottom of their libraries; 2026-11-25).
- Not a blink: an exile that returns "THOSE CARDS" to the battlefield, as "return it" or "the exiled
  cards" does (Ghostly Flicker; 2026-11-30).

## Auras

- AURA is the third noun (2026-09-19).
- An Aura ATTACHED TO a creature or a land is the answer: the Pacifism on your creature, the Utopia
  Sprawl on a land, is somebody else's enchantment (Miracle Worker's "destroy target Aura attached
  to a creature you control", Savaen Elves, Pyramids; 2026-11-10). So is every Aura attached to a
  TARGET permanent, the permanent staying (Strip Bare's "destroy all Auras and Equipment attached to
  target creature", Street Sweeper, Devout Harpist, Piety Charm; 2026-11-10).
- Not the Auras that leave WITH their permanent, "attached to them / it" (Silence the Believers,
  Gauntlets of Chaos, Flickerform), the Auras on the card itself (Hakim, Loreweaver), and a fight
  that reaches them with no target, "that creature" (Treefolk Mystic) (2026-11-10).

## Subtypes

- No subtype but Aura is read: Equipment, Vehicle, Room or Curse is a niche answer to one kind of
  permanent, not to "an artifact or an enchantment" (Molten Rebuke's "destroy target Equipment",
  Anthropede's "destroy target Room", Crash and Burn and Plow Through's "destroy target Vehicle",
  Fiery Annihilation, Ray of Ruin, Rustspore Ram, Turn to Dust, Unforge, Witchbane Orb's "destroy
  all Curses attached to you"; 2026-11-10). The Aura stays because it is the shape in which an
  enchantment takes a creature out, the answer Disenchant is for.

## Whose and what

- A SWEEPER that takes the creatures in the same breath is Wipe (Jokulhaups, Nevinyrral's Disk,
  Ultima, Death Begets Life, Wrath of the Skies; 2026-09-19).
- An artifact CREATURE is a creature, so "target artifact creature" is Removal (Chandler, Hearth
  Charm; 2026-09-19).
- Your OWN is never an answer (Rats of Rath; 2026-09-19).
- Not a CARD in a graveyard, a target one (Grave Robbers, Saruman of Many Colors, Keeper of the
  Cadence; 2026-10-16) or all of a kind, "exile all artifact and enchantment cards from all
  graveyards" (Saprazzan Bailiff, Cry of the Carnarium, Shadow of the Enemy, Kaya, Geist Hunter,
  Yggdrasil, Rebirth Engine; 2026-12-12). A sweep of the battlefield and the graveyards in one line
  is read for its battlefield (Decree of Annihilation; 2026-12-12).

## Measured and rejected

- "On the bottom of its owner's library" read alone, without the artifact or enchantment named: 1 of
  27 reviewed cards tagged (2026-11-24).
