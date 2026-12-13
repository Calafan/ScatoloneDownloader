# Protection

Canonical record of the rulings for `CardEffect.Protection`. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs).

**Definition, 2026-11-10** ("Scudo pronto"): a PERMANENT that is not the card itself survives an
answer because the card gives it a shield — a keyword (hexproof, indestructible, protection, shroud,
ward), damage prevented or redirected, regeneration, a return from death, a shield counter, a
blink, an unsummon or a phasing of your own — choosing WHO at a moment of yours (an instant, flash,
an activated ability, a trigger on being targeted), or covering ALWAYS a group of your permanents
with no condition. Mother of Runes is the card. Out as consequences, not exceptions: a shield on
itself; on the player alone; on a SPELL, which is no permanent ("can't be countered"); a recipient
chosen at SORCERY SPEED (an Aura or an Equipment on its creature, an enters trigger without flash,
"Activate only as a sorcery"); an area with a CONDITION; a fog, which stops a combat and saves no
permanent from a threat (CardEffect.cs); damage a creature DEALS (Pacify); a toughness-only bonus
(Buff); a shield on what the card itself destroys. Kept as exceptions with their reasons, ruled
below: one TRIBE or TOKENS (the Buff reading of 2026-09-21, as in Reanimate and Burn), and
protection from a creature TYPE over the area (2026-10-25, the same tribe seen from the other
side). It held on 296 of the 297 reviewed cards tagged by hand (FN Become Anonymous) with one
proposed wrongly (FP Ellie, Vengeful Hunter), both readings below; the two answers of the same day
moved two more, both named (Q1, Q2; Yarus, given the tag in Q2, lost it again that evening).

The rulings below are the history; each one is consistent with the definition or kept as an
exception with its reason.

keep something alive, for somebody other than the card itself.

TWO vocabularies, ruled equal on 2026-09-15: the keyword shield GRANTED to something else (Mother of
Runes, Mystic Veil), and DAMAGE PREVENTION aimed at something else (Circle of Protection, Healing
Salve, Orim). They do the same job — you hold them up and something survives — and the hand-tagged
cards split 47 to 44 between them. Both clear the same gate: deployable in RESPONSE (an instant,
flash, or an activated ability), so a bogle born with hexproof and a static Bubble Matrix are out;
"This spell can't be countered" is the same self-shield written for the stack. Three shapes of
prevention are deliberately excluded: a shield the card puts on ITSELF, a fog (it names no
recipient), and preventing what a creature DEALS, which neutralises it and is Pacify — Maze of Ith
and Gaseous Form are tagged that way.

Regeneration was kept out on 2026-09-05 ("regenerate target" cost 12 wrong for 4 right) — OVERTURNED
2026-09-28.

Decided 2026-09-05, widened 2026-09-15.

Three rulings on 2026-09-28, the questions left open since 09-11, all "sì": REGENERATING somebody
else is this tag (Death Ward, Village Elder, Life Matrix's granted one; a tribe's is not, Baron
Sengir; an Aura's "regenerate enchanted creature" was read in too, and taken out again on
2026-09-29, below); a BLINK that saves is (your own exiled and returned — Salvation Swan, Safe
Haven; anybody's until the next end step — Getaway Glamer, Parting Gust; your own airbent when
targeted — Monk Gyatso; your own returned to HAND in response — Ambrosia Whiteheart, Sunpearl Kirin
— taken out and put back on 2026-09-29, below), but a return paid as a COST is not (Familiar's
Ruse); and a SHIELD COUNTER is (Protection Magic).

Read the same day because the hand tags already had them: a creature handed a RETURN FROM DEATH
(Presumed Dead), damage REDIRECTED away from a creature (Blood of the Martyr, Reflect Damage,
Martyrdom), UMBRA ARMOR cast with flash (Dog Umbra, not Lion Umbra), an ARTIFACT phased out (Vision
Charm), and four prevention wordings (Remedy's "dealt THIS TURN to", Gatta and Luzzu's passive,
Shadowbane's "you and/or creatures", Fleeting Flight's "dealt to IT" after a target).

