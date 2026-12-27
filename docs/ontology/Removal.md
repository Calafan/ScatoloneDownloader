# Removal

The rulings for `CardEffect.Removal` as they stand today. The one-line tooltip shown in the tagger
is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

ONE creature or planeswalker of somebody else's leaves the battlefield FOR GOOD because of your
card, taken by a TARGET (one or more) or ONE per player by a RULE (2026-11-24). Swords to Plowshares
is the card. For good: destroyed, exiled (for as long as the card stays, too), killed by damage, a
fight or a toughness malus, shuffled into a library or put on its bottom, made a noncreature. One
per player: the edict, the punisher, the smallest, the most votes. Out: your own creatures; a blink
or any exile that gives the creature back (at the next end step, when a tapper untaps, when a Saga
ends); a creature card in a graveyard; two or more from one side, or each creature, by a rule, which
is Wipe; "permanent" in the target, which is RemovePermanent; the top of a library or an exile its
owner may play, which is Bounce; "-N/-0", which is Pacify. Four exceptions are kept, each with its
why below: a tribe (a target limited to a creature type, damage only another card of the tribe
turns on), what only touches its blocker, a spell that only sets up damage on your next spells, and
a token's one-point ping.

## Damage

- DAMAGE to a target creature or planeswalker, or to "any target", whatever the amount: one point
  from the card itself is as much this tag as five (2026-11-24). A fireball DIVIDED among several
  things counts, and so does a QUALIFIED target — "target ATTACKING creature", "target creature AN
  OPPONENT CONTROLS" (2026-09-17).
- Damage EQUAL TO a creature's power is how the game writes one creature hitting another, in any
  word order ("target creature deals damage TO ITSELF equal to its power"), with any length of
  filler (Slash of Light) and to any qualified destination: "to target creature an opponent
  controls", "to up to one other target creature", "to each of two other target creatures", "to any
  other target" (2026-09-19). Divided among targets too (Captain America, First Avenger; Orca, Siege
  Demon; 2026-10-27), and "to you and any target", the damage to you being the price (Ian the
  Reckless; 2026-12-08). "To that creature and that player" hits both (Friendly Fire, Burn too;
  2026-12-25).
- The AMOUNT may be written any way: "half X damage, rounded down" (Banshee), "X plus 1 damage"
  (Meteor Shower), "X damage to each of X targets" (Firestorm) (2026-09-19); "that much" and "twice
  that much" (2026-10-14); "that amount of" and "twice X" (Fear of Burning Alive, Torch the
  Witness), and "that permanent" after a target chosen first (Galvanic Discharge) (2026-10-16);
  "five times X damage to each of up to X targets" (Crackle with Power; 2026-12-13); "each of one or
  two targets" (Prismari Charm, Storm of Steel; 2026-12-27).
