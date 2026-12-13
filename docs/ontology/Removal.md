# Removal

Canonical record of the rulings for `CardEffect.Removal`. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

**Definition, 2026-11-24: ONE creature or planeswalker of somebody else's leaves the battlefield
FOR GOOD because of your card, taken by a TARGET (one or more) or ONE per player by a RULE.
Swords to Plowshares is the card.** For good: destroyed, exiled (for as long as the card stays,
too), killed by damage, a fight or a toughness malus, shuffled into a library or put on its
bottom, made a noncreature. One per player: the edict, the punisher, the smallest, the most votes.
Out: your own creatures; a blink or any exile that gives the creature back (at the next end step,
when a tapper untaps, when a Saga ends); a creature card in a graveyard; two or more from one side,
or each creature, by a rule (Wipe); "permanent" in the target (RemovePermanent); the top of a
library or an exile its owner may play (Bounce); "-N/-0" (Pacify). Kept as exceptions, each with
its why in the answers of that day at the end: a target limited to a creature type, what only
touches its blocker, a spell that only sets up damage on your next spells, and a token's one-point
ping.

Every ruling below is coherent with the definition or is one of those exceptions; Chandra's
Incinerator and Demon of Loathing are the two cards corrected by name, The Princess Takes Flight
the one handed back.

Before 2026-11-24: an answer to ONE creature or planeswalker.

A SHRINK counts, ruled 2026-09-15: a creature at zero toughness dies exactly as one that is
destroyed, in both vocabularies — "target creature gets -3/-3" and "put a -1/-1 counter on target
creature". Two edges matter. The toughness has to actually go down, so Icy-style "-2/-0" is Pacify,
not this; and it has to be aimed at ONE named creature, because "each creature gets -1/-1" is a Wipe
and is tagged as one.

Widened 2026-09-17 so every rule here reads a QUALIFIED target — "damage to target ATTACKING
creature", "target creature AN OPPONENT CONTROLS gets -X/-X" — and reads a fireball divided among
several things, and an EDICT in any wording provided it is aimed at THEM — and, ruled 2026-09-27,
"EACH PLAYER sacrifices A creature" too, although it costs you one: one creature each is an edict,
not a board, so it is this tag and not Wipe (Fleshbag Marauder, Plaguecrafter, Accursed Marauder);
an edict that EXILES says "each opponent chooses a creature they control and exiles it" and counts
the same, even repeated (Sothera, 2026-09-28). Two shapes are deliberately out: a NONCREATURE
target, which ends in the same letters and was reading as a kill, and an answer that can only touch
what is already blocking the card, which is a combat trick.

Widened again 2026-09-19, 113 wrong out of 5,037 reviewed cards down to 67.