The GATE is asked of the LINE the shield sits on since the same day: an unrelated activation used to
vouch for a static shield (Flickering Ward, Paladin's Arms, Cathedral Acolyte, all untagged), and a
card cast "as though it had flash" (Mystic Veil, Ward of Lights), turned FACE UP (Essence of
Antiquity), CYCLED (Agonasaur Rex) or triggered by BECOMING THE TARGET counts as held up. A shield
for ONE TRIBE or for TOKENS is not this (Basri's Cats, Ainok Strike Leader's tokens — 0 of 4 tagged,
the Buff reading of 2026-09-21), nor is one being TAKEN AWAY (Nowhere to Run, Spectacular Pileup — 0
of 5; and Rebel Salvo's singular "loses indestructible", 2026-09-29).

Ruled 2026-09-29: a save you can trigger at instant speed counts ("si possono usare instant quindi
contano") — Kykar's blink under "whenever you cast a noncreature spell", read with the modal bullet
it introduces, and Phelia's, which has flash and writes the clock first ("at the beginning of the
next end step, return that card"); Another Round, a sorcery, was a slip, and so were Final
Showdown's missing tag and Angus Mackenzie's fog. The same day "IT" opening a sentence after "this
creature" was read as the card itself (Pristine Skywise, Seasoned Hallowblade), and so is "HE" or
"SHE" anywhere (Miles Morales's back face).

A STATIC shield over an AREA is this tag, ruled 2026-09-29 ("le protezioni statiche ad area …
mettiamole Protection, quelle condizionate no"): a group of your permanents named by card type or
colour (Restricted Office, The Walls of Ba Sing Se, Righteous War, Shalai), a targeting ban on
everybody (Dense Foliage), static prevention for creatures (Inner Sanctum, Crystal Barricade, Bubble
Matrix — which a test had pinned as NOT this since 09-05), and damage to you and your permanents
redirected to one creature (Ancient Adamantoise). Not an Aura's or an Equipment's single creature
unless it can be held up (0 of 18 tagged), not a creature TYPE (Riders of Gavony), and not a
CONDITION — counters, tapped or untapped, during your turn, as long as (Innkeeper's Talent,
Cathedral Acolyte, Saryth, The Seriema). The four single cases the same day were slips: Subdue,
Fatal Fissure, Reverse Polarity, Raiding Party. A shield for the PLAYER ALONE — "you have protection
from each of your opponents" (Absolute Virtue, whose hand tag was corrected), "you gain hexproof"
(Blossoming Calm), "you gain shroud"

(Gilded Light) — is neither this tag nor Pacify, ruled 2026-09-29 ("nessuno dei due"); "you AND
permanents you control" still shields the permanents (Veil of Summer), and phasing out every
permanent you control is an area shield (Teferi's Protection, Perch Protection).

Prevention of damage to the player alone stays Pacify, per the 2026-09-22 ruling, when a permanent
prevents it again and again; one cast once, from a spell, is a Fog and neither tag (Pacify.md,
ruled 2026-10-13).

A BLINK behind an activation limited to SORCERY SPEED saves nothing, corrected 2026-09-29
(Lilysplash Mentor): a blink dodges only what is already on the stack. A shield that lasts the turn
still counts at sorcery speed, which is why Endurance Bobblehead's indestructible "until end of
turn" was ruled this tag by name on 2026-09-25 — OVERTURNED 2026-11-10 (Q1, below). A shield an AURA
or an EQUIPMENT gives the creature it is ON is not this tag even behind a cost you can pay in
response, ruled 2026-09-29 on the regeneration Auras ("non è instant e non è ad area" — Carapace,
Thrull Retainer, The Brute, Regeneration): the Aura went on at sorcery speed.

A FLASH Aura still answers (Fae Flight, Serpent Skin), and so does an ability the Aura hands its
creature in quotes or aims at a target (Samite Blessing, Healer's Headdress, Floating Shield).

An UNSUMMON of your own was taken out the same day on Dour Port-Mage ("Unsummon su se stessi non è
protection, Airbend sì perché costa poco rigiocarlo") and PUT BACK that evening — "una creatura
flash che entra e rimbalza qualcosa di tuo conta protection -> anche Dour Port-Mage può tornare
Protection" — for every instant-speed form: a flash creature's enters trigger (Ambrosia Whiteheart,
Sunpearl Kirin, Whitemane Lion), a disguise turned face up (Forum Familiar), an activation (Dour
Port-Mage, Vedalken Mastermind) and the instant itself (Narrow Escape). The human had already put
Protection back on the three cards the first ruling handed back. It is still not Bounce, because it
answers nobody. Nor is a shield on a creature the same card DESTROYS at the next end step, ruled the
same day on Glyph of Destruction ("il muro viene distrutto alla fine, non è una protezione"): it
buys one combat and the creature is gone, so nothing is saved ("destroy or sacrifice it at the
beginning of the next end step" is on 15 reviewed cards, none of them this tag). Kithkin Armor,
whose prevention is the Aura's own for its creature, is not this tag either (confirmed the same
day).

Read again 2026-10-14, the plan's gaps: your own permanents phased out BY CHOICE ("any number of
target … you control", Clever Concealment, Gallifrey Falls // No More; Ripples of Potential's "those
permanents"), but not your lands alone (Taniwha); a BACKUP creature's hexproof handed on with flash
(Saiba Cryptomancer); what died THIS TURN returned from your graveyard when it can be held up
(Samwise the Stouthearted, Gerrard's Hourglass Pendant — not Moira's combat trigger nor Lobelia's
opponent's graveyard); a blink of "artifact, creature, or enchantment you control" (Scrollshift); an
activation cost up to 60 characters long (Arwen, Mortal Queen, which also reached Delif's Cube's
regeneration and Seasoned Tactician's Circle of Protection, 9 to 1 and 13 to 1, both handed back);
and a tribe's creature spell entering with hexproof is a tribe's shield (Jade Orb of Dragonkind).
Measured: Protection F1 97.9 to 99.5 before the store pass.

Read 2026-10-16: "all abilities" lost names no beneficiary (Monument to Perfection).

Read 2026-10-24, each under a ruling above: a granted return from death that also comes back from
EXILE and goes to the HAND (Ashnod's Intervention); a MORPH Aura attached as it is turned face up,
which lands like a flash Aura (Gift of Doom); a blink whose return opens a d20 TABLE (Lae'zel's
Acrobatics); an exile its CONTROLLER may accept, marked with a counter and brought back by a second
activation the way Safe Haven's is (Livio, Oathsworn Sentinel); target creatures phased out in the
PLURAL and a target PERMANENT phased out (March of Swirling Mist, Unite the Coalition), but not one
that "can't phase in" for as long as something holds it (The Pandorica, The Phasing of Zhalfir);
WARD written out over you and your permanents (Parnesse, the Subtle Brush). Out: "IT" after an
activation cost that names a land you control is still the card (Trench Behemoth), and a TRIBE's
prevention is a tribe's shield (Rescue Retriever, Goldbug — 0 of 2 tagged).

Ruled 2026-10-25, on the three cards those readings left wrong and one more: protection from a
creature TYPE over the area is not this tag (Gor Muldrak's "You and permanents you control have
protection from Salamanders", like Lord of the Nazgûl's Ring-bearers and Haytham Kenway's Assassins,
0 of 3 tagged); a condition the card makes TRUE ITSELF as it enters is no condition (Dawnglade
Regent makes you the monarch, so its hexproof over your permanents is static, and the initiative
reads the same way); a death TRIGGER that returns your creature is no save (Magnanimous Magistrate,
untagged by hand like Valkyrie's Call and Yarus) — OVERTURNED 2026-11-10 for an area with no
condition (Q2, below; Magistrate stays out on its condition), while a return HELD UP for one
creature that dies this turn is (Cryptek, tagged by hand; Reincarnation, which returns another card,
stays out). Gift of Doom and Livio, Oathsworn Sentinel keep the tag ("una specie di Protection"),
Rescue Retriever stays out, and March of Swirling Mist gains Pacify beside it (Pacify.md). Measured
with the readings of 2026-10-24: Protection 12 wrong to none, F1 97.6 to 100.

Read 2026-10-30: a keyword granted beside the return from death ("gains lifelink and "When this
creature dies, return it to the battlefield…"", Return to Action; 6 of 7, the seventh Perigee
Beckoner's on an enters trigger). Its +1/+0 stays Buff, the lifelink being more than the shield's
rider (Buff.md).

Read 2026-11-05: "IT phases out" in the sentence AFTER a target creature, Slip Out the Back's "Put a
+1/+1 counter on target creature. It phases out." (Protection alone by hand, 1 of 1 in the store).
Read for this tag only, as the plural is: nobody puts a counter on a creature to take it out of the
game, so it is yours. The "until" and "can't phase in" guards are the same, so The Moment's "It
phases out until The Moment leaves" and The Pandorica stay out. The counter is the shield's rider
and not a Buff of its own, because Protection is already on the card.

Read 2026-11-05: target creatures phased out by CHOICE when they are one of several types, Spectral
Adversary's "up to that many other target artifacts, creatures, and/or enchantments phase out"
(Pacify and Protection by hand, with March of Swirling Mist), and when the phasing is an option of
the sentence after the targets, Change of Plans' "Each of X target creatures you control connive.
You may have any number of them phase out" (Filter and Protection by hand, 1 of 1).

Read 2026-11-05: "exile any number of target creatures AND/OR planeswalkers you control" with a
return at the end step, Semester's End (Protection alone by hand): your own blink, which the
"you control" in the type list now shows (no Removal, no answer to anybody).

Read 2026-11-05: a creature or artifact exiled and BROUGHT STRAIGHT BACK, whoever's it is, at
instant speed ("Exile target artifact or creature, then return it to the battlefield under its
owner's control with a +1/+1 counter on it", Planar Incision, Protection alone by hand), the save of
Twining Twins and Parting Gust without the end-step wait: the blink of anybody's of 2026-09-28.
1 reviewed card of this wording is tagged and 1 is not: Eldrazi Confluence's blink is one mode of
three on a card tagged Tokens and Removal on 2026-09-12, and is reached by the same reading
(+Protection, handed back). Proposed with it, unreviewed:
Eldrazi Displacer, Flicker of Fate (which loses its Removal, 2026-10-14: a blink is no answer) and
Spaceshift; Flicker, Hallowed Respite and The Mighty Thor, Jane Foster stay out, being sorceries or
loyalty abilities.

Read 2026-11-05: a self-shield that ENDS its sentence, Guardian Naga's "During your turn, prevent
all damage that would be dealt to this creature." (Disenchant alone by hand): 0 of 5 reviewed cards
written so carry the tag. Glittering Lion and Glittering Lynx, unreviewed with Protection in the
store, lose that old proposal with it.

RULED 2026-11-05 ("Solo Buff"): a toughness-only bonus is Buff and not this tag, flash or not.
Paladin's Shield (flash, attaches to a creature you control as it enters, +0/+2) is named: its hand
tags become Buff alone, as Great Defender's instant +0/+X already is.

RULED 2026-11-10, Q1 ("Bobblehead -Protection"): a shield whose recipient is chosen at SORCERY
SPEED answers nothing, whatever the shield is. Endurance Bobblehead ("Up to X target creatures you
control get +1/+0 and gain indestructible until end of turn … Activate only as a sorcery") is named
and keeps Ramp and Buff, like Last Night Together, a sorcery whose indestructible until end of turn
is Buff alone; the blink of Lilysplash Mentor was already out for the same reason. Unreviewed, lost
with it: Burdened Stoneback, and Daring Fiendbonder's indestructible counter. Prevention at sorcery
speed is on no card. Fated Clash keeps the tag: it is cast "as though it had flash" in combat.

RULED 2026-11-10, Q2 ("ci sta e così rimuoviamo eccezioni alla regola"): a RETURN FROM DEATH over
an area of your creatures with no condition is the static area shield of 2026-09-29, overturning
the 2026-10-25 line on death triggers. Valkyrie's Call ("Whenever a nontoken, non-Angel creature
you control dies, return that card to the battlefield", Reanimate by hand) is named and gains the
tag. Persist or undying handed to the same area reads the same way. Reached, all unreviewed:
Avacyn, Angel of Horror; Luminous Broodmoth ("without flying" filters the area, as "non-Angel"
does); Isilu, Carrier of Twilight; Mikaeus, the Unhallowed. Ruled the same evening ("Yarus non è
protection. Yedora, Grave Gardener neanche"): only FACE-DOWN creatures is a condition — Yarus, Roar
of the Old Gods, named in Q2 and given the tag, loses it again and keeps CardAdvantage — and a
return FACE DOWN brings back something that is not the creature (Yedora's Forest land, Missy's 2/2
Cyberman). Still out, by the
definition's condition: a +1/+1 counter the creature must have (Marchesa), a budget of reprieve
counters (Magnanimous Magistrate), one tribe (Thunderbolts Conspiracy's Villains), a creature you
do not own (Edea), anybody's (Missy), the creature an Equipment is on (Resurrection Orb).

Read 2026-11-10: the TARGET of the damage the card deals is not who the grant after "and" goes to —
"Ellie deals 2 damage to target player and gains indestructible until end of turn" shields Ellie
(Burn and Sacrifice by hand, the one false positive); no Buff moved with it. Your own creature
exiled and CLOAKED back at instant speed is the blink that saves (Become Anonymous, Tokens and
Protection by hand, 1 of 1). And a spell kept from a counter is no permanent saved: "can't be
countered" left the vocabulary, 0 of 7 reviewed cards so worded tagged (Mistrise Village's held-up
"The next spell you cast this turn can't be countered", Frenzied Baloth, Rhythm of the Wild);
Vexing Shusher, Surrak Dragonclaw, Cavern of Souls and Bound // Determined, unreviewed, lose it.

RULED 2026-11-12, "Solo Protection": what died this turn brought back from your graveyard by a card
you hold up is this tag alone, never Reanimate as well (Reanimate.md, the same day; Revivify handed
back, Faith's Reward proposed). Read with it, each the one reviewed card that says it and Protection
by hand: permanent cards "in graveyards" that were put there from the battlefield this turn,
returned under their owners' control (Sudden Salvation); and "if a permanent you control would be
put into a graveyard from the battlefield this turn, exile it instead. Return it" (Cosmic
Intervention).

Read 2026-11-12: a creature or planeswalker only an opponent controls phased out saves nothing of
yours and is Pacify alone (Divine Smite); Sapphire Charm's mode loses Protection and is handed back
(see Pacify.md).

Read 2026-11-12: a flash creature that exiles another creature you control "until this creature
leaves the battlefield" holds it out of harm's way (Phantom Steed, Tokens and Protection by hand;
Mardu Siegebreaker, the same entry at sorcery speed, stays untagged).

Ruled 2026-11-24, Protection by hand and never proposed: a shield CHOSEN and handed to your
creatures from an ability you hold up (Linvala, Shield of Sea Gate's "Sacrifice Linvala: Choose
hexproof or indestructible. Creatures you control gain that ability", 1 of 1: the keyword and its
beneficiary sit in two sentences); an Aura with FLASH that brings its creature back when it dies
(Minion's Return, Reanimate and Protection by hand), where the same Aura at sorcery speed stays
Reanimate alone (False Demise, Necrogen Communion, Unholy Indenture) and a return under its OWNER's
control is not read (Fungal Fortitude, Ferocity of the Hunt; Changing Loyalty, flash, "under your
control", unreviewed, follows); and a TAX on the spells that target a group of your permanents,
ward by another name (Callaphe, Beloved of the Sea's "Creatures and enchantments you control have
'Spells your opponents cast that target this permanent cost {1} more to cast'"; Jubilant Skybonder,
flyers only, unreviewed, follows). A tax on spells aimed at ONE creature, itself, is a price and
stays out (Charix, Boreal Elemental, Pursued Whale, 0 of 3 reviewed tagged), and so does one on
"one or more commanders" (Esior, Wardwing Familiar: a cube has no commander). Parnesse, the Subtle
Brush was already Protection.

Ruled 2026-11-24 (Q7, Bronzehide Lion): "La protezione ci sarà ma solo su quella specifica creatura.
Una carta che si protegge da sola non è Protection". A shield on the HOST of an Aura is fixed at the
attachment and not chosen in response, like Regeneration, The Brute, Nurturing Licid, Flickering Ward
and Paladin's Arms, and that holds for a creature that comes back as an Aura enchantment: "It's an
Aura enchantment with enchant creature you control and '{G}{W}: Enchanted creature gains
indestructible'" is read as the Aura it says it is, and the creature's own first line shields only
itself. No other card words it so, so no unreviewed card moves. Minion's Return stays Protection by
its flash.

Ruled 2026-11-24 (Q4, Alchemist's Retrieval): "Due modi, + Protection": no change, Bounce cleaved
and Protection printed (the tests of 2026-11-08 pin both). A prevention for "you and creatures you
control" is not Pacify (Blessed Sanctuary, see Pacify.md) and not Protection either, being static.

Read 2026-11-29, two readings of the 11-27/28 sitting. "IT" opening a sentence after one that
names the card by its NAME is the card, as after "this creature" (09-29): Silvar, Devourer of the
Free's "Sacrifice a Human: Put a +1/+1 counter on Silvar. It gains indestructible until end of
turn" is untagged by hand, and so is every sacrifice-fed self-shield (0 of 10 reviewed). And your
own unsummoned at instant speed (the 09-29 evening ruling) may name its type as a PAIR: Rescue,
Pepper Potts's flash "return up to one other target artifact or creature you control" (Protection
by hand; 6 of 6 reviewed flash creatures returning your own creature or artifact are tagged), and
two unreviewed cards follow, Fleetfoot Panther's flash "a green or white creature you control"
(the shape of Whitemane Lion's) and Escape Routes's activated "target white or black creature you
control" (the shape of Vedalken Mastermind's).

Read 2026-11-29 (R5, R6; 2 of 2 reviewed tagged): a NUMBER before "target" is the same instant
blink of your own as Semester's End and Planar Incision (11-05), returned at the next end step
(Temporal Tribulation's "Exile two target permanents you control") or on the spot (Lake-town
Mariners' Gone Fishing, "Exile two target creatures and/or lands you control, then return them").
Ghostly Flicker follows, unreviewed.

RULED 2026-12-06 ("Regole scritte", Q1 of that sitting): the SOURCE-FIRST prevention to the player
alone — "The next time a source of your choice would deal damage to you this turn, prevent that
damage" — follows the 2026-09-22 ruling above and is NOT this tag, overturning the Circle of
Protection reading of 2026-09-15: on a permanent that does it again and again it is Pacify alone,
and from a spell, once, a Fog with neither tag. Rune of Protection x7 and Cho-Arrim Alchemist were
named; the Circles of Protection x7, Greater Realm of Preservation, Bone Mask, Pentagram of the
Ages, Prismatic Circle, Righteous Aura and Seasoned Tactician were reached and handed back with
Pacify, and Reverse Damage, Invulnerability and New Way Forward without Protection (New Way
Forward keeps its CardAdvantage). Forcefield's "unblocked creature of your choice" is the same
shape. The code no longer proposes it here: Circle of Solace, Haazda Shield Mate, Rhystic Circle and
Story Circle move to Pacify among the unreviewed, Deflecting Palm and Intervention Pact lose the
tag. A prevention for "you and/or creatures you control" (Shadowbane) or for a creature (Samite
Blessing) stays.

Read 2026-12-08, the readings of the 2026-12-06 sitting (R8-R11), each Protection by hand that day
and never proposed. ALL creatures given a shield with no condition are the area of 2026-09-29 with
yours among them, as Dense Foliage's targeting ban is: Absolute Grace's "All creatures have
protection from black" and Absolute Law's red (4 of 4 reviewed cards that shield all creatures are
tagged, with Smoke Bomb and Everybody Lives!). A prevention that names NO recipient covers yours too:
Penance's "The next time a black or red source of your choice would deal damage this turn, prevent
that damage" (to you alone it is Pacify, Q1 above; Desperate Gambit's source of your own, a
drawback, stays out), and Hidden Retreat's "Prevent all damage that would be dealt by target
instant or sorcery spell this turn", a spell being no creature neutralised. Both are held up behind
"Put a card from your hand on top of your library:", an activation cost that selects nothing, so no
Filter (Leashling, unreviewed, loses it). Your own unsummoned at instant speed (the 09-29 evening
ruling) may be ANY NUMBER of them (Scapegoat), this creature WITH one (Wizard Mentor's "{T}: Return
this creature and target creature you control to their owner's hand"), or the one EACH PLAYER
returns (Curfew); Snow Hound, the same activation as Wizard Mentor's, untagged on 2026-09-05 before
that ruling, is reached and handed back. A PERMANENT each player returns is not read (Words of
Wind, unreviewed). Every creature returned to its OWNER from death is the area of everybody again
(Lifeline, whose "if another creature is on the battlefield" is read by name); Missy takes
anybody's under YOUR control and face down, and stays out. Damage to your creature dealt to ANOTHER
TARGET creature is the redirection of 2026-09-28 (Kor Chant). Unreviewed, they reach Pilgrim of
Justice and Pilgrim of Virtue, Kor Dirge, Razia, Boros Archangel, Carom (anybody's creature) and
Sivvi's Valor ("is dealt to you instead", Blood of the Martyr's save in the other word order); not
the en-Kor's "dealt to this creature", a self-shield (0 of 5 reviewed tagged). Curfew's Bounce and
Kor Chant's Removal, by hand the same day, wait for the sessions of their tags. Measured: Protection
369 of 378 found with none wrong, to 378 of 378 with one false positive, Snow Hound, before the
hand-back; exact matches 16224 to 16230.

Read 2026-12-12, the readings of the 12-09/10 sitting, Protection by hand and never proposed, each
the one reviewed card that says it. A prevention of the damage of a SOURCE or a COLOUR you choose,
said with the damage first, names no recipient and covers yours (Prismatic Strands' "Prevent all
damage that sources of the color of your choice would deal this turn", Rith's Charm's mode "Prevent
all damage a source of your choice would deal this turn"; Penance's ruling of 2026-12-08), and not
"to you" after the verb, which is the player alone. Unreviewed, it reaches Pay No Heed and Prahv,
Spires of Order, both held up; not Burrenton Forge-Tender's "a red source". The creatures you OWN
chosen as targets and returned to your hand, at instant speed, are the unsummon of your own of
2026-09-29 (The Eagles Are Coming!, with its Tokens). What each player returns from their own
graveyard that was put there from the battlefield this turn, on an instant, is the save after the
fact of 2026-11-12 (Second Sunrise): the broad "put there from the battlefield this turn" is 9
tagged and 6 untagged reviewed, the six an exile, lands or a Reanimate from death (Cry of the
Carnarium, Lobelia Sackville-Baggins, Activated Sleeper, Moira, Gerrard, Wreck Hunter), so only
"each player returns" is read. A creature that dies and comes back to the HAND for mana, "you may
pay {1}{W}. If you do, return that card to your hand", is the return from death over an area with no
condition of 2026-11-10 (Sigil of the New Dawn): the payment is a price and no condition. Enduring
Renewal says it with no payment and no tag (reviewed 2026-09-04, before that ruling) and is not
read; Decaying Soil's gives the line to the card only "as long as" seven cards are in the graveyard,
a condition.

Curfew, "Each player returns a creature they control to its owner's hand", is Bounce as well (Bounce
and Protection by hand since 2026-12-06): Protection was already read, and the Bounce rule now reads
this one wording (Bounce.md). Measured: Protection 434 reviewed tagged, found 429 to 434, misses 5
to none, no false positive; exact tag-set matches 18502 to 18513 with the Pacify readings and the
Bounce one.

Answered 2026-12-12 (Q5, "Le aure che non sono flash non sono protection. Solo buff al massimo. La
protection e' ad area o instant"): it confirms the definition above (a recipient chosen at SORCERY
SPEED is out) and is not a new rule, so no code changed. Shade's Form (no flash: Buff and Reanimate
by hand, no Protection) is not proposed Protection, and Changing Loyalty (flash: Protection and
Reanimate by hand) is proposed Protection, as Minion's Return was on 2026-11-24. The Auras without
flash that keep the tag do so by an ability they hand their creature, held up at instant speed
(Samite Blessing and Floating Shield, 2026-09-29), or by a morph that lands like a flash Aura (Gift
of Doom, 2026-10-24).

Confirmed 2026-12-13 (Q5): protection held up at instant speed, by an ability the Aura hands out or
by a morph, is "ad area o instant". Samite Blessing, Hot Springs and Gift of Doom keep the tag, and
Floating Shield and Flowering Field (unreviewed) keep the proposal. No tag moved.

Ruled 2026-12-13 (Q4, "Enduring Renewal +Protection"): a creature that dies and comes back to the
hand is Sigil of the New Dawn's shield with or without the payment. Enduring Renewal's "Whenever a
creature is put into your graveyard from the battlefield, return it to your hand" (untagged 09-04,
before the area ruling of 2026-11-10) is Protection by name, and the code reads it beside the Sigil
(2 of 2 reviewed). The same day, asked as its pair ("Sì, +Protection"): Liesa, Forgotten
Archangel's "Whenever another nontoken creature you control dies, return that card to its owner's
hand at the beginning of the next end step" (untagged 11-13) is the same shield returned at the end
step, Protection by name and read; 3 of 3 reviewed, no unreviewed card says it. Koll's "if it was
enchanted or equipped", Rienne's multicolored creature and Ares' attacking creature are conditions
and stay out, as the ruling of 2026-11-10 says.
