# Redirect

The rulings for `CardEffect.Redirect` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A spell or ability ALREADY ON THE STACK, anybody's, made over without being countered: new targets,
a new controller, or a copy, aimed at a target spell, at the next one you cast, or at each one of a
kind you cast (2026-11-09). Redirect is the card: "You may choose new targets for target spell."
Out, each with its why below: a card copying only itself; a copy of a CREATURE spell, which is
Tokens; a doubler, an ability copied on every activation or trigger and every spell you control
copied at once; demonstrate; a copy that can only land on the card itself or on your own creature; a
tribal cast trigger.

Taking a spell over and copying it are one tag because they do the same job in a deck: they turn
somebody else's spell into your problem-solver, and two tags would hold a few dozen cards each
(2026-09-28). Counter is the other answer to a spell, by removing it.

## On the stack

- New targets: "change the target of" (Misdirection, Deflection), the possessive "change THAT
  SPELL'S TARGET to another creature" (Meddle; 2026-09-19), and new targets chosen outright
  (Boltbender; 2026-09-28).
- A spell taken over, which is not Steal, since a spell is no permanent (Invert Polarity;
  2026-09-28), and a spell taken by an exchange of control (Sudden Substitution, Steal for its
  creature; 2026-11-09).
- A target spell copied: "copy target instant or sorcery spell" (Fork, Reverberate, Twincast;
  2026-09-19), a target spell chosen and copied in the next sentence (Tempt with Mayhem, Radiate),
  "…, you may copy it" (Spider-Verse, Spinerock Tyrant) (2026-11-09).
- A target ability copied, "copy target activated or triggered ability" (Lithoform Engine;
  2026-11-09).

## Your own spells

- Every copy of your OWN spell is this tag, the delayed one included, "when you next cast an instant
  or sorcery spell this turn, copy it … you may choose new targets for the copy" (Ether, Sword of
  Wealth and Power, Cursed Recording, Breeches, the Blastmaker, Jace Reawakened, Leyline of
  Resonance, Sunken Palace, Adaptive Training Post, Jeong Jeong, the Deserter, Fire Lord Azula,
  Alania, Divergent Storm, Taigam, Master Opportunist; 2026-09-28): the next instant or sorcery you
  cast this turn (Tzaangor Shaman, Flamehold Grappler) and the next ability you activate (Dynaheir,
  Invoker Adept, Pit Automaton) (2026-10-30).
- A keyword GIVEN to your spells is the same copy, read through its reminder, which says "that
  spell": storm (Crackling Spellslinger), replicate (Djinn Illuminatus, Threefold Signal), conspire
  (Wort, the Raidmother) (2026-09-28).
- A copy of an ARTIFACT or PERMANENT spell is a copy of your spell like any other, though it becomes
  a token: "Copy target permanent spell you control three times" (Myojin of Cryptic Dreams), "Copy
  target artifact spell you control" (Drafna, Founder of Lat-Nam) (2026-12-13).
- A copy of a CREATURE spell becomes a body and is Tokens instead (Case of the Shifting Visage,
  Jackal, Genius Geneticist; 2026-09-28).
- Recasting your own exiled spells is no copy (Forger's Foundry, which is CardAdvantage; Kefka,
  Dancing Mad; 2026-09-28).
- A card copying only ITSELF is not this, "when you cast this spell, copy it" (storm's own reminder,
  Mentor's Guidance, Banish into Fable; 2026-09-28), nor a copy counted by commander casts, of which
  a cube game has none (Thunderclap Drake; 2026-09-28).

## Doublers

- An ABILITY copied on every activation or trigger, "whenever you activate …, copy that ability", is
  a doubler like Panharmonicon's "triggers an additional time", not a play on the stack (Rowan's
  Talent, Leori, Sparktouched Hunter, Ertha Jo, Frontier Mentor, Ashnod the Uncaring, Verrak, Warped
  Sengir, Chandra's Regulator, Mirror-Shield Hoplite, Aboleth Spawn, Agrus Kos, Eternal Soldier,
  Firebender Ascension, The Enigma Jewel's Locus; 2026-11-09). The ability aimed at and the next one
  stay in (Dynaheir, Pit Automaton).
- Copying ALL the spells and abilities you control at once is a doubler too (Ulalek, Fused Atrocity;
  2026-11-10).

## Where the copy lands

- DEMONSTRATE given to your spells is not this: the copy handed to an opponent as well cancels yours
  (The Twelfth Doctor; 2026-11-09).
- A copy that can only target the CARD ITSELF falls under the self rule every tag keeps
  (2026-11-09): Ivy, Gleeful Spellthief copies anybody's spell but "The copy targets Ivy"; a spell
  of yours that "targets only this creature", copied, is your own trick doubled (Reflective Golem;
  2026-11-12); "Change the target of target spell or ability that targets only this creature"
  protects the card itself (Silver Wyvern; 2026-12-12).
- A copy aimed by the card at "THAT creature / token" its trigger picked can only land on one of
  yours and is not this (Feather, Radiant Arbiter, Frontline Heroism; 2026-11-10). A copy aimed at
  "the chosen" permanent of an opponent stays (Exterminator Magmarch, Zevlor, Elturel Exile), and so
  does a copy with new targets free (Leyline of Resonance) (2026-11-10).

## Tribes

- A TRIBAL cast trigger is never this tag (Ulalek, Fused Atrocity; 2026-11-10), its copy a permanent
  spell or not (Double Down's outlaw spell, Archmage of Echoes's "Faerie or Wizard permanent
  spell"). A cast trigger on Adventure or Lesson spells names no tribe (Chancellor of Tales, Gorion,
  Wise Mentor, Jeong Jeong, the Deserter).

## Open

- Ruled, not read by the code yet: a copy of an artifact or permanent spell given by a keyword or a
  trigger is this tag like Myojin's (2026-12-13): replicate on your artifact spells (Hugh, First of
  Many), casualty on the first nonlegendary artifact spell (Ashad, the Lone Cyberman), "Whenever you
  cast an artifact spell, you may copy it" (Iron Man, Bleeding Edge). Hugh and Ashad are reviewed
  without the tag, Iron Man is unreviewed; the code proposes none of them, and the tooltip still
  says "a copied permanent spell (Tokens)".
