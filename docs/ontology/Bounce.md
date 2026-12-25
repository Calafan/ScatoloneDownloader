# Bounce

The rulings for `CardEffect.Bounce` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A NONLAND permanent that can be somebody else's leaves the battlefield but stays its OWNER'S, who
has to play it again: back in hand, on or near the top of their library (their choice of top or
bottom included), or in an exile they may play it from (2026-11-08). Tempo, not removal: Unsummon is
the card. It can be somebody else's when the card aims it at a target, takes all or each of a kind,
or lets an opponent choose it among creatures. Out, each with its why below: the card itself as a
cost or a drawback; your own permanents alone; a permanent the victim picks, a land allowed; lands;
spells; CARDS in a graveyard or in exile; the bottom of the library or a shuffle, which is for good
(RemovePermanent, Removal); phasing; a blink; a commander sent to the command zone.

## Where it goes

- Back in its owner's hand, one target or all of a kind (Unsummon; 2026-11-08).
- On TOP of its owner's library (Time Ebb, Ether Well; 2026-09-29), any nonland permanent and not a
  creature alone: Disempower's "target artifact or enchantment", Set Adrift, Vanishment, Banishment
  Decree, Metamorphose, Temporal Eddy's "creature or land", Dovin's Dismissal's "up to one"
  (2026-11-08); several targets at once, "put two target artifacts on top of their owners'
  libraries" (Rebuking Ceremony), and on top when the owner may choose it to pay a price (Clash of
  Elements) (2026-12-23). Not lands alone, which are LandDestruction (Plow Under;
  2026-12-23).
- NEAR the top: second or third from the top (Deem Inferior, Lost Days, Riptide Gearhulk;
  2026-09-29) or fourth (Lost to Legend; 2026-10-14), an Aura's creature put third from the top
  (Shattered Ego; 2026-11-08), and just beneath the top X cards (Underdark Rift, Quarry Colossus,
  Unexpectedly Absent; 2026-11-24). It is a target of the card: not the card itself, as the
  God-Eternals put themselves back, nor a card from a hand (Lost Hours; 2026-09-29).
- The top or the bottom by the owner's choice, "the owner of target … puts it on their choice of the
  top or bottom" (Riverwalk Technique, Sudden Setback; 2026-09-29). The bottom alone, or a shuffle,
  is gone for good (2026-11-08).
- An exile its owner may play from: "For as long as that card remains exiled, its owner may play
  it", in either word order (Extraordinary Journey; Prowl, Stoic Strategist; 2026-10-27), and a
  nonland permanent exiled while its owner may play or cast it, a bounce with a tax like airbend
  (Soul Partition, Aerial Extortionist; 2026-11-08), even when they may only until the end of their
  next turn, played again at once (Suspend Aggression; 2026-11-08).
- An exile with time counters that gives the creature suspend, "exile target creature and put two
  time counters on it" (Suspend), "exile up to one target creature and put three time counters on
  it" (Sinister Concierge): its owner casts it again for free when the last counter comes off, so it
  is Bounce and not Removal (2026-11-24).
- A permanent exiled until the card leaves or dies and then returned to its owner's hand (Aurelia's
  Vindicator, The Spot, Living Portal; 2026-09-29); the graveyard cards exiled with it are Regrowth.
- AIRBEND where an opponent's permanent can be (Airbending Lesson, Aang, the Last Airbender,
  Avatar's Wrath; 2026-09-29).

## Whose permanent

- A clause that names one of theirs beside yours still bounces theirs (Aether Tradewinds;
  2026-09-29).
- The OWNER as the target (Hurkyl's Recall; 2026-09-29), the owner of a longer target list (Endless
  Detour) or of "up to one other target" (Plan for All Outcomes) (2026-11-08).
