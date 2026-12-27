# Discard

The rulings for `CardEffect.Discard` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

An OPPONENT loses cards from their HAND because of your card (2026-11-10): discarded or exiled, also
every player at once (Wheel of Fortune, Liliana of the Veil's +1), a whole hand shuffled away when
YOU choose the moment (Timetwister), a card chosen by YOU even when it goes back on their library or
they may still play it (Painful Memories, Elite Spellbinder), a card they choose but must put back
on their library and draw again, or the toll of a punisher aimed at the opponents alone (Perforating
Artist). Hymn to Tourach is the card, "Target player discards two cards at random." Out, each with
its why below: your own discard, which is a cost; a choice every player makes, you included; a card
that only watches a discard; a card they lose and may still play; a hand reset by itself every turn.

## Your own hand

- A bare "discard a card" is nearly always a COST, madness, blitz, cycling's reminder, the back half
  of a loot, and paying it attacks nobody (2026-09-15); a discard of your own is a cost wherever it
  stands (Professor Zei, Anthropologist; Sabin, Master Monk; Stormbind; Summon: G.F. Ifrit;
  2026-09-29).
- Nor your own hand shuffled away (Weftwalking, Midnight Clock, Lich's Mirror; 2026-11-10).
- A LOOT aimed at a "target player" that leaves them no fewer cards is one you point at yourself
  (Compulsive Research, Careful Consideration; 2026-12-24).

## Who picks the card

- YOU, from a hand you looked at: this tag even when the card goes back on their library or they may
  still play it (Painful Memories, Agonizing Memories, Invasion of Gobakhan, Elite Spellbinder;
  2026-10-15), whoever's hands move it there and wherever in the library it goes, also when they
  draw after it (Lost Hours, Psychotic Episode, Vendilion Clique; 2026-12-25), the chosen card
  discarded by a PRONOUN ("you choose a nonland card from it … they discard it": Binding
  Negotiation, Leshrac's Sigil; 2026-09-28), and the card chosen from their GRAVEYARD OR HAND after
  they reveal it, "you choose a nonland card from that player's graveyard or hand and exile it"
  (Memory Leak, Covetous Urge, Never Happened, Psychic Intrusion; 2026-11-29).
- THEY do, once the card names them: "they discard a card" after a player is named (Sonic Shrieker;
  2026-09-28), a discard in a LIST however long its first item ("sacrifices a creature, discards a
  card": Scarring Memories; "sacrifices a creature or planeswalker of their choice, discards a
  card": Archon of Cruelty; 2026-12-20); a card of their hand PUT BACK on their library, which
  leaves their hand by force and costs them the next draw (Chittering Rats, Chimney Imp, Volrath's
  Dungeon, Prying Questions, Sadistic Augermage's "each player puts a card"; 2026-11-10).
- AT RANDOM: Hymn to Tourach, cards shown at random and then discarded (Rise // Fall; 2026-12-26), a
  card exiled at random (Crabomination), and a card revealed at random
  and exiled when it is an instant or sorcery, which you may cast and which goes back to its owner's
  hand if you do not (Planeswalker's Mischief; 2026-12-13).
- Out: a card they chose, or lost at random, and may still PLAY themselves (Lightstall Inquisitor,
  Elkin Lair; 2026-11-10). Only the owner's "may play" keeps a card out; that YOU may play it
  changes nothing.

## Exiled from a hand

- A card EXILED from their hand (Unscrupulous Agent, Ruthless Negotiation, Crabomination, Karn
  Liberated; 2026-09-29), the whole hand looked at and exiled (Apple of Eden, Isu Relic), and the
  exile written as YOURS, Elder Brain's "exile all cards from that player's hand, then they draw
  that many cards", Thought Distortion's "Exile all noncreature, nonland cards from that player's
  hand and graveyard", Isildur's Fateful Strike (2026-11-10); every player exiling two, "Each player
  exiles two cards from their hand" (Mind Swords; 2026-12-12).
- Not a hand every player exiles face down and gets back at the next end step, seven cards drawn
  between (Memory Jar, CardAdvantage alone; 2026-12-12).

## Every player

- The mandatory "each player discards" is this tag (Wheel of Fortune; 2026-09-28), and so is a
  symmetric REPLACEMENT of the draw, whose cards are lost (Chains of Mephistopheles, Breathstealer's
  Crypt; 2026-11-10).
- So is a mandatory discard behind a long first clause, "each player reveals their hand, chooses
  one card of each color from it, then discards all other nonland cards" (Noxious Vapors), "loses a
  third of their life, then discards a third of the cards in their hand" (Pox), and "each OTHER
  player discards a card" (Syphon Mind) (2026-12-20).
- "Each player MAY discard" is a choice everybody makes and is not (Mind Bomb, Snort, Mog, Moogle
  Warrior, The Death of Gwen Stacy; 2026-09-28), nor "discards ANY NUMBER of cards, then draws that
  many", a loot given away (Flux, Steal the Show, Fervent Mastery; 2026-11-10). Last Rites keeps the
  tag: its "any number" is your own discard, and "that player discards those cards" the attack.

## Hands shuffled away

- A hand SHUFFLED into its library is this tag when the card makes every player, or a player it
  names, do it, because you choose the moment it hurts (2026-11-10): Timetwister, Echo of Eons,
  Diminishing Returns, Winds of Change ("the cards from their hand … then draws that many"), Time
  Spiral, Time Reversal, Day's Undoing, Emergency Powers, Game Plan, Commit // Memory, Temporal
  Cascade, Sway of the Stars, Immortus, Master of Eternity, Molten Psyche, Whirlpool Warrior, and
  the ultimates of Jace, the Living Guildpact and Jace, the Mind Sculptor ("that player shuffles
  their hand").
- YOU pick their new hand: "Target opponent puts the cards from their hand on top of their library.
  Search that player's library for that many cards" (Jester's Mask, Head Games; 2026-11-10).
- Not "each player MAY shuffle" (Step Between Worlds, Turtles in Time), nor a hand reset by itself
  at every draw step: nobody chooses when, it is a rule of the table (Teferi's Puzzle Box, and
  Widespread Panic, a card put back on the library of whoever shuffles; 2026-11-10).

## Punishers

- A PUNISHER offered to the OPPONENTS is this tag, however worded (2026-09-29): "loses 3 life unless
  that player sacrifices a nonland permanent or discards a card" (Perforating Artist, Starseer
  Mentor), "each opponent may sacrifice … or discard a card" (Osseous Sticktwister). Offered to EACH
  PLAYER it follows the symmetric choice and is not (Tomb of Annihilation, Possessed Portal, Doom
  Foretold).
- Soul Ransom's "Discard two cards: This Aura's controller sacrifices it, then draws two cards. Only
  your opponents may activate this ability" is the same punisher, Discard and CardAdvantage by hand;
  it is the only card with its wording and no rule reads it (2026-12-25).

## Name searches

- The NAME SEARCH through a hand is this tag (Lobotomy's name chosen from their hand, Ancient
  Vendetta's named card; 2026-09-28); not one that starts from a card in a GRAVEYARD, Kotose, the
  Silent Spider's "exile target card … from an opponent's graveyard. Search that player's graveyard,
  hand, and library for any number of cards with the same name" (Deadly Cover-Up, Wipe alone;
  2026-11-10).

## Not an attack

- Four shapes name a player beside "discard" and attack no hand (2026-09-28): "an opponent CAUSES
  YOU TO DISCARD THIS CARD" (Guerrilla Tactics, Sand Golem); a LOOT handed to a player (Depth
  Defiler, Cait, Cage Brawler); a CONDITION that only watches a discard (Lo and Li, Royal Advisors,
  Megrim, Waste Not); an ALTERNATIVE COST (Dream Halls).
- The loot is one that discards one or two cards, or as many as it drew: "target player draws three
  cards, then discards three cards" (Cephalid Coliseum, Filter alone), connive's "its controller
  draws a card, then discards a card" (Security Bypass), and your own loot after a trigger that
  names a player, "deals damage to an opponent, draw a card, then discard a card" (Looter il-Kor).
  One that discards MORE than it drew (Wistful Thinking, Urza's Guilt) or AT RANDOM (Burning
  Inquiry, Noggle Ransacker) attacks the hand (2026-12-20).
- A loot handed to a player and the sentence that watches its discard, "If that player discards an
  artifact card this way, untap this creature", are one Filter ability (Lumengrid Augur, Reckless
  Scholar; 2026-12-12). A discard that attacks keeps the tag through its own words (Tainted
  Specter).
- WARD paid in a discard is the toll on THEIR spell, the way ward paid in life is Protection:
  Westgate Regent's "Ward—Discard a card" (Spectral Snatcher, Titania, Rugged Rumbler; 9 of 10
  reviewed untagged; 2026-11-24). So is the same toll spelled out, "becomes the target of a spell an
  opponent controls, counter that spell unless its controller discards a card" (Reality Smasher;
  2026-12-27).

## Open

- Captive Audience enters under an opponent's control, and its "discard your hand" is that player's;
  it is Discard by hand, read from the side that receives it, and no rule reads it, being one card
  (a known disagreement, 2026-11-28).
