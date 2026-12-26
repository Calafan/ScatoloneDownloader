using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Fact]
    // …and the Jace it makes is a PLANESWALKER token, not a creature, so the
    // keyword must not drag Tokens along with it.
    public void Classify_EmpowerJace_IsNotTokens()
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(
            "Arcane Amphisbaena", "Creature — Snake",
            "Deathtouch\nWhen this creature enters, empower Jace 2. (Put two loyalty counters on a Jace token "
            + "you control. If you don't control one, first create a blue Jace planeswalker token with "
            + "\"[−1]: Surveil 1\" and \"[−3]: Draw a card.\")"));

        Assert.True(result.HasFlag(CardEffect.Filter));
        Assert.False(result.HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A creature body does not have to arrive as a token: the deck cares about
    // the creatures, not the wording that made them. Ruled 2026-09-15 and
    // REAFFIRMED 2026-09-19, when the hand tags were found split 21 to 14 on
    // the identical earthbend wording. None of the 21 tagged ones makes a real
    // token, so the split was an inconsistency rather than a distinction.
    [InlineData("Nature's Revolt", "Enchantment", "All lands are 2/2 creatures that are still lands.")]
    // This case was Badgermole Cub until 2026-09-24, when a CREATURE that
    // earthbends once stopped being Tokens (see the ruling test below); the
    // keyword still counts, and a sorcery is where it is pinned now.
    [InlineData("Earthbending Lesson", "Sorcery — Lesson",
        "Earthbend 4. (Target land you control becomes a 0/0 creature with haste that's still a land. Put four "
        + "+1/+1 counters on it. When it dies or is exiled, return it to the battlefield tapped.)")]
    // The animated land written without the keyword. The pattern reads the
    // "2/2" and so cannot be spelled with [\w ], which is the bug that made
    // the first realignment pass miss all five of these.
    [InlineData("Quirion Druid", "Creature — Elf Druid",
        "{G}, {T}: Target land becomes a 2/2 green creature that's still a land. (This effect lasts indefinitely.)")]
    // Four keywords that put a body on the board and never say "token" in a
    // shape the rules can read. Ruled 2026-09-19; 29 reviewed cards carry one
    // and 24 were already tagged by hand.
    [InlineData("Cryptic Coat", "Artifact — Equipment",
        "When this Equipment enters, cloak the top card of your library, then attach this Equipment to it. "
        + "(To cloak a card, put it onto the battlefield face down as a 2/2 creature with ward {2}. Turn it "
        + "face up any time for its mana cost if it's a creature card.)\n"
        + "Equipped creature gets +1/+0 and can't be blocked.\n{1}{U}: Return this Equipment to its owner's hand.")]
    [InlineData("Curator Beastie", "Creature — Beast",
        "Reach\nColorless creatures you control enter with two additional +1/+1 counters on them.\n"
        + "Whenever this creature enters or attacks, manifest dread. (Look at the top two cards of your library. "
        + "Put one onto the battlefield face down as a 2/2 creature and the other into your graveyard. Turn it "
        + "face up any time for its mana cost if it's a creature card.)")]
    // A token with a PROPER NAME, whose creature type lives only in the
    // reminder text: this never says "creature token" anywhere.
    [InlineData("Ral and the Implicit Maze", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\n"
        + "I — This Saga deals 2 damage to each creature and planeswalker your opponents control.\n"
        + "II — You may discard a card. If you do, exile the top two cards of your library. You may play them "
        + "until the end of your next turn.\n"
        + "III — Create a Spellgorger Weird token. (It's a {2}{R} 2/2 Weird creature with \"Whenever you cast a "
        + "noncreature spell, put a +1/+1 counter on Spellgorger Weird.\")")]
    // And the same sentence with the verb at the end.
    [InlineData("Stridehangar Automaton", "Artifact Creature — Construct",
        "Thopters you control get +1/+1.\n"
        + "If one or more artifact tokens would be created under your control, those tokens plus an additional "
        + "1/1 colorless Thopter artifact creature token with flying are created instead.")]
    // INCUBATE from a spell or as something enters makes a body, ruled 2026-09-29
    // ("solo da magia/ingresso"): Eyes of Gitaxias, tagged by the human, and
    // Sunfall.
    [InlineData("Eyes of Gitaxias", "Sorcery",
        "Incubate 3. (Create an Incubator token with three +1/+1 counters on it and \"{2}: Transform this "
        + "token.\" It transforms into a 0/0 Phyrexian artifact creature.)\nDraw a card.")]
    [InlineData("Sunfall", "Sorcery",
        "Exile all creatures. Incubate X, where X is the number of creatures exiled this way. (Create an "
        + "Incubator token with X +1/+1 counters on it and \"{2}: Transform this token.\" It transforms into a "
        + "0/0 Phyrexian artifact creature.)")]
    // Read 2026-10-13: a LAND or ARTIFACT that animates itself (ruled), an
    // amass printed bare, and cards put face down as 2/2s from a library.
    [InlineData("Restless Vinestalk", "Land",
        "This land enters tapped.\n{T}: Add {G} or {U}.\n{3}{G}{U}: Until end of turn, this land becomes a 5/5 "
        + "green and blue Plant creature with trample. It's still a land.\nWhenever this land attacks, up to one "
        + "other target creature has base power and toughness 3/3 until end of turn.")]
    [InlineData("Jade Statue", "Artifact",
        "{2}: This artifact becomes a 3/6 Golem artifact creature until end of combat. Activate only during "
        + "combat.")]
    [InlineData("Barad-dûr", "Legendary Land",
        "Barad-dûr enters tapped unless you control a legendary creature.\n{T}: Add {B}.\n{X}{X}{B}, {T}: Amass "
        + "Orcs X. Activate only if a creature died this turn.")]
    [InlineData("Cybership", "Artifact — Vehicle",
        "Flying\nWhenever this Vehicle deals combat damage to a player, put the top two cards of that player's "
        + "library onto the battlefield face down under your control. They're 2/2 Cyberman artifact "
        + "creatures.\nCrew 4")]
    // A copied PERMANENT spell is no body (2026-12-13, "No, come Tamiyo e Iron
    // Man"), so CopiesYourCreatureSpell does not read it.
    // Somebody else creating is blanked sentence by sentence, not for the whole
    // card: the Spirits of chapter III and the Samurai you make are yours.
    [InlineData("Oath of the Grey Host", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — You and "
        + "target opponent each create a Food token.\nII — Each opponent loses 3 life. Create a Treasure "
        + "token.\nIII — Create three tapped 1/1 white Spirit creature tokens with flying.")]
    [InlineData("Eiganjo Uprising", "Sorcery",
        "Create X 2/2 white Samurai creature tokens with vigilance. They gain menace and haste until end of "
        + "turn.\nEach opponent creates X minus one 2/2 white Samurai creature tokens with vigilance.")]
    // Land animations read wider 2026-10-15 (tagged 11 to 2): an X/X, an Aura's
    // "enchanted land is a 3/3", "It becomes" after the land is named, lands
    // becoming a copy of a creature, and a land cast face down by disguise.
    [InlineData("Jolrael, Voice of Zhalfir", "Legendary Creature — Human Druid",
        "At the beginning of combat on your turn, up to one target land you control becomes an X/X green and "
        + "blue Bird creature with flying and haste until end of turn, where X is the number of cards in your "
        + "hand. It's still a land.\nWhenever a land creature you control deals combat damage to a player, draw "
        + "a card.")]
    [InlineData("Crackling Emergence", "Enchantment — Aura",
        "Enchant land you control\nEnchanted land is a 3/3 red Spirit creature with haste. It's still a "
        + "land.\nIf enchanted land would be destroyed, instead sacrifice this Aura and that land gains "
        + "indestructible until end of turn.")]
    [InlineData("Silvanus's Invoker", "Creature — Dragon Druid",
        "Conjure Elemental — {8}: Untap target land you control. It becomes an 8/8 Elemental creature with "
        + "trample and haste until end of turn. It's still a land.")]
    [InlineData("March from Velis Vel", "Sorcery",
        "Choose a nonbasic land type. Each land you control of that type becomes a copy of target creature "
        + "you control until end of turn and gains haste until end of turn.\nFlashback {4}{U} (You may cast this "
        + "card from your graveyard for its flashback cost. Then exile it.)")]
    [InlineData("Branch of Vitu-Ghazi", "Land",
        "{T}: Add {C}.\nDisguise {3} (You may cast this card face down for {3} as a 2/2 creature with ward "
        + "{2}. Turn it face up any time for its disguise cost.)\nWhen this land is turned face up, add two mana "
        + "of any one color. Until end of turn, you don't lose this mana as steps and phases end.")]
    public void Classify_MakingCreaturesWithoutTokens_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // An ARTIFACT the card animates is a body like the land, ruled 2026-10-15
    // ("Tokens, come le terre") after the hand tags were split 6 to 7 on identical
    // wordings: Majestic Metamorphosis tagged and Relic's Roar not, Katsumasa
    // tagged and Tough Cookie not. Target or enchanted, until end of turn or for
    // good.
    [InlineData("Majestic Metamorphosis", "Instant",
        "Until end of turn, target artifact or creature becomes a 4/4 Angel artifact creature and gains "
        + "flying.\nDraw a card.")]
    [InlineData("Relic's Roar", "Instant",
        "Until end of turn, target artifact or creature becomes a Dinosaur artifact creature with base power "
        + "and toughness 4/3 in addition to its other types.")]
    [InlineData("Katsumasa, the Animator", "Legendary Creature — Moonfolk Artificer",
        "Flying\n{2}{U}: Until end of turn, target noncreature artifact you control becomes an artifact "
        + "creature and gains flying. If it's not a Vehicle, it has base power and toughness 1/1 until end of "
        + "turn.\nAt the beginning of your upkeep, put a +1/+1 counter on each of up to three target noncreature "
        + "artifacts.")]
    [InlineData("Tough Cookie", "Artifact Creature — Food Golem",
        "When this creature enters, create a Food token. (It's an artifact with \"{2}, {T}, Sacrifice this "
        + "token: You gain 3 life.\")\n{2}{G}: Until end of turn, target noncreature artifact you control becomes "
        + "a 4/4 artifact creature.\n{2}, {T}, Sacrifice this creature: You gain 3 life.")]
    [InlineData("Mightstone's Animation", "Enchantment — Aura",
        "Enchant artifact\nWhen this Aura enters, draw a card.\nEnchanted artifact is a creature with base "
        + "power and toughness 4/4 in addition to its other types.")]
    [InlineData("Depthshaker Titan", "Artifact Creature — Robot",
        "When this creature enters, any number of target noncreature artifacts you control become 3/3 "
        + "artifact creatures. Sacrifice them at the beginning of the next end step.\nEach artifact creature you "
        + "control has melee, trample, and haste. (Whenever a creature with melee attacks, it gets +1/+1 until "
        + "end of turn for each opponent you attacked this combat.)")]
    [InlineData("Tezzeret, Betrayer of Flesh", "Legendary Planeswalker — Tezzeret",
        "The first activated ability of an artifact you activate each turn costs {2} less to activate.\n+1: "
        + "Draw two cards. Then discard two cards unless you discard an artifact card.\n−2: Target artifact "
        + "becomes an artifact creature. If it isn't a Vehicle, it has base power and toughness 4/4.\n−6: You "
        + "get an emblem with \"Whenever an artifact you control becomes tapped, draw a card.\"")]
    // A NONTOKEN artifact is the same artifact, read 2026-11-10 (tagged by hand).
    [InlineData("The Blackstaff of Waterdeep", "Legendary Artifact",
        "You may choose not to untap The Blackstaff of Waterdeep during your untap step.\nAnimate Walking "
        + "Statue — {1}{U}, {T}: Another target nontoken artifact you control becomes a 4/4 artifact creature "
        + "for as long as The Blackstaff of Waterdeep remains tapped. Activate only as a sorcery.")]
    public void Classify_AnArtifactAnimated_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // An ENCHANTMENT that animates itself joined the 2026-10-13 ruling on lands
    // and artifacts on 2026-10-15 ("Tokens, come terre e artefatti"): three tagged
    // by hand, Ride the Shoopuf reached.
    [InlineData("Reverberating Summons", "Enchantment",
        "At the beginning of each combat, if you've cast two or more spells this turn, this enchantment "
        + "becomes a 3/3 Monk creature with haste in addition to its other types until end of turn.\n{1}{R}, "
        + "Discard your hand, Sacrifice this enchantment: Draw two cards.")]
    [InlineData("Emergent Haunting", "Enchantment",
        "At the beginning of your end step, if you haven't cast a spell from your hand this turn and this "
        + "enchantment isn't a creature, it becomes a 3/3 Spirit creature with flying in addition to its other "
        + "types.\n{2}{U}: Surveil 1. (Look at the top card of your library. You may put it into your "
        + "graveyard.)")]
    [InlineData("Case of the Gorgon's Kiss", "Enchantment — Case",
        "When this Case enters, destroy up to one target creature that was dealt damage this turn.\nTo solve — "
        + "Three or more creature cards were put into graveyards from anywhere this turn. (If unsolved, solve "
        + "at the beginning of your end step.)\nSolved — This Case is a 4/4 Gorgon creature with deathtouch and "
        + "lifelink in addition to its other types.")]
    [InlineData("Ride the Shoopuf", "Enchantment",
        "Landfall — Whenever a land you control enters, put a +1/+1 counter on target creature you "
        + "control.\n{5}{G}{G}: This enchantment becomes a 7/7 Beast creature in addition to its other types.")]
    public void Classify_AnEnchantmentAnimatingItself_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Plain MANIFEST is a body like cloak, ruled 2026-10-15 ("Tokens come cloak"):
    // Orochi Soul-Reaver and Kozilek tagged by hand, Guardian of the Forgotten
    // reached. Kozilek's players each manifest two, which can reach three for a
    // creature cast once. Vannifar cloaks a card from hand in a mode of a
    // repeating trigger.
    [InlineData("Orochi Soul-Reaver", "Creature — Snake Ninja Rogue",
        "Ninjutsu {3}{B} ({3}{B}, Return an unblocked attacker you control to hand: Put this card onto the "
        + "battlefield from your hand tapped and attacking.)\nWhenever one or more creatures you control deal "
        + "combat damage to a player, create a Treasure token and manifest the top card of that player's "
        + "library. (Put it onto the battlefield face down as a 2/2 creature. Turn it face up any time for its "
        + "mana cost if it's a creature card.)")]
    [InlineData("Guardian of the Forgotten", "Creature — Elephant Warrior",
        "Vigilance\nWhenever a modified creature you control dies, manifest the top card of your library. "
        + "(Equipment, Auras you control, and counters are modifications. To manifest a card, put it onto the "
        + "battlefield face down as a 2/2 creature. Turn it face up any time for its mana cost if it's a "
        + "creature card.)")]
    [InlineData("Kozilek, the Broken Reality", "Legendary Creature — Eldrazi",
        "When you cast this spell, up to two target players each manifest two cards from their hands. For "
        + "each card manifested this way, you draw a card. (To manifest a card, put it onto the battlefield "
        + "face down as a 2/2 creature. Turn it face up any time for its mana cost if it's a creature "
        + "card.)\nOther colorless creatures you control get +3/+2.")]
    [InlineData("Vannifar, Evolved Enigma", "Legendary Creature — Elf Ooze Wizard",
        "At the beginning of combat on your turn, choose one —\n• Cloak a card from your hand. (Put it onto "
        + "the battlefield face down as a 2/2 creature with ward {2}. Turn it face up any time for its mana "
        + "cost if it's a creature card.)\n• Put a +1/+1 counter on each colorless creature you control.")]
    public void Classify_AManifest_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A LIEUTENANT line works only while you control your commander, and a cube
    // game has none: ruled 2026-10-15 for every tag ("mai conta, per nessun tag").
    // Ironwill Forger was tagged for its myriad, handed back. An X sized by your
    // commanders is the same nothing (Cactus Preserve).
    [InlineData("Siege-Gang Lieutenant", "Creature — Goblin",
        "Lieutenant — At the beginning of combat on your turn, if you control your commander, create two 1/1 "
        + "red Goblin creature tokens. Those tokens gain haste until end of turn.\n{2}, Sacrifice a Goblin: This "
        + "creature deals 1 damage to any target.")]
    [InlineData("Ironwill Forger", "Creature — Orc Artificer",
        "Lieutenant — At the beginning of combat on your turn, if you control your commander, target "
        + "nonlegendary creature you control gains myriad until end of turn. (Whenever it attacks, for each "
        + "opponent other than defending player, you may create a token copy that's tapped and attacking that "
        + "player or a planeswalker they control. Exile the tokens at end of combat.)")]
    [InlineData("Loyal Apprentice", "Creature — Human Artificer",
        "Haste\nLieutenant — At the beginning of combat on your turn, if you control your commander, create a "
        + "1/1 colorless Thopter artifact creature token with flying. That token gains haste until end of turn.")]
    [InlineData("Cactus Preserve", "Land — Desert",
        "This land enters tapped.\n{T}: Add one mana of any type that a land you control could produce.\n{3}: "
        + "Until end of turn, this land becomes an X/X green Plant creature with reach, where X is the greatest "
        + "mana value among your commanders. It's still a land.")]
    public void Classify_ALieutenantOrACommanderX_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Living weapon and job select say "creature token" in their reminder text,
    // so they already read — pinned because the RULING is about the keyword and
    // a card printed without reminder text must still count.
    [InlineData("Mandibular Kite", "Artifact — Equipment",
        "Living weapon (When this Equipment enters, create a 0/0 black Phyrexian Germ creature token, then "
        + "attach this to it.)\nEquipped creature gets +1/+1 and has flying.\nEquip {3}{W}")]
    [InlineData("Thief's Knife", "Artifact — Equipment", "Job select\nEquip {4}")]
    public void Classify_EquipmentThatBringsItsOwnBody_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A TOKEN COPY is a body only when what it copies is a creature, ruled
    // 2026-09-19. Asked of the LINE that makes the copy, because the type word
    // that answers it sits in the trigger beside the verb. The case was Ran and
    // Shaw until 2026-09-24, when a creature copying itself ONCE stopped being
    // Tokens; it moved to the ruling test below, and a copy made on every
    // attack (exert) is pinned here instead.
    [InlineData("Sandstorm Crasher", "Creature — Minotaur Berserker Wizard",
        "Trample\nYou may exert this creature as it attacks. When you do, create a tapped and attacking token "
        + "that's a copy of target creature you control. Sacrifice the token at the beginning of the next end "
        + "step. (An exerted creature won't untap during your next untap step.)")]
    public void Classify_ATokenCopyOfACreature_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // …and the other side: Esoteric Duplicator copies an artifact and Firion an
    // Equipment, and neither puts anything on the board to attack with.
    [InlineData("Esoteric Duplicator", "Artifact — Clue",
        "Whenever you sacrifice this artifact or another artifact, you may pay {2}. If you do, at the beginning "
        + "of the next end step, create a token that's a copy of that artifact.\n"
        + "{2}, Sacrifice this artifact: Draw a card.")]
    [InlineData("Firion, Wild Rose Warrior", "Legendary Creature — Human Rebel Warrior",
        "Equipped creatures you control have haste.\n"
        + "Whenever a nontoken Equipment you control enters, create a token that's a copy of it, except it has "
        + "\"This Equipment's equip abilities cost {2} less to activate.\" Sacrifice that token at the beginning "
        + "of the next upkeep.")]
    // A copy of a permanent ATTACHED to a creature is an Aura or an Equipment,
    // whatever creature the line names (2026-10-15). And a copy made of another
    // permanent is no body.
    [InlineData("Arna Kennerüd, Skycaptain", "Legendary Creature — Human Knight",
        "Flying, lifelink\nWard—Discard a card.\nWhenever a modified creature you control attacks, double the "
        + "number of each kind of counter on it. Then for each nontoken permanent attached to it, create a "
        + "token that's a copy of that permanent attached to that creature.")]
    [InlineData("Three Dog, Galaxy News DJ", "Legendary Creature — Human Bard",
        "Whenever you attack, you may pay {2} and sacrifice an Aura attached to Three Dog. When you sacrifice "
        + "an Aura this way, for each other attacking creature you control, create a token that's a copy of "
        + "that Aura attached to that creature.")]
    [InlineData("True Polymorph", "Instant",
        "Target artifact or creature becomes a copy of another target artifact or creature.")]
    public void Classify_ATokenCopyOfSomethingElse_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A CREATURE that makes one or two bodies, ONCE, is not Tokens. Ruled
    // 2026-09-24: a creature is already a creature, and the tag marks the
    // noncreature cards the cube files among them. It settled a split — the
    // Ally sentence on Katara was tagged, the same sentence on Kyoshi Warriors
    // was not.
    [InlineData("Katara, Water Tribe's Hope", "Legendary Creature — Human Warrior Ally",
        "Vigilance\nWhen Katara enters, create a 1/1 white Ally creature token.\n"
        + "Waterbend {X}: Creatures you control have base power and toughness X/X until end of turn. X can't be "
        + "0. Activate only during your turn. (While paying a waterbend cost, you can tap your artifacts and "
        + "creatures to help. Each one pays for {1}.)")]
    [InlineData("Head of the Homestead", "Creature — Rabbit Citizen",
        "When this creature enters, create two 1/1 white Rabbit creature tokens.")]
    // Offspring keeps its body in the reminder text, which is read.
    [InlineData("Manifold Mouse", "Creature — Mouse Soldier",
        "Offspring {2} (You may pay an additional {2} as you cast this spell. If you do, when this creature "
        + "enters, create a 1/1 token copy of it.)\nAt the beginning of combat on your turn, target Mouse you "
        + "control gains your choice of double strike or trample until end of turn.")]
    // A copy of ITSELF, once — overturned from Tokens by this ruling.
    [InlineData("Ran and Shaw", "Legendary Creature — Dragon",
        "Flying, firebending 2\n"
        + "When Ran and Shaw enter, if you cast them and there are three or more Dragon and/or Lesson cards in "
        + "your graveyard, create a token that's a copy of Ran and Shaw, except it's not legendary.\n"
        + "{3}{R}: Dragons you control get +2/+0 until end of turn.")]
    // A DELAYED trigger fires once, however much it reads like an upkeep.
    [InlineData("Rukh Egg", "Creature — Bird Egg",
        "When this creature dies, create a 4/4 red Bird creature token with flying at the beginning of the next "
        + "end step.")]
    // Two earthbends are two bodies: the keyword is counted OUTSIDE its own
    // reminder text, which names it a third time.
    [InlineData("Dai Li Agents", "Creature — Human Soldier",
        "When this creature enters, earthbend 1, then earthbend 1. (To earthbend 1, target land you control "
        + "becomes a 0/0 creature with haste that's still a land. Put a +1/+1 counter on it. When it dies or is "
        + "exiled, return it to the battlefield tapped.)\nWhenever this creature attacks, each opponent loses X "
        + "life and you gain X life, where X is the number of creatures you control with +1/+1 counters on them.")]
    // An ability that pays with the card itself runs once.
    [InlineData("Leering Onlooker", "Creature — Vampire",
        "Flying\n{2}{B}{B}, Exile this card from your graveyard: Create two tapped 1/1 black Bat creature tokens "
        + "with flying.")]
    // …while the Incubator a creature leaves when it DIES only replaces it
    // (Furnace Gremlin, untagged by the human on 2026-09-29), and one a creature
    // makes once as it enters is the 2026-09-24 few-bodies-once rule (Converter
    // Beast).
    [InlineData("Furnace Gremlin", "Creature — Phyrexian Gremlin",
        "{1}{R}: This creature gets +1/+0 until end of turn.\nWhen this creature dies, incubate X, where X is "
        + "its power. (Create an Incubator token with X +1/+1 counters on it and \"{2}: Transform this token.\" "
        + "It transforms into a 0/0 Phyrexian artifact creature.)")]
    [InlineData("Converter Beast", "Creature — Phyrexian Beast",
        "When this creature enters, incubate 5. (Create an Incubator token with five +1/+1 counters on it and "
        + "\"{2}: Transform this token.\" It transforms into a 0/0 Phyrexian artifact creature.)")]
    // An amass once, as it enters, is the same one body once (2026-10-13).
    [InlineData("Dunland Crebain", "Creature — Bird Horror",
        "Flying\nWhen this creature enters, amass Orcs 2. (Put two +1/+1 counters on an Army you control. It's "
        + "also an Orc. If you don't control an Army, create a 0/0 black Orc Army creature token first.)")]
    [InlineData("Grishnákh, Brash Instigator", "Legendary Creature — Goblin Soldier",
        "When Grishnákh enters, amass Orcs 2. When you do, until end of turn, gain control of target "
        + "nonlegendary creature an opponent controls with power less than or equal to the amassed Army's "
        + "power. Untap that creature. It gains haste until end of turn.")]
    // A quote that ends its sentence keeps the full stop: Twisted Sewer-Witch
    // makes one Rat, and the Roles after it are no bodies. An artifact animated
    // once as the creature enters is one body once (Unctus's Retrofitter),
    // 2026-10-15.
    [InlineData("Twisted Sewer-Witch", "Creature — Human Warlock",
        "When this creature enters, create a 1/1 black Rat creature token with \"This creature can't block.\" "
        + "Then for each Rat you control, create a Wicked Role token attached to that Rat. (If you control "
        + "another Role on it, put that one into the graveyard. Enchanted creature gets +1/+1. When this token "
        + "is put into a graveyard, each opponent loses 1 life.)")]
    [InlineData("Unctus's Retrofitter", "Creature — Phyrexian Artificer",
        "Toxic 1 (Players dealt combat damage by this creature also get a poison counter.)\nWhen this creature "
        + "enters, up to one target artifact you control becomes an artifact creature with base power and "
        + "toughness 4/4 for as long as this creature remains on the battlefield.")]
    // A creature that manifests ONE card once, as it enters or dies, is one body
    // once like any other (2026-10-15, with the manifest ruling).
    [InlineData("Temur War Shaman", "Creature — Human Shaman",
        "When this creature enters, manifest the top card of your library. (Put that card onto the "
        + "battlefield face down as a 2/2 creature. Turn it face up any time for its mana cost if it's a "
        + "creature card.)\nWhenever a permanent you control is turned face up, if it's a creature, you may have "
        + "it fight target creature you don't control.")]
    [InlineData("Sultai Emissary", "Creature — Zombie Warrior",
        "When this creature dies, manifest the top card of your library. (Put that card onto the battlefield "
        + "face down as a 2/2 creature. Turn it face up any time for its mana cost if it's a creature card.)")]
    // Under the 2026-10-27 encore and unearth count: one body unearthed is two
    // (Scrapwork Cohort); the exiled creature's 4/3 is its controller's (Amphin
    // Mutineer). Graywater's Fixer, here under 'le copie non contano', moved
    // 2026-11-10 to Classify_TemporaryBodies_AreTokens ("Contano tutti").
    [InlineData("Scrapwork Cohort", "Artifact Creature — Soldier",
        "When this creature enters, create a 1/1 colorless Soldier artifact creature token.\nUnearth {2}{W} "
        + "({2}{W}: Return this card from your graveyard to the battlefield. It gains haste. Exile it at the "
        + "beginning of the next end step or if it would leave the battlefield. Unearth only as a sorcery.)")]
    [InlineData("Amphin Mutineer", "Creature — Salamander Pirate",
        "When this creature enters, exile up to one target non-Salamander creature. That creature's "
        + "controller creates a 4/3 blue Salamander Warrior creature token.\nEncore {4}{U}{U} ({4}{U}{U}, Exile "
        + "this card from your graveyard: For each opponent, create a token copy that attacks that opponent "
        + "this turn if able. They gain haste. Sacrifice them at the beginning of the next end step. Activate "
        + "only as a sorcery.)")]
    public void Classify_ACreatureMakingOneOrTwoBodiesOnce_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A temporary body is a body, ruled 2026-11-10 ('Contano tutti': it attacks
    // and can be sacrificed), overturning 'le copie non contano' of 2026-10-27:
    // encore GRANTED to every card of a kind in your graveyard repeats
    // (Graywater's Fixer, Wire Surgeons, Sliver Gravemother, tagged by name), and
    // myriad printed bare is myriad (Battle Angels of Tyr, The Master, Multiplied,
    // handed back).
    [InlineData("Graywater's Fixer", "Creature — Lizard Mercenary",
        "Each outlaw creature card in your graveyard has encore {X}, where X is its mana value. (Exile it and "
        + "pay its encore cost: For each opponent, create a token copy that attacks that opponent this turn if "
        + "able. They gain haste. Sacrifice them at the beginning of the next end step. Activate only as a "
        + "sorcery.)")]
    [InlineData("Wire Surgeons", "Creature — Human Artificer",
        "Fear (This creature can't be blocked except by artifact creatures and/or black creatures.)\nEach "
        + "artifact creature card in your graveyard has encore. Its encore cost is equal to its mana cost. "
        + "(Exile it and pay its mana cost: For each opponent, create a token copy that attacks that opponent "
        + "this turn if able. They gain haste. Sacrifice them at the beginning of the next end step. Activate "
        + "only as a sorcery.)")]
    [InlineData("Sliver Gravemother", "Legendary Creature — Sliver",
        "The \"legend rule\" doesn't apply to Slivers you control.\nEach Sliver creature card in your graveyard "
        + "has encore {X}, where X is its mana value.\nEncore {5} ({5}, Exile this card from your graveyard: For "
        + "each opponent, create a token copy that attacks that opponent this turn if able. They gain haste. "
        + "Sacrifice them at the beginning of the next end step. Activate only as a sorcery.)")]
    [InlineData("Battle Angels of Tyr", "Creature — Angel Knight",
        "Flying, myriad\nWhenever this creature deals combat damage to a player, draw a card if that player "
        + "has more cards in hand than each other player. Then you create a Treasure token if that player "
        + "controls more lands than each other player. Then you gain 3 life if that player has more life than "
        + "each other player.")]
    [InlineData("The Master, Multiplied", "Legendary Creature — Time Lord Rogue",
        "Myriad\nThe \"legend rule\" doesn't apply to creature tokens you control.\nTriggered abilities you "
        + "control can't cause you to sacrifice or exile creature tokens you control.")]
    public void Classify_TemporaryBodies_AreTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A Vehicle TOKEN needs crew like a Vehicle card, ruled 2026-10-27 ('No, serve
    // crew come le carte'): Pia Nalaar and Chandra, Spark Hunter untagged by name,
    // Lita untagged by hand.
    [InlineData("Pia Nalaar, Chief Mechanic", "Legendary Creature — Human Artificer",
        "Whenever one or more artifact creatures you control deal combat damage to a player, you get {E}{E} "
        + "(two energy counters).\nAt the beginning of your end step, you may pay one or more {E}. If you do, "
        + "create an X/X colorless Vehicle artifact token named Nalaar Aetherjet with flying and crew 2, where "
        + "X is the amount of {E} paid this way.")]
    [InlineData("Chandra, Spark Hunter", "Legendary Planeswalker — Chandra",
        "At the beginning of combat on your turn, choose up to one target Vehicle you control. Until end of "
        + "turn, it becomes an artifact creature and gains haste.\n+2: You may sacrifice an artifact or discard "
        + "a card. If you do, draw a card.\n0: Create a 3/2 colorless Vehicle artifact token with crew 1.\n−7: "
        + "You get an emblem with \"Whenever an artifact you control enters, this emblem deals 3 damage to any "
        + "target.\"")]
    [InlineData("Lita, Mechanical Engineer", "Legendary Artifact Creature — Artificer",
        "Vigilance\nAt the beginning of your end step, untap each other artifact creature you control.\n{3}{W}, "
        + "{T}: Create a 5/5 colorless Vehicle artifact token named Zeppelin with flying and crew 3. (It has "
        + "\"Tap any number of creatures you control with total power 3 or more: This token becomes an artifact "
        + "creature until end of turn.\")")]
    public void Classify_AVehicleToken_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A body on a tribe's trigger counts only when the card sets it off by itself,
    // ruled 2026-10-27 ('i tribali contano solo se generano da soli'): another or
    // a nontoken member (Siege Veteran, Baboon Spirit, Deeproot Pilgrimage, Black
    // Panther with its modes), a tribe the card neither is nor makes (Bishop of
    // Wings), a tribe's spell cast (Urtet, Rin and Seri).
    [InlineData("Siege Veteran", "Creature — Human Soldier",
        "At the beginning of combat on your turn, put a +1/+1 counter on target creature you "
        + "control.\nWhenever another nontoken Soldier you control dies, create a 1/1 colorless Soldier artifact "
        + "creature token.")]
    [InlineData("Baboon Spirit", "Creature — Monkey Spirit",
        "Whenever another nontoken Spirit you control enters, create a 1/1 colorless Spirit creature token "
        + "with \"This token can't block or be blocked by non-Spirit creatures.\"\n{3}{U}: Exile another target "
        + "creature you control. Return it to the battlefield under its owner's control at the beginning of the "
        + "next end step.")]
    [InlineData("Deeproot Pilgrimage", "Enchantment",
        "Whenever one or more nontoken Merfolk you control become tapped, create a 1/1 blue Merfolk creature "
        + "token with hexproof.")]
    [InlineData("Black Panther, Vanguard", "Legendary Creature — Human Warrior Hero",
        "Whenever another nontoken Hero you control enters, choose one —\n• Create a 1/1 white Soldier "
        + "creature token.\n• Creatures you control get +1/+1 until end of turn.")]
    [InlineData("Bishop of Wings", "Creature — Human Cleric",
        "Whenever an Angel you control enters, you gain 4 life.\nWhenever an Angel you control dies, create a "
        + "1/1 white Spirit creature token with flying.")]
    [InlineData("Urtet, Remnant of Memnarch", "Legendary Artifact Creature — Myr",
        "Whenever you cast a Myr spell, create a 1/1 colorless Myr artifact creature token.\nAt the beginning "
        + "of combat on your turn, untap each Myr you control.\n{W}{U}{B}{R}{G}, {T}: Put three +1/+1 counters "
        + "on each Myr you control. Activate only during your turn.")]
    [InlineData("Rin and Seri, Inseparable", "Legendary Creature — Dog Cat",
        "Whenever you cast a Dog spell, create a 1/1 green Cat creature token.\nWhenever you cast a Cat spell, "
        + "create a 1/1 white Dog creature token.\n{R}{G}{W}, {T}: Rin and Seri deals damage to any target equal "
        + "to the number of Dogs you control. You gain life equal to the number of Cats you control.")]
    public void Classify_ABodyOnATribeItCannotSetOff_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // The other side of the 2026-10-27 tribal ruling: a card of the tribe saying
    // 'a' or 'one or more' (General Kreat, Zeriam), one making the tribe's tokens
    // itself (Origin of the Hidden Ones), and a land type, which is no tribe
    // (Hazezon, Titania).
    [InlineData("General Kreat, the Boltbringer", "Legendary Creature — Goblin Soldier",
        "Whenever one or more Goblins you control attack, create a 1/1 red Goblin creature token that's "
        + "tapped and attacking.\nWhenever another creature you control enters, General Kreat deals 1 damage to "
        + "each opponent.")]
    [InlineData("Zeriam, Golden Wind", "Legendary Creature — Griffin",
        "Flying\nWhenever a Griffin you control deals combat damage to a player, create a 2/2 white Griffin "
        + "creature token with flying.")]
    [InlineData("Origin of the Hidden Ones", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — This "
        + "Saga deals 4 damage to any target.\nII — Create two 1/1 black Assassin creature tokens with "
        + "menace.\nIII — Whenever an Assassin you control attacks this turn, create a 1/1 black Assassin "
        + "creature token with menace that's tapped and attacking.")]
    [InlineData("Hazezon, Shaper of Sand", "Legendary Creature — Human Warrior",
        "Desertwalk (This creature can't be blocked as long as defending player controls a Desert.)\nYou may "
        + "play Desert lands from your graveyard.\nWhenever a Desert you control enters, create two 1/1 red, "
        + "green, and white Sand Warrior creature tokens.")]
    [InlineData("Titania, Nature's Force", "Legendary Creature — Elemental",
        "You may play Forests from your graveyard.\nWhenever a Forest you control enters, create a 5/3 green "
        + "Elemental creature token.\nWhenever an Elemental you control dies, you may mill three cards.")]
    // A nontoken member that the card itself is (Crimson Cowl's Villains), and a
    // plural the lazy match cuts short, Elves made by an Elf maker (Elvish
    // Warmaster).
    [InlineData("Crimson Cowl, Master of Evil", "Legendary Creature — Human Villain",
        "Whenever one or more nontoken Villains you control attack a player, you create a 2/1 black Villain "
        + "creature token with menace. (It can't be blocked except by two or more creatures.)")]
    [InlineData("Elvish Warmaster", "Creature — Elf Warrior",
        "Whenever one or more other Elves you control enter, create a 1/1 green Elf Warrior creature token. "
        + "This ability triggers only once each turn.\n{5}{G}{G}: Elves you control get +2/+2 and gain "
        + "deathtouch until end of turn.")]
    public void Classify_ABodyOnATribeItSetsOffItself_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // …and the creatures that keep it: THREE at once, counted across a list.
    [InlineData("Somberwald Beastmaster", "Creature — Human Ranger",
        "When this creature enters, create a 2/2 green Wolf creature token, a 3/3 green Beast creature token, "
        + "and a 4/4 green Beast creature token.\nCreature tokens you control have deathtouch. (Any amount of "
        + "damage they deal to a creature is enough to destroy it.)")]
    // A count that comes before the verb.
    [InlineData("Tobias, Doomed Conqueror", "Legendary Creature — Human Soldier",
        "Flash\nWhen Tobias dies, for each nontoken creature you controlled that died this turn, create a 2/2 "
        + "black Zombie creature token.")]
    // A trigger behind an ability word, which repeats.
    [InlineData("Barret, Avalanche Leader", "Legendary Creature — Human Rebel",
        "Reach\nAvalanche! — Whenever an Equipment you control enters, create a 2/2 red Rebel creature token.\n"
        + "At the beginning of combat on your turn, attach up to one target Equipment you control to target "
        + "Rebel you control.")]
    // Myriad printed BARE, with no reminder text to read a trigger from.
    [InlineData("Chittering Dispatcher", "Creature — Eldrazi Drone",
        "Devoid (This card has no color.)\nMyriad\nWhen this creature leaves the battlefield, create a 0/1 "
        + "colorless Eldrazi Spawn creature token with \"Sacrifice this token: Add {C}.\"")]
    // A replacement that answers every death.
    [InlineData("Valentin, Dean of the Vein // Lisette, Dean of the Root",
        "Legendary Creature — Vampire Warlock // Legendary Creature — Human Druid",
        "Menace, lifelink\nIf a nontoken creature an opponent controls would die, exile it instead. When you do, "
        + "you may pay {2}. If you do, create a 1/1 black and green Pest creature token with \"When this token "
        + "dies, you gain 1 life.\"\nWhenever you gain life, you may pay {1}. If you do, put a +1/+1 counter on "
        + "each creature you control and those creatures gain trample until end of turn.")]
    // Read 2026-10-13: DASH returns it to hand, so its enters trigger repeats
    // (Riders of Rohan); an incubate repeated X times; an amass on a trigger
    // that repeats, printed bare.
    [InlineData("Riders of Rohan", "Creature — Human Knight",
        "When this creature enters, create two 2/2 red Human Knight creature tokens with trample and "
        + "haste.\nDash {4}{R}{W} (You may cast this spell for its dash cost. If you do, it gains haste, and "
        + "it's returned from the battlefield to its owner's hand at the beginning of the next end step.)")]
    [InlineData("Progenitor Exarch", "Creature — Phyrexian Cat Cleric",
        "When this creature enters, incubate 3 X times. (To incubate 3, create an Incubator token with three "
        + "+1/+1 counters on it and \"{2}: Transform this token.\" It transforms into a 0/0 Phyrexian artifact "
        + "creature.)\n{T}: Transform target Incubator token you control.")]
    [InlineData("Sauron, the Dark Lord", "Legendary Creature — Avatar Horror",
        "Ward—Sacrifice a legendary artifact or legendary creature.\nWhenever an opponent casts a spell, amass "
        + "Orcs 1.\nWhenever an Army you control deals combat damage to a player, the Ring tempts you.\nWhenever "
        + "the Ring tempts you, you may discard your hand. If you do, draw four cards.")]
    // "Instead create X of those tokens" counts the creature tokens named before
    // it, and storm on a creature makes a token per spell cast before it
    // (2026-10-15).
    [InlineData("Adipose Offspring", "Creature — Alien",
        "Emerge {5}{W} (You may cast this spell by sacrificing a creature and paying the emerge cost reduced "
        + "by that creature's mana value.)\nWhen this creature enters, create a 2/2 white Alien creature token. "
        + "If this creature's emerge cost was paid, instead create X of those tokens, where X is the sacrificed "
        + "creature's toughness.")]
    [InlineData("Stormscale Scion", "Creature — Dragon",
        "Flying\nOther Dragons you control get +1/+1.\nStorm (When you cast this spell, copy it for each spell "
        + "cast before it this turn. Copies become tokens.)")]
    // Ruled 2026-10-27: ENCORE and UNEARTH bring the creature back, and the bodies
    // of every entry count together, three or more is Tokens. Encore at the 2vs2
    // table is the card plus two copies, entering and dying (Broodmate Tyrant's
    // Dragon, Exquisite Huntmaster's Elf on death); unearth enters twice (Royal
    // Warden's two Necrons are four). Read the same day: a Tarmogoyf token printed
    // with no reminder (Disa the Restless).
    [InlineData("Broodmate Tyrant", "Creature — Dragon",
        "Flying\nWhen this creature enters, create a 5/5 red Dragon creature token with flying.\nEncore "
        + "{5}{B}{R}{G}")]
    [InlineData("Exquisite Huntmaster", "Creature — Elf Warrior",
        "When this creature dies, create a 1/1 green Elf Warrior creature token.\nEncore {4}{B} ({4}{B}, Exile "
        + "this card from your graveyard: For each opponent, create a token copy that attacks that opponent "
        + "this turn if able. They gain haste. Sacrifice them at the beginning of the next end step. Activate "
        + "only as a sorcery.)")]
    [InlineData("Royal Warden", "Artifact Creature — Necron",
        "Phalanx Commander — When this creature enters, create two tapped 2/2 black Necron Warrior artifact "
        + "creature tokens.\nUnearth {3}{B} ({3}{B}: Return this card from your graveyard to the battlefield. It "
        + "gains haste. Exile it at the beginning of the next end step or if it would leave the battlefield. "
        + "Unearth only as a sorcery.)")]
    [InlineData("Disa the Restless", "Legendary Creature — Human Scout",
        "Whenever a Lhurgoyf permanent card is put into your graveyard from anywhere other than the "
        + "battlefield, put it onto the battlefield.\nWhenever one or more creatures you control deal combat "
        + "damage to a player, create a Tarmogoyf token.")]
    public void Classify_ACreatureMakingManyOrRepeatedBodies_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A NONCREATURE card is Tokens for a single body — the other half of the
    // 2026-09-24 ruling. The FRONT face decides: this Sidequest transforms into
    // a creature, and the card you cast is an enchantment.
    [InlineData("Sarcomancy", "Enchantment",
        "When this enchantment enters, create a 2/2 black Zombie creature token.\nAt the beginning of your "
        + "upkeep, if there are no Zombies on the battlefield, this enchantment deals 1 damage to you.")]
    [InlineData("Sidequest: Raise a Chocobo // Black Chocobo", "Enchantment // Creature — Bird",
        "When this enchantment enters, create a 2/2 green Bird creature token with \"Whenever a land you "
        + "control enters, this token gets +1/+0 until end of turn.\"\nAt the beginning of your first main "
        + "phase, if you control four or more Birds, transform this enchantment.\nWhen this permanent "
        + "transforms into Black Chocobo, search your library for a land card, put it onto the battlefield "
        + "tapped, then shuffle.\nLandfall — Whenever a land you control enters, Birds you control get +1/+0 "
        + "until end of turn.")]
    // A named token inside a quoted grant, its creature type in the reminder after
    // the quote (Tarmogoyf Nest, 2026-10-15).
    [InlineData("Tarmogoyf Nest", "Kindred Enchantment — Lhurgoyf Aura",
        "Enchant land\nEnchanted land has \"{1}{G}, {T}: Create a Tarmogoyf token.\" (It's a {1}{G} Lhurgoyf "
        + "creature with \"Tarmogoyf's power is equal to the number of card types among cards in all graveyards "
        + "and its toughness is equal to that number plus 1.\")")]
    // Cloak THOSE CARDS, a pile with library cards in it (Become Anonymous, read
    // 2026-10-27).
    [InlineData("Become Anonymous", "Instant",
        "Exile target nontoken creature you own and the top two cards of your library in a face-down pile, "
        + "shuffle that pile, then cloak those cards. They enter tapped. (To cloak a card, put it onto the "
        + "battlefield face down as a 2/2 creature with ward {2}. Turn it face up any time for its mana cost if "
        + "it's a creature card.)")]
    public void Classify_ANoncreatureMakingOneBody_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // The bodies Classify_ATribeOrABodyBeingMade_IsNotBuff opens with are
    // Tokens instead.
    [InlineData("Valgavoth's Onslaught", "Sorcery",
        "Manifest dread X times, then put X +1/+1 counters on each of those creatures. (To manifest dread, look at "
        + "the top two cards of your library, then put one onto the battlefield face down as a 2/2 creature and the "
        + "other into your graveyard. Turn it face up any time for its mana cost if it's a creature card.)")]
    [InlineData("Case of the Filched Falcon", "Enchantment — Case",
        "When this Case enters, investigate. (Create a Clue token. It's an artifact with \"{2}, Sacrifice this "
        + "token: Draw a card.\")\nTo solve — You control three or more artifacts. (If unsolved, solve at the "
        + "beginning of your end step.)\nSolved — {2}{U}, Sacrifice this Case: Put four +1/+1 counters on target "
        + "noncreature artifact. It becomes a 0/0 Bird creature with flying in addition to its other types.")]
    [InlineData("Rootwise Survivor", "Creature — Human Survivor",
        "Haste\nSurvival — At the beginning of your second main phase, if this creature is tapped, put three "
        + "+1/+1 counters on up to one target land you control. That land becomes a 0/0 Elemental creature in "
        + "addition to its other types. It gains haste until your next turn.")]
    // The counters put on the card itself, or on a permanent of yours named by
    // type, before "It becomes a 0/0" (2026-10-15).
    [InlineData("Haunted Screen", "Artifact",
        "{T}: Add {W} or {B}.\n{T}, Pay 1 life: Add {G}, {U}, or {R}.\n{7}: Put seven +1/+1 counters on this "
        + "artifact. It becomes a 0/0 Spirit creature in addition to its other types. Activate only once.")]
    [InlineData("Cosmium Confluence", "Sorcery",
        "Choose three. You may choose the same mode more than once.\n• Search your library for a Cave card, "
        + "put it onto the battlefield tapped, then shuffle.\n• Put three +1/+1 counters on a Cave you control. "
        + "It becomes a 0/0 Elemental creature with haste. It's still a land.\n• Destroy target enchantment.")]
    public void Classify_CountersThatMakeABody_AreTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Tokens means creature bodies on YOUR side. A Treasure, a Clue, a Food or a
    // Lander is a resource the card hands over in passing, and Afterlife's
    // Spirit is a body for the other player.
    [InlineData("Ichor Wellspring", "Artifact", "When this artifact enters, create a Treasure token.")]
    [InlineData("Tireless Tracker", "Creature — Human Scout", "Whenever a land you control enters, investigate. (Create a Clue token.)")]
    [InlineData("Afterlife", "Instant", "Destroy target creature. It can't be regenerated. Its controller creates a 1/1 white Spirit creature token with flying.")]
    [InlineData("Phelddagrif", "Legendary Creature — Hippo", "{G}: Phelddagrif gains trample until end of turn. Target opponent creates a 1/1 green Hippo creature token.")]
    // A NONCREATURE token named in passing makes nothing (2026-10-13), and
    // cards put face down out of EXILE are reanimated, not made.
    [InlineData("Bloodroot Apothecary", "Creature — Squirrel Druid",
        "Toxic 2 (Players dealt combat damage by this creature also get two poison counters. A player with "
        + "ten or more poison counters loses the game.)\nWhen this creature enters, you and target opponent each "
        + "create a Treasure token.\nWhenever an opponent sacrifices a noncreature token, that player gets two "
        + "poison counters.")]
    [InlineData("Death in Heaven", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Target player mills two cards, then exiles their graveyard.\nIII — Put all creature cards exiled with "
        + "this enchantment onto the battlefield face down under your control. They're 2/2 Cyberman artifact "
        + "creatures.")]
    // Read 2026-10-15: the consolation body of the creature just destroyed goes to
    // its controller (14 reviewed, none tagged); re-cloaking creatures already
    // yours, a trigger that only watches a manifest dread, cards manifested out of
    // a graveyard, and a non-creature token whose reminder mentions creatures make
    // no body.
    [InlineData("Ovinomancer", "Creature — Human Wizard",
        "When this creature enters, sacrifice it unless you return three basic lands you control to their "
        + "owner's hand.\n{T}, Return this creature to its owner's hand: Destroy target creature. It can't be "
        + "regenerated. That creature's controller creates a 0/1 green Sheep creature token.")]
    [InlineData("Rapid Hybridization", "Instant",
        "Destroy target creature. It can't be regenerated. That creature's controller creates a 3/3 green "
        + "Frog Lizard creature token.")]
    [InlineData("Expose the Culprit", "Instant",
        "Choose one or both —\n• Turn target face-down creature face up.\n• Exile any number of face-up "
        + "creatures you control with disguise in a face-down pile, shuffle that pile, then cloak them. (To "
        + "cloak a card, put it onto the battlefield face down as a 2/2 creature with ward {2}. Turn it face up "
        + "any time for its mana cost if it's a creature card.)")]
    [InlineData("Paranormal Analyst", "Creature — Human Detective",
        "Whenever you manifest dread, put a card you put into your graveyard this way into your hand.")]
    [InlineData("Ghastly Conscription", "Sorcery",
        "Exile all creature cards from target player's graveyard in a face-down pile, shuffle that pile, then "
        + "manifest those cards. (To manifest a card, put it onto the battlefield face down as a 2/2 creature. "
        + "Turn it face up any time for its mana cost if it's a creature card.)")]
    [InlineData("Sticky Fingers", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has menace and \"Whenever this creature deals combat damage to a "
        + "player, create a Treasure token.\" (It can't be blocked except by two or more creatures. The token is "
        + "an artifact with \"{T}, Sacrifice this token: Add one mana of any color.\")\nWhen enchanted creature "
        + "dies, draw a card.")]
    // A TARGETED destroy stays the victim's with several targets too (Soul of
    // Emancipation, 0 of 3 reviewed tagged), and so does the board of ONE target
    // player (Mogg Infestation), 2026-11-28.
    [InlineData("Soul of Emancipation", "Creature — Avatar",
        "When this creature enters, destroy up to three other target nonland permanents. For each of those "
        + "permanents, its controller creates a 3/3 white Angel creature token with flying.")]
    [InlineData("Mogg Infestation", "Sorcery",
        "Destroy all creatures target player controls. For each creature that died this way, that player "
        + "creates two 1/1 red Goblin creature tokens.")]
    public void Classify_TokensThatAreNotYourCreatures_IsNotTokens(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.False(EffectClassifier.Classify(card).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    [InlineData("Lingering Souls", "Sorcery", "Create two 1/1 white Spirit creature tokens with flying.")]
    // The token that never says "creature token" because it is a copy of one.
    [InlineData("Kiki-Jiki, Mirror Breaker", "Legendary Creature — Goblin Shaman",
        "{T}: Create a token that's a copy of another target nonlegendary creature you control. That token gains haste.")]
    // EACH PLAYER includes you, read 2026-10-15: every reviewed card on which each
    // player creates a creature token is tagged.
    [InlineData("Waiting in the Weeds", "Sorcery",
        "Each player creates a 1/1 green Cat creature token for each untapped Forest they control.")]
    [InlineData("The War Games", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after IV.)\nI — Each "
        + "player creates three tapped 1/1 white Warrior creature tokens. The tokens are goaded for as long as "
        + "this Saga remains on the battlefield.\nII, III — Put a +1/+1 counter on each Warrior creature.\nIV — "
        + "You may exile a nontoken creature you control. When you do, exile all Warriors.")]
    [InlineData("Tombstone Stairwell", "World Enchantment",
        "Cumulative upkeep {1}{B} (At the beginning of your upkeep, put an age counter on this permanent, "
        + "then sacrifice it unless you pay its upkeep cost for each age counter on it.)\nAt the beginning of "
        + "each upkeep, if this enchantment is on the battlefield, each player creates a 2/2 black Zombie "
        + "creature token with haste named Tombspawn for each creature card in their graveyard.\nAt the "
        + "beginning of each end step and when this enchantment leaves the battlefield, destroy all tokens "
        + "created with this enchantment. They can't be regenerated.")]
    [InlineData("Liege of the Hollows", "Creature — Spirit",
        "When this creature dies, each player may pay any amount of mana. Then each player creates a number "
        + "of 1/1 green Squirrel creature tokens equal to the amount of mana they paid this way.")]
    // A MASS destroy that hands every controller a body is each player again,
    // ruled 2026-11-28 ("è di massa"): Rampage of the Clans by name, The Phasing
    // of Zhalfir reached.
    [InlineData("Rampage of the Clans", "Instant",
        "Destroy all artifacts and enchantments. For each permanent destroyed this way, its controller "
        + "creates a 3/3 green Centaur creature token.")]
    [InlineData("The Phasing of Zhalfir", "Enchantment — Saga",
        "Read ahead (Choose a chapter and start with that many lore counters. Add one after your draw step. "
        + "Skipped chapters don't trigger. Sacrifice after III.)\nI, II — Another target nonland permanent "
        + "phases out. It can't phase in for as long as you control this Saga.\nIII — Destroy all creatures. For "
        + "each creature destroyed this way, its controller creates a 2/2 black Phyrexian creature token.")]
    public void Classify_CreatureTokensForYou_IsTokens(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.True(EffectClassifier.Classify(card).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // An Adventure's or an Omen's spell face counts on its own, ruled 2026-10-30
    // ("l'avventura conta a sé"): Animating Faerie tagged by hand, and the four
    // untagged before the ruling handed back.
    [InlineData("Animating Faerie // Bring to Life", "Creature — Faerie // Sorcery — Adventure",
        "Flying\nTarget noncreature artifact you control becomes a 0/0 artifact creature. Put four +1/+1 "
        + "counters on it.")]
    [InlineData("Ratcatcher Trainee // Pest Problem", "Creature — Human Peasant // Instant — Adventure",
        "During your turn, this creature has first strike.\nCreate two 1/1 black Rat creature tokens with "
        + "\"This token can't block.\" (Then exile this card. You may cast the creature later from exile.)")]
    [InlineData("Riling Dawnbreaker // Signaling Roar", "Creature — Dragon // Sorcery — Omen",
        "Flying, vigilance\nAt the beginning of combat on your turn, another target creature you control gets "
        + "+1/+0 until end of turn.\nCreate a 2/2 white Soldier creature token. (Then shuffle this card into its "
        + "owner's library.)")]
    [InlineData("Hildibrand Manderville // Gentleman's Rise", "Legendary Creature — Human Detective // Instant — Adventure",
        "Creature tokens you control get +1/+1.\nWhen Hildibrand Manderville dies, you may cast it from your "
        + "graveyard as an Adventure until the end of your next turn.\nCreate a 2/2 black Zombie creature token. "
        + "(Then exile this card. You may cast the creature later from exile.)")]
    [InlineData("Imodane's Recruiter // Train Troops", "Creature — Human Knight // Sorcery — Adventure",
        "When this creature enters, creatures you control get +1/+0 and gain haste until end of turn.\nCreate "
        + "two 2/2 white Knight creature tokens with vigilance. (Then exile this card. You may cast the "
        + "creature later from exile.)")]
    [InlineData("Devouring Sugarmaw // Have for Dinner", "Creature — Horror // Instant — Adventure",
        "Menace, trample\nAt the beginning of your upkeep, you may sacrifice an artifact, enchantment, or "
        + "token. If you don't, tap this creature.\nCreate a 1/1 white Human creature token and a Food token. "
        + "(Then exile this card. You may cast the creature later from exile.)")]
    // Any instant or sorcery face is cast on its own, read 2026-11-10: a modal
    // back (Extus, tagged by hand) and a prepared creature's spell.
    [InlineData("Extus, Oriq Overlord // Awaken the Blood Avatar", "Legendary Creature — Human Warlock // Sorcery",
        "Double strike\nMagecraft — Whenever you cast or copy an instant or sorcery spell, return target "
        + "nonlegendary creature card from your graveyard to your hand.\nAs an additional cost to cast this "
        + "spell, you may sacrifice any number of creatures. This spell costs {2} less to cast for each "
        + "creature sacrificed this way.\nEach opponent sacrifices a creature of their choice. Create a 3/6 "
        + "black and red Avatar creature token with haste and \"Whenever this token attacks, it deals 3 damage "
        + "to each opponent.\"")]
    [InlineData("Strife Scholar // Awaken the Ages", "Creature — Orc Sorcerer // Sorcery",
        "Ward—Pay 2 life.\nThis creature enters prepared. (While it's prepared, you may cast a copy of its "
        + "spell. Doing so unprepares it.)\nCreate two 2/2 red and white Spirit creature tokens.")]
    public void Classify_TheBodiesOfAnAdventuresSpellFace_AreTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A copy of a CREATURE spell becomes a token and is Tokens, not Redirect,
    // ruled 2026-09-28: "copia una magia creature è Token".
    [InlineData("Case of the Shifting Visage", "Enchantment — Case",
        "At the beginning of your upkeep, surveil 1.\nTo solve — There are fifteen or more cards in your "
        + "graveyard. (If unsolved, solve at the beginning of your end step.)\nSolved — Whenever you cast a "
        + "nonlegendary creature spell, copy that spell. (The copy becomes a token.)")]
    // Double Down and Thurid moved 2026-11-10 to
    // Classify_ATribesSpellCopied_IsNotTokens (the tribal rule).
    [InlineData("Jackal, Genius Geneticist", "Legendary Creature — Human Scientist Villain",
        "Trample\nWhenever you cast a creature spell with mana value equal to Jackal's power, copy that spell, "
        + "except the copy isn't legendary. Then put a +1/+1 counter on Jackal. (The copy becomes a token.)")]
    // 'You may copy it' is the same copy, read 2026-11-10.
    [InlineData("Donal, Herald of Wings", "Legendary Creature — Human Wizard",
        "Whenever you cast a nonlegendary creature spell with flying, you may copy it, except the copy is a "
        + "1/1 Spirit in addition to its other types. Do this only once each turn. (The copy becomes a token.)")]
    public void Classify_CopyingYourCreatureSpell_IsTokensNotRedirect(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Tokens));
        Assert.False(result.HasFlag(CardEffect.Redirect));
    }

    [Theory]
    // A TRIBE's spell copied is the 2026-10-27 tribal rule, ruled 2026-11-10
    // ('Fuori, come 10-27'): the card does not make the body by itself. Thurid,
    // Archmage of Echoes and Double Down untagged by name (moved here from the
    // Tokens theories), Tawnos untagged by hand; demonstrate's reminder hands an
    // opponent a copy (Silverquill Lecturer, untagged). Archmage's copy is
    // out on two counts since 2026-12-13: a tribe's spell, and a PERMANENT
    // spell, which asks for no creature. No store card prints the permanent
    // wording without a tribe, so this case stays green with either one
    // alone; it goes red only with both gone (the cast branch of
    // BlankTribalBodyTriggers returning the line, and "permanent" back in
    // CopiesYourCreatureSpell).
    [InlineData("Thurid, Mare of Destiny", "Legendary Creature — Pegasus",
        "Flying, lifelink\nWhenever you cast a Pegasus, Unicorn, or Horse creature spell, copy it. (The copy "
        + "becomes a token.)\nOther Pegasi, Unicorns, and Horses you control get +1/+1.")]
    [InlineData("Archmage of Echoes", "Creature — Faerie Wizard",
        "Flying, ward {2}\nWhenever you cast a Faerie or Wizard permanent spell, copy it. (The copy becomes a "
        + "token.)")]
    [InlineData("Double Down", "Enchantment",
        "Whenever you cast an outlaw spell, copy that spell. (Assassins, Mercenaries, Pirates, Rogues, and "
        + "Warlocks are outlaws. Copies of permanent spells become tokens.)")]
    [InlineData("Tawnos, the Toymaker", "Legendary Creature — Human Artificer",
        "Whenever you cast a Beast or Bird creature spell, you may copy it, except the copy is an artifact in "
        + "addition to its other types. (The copy becomes a token.)")]
    [InlineData("Silverquill Lecturer", "Creature — Kor Wizard",
        "Creature spells you cast have demonstrate. (Whenever you cast a creature spell, you may copy it. If "
        + "you do, choose an opponent to also copy it. Each copy becomes a token.)")]
    public void Classify_ATribesSpellCopied_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Any token of yours made a creature is a body like an animated artifact,
    // ruled 2026-10-27 on Halsin, Emerald Archdruid (Tokens, niente Buff).
    [InlineData("Halsin, Emerald Archdruid", "Legendary Creature — Elf Druid",
        "{1}: Until end of turn, target token you control becomes a green Bear creature with base power and "
        + "toughness 4/4 in addition to its other colors and types.\nChoose a Background (You can have a "
        + "Background as a second commander.)")]
    public void Classify_TheOctober27BuffPass_ATokenMadeACreature_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Ruled 2026-10-24. Any NONCREATURE card cast face down is a 2/2 body, like
    // the land (Gift of Doom tagged; Concealed Weapon and True Identity
    // realigned). You AND that player each creating is one for you too (Master of
    // Ceremonies, Sylvan Offering). Squad keeps its bodies (Sicarian Infiltrator,
    // a slip). A copy of a permanent on the battlefield is still a body: the
    // PERMANENT CARD veto must not reach Doppelgang or Extravagant Replication.
    [InlineData("Gift of Doom", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has deathtouch and indestructible.\nMorph—Sacrifice another "
        + "creature. (You may cast this card face down as a 2/2 creature for {3}. Turn it face up any time for "
        + "its morph cost.)\nAs this Aura is turned face up, you may attach it to a creature.")]
    [InlineData("Concealed Weapon", "Artifact — Equipment",
        "Equipped creature gets +3/+0.\nDisguise {2}{R} (You may cast this card face down for {3} as a 2/2 "
        + "creature with ward {2}. Turn it face up any time for its disguise cost.)\nWhen this Equipment is "
        + "turned face up, attach it to target creature you control.\nEquip {1}{R}")]
    [InlineData("True Identity", "Enchantment",
        "Whenever this enchantment or another permanent you control is turned face up, scry 1, then draw a "
        + "card. This ability triggers only once each turn.\nDisguise {W} (You may cast this card face down for "
        + "{3} as a 2/2 creature with ward {2}. Turn it face up any time for its disguise cost.)")]
    [InlineData("Master of Ceremonies", "Creature — Rhino Druid",
        "At the beginning of your upkeep, each opponent chooses money, friends, or secrets. For each player "
        + "who chose money, you and that player each create a Treasure token. For each player who chose "
        + "friends, you and that player each create a 1/1 green and white Citizen creature token. For each "
        + "player who chose secrets, you and that player each draw a card.")]
    [InlineData("Sylvan Offering", "Sorcery",
        "Choose an opponent. You and that player each create an X/X green Treefolk creature token.\nChoose an "
        + "opponent. You and that player each create X 1/1 green Elf Warrior creature tokens.")]
    [InlineData("Sicarian Infiltrator", "Artifact Creature — Human Soldier",
        "Flash\nSquad {2} (As an additional cost to cast this spell, you may pay {2} any number of times. When "
        + "this creature enters, create that many tokens that are copies of it.)\nBenediction of the Omnissiah — "
        + "When this creature enters, draw a card.")]
    [InlineData("Doppelgang", "Sorcery",
        "For each of X target permanents, create X tokens that are copies of that permanent.")]
    [InlineData("Extravagant Replication", "Enchantment",
        "At the beginning of your upkeep, create a token that's a copy of another target nonland permanent "
        + "you control.")]
    public void Classify_TheOctober24TokensPass_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Ruled 2026-10-24. A token copy of a nonland PERMANENT CARD from a graveyard
    // asks for no creature (Tamiyo, Compleated Sage, untagged by hand). A Vehicle
    // that becomes a creature on its own is not a body it makes, against 19
    // reviewed (Weatherlight Compleated a slip, War Balloon). The Treasure you and
    // an opponent each create is still no body (Bloodroot Apothecary).
    [InlineData("Tamiyo, Compleated Sage", "Legendary Planeswalker — Tamiyo",
        "Compleated ({G/U/P} can be paid with {G}, {U}, or 2 life. If life was paid, this planeswalker enters "
        + "with two fewer loyalty counters.)\n+1: Tap up to one target artifact or creature. It doesn't untap "
        + "during its controller's next untap step.\n−X: Exile target nonland permanent card with mana value X "
        + "from your graveyard. Create a token that's a copy of that card.\n−7: Create Tamiyo's Notebook, a "
        + "legendary colorless Book artifact token with \"Spells you cast cost {2} less to cast\" and \"{T}: Draw "
        + "a card.\"")]
    [InlineData("Weatherlight Compleated", "Legendary Artifact — Vehicle",
        "Flying\nAs long as Weatherlight Compleated has four or more phyresis counters on it, it's a Phyrexian "
        + "creature in addition to its other types.\nWhenever a creature you control dies, put a phyresis "
        + "counter on Weatherlight Compleated. Then draw a card if it has seven or more phyresis counters on "
        + "it. If it doesn't, scry 1.")]
    [InlineData("War Balloon", "Artifact — Vehicle",
        "Flying\n{1}: Put a fire counter on this Vehicle.\nAs long as this Vehicle has three or more fire "
        + "counters on it, it's an artifact creature.\nCrew 3 (Tap any number of creatures you control with "
        + "total power 3 or more: This Vehicle becomes an artifact creature until end of turn.)")]
    public void Classify_TheOctober24TokensPass_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-05 under the 2026-10-13 ruling (a land or artifact that
    // animates itself is a body): an artifact that BECOMES an X/X (Ebony Fly,
    // Chimeric Staff, Angel's Tomb, Riddleform), and the base power and toughness
    // after the word creature (Mimic; Dire Mimic, reviewed 11-03 without the tag,
    // is handed back with it).
    [InlineData("Ebony Fly", "Artifact",
        "This artifact enters tapped.\n{T}: Add {C}.\n{4}: Roll a d6. Until end of turn, you may have this "
        + "artifact become an X/X Insect artifact creature with flying, where X is the result.\nWhenever this "
        + "artifact attacks, another target attacking creature gains flying until end of turn.")]
    [InlineData("Mimic", "Artifact — Treasure",
        "{T}, Sacrifice this artifact: Add one mana of any color.\n{2}: This artifact becomes a Shapeshifter "
        + "artifact creature with base power and toughness 3/3 until end of turn.")]
    [InlineData("Dire Mimic", "Artifact — Treasure",
        "Flash\n{T}, Sacrifice this artifact: Add one mana of any color.\n{3}: This artifact becomes a "
        + "Shapeshifter artifact creature with base power and toughness 5/5 until end of turn.")]
    [InlineData("Chimeric Staff", "Artifact",
        "{X}: This artifact becomes an X/X Construct artifact creature until end of turn.")]
    [InlineData("Riddleform", "Enchantment",
        "Whenever you cast a noncreature spell, you may have this enchantment become a 3/3 Sphinx creature "
        + "with flying in addition to its other types until end of turn.\n{2}{U}: Scry 1. (Look at the top card "
        + "of your library. You may put that card on the bottom.)")]
    [InlineData("Angel's Tomb", "Artifact",
        "Whenever a creature you control enters, you may have this artifact become a 3/3 white Angel artifact "
        + "creature with flying until end of turn.")]
    public void Classify_TheNovember5Readings_AnArtifactThatAnimatesItself_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // An X that counts your commanders is a cube that never has one (Cactus
    // Preserve, reviewed untagged).
    [InlineData("Cactus Preserve", "Land — Desert",
        "This land enters tapped.\n{T}: Add one mana of any type that a land you control could produce.\n{3}: "
        + "Until end of turn, this land becomes an X/X green Plant creature with reach, where X is the greatest "
        + "mana value among your commanders. It's still a land.")]
    public void Classify_TheNovember5Readings_ACommandersXAnimation_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-05 under the 2026-09-25 ruling (a noncreature turned into a 0/0
    // creature with counters is a body): Tawnos's Tinkering, Tokens + Buff by
    // hand, and the cards that word it the same way.
    [InlineData("Tawnos's Tinkering", "Instant",
        "Put two +1/+1 counters on target artifact, creature, or land you control. Untap that permanent. If "
        + "it isn't a creature, it becomes a 0/0 creature in addition to its other types.")]
    [InlineData("Donatello, Mutant Mechanic", "Legendary Creature — Mutant Ninja Turtle",
        "{T}: Put three +1/+1 counters on target artifact you control. If it isn't a creature, it becomes a "
        + "0/0 Robot creature in addition to its other types. Activate only as a sorcery.\nWhenever an artifact "
        + "you control is put into a graveyard from the battlefield, if it had counters on it, put those "
        + "counters on up to one target artifact or creature you control.")]
    [InlineData("Pizza Face, Gastromancer", "Legendary Artifact Creature — Food Mutant",
        "When Pizza Face enters, create a Food token.\nDisappear — At the beginning of your end step, if a "
        + "permanent left the battlefield under your control this turn, put three +1/+1 counters on up to one "
        + "other target artifact or creature. If it isn't a creature, it becomes a 0/0 Mutant creature in "
        + "addition to its other types.\n{10}, {T}, Sacrifice Pizza Face: You gain 15 life.")]
    [InlineData("Does Machines", "Enchantment — Class",
        "(Gain the next level as a sorcery to add its ability.)\nWhen this Class enters, mill two cards, draw "
        + "two cards, then discard two cards.\n{1}{U}: Level 2\nWhen this Class becomes level 2, return up to two "
        + "target artifact cards from your graveyard to your hand.\n{4}{U}: Level 3\nAt the beginning of combat "
        + "on your turn, put three +1/+1 counters on target artifact you control. If it isn't a creature, it "
        + "becomes a 0/0 Robot creature in addition to its other types.")]
    public void Classify_TheNovember5Readings_CountersOnAPermanentThatMayNotBeACreature_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-05 under the 2026-09-24 rule: the decayed reminder, sacrifice
    // it at end of combat, is the token's own life and no repeat of the ability. A
    // creature making one decayed Zombie once is not Tokens (Falcon Abomination,
    // reviewed untagged).
    [InlineData("Falcon Abomination", "Creature — Zombie Bird",
        "Flying\nWhen this creature enters, create a 2/2 black Zombie creature token with decayed. (It can't "
        + "block. When it attacks, sacrifice it at end of combat.)")]
    [InlineData("Hobbling Zombie", "Creature — Zombie",
        "Deathtouch\nWhen this creature dies, create a 2/2 black Zombie creature token with decayed. (It can't "
        + "block. When it attacks, sacrifice it at end of combat.)")]
    public void Classify_TheNovember5Readings_OneDecayedZombieOnce_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // ...while a decayed maker on a repeating trigger keeps the tag.
    [InlineData("Poppet Stitcher // Poppet Factory", "Creature — Human Wizard // Artifact",
        "Whenever you cast an instant or sorcery spell, create a 2/2 black Zombie creature token with "
        + "decayed. (It can't block. When it attacks, sacrifice it at end of combat.)\nAt the beginning of your "
        + "upkeep, if you control three or more creature tokens, you may transform this creature.\nCreature "
        + "tokens you control lose all abilities and have base power and toughness 3/3.\nAt the beginning of "
        + "your upkeep, you may transform this artifact.")]
    [InlineData("Jadar, Ghoulcaller of Nephalia", "Legendary Creature — Human Wizard",
        "At the beginning of your end step, if you control no creatures with decayed, create a 2/2 black "
        + "Zombie creature token with decayed. (It can't block. When it attacks, sacrifice it at end of "
        + "combat.)")]
    public void Classify_TheNovember5Readings_ADecayedMakerThatRepeats_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-12: a die's table rows belong to the roll, so a token copy made
    // on Delina's attack trigger, one line below the roll, is made on every
    // attack.
    [InlineData("Delina, Wild Mage", "Legendary Creature — Elf Shaman",
        "Whenever Delina attacks, choose target creature you control, then roll a d20.\n1—14 | Create a tapped "
        + "and attacking token that's a copy of that creature, except it's not legendary and it has \"At end of "
        + "combat, exile this token.\"\n15—20 | Create one of those tokens. You may roll again.")]
    public void Classify_TheNovember12Readings_ADieRowUnderARepeatingTrigger_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-12: a cost that sacrifices ANOTHER member of a tribe is the
    // trigger on another in a cost's clothes (Cleaver Skaab, untagged by hand).
    [InlineData("Cleaver Skaab", "Creature — Zombie Horror",
        "{3}, {T}, Sacrifice another Zombie: Create two tokens that are copies of the sacrificed creature.")]
    public void Classify_TheNovember12Readings_ACostThatSacrificesAnotherOfATribe_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-11-12: the bodies a creature makes as it enters and as it dies are
    // counted together, as encore's are (Specimen Collector, two plus one).
    [InlineData("Specimen Collector", "Creature — Vedalken Wizard",
        "When this creature enters, create a 1/1 green Squirrel creature token and a 0/3 blue Crab creature "
        + "token.\nWhen this creature dies, create a token that's a copy of target token you control.")]
    public void Classify_TheNovember12Readings_BodiesOfOneLifeCountedTogether_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // 2026-11-24: an animated land (Crawling Barrens) is a body; Volo copies a
    // creature spell that doesn't share a creature type, which is not tribal.
    [InlineData("Crawling Barrens", "Land",
        "{T}: Add {C}.\n{4}: Put two +1/+1 counters on this land. Then you may have it become a 0/0 Elemental "
        + "creature until end of turn. It's still a land.")]
    [InlineData("Volo, Guide to Monsters", "Legendary Creature — Human Wizard",
        "Whenever you cast a creature spell that doesn't share a creature type with a creature you control or "
        + "a creature card in your graveyard, copy that spell. (A copy of a creature spell becomes a token.)")]
    public void Classify_TheNovember24Readings_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // 2026-11-24: Jace, Mirror Mage copies itself, a planeswalker, not a creature
    // body.
    [InlineData("Jace, Mirror Mage", "Legendary Planeswalker — Jace",
        "Kicker {2}\nWhen Jace enters, if Jace was kicked, create a token that's a copy of Jace, except it's "
        + "not legendary and its starting loyalty is 1.\n+1: Scry 2.\n0: Draw a card and reveal it. Remove a "
        + "number of loyalty counters equal to that card's mana value from Jace.")]
    public void Classify_TheNovember24Readings_ACopyOfAPlaneswalker_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-12-06: an enchantment that calls itself 'this permanent' and
    // animates itself (the Hidden, Opal and Veiled cycles, 17 of 17 by hand;
    // Veiled Sentry with no printed size); one trigger on 'enters or dies' makes
    // its bodies twice (Goblin Marshal, two plus two). Ruled 2026-12-08: every
    // enchantment or artifact made a creature (Opalescence by hand, Titania's Song
    // handed back).
    [InlineData("Hidden Ancients", "Enchantment",
        "When an opponent casts an enchantment spell, if this permanent is an enchantment, it becomes a 5/5 "
        + "Treefolk creature.")]
    [InlineData("Veiled Sentry", "Enchantment",
        "When an opponent casts a spell, if this permanent is an enchantment, it becomes an Illusion creature "
        + "with power and toughness each equal to that spell's mana value.")]
    [InlineData("Goblin Marshal", "Creature — Goblin Warrior",
        "Echo {4}{R}{R} (At the beginning of your upkeep, if this came under your control since the beginning "
        + "of your last upkeep, sacrifice it unless you pay its echo cost.)\nWhen this creature enters or dies, "
        + "create two 1/1 red Goblin creature tokens.")]
    [InlineData("Opalescence", "Enchantment",
        "Each other non-Aura enchantment is a creature in addition to its other types and has base power and "
        + "base toughness each equal to its mana value.")]
    [InlineData("Titania's Song", "Enchantment",
        "Each noncreature artifact loses all abilities and becomes an artifact creature with power and "
        + "toughness each equal to its mana value. If this enchantment leaves the battlefield, this effect "
        + "continues until end of turn.")]
    public void Classify_TheDecember6Readings_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // 2026-12-06: 'enters or dies, create a' token is two bodies, still under
    // three (Mogg War Marshal; 5 of 5 reviewed untagged).
    [InlineData("Mogg War Marshal", "Creature — Goblin Warrior",
        "Echo {1}{R} (At the beginning of your upkeep, if this came under your control since the beginning of "
        + "your last upkeep, sacrifice it unless you pay its echo cost.)\nWhen this creature enters or dies, "
        + "create a 1/1 red Goblin creature token.")]
    public void Classify_TheDecember6Readings_OneBodyOnEntersOrDies_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Read 2026-12-12: an enchantment that animates itself with no printed
    // size (Beorn's Hospitality, under the 2026-10-15 enchantment ruling, 5 of 5
    // reviewed tagged), and a trigger on every player's turn or spell that hands
    // its bodies to 'that player' or 'they', who is you as well (Infernal Genesis,
    // Nantuko Shrine, under the 2026-10-15 'each player includes you').
    [InlineData("Beorn's Hospitality", "Enchantment",
        "Landfall — Whenever a land you control enters, put a +1/+1 counter on target creature you "
        + "control.\n{5}{G}{G}: This enchantment becomes a Bear creature in addition to its other types and "
        + "gains \"This creature's power and toughness are each equal to the number of lands you control.\" (This "
        + "effect doesn't end.)")]
    [InlineData("Infernal Genesis", "Enchantment",
        "At the beginning of each player's upkeep, that player mills a card. Then they create X 1/1 black "
        + "Minion creature tokens, where X is the milled card's mana value.")]
    [InlineData("Nantuko Shrine", "Enchantment",
        "Whenever a player casts a spell, that player creates X 1/1 green Squirrel creature tokens, where X "
        + "is the number of cards in all graveyards with the same name as that spell.")]
    public void Classify_TheDecember12Readings_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // The 2026-12-12 reading of 'that player creates' stays on a trigger of EVERY
    // player: after a target (Mogg Infestation) the bodies are the target's.
    [InlineData("Mogg Infestation", "Sorcery",
        "Destroy all creatures target player controls. For each creature that died this way, that player "
        + "creates two 1/1 red Goblin creature tokens.")]
    public void Classify_TheDecember12Readings_ThatPlayerAfterATarget_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Ruled 2026-12-17: a noncreature card that transforms into a creature is no
    // body besides the card. Its creature face is the card itself, which the
    // counts already take as a creature, since the macro type reads every face of
    // the type line (58 of 59 reviewed untagged when ruled; Skin Invasion, the one
    // tagged, overturned). An Aura, a Saga and a battle.
    [InlineData("Skin Invasion // Skin Shedder", "Enchantment — Aura // Creature — Insect Horror",
        "Enchant creature\nEnchanted creature attacks each combat if able.\nWhen enchanted creature dies, "
        + "return this card to the battlefield transformed under your control.")]
    [InlineData("Kumano Faces Kakkazan // Etching of Kumano", "Enchantment — Saga // Enchantment Creature — Human Shaman",
        "(As this Saga enters and after your draw step, add a lore counter.)\nI — This Saga deals 1 damage to "
        + "each opponent and each planeswalker they control.\nII — When you next cast a creature spell this "
        + "turn, that creature enters with an additional +1/+1 counter on it.\nIII — Exile this Saga, then "
        + "return it to the battlefield transformed under your control.\nHaste\nIf a creature dealt damage this "
        + "turn by a source you controlled would die, exile it instead.")]
    [InlineData("Invasion of Karsus // Refraction Elemental", "Battle — Siege // Creature — Elemental",
        "(As a Siege enters, choose an opponent to protect it. You and others can attack it. When it's "
        + "defeated, exile it, then cast it transformed.)\nWhen this Siege enters, it deals 3 damage to each "
        + "creature and each planeswalker.\nWard—Pay 2 life.\nWhenever you cast a spell, this creature deals 2 "
        + "damage to each opponent.")]
    public void Classify_TheDecember17Ruling_ANoncreatureCardThatTransformsIntoACreature_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Lands animated by a basic land type are lands all the same, and so are the
    // lands of a target player, who may be you.
    [InlineData("Ambush Commander", "Creature — Elf",
        "Forests you control are 1/1 green Elf creatures that are still lands.\n{1}{G}, Sacrifice an Elf: "
        + "Target creature gets +3/+3 until end of turn.")]
    [InlineData("Living Lands", "Enchantment",
        "All Forests are 1/1 creatures that are still lands.")]
    [InlineData("Jolrael, Empress of Beasts", "Legendary Creature — Human Spellshaper",
        "{2}{G}, {T}, Discard two cards: All lands target player controls become 3/3 creatures until end of "
        + "turn. They're still lands.")]
    // The controller of any creature is each player, you included, and the
    // creature an Aura enchants is put on your own.
    [InlineData("Dual Nature", "Enchantment",
        "Whenever a nontoken creature enters, its controller creates a token that's a copy of that "
        + "creature.\nWhenever a nontoken creature leaves the battlefield, exile all tokens with the same name "
        + "as that creature.\nWhen this enchantment leaves the battlefield, exile all tokens created with this "
        + "enchantment.")]
    [InlineData("Parallel Evolution", "Sorcery",
        "For each creature token on the battlefield, its controller creates a token that's a copy of that "
        + "creature.\nFlashback {4}{G}{G}{G} (You may cast this card from your graveyard for its flashback cost. "
        + "Then exile it.)")]
    [InlineData("Druid's Call", "Enchantment — Aura",
        "Enchant creature\nWhenever enchanted creature is dealt damage, its controller creates that many 1/1 "
        + "green Squirrel creature tokens.")]
    // A creature spell or another kind still asks for a creature, as Nahiri's
    // creature or Equipment card does.
    [InlineData("The Everforger", "Legendary Artifact Creature — Construct",
        "Rulebreaker — A deck with this commander can have artifact creature and Equipment cards of any color "
        + "identity and any basic land cards.\nWhenever you cast an artifact creature or Equipment spell, you "
        + "may copy that spell. Do this only once each turn. (The copy becomes a token.)")]
    // Populate beside a fog is one body from a noncreature card, which is enough.
    [InlineData("Druid's Deliverance", "Instant",
        "Prevent all combat damage that would be dealt to you this turn. Populate. (Create a token that's a "
        + "copy of a creature token you control.)")]
    public void Classify_TheDecember20Readings_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A creature that animates one target Forest as it enters makes one body once,
    // like one target land.
    [InlineData("Awakener Druid", "Creature — Human Druid",
        "When this creature enters, target Forest becomes a 4/5 green Treefolk creature for as long as this "
        + "creature remains on the battlefield. It's still a land.")]
    public void Classify_TheDecember20Readings_ACreatureAnimatingOneForestOnce_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // The card belongs to the second of the two tribes and sets the trigger off by
    // itself.
    [InlineData("Boss Uramon, Shadow's Reach", "Legendary Creature — Human Rogue",
        "Shadow (This creature can block or be blocked by only creatures with shadow.)\nAttacking Ninjas and "
        + "Rogues you control have deathtouch.\nWhenever one or more Ninjas and/or Rogues you control deal "
        + "combat damage to a player, create a 1/1 black Rat Rogue creature token.")]
    public void Classify_TheDecember23Reading_ATriggerOnEitherOfTwoTribes_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // Awaken animates a land for good.
    [InlineData("Clutch of Currents", "Sorcery",
        "Return target creature to its owner's hand.\nAwaken 3—{4}{U} (If you cast this spell for {4}{U}, also "
        + "put three +1/+1 counters on target land you control and it becomes a 0/0 Elemental creature with "
        + "haste. It's still a land.)")]
    [InlineData("Mire's Malice", "Sorcery",
        "Target opponent discards two cards.\nAwaken 3—{5}{B} (If you cast this spell for {5}{B}, also put "
        + "three +1/+1 counters on target land you control and it becomes a 0/0 Elemental creature with haste. "
        + "It's still a land.)")]
    [InlineData("Roil Spout", "Sorcery",
        "Put target creature on top of its owner's library.\nAwaken 4—{4}{W}{U} (If you cast this spell for "
        + "{4}{W}{U}, also put four +1/+1 counters on target land you control and it becomes a 0/0 Elemental "
        + "creature with haste. It's still a land.)")]
    [InlineData("Ruinous Path", "Sorcery",
        "Destroy target creature or planeswalker.\nAwaken 4—{5}{B}{B} (If you cast this spell for {5}{B}{B}, "
        + "also put four +1/+1 counters on target land you control and it becomes a 0/0 Elemental creature with "
        + "haste. It's still a land.)")]
    [InlineData("Sheer Drop", "Sorcery",
        "Destroy target tapped creature.\nAwaken 3—{5}{W} (If you cast this spell for {5}{W}, also put three "
        + "+1/+1 counters on target land you control and it becomes a 0/0 Elemental creature with haste. It's "
        + "still a land.)")]
    public void Classify_TheDecember24Reading_Awaken_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A body like the land that animates itself: by a loyalty ability, during your
    // turn, or while it has loyalty counters.
    [InlineData("Gideon Jura", "Legendary Planeswalker — Gideon",
        "+2: During target opponent's next turn, creatures that player controls attack Gideon Jura if "
        + "able.\n−2: Destroy target tapped creature.\n0: Until end of turn, Gideon Jura becomes a 6/6 Human "
        + "Soldier creature that's still a planeswalker. Prevent all damage that would be dealt to him this "
        + "turn.")]
    [InlineData("Gideon, the Oathsworn", "Legendary Planeswalker — Gideon",
        "Whenever you attack with two or more non-Gideon creatures, put a +1/+1 counter on each of those "
        + "creatures.\n+2: Until end of turn, Gideon becomes a 5/5 white Soldier creature that's still a "
        + "planeswalker. Prevent all damage that would be dealt to him this turn. (He can't attack if he was "
        + "cast this turn.)\n−9: Exile Gideon and each creature your opponents control.")]
    [InlineData("Gideon, Champion of Justice", "Legendary Planeswalker — Gideon",
        "+1: Put a loyalty counter on Gideon for each creature target opponent controls.\n0: Until end of "
        + "turn, Gideon becomes a Human Soldier creature with power and toughness each equal to the number of "
        + "loyalty counters on him and gains indestructible. He's still a planeswalker. Prevent all damage that "
        + "would be dealt to him this turn.\n−15: Exile all other permanents.")]
    [InlineData("Gideon Blackblade", "Legendary Planeswalker — Gideon",
        "During your turn, Gideon Blackblade is a 4/4 Human Soldier creature with indestructible that's still "
        + "a planeswalker.\nPrevent all damage that would be dealt to Gideon Blackblade during your turn.\n+1: Up "
        + "to one other target creature you control gains your choice of vigilance, lifelink, or indestructible "
        + "until end of turn.\n−6: Exile target nonland permanent.")]
    [InlineData("Kaito, Bane of Nightmares", "Legendary Planeswalker — Kaito",
        "Ninjutsu {1}{U}{B} ({1}{U}{B}, Return an unblocked attacker you control to hand: Put this card onto "
        + "the battlefield from your hand tapped and attacking.)\nDuring your turn, as long as Kaito has one or "
        + "more loyalty counters on him, he's a 3/4 Ninja creature and has hexproof.\n+1: You get an emblem with "
        + "\"Ninjas you control get +1/+1.\"\n0: Surveil 2. Then draw a card for each opponent who lost life this "
        + "turn.\n−2: Tap target creature. Put two stun counters on it.")]
    [InlineData("Grand Master of Flowers", "Legendary Planeswalker — Bahamut",
        "As long as Grand Master of Flowers has seven or more loyalty counters on him, he's a 7/7 Dragon God "
        + "creature with flying and indestructible.\n+1: Target creature without first strike, double strike, or "
        + "vigilance can't attack or block until your next turn.\n+1: Search your library and/or graveyard for a "
        + "card named Monk of the Open Hand, reveal it, and put it into your hand. If you search your library "
        + "this way, shuffle.")]
    [InlineData("Sarkhan, the Dragonspeaker", "Legendary Planeswalker — Sarkhan",
        "+1: Until end of turn, Sarkhan becomes a legendary 4/4 red Dragon creature with flying, "
        + "indestructible, and haste. (He doesn't lose loyalty while he's not a planeswalker.)\n−3: Sarkhan "
        + "deals 4 damage to target creature.\n−6: You get an emblem with \"At the beginning of your draw step, "
        + "draw two additional cards\" and \"At the beginning of your end step, discard your hand.\"")]
    public void Classify_APlaneswalkerThatBecomesACreature_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // A copy of a creature you already have adds no body.
    [InlineData("Oko, the Trickster", "Legendary Planeswalker — Oko",
        "+1: Put two +1/+1 counters on up to one target creature you control.\n0: Until end of turn, Oko "
        + "becomes a copy of target creature you control. Prevent all damage that would be dealt to him this "
        + "turn.\n−7: Until end of turn, each creature you control has base power and toughness 10/10 and gains "
        + "trample.")]
    public void Classify_APlaneswalkerThatBecomesACopyOfYourCreature_IsNotTokens(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }

    [Theory]
    // The token leaves at the end of the combat, but one comes at every attack.
    [InlineData("Gyrus, Waker of Corpses", "Legendary Creature — Hydra",
        "Gyrus enters with a number of +1/+1 counters on it equal to the amount of mana spent to cast "
        + "it.\nWhenever Gyrus attacks, you may exile target creature card with lesser power from your "
        + "graveyard. If you do, create a token that's a copy of that card and that's tapped and attacking. "
        + "Exile the token at end of combat.")]
    [InlineData("Sauron, the Necromancer", "Legendary Creature — Avatar Horror",
        "Menace\nWhenever Sauron attacks, exile target creature card from your graveyard. Create a tapped and "
        + "attacking token that's a copy of that card, except it's a 3/3 black Wraith with menace. At the "
        + "beginning of the next end step, exile that token unless Sauron is your Ring-bearer.")]
    public void Classify_ACopyOfACardInTheGraveyardOnEveryAttack_IsTokens(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Tokens));
        Assert.True(result.HasFlag(CardEffect.Reanimate));
    }

    [Theory]
    // Ruled 2026-12-25: the creature is one of yours, traded for a better body.
    [InlineData("Sarkhan the Mad", "Legendary Planeswalker — Sarkhan",
        "0: Reveal the top card of your library and put it into your hand. Sarkhan deals damage to himself "
        + "equal to that card's mana value.\n−2: Target creature's controller sacrifices it, then that player "
        + "creates a 5/5 red Dragon creature token with flying.\n−4: Each Dragon creature you control deals "
        + "damage equal to its power to target player or planeswalker.")]
    [InlineData("Mercy Killing", "Instant",
        "Target creature's controller sacrifices it, then creates X 1/1 green and white Elf Warrior creature "
        + "tokens, where X is that creature's power.")]
    public void Classify_TheDecember25Ruling_ACreatureSacrificedByItsControllerForABetterBody_IsTokens(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tokens));
    }
}
