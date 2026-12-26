# Protection

The rulings for `CardEffect.Protection` as they stand today. The one-line tooltip shown in the
tagger is in [`EffectGlossary.cs`](../../ScatoloneDownloader/Mtg/EffectGlossary.cs). Each rule
carries the date of the decision that holds it; how it got there is in the git history of this file.

## Definition

A PERMANENT other than the card itself survives an answer because the card gives it a shield, either
to one chosen at a moment of yours (an instant, flash, an activated ability, a trigger you can set
off in response) or always, to a group of your permanents with no condition (2026-11-10). Mother of
Runes is the card. The shield is a keyword (hexproof, indestructible, protection, shroud, ward),
damage prevented or redirected, regeneration, a return from death, a shield counter, or a blink, an
unsummon or a phasing of your own. Out: a shield on the card itself; on the player alone; on a spell
("can't be countered"); a recipient chosen at sorcery speed; an area with a condition; a fog; damage
a creature DEALS, which is Pacify; a toughness-only bonus, which is Buff; a shield on what the card
itself destroys; a shield for one tribe or for tokens, read as tribes are read for Buff.

## Shields

- A KEYWORD GRANTED and DAMAGE PREVENTION aimed at something else do the same job: you hold them up
  and something survives (Mother of Runes, Mystic Veil; Healing Salve, Orim; 2026-09-15).
- REGENERATING somebody else (Death Ward, Village Elder, Life Matrix's granted one, Delif's Cube),
  the granted one beside a keyword (Run Wild), and each creature you control at once, at instant
  speed, also as a charm's mode (Wrap in Vigor, Wail of the Nim), and a SHIELD COUNTER (Protection
  Magic) (2026-09-28; 2026-12-19).
- A shield CHOSEN and then handed out, the keyword and its beneficiary in two sentences: Linvala,
  Shield of Sea Gate's "Sacrifice Linvala: Choose hexproof or indestructible. Creatures you control
  gain that ability" (2026-11-24).
- Not the shield a card gives to what it has JUST PUT onto the battlefield, which was in no danger
  (Fated Return, Reanimate alone; 2026-12-25).
- A BACKUP creature's hexproof handed on with flash (Saiba Cryptomancer; 2026-10-14).
- WARD written out over you and your permanents (Parnesse, the Subtle Brush; 2026-10-24), and a TAX
  on the spells that target a group of your permanents, ward by another name: Callaphe, Beloved of
  the Sea's "Creatures and enchantments you control have 'Spells your opponents cast that target
  this permanent cost {1} more to cast'", Jubilant Skybonder's flyers (2026-11-24). A tax on the
  spells aimed at the card itself is a price (Charix, Boreal Elemental, Pursued Whale), and one on
  "one or more commanders" is out, a cube having none (Esior, Wardwing Familiar) (2026-11-24).
- Prevention, redirection, returns from death, blinks, unsummons and phasing have their own sections
  below.

## Held up

- The gate is asked of the LINE the shield sits on: an instant, flash, an activated ability, or a
  trigger on becoming the target. An unrelated activation does not vouch for a static shield on the
  same card (Flickering Ward, Paladin's Arms, Cathedral Acolyte). A card cast "as though it had
  flash" (Mystic Veil, Ward of Lights, Fated Clash in combat), turned FACE UP (Essence of Antiquity)
  or CYCLED (Agonasaur Rex) is held up (2026-09-28).
- A TRIGGER you can set off at instant speed counts: Kykar, Zephyr Awakener's blink under "whenever
  you cast a noncreature spell", read with the modal bullet it introduces, and Phelia, Exuberant
  Shepherd's, which has flash and writes the clock first ("at the beginning of the next end step,
  return that card") (2026-09-29).
- A recipient chosen at SORCERY SPEED answers nothing, whatever the shield and however long it lasts
  (2026-11-10): Endurance Bobblehead's "Up to X target creatures you control get +1/+0 and gain
  indestructible until end of turn … Activate only as a sorcery" (Ramp and Buff), Last Night
  Together (Buff alone), Burdened Stoneback, Daring Fiendbonder's indestructible counter, Lilysplash
  Mentor's blink, an enters trigger without flash (Perigee Beckoner's return from death, Mardu
  Siegebreaker's exile). Blinks on sorceries and loyalty abilities are out (Flicker, Hallowed
  Respite, The Mighty Thor, Jane Foster; 2026-11-05).

## Auras and Equipment

