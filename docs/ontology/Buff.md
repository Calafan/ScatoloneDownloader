# Buff

The rulings for `CardEffect.Buff` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

ANOTHER creature of yours, or the team, gets bigger — power and toughness, +1/+1 counters, double
strike, a Role, a new base — when making it bigger is what the card is FOR: the pump stays (an
anthem, an Aura, an Equipment), it repeats, it lands over an area or on several creatures, it is big
(more than +1/+1), or it is the whole card (2026-11-13). Glorious Anthem, Bonesplitter and Giant
Growth are the card. Out: the card itself; an opponent's creatures; a tribe or tokens alone; a
keyword other than double strike; a bite (Removal); a small one-shot beside anything else the card
does; a small pump said beside a shield (Protection); a team base, which sets rather than adds.

## What a pump is

- POWER and/or TOUGHNESS raised is the whole test (2026-09-18). A pump sized by X or by a count is a
  pump (Soulshriek's +X/+0, Hurska Sweet-Tooth's +X/+X for the life gained; 2026-09-25). A
  toughness-only bonus is Buff alone, not Protection, flash or not (Paladin's Shield, Great
  Defender; 2026-11-05).
- A +1/+1 COUNTER is the same effect in the other vocabulary, and so are support, distribute,
  bolster and mentor (Blitzball Stadium, Cloudspire Skycycle, Ordruun Mentor; 2026-10-14). What one
  counter is worth is under Size and purpose.
- MOVING a +1/+1 counter off an artifact or enchantment onto a creature (Explorer's Cache, Agent's
  Toolkit, Costume Closet, Afiya Grove; 2026-10-14), and counters COPIED from this card onto the
  creature that enters (Denry Klin, Editor in Chief; 2026-10-30).
- A creature that REFILLS its own +1/+1 counters again and again and moves them onto other creatures
  hands out counters every turn (Forgotten Ancient's counter at every spell, Tester of the
  Tangential's increment). A fixed stock moved away is no engine (Steel Dromedary, Scrounging
  Bandar) (2026-12-20).
- A ROLE is a pump with no numbers (Become Brutes, Ellivere of the Wild Court, Spellbook Vendor).
  The Cursed Role sets a 1/1 and is Pacify's, and a printed Role token card carries no tags, like
  ante (2026-10-14).
