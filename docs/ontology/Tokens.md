# Tokens

The rulings for `CardEffect.Tokens` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

CREATURE BODIES added to YOUR side, other than a creature face of the card itself: a creature token;
a land, artifact, enchantment, planeswalker or token made a creature, the card itself too; a card
face down as a 2/2; a copy of a creature or of a creature spell; for good or for a turn
(2026-12-17). From a NONCREATURE card, or from a card's instant, sorcery, Adventure or Omen face,
one body is enough; a CREATURE must make three at once, or make them again and again (2026-09-24).
Lingering Souls is the card; Bitterblossom shows the repeat and Siege-Gang Commander the three at
once. Out, each with its why below: a Treasure, Clue, Food or Lander token; a Vehicle; a copy of a
noncreature; a card that transforms into a creature; a body handed to somebody else; a Lieutenant; a
body on a tribe's trigger the card cannot set off by itself.

## What a body is

- A Treasure, Clue, Food or Lander token is a resource the card hands over in passing, not a board
  presence: no creature, nothing a go-wide deck is built on (2026-09-15). A "noncreature token"
  named in passing makes nothing (Bloodroot Apothecary, The Third Doctor; 2026-10-13).
- A body need not arrive as a token: earthbend and "all lands are 1/1 creatures" (Nature's Revolt)
  count, since a go-wide deck cares about the creatures, not the wording that made them
  (2026-09-19). AWAKEN is the same body, paid for beside the spell (Mire's Malice, Clutch of
  Currents, Sheer Drop, Ruinous Path, Roil Spout; 2026-12-24).
- A TEMPORARY body is a body, sacrificed or exiled at the end step or at end of combat: it attacks
  and can be sacrificed (Kiki-Jiki's copies, myriad, mobilize, Nahiri, the Unforgiving; 2026-11-10).
- FACE DOWN as a 2/2: cloak and manifest dread (2026-09-19); plain manifest, under the creature rule
  (Guardian of the Forgotten; 2026-10-15); "cloak those cards", a pile with library cards in it
  (Become Anonymous; 2026-10-27); cards put face down out of a library or a fresh mill (Cybership,
  The Cyber-Controller; 2026-10-13); a land cast face down by disguise or morph (2026-10-15), and
  any noncreature card (Gift of Doom, Concealed Weapon, True Identity; 2026-10-24). Out of a
  graveyard or exile it is reanimated, not made (Ghastly Conscription, Death in Heaven, Missy;
  2026-10-15), and nothing when somebody else manifests (2026-10-15).
- LIVING WEAPON and JOB SELECT hand the Equipment a Germ or a Hero to carry it (2026-09-19).
- INCUBATE is a body (Eyes of Gitaxias; 2026-09-29), repeated too, "X times" or "five times"
  (Progenitor Exarch, Elesh Norn; 2026-10-13). AMASS printed bare (Barad-dûr, Gríma Wormtongue,
  Sauron, the Dark Lord; 2026-10-13) and MYRIAD printed bare (Battle Angels of Tyr, The Master,
  Multiplied; 2026-11-10) keep their bodies.
- A NAMED token that never says "creature token": its type only in the reminder text ("Create a
  Spellgorger Weird token. (It's a {2}{R} 2/2 Weird creature…)"; 2026-09-19), after a quoted ability
  (Twisted Sewer-Witch; 2026-10-15), or nowhere, a Tarmogoyf token printed with no reminder (Disa
  the Restless; 2026-10-27). The verb may come at the END of the sentence: Stridehangar Automaton's
  "those tokens plus an additional 1/1 Thopter … are created instead" (2026-09-19).
- DECAYED's reminder, "it can't block. When it attacks, sacrifice it at end of combat", is the
  token's own life and no repeat of the ability that made it (2026-11-05).

## Animated permanents

- A land, artifact or enchantment that animates ITSELF is a body (2026-12-12): the Restless lands,
  Cavernous Maw, Mishra's Factory, Levitating Statue, Eye of Malcator; Emergent Haunting,
  Reverberating Summons, Case of the Gorgon's Kiss; an enchantment that calls itself "this
  permanent" (the Hidden, Opal and Veiled cycles, Veil of Birds); an enchantment with no printed
  size, its power and toughness set by a characteristic (Beorn's Hospitality, Cacophony Unleashed,
  Lurking Evil, Ride the Shoopuf, Myth Realized).
- So is a PLANESWALKER that becomes a creature (2026-12-25): by a loyalty ability (Gideon Jura,
  Gideon, the Oathsworn, Sarkhan, the Dragonspeaker), during your turn (Gideon Blackblade), or while
  it has loyalty counters (Kaito, Bane of Nightmares, Grand Master of Flowers). Not one that becomes
  a copy of a creature you already have (Oko, the Trickster).
- A noncreature card that TRANSFORMS into a creature is no body (2026-12-17): its creature face is
  the card itself, and the counts already take it as a creature, since they read every face of the
  type line, while a noncreature permanent that animates itself counts as one only here.
  Skin Invasion's Aura, the Sagas that turn into a creature (Kumano Faces Kakkazan), the Invasion
  battles. The bodies such a card makes on its way still count (Fable of the Mirror-Breaker).
- The size may come after the word creature or as an X: Mimic and Dire Mimic's base power and
  toughness, Ebony Fly's "become an X/X Insect artifact creature" (Chimeric Staff, Chimeric Coils,
  Riddleform, Testament of Faith; 2026-11-05), Crawling Barrens's "become an X/X Elemental creature"
  after its counters (2026-11-24). Lands that ARE or become X/X creatures (Jolrael, Voice of
  Zhalfir, Sage of the Maze; 2026-10-15).
- A basic land TYPE is lands all the same: "Forests you control are 1/1 green Elf creatures"
  (Ambush Commander), "All Forests are 1/1 creatures" (Living Lands), a Genju's enchanted Forest;
  and so are the lands of a TARGET PLAYER, who may be you (Jolrael, Empress of Beasts; 2026-12-20).
- A permanent ANOTHER card animates is a body as well (2026-12-08): a target artifact (Majestic
  Metamorphosis, Katsumasa, Tezzeret, Betrayer of Flesh, Depthshaker Titan, Mightstone's Animation,
  Zoetic Glyph, Relic's Roar), a "target nontoken artifact" (The Blackstaff of Waterdeep), and every
  enchantment or artifact made a creature at once (Opalescence, Titania's Song, March of the
  Machines, Starfield of Nyx).
- A NONCREATURE permanent turned into a 0/0 creature and sized with counters (2026-11-05): Case of
  the Filched Falcon's four +1/+1 counters on a noncreature artifact, Animating Faerie's Bring to
  Life, Tawnos's Tinkering's "If it isn't a creature, it becomes a 0/0 creature" (Donatello, Mutant
  Mechanic, Pizza Face, Gastromancer, Does Machines).
- Any TOKEN of yours made a creature, a Treasure or a Clue being an artifact by another name
  (Halsin, Emerald Archdruid's 4/4 Bear, Voldaren Bloodcaster's Bloodbat face; 2026-10-27). A
  creature token made something else is a body already and stays out, and so does a token made a
  copy (Kaya, Spirits' Justice; Niko, Light of Hope's Shards; 2026-10-27).
- Out: an artifact that becomes a COPY of something (True Polymorph; 2026-10-15). A VEHICLE needs
  crew and is no body (2026-10-27): a Vehicle card, a Vehicle token (Pia Nalaar, Chief Mechanic,
  Chandra, Spark Hunter, Lita, Mechanical Engineer) and a Vehicle made a creature by its own
  counters (Weatherlight Compleated, War Balloon; 2026-10-24). 17 of 108 reviewed Vehicles carry the
  tag, and the rules read another body on 13 of them (2026-10-15).

## Copies

- A token COPY counts when what it copies is a CREATURE, asked of the line that makes the copy,
  because the type word sits in the trigger beside the verb (2026-09-19). A copy of a noncreature is
  out: Esoteric Duplicator's artifact, Firion's Equipment, Adagia, Windswept Bastion, Terra, Magical
  Adept, and the Aura or Equipment copied onto a creature (Arna Kennerüd, Skycaptain, Three Dog,
  Galaxy News DJ; 2026-10-15).
- A copy of a PERMANENT on the battlefield is a body, since it may copy a creature (Doppelgang,
  Extravagant Replication, Moonlit Meditation); a copy of a nonland permanent CARD out of a
  graveyard asks for no creature and is not (Tamiyo, Compleated Sage), while a "creature or
  Equipment card" does (Nahiri, the Unforgiving) (2026-10-24).
- In "a copy of a card exiled with this artifact" the type is the card's own, not that of what is
  copied, and the copy is a body (Mimic Vat; 2026-12-27).
- A copy of a CREATURE SPELL becomes a token and counts, never saying "create" (Case of the Shifting
  Visage, Jackal, Genius Geneticist; 2026-09-28): "you may copy it" (Donal, Herald of Wings;
  2026-11-10), a storm creature whose copies become tokens (Stormscale Scion; 2026-10-15). A copied
  ARTIFACT or PERMANENT spell asks for no creature, as Tamiyo's card does, and is no body (Iron Man,
  Bleeding Edge, untagged; Myojin of Cryptic Dreams's "copy target permanent spell you control three
  times", Redirect alone by hand; 2026-12-13). Demonstrate's reminder is left out (Silverquill
  Lecturer; 2026-11-10). Copying any other spell of yours is Redirect (2026-09-28).
- A creature spell OR another kind still asks for a creature, as Nahiri's card does: The
  Everforger's "artifact creature or Equipment spell" (2026-12-20).
- POPULATE copies a creature token and counts, beside a fog too (Druid's Deliverance; 2026-12-20).
- A copy of a TRIBE's spell is no body the card makes by itself (Thurid, Mare of Destiny, Archmage
  of Echoes, Double Down's outlaw spell, Tawnos, the Toymaker; 2026-11-10); a creature spell that
  "doesn't share a creature type" is no tribe (Volo, Guide to Monsters; 2026-11-24).
- A copy of a PLANESWALKER is no creature body (Jace, Mirror Mage's "token that's a copy of Jace";
  2026-11-24).

## Creatures: three or a repeat

- A CREATURE card is this tag only when it makes THREE OR MORE bodies at once or the effect REPEATS
  (2026-09-24). The cube files a spell that makes bodies among the creatures, and a creature already
  is one, so one Ally on the way in adds nothing it was not already counted for.
- The count is read per ability and WITH the reminder text, where offspring, afterlife, fabricate,
  mobilize, myriad, squad and encore keep their bodies; a keyword is counted outside its reminder,
  which names it again (Dai Li Agents earthbends twice, not three times). X, "that many" and "for
  each" can always reach three, and so does a LIST ("a 2/2 Wolf, a 3/3 Beast and a 4/4 Beast")
  (2026-09-24), and "of those tokens" doubling a count (Adipose Offspring; 2026-10-15).
- Runs ONCE: a delayed trigger, "at the beginning of the next end step" (Rukh Egg), and an ability
  paid with the card itself (Leering Onlooker exiles itself from the graveyard) (2026-09-24); an
  Incubator on death (Furnace Gremlin; 2026-09-29); one amass as the creature enters (2026-10-13);
  one decayed Zombie (Falcon Abomination, Hobbling Zombie), while a decayed maker on a repeating
  trigger keeps the tag (Poppet Stitcher, Jadar; 2026-11-05); an artifact or a land animated once
  on entry, a basic land type too (Unctus's Retrofitter, Awakener Druid's Forest; 2026-12-20).
- REPEATS: dash makes an enters trigger repeat (Riders of Rohan; 2026-10-13); a die's table rows
  ("1—14 | Create …") belong to the roll above them, so a body made on an attack trigger is made on
  every attack (Delina, Wild Mage, Swarming Goblins; 2026-11-12), and so is the attacking copy of a
  creature card exiled from your graveyard, gone at the end of the combat (Gyrus, Waker of Corpses,
  as Sauron, the Necromancer; 2026-12-25); encore GRANTED to every card of a
  kind in your graveyard (Graywater's Fixer, Wire Surgeons, Sliver Gravemother; 2026-11-10).
- The bodies of ONE LIFE are counted together (2026-12-06): as the creature enters and as it dies
  (Specimen Collector's Squirrel and Crab, then a token copied as it dies: three), and one trigger
  on "enters or dies" makes them twice (Goblin Marshal's two Goblins each time are four; Mogg War
  Marshal's "create a" is two and stays out). Encore and unearth bring the creature back and every
  entry adds up (Broodmate Tyrant; Royal Warden's two Necrons are four; 2026-10-27). The cube is
  played 2vs2, so encore makes a copy for each of two opponents, and the card enters and dies three
  times (Exquisite Huntmaster's Elf on death is one and two; 2026-10-27). A card's own encore makes
  two copies, under three alone (2026-11-10); warp casts it once more, and Knight Luminary's one
  Soldier twice stays out (2026-10-27).
- The FRONT face is asked, so a Saga or Sidequest that transforms into a creature is still a
  noncreature card (2026-09-24). The spell face of an Adventure or an Omen and a card's instant or
  sorcery face are cast on their own and count as a sorcery's (Animating Faerie, Ratcatcher Trainee,
  Riling Dawnbreaker, Hildibrand Manderville, Imodane's Recruiter, Devouring Sugarmaw; Extus, Oriq
  Overlord's Awaken the Blood Avatar; 2026-11-10).

## Whose bodies

- Bodies made for every player include yours: "each player creates" (The War Games; 2026-10-15),
  "you and that player each create" (Master of Ceremonies, Benevolent Offering, Sylvan Offering;
  2026-10-24), a MASS destroy or exile that hands every controller a body (Rampage of the Clans, The
  Phasing of Zhalfir's chapter III, March of Souls; 2026-11-28), and a trigger on EVERY player's
  upkeep or spell that hands its bodies to "that player" or "they" (Infernal Genesis, Nantuko
  Shrine, Pure Reflection, Dovescape, Rite of the Raging Storm; 2026-12-12).
- The controller of ANY creature is every player again: "Whenever a nontoken creature enters, its
  controller creates a token that's a copy" (Dual Nature), "For each creature token on the
  battlefield, its controller creates" (Parallel Evolution); so is the controller of the creature
  an Aura enchants, put on your own (Druid's Call's Squirrels) (2026-12-20).
- The victim's body is not yours: "its controller creates" after a TARGETED destroy or exile, with
  one target or several (Afterlife, Rowan, Scholar of Sparks's −7, Soul of Emancipation, The Curse
  of Fenric, Terastodon, Hour of Need, Descent of the Dragons, Curse of the Swine; 2026-11-28);
  "that player" after a target, the board of one target player (Relic Robber, Mogg Infestation;
  2026-12-12); a body the exiled creature's controller gets (Amphin Mutineer; 2026-10-27).
- A creature its controller SACRIFICES for a better body is one of yours, and the body is yours too:
  "Target creature's controller sacrifices it, then that player creates a 5/5 red Dragon" (Sarkhan
  the Mad), "then creates X 1/1" (Mercy Killing) (2026-12-25).
- Somebody else creating is blanked sentence by sentence rather than vetoing the card (Oath of the
  Grey Host, Eiganjo Uprising, Blink; 2026-10-24).

## Tribes

- A body made on a TRIBE's trigger counts only when the card sets the trigger off by itself
  (2026-10-27). Out: a trigger on ANOTHER or a NONTOKEN member, and the cast of a tribe's SPELL,
  since the tokens are no spells (Siege Veteran, Baboon Spirit, Bishop of Wings, Deeproot
  Pilgrimage, Knightfisher, Miirym, Rin and Seri, Rohgahh, Urtet). In: a card of the tribe that says
  "a" or "one or more" (General Kreat, Zeriam, Crimson Cowl), of either tribe when the trigger names
  two (Boss Uramon, a Rogue, on "one or more Ninjas and/or Rogues"; 2026-12-23), and one that makes
  the tribe's tokens itself (Origin of the Hidden Ones, Elvish Warmaster). A land type is no tribe
  (Hazezon's Deserts, Titania's Forests).
- A cost that sacrifices ANOTHER member of a tribe is the trigger on another in a cost's clothes
  (Cleaver Skaab's "Sacrifice another Zombie: Create two tokens that are copies"); "Sacrifice a
  Goblin" can be paid with the card itself and stays (Pashalik Mons) (2026-11-12).

## Other borders

- A LIEUTENANT ability never counts, for any tag, and neither does an X that counts your commanders:
  a cube has no commander (Siege-Gang Lieutenant, Ironwill Forger, Cactus Preserve; 2026-11-10).
- A pump only tokens get makes no body and is no Buff either (Sandstorm Salvager's counter on each
  creature token; 2026-10-27).
- Random Encounter, whose milled creature cards attack for a turn, is Burn and CardAdvantage, not
  this tag (2026-10-27).

## Measured and rejected

Recorded so that they are not measured again.

- Counting no temporary body: 75 of the 86 reviewed cards tagged with one make no other body and
  would have lost the tag (a regex count over the store, 2026-11-10).
- The broad "this permanent becomes a … creature" for the enchantments that animate themselves: it
  adds Flywheel Racer, a Vehicle, and Triton Wavebreaker, a bestow creature, both reviewed untagged
  (2026-12-06).

## Open

- Captive Audience enters under an opponent's control and makes its five Zombies for "each opponent"
  of that player, which is you and your partner. It is Tokens, Discard and Burn by hand, read from
  the side that receives it; no rule reads it, being one card, and it stays a known disagreement
  (2026-11-28).