- A shield an Aura or an Equipment gives the creature it is ON is fixed when it is attached, at
  sorcery speed, and stays out even behind a cost you can pay in response (2026-12-13):
  Regeneration, Carapace, Thrull Retainer, The Brute, Nurturing Licid, Flickering Ward, Paladin's
  Arms, Kithkin Armor's prevention (0 of 18 reviewed Auras and Equipment shielding their own
  creature were tagged). An Aura without flash is Buff at most (Shade's Form, Buff and Reanimate). A
  creature that comes back as an Aura reads as the Aura it says it is, and its own first line
  shields only itself (Bronzehide Lion; 2026-11-24).
- An Aura with FLASH answers: Fae Flight, Serpent Skin, Dog Umbra's umbra armor (not Lion Umbra's)
  (2026-09-28), and its return from death when its creature dies, whatever control the return names
  (Minion's Return, Changing Loyalty, Fungal Fortitude, Ferocity of the Hunt; 2026-12-13). The same
  Aura at sorcery speed is Reanimate alone (False Demise, Necrogen Communion, Unholy Indenture;
  2026-11-24).
- An ability the Aura or Equipment HANDS its permanent that aims at a target is held up (Samite
  Blessing, Healer's Headdress, Floating Shield, Hot Springs, Flowering Field), and a MORPH Aura
  attached as it is turned face up lands like a flash Aura (Gift of Doom) (2026-12-13).

## Areas

- A STATIC shield over a group of your permanents with no condition (2026-09-29): a group named by
  card type or colour (Restricted Office, The Walls of Ba Sing Se, Righteous War, Shalai), a
  targeting ban on everybody (Dense Foliage), static prevention (Inner Sanctum, Crystal Barricade,
  Bubble Matrix) or damage lessened for them, "it deals that much damage minus 1 to that creature
  instead" (Lashknife Barrier; 2026-12-15), with you beside your permanents too (Blessed
  Sanctuary's "Prevent all noncombat damage that would be dealt to you and creatures you control",
  The Wanderer; 2026-12-13), damage to you and your permanents redirected to one creature (Ancient
  Adamantoise). A filter that leaves part of the group out still names an area ("non-Angel",
  "without flying"; 2026-11-10).
- ALL creatures shielded, yours among them: Absolute Grace's "All creatures have protection from
  black", Absolute Law, Smoke Bomb, Everybody Lives! (2026-12-08), and the creatures of a type
  CHOSEN as the card enters, which is no tribe (Steely Resolve's "Creatures of the chosen type have
  shroud"), nor is a planeswalker type (Deification) (2026-12-19). The damage of SPELLS lessened
  for every permanent and player, yours among them (Benevolent Unicorn; 2026-12-19).
- "You AND permanents you control" shields the permanents (Veil of Summer), and so does phasing out
  every permanent you control (Teferi's Protection, Perch Protection) (2026-09-29).
- A CONDITION puts the area out: counters, tapped or untapped, during your turn, as long as
  (Innkeeper's Talent, Cathedral Acolyte, Saryth, The Seriema; 2026-09-29). A condition the card
  makes TRUE ITSELF as it enters is none: Dawnglade Regent makes you the monarch, so its hexproof
  over your permanents is static, and the initiative reads the same way (2026-10-25).

## Prevention and redirection

- Prevention aimed at your permanents, in any wording: "dealt THIS TURN to" (Remedy), a passive one
  (Gatta and Luzzu), "you and/or creatures you control" (Shadowbane), "dealt to IT" after a target
  (Fleeting Flight) (2026-09-28), for one creature (Samite Blessing; 2026-12-06).
- A prevention that names NO RECIPIENT covers yours (2026-12-13): source first, "The next time a
  black or red source of your choice would deal damage this turn, prevent that damage" (Penance,
  Pilgrim of Justice, Pilgrim of Virtue); damage first, "Prevent all damage that sources of the
  color of your choice would deal this turn" (Prismatic Strands, Rith's Charm's mode, Pay No Heed,
  Prahv, Spires of Order), with a colour already printed too (Burrenton Forge-Tender's "a red source
  of your choice"); and the damage of a spell (Hidden Retreat's "Prevent all damage that would be
  dealt by target instant or sorcery spell this turn"). A source of your OWN is a drawback and stays
  out (Desperate Gambit; 2026-12-08).
- Prevention to the PLAYER ALONE is not this tag (2026-12-06): "The next time a source of your
  choice would deal damage to you this turn, prevent that damage" on a permanent that does it again
  and again is Pacify (the Circles of Protection, Rune of Protection, Cho-Arrim Alchemist, Seasoned
  Tactician, Greater Realm of Preservation, Bone Mask, Pentagram of the Ages, Prismatic Circle,
  Righteous Aura, Circle of Solace, Haazda Shield Mate, Rhystic Circle, Story Circle), and from a
  spell, once, a Fog with neither tag (Reverse Damage, New Way Forward, Deflecting Palm,
  Intervention Pact). Forcefield's "unblocked creature of your choice" is the same shape.
- Preventing what a creature DEALS neutralises it and is Pacify (Maze of Ith, Gaseous Form), and a
  FOG names no recipient and saves no permanent from a threat (Angus Mackenzie) (2026-09-15).
- REDIRECTION away from your creature: to you or another permanent (Blood of the Martyr, Reflect
  Damage, Martyrdom; 2026-09-28), to another target creature (Kor Chant, Kor Dirge, Razia, Boros
  Archangel, Carom, for anybody's creature; Captain's Maneuver, whose target and new recipient may
  be a creature, a planeswalker or a player; 2026-12-15), and "is dealt to you instead" (Sivvi's
  Valor) (2026-12-08), for a creature narrowed by a word too, "target legendary creature you
  control" (Vassal's Duty) or "target white creature" sent to the card (Daughter of Autumn)
  (2026-12-19). The en-Kor's "dealt to this creature" is a self-shield (0 of 5 reviewed tagged;
  2026-12-08).

## Returns from death

- A RETURN FROM DEATH handed to a creature (Presumed Dead; 2026-09-28), coming back from exile too
  and to the hand (Ashnod's Intervention; 2026-10-24), with a keyword beside it (Return to Action,
  whose +1/+0 stays Buff; 2026-10-30), or left on a target without quotes, "Choose up to one other
  target creature. When it dies this turn, return that card" (Dr. Leonard "Bones" McCoy's flash
  entry; 2026-12-23). Persist or undying handed to a TARGET is the same return (Rhys, the Evermore's
  flash entry, Cauldron of Souls; 2026-12-17); to the card itself or to a tribe it is not (Endling,
  Dusk Legion Sergeant).
- What died THIS TURN brought back from your graveyard by a card you hold up is this tag ALONE,
  never Reanimate (Samwise the Stouthearted, Gerrard's Hourglass Pendant, Revivify, Faith's Reward,
  Cryptek; 2026-11-12): permanent cards "in graveyards" put there from the battlefield this turn and
  returned under their owners' control (Sudden Salvation), "if a permanent you control would be put
  into a graveyard from the battlefield this turn, exile it instead. Return it" (Cosmic
  Intervention), and what each player returns on an instant (Second Sunrise; 2026-12-12). Out: a
  combat trigger (Moira), an opponent's graveyard (Lobelia Sackville-Baggins), another card returned
  in place of the creature (Reincarnation) (2026-10-25).