- A TRIGGER's damage to any target (Spider-Man 2099, Sawblade Skinripper), a repeatable ping at an
  attacking or blocking creature (Crimson Manticore, Marjhan, Sawback Manticore), a tapped bite that
  takes the reply (Gargantuan Gorilla, Karplusan Yeti), each creature you control dealing damage to
  one of theirs (Case of the Gateway Express), and damage dealt INSTEAD of combat damage (Farrel's
  Zealot, Soltari Guerrillas, Farrel's Mantle) (2026-10-16).
- A target chosen first and hit after: "deals 3 damage to it" (Grisly Sigil), "to each of the chosen
  creatures" (Mega Flare) (2026-10-27); one target per opponent hit "to each of those creatures"
  (Shellshock; 2026-11-29); a chosen target all your big creatures hit (The Bears of Littjara's
  chapter III, Kamahl's Will; 2026-11-12); X target ATTACKING creatures made blocked and hit "to
  each of those creatures", aimed like Desert and like Winter Blast (Choking Vines; 2026-12-13);
  any target chosen first and hit "to that permanent or player" once the amount is known, the
  creature face of what Burn reads as its player face (Erratic Explosion; 2026-12-20).
- Damage at a creature of the player your source has just hit: the condition is only the trigger
  (Chandra's Incinerator, The Sea Devils; 2026-11-24).
- The smallest hit by damage, "deals 2 damage to the creature with the least toughness" (Purging
  Scythe), and damage REDIRECTED onto "another target creature" (Kor Chant, Kor Dirge, Carom, Razia,
  Zealous Inquisitor, Karona's Zealot) (2026-12-08), whose destination may be any of "creature,
  planeswalker, or player" (Captain's Maneuver; 2026-12-15). The bodyguard's "dealt to this
  creature instead" is out, and so is damage sent to a creature YOU control (the en-Kor cycle).
- An Aura that deals back to its creature the damage that creature deals (Guilty Conscience;
  2026-12-15). Backfire and Binding Agony hit the creature's CONTROLLER, and stay Burn.
- Every creature DEALT DAMAGE destroyed, for one turn or for as long as the card stays: any damage
  becomes a kill (Shriveling Rot, Death Pits of Rath; 2026-12-19).
- The multikicker bite "deals damage equal to his power to each of up to X targets" (Batroc the
  Leaper; 2026-12-12).

## Fights

- A FIGHT has to name what it fights: the bare word is also the name of a mode, and School Daze
  offers "Fight Crime", which counters a spell and draws a card (2026-09-19).
- A fight or a bite naming "the creature an opponent controls" counts (Beastie Beatdown;
  2026-10-16). A fighter limited to a creature type does not, nor a fight with a target of one tribe
  (Ayula, Queen Among Bears; Sawblade Slinger's "fights target Zombie an opponent controls")
  (2026-11-12).
- A fight against a creature CHOSEN first, "Choose target creature an opponent controls. … Target
  creature you control fights that creature" (Time to Feed; 2026-12-17).

## Shrinks

- A creature at zero toughness dies exactly as one that is destroyed, in both vocabularies — "target
  creature gets -3/-3" and "put a -1/-1 counter on target creature" (2026-09-15). The TOUGHNESS has
  to go down: "-2/-0" is Pacify. Aimed at ONE named creature: "each creature gets -1/-1" is a Wipe.
- A BASE toughness of zero is the same death, "target creature has base power and toughness 0/0
  until end of turn" (Multiply by Zero, beside its Pacify; 2026-12-20).
- ANY toughness malus counts, whatever its size and whatever happens to the power: "+2/-1" (Funeral
  Charm), "+1/-1" (Coils of the Medusa), "-0/-1" (Ironclaw Curse), a "-2/-1 counter" (Contagion)
  (2026-09-19). An AURA says "ENCHANTED CREATURE gets -2/-2" rather than "target", and counts the
  same.
- -1/-1 counters on a creature CHOSEN in the sentence before, here by a die roll (Attempted Murder;
  2026-10-30); a -1/-1 counter every draw step (Giant Oyster); "then if that creature's power is 0
  or less, destroy it" (Depressurize) (2026-10-16).
- "Each opponent BLIGHTS 1", a -1/-1 counter on a creature of theirs (High Perfect Morcant;
  2026-12-12), and "Target opponent blights 2" at one opponent, the life and the blight of your own
  being the price (Champion of the Weird; 2026-12-13). Blight YOU do, a cost or a rider, is not this
  tag.
- A shrink aimed at a creature YOU CONTROL is a pump with a price (Ashnod's Battle Gear;
  2026-09-19), in counters too: "put two -1/-1 counters on target creature you control" (Defiant
  Greatmaw; 2026-12-17).

## Edicts

- ONE creature per player taken by a rule is an edict, in any wording, provided it reaches them
  (2026-09-17): "each opponent sacrifices a creature"; "EACH PLAYER sacrifices A creature", although
  it costs you one, since one creature each is not a board (Fleshbag Marauder, Plaguecrafter,
  Accursed Marauder; 2026-09-27); the edict that EXILES, "each opponent chooses a creature they
  control and exiles it", even repeated (2026-09-28).
- The edict offered as a VILLAINOUS CHOICE, "they sacrifice a nontoken creature" too (Damocles Base,
  Sword of Kang; 2026-11-29), and the PUNISHER that lets them keep the creature for life or another
  price (Bellowing Mauler, Fandaniel, Fatal Lore, Pillar Tombs of Aku, Mogis, Tomb Blade, Unnatural
  Hunger; 2026-10-16), a discard offered beside it included (Remorseless Punishment, Polygraph Orb;
  2026-12-25). Not the punisher that takes any nonland PERMANENT, which is seldom a creature
  (Tergrid's Lantern, Rottenmouth Viper).
- One permanent of EACH type sacrificed by each player takes a creature for certain (Catch //
  Release; 2026-12-25), where a choice BETWEEN types does not. So does a creature in the list of
  what each player loses (Smallpox; 2026-12-25).
- A QUALIFIED edict (Papalymo Totolymo), "then sacrifices a nontoken creature" (Vile Mutilator), the
  creature with the least power (Drop of Honey, Wipe too), the most votes (Vault 11: Voter's
  Dilemma), and "chooses and sacrifices one of those creatures" between two targets (Retribution)
  (2026-10-16).
- The edict between two targets of the same player, "sacrifices one of them" (Incriminate), the
  creature you and the opponent each choose secretly among theirs (Malik, Grim Manipulator), ONE
  creature each player chooses (The Horus Heresy), and one creature per opponent named by its power,
  "destroy those creatures" (Highcliff Felidar) (2026-10-27). The STATISTIC edict that exiles "a
  creature with the greatest power among creatures target opponent controls" (Fall of the Impostor;
  2026-11-05).
- The opponent who CHOOSES the victim and then sees it destroyed, "Target opponent chooses a
  creature they control. Destroy that creature." (Imperial Edict, Wei Assassins); EACH OTHER PLAYER,
  which is each opponent (Grave Pact, Savra, Shattergang Brothers, Syphon Flesh); the creature of
  theirs you chose, destroyed on a coin flip (Mogg Assassin); the pair of one player's creatures of
  which you exile one (Cannibalize) or they sacrifice one (Barrin's Spite) (2026-12-08).
- The coin that picks who sacrifices, "each player whose coin comes up tails sacrifices a creature
  of their choice" (Goblin Assassin; 2026-12-12).
- The edict on COMBAT DAMAGE, "whenever this creature deals combat damage to a player, that player
  sacrifices a creature of their choice", is the edict on the attack one step later (Demon of
  Loathing, Cabal Executioner, Wasitora; 2026-11-24).
- An edict on a TRIBE's death that the card sets off by itself (Rampage of the Valkyries, "Whenever
  an Angel you control dies"; 2026-12-08).
- The edict at EACH OPPONENT'S upkeep, every turn, lands only on them (Sheoldred, Whispering One;
  the emblem of Sorin, Solemn Visitor; 2026-09-28). The same edict for EVERY player is Wipe's.
- Out, as Wipe's: TWO or more creatures, or half of them, sacrificed from ONE side (Jecht's "each
  opponent sacrifices two creatures", Rush of Dread's half, Make an Example's pile; 2026-11-08), and
  "each opponent sacrifices THAT MANY creatures" (Ravenous Rotbelly; 2026-11-24); two each from
  every player (Call to the Void; 2026-10-27); the SAME edict EVERY TURN for every player (Ruthless
  Winnower; 2026-11-08), also when it falls only on a turn with no attack (Keldon Twilight;
  2026-12-19); damage to a target player "AND EACH CREATURE that player controls" (Chandra's Flame
  Wave, Radiating Lightning, Urabrask's Saga; 2026-12-24).

## Auras and upkeeps

- An Aura that can exile what it holds (2026-10-14), and one for an "artifact or creature" whose
  creature "gets -1/-1" (Clawing Torment; 2026-10-27).
- An Aura that burns its creature every upkeep, "this Aura deals 4 damage to enchanted creature"
  (Fatal Attraction; 2026-12-23). Damage dealt once as the price of a pump is Buff alone
  (Tilonalli's Crown).
- A CUMULATIVE UPKEEP an Aura hands the creature, paid in mana or in life (Mana Chains,
  Decomposition): it does not stop the creature attacking or blocking, it makes it cost until its
  controller lets it go (2026-12-13). The same tax in another coin, "sacrifice this creature unless
  you pay its mana cost" every upkeep (Pendrell Flux; 2026-12-08), and "sacrifices that creature
  unless they pay {2}" (Slow Motion; 2026-12-13), whose return to the hand is a rider, and
  "sacrifice this creature unless you discard a card" (Coral Net; 2026-12-15). The same tax from an
  Aura for ANY permanent is RemovePermanent alone (Essence Leak; 2026-12-19).
- An Aura that hands its creature "At the beginning of your upkeep, sacrifice a creature." is one
  player's edict every turn (Inevitable End; 2026-11-29), and so is the end step's "that player
  sacrifices that creature" with no price (Lingering Death; 2026-12-12). Neither is the every-player
  edict that Wipe keeps.
- An Aura that makes the creature a noncreature artifact for as long as it stays is this tag and
  Pacify (Sugar Coat, In Too Deep; 2026-11-24). An Aura for ANY nonland permanent that does the same
  is RemovePermanent and Pacify, not this tag: the breadth of Vindicate, not an answer to one
  creature (Minimus Containment; 2026-11-24). Of the 101 reviewed cards tagged RemovePermanent by
  hand, 99 carry no Removal; the two that do, Molten Collapse and Witherbloom Command, have a
  separate creature mode (2026-11-06).

## For good or given back

- SHUFFLED into its owner's library (Floodpits Drowner; 2026-10-16) or put on its BOTTOM (The Spot's
  Portal, Dramatic Accusation) is answered; on TOP it is handed straight back, Bounce (Time Ebb)
  (2026-09-19). A PERMANENT shuffled away is RemovePermanent alone (Audacious Swap; 2026-10-27).
- A creature MADE A NONCREATURE — a Treasure, a Clue, a Food — or turned face down for good, a 2/2
  with no abilities (Cyber Conversion) (2026-10-14). A Treasure for good is this tag alone (Vraska,
  Betrayal's Sting's −2; 2026-11-05), and the colour of the Treasure need not be said (2026-11-06).
- A creature STOLEN and sacrificed at the next end step is gone for good, a kill beside the Steal,
  in either order of the words (In Thrall to the Pit's kicker, "gain control of it … at the
  beginning of the next end step, sacrifice it" in Spinal Embrace; 2026-12-17).
- Loyalty counters taken off a planeswalker an opponent controls, "remove twice X loyalty counters"
  (Confront the Past; 2026-11-05).
- An O-RING held by the card that took it, "until this creature leaves the battlefield", returning
  "the exiled card" (Fiend Hunter, Faceless Butcher, Gelatinous Cube; 2026-11-24). An O-ring on any
  NONLAND PERMANENT is RemovePermanent alone, and the card's own name or "this creature" is not the
  creature it answers (Deputy of Detention, Angel of Sanctions, Sundering Archaic, Constable of the
  Realm's "up to one other"; 2026-12-19).
- An O-RING ON A SAGA is Pacify alone: the creature comes back when the Saga is sacrificed after its
  last chapter (Summon: Ixion, Trial of a Time Lord, Vault 13: Dweller's Journey), and so is a Saga
  that exiles a creature at chapter I and returns "the exiled card" at a later one (The Princess
  Takes Flight, The Measure of a Man) (2026-11-24).
- A PHASING that lasts as long as the card does (Oubliette; 2026-10-14); a nonland PERMANENT phased
  out for as long as you control the card is RemovePermanent (The Phasing of Zhalfir; 2026-11-08). A
  tapper's "remains tapped" is Pacify, and so is an exile that ends when the card UNTAPS (Tawnos's
  Coffin) (2026-10-16).
- A BLINK of any creature is out (Twining Twins, The Eternal Wanderer, Explosive Getaway;
  2026-10-14): a return that follows "If you do," (Astral Drift, Astral Slide; 2026-10-27), ", then
  return it to the battlefield" after a longer type list (Flicker of Fate, Vizier of Deferment;
  2026-11-05), and "Return the exiled CARDS to the battlefield … at the beginning of the next end
  step" (Disorder in the Court; 2026-11-24). The plural only: "the exiled CARD" is also the O-ring's
  return when it leaves.
- An exile its owner may PLAY from is Bounce (Extraordinary Journey; 2026-10-14), "for as long as
  that card remains exiled" too (Prowl, Stoic Strategist; 2026-10-27), and so is Suspend's exile
  with time counters (2026-11-24).

## Whose creature

- Your OWN creature, and a creature YOU OWN, are out (2026-10-14): Cold Storage, Safe Haven, Niko,
  Y'shtola, and "exile any number of target creatures and/or planeswalkers you control" (Semester's
  End; 2026-11-05). A delayed destroy counts when its target is not yours (Blood Frenzy) and not
  when the card picks your own (Mogg Cannon, Stone Giant) (2026-10-16).
- A creature CARD IN A GRAVEYARD answers nobody (Eater of the Dead, Summoner's Sending; 2026-09-19):
  "target creature card" (Lazotep Quarry; 2026-10-16), and a target "creature or another card" there
  (Nahiri, the Unforgiving's "creature or Equipment card"; 2026-11-10). A target that may be a
  creature on the battlefield OR a creature card in a graveyard keeps its battlefield half (Savior
  of Ollenbock; 2026-11-05).
- These vetoes, and the combat ones, are read clause by clause across the WHOLE card, so that
  killing one of theirs and blinking one of yours keeps the tag (2026-09-19).

## What the target names

- "PERMANENT" in the target is RemovePermanent, whatever narrows it: "destroy target \<colour>
  permanent" is broad, the same reason Vindicate lives there (2026-09-20). A NONCREATURE target is
  out, though it ends in the same letters.
- A list that includes the creature counts: "artifact or creature" (Transforming Flourish), an
  artifact creature (Hearth Charm, Chandler) (2026-10-16), "destroy the chosen permanent" after a
  target creature, planeswalker or Vehicle (Quag Feast; 2026-10-27), and a type list that closes on
  the planeswalker, any number of them (Fracture's "destroy target artifact, enchantment, or
  planeswalker", The Elderspell) (2026-11-12).
- A colour that turns the answer into an exile, "if that permanent is black, exile it instead"
  (Divine Smite; 2026-11-12).
- "The chosen creature(s)" (Expel the Unworthy, V.A.T.S., Sadistic Shell Game), "each of those
  creatures with flying" after a tap of X targets (Winter Blast), and a random mode like any other
  mode (Umaro, Summon: Magus Sisters) (2026-10-16).

## Tribes

- A target LIMITED to a creature TYPE is out, by the tribal rulings that hold across every tag (King
  Suleiman, Knight of the Mists, Rashida Scalebane, Phoenix Down, Human Frailty; 2026-11-24): 7 of
  the 9 reviewed cards written so were untagged when it was ruled.
- A list that goes on past the type into a plain creature is not limited (Thraben Exorcism's "exile
  target Spirit, creature with disturb, or enchantment"), and a "non-Type" target or edict is not
  limited to a type (Gelatinous Cube's "target non-Ooze creature", Pharika's Spawn's "a non-Gorgon
  creature", Anowon, the Ruin Sage, Wipe too) (2026-12-25). A list that ends on the type stays out
  ("target Human creature").
- DAMAGE THAT ONLY ANOTHER CARD OF A TRIBE TURNS ON is out, for this tag as for Burn: another member
  entering (Dragon Tempest's Dragon, Vigilante Justice's Human) or a spell of the tribe cast (Lys
  Alana Bowmaster's Elf) waits on cards the card is not, and needs a tribal deck. The exceptions are
  Burn's: a card that makes the tribe itself, or is of it and says "a", firing on itself, keeps the
  tag (2026-12-20).
- Be'lakor, the Dark Master's damage to any target on another Demon entering is out as well. Only
  DAMAGE is meant: a -1/-1 on the same trigger keeps the tag (Harald Unites the Elves) (2026-12-26).

## Combat

- What only touches its BLOCKER is out, however the game writes it: "target creature it's
  blocking", "whenever this creature blocks" (Plasma Caster's blocker; 2026-11-24). It answers
  only a creature that has already chosen to fight it, a combat trick, as Wipe keeps the same
  combat shapes out: 0 of 93 reviewed cards so written are tagged. The same when the card hits, as
  it dies, each creature "it blocked this combat" (Cathedral Membrane, no tag; 2026-12-24).
- Damage dealt to the creature that ATTACKS YOU answers only what chose to come at you, and is out
  (Storm, Queen of Wakanda; Palazzo Archers; Sarkhan the Masterless; Barbed Foliage; Circle of
  Flame; 2026-12-13). A target attacking creature is aimed and stays (Femeref Archers, Divine
  Retribution, Desert).
- "And this creature assigns no combat damage" names no victim (Goblin Vandal; 2026-10-16), nor
  does "destroy target land unless its controller has this creature deal 2 damage to them"
  (Dwarven Driller; 2026-12-15).

## Spells, abilities and tokens

- A SPELL that only sets up damage on the next spells you cast removes nothing by itself (Season of
  the Bold); a permanent with that trigger still is this tag (Flaming Tyrannosaurus, Surtr)
  (2026-11-24).
- A removal ability GRANTED for one turn counts, from a spell as from a permanent (Dead Before
  Sunrise, Gaze of Pain, Vorinclex // The Grand Evolution; 2026-10-16), and so does an ultimate's
  EMBLEM (Chandra, Spark Hunter; 2026-10-16).
- A token's ONE-POINT ping is out (Tibalt, Rakish Instigator): the token is the card's body, Tokens,
  and one point from it is not the card's answer. Measured when it was kept: 0 of 10 reviewed
  tagged, against 88 of 88 for the same ping from the card itself and 4 of 4 for two points or more
  from a token, which count (2026-11-24).
- A TOKEN destroyed or exiled is a creature answered: "target creature token" and "target token an
  opponent controls" (Dogged Hunter, Kraul Whipcracker; 2026-12-19).

## Other borders

- ANNIHILATOR is not this tag: its victim is a permanent of their choice, and 6 of the 7 reviewed
  cards carrying it are untagged (Eldrazi Ravager, Breaker of Creation, Nulldrifter, Azlask, Idol of
  False Gods, Hideous Taskmaster; Nazgûl Battle-Mace keeps its Burn) (2026-10-27).
- A pure sweeper is Wipe alone (Misfortune, Withering Wisps; 2026-10-16): 200 of the 212 reviewed
  Wipes carried no Removal. EACH creature dealing damage equal to its power to itself is a Wipe
  whatever qualifies it (Solar Blaze, Wave of Reckoning, The Akroan War's chapter III, "each tapped
  creature"; 2026-11-24).
- HAUNT names a creature without removing it: "exile it haunting target creature" is not an exile
  (Benediction of Moons; 2026-12-17).

## Measured and rejected

Recorded so that they are not measured again.

- A threshold on the toughness malus, requiring real power loss or two whole points, read four hand
  tags as a rule, and they were slips (2026-09-19).
- "Destroy target \<colour> permanent" as this tag, on the reading that such a card is aimed at a
  creature in practice: it ran a day and went back to RemovePermanent (2026-09-20).
- For the edict on combat damage, the broad "that player sacrifices a creature" also reaches the
  upkeep edicts that are Wipe's (Ruthless Winnower), so the rule is kept to "deals combat damage"
  (2026-11-24).
