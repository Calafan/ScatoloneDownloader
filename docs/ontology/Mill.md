# Mill

The rulings for `CardEffect.Mill` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

ANOTHER player loses cards off the TOP of their library, or the BOTTOM, to your card (2026-11-10):
put into their graveyard, or exiled when the card plays none of them, or exiled three or more at a
time even when you may play some (2026-11-28), or SEARCHED out three or more at a time and exiled
(2026-12-13). Glimpse the Unthinkable is the card, with Millstone and Altar of Dementia. A mill
made once takes three cards or more; a repeated one counts from one card (2026-11-12). Out, each
with its why below: your own library, which is fuel; one or two cards once; one or two exiled cards
you may play, which are CardAdvantage at most; a top the player keeps part of; an exile that only
serves another effect; what a token does.

## Whose library

- ANOTHER player's: "target player" and "each player" count, you being one of them (13 of 13
  reviewed for "mills"; 2026-11-10), and so does a trigger that reaches every player's permanents,
  "Whenever a permanent becomes untapped, that permanent's controller mills a card" (Mesmeric Orb;
  2026-12-12). The player your creature has just hit, called "they", is another player (The Weaver
  King, Rex, Cyber-Hound; 2026-12-23).
- RAD COUNTERS handed to a player, "each player" included (16 of 16 reviewed), not the ones you get
  (2026-11-10).
- Not YOUR OWN library: a bare "mill three cards" fills your graveyard, fuel for what the card does
  next (Stinkweed Imp's dredge, Fell Gravship; 0 of 7 reviewed "you mill"; 2026-11-10), a cost
  included, since a price is always paid by yourself (Deep Spawn, Millikin; 2026-09-15), and "for
  each opponent, YOU mill a card" (Sivriss, Nightmare Speaker; 2026-11-06).

## How many

- A mill made ONCE takes three cards or more; one or two cards once is a rider beside what the card
  is for, as a single scry is for Filter (2026-11-12). Drownyard Amalgam and Deal Gone Bad take
  three and keep it; Atrocious Experiment, Cruel Fate, Demogorgon's Clutches, Desperate Bloodseeker,
  Disturbing Conversion, Draugr Thought-Thief, Eye Spy, Flitting Guerrilla, Foreshadow, Gnawing
  Vermin, Halo-Charged Skaab, Overwhelmed Apprentice, Path of the Schemer, Ray of Erasure, Watcher
  of the Wayside, Wu Spy, Dimir Charm, Thought Scour, Pilfered Plans and Psychic Strike take one or
  two and are out.
- A REPEATED mill counts from one card (2026-11-12): a trigger, an activation (one the card grants
  in quotes too, Stern Mentor), a loyalty ability, a saga chapter that comes twice ("I, II —", Death
  in Heaven), rad counters. So does an amount that is not fixed: X, "that many", "equal to", "for
  each" (Sanity Grinding), half a library.

## Reveals and choices

- Every revealed card into their graveyard (2026-11-10): "puts all cards revealed this way into
  their graveyard" (Mind Funeral, Mind Grind), "all noncreature cards revealed this way" (Telemin
  Performance), "then puts those cards into their graveyard" (Balustrade Spy, Mirko Vosk, Mind
  Drinker, Undercity Informer, Trepanation Blade, Destroy the Evidence's "its controller").
- An OPPONENT who reveals cards until one of some kind, that card taken (to your battlefield, your
  hand, wherever) and the REST put into their graveyard, in both wordings, "That player puts the
  rest of the revealed cards into their graveyard" and "and the rest into their graveyard" (Curse of
  Unbinding, Sméagol, Helpful Guide; 2026-11-06). The card taken "under your control" is yours, not
  theirs (2026-11-10).
