# Steal

The rulings for `CardEffect.Steal` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

Somebody else's PERMANENT taken (2026-11-08): you gain control of a permanent another player
controls, for a turn (Ray of Command, Act of Treason) or for good (Control Magic is the card), an
EXCHANGE of two included (Juxtapose, Political Trickery), and a permanent of theirs exiled and then
yours (Abstruse Appropriation, Sothera, the Supervoid). Two shapes are kept beside the permanent,
each with its why below: the PLAYER controlled for a turn, and a countered spell put onto the
battlefield under your control. Out, each with its why below: a CARD of theirs played, which is
CardAdvantage at most; their graveyard, their library and their life total, which belong to other
tags; an Aura moved; what you own taken back; a permanent given away; what a token does.

## Permanents taken

- "Gain control of" and "exchange control of" (Ray of Command, Act of Treason, Control Magic,
  Abduction), the exchange being a theft you paid for (Juxtapose, Legerdemain, Political Trickery,
  Trade the Helm, Gauntlets of Chaos; 2026-11-08).
- The victim sits in front of a verb that is yours: "untap target creature AN OPPONENT CONTROLS and
  gain control of it" (Ray of Command, Magus of the Unseen; 2026-09-19).
- A permanent of theirs exiled and then cast by you (Abstruse Appropriation; 2026-10-16).
- Not "AS LONG AS you control enchanted creature", a condition on the Aura's own creature (Mishra's
  Domination, Buff alone; 2026-11-03).
- An ability an Aura gives to its creature speaks for that creature's controller: "target opponent
  gains control of this creature" hands their creature to you (Custody Battle; 2026-12-20).

## The player

- The PLAYER controlled during their next turn or combat (Mindslaver, Worst Fears, Secret of
  Bloodbending, The Dominion Bracelet, Sorin Markov, Construct a Cosmic Cube; 2026-11-08): for that
  turn every permanent of theirs is yours to run. Not a player controlled only to play a card of
  theirs (Word of Command; 2026-11-08).

## Spells

- A countered creature or artifact put onto the battlefield under your control ends as a permanent
  of theirs on your side (Desertion; 2026-11-08). Their spell exiled and then cast by you is a card
  of theirs played, not this tag (Smirking Spelljacker, Gale's Redirection; 2026-11-08).

## Cards of theirs

- A CARD of theirs played out of their library, hand or graveyard is CardAdvantage at most and never
  this tag (Outrageous Robbery, Laughing Jasper Flint, Crabomination, Deluxe Dragster, Tinybones,
  Bauble Burglar, Opposition Agent; 2026-11-08), a card exiled from a graveyard and then cast
  included (Savvy Trader; 2026-10-16).
- Reanimating out of an opponent's graveyard is Reanimate alone, whose graveyard it is no longer
  matters (Necromancy, Coffin Queen, Ashen Powder, Geth's Summons; 2026-11-08).
- Bribery's creature card searched out of an OPPONENT'S library is Cheat, a chosen card with its
  cost skipped (Inevitable Betrayal; 2026-11-08).
- An exchange of life totals is life the opponent loses, Burn (Mirror Universe, Mister Negative,
  Psychic Transfer, Profane Transfusion; 2026-11-08).
- A token copy of their creature is a body you made, Tokens (Echo Chamber; 2026-09-19).

## Whose permanent

- What you OWN taken back is nobody's (2026-11-08): Coveted Falcon's "target permanent you own but
  don't control", The Fall of Lord Konda's "each player gains control of all permanents they own",
  Brand, Homeward Path, Trostani Discordant.
- Somebody else's AURA moved changes nobody's control and earns no tag (Enchantment Alteration,
  Crown of the Ages; 2026-11-08), nor an Aura you control moved (Codsworth, Handy Helper;
  2026-10-14).
- GIVING a permanent AWAY is the mirror image (2026-09-19): paid as a price (Jinxed Idol, Witch
  Hunt's "target opponent chosen at random", Rainbow Vale, Chaos Lord, Stiltzkin, Moogle Merchant),
  suffered for missing an upkeep (Rohgahh of Kher Keep, Emberwilde Djinn), negated (Guardian Beast).
  The subject sits immediately in front of the verb. So are "an opponent OF YOUR CHOICE gains
  control of it" (Khârn the Betrayer; 2026-11-08), "another player of your choice may gain control
  of that permanent" and "that source's controller gains control of this creature" (Stardew Valley,
  Crag Saurian; 2026-12-20), "the attacking player" and "the player to your right" (Contested Game
  Ball, Hithlain Rope; 2026-10-14), and "Gain control of this creature … Only your opponents may
  activate this ability" (Oft-Nabbed Goat; 2026-12-12).
- Given away as well to the controller of what the card answered or hit (Act of Authority, Shuriken)
  and to the attacker who draws first, "that player draws three cards and gains control of this
  artifact" (Coveted Jewel) (2026-12-24). Turf War passes the players' LANDS around, not itself, and
  is this tag (2026-12-24).

## Tokens

- What a TOKEN the card makes does afterwards is the token's, as for Burn and Mill: Wake the
  Dragon's Dragon, "Whenever this token deals combat damage to a player, gain control of target
  artifact that player controls", is Tokens alone (2026-12-13).
