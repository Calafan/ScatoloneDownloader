# Burn

The rulings for `CardEffect.Burn` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

An OPPONENT loses life to what the card does: damage that can land on their face, life they lose, or
life they pay to stop the card; two or more, or one point that comes again and again (2026-11-06).
Lightning Bolt is the card. A creature with haste that is gone at the end of the turn it arrived is
the damage itself, wherever it came from. Out: damage only a creature can take, which is Removal;
the life YOU lose or pay, a price; one point once, a rider; a charge beside what the card just
destroyed, a rider on the kill; what a token the card makes does afterwards; damage or a drain only
another card of a tribe turns on. Beside Removal when the damage can go to a creature as well ("any
target"), beside Wipe when a sweeper catches the players too.

## Faces

- DIRECT DAMAGE at a face (Lightning Bolt, Fireblast, Price of Progress). Damage pointed at a
  creature is how the game kills creatures and is Removal alone (Explosive Shot); "any target" is
  both, because it can go either way. A sweeper is this tag only when it catches the players:
  Inferno's "each creature and each player" is Wipe and Burn, Pyroclasm is Wipe alone (2026-09-15).
- DAMAGE DIVIDED among bare "targets" is this tag, because a face can be one of them (Fireball,
  Rolling Thunder, Pyrotechnics, Meteor Shower, Mogg Mob; 2026-09-20): among "one or two targets"
  (Ral, Monsoon Mage, Forked Bolt, Electrolyze, Arc Mage, Twin Bolt, Fire // Ice; 2026-11-05), "up
  to eight targets" (Blaster Hulk; 2026-10-16), and damage equal to a count divided among any number
  of targets (Orca, Siege Demon; 2026-10-23). Divided among target CREATURES it never reaches a
  player and is not (Pyrokinesis, Fire Covenant, Forked Lightning; 2026-09-20).
- A PLAYER AMONG SEPARATE TARGETS: "each of up to two targets" (Chandra, Hope's Beacon), "another
  target battle or opponent" (Invasion of Regatha) (2026-10-14); "creatures, planeswalkers, and/or
  players" (Soulfire Eruption), "target creature token, player, or planeswalker" (Coalborn Entity)
  (2026-10-23); a player in an "each of up to" list (Volatile Arsonist; 2026-11-05); "X damage to
  each of X targets" (Firestorm), and the same with a multiplied amount, "five times X damage to
  each of up to X targets" (Crackle with Power), Removal as well (2026-12-13), as is "each of one or
  two targets" (Prismari Charm, Storm of Steel; 2026-12-27).
- OTHER NAMES FOR A FACE: "each of your opponents" (Aurelia, the Law Above; 2026-10-16); the player
  the card CHOSE earlier (The Lord of Pain, Saskia the Unyielding, Stuffy Doll), while Sawhorn
  Nemesis only doubles the damage dealt to the chosen player and stays out (2026-11-05); "up to one
  target player" on a loyalty ability that comes again (Chandra, Dressed to Kill's +1) and "an
  opponent chosen at random" (Zaffai, Thunder Conductor) (2026-11-10); "its OWNER loses life equal
  to" for a spell cast from an opponent's library (The Ruinous Powers; 2026-10-14).
- THE WORD ORDER RUNS BOTH WAYS: "deals damage to that player equal to the number of artifacts they
  control" as readily as "deals damage equal to … to that player" (2026-09-20). A relative clause
  opened by "who" or "dealt" may stand between the subject and the verb (Gollum, Obsessed Stalker;
  2026-10-14), or before "equal to" (Spiteful Repossession; 2026-10-23).
- A creature the card has DEAL damage equal to its power, in the bare infinitive: "may have it deal
  damage equal to its power to any target" (Pandemonium, Goblin Razerunners). Ian the Reckless's "to
  you and any target" is this tag and Removal; the damage to you is the price (2026-12-08).
- "ANY TARGET" CHOSEN BEFORE THE AMOUNT is known: "choose any target. Reveal cards … deals damage
  equal to that card's mana value to that permanent or player" (Erratic Explosion; 2026-12-15).

## Life lost

- LIFE LOSS COUNTS FROM TWO (2026-09-20). One point once — a spell, an enters or dies trigger — is a
  rider: eleven reviewed cards drained exactly one with no tag, against two that had it. One point
  that comes AGAIN AND AGAIN — a trigger, an activation, extort — is this tag (Vengeful Bloodwitch,
  Raven of Fell Omens, Wispdrinker Vampire, Mirkwood Bats, Al Bhed Salvagers, Susurian Voidborn;
  2026-09-29), and so is a drain on entering by a card that returns itself to hand (Intimidation
  Campaign; 2026-10-16) and the one point every upkeep at "the second player" (Oath of Mages;
  2026-12-08). X counts, because X is not one, and so does "one life for each" of something
  (2026-09-29).
- "LOSES LIFE EQUAL TO" splits on whose life it is: four cards say YOU lose it, a price, and none is
  tagged (Reanimate, Lich, Teval, Darkstar Augur); when somebody else loses it, it is this tag
  (2026-09-20).
- A life loss at the END of what the opponent does, one thing, "sacrifices a nontoken creature of
  their choice and loses 3 life" (Baron Vladimir Harkonnen; 2026-12-27), or a list, "sacrifices a
  creature of their choice, discards a card, and loses 4 life" (Dusk Mangler, Scarring Memories);
  Mind Drain's one point stays under the threshold.
- "That much life" lost answering a LIFE GAIN (Enduring Tenacity; 2026-10-16).
- HALF THEIR LIFE, lost by an opponent, a target player, a defending player (Alpharael, Stonechosen,
  Betor, Kin to All; 2026-10-16) or each player (Scourge of the Skyclaves, Fraying Omnipotence, Pox
  Plague; 2026-11-29). "Its owner" (Personal Incarnation) and "each player who doesn't win the
  subgame" (Shahrazad) aim at nobody and stay out (2026-11-29).
- An EXCHANGE of life totals is life the opponent loses, and no permanent taken (Mirror Universe,
  Mister Negative, Psychic Transfer, Profane Transfusion, Axis of Mortality, Magus of the Mirror,
  Soul Conduit; 2026-11-08), and so is the totals REDISTRIBUTED among any number of players
  (Reverse the Sands; 2026-12-19).
- A life total that BECOMES THE NUMBER of creatures each player controls (Biorhythm, Shaman of
  Forgotten Ways; 2026-12-12), a low number (Sway of the Stars, Worldfire) or the LOWEST total
  (Repay in Kind) (2026-12-25). One player's total counts as well when it becomes ten at most, or
  half of the starting one (Vraska, Relic Seeker, Magister Sphinx, Master of Cruelties, Torgaar,
  Famine Incarnate; 2026-12-25). Not the highest, which only gains life (Arbiter of Knollridge).

## Upkeeps

- THE UPKEEP TAX is this tag however slowly it burns (Karma, Ancient Runes, Power Surge, Storm
  World; 2026-09-20).
- The same drain HANDED in quotes to other permanents: "has 'At the beginning of your upkeep, you
  lose N life'" (Olinda the Oblivious, Clawing Torment, Relic Bane, Withercrown, 4 of 4 reviewed;
  2026-12-12), and an Aura's "unless you pay 2 life" every upkeep (Morgul-Knife Wound; 2026-10-14).
- An EMBLEM handed to an opponent that burns them every upkeep (Chandra, Awakened Inferno;
  2026-10-23), and a TOKEN handed to an opponent whose quoted ability damages its own controller
  every upkeep (Relic Robber's Goblin Construct; 2026-11-24): the drain the card put on them.
- A PERMANENT that hurts its controller and is HANDED to an opponent burns them, as the token does:
  "this enchantment deals 4 damage to you" and then "target opponent chosen at random gains control
  of this enchantment" (Witch Hunt, Jinxed Idol, Jinxed Ring, Jinxed Choker, Sleeper Agent, Measure
  of Wickedness; 2026-12-25). Not when the damage is an attacker's (Contested War Zone).

## Life paid to stop the card

- LIFE PAID TO STOP THE CARD is life lost, because the card acts on them: "unless that player pays N
  life" (Sirocco, Breathstealer's Crypt, Cleansing, Giant Albatross, Nazgûl Battle-Mace, Sivriss, 5
  of 5 reviewed; 2026-11-06), from two unless charged for each of something (2026-09-20). Also
  "loses that much life unless they sacrifice" (Archfiend of Spite; 2026-10-23) and the choice "that
  player may pay 2 life. If they don't, …" (Umbilicus, Meathook Massacre II; 2026-12-08), and a bid
  of life the opponent can win to stop a counter (Mages' Contest; 2026-12-15). Paid to counter the
  card itself it is the same, a fixed amount or half their life (Dash Hopes, Temporal Extortion),
  and so is life as the second choice of a punisher, "unless target opponent sacrifices a creature
  of their choice or pays 3 life" (Indulgent Tormentor) (2026-12-25). Illicit Auction bids life for
  a creature, not against a spell, and is no burn.
- Life paid for the opponent's OWN ACTION against your permanents is its toll, Protection: they can
  avoid it by not targeting. Ward paid in life (Zul Ashur) and Parnesse, the Subtle Brush's "counter
  it unless that player pays 4 life" (2026-11-06).
- Not read: the "if they DO … otherwise" form, where Zur's Weirding pays life to mill another
  player's draw, a price (2026-12-08).

## Prices

- Damage to YOURSELF (Ancient Tomb, City of Brass, Juzam Djinn; 2026-09-15) and life you lose
  (Reanimate, Lich; 2026-09-20) are a price the card charges, not an effect.
- Cards BOUGHT WITH LIFE: "target player draws N cards and loses N life" with a fixed N is never
  this tag, whoever is pointed at, because whoever pays the life gets the cards (Sign in Blood,
  Blood Pact, Fell Stinger, Unscrupulous Contractor, Insatiable Avarice; 2026-11-06), and Vault
  Plunderer and Silverquill Command drain one, under the threshold anyway. A VARIABLE X pointed at a
  player is this tag: X can be large and the player an opponent, and Eldritch Pact on a full
  graveyard is a kill, not a trade (Eldritch Pact, Pact of the Serpent, Monumental Corruption,
  Damnable Pact; 2026-11-06). YOU drawing X and losing X stays a price (Estinien Varlineau, The
  Speed Demon, Painful Truths). The sentence is blanked and the card asked again, so a drain
  elsewhere keeps the tag (Ob Nixilis, the Adversary's +1).

## Punishers

- THAT PERMANENT'S CONTROLLER is how the old punishers name a face (Psychic Venom, Ankh of Mishra,
  Dingus Egg, Dingus Staff, Haunting Wind, Seizures, Artifact Possession, Stinging Licid;
  2026-09-20), "enchanted artifact's controller" on an Aura (Gremlin Infestation; 2026-12-17), and
  "that source's controller" another, active or passive (New Way Forward, Deflecting Palm, Eye for
  an Eye, Reflect Damage's "is dealt to that source's controller instead"; 2026-12-13).
- An AURA THAT CHARGES ITS CREATURE'S CONTROLLER for the damage that creature is dealt or deals,
  "its controller loses that much life" (Ragged Veins, Visions of Brutality; 2026-12-20), is
  Backfire's punisher with the verb of life: the Aura goes on an opponent's creature.
- A SHIELD ON THE CARD ITSELF is no punisher: "whenever a spell deals damage to this creature, this
  creature deals that much damage to that spell's controller" only answers whoever aims at the
  card, a protection that discourages targeting it (Tephraderm; 2026-12-17). Damage sent on to any
  target stays this tag (Brash Taunter, Screaming Nemesis), and so does the shield that protects
  the player, Eye for an Eye's.
- The damage this creature is dealt, charged to an opponent as LIFE, is Mogg Maniac's damage with
  the verb of life: "whenever this creature is dealt damage, target opponent loses that much life"
  (Barbed Servitor; 2026-12-20). "You lose that much life" stays a price.
- A REDIRECTION, damage "dealt to another target creature, planeswalker, or player instead", is
  this tag when the damage was aimed at somebody else (Captain's Maneuver; 2026-12-19). Damage
  aimed at the card itself or at you and dealt to any target instead is a shield, as Tephraderm's
  is (Glarecaster, Mirrorwood Treefolk, Zhalfirin Crusader).
- A punisher on an opponent's own SACRIFICE is a punisher like the others (Vengeful Tracker, Nazgûl
  Battle-Mace; 2026-11-06).
- "THAT CREATURE'S CONTROLLER loses N life" on ANY creature's combat or death repeats and is this
  tag, whatever else the card does (Revenge of Ravens, Gimli, Counter of Kills, Carnage Gladiator,
  Tetsuko Umezawa, Pursuer, Heat of Battle, Battle Strain, Blood Reckoning, Marchesa's Decree,
  Shriveling Rot, Rakdos Ickspitter; 2026-11-29). A punisher that fires once counts from 3
  (Impending Doom's 3 on its creature's death); no card in the store charges 2 once in this shape,
  so the classifier does not read the threshold, and Banewasp Affliction's toughness is proposed
  (2026-11-29).
- A PUNISHER ON THE CARD'S OWN COMBAT is never this tag, at any size: the controller of the creature
  that blocks this one, that it blocks, that it damages or that dies blocking it (Gloom Sower,
  Vicious Battlerager's 5, Meglonoth's power, Bellowing Fiend, Baneblade Scoundrel, Assembled
  Alphas, Death Charmer; 2026-11-29). Kokusho, the Evening Star is no punisher: each opponent loses
  5.

## Riders on a kill

- A CHARGE ON THE CONTROLLER OF WHAT THE CARD JUST DESTROYED, damage or life, is a rider on the kill
  at any amount and whatever was destroyed, land included (2026-12-13): Detonate, Judgment Bolt
  (which elides the second verb), Icequake, Cinder Cloud, Rending Flame, Burn the Accursed,
  Misthios's Fury and Wisecrack (which shoot the creature first), Blooming Blast, Unleash Shell,
  Kamahl's Sledge's 4, Synchronized Spellcraft; the life lost of Bitter Downfall, Dalek Drone,
  Exterminate!, Inevitable Defeat, Suspended Sentence; the land destroyers Choking Sands, Stench of
  Evil, Orcish Mine, Cryoclasm, Molten Rain, Roiling Terrain.
- The same on a SEPARATE TARGET of the same spell (Bedazzle, The Fall of Kroog, Angrath's Fury,
  Extended Absence; 2026-11-28).
- EXCESS damage dealt to the creature's controller is never this tag (Pigment Storm, Gandalf's
  Sanction, Ravenous Tyrannosaurus, Flame Spill, Ram Through; 2026-11-12).
- In each case only the charge is blanked and the card asked again, so a burn of its own elsewhere
  stays (Liliana, Death Mage's −7).
- NOT A RIDER (2026-11-29): a charge in a trigger of its own (Mage Hunters' Onslaught's "whenever a
  creature blocks this turn, its controller loses 1 life"), a mode or an ability on a line of its
  own (Consuming Sinkhole, Nicol Bolas, Planeswalker), and a target that is a card, no kill
  (Klothys, God of Destiny).

## The shot with legs

- A CREATURE WITH HASTE THAT IS GONE AT THE END OF THE TURN it arrived is a burn spell with legs: it
  attacks once and then is not there any more, so what it really did was put its power on a face
  (2026-11-06). Whether it dies (Ball Lightning, Spark Elemental, Blistering Firecat, Groundbreaker,
  Lightning Skelemental), bounces (Viashino Sandstalker, Archwing Dragon, Glitterfang, Fleeting
  Effigy at "your end step"), is exiled, or goes back to the command zone.
- BY KEYWORD: encore, unearth, blitz and dash, also printed without the reminder (Phyrexian Dragon
  Engine, Ziatora's Envoy, Broodmate Tyrant), and the same keywords handed to other cards
  (Graywater's Fixer, Dregscape Sliver, Sedris, Henzie "Toolbox" Torre) (2026-10-23). Not unearth on
  an artifact (Mask of the Jadecrafter).
- MADE by the card: a hasty token gone at the next end step (Urabrask's Forge, Balduvian Dead,
  Daring Piracy; 2026-10-14); a token COPY given haste (Kiki-Jiki, Hate Mirage, Lagomos, Chandra,
  Acolyte of Flame, Mimic Vat, the populate of Determined Iteration; 2026-10-23), and the copy of a
  creature spell (Choreographed Sparks; 2026-11-28); a token copy whose sacrifice or exile at the
  end step is in its own quotes (Kindle the Inner Flame, Electroduplicate, Chandra, Flameshaper's
  +1, Mirage Phalanx's "Exile it at end of combat.", Heat Shimmer; 2026-12-12). Not lands that
  become copies, with no token (March from Velis Vel), nor the copy of an enchantment (Esper Terra).
- TAKEN from anywhere (2026-11-06): the library, milled, exiled from the top or searched for (Random
  Encounter, Anzrag's Rampage, Zirilan of the Claw); a graveyard (Balduvian Atrocity, Corpse Dance,
  Shallow Grave, Push // Pull, Coalstoke Gearhulk, Wake to Slaughter, Apprentice Necromancer,
  Goryo's Vengeance), also when it comes back every turn (Dawn of the Dead; 2026-12-19; Kheru Lich
  Lord; 2026-12-25); a hand (Through the Breach, Sneak Attack, Terminal Velocity, whose sacrifice is
  in the quotes it grants, and Purphoros, Bronze-Blooded, whose haste is on another line); the
  command zone (Hellkite Courser); and returned to a hand or the command zone at the end step (Swift
  Warkite).
- A token that is NO COPY, with haste and the sacrifice in the quotes it is given: "create a 3/1 red
  Elemental creature token named Spark Elemental. It has trample, haste, and 'At the beginning of
  the end step, sacrifice this token.'" (Sparkspitter; 2026-12-17). Only this wording is read: of
  every token made with haste, 47 of 100 reviewed are tagged.
- Put onto the battlefield TAPPED AND ATTACKING from a hand by an attack trigger and returned at the
  next end step (Ilharg, the Raze-Boar), also from the DEFENDING player's hand, because the card was
  never on their battlefield and this is no Act of Treason (Zara, Renegade Recruiter) (2026-11-28).
- Out: a creature STOLEN and sacrificed at the next end step (Slave of Bolas, In Thrall to the Pit
  kicked, Angrath, the Flame-Chained's −3). Its attack is Act of Treason's, which nobody calls burn;
  what the sacrifice adds is the creature gone from its owner for good, Removal beside the Steal
  (2026-11-06).
- Out: a card that is no CREATURE card (Arms Race, Kami of Industry, Moira and Teshar), read by the
  words, because a type-blind rule reaches exactly the last two (2026-11-06).
- Out: a body an attack trigger puts onto the battlefield TAPPED AND ATTACKING and takes away at end
  of combat. It joins an attack already declared, an extra attacker (Tokens), not the shot with
  legs, which has haste and attacks on its own (Arthur, Marigold Knight, Dorothea, Vengeful Victim,
  Kavaron Harrier, Altaïr, Mirror-Style Master, Mordor Trebuchet; 2026-11-28).
- Out: a cast that MAY TURN OUT A CREATURE. Strago and Relm casts the first instant, sorcery or
  creature off an opponent's library and gives a creature haste and "At the beginning of the end
  step, sacrifice this creature."; the creature is one of three outcomes, not what the card does
  (2026-12-13). The card's own "sacrifice this creature" is read with quoted text blanked out, so a
  drawback written in quotes for another creature counts only in the shapes above (Terminal
  Velocity, the token copies).

## Tokens and emblems

- What a TOKEN the card makes does afterwards is the token's: the card that makes a body earns
  Tokens, and the body's damage is the body's (2026-11-06). The 0/1 Wizard that pings on every
  noncreature spell, Keimi, Tatsunari's Frog, Kaito, Dancing Shadow's Drone. It is keyed on "this
  token" inside the quotes, so an ability granted to a creature you already control keeps the tag
  (Black Mage's Rod says "this creature"; Fire Whip burns on a line of its own). The hasty token
  gone at the end step is the shot with legs above.
- An EMBLEM is not a body: it cannot be answered and never dies, so the damage it deals is the
  card's burn whatever sets it off (Narset of the Ancient Way, Koth, Fire of Resistance, Chandra,
  Spark Hunter, Karn, Living Legacy, Ral, Izzet Viceroy; 2026-11-24). Ajani Steadfast's emblem only
  prevents damage and is none.

## Tribes

- DAMAGE OR A DRAIN THAT ONLY ANOTHER CARD OF A TRIBE TURNS ON waits on cards the card is not, and
  needs a tribal deck, whichever the verb (2026-12-20): another member entering, attacking or dying
  (Obyra, Dreaming Duelist's "Whenever another Faerie you control enters, each opponent loses 1
  life", Boggart Cursecrafter's "Whenever another Goblin you control dies, this creature deals 1
  damage to each opponent", Aether Charge's Beast, Elderfang Venom's Elf, Knights' Charge's Knight),
  a spell of the tribe cast (Gev, Scaled Scorch's Lizard), a card of it revealed from the hand
  (Invasion of the Giants' Giant). A Villain is a tribe like the others (Crossbones, Doom Reigns
  Supreme). A card that MAKES that tribe itself keeps its burn (Aatchik's Insects, Boggart
  Mischief's Goblins, Criminal Enterprise's Villain), and so does one that IS of it and says "a",
  firing on itself (Leeching Sliver, Sanctum Seeker, Defiant Thundermaw). "Another creature you
  control" is any body and keeps it (Thunder of Unity), and a basic land type is no tribe (Valakut,
  the Molten Pinnacle's Mountains).
- The same for the damage of Be'lakor, the Dark Master, on another Demon entering and of Champion of
  the Path on another Elemental, and for a spell of the tribe cast by ANY player (Quill-Slinger
  Boggart's Kithkin) (2026-12-26).
- A hasty creature card of ONE TYPE put in and gone is fed only by a tribal deck, the exception
  Reanimate keeps too (Incandescent Soulstoke's Elemental card from the hand; 2026-11-06). The
  keyword a Sliver hands its own tribe stays, because the card is of the tribe and has it too
  (Dregscape Sliver, Sliver Gravemother).

## Other borders

- A card that HANDS BACK THE LIFE IT DEALS is worth nothing: damage, then "target opponent gains N
  life" (Fiery Justice; 2026-11-06).
- Printed tokens, dungeons, emblems and ante cards carry no tags at all (The Ring, Tomb of
  Annihilation, Tempest Efreet); both rules are in `CardEffect`.

## Measured and rejected

Recorded so that they are not measured again.

- The broad "loses that much life" after any trigger: only the answer to a life gain is read
  (2026-10-16), and the damage dealt to a creature or by it in the shapes above (2026-12-20).
- For the punisher on a creature's combat, "only when the punisher is the whole card" and "never on
  a creature": Carnage Gladiator and Gimli are Burn (2026-11-29).
- "To that permanent or player" on its own for damage to an any-target chosen earlier: 6 tagged of
  18 reviewed, the twelve untagged being damage doublers and prevention, so only the wording after
  "choose any target" is read (2026-12-18).
- "Enchanted X's controller" on its own: 18 tagged of 33 reviewed, every kind of Aura line, so only
  the damage dealt to it is read (2026-12-18).

## Open

- Burn by hand and not read, each the only card with its wording: Blim, Comedic Genius (life lost
  per permanent controlled but not owned), Yurlok of Scorch Thrash (unspent mana), Deadpool, Trading
  Card ("you lose 3 life", reaching an opponent only through the exchange of text boxes), Captive
  Audience ("your life total becomes 4", read from the opponent who receives it) (2026-11-28).