"EQUAL TO" is how the game writes one creature hitting another, and the rule read one word order,
one length of filler and four destinations: the order reverses ("target creature deals damage TO
ITSELF equal to its power"), the filler runs to 99 characters (Slash of Light), and the destination
is qualified as freely as any other target ("to target creature AN OPPONENT CONTROLS", "to UP TO ONE
OTHER target creature", "to EACH OF TWO OTHER target creatures", "to ANY OTHER target").

The AMOUNT too: "half X damage, rounded down" (Banshee), "X plus 1 damage" (Meteor Shower), "each of
X targets" (Firestorm).

An AURA is the third place the shrink lives and says "ENCHANTED CREATURE gets -2/-2" rather than
"target".

ANY toughness malus counts, ruled 2026-09-19: the size is not the question and neither is what
happens to the power, so "+2/-1" (Funeral Charm), "+1/-1" (Coils of the Medusa) and "-0/-1"
(Ironclaw Curse) are all this tag, and so is a "-2/-1 counter" (Contagion). A threshold tried first,
requiring real power loss or two whole points of toughness, was reading four hand tags as a rule and
they were slips. "-2/-0" stays Pacify, which is the same ruling from the other side: it is the
TOUGHNESS that has to move. A shrink aimed at a creature YOU CONTROL is a pump with a price
(Ashnod's Battle Gear). A creature on the BOTTOM of a library is answered (The Spot's Portal,
Dramatic Accusation); on TOP it is handed straight back (Time Ebb).

A FIGHT has to name what it fights: the bare word is also the name of a mode, and School Daze offers
"Fight Crime", which counters a spell and draws a card. Three shapes match the words and answer
nobody, and all three are read across the WHOLE card so that killing one of theirs and blinking one
of yours keeps the tag: your OWN creature (Cold Storage, Safe Haven, Niko, Y'shtola), a creature
CARD IN A GRAVEYARD (Eater of the Dead, Summoner's Sending), and a clause restricted to combat —
which the game writes in the active voice ("target creature IT'S BLOCKING") and in the trigger
("WHENEVER THIS CREATURE BLOCKS") as often as the passive one the rule already knew. Measured and
rejected, twice over: "destroy target \<colour> permanent" as Removal. It ran a day on the reading
that such a card is aimed at a creature in practice, and was ruled back to RemovePermanent on
2026-09-20 — the BREADTH is what that tag is for, the same reason Vindicate lives there.

NB a "non\w+" alternation written to catch "nonblack permanent" also catches "NONLAND permanent",
which is RemovePermanent's whole job — 26 false positives in one measurement.

A SPELL that only sets up damage on the next spells you cast removes nothing by itself, ruled
2026-10-13 on Season of the Bold ("di suo non genera una removal, deve aggiungere un altro
effetto"); a permanent with that trigger still is (Flaming Tyrannosaurus, Surtr, 4 of 4).

Read again 2026-10-14 from the sitting of 10-06..10-10: a creature SHUFFLED into its owner's library
by a spell or an ability; the edict that EXILES, the one offered as a VILLAINOUS CHOICE, and
Bellowing Mauler's life-or-a-creature price; a creature that STOPS BEING ONE — a Treasure, a Clue, a
Food, a face-down 2/2; a phasing that lasts as long as the card does (a tapper's "remains tapped" is
Pacify's); an Aura that can exile what it holds; and "(twice) that much damage to target creature",
ruled "Tutte Removal" the same day. Out: a BLINK of any creature (Twining Twins, The Eternal
Wanderer, Explosive Getaway, 3 of 3), a creature YOU OWN, a token's ONE-POINT ping (the Devils, 3 of
3 — two or three points from a token that enters or leaves still count), and an exile its owner may
play from, which is Bounce (Extraordinary Journey).

Ruled 2026-10-16 (the Removal pass, 836 reviewed: 18 proposed wrongly and 26 missed before, 18 and 6
after, every one of them a ruling below or a known disagreement — Tidal Wave, and Bounty Hunter,
which has no text): a PUNISHER that lets them keep the creature for life or another price is an
edict and this tag, like Bellowing Mauler and the villainous choice (Fandaniel, Fatal Lore, Pillar
Tombs of Aku; Mogis, Tomb Blade, Unnatural Hunger); a target limited to a creature TYPE never is (7
of the 9 reviewed: the Walls, King Suleiman's Djinn or Efreet, Knight of the Mists — so Rashida
Scalebane, Phoenix Down and Human Frailty are not), in the spirit of the tribal rulings of 10-15; an
ultimate's EMBLEM counts (Chandra, Spark Hunter); and a removal ability GRANTED for one turn counts,
from a spell as from a permanent (Dead Before Sunrise, Gaze of Pain, Vorinclex // The Grand
Evolution) — Season of the Bold's ruling is about damage set up for the next spells and is not
extended ("No, conta sempre").

Read the same day — this tag: a trigger's damage to any target (14 of 17: Spider-Man 2099, Sawblade
Skinripper), a repeatable ping at an attacking or blocking creature (8 of 11: Crimson Manticore,
Marjhan, Sawback Manticore), a qualified edict (5 of 6: Papalymo Totolymo), "artifact or creature"
(9 of 10: Transforming Flourish), an artifact creature (Hearth Charm, like Chandler), a tap bite
with its drawback (Gargantuan Gorilla, like Karplusan Yeti), each creature you control dealing
damage to one of theirs (Case of the Gateway Express), a random mode like any other mode (Umaro,
Summon: Magus Sisters), damage dealt instead of combat damage (Farrel's Zealot, Soltari Guerrillas,
Farrel's Mantle), a bite naming "the creature an opponent controls" (Beastie Beatdown), a delayed
destroy of a target that is not yours (Blood Frenzy; Mogg Cannon and Stone Giant pick your own),
"then if that creature's power is 0 or less, destroy it" (Depressurize), the creature with the least
power (Drop of Honey), "the chosen creature(s)" (Expel the Unworthy, V.A.T.S., Sadistic Shell Game;
Plasma Caster's blocker stays out), "that amount of" and "twice X" damage (Fear of Burning Alive,
Torch the Witness), a creature with a stun counter shuffled away (Floodpits Drowner), "that
permanent" (Galvanic Discharge), a -1/-1 counter every draw step (Giant Oyster), a cumulative upkeep
in MANA handed to it (Mana Chains; Decomposition's life stays out), "chooses and sacrifices one of
those creatures" (Retribution), half their creatures (Rush of Dread), the most votes (Vault 11:
Voter's Dilemma), "then sacrifices a nontoken creature" (Vile Mutilator), "each of those creatures
with flying" (Winter Blast). Not this tag: "and this creature assigns no combat damage" names no
victim (Goblin Vandal), an exile that ends when the card UNTAPS is Pacify (Tawnos's Coffin), and a
pure Wipe stays Wipe alone (Misfortune, Withering Wisps: 200 of the 212 reviewed Wipes carry no
Removal).

Ruled 2026-10-16 in the Pacify pass, two boundaries. An O-RING ON A SAGA is NOT this tag but Pacify
alone ("Sì, solo Pacify"): the creature comes back when the Saga is sacrificed after its last
chapter (Summon: Ixion and Trial of a Time Lord corrected by name, Vault 13: Dweller's Journey
handed back); every other O-Ring stays here. And a CUMULATIVE UPKEEP an Aura hands to the creature
is this tag paid in LIFE as in mana ("Removal, no Pacify"): Decomposition joins Mana Chains, which
overturns the line above that kept its life payment out.

Read 2026-10-16: a "target creature card" is in a graveyard, no creature to answer (Lazotep Quarry).
Tidal Wave is handed back without the tag.

Read 2026-10-27 from the sitting of 10-20..10-26 (1008 reviewed: 3 proposed wrongly and 12 missed
before, 0 and 2 after, the 2 the rulings below), one or two cards each, all by the hand tags: damage
EQUAL TO something divided among targets (Captain America, First Avenger; Orca, Siege Demon); a
target chosen first and hit after, "deals 3 damage to it" (Grisly Sigil), "destroy the chosen
permanent" (Quag Feast), "to each of the chosen creatures" (Mega Flare); the edict between two
targets of the same PLAYER, "sacrifices one of them" (Incriminate), the creature you and the
opponent each choose secretly among theirs (Malik, Grim Manipulator), ONE creature each player
chooses (The Horus Heresy, the edict of 2026-09-27; Call to the Void's two each is Wipe by hand),
one creature per opponent named by its power, "destroy those creatures" (Highcliff Felidar, this
tag and not Wipe); and an Aura for an "artifact or creature" whose creature "gets -1/-1" (Clawing
Torment). Out: a blink whose return follows "If you do," (Astral Drift, Astral Slide), an exile
its owner may play "for as long as that card remains exiled" (Prowl, Stoic Strategist, Bounce by
hand), and a FIGHTER limited to a creature type (Ayula, Queen Among Bears, untagged), with the
tribal rulings.

Ruled 2026-10-27, two cards of the same sitting. ANNIHILATOR is not this tag ("No, togli
Removal"): its victim is a permanent of their choice, and 6 of the 7 reviewed cards carrying it are
untagged (Eldrazi Ravager, Breaker of Creation, Nulldrifter, Azlask, Idol of False Gods, Hideous
Taskmaster); Nazgûl Battle-Mace is corrected by name and keeps its Burn. And a PERMANENT shuffled
into its owner's library is RemovePermanent alone ("Solo RemovePermanent": Audacious Swap,
corrected by name), the breadth rule of 2026-09-15; a creature shuffled away stays this tag.

Read 2026-10-30: -1/-1 counters put on a creature CHOSEN in the sentence before, here by die roll
(Attempted Murder, 1 of 1).

RULED 2026-11-05, corrected 2026-11-06: Minimus Containment is named RemovePermanent ALONE, not
Removal and not Pacify. An Aura for any nonland permanent that makes it a Treasure artifact with
"{T}, Sacrifice this artifact: Add one mana of any color" and loses all its other abilities is the
breadth of Vindicate, not a lock on one creature. It was named "Removal and RemovePermanent" on
11-05; the human on 11-06: "è sia removal che remove permanent ma basta solo questo
[RemovePermanent] secondo me per l'ontologia attuale", and of the 101 reviewed cards tagged
RemovePermanent by hand 99 carry no Removal (the 2 that do, Molten Collapse and Witherbloom Command,
have a SEPARATE creature mode), as Audacious Swap is "Solo RemovePermanent". Sugar Coat's Aura for a
creature or Food stays Removal and Pacify ("Aura = +Pacify", Pacify.md), In Too Deep's for a
creature, planeswalker or Clue stays Removal. The colour of the Treasure need not be said ("a
Treasure artifact", not "a colorless Treasure").

Read 2026-11-05: an edict by PILES, "each opponent separates the creatures they control into two
piles. … you choose one … sacrifices the creatures in their chosen pile" (Make an Example); the
STATISTIC edict that exiles "a creature with the greatest power among creatures target opponent
controls" (Fall of the Impostor); loyalty counters taken off a planeswalker an opponent controls
("remove twice X loyalty counters", Confront the Past, whose other mode is Reanimate); and a target
that may be a creature on the battlefield OR a creature card in a graveyard, "exile up to one other
target creature from the battlefield or creature card from a graveyard" (Savior of Ollenbock): the
graveyard half answers nobody and is cut off before the veto of 2026-09-28 is asked, so the
battlefield half still counts.

Read 2026-11-05, the other way: "exile any number of target creatures and/or planeswalkers you
control" shows its "you control" now that the type list may close with and/or and cross a slash
(Semester's End, Protection alone by hand), and ", then return it to the battlefield" after a longer
type list is a blink again (Flicker of Fate, the 2026-10-14 reading, was proposed Removal until
then; Vizier of Deferment, which exiles a creature that attacked or blocked and returns it at the
end step, goes the same way). Both are unreviewed.

Moved 2026-11-08 with the RemovePermanent definition: a nonland PERMANENT phased out for as long as
you control the card is RemovePermanent, not this tag (The Phasing of Zhalfir, corrected by name;
RemovePermanent.md, Q3). The creature phased out so stays here (Oubliette).

Moved 2026-11-08 with the Wipe definition (Wipe.md, Q5): TWO or more creatures, or half of them,
sacrificed from ONE side are Wipe alone, as from every side since 2026-09-27 — Jecht's "each
opponent sacrifices two creatures", Rush of Dread's half and Make an Example's pile (read here
2026-10-16 and 2026-11-05) are handed back with Wipe and without this tag. This tag keeps the
single creature.

Read 2026-11-10: a target "creature OR ANOTHER CARD" in a graveyard is a card already dead, as
"target creature card" is — Nahiri, the Unforgiving's "Exile target creature or Equipment card with
mana value less than Nahiri's loyalty from your graveyard" (Removal never tagged by hand, reviewed
11-06). Counted broad, a target creature followed by "(or X) card": 26 reviewed, Nahiri the only one
proposed this tag; Savior of Ollenbock's "creature from the battlefield or creature card from a
graveyard", the one tagged, keeps its battlefield half.

Read 2026-11-12: a type list that closes on the planeswalker, and any number of them (Fracture's
"destroy target artifact, enchantment, or planeswalker", The Elderspell's "destroy any number of
target planeswalkers"; 34 of 34 reviewed cards that destroy a target planeswalker are tagged), a
colour that turns the answer into an exile (Divine Smite's "if that permanent is black, exile it
instead"), and a chosen target all your big creatures hit (The Bears of Littjara's chapter III;
Kamahl's Will, 2 of 2). Out: a fight with a target of one TRIBE (Sawblade Slinger's "fights target
Zombie an opponent controls", Disenchant alone), and EACH creature dealing its power to itself,
which is a Wipe (Solar Blaze; Wave of Reckoning among the unreviewed).

Ruled 2026-11-24, Removal by hand and never proposed: a HYPHEN in the type that is left out, in the
target (Gelatinous Cube's "exile target non-Ooze creature an opponent controls until …") and in the
edict (Pharika's Spawn's "each opponent sacrifices a non-Gorgon creature of their choice"; Anowon,
the Ruin Sage's each-player edict, unreviewed, follows); and a list that goes on past a creature
type into a plain creature, which is not LIMITED to the type (Thraben Exorcism's "exile target
Spirit, creature with disturb, or enchantment", Removal and Disenchant by hand), a reading that
overturns R2 of 2026-10-16 for that card alone: a list that ends on the type stays out ("target
Human creature", King Suleiman).

Ruled 2026-11-24: a creature that "deals damage to itself equal to its power" is a Wipe whatever
qualifies it, not only "each creature" (The Akroan War's chapter III, "each TAPPED creature", Wipe
by hand, no longer Removal); and "each opponent sacrifices THAT MANY creatures", as many as the
Zombies you sacrificed, is two or more from one side and Wipe's (Ravenous Rotbelly, Removal by hand
until that day; see Wipe.md). Suspend's exile with time counters is Bounce (Bounce.md).

RULED 2026-11-24 with the definition ("Sì, così"), four answers. Q1 "Removal a tutte": damage at a
creature of the player your source has just hit counts, the condition is only the trigger —
Chandra's Incinerator ("Whenever a source you control deals noncombat damage to an opponent, this
creature deals that much damage to target creature or planeswalker that player controls", untagged
by hand on 11-13) is corrected by name, like The Sea Devils (Removal since 10-15). Q2 "Removal": the
edict on COMBAT DAMAGE, "whenever this creature deals combat damage to a player, that player
sacrifices a creature of their choice", is Witch-king's edict on the attack (3 of 3 tagged) one step
later — Demon of Loathing corrected by name, Cabal Executioner and Wasitora follow; the rule is kept
to "deals combat damage", because the broad "that player sacrifices a creature" also reaches the
upkeep edicts that are Wipe's (Ruthless Winnower). Q3 "Tieni l'eccezione": a token's ONE-POINT ping
stays out (Tibalt, Rakish Instigator; 0 of 10 reviewed tagged, against 88 of 88 for the same ping
from the card itself and 4 of 4 for two points or more from a token): the token is the card's body,
Tokens, and one point from it is not the card's answer. Q4 "Come il 10-16: Pacify": a Saga that
exiles a creature at chapter I and returns "the exiled card" at a later chapter is the O-Ring on a
Saga of 2026-10-16, Pacify alone — The Princess Takes Flight, Removal by hand since 10-08, is handed
back without this tag and with Pacify; The Measure of a Man, the only other card written so,
follows.

The other exceptions, kept with their why. A target limited to a creature TYPE, by the tribal
rulings of 2026-10-15 that hold across every tag. What only touches its BLOCKER, "target creature
it's blocking", "whenever this creature blocks" (0 of 93 reviewed tagged): it answers only a
creature that has already chosen to fight it, a combat trick, as Wipe keeps the same combat shapes
out. A SPELL that only sets up damage on your next spells (Season of the Bold, 2026-10-13): it
removes nothing by itself, while a permanent with that trigger does.

Read 2026-11-24: "Return THE EXILED CARDS to the battlefield … at the beginning of the next end
step" is a blink (Disorder in the Court, Removal never by hand; 0 of 7 reviewed temporary exiles
tagged). The plural only: "the exiled CARD" is also the O-Ring's return when it leaves (Fiend
Hunter, Faceless Butcher), which stays this tag.

Read 2026-11-29 from the sitting of 11-27/28, three cards by the hand tags. The O-Ring on any
nonland permanent "until THIS CREATURE leaves the battlefield" is RemovePermanent alone (Deputy of
Detention, by the 2026-11-06 ruling): the card's own name is not the creature it answers, so Angel of
Sanctions and Sundering Archaic, unreviewed, lose this tag too. "Faces a villainous choice — THEY
sacrifice a nontoken creature" is the villainous edict of 2026-10-14 (Damocles Base, Sword of Kang;
3 of 3 reviewed villainous sacrifices tagged). An Aura that hands its creature "At the beginning of
your upkeep, sacrifice a creature." is one player's edict every turn, beside Mana Chains (Inevitable
End, the one reviewed Aura written so): not the every-player edict Wipe keeps (Wipe.md, Q1).

Read 2026-11-29 (R8; 2 of 2 with Mega Flare): one target per opponent hit "to each of THOSE
creatures" is Mega Flare's "each of the chosen creatures" of 10-27 again (Shellshock, "For each
opponent, choose up to one target creature that player controls. Shellshock deals X damage to each
of those creatures", Removal by hand). Choking Vines' 1 damage to "each of those creatures"
attacking stays untagged, as reviewed on 09-08.

Read 2026-12-08 (R12 of the sitting of 12-06, seven cards Removal by hand and never proposed), all
by the definition: the opponent who CHOOSES the victim and then sees it destroyed, "Target opponent
chooses a creature they control. Destroy that creature." (Imperial Edict; Wei Assassins follows);
EACH OTHER PLAYER is each opponent, on Sothera's trigger (Grave Pact; Savra, Shattergang Brothers
and Syphon Flesh follow); an Aura that makes its creature "sacrifice this creature unless you pay
its mana cost" every upkeep, Mana Chains' tax in another coin (Pendrell Flux); the smallest hit by
DAMAGE, "deals 2 damage to the creature with the least toughness" (Purging Scythe, Drop of Honey's
edict); the creature of theirs you chose, destroyed on a coin flip (Mogg Assassin); damage
REDIRECTED onto "another target creature" (Kor Chant; Kor Dirge, Carom, Razia, Zealous Inquisitor
and Karona's Zealot follow), while the bodyguard's "dealt to this creature instead" stays out; and
the pair of one player's creatures of which you exile one (Cannibalize; Barrin's Spite's "their
controller chooses and sacrifices one of them" is Retribution's). Ruled the same day ("Removal,
restituita"): an edict on a TRIBE's death the card sets off by itself is the same edict, Rampage
of the Valkyries ("Whenever an Angel you control dies", reviewed 11-05 before the definition) is
handed back with this tag.

Read 2026-12-08 in the Burn session ("+Burn e +Removal"): "deal damage equal to its power to YOU
AND any target", the damage to you its price (Ian the Reckless, reviewed 09-12 without tags before
the 09-15 "any target" ruling, handed back with Removal and Burn; a family of one).

Read 2026-12-12 (R4 of the sitting of 12-09, four cards Removal by hand and never proposed, one
family each, each by the definition): the multikicker bite "deals damage equal to his power to each
of up to X targets", a bite at any target (Batroc the Leaper, Removal and Burn; no other card is
written so, Firestorm's and Crackle with Power's amount-first "each of X targets" is another rule
and stays as it was); the coin that picks who sacrifices, "each player flips a coin. Each player
whose coin comes up tails sacrifices a creature of their choice", ONE creature per player taken by a
rule like Mogg Assassin's flip (Goblin Assassin); "each opponent BLIGHTS 1", the -1/-1 counter on a
creature of theirs (High Perfect Morcant, 1 of 12 reviewed blight cards: the 11 others make YOU
blight, a cost or a rider, none tagged); and the Aura that makes its creature's controller
"sacrifice that creature" at the end step with no price (Lingering Death, beside Mana Chains and
Inevitable End). Measured and not read: "TARGET opponent blights 2" (Champion of the Weird, a
sorcery-speed ability paid with life and a blight of its own, untagged by hand 12-09, 0 of 1), and
Slow Motion's Aura "sacrifices that creature unless they pay {2}" and comes back to the hand
(untagged 12-06; its full stop is what Lingering Death needs). Storm, Queen of Wakanda's "Whenever a
creature with flying attacks you, Storm deals damage equal to her power to that creature", Removal
proposed and taken off by hand 12-09, is NOT read as a veto: the same wording is Palazzo Archers
(Removal by hand 09-23, 1 of 2 reviewed) and Sarkhan the Masterless's attack trigger is tagged too,
so no wording tells Storm from them (a question, see the report of that day). Measured: 1816
reviewed Removal, missed 4 to 0, proposed wrongly 1 (Storm), no unreviewed card moved.

Ruled 2026-12-13 (Q8, "Palazzo Archers e Sarkhan perdono Removal"): damage dealt to the creature
that ATTACKS YOU answers only what chose to come at you, and is no Removal. Palazzo Archers and
Sarkhan the Masterless lose the tag by name, and the code blanks the trigger and asks the card again
(DamageToWhatAttacksYou): Storm, Palazzo Archers, Sarkhan and Barbed Foliage, 0 of 4 reviewed
tagged. Unreviewed, Circle of Flame loses the proposal. A target attacking creature is aimed and
stays (Femeref Archers, Divine Retribution, Desert).
