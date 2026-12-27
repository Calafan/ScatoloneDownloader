# CardAdvantage

The rulings for `CardEffect.CardAdvantage` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

The card's NET COUNT of cards is more than zero (2026-11-07). The card itself costs one, every card
it charges from the hand costs one more, and every card it gains is one back: drawn, put into your
hand, or played from the top of a library, from exile or from a graveyard. Ancestral Recall is the
card: minus one, plus three. A net of zero is parity: Filter when the card chooses, nothing when it
does not. A loot, one drawn and one discarded, is the plainest parity.

## The count

- A ONE-SHOT has to draw two more than it pays before it has gained anything; an ability you can go
  back to pays its price once and gains on every use, so one card a use is enough. Emmessi Tome and
  Racers' Scoreboard print the same words on an activated ability and on an enters trigger, and only
  the Tome is this tag (2026-09-19). Niambi, Esteemed Speaker discards one and draws two on every
  activation and nets one each time (2026-11-03).
- STEALING A PLAYER'S DRAWS for the turn is an exception to the one-shot count (2026-12-13):
  Plagiarize, "Until end of turn, if target player would draw a card, instead that player skips that
  draw and you draw a card", is this tag, because the card it takes is the target's, not one of your
  own. It is not the replacement that adds nothing (Aladdin's Lamp, in "Other borders"). The same
  words as a standing permission that waits on the opponents' extra draws are not read (Notion
  Thief).
- A PERMANENT PAID is no card of the hand: Soldevi Sage nets one, Falkenrath Pit Fighter discards
  one for two (2026-11-07).