- What the opponents CHOOSE: the creatures each opponent chooses (Summon: Valefor; 2026-09-29), the
  creature a chosen player returns, "choose a player. They return a creature they control to its
  owner's hand" (Multiple Choice; 2026-11-24), and the same return on every player, "Each player
  returns a creature they control to its owner's hand" (Curfew; 2026-12-12).
- HALF of a player's creatures, like "return all" (Split the Party; 2026-11-24).
- A creature returned "unless its controller" pays the price, a punisher (Decoy Gambit: "unless its
  controller has you draw a card"; 2026-11-24).
- The edict that spares the OTHER of two targets, "Their controller chooses and sacrifices one of
  them. Return the other to its owner's hand": the one returned is a target of the card and its
  owner plays it again (Barrin's Spite; 2026-12-12).
- The hand may come before the permanents it takes back, "return to its owner's hand each creature
  that player controls with power greater than …" (Noetic Scales; 2026-12-08), and so may the
  owners, "return to their owners' hands all creatures …" (Engulf the Shore, Profaner of the Dead).
- Not the return each player makes at the beginning of their own upkeep (Sunken Hope, Umbilicus;
  2026-12-12).
- Not a PERMANENT the victim picks, a land allowed: they return a land and play it again, so no
  nonland permanent is forced, as a land among the choices is the way out of an edict (Teferi,
  Temporal Pilgrim's "Target opponent chooses a permanent they control and returns it to its
  owner's hand", Blizzard Specter's "That player returns a permanent they control to its owner's
  hand", Blood Clock, Words of Wind; 2026-12-13).

## What leaves

- Any nonland permanent, however the list names it: "and/or" and "non-Spirit" (Sea God's Scorn,
  Baral's Expertise, Roaming Ghostlight), "non-Spacecraft creatures" (Specimen Freighter)
  (2026-11-08).
- An Aura's creature returned, however it is paid (Phantom Wings, Sun Clasp; 2026-09-29).
- Not a LAND: one land (Active Volcano, Flash Flood; 2026-09-29), nor every land or every Island,
  which sets a mana base back and is LandDestruction (Omen of Fire's "Return all Islands";
  2026-09-15).
- Not a SPELL, which is Counter: "choose up to one target creature spell or planeswalker spell. Its
  owner puts it on their choice of the top or bottom of their library" (Subtlety; 2026-11-24). A
  card whose target can be a spell or a permanent keeps both (Aether Gust's "spell or permanent
  that's red or green").
- Not a CARD: every card exiled WITH the card, "return all cards exiled with" (Bag of Holding,
  Asmodeus the Archfiend, Northampton Farm; 2026-11-08), a card exiled with the card coming back
  (Nyla, Shirshu Sleuth; 2026-09-29), and a card from a graveyard, which is Regrowth (Disturbing
  Plot, Pulse of Murasa, Saprazzan Bailiff; 2026-11-08). "All creatures on the battlefield and all
  creature cards in graveyards" still returns the board (Soulquake; 2026-11-08).

## The card itself and your own

- The card's own return as an activation cost or an end-step drawback is a price the card pays, not
  an answer it offers ("Return this creature to its owner's hand"; Fleeting Effigy; 2026-11-08).
- A permanent YOU CONTROL returned is not this: saving it in response is Protection's (Clement, the
  Worrywort, Hallowed Ground, Snow Hound; 2026-09-29). Airbending your own is Protection
  (Airbender's Reversal, Appa, Steadfast Guardian; 2026-09-29).
- Not the Auras on your own permanent (Scarab of the Unseen; 2026-09-29).

## Other borders

- A commander returned to the command zone is not this, nor any tag: a cube game has no commander
  (Leadership Vacuum; 2026-11-08).
- A CLEAVE card is read with the words in square brackets and without them, and keeps what either
  reading earns, for every tag (2026-11-08): Alchemist's Retrieval's "Return target nonland
  permanent [you control]" is Protection printed and Bounce cleaved, Lunar Rejection's "[Wolf or
  Werewolf] creature" is an Unsummon.