- A top LOOKED AT or revealed, the cards for the graveyard CHOSEN by you: a card chosen out of their
  top is still a card they lose (Wand of Denial, Lurking Informant, Thief of Sanity, Bamboozle,
  Balshan Beguiler, Dakra Mystic; 2026-11-10), within the count above. The same when the chosen card
  is EXILED (Thoughtpicker Witch's activation; 2026-12-27), so Sealed Fate's one card once is out.
- Not a player who reveals their top and KEEPS part of it: the card they named into their hand
  (Petra Sphinx, Vexing Arcanix), the revealed permanents onto their own battlefield (Over the Top),
  Guild Feud, Pyxis of Pandemonium (2026-11-10). The card hands them something, so it is no attack
  on their library.

## Exiled tops

- The top of their library EXILED is the same attack (Ulamog, the Defiler; Ashiok, Wicked
  Manipulator; Malboro; 2026-10-15), "exiles cards from the top of their library until they exile a
  land card" included (Umbris, Fear Manifest; Tasha's Hideous Laughter; 2026-11-06).
- THREE cards or more exiled of which YOU may play some is Mill beside CardAdvantage: the cards you
  do not play stay exiled and are lost (2026-11-28). A count, not a card found: the top three or
  more, X, "that many", "a number of" (Dragon's Smile, Outrageous Robbery, Bloodsoaked Insight,
  Laughing Jasper Flint, Villainous Wealth, Inside Information, Doom Reigns Supreme, Ashiok,
  Nightmare Weaver), lands only (Cosima, God of the Voyage, Oblivion Sower), one chosen out of
  several (Ensign Pavel Chekov, You Find Some Prisoners, Lord of the Void), and the verb in front,
  "exile the top X cards of target opponent's library" (Gix, Yawgmoth Praetor, Kotis, the
  Fangkeeper, Korvold and the Noble Thief).
- One or two cards you may play stay CardAdvantage alone (The Madcap Jester, Fallen Shinobi, Sifa
  Grent, Maralen, Fae Ascendant), and so does a reveal until a nonland card, which plays the one
  card it finds (The Caretaker) (2026-11-28).
- Not the rest put back into their library (Lieutenant Nyota Uhura), nor the players who play their
  own cards (Memory Vessel, Expedited Inheritance, Knowledge Pool) (2026-11-28).
- THREE cards or more exiled with the verb in front and NOTHING played are Mill by the same
  definition, "exile the top three cards of target opponent's library" (Grimoire Thief, Mindreaver,
  Jester's Scepter; 2026-11-10).
- Not an exile of the top that only SERVES another effect: "each player exiles the top card of their
  library" to compare mana values (Timesifter; 2026-12-12), and the four cards Ensnared by the Mara
  exiles to deal their total mana value as damage (2026-11-28).

- The whole library (Jace, the Mind Sculptor's −12), or all but its LAST cards, "exile all but the
  bottom card of target player's library", is this tag however hard the ability is to reach (Nicol
  Bolas, the Arisen's −12; Jace, Reality Sculptor's, which asks for twenty-five loyalty counters),
  from each player too (Doomsday Excruciator) (2026-12-25).

## Searched

- THREE cards or more SEARCHED out of another player's library and exiled are Mill, the cards being
  gone from it for good (2026-12-13): "search target player's library for up to seven cards and
  exile them" (Denying Wind, Jester's Cap, Earwig Squad, Sadistic Sacrament), and X, an amount not
  fixed (Neverending Torment, Nightmare Incursion).
- Not behind a cost only a tribe pays: Supreme Inquisitor's search takes five Wizards (see
  [README](README.md); 2026-12-26).
- One searched and exiled card is a tutor of theirs, not a mill (Rootwater Thief, Extract; Praetor's
  Grasp and Grinning Totem play it) (2026-12-13).

## The bottom

- The BOTTOM card of their library put into their graveyard is the same attack as the top, "Target
  player puts the bottom card of their library into their graveyard" (Cellar Door; 2026-11-10).

## Tokens

- What a TOKEN the card makes does afterwards is the token's, as for Burn and Steal (2026-12-13):
  the Nightmare of Ashiok, Nightmare Muse, "Whenever this token attacks or blocks, each opponent
  exiles the top two cards of their library", earns the card no Mill.

## Open

- Not asked: Dream Harvest's "until they have exiled cards with total mana value 5 or greater",
  which plays several but finds them by a sum; a library SEARCHED into their graveyard, "search
  target opponent's library for up to three creature cards and put them into their graveyard"
  (Life's Finale, Quiet Speculation). The code leaves both out.