- DOUBLE STRIKE is the one keyword that counts, doubling the damage being doubling the power by
  another name (2026-09-18): handed to the creature the sentence before named (Kayla's Command), as
  a mode of the equipped creature's attack (The Spear of Leonidas), in the team's list of keywords
  (Bleeding Effect; 2026-10-16), to the team or to several creatures (Terror of Mount Velus's
  "creatures you control gain double strike", Sigarda's Vanguard, Resolute Blademaster, War Machine,
  Avenging Arsenal; 2026-11-24), in an EMBLEM for the team (Domri Rade's -7; 2026-12-27), beside a
  quoted token pump (Blacksmith's Talent; 2026-09-25). It keeps the tag whatever the size of the
  pumps around it (Origin of Spider-Man's chapter III; 2026-09-25). DOUBLING the team's power is a
  pump too (Double Trouble's "each creature you control"; 2026-11-05).
- Every other KEYWORD is out, however good: flying, deathtouch, lifelink, first strike and
  indestructible change what a creature does, not its numbers, and the reviewed cards granting one
  were 49 untagged to 5 tagged when it was ruled (Flickering Ward, The Wind Crystal; 2026-10-16). So
  are the keywords whose reminder says "gets +N/+N", which are read without their reminder: prowess
  (Narset, Enlightened Exile; 2026-10-14), exalted and rampage (Emissary of Soulfire, Merchant of
  Truth, Rapid Fire; 2026-10-16), melee (Vivien's Stampede, Skyhunter Strike Force, Drogskol
  Reinforcements; 2026-11-05).
- KEYWORD COUNTERS: a one-shot +1/+1 counter a creature hands out beside keyword counters is the
  keyword handed out (Sagu Pummeler, Kheru Goldkeeper, Champion of Dusan, 0 of 3 reviewed tagged;
  Scavenged Brawler's list written without "and"). Repeated it is an engine (Guide of Souls), and a
  SPELL that is only such counters keeps the tag (Gift of the Viper, Unexpected Fangs) (2026-10-27).
- A +N/-M is Buff only where it lands on your creatures: on creatures you control (Ashnod's Battle
  Gear's "target creature you control gets +2/-2", Tourach's Gate's attackers; 2026-10-16) and from
  an EQUIPMENT, which goes only on yours (Barbed Batterfist, Barbed Battlegear; Skullclamp beside
  its CardAdvantage, though its -1 is how it kills your X/1 for the cards; 2026-11-13). An Aura's
  +N/-M alone stays out, because it can kill an X/1 of theirs (Grave Servitude, Removal;
  2026-11-13). An Aura whose controller picks +1/-1 or -1/+1 each time is Buff beside its shrink
  (Pemmin's Aura; 2026-12-12).

## Whose creature

- ANOTHER creature: one that pumps only itself has a stat line, not an effect ("{2}{R}: This
  creature gets +3/+0", Uril's "+2/+2 for each Aura attached to it"; 2026-09-18). The card is itself
  when the clause in front of "it gets" is about the card (Slimy Piper's "as long as this creature
  is equipped, it gets"), when it goes by its name or a legendary's first name ("Rashka gets"), when
  counters are doubled on it (Mossborn Hydra) (2026-09-25), behind an ability word (Nesting Bot's
  "Max speed — This creature gets"; 2026-10-16), and when its condition says "another" (Hungry
  Ridgewolf's "As long as you control another Wolf or Werewolf, this creature gets +1/+0";
  2026-11-05). An activation that chooses the direction pumps itself too (Endling's "+1/-1 or
  -1/+1"; 2026-12-12). "Otherwise" is not "other" (Lily Bowen; 2026-10-16).
- The creatures that share the card's NAME are its own copies (Gruff Triplets, Charmed Stray;
  2026-09-29).
- OPPONENTS' creatures stay out: counters aimed at them (2026-09-15), on the creature the DEFENDING
  PLAYER chooses (Erithizon; 2026-12-12), on the one the card has just handed to an opponent (Jon
  Irenicus, Shattered One; 2026-10-16). A creature that changes hands at every upkeep pumps for
  whoever holds it that turn (Karona, False God's +3/+3, Steal alone; 2026-12-20).
- A pump in quotes HANDED to the equipped or enchanted creature or to the team is the card's own,
  one step removed (Idolized, Well Rested, Conformer Shuriken, Astrologian's Planisphere, Red Mage's
  Rapier, Tale of Katara and Toph; 2026-10-14), with a keyword in front of the quote too, "has
  lifelink and" (Eternal Thirst, Power Fist; 2026-12-23). So is the target pump handed to an
  enchanted LAND, which pumps every turn like the Aura (Mystic Might, Forbidden Lore; 2026-10-16), a
  BACKGROUND's static "Commander creatures you own have "This creature gets +X/+0"" (Criminal Past,
  beside Hardy Outlander and Master Chef) and an EMBLEM that pumps "creatures you control" (Ellywick
  Tumblestrum's -7; Ajani Resolute, Elspeth, Sun's Champion, Garruk, Cursed Huntsman, Gideon, Ally
  of Zendikar, Oko, Lorwyn Liege, Sorin, Lord of Innistrad, Vivien Reid) (2026-11-05). A token's
  quoted pump stays the token's.
- The EQUIPPED creature given a +1/+1 counter again and again is Buff whatever sets it off,
  anybody's death included (Tarrian's Soulcleaver, Blade of the Bloodchief, Ghost Lantern, Ring of
  Thune and the other upkeep Rings), after the Equipment's own trigger (Greatsword of Tyr) or in a
  mode (Lost Jitte) (2026-10-27).
- The creature a sentence points at: the one a trigger names (Sphere Grid, Experimental Lab) or the
  sentence before targeted (The Aetherspark) (2026-10-16), either of the pair a trigger names (Love
  on the Battlefield's two attackers; 2026-12-20); the one CHOSEN the sentence before
  (Colossal Badger's Dig Deep, Elspeth Resplendent's +1) and any attacking creature the card pays
  for (Anointer of Valor) (2026-10-27); "it" after an activation that named its target (Tyrite
  Sanctum; 2026-11-12); "those creatures" the card TARGETED rather than made (Biogenic Upgrade,
  Smile at Death; 2026-09-25); the creature just CAST entering with counters (Communal Brewing), not
  the one a reanimation spell brings back, whose counters are the reanimation's (Necromantic
  Summons; 2026-09-25).

## Size and purpose

- A pump is Buff when it stays, repeats, lands over an area or on several creatures, or is bigger
  than +1/+1 (2026-09-25). SMALL is +1/+1, +1/+0 or one counter, and the rules below ask what a
  small pump is FOR. A small static pump stays (Fae Flight's +1/+0 Aura).
- A small ONE-SHOT is Buff only on a SPELL that is only the pump, at either speed (Honor's sorcery
  counter, Gift of the Viper, Guided Strike; 2026-09-25). Anywhere else it is a rider: on a creature
  entering, which is most of them, beside a shield (Magic Damper and Lightfoot Technique are
  Protection), beside anything else the card does. "Only the pump" means no other effect tag: Filter
  is none (Storm Strike's scry 1), nor is a cantrip's "Draw a card" (Honor) (2026-09-25), while a
  draw that comes back to the hand is CardAdvantage and makes the pump its rider (Killian's
  Confidence; 2026-12-13).
- On a CREATURE, a small REPEATED pump that wears off at end of turn is an extra of a body judged as
  a whole. A creature that hands ANOTHER creature a +1/+1 counter or a Role every turn is Buff
  (Galadriel, Gift-Giver, Gylwain, Casting Director, Haliya, Haazda Vigilante, Expanding Ooze,
  Sample Collector, Prowler, Scurry of Squirrels, Shelinda, Yevon Acolyte, Spider-Man Noir), and
  mentor is that counter (Iroh, Ordruun Mentor, Danny Pink, Tributary Instructor) (2026-10-14).
- On a NONCREATURE the small repeated pump is the card and stays (Firebreathing, Innkeeper's Talent,
  Collector's Cage; 2026-09-25), unless it lasts the turn, can only be made at sorcery speed and the
  card does something else: Starnheim Memento is Ramp. A counter does not last the turn only
  (Perilous Snare keeps Buff) (2026-09-25).
- A creature's ENTRY pump on another creature meets the bar of two, counters and a pump for the turn
  alike: Apothecary Stomper's and Caldaia Strongarm's two counters, bolster 2 (Sandsteppe Scavenger,
  Elite Scaleguard), Roalesk, Apex Hybrid, Dimension X Pizzasaur, Toucan-Puffin's +2/+0 (10 of 10
  reviewed tagged; 2026-11-13). A "for each" on entry is judged by the number it prints
  (Eastfarthing Farmer's +1/+1 per Food; 2026-10-14). Counters from the graveyard meet the same bar
  (Agent of Kotis's renew, two counters; 2026-09-25).
- UNEARTH, ENCORE and WARP sum a creature's entries for the counters its enters trigger puts: one
  entry more for unearth, two for encore (the cube is played 2vs2 and encore makes a copy for each
  opponent), one for warp. Simian Simulacrum's two counters are four, Kinsbaile Courier's one is
  three, Drix Fatemaker's and Rayblade Trooper's one is two (2026-11-05; warp 2026-11-13). Counters
  only; one counter on each of two targets needs no second entry (Weftblade Enhancer).
- A creature PREPARED again on every trigger casts its spell face each time, so a counter there is
  the repeated one above (Abigale, Poet Laureate's "Whenever you cast a creature spell, Abigale
  becomes prepared" with Heroic Stanza's counter). Prepared once as it enters, the same counter is a
  creature's small rider (Adventurous Eater, Emergency Phytomedic, Vigorbloom Vanguard; 3 of 3
  untagged) (2026-11-29).
- How often: a mode the card lets you pick again counts at least twice (Season of Gathering's "{P} —
  put a +1/+1 counter", bought up to five times), a modal bullet that carries its own trigger is
  timed by it (Hollowmurk Siege's "Abzan — Whenever you attack"), a cost that exiles the card from
  its graveyard runs once (Wither and Bloom), and scavenge granted to a graveyard pumps again and
  again (Young Deathclaws) (2026-09-25).

## Bases

- A new BASE power and toughness for ONE creature, yours or anybody's, is Buff when the base power
  is three or more and the base is the whole card, a cantrip or cycling being no other effect
  (2026-11-05): Scale Up's 6/4 Wurm, Serpentine Ambush, Suit Up, Startling Development,
  Mordenkainen's Polymorph. The creature may HAVE the base rather than become it (Square Up's
  "Target creature has base power and toughness 4/4 until end of turn", Dreadful as the Storm,
  Zhalfirin Shapecraft, Genemorph Imago, Gnottvold Hermit; 2026-11-12), and a counter may give it
  (Sauron, Dino Devotee's saurian counter, "base power and toughness 5/5 for as long as it has a
  saurian counter on it"; 2026-12-12). A FUSED card is two cards, so the whole-card question is
  asked of its half (Double Jump, Buff beside Flying Kick's bite; 2026-12-12).
- A big base in one MODE needs no whole card: it is a big pump, Buff beside the other modes' tags
  (Quandrix Charm's 5/5 beside its counter and its Disenchant, Perfected Theory's 4/5 beside its
  1/1, Pacify), except on a card that is Protection (2026-12-20).
- Out: a base power under three, the creature taken down (Metamorphic Blast's 0/1, Eccentric
  Apprentice's 1/1 Bird; 2026-11-05), on an Aura too (Reduce in Stature's 0/2, Pacify; 2026-12-25);
  a base that is one mode of a Protection spell (Secret Identity; 2026-10-27); a base with defender
  or the loss of every ability, which is Pacify (Stasis Field; 2026-10-14); a base on the creature
  the card steals, the theft's contour (Coerced to Kill; 2026-09-25); a base a CREATURE hands
  another every turn until end of turn, an extra of the body like its small repeated pump
  (Omnibian's "{T}: Target creature becomes a Frog with base power and toughness 3/3 until end of
  turn"; 2026-12-13).
- A TEAM base, "creatures you control have base power and toughness X/X", stays out because it sets
  rather than adds: it raises the small and lowers the big (0 of 9 reviewed tagged: Candlekeep
  Inspiration, The Meep, Sephiroth, Fallen Hero, Katara, Water Tribe's Hope, Graaz, The Capitoline
  Triad...; 2026-11-13).

## Tribes and tokens

- A pump restricted to one creature TYPE is out: "Minotaur creatures get +1/+0" promises a payoff
  that a cube with no Minotaur deck cannot collect (2026-09-15). The tribe is out in every
  vocabulary (2026-09-25): a lord, counters on each of a tribe (Camellia, the Seedmiser's Squirrels,
  Kastral's Birds), the counter the tribe enters with (Slinza's Beasts) or a tribe's spell enters
  with (Torgal's Humans, Jade Orb of Dragonkind's Dragons), a target that must belong to it (Inside
  Source's "target Detective", Rockface Village's four types, Manifold Mouse).
- TOKENS are a tribe by another name: a pump only tokens get is a Tokens payoff (Hildibrand
  Manderville's "creature tokens you control get +1/+1", Sandstorm Salvager's counter on each
  creature token, Caretaker's Talent, Crescent Island Temple, Unfortunate Accident, We Ride at Dawn;
  2026-09-25). The type of the tokens the card makes itself is a tribe too (Gisa, Arahbo, Krenko,
  Baron of Tin Street, Corpses of the Lost, Baru, Vault 12: The Necropolis; 2026-10-27).
- The pump of a KICKER on the one token the spell makes is a larger token, Tokens alone of the two
  (Elemental Appeal; 2026-12-25).
- The tribe in other words: a STATE in front of it (Gornog's "Attacking Warriors you control";
  2026-09-25); a list ("Ninja and Rogue creatures"), "each Rat you control gets", "target Halfling
  or Treefolk", "each Warrior creature", "if it's a Spider, put" (Silver-Fur Master, Ogre
  Chitterlord, Treebeard, The War Games, Aunt May; 2026-10-14); a clause, "that's a Skeleton or
  Pirate" (Skeleton Crew; 2026-10-16); a hyphen in the type (Autonomous Assembler's
  Assembly-Worker), a condition ("if that creature is a Goat, it also gets", Goatnap), a clause
  after "each creature you control" (Kibo, Uktabi Prince's Apes and Monkeys), the plural target of
  distributed counters (Numa, Joraga Chieftain's Elves) (2026-10-27); the counter on "target Shrine
  for each Shrine you control" (Go-Shintai of Boundless Vigor; 2026-10-30); a tribe's emblem
  (Kaito's Ninjas, Saheeli; Baldur's Gate Wilderness's is a Dungeon's) and the power DOUBLED for a
  tribe (Thrakkus the Butcher's Dragons) (2026-11-05); an anthem behind an ability word's or a
  chapter's dash (Scuttletide's "Delirium — Crabs you control get +1/+1", History of Benalia's
  Knights, Nut Collector's Squirrels; 2026-11-12).
- Out too: two lords in one sentence (Death Baron, Verdeloth), the member that sets the trigger off
  ("Whenever a Beast becomes blocked, it gets", Berserk Murlodont, Asari Captain), the pump
  conditional on the enchanted creature's type (Clutch of Undeath). Still Buff: the card pumping
  itself beside the tribe (Alandra), a type the card becomes (Mishra's Factory) (2026-12-26).
- The bigger count only the tribe gets INSTEAD is the tribe's, and the one counter for everybody is
  what is judged (Wakandan Royal Guard's "If that creature is another Hero, put two +1/+1 counters
  on it instead", Elder Cathar; 2026-11-13). A card that pumps the team and then a tribe a little
  more is Buff for the team (Take to the Streets).
- Not a tribe: a COLOUR (Crusade, Bad Moon), a STATE alone (Castle's "untapped creatures you
  control"), and a lord that also pumps something unrestricted keeps the tag (2026-09-15). COLORLESS
  is a tribe, a payoff only a colorless deck collects (Kozilek, the Broken Reality, It That Heralds
  the End, Titans' Vanguard, Vannifar, Evolved Enigma; 2026-09-25).
- A CARD TYPE is no tribe either: an anthem for artifact, enchantment or land creatures is Buff like
  the team's, however it is written ("Other artifact creatures you control get +1/+1", Chrome Dome,
  Salvation Engine, Iron Man, Modern Marvel; "Artifact creatures you control get +2/+2", Urza,
  Prince of Kroog, Tempered Steel; Weaver of Harmony; Jyoti, Moag Ancient, Blossoming Tortoise, and
  Toph, Greatest Earthbender's double strike) (2026-12-13).
- A type CHOSEN as the card enters or is cast is no tribe, for every tag: its anthem is Buff like
  any other (Patchwork Banner, Banner of Kinship, Etchings of the Chosen, Icon of Ancestry,
  Morophon, the Boundless, Renewed Solidarity, Lifecraft Engine; 2026-10-30), nor one "of your
  choice" as a morph is turned face up (Tribal Forcemage; 2026-12-20). Nor is a type the card
  itself hands to any creature again and again, by a trigger or an activation, without needing the
  tribe first (Beorn the Fierce's "Other Bears you control get +2/+2" beside the combat trigger that
  makes a creature "a Bear in addition to its other types"; Chainer, Dementia Master's reanimated
  Nightmares; 2026-11-29). Still a tribe: a type PRINTED on the card (Karumonix's Rats) or SHARED
  with another creature (2026-10-30), and one the card hands out only after tapping the tribe
  (Captivating Vampire's five Vampires; 2026-11-29).

## Beside a shield

- A ONE-SHOT pump said in the same breath as a shield — indestructible, hexproof, shroud,
  protection, "When this creature dies, return it" — is the shield's rider on a card that is
  Protection (Presumed Dead, Dark Endurance's +2/+0, Fake Your Own Death, Hajar, Loyal Bodyguard's
  "Sacrifice Hajar"; 2026-10-16), and so is a pump beside a return from death or exile (Ashnod's
  Intervention; 2026-10-27) and a +1/+1 counter beside a phasing (Slip Out the Back; 2026-11-05).
- It keeps Buff: a +5/+5 (Stonewood Invocation, Buff and Protection), a repeated pump (Endurance
  Bobblehead), a pump alone on its line beside a shield only a Human gets (Flare of Faith), a
  creature's entry trigger that is not Protection (Rampaging Spiketail, Perigee Beckoner), a
  permanent pump beside a damage shield (Caduceus, Staff of Hermes) (2026-10-16), and a pump given
  WITH LIFELINK beside the shield (Return to Action, Scales of Shale; 2026-10-30).

## Beside other tags

- PACIFY: an Aura's pump said together with "can't attack" is how it pacifies, Pacify alone
  (Cagemail's "+2/+2 and can't attack"), as a base with defender is (Stasis Field). "Can't attack
  you", "can't attack alone" and "can't block" leave the creature attacking and keep Buff (Vow of
  Lightning, Sightless Brawler, Maniacal Rage) (2026-12-20).
- REMOVAL: a BITE is Removal alone at any size, the pump being how the removal is aimed (Felling
  Blow, Bite Down on Crime; 2026-09-25). The name of a mode is no fight: You're Ambushed on the
  Road's "Stand and Fight" is a +1/+3 pump (Buff and Protection), Summon: Magus Sisters keeps its
  Buff (2026-11-05). Reinforce is a pump (Fowl Strike, Removal and Buff; 2026-10-16).
- TOKENS: counters that ARE a body, on the creatures the sentence just made (Valgavoth's Onslaught)
  or on a noncreature that becomes a 0/0 (Case of the Filched Falcon) (2026-09-25), and on what the
  card animated (Rise and Shine's 0/0 artifacts with four counters; Animating Faerie, Emergent
  Sequence, Workshop Elders; 0 of 4 reviewed tagged; 2026-11-12). A token made bigger is Tokens
  (Halsin, Emerald Archdruid's 4/4 Bear; 2026-10-27).

## Other borders

- A counter a TRIGGER waits for is its condition, not a pump: "whenever you put one or more +1/+1
  counters on another colorless creature" (Omarthis, Ghostfire Initiate; 0 of 4 reviewed tagged;
  2026-10-30), and so is a counter with which a creature is named (Duskshell Crawler's "Each
  creature you control with a +1/+1 counter on it has trample", Pridemalkin, Vigorbloom Vanguard;
  2026-11-13).

## Measured and rejected

Recorded so that they are not measured again.

- Dropping the rule for a creature's small repeated pump: it moved 45 more reviewed cards, every one
  against the hand tag (2026-10-14).
- Summing the entries for EVERY pump an enters trigger makes, the temporary ones too, and not only
  for counters: it moved no card (2026-11-05).
- The Background reading widened to ANY quoted counter or pump: four reviewed cards became Buff
  against the hand (Agent of the Shadow Thieves and Clan Crafter put a counter on themselves,
  Haunted One and Tavern Brawler pump for a turn behind a trigger), so only the static pump is read
  (2026-11-05).
- A broad rule on "base power and toughness 5/5": 4 tagged and 5 untagged among the reviewed cards,
  so the five stay as they are (Allosaurus Shepherd, Brokers Initiate, Risen Riptide, Timber
  Paladin, Tenth District Hero: self-animations, the Elves, a tiered state; 2026-12-12).
