# Pacify

The rulings for `CardEffect.Pacify` as they stand today. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule carries the
date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A creature of SOMEBODY ELSE'S stops mattering — it cannot attack, cannot block or deals no damage —
without leaving the battlefield for good (2026-11-24). Pacifism is the card. Either a LOCK that
lasts (an Aura like Pacifism, a stun counter, "doesn't untap", a small body without abilities, a
noncreature artifact or enchantment while the Aura stays, phasing, an attack tax that lasts, a
prevention that repeats, a -N/-0 until your next turn) or a STOP at instant speed (a tap, a -5/-0, a
-4/-0 to every creature of theirs or a variable -X/-0 with flash, a base 0-2 for the turn, a flicker
to the next end step, out of combat). Out: your own creatures and the card itself; a stop at sorcery
speed or on the card's own attack; a tax paid once; a Fog cast once; what leaves for good, which is
Removal. Beside Removal when the same card can also take the creature for good, beside Protection
when the stop can save one of yours (phasing, a flicker).

## Whose creature

- The victim is SOMEBODY ELSE'S creature (2026-09-15). Untapping a creature is not tapping it
  (Nature's Chosen, Infuse); tapping creatures you control, one or a whole tribe, neutralises nobody
  (Master of the Wild Hunt, Energy Tap); a card that stops YOUR OWN creatures attacking (Akron
  Legionnaire), or a tribe of your own (Doomed Artisan's Sculptures; 2026-10-27), only pays its
  drawback.
- THE CARD ITSELF is a stat line, not an effect. "This creature can't attack" is defender, and
  "can't attack unless defending player controls an Island" a drawback (2026-09-15); "<this
  creature> can't attack or block unless …" is the price of its statline, also where an older card
  writes its own name (Hazoret Godseeker, Kefnet the Mindful, Rhonas the Indomitable, Ketramose,
  Sab-Sunen, Patchwork Beastie, Tiger-Dillo, The Lion-Turtle; 2026-09-22), and so are "can't attack
  unless" (Gadrak, the Crown-Scourge, Zhou Yu, Chief Commander; 2026-11-24) and "can't attack or
  block IF …" (Wirecat, 0 of 5 reviewed; 2026-12-06). A stun counter the card puts on itself is a
  drawback too (Tonberry, Baloth Prime, Ambling Stormshell; 2026-09-22). A creature that GAINS the
  quoted "This creature can't attack or block unless its controller pays …" is the victim the card
  named, not the card (Whipgrass Entangler; 2026-12-12).
- THE VICTIM MUST BE ABLE TO BE A CREATURE (2026-09-22). "Tap target artifact" is mana denial (Relic
  Barrier, Touchstone, Phyrexian Gremlins, and Hyperion Blacksmith, which twiddles an artifact where
  Twiddle names a creature), and so is an untap lock that names a LAND and nothing else (Choke and
  Curse of Marit Lage stop Islands, Winter's Night a snow land). An Aura's "enchanted PERMANENT
  doesn't untap" names neither and stays (Flood the Engine, Tractor Beam, Stuck in Summoner's
  Sanctum). ONE land tapped that then doesn't untap is the same mana denial, on a creature's entry
  or beside a burn (Stensia Innkeeper, Mana Skimmer, Chandra's Revolution; 2026-12-24). An artifact
  phased out alone is not this tag (Vision Charm; 2026-10-14).
- A lock that ends up on YOUR OWN creature is not this tag (2026-10-16): an Equipment's untap lock
  (T-45 Power Armor, Cement Shoes, Vulshok Gauntlets, Heavy Arbalest), while Shield of the Righteous
  locks the creature the equipped one BLOCKS and stays; an Aura on a creature it puts under your
  control (Dance of the Dead, Animate Dead, Duskmourn's Domination); a base 0 on a creature you cast
  (Cycle of Life, 0 of 8 reviewed), and "creatures you control with base power 0", a filter on your
  own (Primo, the Unbounded; 2026-12-20). A small base the card gives ITSELF is a stat line
  (Skinshifter's "this creature becomes a Plant with base power and toughness 0/8"; 2026-11-24).

## Locks that last

- AN AURA like Pacifism or Arrest, and A STUN COUNTER, which is how every card printed since 2021
  writes an untap lock (2026-09-22); a stun counter "on it" once the card has named the victim (Trap
  the Trespassers, Shackle Slinger; 2026-10-13).
- "DOESN'T UNTAP" in the singular and in the plural, every classic lock (Meekstone, Marble Titan,
  Mudslide, Dream Tides, Magnetic Mountain, Thelon's Curse, An-Zerrin Ruins, Wrath of Marit Lage),
  and "players skip their untap steps" (Stasis, Sands of Time) (2026-09-22). "Can't become untapped"
  says the same (Frozen in Ice, Blossombind; 2026-11-28).
- THE VICTIM'S LOCK written in a quote or after a pronoun, which reads like the card taxing itself:
  the untap lock a Wall gives the creature it blocked (Mindbender Spores, Glyph of Delusion;
  2026-10-16); "it doesn't untap" after ENCHANTED or COPIED creature (Stunning Strike, Wall of
  Stolen Identity; 2026-10-27); "Tap that creature. It doesn't untap during its controller's next
  untap step" in a table row (Scion of Stygia; 2026-11-05); "tap that creature and it doesn't untap"
  after a target creature the card named before (Code of Constraint's addendum), not after the
  card's own combat damage (Matsu-Tribe Decoy) (2026-11-12).
- A LOCK ON THE LINE keeps the tag at any speed, on a sorcery, an enters trigger without flash or
  the card's own attack (2026-11-28): a stun counter (Summon: Shiva, Crashing Wave, Grappling
  Kraken's landfall, Galvanic Giant's cast trigger, and Mjölnir's on every attack), "doesn't untap"
  (Abominable Treefolk, Junk Winder, Guardian of Tazeem's landfall), a Cursed Role (Croaking Curse).
  "Activate only as a sorcery" stuns wherever it taps (Zygon Infiltrator, Constrictor Sage,
  Cryotheory Adept). A stun bought with your own sacrifice still stuns (Vengeful Villagers;
  2026-11-24).
- A CURSED ROLE on any creature not yours (Asinine Antics, Gadwick's First Duel; 2026-10-13).
- An Aura that takes its creature out of the fight: it returns the creature to the hand after every
  attack (Contempt; 2026-12-06) or removes it from combat (Imprison; 2026-10-16).
- An exile for as long as the card stays tapped (The Pandorica's phase-out, Tawnos's Coffin), and an
  exile until its controller's NEXT end step, a whole turn of theirs (The Eternal Wanderer)
  (2026-10-13).

## Small bodies and lost abilities

- A SMALL BODY that lasts, base 0 to 2 with a name or a type: Spider-Man No More's 1/1 Citizen with
  defender, Honest Work's Humble Merchant, Unable to Scream's 0/2 Toy (2026-09-22), Witness
  Protection's 1/1 Legitimate Businessperson (8 of 8 reviewed cards written so are tagged;
  2026-11-05), Hunted by The Family's 1/1 that loses all abilities (2026-10-13). A bigger body is
  none (Lizard, Connors's Curse's 4/4, Titania's Song, Trickster's Elk's 3/3).
- STRIPPED ABILITIES with a small base or a shrink: Fresh Start (2026-09-22); an Aura's "otherwise,
  it has base power and toughness 1/1" (Burden of Proof; 2026-10-16) or "as long as enchanted
  permanent is a creature, it has base power and toughness 1/1" (Awakened Awareness; 2026-10-27); an
  Aura that strips the abilities and HAS a base 1/1 (Kasmina's Transmutation; 2026-11-12); a target
  of theirs that "loses all abilities until your next turn" (Azure Beastbinder; 2026-10-16).
- A BASE POWER of 0, or a base 0-2 until end of turn, AT INSTANT SPEED (2026-11-24): Island of
  Wak-Wak, Singing Tree, Sorceress Queen, Obscura Confluence, Turn to Frog, Snakeform, Diminish,
  Perfected Theory. Not on an attack trigger (Warkite Marauder), at your beginning of combat
  (Eccentric Apprentice), on Storvald's trigger or on a sorcery (Hostile Takeover).
- A NONCREATURE while the Aura stays (2026-11-24): a noncreature artifact — a Clue, a Food, a
  Treasure, a Vehicle (Sugar Coat, In Too Deep, Minimus Containment, Swift Reconfiguration) — or an
  enchantment that loses its other card types (One with the Stars, and Soul Sculptor's activation
  that makes a target creature an enchantment that loses all abilities; 2026-12-06).

## Shrinks

- A -N/-0 THAT LASTS, at any N (2026-10-13): an Aura (Cryoshatter, Morgul-Knife Wound, Disturbing
  Conversion), an activation you can aim every turn (Pradesh Gypsies, Ghosts of the Damned, Staff of
  Zegon), and a static "attacking creatures get -1/-0" (Weakstone; 2026-09-22). The activation's
  -X/+X is the same shrink with the toughness raised (Belbe's Armor; 2026-12-20).
- A -N/-0 UNTIL YOUR NEXT TURN, whatever fires it and with no threshold on N (2026-10-27): it still
  works on the opponent's attack. Jace, the Perfected Mind's +1, All-Seeing Arbiter's discard
  trigger, Fear of Falling's attack trigger, Wasp, Shrinking Savior, Blue Dragon; over an area, to
  every creature you don't control (Behold the Unspeakable, Mouth of the Storm; 2026-10-30).
- AN INSTANT'S "-N/-0 until end of turn" on one target, N of 5 or more (2026-11-12): Twisted
  Reflection's -6 mode, Shrink, Disorient, Hydrosurge, Icy Reception, Protect // Serve. Under 5 it
  is a trick (Deceive the Messenger, Desperate Parry, Unagi's Spray, Crosswinds; 2026-12-06), and so
  is an activation that sacrifices the card, which comes once (Cabal Trainee). Ivory Charm keeps the
  tag by its tap mode, not by its -2/-0, and Code of Constraint by its lock.
- A VARIABLE "-X/-0 until end of turn" on one creature of theirs from a card with FLASH, whatever
  the creature is (Threnody Singer, Yuriko, Hope from the Shadows; 2026-11-24). Without flash it
  stays out (Escaped Experiment's attack trigger).
- AN INSTANT'S "-N/-0 until end of turn" to EVERY CREATURE OF THEIRS, N of 4 or more (Hysterical
  Blindness, Blinding Spray; 2026-12-20). Under 4 it is a trick (Bewildering Blizzard's -3/-0, Turn
  the Tide, Hampering Snare), and off an instant it is out at any N (Sea Hag's enters trigger).
- Otherwise the shrink itself has to last. Until end of turn on a REPEATING TRIGGER it is out (0 of
  6 reviewed; 2026-10-13): Tamiyo, Inquisitive Student's "until your next turn, whenever a creature
  attacks you, it gets -1/-0 until end of turn" is out (2026-10-27).

## Taps and other stops

- A PLAIN TAP is this tag: the stop need not last, and tapping need not be what the card is for
  (2026-09-22). Icy Manipulator, Detain; Twiddle and Twitch, and the tap-or-untap family (Puppet
  Strings, Chain Stasis, Granite Witness, Tidal Bore, Tolarian Kraken; 2026-12-12); the activations
  of Storm Elemental, Sunstar Chaplain, Sterling Keykeeper and Starport Security; Ivory Charm's
  mode; a tap of "one or two target creatures" (Gaze in Wonder, Amazing Acrobatics' mode;
  2026-12-20); the creature an activation has just shot, "Tap that creature" (Stun Sniper, Removal
  too; 2026-12-25).
- A BARE TAP MUST COME AT INSTANT SPEED (2026-10-27): a tap on your own turn only clears a blocker,
  one at instant speed stops an attacker. Instant speed is an instant, a flash, an activation, a
  sorcery cast "as though it had flash" (Breaking Wave), a CAST trigger (Devoted Grafkeeper,
  Wayspeaker Bodyguard's Flurry; 2026-11-24), a creature cast "during an opponent's turn" (Breath of
  the Sleepless; 2026-12-06), and a condition that does not tie the tap to your turn (Celestial
  Enforcer's flier, Kelpie Guide's eight lands, Sinew Dancer's poison; 2026-11-28). A mass tap at
  instant speed is the same stop (Riptide's "tap all blue creatures"; Turnabout's permanents of a
  chosen type, with Dovin, Architect of Law; 2026-12-06).
- SORCERY SPEED is a stop on your own turn and out (2026-10-27): a sorcery (Blinding Light, Falling
  Star, Tidal Surge, Winter Blast, Word of Binding, Temporal Threat, Bond of Discipline, Broken Dam,
  and the twiddle of a sorcery: the prepared sorcery half of Elite Interceptor, and Hidden Strings,
  whose cipher casts it again only on the encoded creature's own attack; 2026-12-20); a creature's
  own enters trigger without flash (Harrier Strix, Network Disruptor, Oceanus Dragon, Brightmare,
  and the mass taps of Assassin Gauntlet, Thundermare and Ultimecia); a Saga chapter (Crystal
  Fragments' chapter III, Kang Dynasty's chapters I and II); something of yours entering — a land
  (Tiller Engine, Makindi Ox), an enchantment (Rimefur Reindeer), an artifact (Lumengrid Sentinel),
  a creature (Court Street Denizen, Binding Mummy) (2026-11-28); a CREATURE SPELL you cast, because
  a creature is cast at sorcery speed (Onslaught; 2026-12-06), and so is a HISTORIC one, hardly ever
  an instant (D'Avenant Trapper; 2026-12-25); your own upkeep (Piercing Rays' forecast, Harrier
  Griffin); an ability usable only on your turn (Zhalfirin Decoy's "Activate only if you had a
  creature enter the battlefield under your control this turn"; 2026-11-28); a LOYALTY ability (Ral
  Zarek, Mu Yanling's −10; 2026-12-25).
- ON THE CARD'S OWN ATTACK a tap is a combat trick that clears one blocker for a swing already
  happening (2026-10-27): the attack trigger (Seasoned Marshal, Sidar Jabari, Conformer Shuriken,
  Thunder Lasso, Web-Shooters, and Kimahri's "at the beginning of combat on your turn"), "attacks
  alone" (Imperial Subduer), a boast or "activate only if <name> is attacking" (Goldmaw Champion,
  Gerrard Capashen; 2026-11-05), "whenever you attack a player, tap target creature that player
  controls" (Karazikar, the Eye Tyrant; 2026-11-12), a tap of up to two (Cho-Arrim Bruiser;
  2026-12-06), a twiddle of any permanent on the attack (Curse of Inertia, Ghostly Touch) or on its
  combat damage (Derevi, Empyrial Tactician) (2026-12-25).
- A tap at the END STEP stops nobody (Angel's Trumpet's "tap all untapped creatures that player
  controls that didn't attack this turn"; 2026-12-12), and a tap that makes the creature deal its
  damage belongs to the damage (Deadshot; 2026-10-16).
- A TARGET creature that "can't attack this turn" is a stop at instant speed (Change of Heart,
  Netter en-Dal, Martyred Rusalka; 2026-12-06); the mass "Creatures can't attack this turn" is out
  (Festival, and Orim's Chant kicked; 2026-12-12).
- OUT OF COMBAT: "remove target attacking or blocking creature from combat" (Labyrinth of Skophos,
  Hollowhenge Spirit, Balduvian Warlord; 2026-11-24), and an attacker made blocked (Dazzling Beauty;
  2026-10-16).
- Not a stop: "can't attack or block ALONE" (Toby's token, Pipsqueak, 0 of 2 reviewed; Mogg
  Flunkies), and "other creatures can't attack" (Oracle en-Vec) (2026-10-16).

## Phasing and flicker

- PHASING OUT a creature is this tag AND Protection: the same words take time from an opponent and
  save something of yours (2026-09-22). The singular target; the plural with no controller named
  (March of Swirling Mist; 2026-10-25); "target permanent", which reaches a creature of theirs
  (Unite the Coalition; 2026-11-24); a list of types by choice (Spectral Adversary's artifacts,
  creatures, and/or enchantments; 2026-11-05).
- A creature or planeswalker only an OPPONENT controls phased out is this tag ALONE, since it saves
  nothing of yours (Divine Smite, Teferi, Master of Time's −3, Sapphire Charm's mode; 2026-11-12).
  Target creatures YOU CONTROL, singular or plural, are a save and Protection alone (Haystack,
  Gallifrey Falls // No More, Guardian of Faith; 2026-10-27): folding every plural in took Pacify
  from 6 wrong to 10.
- A phase-out for as long as an enchantment stays is the O-ring, and Removal (Oubliette, Icy Prison;
  2026-10-14). A nonland PERMANENT phased out for as long as you control a Saga is RemovePermanent
  and this tag: it phases back in when the Saga is sacrificed, like the O-ring on a Saga (The
  Phasing of Zhalfir; 2026-12-20).
- A FLICKER to the next end step AT INSTANT SPEED takes the creature out of the fight, and is this
  tag and Protection (2026-11-24): Twining Twins' Swift Spiral, Parting Gust (Removal too, by its
  gift that exiles for good), Getaway Glamer, Astral Drift, Blizzard Strix, Hide on the Ceiling,
  Touch the Spirit Realm, Turn to Mist, Long Road Home, Otherworldly Journey, Astral Slide,
  Mistmeadow Witch, Roon, Angel of Condemnation, Voyager Staff, Conciliator's Duelist, Vizier of
  Deferment, Wiccan. Out: the card's own attack (Phelia, Exuberant Shepherd, Galepowder Mage,
  Identity Thief), and "whenever this creature becomes tapped", which on its own taps only by
  attacking (Mistmeadow Vanisher); a sorcery (Voidwalk, Explosive Getaway); a creature's own enters
  trigger without flash (Flickerwisp, Glimmerpoint Stag); an enchantment of yours entering
  (Skybind); your own creatures (Koya, Abuelo).
- A BLINK THAT RETURNS THE CARD TAPPED is a tap, at the tap's speed (2026-11-12): Disorder in the
  Court, Eldrazi Confluence, Eldrazi Displacer, Mystifying Maze; not on a sorcery (Morningtide's
  Light) nor on an attack trigger (The Mighty Thor, Jane Foster). A return under YOUR control is a
  theft for the turn (Vindictive Triumph), and your own cards are no victim (Golden Argosy's crew,
  Gandalf, Shadow's Foe's lands).

## Prevention

- PREVENTING WHAT THEIR CREATURE DEALS neutralises it (Maze of Ith, Gaseous Form, Foxfire;
  2026-09-15), and an unconditional prevention is the tag (Safeguard, Warning, Subdue, Horn of
  Deafening; 2026-09-16). Not what the card itself deals, which blunts its own attack (Mtenda Lion),
  nor what a creature YOU CONTROL deals, which is vigilance bought at instant speed (Ebony Horse)
  (2026-09-15); not what a target instant or sorcery SPELL deals, which is no creature (Hidden
  Retreat; 2026-12-06).
- PREVENTING DAMAGE TO THE PLAYER ALONE is this tag and not Protection: nothing of yours is saved,
  the attack simply stops mattering (2026-09-22). Written source first it reads the same: "The next
  time a source of your choice would deal damage to you this turn, prevent that damage" (Rune of
  Protection x7, Cho-Arrim Alchemist, the Circles of Protection x7, Greater Realm of Preservation,
  Bone Mask, Pentagram of the Ages, Prismatic Circle, Righteous Aura, Seasoned Tactician, Circle of
  Solace, Haazda Shield Mate, Rhystic Circle, Story Circle), and so does "an unblocked creature of
  your choice would deal combat damage to you this turn, prevent all but 1" (Forcefield)
  (2026-12-07). Out: "this creature would deal damage to you", the card's own damage (Mercenaries),
  and Nine Lives' "If a source would deal damage to you" (2026-12-07).
- The prevention to you must REPEAT: a permanent that prevents again and again stays (Al-abara's
  Carpet, Conservator, Scarecrow), while one CAST ONCE from a spell is a Fog and no tag (Ultimate
  Magic: Holy, Eerie Interference, Take the Bait, Deep Wood; 2026-10-13). A spell with BUYBACK
  repeats it (Invulnerability; 2026-12-12).
- A prevention for "you AND CREATURES you control" is not the player alone, and not this tag
  (Blessed Sanctuary, The Wanderer, Gideon's Intervention; 2026-11-24).
- DAMAGE DEALT TO YOU SENT BACK to the creature that dealt it is a deterrent that lasts (Mangara's
  Equity; 2026-11-24).

## Taxes

- AN ATTACK TAX THAT LASTS is a lock (2026-11-24): Propaganda's "can't attack you unless", Koskun
  Falls, Elephant Grass, Summon: Yojimbo's chapters II and III, with "or planeswalkers you control"
  as well (Sivitri, Dragon Master's +1, Nils, Discipline Enforcer, Archangel of Tithes, Archon of
  Absolution, Baird, Forbidding Spirit, Norn's Annex, Sphere of Safety), and the same question asked
  every opponent's turn by a permanent (Web of Inertia; 2026-12-12). An Aura's "enchanted creature
  can't attack or block unless its controller pays" is the same lock on one creature (Cowed by
  Wisdom, Oppressive Rays). A TAX PAID ONCE, for one combat, is not: Heroism and Winter's Chill let
  the attacker pay and come through.
- "Enchanted creature can't attack you or planeswalkers you control." at the start of an Aura's
  line, with no pump in front, is a lock that lasts (Spectral Grasp, the twin of Fealty to the
  Realm's "can't attack you."; 2026-11-25). The same words anywhere else are not: 0 of 5 reviewed
  without "unless" (Vow of Torment's Aura on your own creature, Combat Calligrapher's Inklings,
  Eriette of the Charmed Apple, Promise of Loyalty, Unstable Glyphbridge; 2026-11-24); the Vows'
  "gets +2/+2, has …, and can't attack you" are Buff, and the group form is out (Sandwurm
  Convergence's "Creatures with flying can't attack you or planeswalkers you control."; 2026-11-25).

## Beside Removal

- An Aura that neutralises the creature and CAN TAKE IT FOR GOOD LATER is both (Utter
  Insignificance), and so is one that makes it a noncreature artifact (In Too Deep, Sugar Coat;
  Minimus Containment, an Aura for any nonland permanent, is RemovePermanent and this tag)
  (2026-11-24). A Treasure for good is Removal alone (Vraska, Betrayal's Sting's −2; 2026-11-05).
- AN O-RING ON A SAGA is this tag alone, not Removal: the creature comes back when the Saga is
  sacrificed after its last chapter (Summon: Ixion, Trial of a Time Lord, Vault 13: Dweller's
  Journey; 2026-10-16). An O-ring on any other permanent is Removal: 23 reviewed, none tagged here.
- A CUMULATIVE UPKEEP an Aura hands the creature, paid in mana or in life, is Removal and not this
  tag (Mana Chains, Decomposition): it does not stop the creature attacking or blocking, it only
  makes it cost until its controller lets it go (2026-12-13).

## Other borders

- REMINDER TEXT and worked EXAMPLES lock nobody: Primal Clay explains defender with "(A creature
  with defender can't attack.)", and Balduvian Shaman quotes "black creatures can't attack" inside
  an example of text-changing (2026-10-13).
