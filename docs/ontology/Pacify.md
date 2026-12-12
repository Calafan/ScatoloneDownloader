# Pacify

Canonical record of the rulings for `CardEffect.Pacify`. The one-line tooltip shown in the tagger is
in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

**Definition, 2026-11-24 ("Neutralizzata, non tolta"): a creature of SOMEBODY ELSE'S stops
mattering — it cannot attack, cannot block or deals no damage — without leaving the battlefield for
good. Pacifism is the card.** Either a LOCK that lasts (an Aura like Pacifism, a stun counter,
"doesn't untap", a small body without abilities, a noncreature artifact or enchantment while the
Aura stays, phasing, an attack tax that lasts, a prevention that repeats, a -N/-0 until your next
turn) or a STOP at instant speed (a tap, a -5/-0 or a variable -X/-0 with flash, a base 0-2 for the
turn, a flicker to the next end step, out of combat). Out: your own creatures and the card itself;
a stop at sorcery speed or on the card's own attack (a tap, a flicker, a small base); a tax paid
once (Heroism, Winter's Chill); a Fog cast once; what leaves for good (Removal). Beside Removal when
the same card can also take it for good (Utter Insignificance, In Too Deep), beside Protection when
the stop can save one of yours (phasing, a flicker).

Every ruling below is coherent with the definition or is marked as overturned by it; the answers of
that day are at the end.

Before 2026-11-24, soft/pseudo removal: neutralise SOMEBODY ELSE'S creature without destroying it
(tap-lock/Icy Manipulator, Pacifism/Arrest, detain), INCLUDING by preventing what it deals — Maze of
Ith and Gaseous Form, the reading ruled on 2026-09-05 and finally implemented on 2026-09-15. Three
things are not this tag, all of them the same question asked again: UNTAPPING a creature (the rules
were reading "untap target creature" as "tap target creature", which was a quarter of the false
positives), tapping a creature YOU control as a cost (Energy Tap), and a card that stops YOUR OWN
creatures attacking (Akron Legionnaire). The prevention half asks the same question twice more:
Mtenda Lion prevents what IT deals, which blunts its own attack, and Ebony Horse prevents what a
creature YOU CONTROL deals, which is vigilance bought at instant speed — Foxfire says almost the
same sentence and is Pacify, so the whole difference is "you control". And a lock the OPPONENT CAN
BUY OUT OF is a tax rather than a lock — Heroism and Winter's Chill let the attacker pay and come
through, so whether anything is neutralised is their decision (ruled 2026-09-16, "non c'è certezza";
the reason restated 2026-11-24, Q4 at the end: the tax is paid ONCE). Unconditional prevention IS
the tag: Safeguard, Warning and Subdue say what Horn of Deafening says and were realigned to match.
A card that only restrains ITSELF is a stat line, not an effect: "this creature can't attack" is
defender, printed on a Wall, and "can't attack unless defending player controls an Island" is a
drawback.

Narrowed 2026-09-15, which was the single largest source of noise on the board.

The tag was worked on 2026-09-22 and closed at 17 wrong out of 164 — precision 78.8% -> 95.1%,
recall 62.1% -> 94.5% — and the finding was not a reading problem: THE HAND TAGS CONTRADICTED
THEMSELVES on identical wording. Six pairs were put to the human and all six were resolved the same
way. Twiddle against Twitch, Riptide ("tap all blue creatures") against Blinding Light ("tap all
nonwhite creatures"), Word of Binding ("tap X target creatures") against Crashing Wave, Storm
Elemental and Sunstar Chaplain against Sterling Keykeeper and Starport Security, Koskun Falls
against Propaganda, and Ultimecia against them all.

A PLAIN TAP IS THIS TAG, and both proposed lines were rejected: the lock need not LAST — "altrimenti
saltano il punto e tutti i tappini", and Detain is temporary and has always been here — and tapping
need not be the card's main job. 39 reviewed entries were realigned onto the tag that day, which is
what the rest of this paragraph is measured against. Four boundaries hold it in.

THE VICTIM MUST BE ABLE TO BE A CREATURE: "tap target artifact" is mana denial and neutralises
nobody (Relic Barrier, Touchstone, Phyrexian Gremlins, and Hyperion Blacksmith, which twiddles an
artifact where Twiddle itself names a creature). AN UNTAP LOCK ON LANDS is mana denial too, ruled
"per le terre niente Pacify" — Choke and Curse of Marit Lage stop Islands and Winter's Night a snow
land, and none is tagged; asked per LINE and phrased as "names a land and nothing else" rather than
"fails to name a creature", because an Aura says "enchanted PERMANENT doesn't untap" and names
neither (Flood the Engine, Tractor Beam, Stuck in Summoner's Sanctum).

TAPPING ON YOUR OWN ATTACK TRIGGER is a combat trick and not a lock: it clears one blocker for a
swing already happening, and seven reviewed cards do it with none tagged (Seasoned Marshal, Sidar
Jabari, Conformer Shuriken, Thunder Lasso, Web-Shooters, Vengeful Villagers, Kimahri, whose "at the
beginning of combat on your turn" is the same trigger from the other side). And "\<this creature>
CAN'T ATTACK OR BLOCK UNLESS …" is the price of a statline — the Wall reading of 2026-09-15, which
could not see this wording because "can't attack or block" vouches for the sentence before anyone
asks whose creature it is; read per line, and an older card writes its own name (Hazoret Godseeker,
Ketramose, Sab-Sunen, Patchwork Beastie, Tiger-Dillo, The Lion-Turtle). Five wordings were added the
same day.

A STUN COUNTER is how every card printed since 2021 writes an untap lock, and it has to land on
somebody else — Tonberry, Baloth Prime and Ambling Stormshell stun themselves as a drawback.

The PLURAL "creatures DON'T untap" was missing entirely, and with it every classic lock (Meekstone,
Marble Titan, Mudslide, Dream Tides, Magnetic Mountain, Thelon's Curse, An-Zerrin Ruins, Wrath of
Marit Lage); so was "players skip their untap steps" (Stasis, Sands of Time). The Propaganda tax
says "can't attack YOU unless", which the rule could not read because it wanted punctuation straight
after the verb.

NEUTRALISING WITHOUT KILLING is the tag's other half and was ruled in wholesale: base power 0
(Island of Wak-Wak, Singing Tree, Sorceress Queen), becoming a small NAMED body (Spider-Man No
More's 1/1 Citizen with defender, Honest Work's Humble Merchant, Unable to Scream's 0/2 Toy — the
[0-2] is what keeps Lizard, Connors's Curse and Titania's Song out), a shrink that also strips the
abilities (Fresh Start), and "attacking creatures get -1/-0" (Weakstone).

A BARE "-5/-0" was not here (measured and rejected at 2 tagged out of 12) until it came back SPLIT
on 2026-10-13, ruled "Pacify solo se dura": a power shrink that LASTS is this tag — an Aura
(Cryoshatter, Morgul-Knife Wound, Disturbing Conversion, 4 of 4) or an activation you can aim every
turn (Jace, the Perfected Mind's +1, Pradesh Gypsies, Ghosts of the Damned and Staff of Zegon
realigned and handed back) — while a one-shot until end of turn is not (Desperate Parry, Deceive the
Messenger and Sea Hag untagged by name; Shrink, Unagi's Spray never were; an instant's -5 or more is,
since 2026-11-12, see the end), nor one on a repeating
trigger (0 of 6, Fear of Falling, which 2026-10-27 moved in because its shrink lasts until your
next turn), nor an activation that sacrifices the card (Cabal Trainee), nor an Aura on a creature
that becomes yours (Duskmourn's Domination, Animate Dead).

A TAP fired at sorcery speed, by an enchantment of yours entering, is not this tag either (Rimefur
Reindeer, 2026-10-13: "gli incantesimi si giocano come sorcery"); a creature's own ETB tap still
was (20 of 22) until 2026-10-27, below, made every bare tap at sorcery speed the same.

Read the same day: a Cursed Role on any creature not yours (Asinine Antics, Gadwick's First Duel), a
creature that becomes a 1/1 and loses all abilities (Hunted by The Family), an exile until its
controller's NEXT end step (The Eternal Wanderer), a phase-out for as long as the card stays tapped
(The Pandorica), and a stun counter "on it" once the card has named the victim (Trap the
Trespassers, Shackle Slinger).

PHASING OUT is this tag AND Protection, ruled together because the same words do both jobs — "puoi
usarlo sia sull'opponent per prendere tempo che su di te per salvare qualcosa"; the permanent has to
be a creature (Vision Charm phases an artifact) and an O-ring phase-out that lasts until the
enchantment leaves is Removal, not this tag (settled below and in Removal.md, read 2026-10-14: a
phasing that lasts as long as the card does; an O-ring on a Saga is Pacify alone, 2026-10-16). The
family was once listed as unruled (Oubliette, Tawnos's Coffin, Summon: Ixion, and Icy Prison, which
the human called their own mistake and moved to Removal). And PREVENTING DAMAGE TO THE PLAYER ALONE
is this tag and NOT Protection — "le prevenzioni al solo giocatore mettiamole come solo Pacify":
nothing of yours is saved, the attack simply stops mattering, which is what a Propaganda does. A
prevention that also covers permanents keeps both, and so does one that answers a SOURCE (Prismatic
Strands).

But a prevention to you CAST ONCE, from a spell, is a Fog and not this tag, ruled 2026-10-13
("Ultimate Magic: Holy errore" — Holy keeps only the Protection of its indestructible; Eerie
Interference and Take the Bait untagged; Deep Wood realigned and handed back); the permanent that
prevents again and again stays (Al-abara's Carpet, Conservator, Scarecrow). And a tap on your own
attack that STUNS every time outlasts the swing and is this tag (Mjölnir, 2026-10-13: "lo fa
sempre"), while a stun bought with a sacrifice is the trick's price (Vengeful Villagers, "solo
dietro un costo"; OVERTURNED 2026-11-24, Q6 at the end). Finally, REMINDER TEXT and worked EXAMPLES
lock nobody down — Primal Clay explains defender with "(A creature with defender can't attack.)" and
Balduvian Shaman quotes "black creatures can't attack" twice inside an example of text-changing — so
the patterns are re-asked with the brackets stripped.

Worked again 2026-10-16 and closed at 10 wrong out of 265 reviewed (F1 96.0% -> 98.1%), every one of
the ten a card the rulings below correct or hand back. Five rulings, asked one at a time.

OVERTURNED 2026-11-24 for a flicker at instant speed (Q8 at the end; Phelia's attack trigger stays
out). A FLICKER IS NEVER THIS TAG ("Flicker mai Pacify"): Parting Gust and Phelia, Exuberant
Shepherd were the only two of seven reviewed flickers of somebody's permanent to the next end step
tagged here, and both lose it and were handed back. Twining Twins says Parting Gust's very words and
is Protection alone; the gift that exiles for good is what makes Parting Gust Removal ("Parting Gust
ha l'opzione per rimuovere definitivamente la creatura"). The Eternal Wanderer's exile to ITS
CONTROLLER'S next end step, a whole turn of theirs, stays. A blink that puts the card back TAPPED is
a tap and is this tag since 2026-11-12, see the end.

An O-RING ON A SAGA is this tag ALONE, not Removal ("Sì, solo Pacify"): the creature comes back when
the Saga is sacrificed after its last chapter. Summon: Ixion (Removal and Pacify by hand) and Trial
of a Time Lord (Removal alone) were corrected by name, and Vault 13: Dweller's Journey was reached
and handed back (its Disenchant was not asked). An O-Ring on any other permanent stays Removal: 23
reviewed, none tagged here.

An untap lock GIVEN to the creature a Wall blocked is this tag ("entrambe Pacify"): Mindbender
Spores and Glyph of Delusion, whose quoted "This creature doesn't untap during your untap step" had
read as the card taxing itself. Glyph was handed back.

A CUMULATIVE UPKEEP an Aura hands to the creature is Removal and not this tag, paid in life as in
mana ("Removal, no Pacify"): Decomposition, Burn and Pacify by hand, is now Burn and Removal like
Mana Chains, because a tax the controller can pay is not a lock (2026-09-16).

A creature an AURA turns into an artifact is this tag as well as Removal ("Aura = +Pacify"): Sugar
Coat's Food comes back as the creature when the Aura goes, while Vraska, Betrayal's Sting's Treasure
is for good and stays Removal alone.

Read the same day without a ruling. Out: an Equipment's untap lock, which holds down your own
creature (T-45 Power Armor; Cement Shoes, Vulshok Gauntlets and Heavy Arbalest among the unreviewed;
Shield of the Righteous locks the creature equipped one BLOCKS and stays), an Aura's on a creature
it has put under your control (Dance of the Dead), "can't attack or block ALONE" (Toby's token and
Pipsqueak, 0 of 2; six unreviewed like Mogg Flunkies), a base 0 on a creature you cast (Cycle of
Life, 0 of 8), a tap that makes the creature deal the damage (Deadshot), and "other creatures can't
attack" (Oracle en-Vec). In, one reviewed card each: an Aura's "otherwise, it has base power and
toughness 1/1" (Burden of Proof), a target of theirs that "loses all abilities until your next turn"
(Azure Beastbinder), an attacker made blocked (Dazzling Beauty), an Aura that removes its creature
from combat (Imprison), and damage dealt to you sent back to the creature that dealt it (Mangara's
Equity).

Handed back the same day, older than the rule that now covers them or alone against it: Wayspeaker
Bodyguard +Pacify (a Flurry CAST trigger, which taps like Grappling Kraken's landfall and Galvanic
Giant's cast trigger, 3 of 4; reviewed before the plain-tap ruling of 09-22, and wrongly listed
among the attack-trigger taps since), Summon: Yojimbo +Pacify (a Propaganda tax on chapters II and
III, 3 of 4 with Propaganda, Koskun Falls and Elephant Grass; also before 09-22), Harrier Strix
+Pacify (the one "when ... enters, tap target" card of 19 reviewed left untagged), and Nature's
Chosen -Pacify (an untapper, tagged before the 09-15 ruling; Infuse says the same and is untagged).

Ruled 2026-10-25: target creatures phased out in the PLURAL, with no controller named, are this tag
beside Protection like the single creature (March of Swirling Mist's "Up to X target creatures phase
out", given Pacify by hand). The plural YOU CONTROL is a save of your own and Protection alone
(Gallifrey Falls // No More, Guardian of Faith), and a target PERMANENT stays out (Unite the
Coalition; OVERTURNED 2026-11-24, Q7 at the end): folding every plural in took Pacify from 6 wrong
to 10 (measured 2026-10-24).

Worked again 2026-10-27 from 11 wrong out of 289 reviewed (F1 98.1%) and closed at none wrong out
of 281: seven false positives and four misses, every one moved by the two rulings and the readings
below.

A BARE TAP MUST COME AT INSTANT SPEED, ruled 2026-10-27 on Harrier Strix, which the human had
untagged twice: "Se tappa e basta è un Pacify ma deve essere instant. Se è sorcery o sull'attacco
(senza mettere uno stun counter) non è Pacify". A tap on your own turn only clears a blocker, like
the attack trigger of 09-22; one at instant speed stops an attacker. Sorcery speed is a sorcery, a
creature's own ETB without flash, a Saga chapter and a land of yours entering (Tiller Engine,
untagged); flash, or a sorcery cast "as though it had flash" (Breaking Wave), makes it instant
again, and a LOCK on the same line keeps the tag at any speed — a stun counter (Summon: Shiva),
"doesn't untap" (Abominable Treefolk), a Cursed Role (Croaking Curse). The hand tags already said
so on the single-target ETB taps: the three bare ones on a card without flash were untagged
(Harrier Strix, Network Disruptor, Oceanus Dragon), and each of the 25 tagged has flash or a lock.
This overturns the sorcery side of the 09-22 pairs and the 10-13 "a creature's own ETB tap still
is": the human was shown the nine reviewed cards tagged the other way and untagged them all by
name — Blinding Light, Falling Star, Tidal Surge, Winter Blast and Word of Binding, the mass ETB
taps of Assassin Gauntlet, Thundermare and Ultimecia, Temporal Threat, and Crystal Fragments'
chapter III. Riptide, an instant, stays. 28 unreviewed proposals lose the tag with them, among
them Bond of Discipline, Brightmare, Kang Dynasty's chapters, Makindi Ox's landfall and Piercing
Rays' forecast, which is activated in your upkeep alone.

A -N/-0 UNTIL YOUR NEXT TURN is this tag whatever fires it, ruled the same day with no threshold
on N ("durano fino al prossimo turno quindi funzionano sull'attacco avversario"; the threshold
remembered was Buff's +5/+5, and "Pacify solo se dura" never had one): All-Seeing Arbiter's
discard trigger, tagged by hand, Fear of Falling's attack trigger, corrected by name, and Wasp,
Shrinking Savior and Blue Dragon among the unreviewed. Tamiyo, Inquisitive Student's "until your
next turn, whenever a creature attacks you, it gets -1/-0 until end of turn" names no target and
stays out.

Read the same day. Out: "attacks ALONE" is the same attack trigger (Imperial Subduer); a TRIBE of
your own that can't attack is the card's drawback like Akron Legionnaire's (Doomed Artisan's
Sculptures); and a target creature YOU CONTROL phased out is a save, Protection alone, in the
singular as in the plural of 10-25 (Haystack). In: the "it doesn't untap" that follows ENCHANTED or
COPIED creature is the victim's, not the card taxing itself (Stunning Strike, Wall of Stolen
Identity), and an Aura for an "artifact or creature" that says "as long as enchanted permanent is
a creature, it has base power and toughness 1/1" is Burden of Proof's "otherwise" (Awakened
Awareness).

Read 2026-10-30: a -N/-0 to every creature you don't control UNTIL YOUR NEXT TURN is the 2026-10-27
rule over an area (Behold the Unspeakable; Mouth of the Storm, untagged on 2026-09-11 before that
ruling, handed back); the until-end-of-turn wording stays out (0 of 5: Mindwhisker, Bewildering
Blizzard, Sea Hag). An Aura that makes its creature a noncreature artifact that loses its other card
types is Sugar Coat's lock (Swift Reconfiguration, 2 of 2).

RULED 2026-11-05, corrected 2026-11-06: Minimus Containment is named. "Enchanted permanent is a
Treasure artifact with '{T}, Sacrifice this artifact: Add one mana of any color,' and it loses all
other abilities" on an Aura for ANY nonland permanent is RemovePermanent alone (Removal too on
11-05) and NOT this tag, which the hand tag had until then (the "not this tag" OVERTURNED
2026-11-24, Q2 at the end). Its Treasure is the one Vraska,
Betrayal's Sting's −2 makes (Removal alone), on an Aura for any permanent; Sugar Coat's "Aura =
+Pacify" above is the one for a creature or Food (see Removal.md and RemovePermanent.md).

Read 2026-11-05: a creature turned into a vanilla body with a small base power and toughness and a
NAME, Witness Protection's "loses all abilities and is a green and white Citizen creature with base
power and toughness 1/1 named Legitimate Businessperson" (8 of 8 reviewed cards written so are
tagged); the pronoun after a bare tap in a table row, Scion of Stygia's "Tap that creature. It
doesn't untap during its controller's next untap step" (the victim is the one the card chose); and
a plural list of types phased out by choice, Spectral Adversary's artifacts, creatures, and/or
enchantments (also Protection). A tap that can only be activated while the creature is ATTACKING is
the tap on your own attack trigger above, a combat trick: a BOAST (Goldmaw Champion's "Boast —
{1}{W}: Tap target creature", untagged by hand) and "Activate only if <name> is attacking" (Gerrard
Capashen's "{3}{W}: Tap target creature", unreviewed: its stored Pacify is an old proposal and not a
hand tag, and it goes).

Read 2026-11-12, one reviewed card each unless counted: an Aura that strips the abilities and HAS a
base 1/1 (Kasmina's Transmutation; 8 of 10 reviewed Auras that take the abilities and set a base are
tagged — Utter Insignificance, which can exile the creature later, stays Removal alone (Removal and
this tag since 2026-11-24, Q3 at the end), and
Trickster's Elk's 3/3 is no small body); "tap that creature and it doesn't untap" after a TARGET
creature the card named before (Code of Constraint's addendum; not after the card's own combat
damage, Matsu-Tribe Decoy, unreviewed); and a creature or planeswalker only an OPPONENT controls
phased out, Pacify alone (Divine Smite; Teferi, Master of Time's −3 among the unreviewed). That last
one saves nothing of yours, so Protection no longer reads it: Sapphire Charm's mode, Protection and
Pacify by hand on 2026-09-08 before the both-tags ruling, loses Protection and is handed back. Out:
"whenever you attack a player, tap target creature that player controls" is the attack trigger's tap
(Karazikar, the Eye Tyrant, untagged 2026-11-06).

Ruled 2026-11-12 (P1, "Instant e -5 o più"): an INSTANT's "-N/-0 until end of turn" on one target, N
of 5 or more, is this tag, overturning "Pacify solo se dura" of 2026-10-13 for that shape. Twisted
Reflection's -6 mode, tagged by hand, and Shrink's -5, untagged before and handed back; Disorient,
Hydrosurge, Icy Reception and Protect // Serve follow among the unreviewed. Under 5 stays a trick
(12 reviewed instants untagged: Deceive the Messenger, Desperate Parry …), and so did a variable X
until 2026-11-24 (last paragraph below). Ivory Charm keeps the tag by its other mode, "Tap target
creature" on an instant (2026-10-27), not by its "-2/-0"; Code of Constraint keeps it by the tap
that does not untap.

Ruled 2026-11-12 (P2, "Torna tappato = Pacify"): a blink that returns the target TAPPED under its
owner's control is a tap and this tag — Disorder in the Court and Eldrazi Confluence, 2 of 2
reviewed, Pacify by hand; Eldrazi Displacer and Mystifying Maze follow, unreviewed. Read as a tap,
with the tap's speed of 2026-10-27: not on a sorcery (Morningtide's Light) nor on an attack trigger
(The Mighty Thor, Jane Foster). A flicker that returns the card untapped stayed out (Parting Gust,
Phelia) until 2026-11-24 (Q8 at the end: in at instant speed, Phelia's attack trigger still out),
and so does a return under YOUR control (Vindictive Triumph, a theft for the turn) or of your own
(Golden Argosy's crew, Gandalf, Shadow's Foe's lands).

Ruled 2026-11-24 (Q8, Threnody Singer): "Pacify, il flash vale istantaneo". A variable "-X/-0 until
end of turn" on one creature of theirs, from a card with FLASH, is this tag whatever the creature
is: Threnody Singer ("gets -X/-0 … where X is your devotion to blue"), Pacify by hand. It overturns
P1 of 2026-11-12 for that shape, which left a variable X out. Yuriko, Hope from the Shadows, with
flash, is reached (unreviewed). Escaped Experiment's attack trigger has no flash and stays out.

Ruled 2026-11-24, one reviewed card each, Pacify by hand and never proposed: a creature taken OUT OF
COMBAT ("remove target attacking or blocking creature from combat", Labyrinth of Skophos;
Hollowhenge Spirit and Balduvian Warlord, unreviewed, follow), and an Aura that makes the creature
an enchantment and takes its other types (One with the Stars, like Swift Reconfiguration's Vehicle).

Ruled 2026-11-24, not this tag: a "can't attack unless" about the card ITSELF is its own price, like
the "can't attack or block unless" of 2026-10-16 (Gadrak, the Crown-Scourge, ManaFixing alone by
hand; Zhou Yu, Chief Commander, unreviewed, loses the tag with it); and a prevention for "you and
creatures you control" is not the player alone (Blessed Sanctuary, Tokens alone by hand; The
Wanderer and Gideon's Intervention, unreviewed, lose it). Protection keeps the old reading of that
phrase, which is what holds a fog spell for you and yours out of it (Eerie Interference).

RULED 2026-11-24 with the definition ("Neutralizzata, non tolta"), eight answers; Q5 was not asked
(Mangara's Equity, read under Q4). Q1 "Istantaneo: Pacify": a bare tap on a CAST trigger is instant
speed — Devoted Grafkeeper ("Whenever you cast a spell from your graveyard, tap target creature you
don't control", untagged by hand on 11-06) is corrected by name; the code already proposed it. Q2
"Pacify a tutte": an Aura that makes the creature a noncreature artifact (a Clue, a Food, a
Treasure, a Vehicle) holds it only while the Aura stays — In Too Deep and Minimus Containment named,
keeping their Removal and RemovePermanent. Q3 "Removal + Pacify": an Aura that neutralises the
creature and can exile it later is both — Utter Insignificance named. Q4 "Tassa che dura sì, una
tantum no": Heroism and Winter's Chill stay out for a new reason, the tax is paid once; a tax that
lasts is this tag, "or planeswalkers you control" included — Sivitri, Dragon Master's +1 ("until
your next turn, creatures can't attack you or planeswalkers you control unless their controller pays
2 life") and Nils, Discipline Enforcer are reached and handed back; Archangel of Tithes, Archon of
Absolution, Baird, Forbidding Spirit, Norn's Annex and Sphere of Safety follow, unreviewed.
Mangara's Equity, a deterrent that lasts, stays. Q6 "Pacify, il costo è tuo": a stun bought with
your own sacrifice still stuns — Vengeful Villagers named. Q7 "Pacify + Protection": "target
permanent phases out" reaches a creature of theirs — Unite the Coalition named; phased out for as
long as you control the card stays RemovePermanent (The Phasing of Zhalfir). Q8 "Come il phasing:
Pacify+Protection": a flicker of any creature to the next end step at instant speed takes it out of
the fight — Twining Twins' Swift Spiral named; Parting Gust, Getaway Glamer, Astral Drift, Blizzard
Strix, Hide on the Ceiling and Touch the Spirit Realm reached and handed back; Turn to Mist, Long
Road Home, Otherworldly Journey, Astral Slide, Mistmeadow Witch, Roon, Angel of Condemnation,
Voyager Staff, Conciliator's Duelist, Vizier of Deferment and Wiccan follow. Out: the card's own
attack (Phelia, Galepowder Mage, Identity Thief) and, ruled the same day ("Fuori, come Phelia"),
"whenever this creature becomes tapped", which on its own taps only by attacking (Mistmeadow
Vanisher, untagged); a sorcery (Voidwalk, Explosive Getaway); a creature's own ETB without flash
(Flickerwisp, Glimmerpoint Stag); an enchantment of yours entering (Skybind, as Rimefur Reindeer's
tap); your own (Koya, Abuelo). Q9 "Base 0-2 istantanea = Pacify": a base power and toughness of 0 to
2 until end of turn, at instant speed — Obscura Confluence named; Turn to Frog, Snakeform, Diminish
and Perfected Theory follow (Perfected Theory loses Buff by B2 of 2026-09-25, its pump no longer the
whole card); Warkite Marauder's attack trigger loses the tag, and Storvald's trigger, Eccentric
Apprentice's beginning of combat and Hostile Takeover, a sorcery, stay out.

Read the same day: the card's OWN small base is not this tag (Skinshifter's "this creature becomes a
Plant with base power and toughness 0/8", unreviewed). Measured and rejected: "can't attack you or
planeswalkers you control" without "unless", 0 of 5 reviewed (Vow of Torment's Aura on your own
creature, Combat Calligrapher's Inklings, Eriette of the Charmed Apple, Promise of Loyalty, Unstable
Glyphbridge); Spectral Grasp and Sandwurm Convergence, unreviewed, say it of somebody else's
creatures and are left unproposed (the first overturned the next day, below).

Ruled 2026-11-25 ("Solo Spectral Grasp"): an AURA that says "Enchanted creature can't attack you or
planeswalkers you control." at the start of its line, with no pump in front, is a lock that lasts,
the twin of Fealty to the Realm's "can't attack you." (Pacify by hand). Spectral Grasp, unreviewed,
is the one card it moves; the Vows' "gets +2/+2, has …, and can't attack you" stay Buff. The group
form stays out: Sandwurm Convergence's "Creatures with flying can't attack you or planeswalkers you
control." is Tokens alone, though Elephant Grass's "Black creatures can't attack you." is Pacify by
hand.

RULED 2026-11-28 on Zhalfirin Decoy (Q13 of the 11-27/28 sitting: "Le creature entrano per la
maggior parte dei casi a velocità sorcery quindi non funzionano come Pacify"): a bare tap that in
practice comes only on YOUR turn is the stop at sorcery speed of 2026-10-27, a trick for your own
attack. Zhalfirin Decoy's "{T}: Tap target creature. Activate only if you had a creature enter the
battlefield under your control this turn", untagged by hand, is named and stays without the tag;
it is the one reviewed card written so. Read the same day, all unreviewed and losing the proposal:
a creature of yours entering as the trigger (Court Street Denizen's "another white creature",
Binding Mummy's "another Zombie") and your own upkeep (Harrier Griffin, as Piercing Rays'
forecast). Asked the same day and ruled "Fuori, come gli altri": an ARTIFACT of yours entering
(Lumengrid Sentinel, unreviewed), beside the land (Makindi Ox) and the enchantment (Rimefur
Reindeer) already out. A lock on the line still keeps the tag at any speed (Guardian of Tazeem's
Island, Junk Winder). "Activate only as a sorcery" has no bare tap in the store: Zygon Infiltrator,
Constrictor Sage and Cryotheory Adept each stun, and keep the tag. A condition that does not tie
the tap to your turn stays in (Celestial Enforcer's flier, Kelpie Guide's eight lands, Sinew
Dancer's poison).

Read the same day: "can't become untapped" is "doesn't untap" (Frozen in Ice, Pacify by hand and
never proposed; the Auras that keep their creature tapped are 26 of 28 tagged). Blossombind,
unreviewed, gains the proposal.

RULED 2026-12-06 (Q1 of that sitting, "Regole scritte"): the SOURCE-FIRST prevention to the player
alone is the prevention to you of 2026-09-22 written the other way round, and the same reading
holds — "The next time a source of your choice would deal damage to you this turn, prevent that
damage" on a permanent that repeats it is this tag alone, not Protection; from a spell, once, it
is a Fog (2026-10-13). Rune of Protection x7 (untagged) and Cho-Arrim Alchemist (Protection) were
named; the Circles of Protection x7, Greater Realm of Preservation, Bone Mask, Pentagram of the
Ages, Prismatic Circle, Righteous Aura and Seasoned Tactician, Protection by hand, were reached
and handed back, and so was Forcefield ("an unblocked creature of your choice would deal combat
damage to you this turn, prevent all but 1", 2026-12-07). Circle of Solace, Haazda Shield Mate,
Rhystic Circle and Story Circle, unreviewed, follow. Out: "this creature would deal damage to
you" is Mercenaries' own damage, and Nine Lives' "If a source would deal damage to you" was ruled
out by name on 2026-12-07 ("solo Forcefield").

Ruled the same night (Q3, "Nessun Pacify"): a tap on a CREATURE SPELL you cast is a stop at
sorcery speed, because a creature is cast at sorcery speed — the one exception to the cast trigger
of 2026-11-24 (Devoted Grafkeeper). Onslaught ("Whenever you cast a creature spell, tap target
creature") is named and stays untagged; no unreviewed card says it. A creature cast "during an
opponent's turn" keeps the tag (Breath of the Sleepless). And Crosswinds' "-2/-0" was untagged by
name (Q9): under -5 a shrink until end of turn stays a trick (2026-11-12).

Read the same night, one reviewed card each unless counted. In, Pacify by hand and never proposed:
a target creature that "can't attack this turn" is a stop at instant speed (Change of Heart; Netter
en-Dal and Martyred Rusalka, unreviewed, follow — the mass "Creatures can't attack this turn" stays
out, Festival); an Aura that returns its creature to the hand after every attack (Contempt); a
target creature that becomes an enchantment and loses all abilities (Soul Sculptor, One with the
Stars from an activation); and a mass tap of all PERMANENTS (Turnabout's chosen type, an instant,
2 of 2 with Dovin, Architect of Law). Out, untagged by hand and proposed until then: a tap of UP TO
TWO on the card's own attack (Cho-Arrim Bruiser); "this creature can't attack or block IF …", the
card's own price like "unless" (Wirecat, 0 of 5 reviewed); and damage prevented from a target
instant or sorcery SPELL, which is no creature (Hidden Retreat, Protection alone).

Read 2026-12-12, the readings of the 12-09/10 sitting, one card each unless counted, Pacify by hand
and never proposed. Invulnerability's BUYBACK makes the prevention to you of 2026-12-06 one that
repeats, so it is no Fog: the Fog guard skips a spell with a Buyback line (the only buyback spell in
the store that prevents damage to you; Constant Mists prevents everybody's combat damage and
Anoint's is aimed at a creature). Web of Inertia's "If the player doesn't, creatures they control
can't attack you this turn", asked every opponent's turn by a permanent, is a lock that lasts like
Propaganda's tax and not Festival's one-shot mass form. Whipgrass Entangler's "target creature gains
'This creature can't attack or block unless its controller pays {1} for each Cleric'" names the
victim in its quote, so the "this creature" is not the card's own price (Cowed by Wisdom and
Oppressive Rays are Auras and say "enchanted creature").

Vetoes of the same day, untagged by hand and proposed until then. Elite Interceptor's "You may tap
or untap target creature" is the text of its prepared SORCERY half, a stop at sorcery speed: the
tap-or-untap family is 5 tagged of 6 reviewed (Puppet Strings, Chain Stasis, Granite Witness, Tidal
Bore, Tolarian Kraken) and the sixth is this card, read only for a card whose back is a Sorcery and
that says "prepared" (a plain sorcery's twiddle, Hidden Strings, unreviewed, is not asked). Angel's
Trumpet's "At the beginning of each player's end step, tap all untapped creatures that player
controls that didn't attack this turn" (Burn alone; Pacify removed on 2026-12-09) taps at the end
step, which stops nobody, and charges a price for not attacking: the mass tap does not read it.
Measured: Pacify 541 reviewed tagged, found 538 to 541, false positives 2 to none, misses 3 to none;
no unreviewed card moved.

Answered 2026-12-12 (Q2): Orim's Chant, kicked "creatures can't attack this turn", is NO Pacify,
consistent with Festival and with the paragraph of 2026-12-06 above (only a TARGET creature that
can't attack this turn is read). Both are untagged by hand and the code does not propose either.