- Cards paid out of the GRAVEYARD cost nothing: forage (Osteomancer Adept), escape (The Grim
  Captain's Locker) (2026-11-07). A card that exiles itself from the graveyard to draw two nets one
  (Seasoned Cryomancer); to draw one it only comes back (Goblin Surveyor).
- A discard charged as an ADDITIONAL COST is counted like any other: Grab the Prize is minus one,
  minus one, plus two, parity, and so are Laughing Mad and Sazacap's Brew, Filter alone
  (2026-09-22).
- A card HANDED BACK is paid however it goes: put on top (Dream Cache, Brainstorm, Conch Horn), on
  the bottom after the draw (Sawtooth Loon, Amass the Components), shuffled in (Lat-Nam's Legacy),
  or the card just drawn (Jandor's Ring). Put on the bottom BEFORE the draw it is a rider of a
  removal spell and not Filter (Fire Prophecy, Volcanic Spite). Brainsurge draws four and puts back
  two and nets one (2026-10-16), and Enter the Infinite puts back one of a whole library
  (2026-12-23). A card paid that the same card brings back is not lost: Soul of Windgrace discards a
  land card to draw and returns lands (2026-10-23).
- An ADDITIONAL card is a card: Howling Mine, Sylvan Library, and Leader, Super-Genius's card drawn
  beside every connive (2026-11-29).
- CYCLING is parity (2026-09-21); a draw of the card's own beside cycling is still counted (Boon of
  the Wish-Giver, Reconnaissance Mission; 2026-11-28).
- Only YOUR PART of a draw counts, whatever the others draw beside it: The Legend of Yangchen draws
  you three and Trade Secrets up to four, both this tag; Tataru Taru draws you one and Mog trades
  one for one, neither is (2026-11-07). A card that only ever draws for somebody else gives nothing
  away (Sibilant Spirit, Harbor Guardian, Phelddagrif), but "target player" and "each player" count,
  because you point Ancestral Recall and Braingeyser at yourself (2026-09-20).
- A permanent of yours HANDED to another player is a price like any other (Discerning Financier,
  Stiltzkin, Moogle Merchant, Kain, Traitorous Dragoon; 2026-10-14), but an ability that gives away
  ITS OWN permanent runs once for you: Pumpkin Bombs discards two for three and gives itself away,
  parity; Humble Defector draws two for the card alone and nets one; Ormos, Archive Keeper keeps its
  three-for-five and nets two (2026-11-07).
- "THEN DISCARD UNLESS …" is decided by the count and never by the condition: Waterbending Lesson is
  minus one, plus three, minus one and comes out ahead even when the waterbend goes unpaid
  (2026-09-22).
- A WHEEL that draws as many as were discarded is parity, Filter: Change of Fortune, Mishra's
  Command, Laquatus's Creativity, Thought Gorger's hand turned into counters and the counters into
  cards, Balin, Loremaster's "Draw X cards, where X is the number of cards discarded this way",
  and a rummage of any number even on a trigger that comes back (Neheb, Dreadhorde Champion)
  (2026-11-29). Syphon Mind's draw for the OTHER players' discards stays, and so does Brass's
  Tunnel-Grinder's "that many plus one". EMPTYING the hand and drawing a FIXED number is not a loot,
  because the hand you pay can be empty: Case of the Crimson Pulse, Smellerbee, Rebel Fighter,
  Hoarder's Overflow, Memory Jar (2026-12-12).
- A draw FOR EACH something is several cards counted the other way round: Mob Verdict, Bladecoil
  Serpent, Vivien's Stampede's "for each player who was dealt combat damage this turn" (2026-11-05).
- A CLUE is one card for {2}, a rider once; it is this tag when the card makes them repeatedly or
  several at once: Sophia, Dogged Detective, Carnage Interpreter (8 of 8 reviewed), Deduce, Follow
  the Bodies, The Seventh Doctor. Several tokens that each draw are the same count (Niko, Nyla,
  Sicarian Infiltrator's squad copies) (2026-10-23), and so are Junk tokens that come back
  (2026-10-14). A flashback bought by sacrificing a Clue is not (The Fugitive Doctor; 2026-10-16).

## Parity and Filter

- A CERTAIN gain on the same ability is this tag ALONE: there the two tags are exclusive
  (2026-09-27). A scry in front of a self-sacrifice that draws three belongs to the draw (Cryptex;
  2026-11-07).
- A gain that depends on a CONDITION, or on which price is paid, is BOTH tags (2026-11-06): a "draw,
  then discard unless" that gains when the condition holds (Shoreline Looter, Wonderscape Sage,
  Chakra Meditation, Arm-Mounted Anchor, Tainted Indulgence, Kaito Shizuki); a selection made every
  time with the card gained only sometimes (Territory Culler, Palantír of Orthanc, Selective
  Adaptation, Enlightened Confidant's surveil that keeps the card when it fits); a loot that draws
  three "instead" under a condition (Rix Maadi Reveler, The Destined Thief); a loyalty rummage that
  draws one more when the right type is discarded, since you choose what goes (Lord Windgrace,
  Lukka, Wayward Bonder; 2026-12-25); a choice between paying a permanent or a card (Highway
  Robbery, Demand Answers, Reckless Detective, Chandra, Spark Hunter; 2026-11-07).
- A selection and a gain on SEPARATE abilities are both tags: a repeatable loot beside a draw
  (Qiqirn Merchant, Suspicious Stowaway, Conspiracy Theorist, Kianne, Dean of Substance, Plargg,
  Dean of Chaos, Alrund's scry beside its reveal). ONE ability that looks and keeps is this tag
  alone (Tapping at the Window, Expressive Iteration, Search for Blex) (2026-11-24).

## When an ability repeats

- Repetition and cost are read PER ABILITY, not per card: the price belongs to the line that draws,
  and a modal bullet belongs to the trigger that introduced it (Parapet Thrasher) (2026-09-20).
- An ability RUNS ONCE when it enters (an enters draw on a creature is a cantrip: Conciliator's
  Duelist); sacrifices or exiles its own permanent (Lantern of the Lost, Relic of Progenitus, a draw
  that exiles the card itself from your graveyard); sacrifices it optionally, "sacrifice this Aura.
  If you do, draw a card" (Curse of Silence, Dreamcatcher); transforms the permanent the moment it
  succeeds (Sidequest: Catch a Fish against Traveling Botanist, the same sentence; Ecstatic
  Awakener); says "Activate only once" (Thought Shucker); sacrifices the card by its short name
  (Stone of Erech, Vohar); or triggers on damage at least the creature's toughness, which kills it
  (Innocent Bystander; "whenever this creature is dealt damage" still repeats: Ripjaw Raptor)
  (2026-11-10).
- Not once, even so: a sacrifice for MORE THAN ONE card (Blitzball, Reverberating Summons, Infernal
  Idol, All-Fates Scroll); sacrificing ANOTHER permanent (Susur Secundi, Priest of Forgotten Gods,
  Eye of Yawgmoth: 10 of 10 reviewed); a draw printed INSIDE QUOTES and handed to a body that keeps
  it (Mnemonic Sliver, Thief's Knife, Herd Heirloom, Synapse Sliver), unless it is a loot (Ninja's
  Blades); a trigger that puts the permanent back on the table (Esoteric Duplicator) (2026-09-22).
- One trigger word covering TWO EVENTS is two cards, "enters or leaves" (Cryogen Relic), and an
  enters draw beside a self-sacrifice draw sums to two (Spare Supplies) (2026-11-28).
- A CONDITIONAL draw is decided by the repetition, never by the "if": Haliya, Guided by Light,
  Stormbeacon Blade, Aradesh, the Founder, Finneas, Ace Archer, Éowyn, Shieldmaiden, and a
  punisher whose either branch pays you, a copy of the opponent's spell or a draw (Cmdr. Troi,
  Outgoing Empath) (2026-10-27).
- A DRAW MODE under a trigger that repeats is this tag (Glissa Sunslayer, Hylda of the Icy Crown,
  Black Market Connections, Teval's Judgment's "hasn't been chosen this turn"), not when the mode is
  bought with a permanent (Gorbag of Minas Morgul) or each mode runs once a game (Zuko, Conflicted,
  Silent Hallcreeper). A sacrifice that buys TWO modes, one of them a draw, is this tag (Caesar,
  Legion's Emperor) and a choose-one is not (2026-10-16). A draw mode you may choose more than once,
  or for a target player, counts each time (Unite the Coalition; 2026-10-23).
- A SAGA chapter that names several numbers fires that many times (Rediscover the Way's "I, II —");
  its draw must be unconditional (The Tale of Tamiyo, Vault 11) (2026-09-21).
- A WINDOW opened by a one-shot draws on every event in it: "whenever X this turn, draw a card" and
  "until end of turn, whenever X, draw a card", wherever they sit on the line (Warhost's Frenzy,
  Captain Howler, Sea Scourge) (2026-11-03).
- UNEARTH and ENCORE sum the card's entries, as for Tokens and Buff: one card on entering or on its
  own sacrifice is two with unearth and three with encore, the cube being played 2vs2 (Scrapwork
  Rager, Combat Courier, First-Sphere Gargantua, Trove Tracker); not a loot (Scrapwork Mutt), not a
  draw for each (2026-11-05).
- Also repeated: CUMULATIVE UPKEEP paid in cards (Psychic Vortex; 2026-09-22) and the MONARCHY, a
  card every end step that outlives the permanent, given to any player (Coin of Fate; 2026-10-14). A
  DELAYED cantrip, "at the beginning of the next turn's upkeep", is still a cantrip (2026-09-21). An
  additional beginning phase every turn draws again (Shadow of the Second Sun; 2026-10-16).

## Difficulty and other players' choices

- The DIFFICULTY of bringing a draw about sits inside the count: Avatar Aang's firebending meets its
  own bending trigger on every attack, and Lich replaces lifegain with draws; both are this tag
  (2026-11-07). Max speed is no difficulty either.
- Out when the card cannot bring the draw about by itself (2026-11-12): it waits on CHANCE (Goblin
  Artisans' coin flip); on a SECOND CARD of yours aimed at it (Fugitive Druid and Professor Hojo,
  the target of an Aura spell or an activated ability; Nadu; Stormchaser Drake); or on the
  OPPONENTS' choice, which is a spell or ability of theirs targeting something of yours (Battle
  Mammoth, Fey Steed, Surrak, Elusive Hunter, Elrond, Master of Healing, Altanak, Cactarantula,
  Warden of the Woods) or an opponent attacking the other, which the 2vs2 cube never does
  (Karazikar). The opponents are a team.
- A GUESSED draw, unlike a coin flip, is this tag: the card is counted, the chance is not
  (2026-12-12). Scrying Glass's number and colour, Diviner's Lockbox's card name, and the guesses
  read before (Gollum, Scheming Guide, The Toymaker's Trap, The Celestial Toymaker, The Seventh
  Doctor, Liar's Pendulum's opponent guessing what is in your hand). Only those wordings: the broad
  "choose a card name" is 2 tagged to 14 untagged among the reviewed, so The Clone Saga, whose
  creature has to connect, and Demonic Consultation stay out.

## Off the library

- The TOP OF YOUR LIBRARY you may play from is a second hand, whatever you pay for the card: Fblthp,
  Glarb, the Traveling Chocobo, Madame Web, Clairvoyant, Headliner Scarlett (2026-09-22), and a
  standing permission to play a land or cast from elsewhere (Kagha, Shadow Archdruid; 2026-10-30). A
  look at the top with no leave to play it is not (Vesuvan Drifter).
- LOOK AT N AND TAKE MORE THAN ONE is a draw with selection, this tag alone: a pile (Fact or
  Fiction), "up to two" (Shadow Prophecy, The Mana Rig), any number (Search for Blex), one into the
  hand and one to play (Expressive Iteration) (2026-11-24). TAKE ONE is this tag when the ability
  repeats and Filter when it does not (Browse, Beastrider Vanguard, Darkstar Augur, Traveling
  Botanist, Bison Whistle, Phyrexian Portal; 2026-09-21).
- The IMPULSE, the top card exiled and yours to play, is one card once and a rider; it is this tag
  when it repeats (Elkin Bottle, Bruse Tarl, Cait Sith, Ark of Hunger's milled card; cast free:
  Temporal Aperture, Urza, Lord High Artificer) or takes more than one card (2026-11-03).
  Equilibrium Adept's enters trigger, Waltz of Rage and Tablet of Discovery are one card once. A
  COPY of an exiled card cast again and again is the same impulse cast free (Isochron Scepter,
  Zethi, Arcane Blademaster's attack); a spell's window of one turn is not (Surge to Victory).
- A GROWING PILE of exiled cards you may play, or that goes to your hand, is this tag: Necropotence,
  Duplicity, Knowledge Vault, Evendo Brushrazer, Urianger, Triple Triad, Draugr Necromancer, Grolnok
  (2026-11-13). So is a pile exiled once and cast free one spell an attack (Jeleva, Nephalia's
  Scourge; 2026-12-25). Not your own spells cast again from it (Kylox's Voltstrider, Regrowth).
- ONE OF THE TOP FEW each upkeep IN PLACE OF THE DRAW, the draw step being skipped, is one card a
  turn as before, better chosen: Filter alone (Taigam, Sidisi's Hand; 2026-12-25).
- EXILE SEVERAL AND PLAY ONE is Filter (Riverwheel Sweep, Heroes' Hangout, Case of the Burning
  Masks, Vault 112: Sadistic Simulation, Feral Encounter) unless it repeats, which makes it this tag
  alone (Fireglass Mentor, Florian, Voldaren Scion, Journey to the Lost City, Tectonic Giant: 3 of 3
  repeating ones tagged, 5 of 5 one-shots Filter; 2026-11-28). So is a LOOK WITH ONE CARD CAST
  FREE on an ability that repeats, a card each time (Velomachus Lorehold, Svella, Ice Shaper,
  Perception Bobblehead, Aetherworks Marvel; 2026-12-20).
- DISCOVER and CASCADE are one card once, this tag only when they come round again (2026-10-23): an
  ability that repeats (Long-Range Sensor, Monstrous Vortex, Caparocti Sunborn), cascade printed
  twice (Apex Devastator), beside a second cast (Into the Time Vortex, Bloodbraid Challenger),
  handed to your spells (Abaddon the Despoiler, Flamekin Herald, Bigger on the Inside; not by a
  Vehicle, Smoldering Stagecoach, TARDIS), or on every legendary spell (Jodah, the Unifier). Out:
  Geological Appraiser, Hidden Volcano, Forceful Denial, Bloodbraid Marauder's "as long as",
  Treasure Keeper's death trigger.
- A REVEAL UNTIL a card that comes to you at no cost, on an ability that repeats, is this tag,
  whether the card goes to the hand or is cast free (2026-12-12): Neera, Wild Mage, Nicol Bolas,
  God-Pharaoh's +2, Plargg, Dean of Chaos, Bag of Tricks, Songbirds' Blessing, Black Widow, Super
  Spy, Vivien, Nature's Avenger, Spinner of Souls, House Cartographer, Hermit Druid, Foster, Part in
  Friendship. Once it is not (Creative Technique; Old Stickfingers, whose reveal is "this spell").
- A PILE off the top cast free, yours or an opponent's, is this tag (Dance with Calamity, Plargg and
  Nassari, Wand of Wonder), cards from outside the game are not (Spawnsire of Ulamog); so is a card
  off the top SUSPENDED for you (Sibylline Soothsayer, The Parting of the Ways) (2026-11-03).
- PERMANENTS OFF THE TOP onto the battlefield (2026-12-12): more than one nonland card is this tag
  (Majestic Genesis, Over the Top, Hew the Entwood, Vorinclex, Tezzeret, Master of the Bridge's −8),
  and so is one, random or chosen, on an ability that repeats (Call of the Wild, Atla Palani, Web of
  Life and Destiny, Owlbear Cub, Armored Skyhunter, Rohirrim Chargers, Oath of Druids, Gate to the
  Aether, Deep Space 9, Jhoira, Weatherlight Corsair, Guild Feud's "you do the same"), several under
  a cap included (Ayesha Tanaka, Armorer; 2026-11-06). A creature card MILLED and put onto the
  battlefield by the card that mills, on a trigger that comes back, is the same, the opponent's
  top included (Colossal Grave-Reaver; Captain N'ghathrod, The Weaver King; 2026-12-20); taking
  what other cards milled is Reanimate (The Master, Transcendent). Not lands, which are Ramp
  (Freestrider Lookout); not under a cap once, which is Filter; not a mass swap of your own
  permanents (Mass Polymorph, Synthetic Destiny, Glimpse of Tomorrow) or one in exchange for one of
  yours (Identity Echo, Fireflux Squad, Jace, Multiverse Architect's −3); not once (Aspiring
  Champion, Gamekeeper, Madcap Experiment), after a sacrifice (Industrial Advancement), or
  sacrificed at the next end step (Killer Instinct).
- EVERY CARD OF A CARD TYPE revealed or milled and put into your hand is this tag, however few
  come (Winding Way, Marina Vendrell, Alrund, God of the Cosmos, For the Ancestors, Forging the
  Anchor, Glamdring, Foe-hammer's Adventure); LANDS alone are not (Wrenn and Seven's +1, Mulch,
  Thranduil, Sindarin Liege's Adventure) (2026-11-28).
- A MANIFEST is a body, not a card; only the cast that follows counts (Cryptic Pursuit; 2026-11-07).
- A SEARCH into the hand that repeats is this tag, which is what separates Land Tax from Gift of
  Estates, a land included: Weathered Wayfarer, Hunting Cheetah's damage, Gloryheath Lynx's attack,
  Realm Seekers (2026-12-13). Tempest Hawk, which fetches its own name, stays Tutor alone, and land
  searches that sacrifice the permanent run once. A tutor INTO EXILE cast from there is not this tag
  (Beseech the Mirror, Evolving Door).
- A MILL that hands back more than one card, or hands one back again, is this tag (Leyline Dowser,
  Nashi, Searcher in the Dark, Ripples of Undeath, Sivriss, Nightmare Speaker; 2026-10-23).

## Graveyard and second casts

- A card that casts ITSELF A SECOND TIME is not one card (2026-11-10): flashback (Welcome the Dead
  is minus three, plus four), harmonize (Winternight Stories), buyback (Whispers of the Muse),
  rebound, granted or printed (Lilah, Undefeated Slickshot), cipher (Arcane Heist, Last Thoughts),
  splice, which keeps the card in the hand (Everdream). This is deliberately the opposite of
  Regrowth, where a card rebuying itself fetches nothing. WARP counts only when the card pays you on
  the way out (Anticausal Vestige). JUMP-START pays a card from the hand for the second cast, so one
  card cast twice is parity (Radical Idea, Start the TARDIS). An OMEN shuffles itself away and is no
  second cast (Flush Out, Filter).
- With a second cast, ONE card fetched back (Inspiration from Beyond, Disturbed Burial, Mystic
  Retrieval, Morgue Theft, Cling to Dust) or a selection before the one card (Scour All
  Possibilities, Dreams of Laguna, Resentful Revelation, Forbidden Alchemy) is this tag alone
  (2026-11-10).
- CASTING OUT OF A GRAVEYARD counts when you can go back to it every turn, never for one flashback
  card: Festival of Embers, Edgar, Tarrian's Journal, Serra Paragon, The Eighth Doctor, Coram, the
  Undertaker, Yawgmoth's Agenda's standing "You may play lands and cast spells from your graveyard"
  (2026-12-12). A WINDOW of one turn on the graveyard is the same (Gaea's Will, Urabrask's third
  chapter, Backdraft Hellkite, Past in Flames, Yawgmoth's Will, Mizzix's Mastery, Shaman's Trance;
  2026-11-07), and so is flashback granted to a whole graveyard (Iroh).
- A CREATURE CARD put onto the battlefield from a graveyard, even every turn, is Reanimate alone
  (Nautiloid Ship, Virtue of Persistence, Portal to Phyrexia: 0 of 8 reviewed; 2026-11-10), unless
  the card milled it there itself (permanents off the top, 2026-12-20).
- "Exchange your hand and graveyard" is this tag and Regrowth (Harness Infinity; 2026-11-24). A
  Regrowth of several cards stays Regrowth alone (Wisdom of Ages; 2026-11-28). Killian's
  Confidence's cantrip that returns to the hand is this tag; the broad "return this card from your
  graveyard to your hand" is 4 of 50 reviewed and not read (2026-12-12).

## Opponents' cards

- ONE card of an opponent's, played by you once, is parity and no tag: Hama, the Bloodbender,
  Kotose, the Silent Spider, Azula, Cunning Usurper, Crabomination, Null Summoner, Gonti, Lord of
  Luxury, Smirking Spelljacker, Gale's Redirection (2026-11-10).
- It is this tag when it REPEATS or takes SEVERAL, each opponent being two in the 2vs2 cube
  (2026-12-12): their top (Dream-Thief's Bandana, Edward Kenway, Tithe Extractor, Xanathar, Guild
  Kingpin, The Madcap Jester, Robber of the Rich, Vaan, Gonti, Night Minister, Vulcan Mind-Meld,
  Breeches, Brazen Plunderer, Extract Power, Krang & Shredder's pile cast by its end step), their
  bottom (Arvinox, the Mind Flail), their graveyard (Saruman of Many Colors, Tinybones, the
  Pickpocket, Deluxe Dragster, Whispersteel Dagger, Soundwave, Sonic Spy), their hand
  (Planeswalker's Mischief), one of several off their top (Thief of Sanity, Mill too for the rest),
  and one-shots that take several (Shadow of the Enemy, Flotsam // Jetsam, Ensnared by the Mara).
  Not their top exiled once and played through a mode bought with a permanent, beside another mode
  (Lobelia, Defender of Bag End; 2026-12-20).
- Several off their library are this tag only if you play them or put them onto the battlefield
  (Lord of the Void, Ashiok, Nightmare Weaver). Exiled just to name a spell to counter they never
  reach you: Counter and Mill (Mindreaver, Grimoire Thief, Jester's Scepter; 2026-12-27).
- THEIR DRAW is theirs: "that player draws" after combat damage (Red Death, Shipwrecker), "if the
  player does, they draw" after their discard (Skullknocker Ogre), their own wheel (Miss Highwater),
  a draw they pay for (Hold for Ransom). A draw each player may take on their own step is Howling
  Mine's reading, its drawback included (Peace in Our Time, Academy Loremaster, Ludevic); Soldevi
  Sentry's chosen opponent stays theirs; "its controller", when that is you, keeps the tag (Gix,
  Yawgmoth Praetor, Synapse Sliver); the owner's draw after the shuffle is theirs (Oblation)
  (2026-11-29).
- A VOTE every turn whose tie draws you a card is a repeated draw: with two players your vote is
  enough (Galadriel, Elven-Queen, Coercive Portal; 2026-12-27).
- SYMMETRY is not parity when everybody gains: Howling Mine, Sylvan Library, Parker Luck, Keen
  Duelist, Master of Ceremonies (2026-11-13).
- The loot is read with somebody else's discard blanked out: "each opponent discards a card and you
  draw a card" is their Discard beside your draw (Jecht, Reluctant Guardian; 2026-09-20), and so is
  "that player discards a card and you draw a card" of the player just hit (Dimir Cutpurse;
  2026-12-25).

## Tribes

- A TRIBE's payoff is never this tag (2026-11-12): a graveyard ability, a cast, an impulse or a draw
  limited to a creature type (Solemn Doomguide, Zul Ashur, Deeproot Historian, Rivaz of the Claw,
  Rundvelt Hordemaster, Hakoda, Selfless Commander, Descendants' Path, Nissa, Resurgent Animist,
  Charred Graverobber's outlaw card, Tyvar Kell's emblem, Leaf-Crowned Visionary, Rose Noble, Goblin
  Ringleader, Kavu Howler, Karumonix's Rats).
- So are the draw and the impulse on a member's trigger (Mary Jane Watson, Skemfar Avenger, The
  Great Goblin) or on a tribe's spell cast (Kiora, Sovereign of the Deep), and the tribe card dug
  for among the first cards, every turn too (Winota, Joiner of Forces, Ureni of the Unwritten,
  Avengers Tower) (2026-12-26).
- In, even so: a card that makes the tribe (Jenova, Ancient Calamity), a trigger on the opponent's
  creatures (Hansk, Slayer Zealot's Zombies), another kind of card beside the type (Boromir,
  Gondor's Hope's "Human or artifact card", Depala, Pilot Exemplar's Vehicles) (2026-12-26).
- No tribe (2026-11-28): a card type beside the creature type (Arcade Gannon), a land (Traveling
  Chocobo) or a supertype (Isu the Abominable); the subtype of a SPELL (Storyteller Pixie's
  Adventure, Pearl-Ear's Aura); a creature type chosen first (Brass Herald); an Otter spell that
  only triggers the card (Harnesser of Storms) or a Hero card that pumps (Daredevil).
- COPYING your own spell is this tag when the spell can be anything (Taigam, Storm of Saruman,
  Arcane Bombardment, storm: Galvanic Relay, Sprouting Vines), not when it is historic or colorless
  (The Sixth Doctor, Echoes of Eternity) or an Adventure (Lucky Clover), which are narrow like a
  tribe; the copy must follow the trigger at once (Mendicant Core, Guidelight) (2026-11-12).

## Other borders

- A REPLACEMENT draw, "the next time you would draw … instead", adds nothing; the card is tagged for
  what it swaps the draw for (Aladdin's Lamp Filter, Mangara's Tome and Ring of Ma'rûf Tutor;
  2026-09-21).
- TRIGGERING on a draw is not drawing (Underworld Dreams, Clinquant Skymage, Curse of Fool's Wisdom;
  2026-10-23).
- A trigger ON A DISCARD that draws or impulses is this tag, not Filter (Inti, Seneschal of the Sun,
  Monument to Endurance; 2026-10-13). A loot spread over TWO triggers (Teferi's Imp) or a loot
  bullet on every attack (Pip-Boy 3000, Oracle of Tragedy) is Filter (2026-10-27).
- Not this tag: your own creature exiled and played back (Norin), combat damage to its owner (The
  Beast, Deathless Prince), a draw for each opponent who can't (Refurbished Familiar), their draw
  after a shuffle (The End) (2026-10-16), a draw on a creature TOKEN's combat damage (Curiosity
  Crafter; 2026-11-12).
- Printed tokens and ante cards carry no tags at all; both rules are in `CardEffect`.

## Measured and rejected

Recorded so that they are not measured again.

- A Saga chapter that draws is this tag: 7 to 13 (2026-09-21).
- Max speed as a difficulty: 4 of 34 tagged (2026-09-22).
- Warp in the flashback family: 5 of 32 tagged (2026-09-22).
- A repeated manifest as this tag: 1 of 9 (2026-10-23).
- The broad "sacrifice X. If you do, draw": 6 to 6, the tagged ones sacrificing OTHER permanents, so
  only "this <permanent>" is read (2026-11-05).
- Recounting with the opponent's draw blanked out: it took the tag from The Council of Four and
  Wiretapping, so a one-shot draw of yours is blanked instead (2026-11-07).
- The type-reveal of a look as both tags: 17 reviewed cards are this tag alone (2026-11-12).
- A standing exile-with-counters permission unanchored; a bare "put the chosen cards into your
  hand"; the graveyard alternative widened from "play" to "cast" (0 of 2); "play the exiled card" as
  a whole (6 to 7); the qualified free cast on a one-shot (2026-11-13).
- One of two on any ability that repeats; a bare "if the player does, they draw" (2026-11-28).
- The broad "choose a card name" (2 to 14) and "return this card from your graveyard to your hand"
  (4 of 50) (2026-12-12).

## Open

Reached by the readings of 2026-12-12 and 2026-12-13 and not read, all unreviewed: Conundrum Sphinx,
Iterative Analysis (already proposed), Trail of Mystery's face-down creature entering, Notion Thief
(Plagiarize's words, standing).