- Over an AREA of your creatures with no condition it is the static area (2026-11-10): Valkyrie's
  Call's "Whenever a nontoken, non-Angel creature you control dies, return that card to the
  battlefield" (with Reanimate), Avacyn, Angel of Horror, Luminous Broodmoth, Isilu, Carrier of
  Twilight, Mikaeus, the Unhallowed, and persist or undying handed to the area. Every creature
  returned to its owner is the area of everybody (Lifeline, whose "if another creature is on the
  battlefield" is no condition; 2026-12-08). Back to the HAND, with or without a payment (Sigil of
  the New Dawn's "you may pay {1}{W}. If you do, return that card to your hand", Enduring Renewal's
  "Whenever a creature is put into your graveyard from the battlefield, return it to your hand"),
  and at the next end step (Liesa, Forgotten Archangel) (2026-12-13). A THRESHOLD of seven cards in
  your own graveyard, "as long as", that gives the card the return is no condition (Decaying Soil;
  2026-12-13).
- A CONDITION keeps the return out (2026-12-13): only face-down creatures (Yarus, Roar of the Old
  Gods), a +1/+1 counter the creature must have (Marchesa), a budget of reprieve counters
  (Magnanimous Magistrate), one tribe (Thunderbolts Conspiracy's Villains), a creature you do not
  own (Edea), the creature an Equipment is on (Resurrection Orb), "if it was enchanted or equipped"
  (Koll), a multicolored creature (Rienne), an attacking one (Ares). A return FACE DOWN brings back
  something that is not the creature (Yedora, Grave Gardener's Forest land, Missy's 2/2 Cyberman;
  2026-11-10).

## Blinks, unsummons and phasing

- A BLINK that saves (2026-09-28): your own exiled and returned (Salvation Swan, Safe Haven,
  Scrollshift's "artifact, creature, or enchantment you control"; "target non-Pilot creature you
  control", Skycoach Conductor // All Aboard, and Restoration Angel; 2026-12-23), anybody's until
  the next end step (Getaway Glamer, Parting Gust, Twining Twins) or straight back, "Exile target
  artifact or creature, then return it" (Planar Incision, Eldrazi Confluence's mode, Eldrazi
  Displacer, Flicker of Fate, Spaceshift; 2026-11-05), the whole board by an activation, back at the
  next end step (Planar Guide, no Wipe; 2026-12-15), your own airbent when targeted (Monk Gyatso).
  Your own in the plural, "any number of target creatures and/or planeswalkers you control"
  (Semester's End; 2026-11-05), or a number of them, "Exile two target permanents you control"
  (Temporal Tribulation, Lake-town Mariners, Ghostly Flicker; 2026-11-29). A return that opens a d20
  table (Lae'zel's Acrobatics) and an exile its controller may accept, marked with a counter and
  brought back by a second activation (Livio, Oathsworn Sentinel) (2026-10-24); your own creature
  exiled and cloaked back (Become Anonymous; 2026-11-10); another creature you control exiled by a
  flash creature "until this creature leaves the battlefield" (Phantom Steed; 2026-11-12). A return
  paid as a COST is not (Familiar's Ruse; 2026-09-28). A blink answers nobody and is no Removal
  (Flicker of Fate; 2026-11-05). A blink that can only take a creature "an opponent controls" saves
  nothing of yours and is Pacify alone (Mystifying Maze; 2026-12-24).
- ANY permanent exiled at instant speed whose owner may cast it again WITHOUT PAYING saves one of
  yours at no cost, and is Bounce and this tag (Release to the Wind). Where the spell has to be paid
  for again it is Bounce alone (Soul Partition) (2026-12-25).
- One of YOURS returned to hand together with one of THEIRS, at instant speed, is Bounce and this
  tag (Aether Tradewinds, Rite of Undoing, Peel from Reality; 2026-12-24).
- An UNSUMMON of your own at instant speed (2026-09-29): a flash creature's enters trigger (Ambrosia
  Whiteheart, Sunpearl Kirin, Whitemane Lion, Fleetfoot Panther), a disguise turned face up (Forum
  Familiar), an activation (Dour Port-Mage, Vedalken Mastermind, Escape Routes), the instant itself
  (Narrow Escape); its type as a pair (Rescue, Pepper Potts's "up to one other target artifact or
  creature you control"; 2026-11-29); any number of them (Scapegoat), this creature with one (Wizard
  Mentor, Snow Hound), the one each player returns (Curfew) (2026-12-08); the creatures you OWN
  chosen as targets (The Eagles Are Coming!; 2026-12-12, Saving Grasp; 2026-12-17); all of them
  (Part the Veil; 2026-12-18); a trigger on your permanent becoming the target of an opponent's
  spell or ability (Cloud Cover; 2026-12-17). It answers nobody, so it is not Bounce;
  Curfew is Bounce as well, because the opponents return theirs (2026-12-12). A PERMANENT each
  player returns is not read (Words of Wind; 2026-12-08).
- A PHASING of your own: an artifact (Vision Charm; 2026-09-28); "any number of target … you
  control" (Clever Concealment, Gallifrey Falls // No More, Ripples of Potential's "those
  permanents"; 2026-10-14); target creatures in the plural and a target permanent (March of Swirling
  Mist, Unite the Coalition; 2026-10-24); the card itself with a creature of yours, on a flash
  entry (U.S.S. Defiant; 2026-12-17); one of several types (Spectral Adversary), an option of
  the sentence after the targets (Change of Plans' "You may have any number of them phase out"), "It
  phases out" after a target creature, which nobody does to a creature of an opponent (Slip Out the
  Back) (2026-11-05). Out: your lands alone (Taniwha; 2026-10-14); one that "can't phase in" or
  phases out "until" something leaves (The Pandorica, The Phasing of Zhalfir, The Moment;
  2026-11-05); a creature or planeswalker only an opponent controls, which is Pacify alone (Divine
  Smite, Sapphire Charm's mode; 2026-11-12).

## Whose permanent

- The card ITSELF is out: "this creature"; "IT" opening a sentence after "this creature" or after
  the card's name (Pristine Skywise, Seasoned Hallowblade, Silvar, Devourer of the Free; 0 of 10
  reviewed sacrifice-fed self-shields tagged) or after an activation cost that names a land you
  control (Trench Behemoth); "HE" or "SHE" anywhere (Miles Morales's back face) (2026-11-29); a
  self-shield that ends its sentence (Guardian Naga's "During your turn, prevent all damage that
  would be dealt to this creature.", Glittering Lion, Glittering Lynx; 2026-11-05).
- The TARGET of the damage the card deals is not who the grant after "and" goes to: "Ellie deals 2
  damage to target player and gains indestructible until end of turn" shields Ellie, Vengeful Hunter
  (2026-11-10).
- The PLAYER ALONE: "you have protection from each of your opponents" (Absolute Virtue), "you gain
  hexproof" (Blossoming Calm), "you gain shroud" (Gilded Light) are neither this tag nor Pacify
  (2026-09-29).
- ONE TRIBE or TOKENS (a type CHOSEN as the card enters is none, as for Buff): a shield for one
  (Basri's Cats, Ainok Strike Leader's tokens) or a tribe's regeneration (Baron Sengir)
  (2026-09-28); a tribe's creature spell entering with hexproof (Jade
  Orb of Dragonkind; 2026-10-14); a tribe's prevention (Rescue Retriever, Goldbug; 2026-10-24);
  protection from a creature TYPE over the area, the same tribe seen from the other side (Gor
  Muldrak's "You and permanents you control have protection from Salamanders", Lord of the Nazgûl's
  Ring-bearers, Haytham Kenway's Assassins, Riders of Gavony; 2026-10-25).
- A SPELL kept from a counter is no permanent saved: "can't be countered" is out (Mistrise Village's
  held-up "The next spell you cast this turn can't be countered", Frenzied Baloth, Rhythm of the
  Wild, Vexing Shusher, Surrak Dragonclaw, Cavern of Souls, Bound // Determined; 2026-11-10).
- A shield TAKEN AWAY names no beneficiary (Nowhere to Run, Spectacular Pileup, Rebel Salvo's "loses
  indestructible"; 2026-09-29), nor do "all abilities" lost (Monument to Perfection; 2026-10-16).

## Beside other tags

- BUFF: a toughness-only bonus is Buff alone, flash or not (Paladin's Shield, Great Defender's
  instant +0/+X; 2026-11-05); a power bonus beside the shield stays Buff (Return to Action;
  2026-10-30); a +1/+1 counter that carries a phasing is the shield's rider and no Buff of its own
  (Slip Out the Back; 2026-11-05).
- PACIFY: a phasing that can reach an opponent's creature takes time from them and saves yours, both
  tags (March of Swirling Mist, Unite the Coalition, Spectral Adversary; 2026-11-24).
- REANIMATE: beside this tag only for a return over an area or on a flash Aura (Valkyrie's Call,
  Minion's Return, Changing Loyalty); never for what died this turn (2026-11-12).
- BOUNCE: Alchemist's Retrieval is both, Bounce when cleaved and this tag as printed (2026-11-24).
- FILTER: an activation cost that selects nothing, "Put a card from your hand on top of your
  library:" (Hidden Retreat, Penance), is no Filter (2026-12-08).

## Other borders

- A shield on a creature the same card DESTROYS at the next end step buys one combat and saves
  nothing (Glyph of Destruction; "destroy or sacrifice it at the beginning of the next end step" is
  on 15 reviewed cards, none of them this tag; 2026-09-29).

## Measured and rejected

Recorded so that they are not measured again.

- The broad "put there from the battlefield this turn": 9 tagged and 6 untagged among the reviewed
  cards, the six an exile, lands or a Reanimate from death (Cry of the Carnarium, Activated Sleeper,
  Wreck Hunter among them), so only "each player returns" is read (2026-12-12).
- Narrowing the prevention to "you" alone so that "you and creatures you control" falls outside it:
  it moved five fog spells onto this tag (Eerie Interference, Safe Passage, Endure, Channel Harm,
  Divine Deflection; 2026-11-24).

## Open

- A prevention THIS TURN for you and creatures you control, cast once: Eerie Interference's "Prevent
  all damage that would be dealt to you and creatures you control this turn by creatures" is
  untagged by hand and read as a fog, with Safe Passage, Endure, Channel Harm and Divine Deflection
  unreviewed. It names its recipients, which a fog does not, and it is held up; beside the static
  area of 2026-12-13 the border needs a ruling.
