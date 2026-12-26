# RemovePermanent

The rulings for `CardEffect.RemovePermanent` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

Somebody else's permanent of ANY type, chosen by YOU, taken off the battlefield for good: destroyed,
exiled (also until the card that exiled it leaves), shuffled into its owner's library, phased out
for as long as you keep the card, or turned into a Treasure (2026-11-08). Vindicate is the card. Any
type means the card says "permanent", narrowed or not; chosen by you means a target, a pool you
name, or a vote you cannot lose. Out, each with its why below: a LIST of types; a token alone; a
permanent you own or control; a blink; an edict, where they choose; an exile its owner may play, a
return to hand or near the top of a library (Bounce); a permanent card in a graveyard.

## Any type

- "Target permanent" and "target NONLAND permanent", in any count: "destroy up to three OTHER target
  nonland permanents" (Soul of Emancipation; 2026-10-15).
- Narrowed by what it is NOT, or as LEGENDARY: "target noncreature, nonland permanent" (Thief of
  Existence), "noncreature permanent" (Extinguisher Battleship), "target legendary permanent"
  (Commander Sofia Daguerre) (2026-10-15).
- A COLOUR: "destroy target red permanent" answers whatever is in the way, and that breadth is the
  point even when you would usually aim it at a creature (Active Volcano, Flash Flood, Northern
  Paladin, Southern Paladin, the Elemental Blasts; 2026-09-20). A colour COUNT is the same, "exile
  target monocolored permanent" (Vanishing Verse; 2026-11-12); multicolored and colorless were tried
  beside it and moved no card.
- A MANA VALUE that names the victim, "an amount of {E} equal to target nonland permanent's mana
  value. When you do, destroy that permanent" (Behemoth of Vault 0; 2026-11-08).

## Chosen by you

- A pool you name is your choice as a target is: one nonland permanent per opponent chosen by you
  and one of them destroyed at random (Chaos Defiler; 2026-11-05), or a pool named in one go, marked
  with counters or targeted (Haphazard Bombardment, Capricious Efreet, Wild Swing; 2026-12-23); the
  victim's card type set by a permanent you chose, "chooses a permanent they control that shares a
  card type", then sacrificed (Fatal Grudge; 2026-10-15); permanents chosen among your opponents'
  (The Legend of Yangchen; 2026-11-08).
- A VOTE is your choice when your vote always ends at least tied for most, "each player votes for a
  nonland permanent you don't control. Exile each permanent with the most votes or tied for most
  votes" (Council's Judgment; 2026-12-13).
- Not an EDICT, where THEY choose: "each opponent sacrifices a nonland permanent of their choice"
  (Shard of the Void Dragon, Throne of the Grim Captain), "sacrifices half the nonland permanents
  they control of their choice" (Lord Xander), an opponent who MAY sacrifice, a punisher (Braids,
  Arisen Nightmare; Torment of Hailfire and Torment of Scarabs, like Perforating Artist, are Discard
  and Burn; 2026-12-25), and annihilator (2026-11-08).

## For good

- Exiled until the card that exiled it leaves the battlefield, the O-ring family, when what it names
  is a nonland permanent (Web Up, Seam Rip, Banishing Light; 2026-09-19). The card's own name in
  "until this creature leaves" is not the creature it answers (Deputy of Detention, Angel of
  Sanctions, Sundering Archaic, Constable of the Realm's "up to one other"), and the same O-ring on
  an enchantment is this tag too (Aang's Iceberg) (2026-12-19).
- An Aura for ANY permanent that makes it pay its mana cost every upkeep, the tax an Aura for a
  creature makes Removal (Essence Leak; 2026-12-19).
- SHUFFLED into its owner's library, "the owner of target nonenchantment permanent shuffles it into
  their library" (Audacious Swap, Chaos Warp, Oblation), this tag alone, as a creature shuffled away
  is Removal's (2026-10-27). One target per player with the owners named after the targets, "Those
  permanents' owners shuffle them into their libraries", is the same (Guff Rewrites History;
  2026-10-30).
- PHASED OUT for as long as you control the card, "Another target nonland permanent phases out. It
  can't phase in for as long as you control this Saga" (The Phasing of Zhalfir; 2026-11-08): an
  O-ring on any permanent, though it phases back in once the Saga leaves, and Pacify beside it for
  that return, like the O-ring on a Saga (2026-12-20). The creature phased out so is Removal
  (Oubliette).
- Turned into a TREASURE by an Aura for any nonland permanent, "Enchant nonland permanent …
  Enchanted permanent is a Treasure artifact … and it loses all other abilities" (Minimus
  Containment): this tag and Pacify, without Removal (2026-11-24). The Auras that enchant a
  creature, a planeswalker or a Clue (In Too Deep) or a creature or a Food (Sugar Coat) are Removal
  and Pacify, not this tag.

## Not for good

- An exile its OWNER MAY PLAY or cast for as long as it stays exiled is a bounce with a tax, like
  airbend and Prowl, and Bounce (Soul Partition, Aerial Extortionist, Release to the Wind;
  2026-11-08).
- An exile handed back to the owners' hands is Bounce (The Spot, Living Portal; 2026-10-15).
- A BLINK whose return follows straight on, ", then return it" or ". Return that card" (Eldrazi
  Confluence, Mistmeadow Vanisher; 2026-10-15).

## Whose permanent

- Not a permanent YOU own or control (Despotic Scepter, Staff of Compleation, Telim'Tor's Edict, the
  blinks of Felidar Guardian and Displacer Kitten; 2026-10-15). Destroying or exiling your own at
  will is a Sacrifice outlet.

## Other borders

- A LIST of types, "target artifact, creature, or enchantment", is Removal and Disenchant: all 21
  reviewed cards so written carry no RemovePermanent (2026-11-08).
- Of the 101 reviewed cards tagged RemovePermanent by hand, 99 carry no Removal; the two that do,
  Molten Collapse and Witherbloom Command, have a separate creature mode (2026-11-06).
- "Target permanent", which can be a land, is not LandDestruction (Generous Gift, Vindicate;
  2026-11-24).
- Not a permanent CARD in a graveyard (Savvy Trader, Split the Spoils; 2026-10-15).
- Not a TOKEN alone, "destroy target token" (Kraul Whipcracker, The Ruinous Wrecking Crew;
  2026-12-13).
