using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // Yours, theirs, any permanent, also beside the card's own death or the equipped creature's.
    [InlineData("Blood Artist", "Creature — Vampire",
        "Whenever this creature or another creature dies, target player loses 1 life and you gain 1 life.")]
    [InlineData("Grave Pact", "Enchantment",
        "Whenever a creature you control dies, each other player sacrifices a creature of their choice.")]
    [InlineData("Massacre Wurm", "Creature — Phyrexian Wurm",
        "When this creature enters, creatures your opponents control get -2/-2 until end of turn.\nWhenever a "
        + "creature an opponent controls dies, that player loses 2 life.")]
    [InlineData("Skullclamp", "Artifact — Equipment",
        "Equipped creature gets +1/-1.\nWhenever equipped creature dies, draw two cards.\nEquip {1}")]
    [InlineData("Goblin Sharpshooter", "Creature — Goblin",
        "This creature doesn't untap during your untap step.\nWhenever a creature dies, untap this "
        + "creature.\n{T}: This creature deals 1 damage to any target.")]
    [InlineData("Valkyrie's Call", "Enchantment",
        "Whenever a nontoken, non-Angel creature you control dies, return that card to the battlefield under "
        + "its owner's control with a +1/+1 counter on it. It has flying and is an Angel in addition to its "
        + "other types.")]
    [InlineData("Slimefoot, the Stowaway", "Legendary Creature — Fungus",
        "Whenever a Saproling you control dies, Slimefoot deals 1 damage to each opponent and you gain 1 "
        + "life.\n{4}: Create a 1/1 green Saproling creature token.")]
    [InlineData("Gift of Compleation", "Enchantment",
        "When this enchantment enters, incubate 3. (Create an Incubator token with three +1/+1 counters on it "
        + "and \"{2}: Transform this token.\" It transforms into a 0/0 Phyrexian artifact creature.)\nWhenever a "
        + "Phyrexian you control dies, surveil 1. (Look at the top card of your library. You may put that card "
        + "into your graveyard.)")]
    [InlineData("Jenova, Ancient Calamity", "Legendary Creature — Alien",
        "At the beginning of combat on your turn, put a number of +1/+1 counters equal to Jenova's power on "
        + "up to one other target creature. That creature becomes a Mutant in addition to its other "
        + "types.\nWhenever a Mutant you control dies during your turn, you draw cards equal to its power.")]
    public void Classify_OthersDying_IsDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // An artifact, an enchantment or a land.
    [InlineData("Disciple of the Vault", "Creature — Human Cleric",
        "Whenever an artifact is put into a graveyard from the battlefield, you may have target opponent lose "
        + "1 life.")]
    [InlineData("Titania, Protector of Argoth", "Legendary Creature — Elemental",
        "When Titania enters, return target land card from your graveyard to the battlefield.\nWhenever a land "
        + "you control is put into a graveyard from the battlefield, create a 5/3 green Elemental creature "
        + "token.")]
    [InlineData("Liability", "Enchantment",
        "Whenever a nontoken permanent is put into a player's graveyard from the battlefield, that player "
        + "loses 1 life.")]
    // Every creature is a Food here.
    [InlineData("Ygra, Eater of All", "Legendary Creature — Elemental Cat",
        "Ward—Sacrifice a Food.\nOther creatures are Food artifacts in addition to their other types and have "
        + "\"{2}, {T}, Sacrifice this permanent: You gain 3 life.\"\nWhenever a Food is put into a graveyard from "
        + "the battlefield, put two +1/+1 counters on Ygra.")]
    public void Classify_OthersPutIntoAGraveyard_IsDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // By you or by anybody, of any type.
    [InlineData("Mayhem Devil", "Creature — Devil",
        "Whenever a player sacrifices a permanent, this creature deals 1 damage to any target.")]
    [InlineData("Mazirek, Kraul Death Priest", "Legendary Creature — Insect Shaman",
        "Flying\nWhenever a player sacrifices another permanent, put a +1/+1 counter on each creature you "
        + "control.")]
    [InlineData("Tergrid, God of Fright // Tergrid's Lantern", "Legendary Creature — God // Legendary Artifact",
        "Menace\nWhenever an opponent sacrifices a nontoken permanent or discards a permanent card, you may "
        + "put that card from a graveyard onto the battlefield under your control.\n{T}: Target player loses 3 "
        + "life unless they sacrifice a nonland permanent of their choice or discard a card.\n{3}{B}: Untap "
        + "Tergrid's Lantern.")]
    [InlineData("Jaws, Relentless Predator", "Legendary Creature — Shark",
        "Trample, haste\nWhenever Jaws deals combat damage to a player, create that many Blood tokens. "
        + "(They're artifacts with \"{1}, {T}, Discard a card, Sacrifice this token: Draw a card.\")\nWhenever a "
        + "noncreature artifact is sacrificed or destroyed, Jaws deals 1 damage to each opponent.")]
    // An artifact or a token of any type, the card itself or another creature, and
    // one type beside a creature's death.
    [InlineData("Biotech Specialist", "Creature — Insect Scientist",
        "When this creature enters, create a Lander token. (It's an artifact with \"{2}, {T}, Sacrifice this "
        + "token: Search your library for a basic land card, put it onto the battlefield tapped, then "
        + "shuffle.\")\nWhenever you sacrifice an artifact, this creature deals 2 damage to target opponent.")]
    [InlineData("Mirkwood Bats", "Creature — Bat",
        "Flying\nWhenever you create or sacrifice a token, each opponent loses 1 life.")]
    [InlineData("Kingpin, Wilson Fisk", "Legendary Creature — Human Villain",
        "Menace\nWhenever you sacrifice Kingpin or another creature, create two Treasure tokens. This ability "
        + "triggers only once each turn. (They're artifacts with \"{T}, Sacrifice this token: Add one mana of "
        + "any color.\")")]
    [InlineData("Ulvenwald Mysteries", "Enchantment",
        "Whenever a nontoken creature you control dies, investigate. (Create a Clue token. It's an artifact "
        + "with \"{2}, Sacrifice this token: Draw a card.\")\nWhenever you sacrifice a Clue, create a 1/1 white "
        + "Human Soldier creature token.")]
    public void Classify_EachSacrifice_IsDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // Morbid, a count of them, what was sacrificed, or their return.
    [InlineData("Brimstone Volley", "Instant",
        "Brimstone Volley deals 3 damage to any target.\nMorbid — Brimstone Volley deals 5 damage instead if a "
        + "creature died this turn.")]
    [InlineData("Tragic Slip", "Instant",
        "Target creature gets -1/-1 until end of turn.\nMorbid — That creature gets -13/-13 until end of turn "
        + "instead if a creature died this turn.")]
    [InlineData("Season of Loss", "Sorcery",
        "Choose up to five {P} worth of modes. You may choose the same mode more than once.\n{P} — Each player "
        + "sacrifices a creature of their choice.\n{P}{P} — Draw a card for each creature that died under your "
        + "control this turn.\n{P}{P}{P} — Each opponent loses X life, where X is the number of creature cards "
        + "in your graveyard.")]
    [InlineData("The Balrog, Durin's Bane", "Legendary Creature — Avatar Demon",
        "This spell costs {1} less to cast for each permanent sacrificed this turn.\nHaste\nThe Balrog can't be "
        + "blocked except by legendary creatures.\nWhen The Balrog dies, destroy target artifact or creature an "
        + "opponent controls.")]
    [InlineData("Brought Back", "Instant",
        "Choose up to two target permanent cards in your graveyard that were put there from the battlefield "
        + "this turn. Return them to the battlefield tapped.")]
    [InlineData("Faith's Reward", "Instant",
        "Return to the battlefield all permanent cards in your graveyard that were put there from the "
        + "battlefield this turn.")]
    [InlineData("Caller of the Claw", "Creature — Elf",
        "Flash\nWhen this creature enters, create a 2/2 green Bear creature token for each nontoken creature "
        + "put into your graveyard from the battlefield this turn.")]
    [InlineData("Bitter Ordeal", "Sorcery",
        "Search target player's library for a card and exile it. Then that player shuffles.\nGravestorm (When "
        + "you cast this spell, copy it for each permanent put into a graveyard this turn. You may choose new "
        + "targets for the copies.)")]
    [InlineData("Thrilling Encore", "Instant",
        "Put onto the battlefield under your control all creature cards in all graveyards that were put there "
        + "from the battlefield this turn.")]
    public void Classify_TheDeadOfThisTurn_IsDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // The payoff is given to all your creatures.
    [InlineData("Mikaeus, the Unhallowed", "Legendary Creature — Zombie Cleric",
        "Intimidate (This creature can't be blocked except by artifact creatures and/or creatures that share "
        + "a color with it.)\nWhenever a Human deals damage to you, destroy it.\nOther non-Human creatures you "
        + "control get +1/+1 and have undying. (When a creature with undying dies, if it had no +1/+1 counters "
        + "on it, return it to the battlefield under its owner's control with a +1/+1 counter on it.)")]
    [InlineData("Showstopper", "Instant",
        "Until end of turn, creatures you control gain \"When this creature dies, it deals 2 damage to target "
        + "creature an opponent controls.\"")]
    public void Classify_ATeamWorthMoreDead_IsDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // The type is asked of the dead or of your board, or the tokens the card makes do not count.
    [InlineData("Siege Veteran", "Creature — Human Soldier",
        "At the beginning of combat on your turn, put a +1/+1 counter on target creature you "
        + "control.\nWhenever another nontoken Soldier you control dies, create a 1/1 colorless Soldier artifact "
        + "creature token.")]
    [InlineData("Avacyn's Collar", "Artifact — Equipment",
        "Equipped creature gets +1/+0 and has vigilance.\nWhenever equipped creature dies, if it was a Human, "
        + "create a 1/1 white Spirit creature token with flying.\nEquip {2}")]
    [InlineData("Oathkeeper, Takeno's Daisho", "Legendary Artifact — Equipment",
        "Equipped creature gets +3/+1.\nWhenever equipped creature dies, return that card to the battlefield "
        + "under your control if it's a Samurai card.\nWhen Oathkeeper is put into a graveyard from the "
        + "battlefield, exile equipped creature.\nEquip {2}")]
    [InlineData("Relic Vial", "Artifact",
        "{2}, {T}, Sacrifice a creature: Draw a card.\nAs long as you control a Cleric, this artifact has "
        + "\"Whenever a creature you control dies, each opponent loses 1 life and you gain 1 life.\"")]
    public void Classify_ATribesDeath_IsNotDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // A resource token, a Desert, or a creature type the card makes itself; each
    // one, a number of them, or one this turn.
    [InlineData("Captain Lannery Storm", "Legendary Creature — Human Pirate",
        "Haste\nWhenever Captain Lannery Storm attacks, create a Treasure token. (It's an artifact with \"{T}, "
        + "Sacrifice this token: Add one mana of any color.\")\nWhenever you sacrifice a Treasure, Captain "
        + "Lannery Storm gets +1/+0 until end of turn.")]
    [InlineData("Nuka-Cola Vending Machine", "Artifact",
        "{1}, {T}: Create a Food token. (It's an artifact with \"{2}, {T}, Sacrifice this token: You gain 3 "
        + "life.\")\nWhenever you sacrifice a Food, create a tapped Treasure token. (It's an artifact with \"{T}, "
        + "Sacrifice this token: Add one mana of any color.\")")]
    [InlineData("Camellia, the Seedmiser", "Legendary Creature — Squirrel Warlock",
        "Menace\nOther Squirrels you control have menace.\nWhenever you sacrifice one or more Foods, create a "
        + "1/1 green Squirrel creature token.\n{2}, Forage: Put a +1/+1 counter on each other Squirrel you "
        + "control. (To forage, exile three cards from your graveyard or sacrifice a Food.)")]
    [InlineData("Briarbridge Patrol", "Creature — Human Warrior",
        "Whenever this creature deals damage to one or more creatures, investigate. (Create a Clue token. "
        + "It's an artifact with \"{2}, Sacrifice this token: Draw a card.\")\nAt the beginning of each end step, "
        + "if you sacrificed three or more Clues this turn, you may put a creature card from your hand onto the "
        + "battlefield.")]
    [InlineData("Elanor Gardner", "Legendary Creature — Halfling Scout",
        "When Elanor enters, create a Food token.\nAt the beginning of your end step, if you sacrificed a Food "
        + "this turn, you may search your library for a basic land card, put that card onto the battlefield "
        + "tapped, then shuffle.")]
    [InlineData("Desert Warfare", "Enchantment",
        "Whenever you sacrifice a Desert and whenever a Desert card is put into your graveyard from your hand "
        + "or library, put that card onto the battlefield under your control at the beginning of your next end "
        + "step.\nAt the beginning of combat on your turn, if you control five or more Deserts, create that many "
        + "1/1 red, green, and white Sand Warrior creature tokens. They gain haste.")]
    [InlineData("Writhing Chrysalis", "Creature — Eldrazi Drone",
        "Devoid (This card has no color.)\nWhen you cast this spell, create two 0/1 colorless Eldrazi Spawn "
        + "creature tokens with \"Sacrifice this token: Add {C}.\"\nReach\nWhenever you sacrifice another Eldrazi, "
        + "put a +1/+1 counter on this creature.")]
    // Your Clue going to the graveyard is its sacrifice in other words.
    [InlineData("Teysa, Opulent Oligarch", "Legendary Creature — Human Advisor",
        "Deathtouch\nAt the beginning of your end step, investigate for each opponent who lost life this "
        + "turn.\nWhenever a Clue you control is put into a graveyard from the battlefield, create a 1/1 white "
        + "and black Spirit creature token with flying. This ability triggers only once each turn.")]
    public void Classify_TheSacrificeOfOneType_IsNotDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }

    [Theory]
    // The card's own death or sacrifice, the enchanted creature's, one it killed, a tribe's; what leaves
    // the battlefield in any way; making somebody sacrifice.
    [InlineData("Solemn Simulacrum", "Artifact Creature — Golem",
        "When this creature enters, you may search your library for a basic land card, put that card onto the "
        + "battlefield tapped, then shuffle.\nWhen this creature dies, you may draw a card.")]
    [InlineData("Hatching Plans", "Enchantment",
        "When this enchantment is put into a graveyard from the battlefield, draw three cards.")]
    [InlineData("Demonic Vigor", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets +1/+1.\nWhen enchanted creature dies, return that card to "
        + "its owner's hand.")]
    [InlineData("Sengir Vampire", "Creature — Vampire",
        "Flying (This creature can't be blocked except by creatures with flying or reach.)\nWhenever a "
        + "creature dealt damage by this creature this turn dies, put a +1/+1 counter on this creature.")]
    [InlineData("Rotlung Reanimator", "Creature — Zombie Cleric",
        "Whenever this creature or another Cleric dies, create a 2/2 black Zombie creature token.")]
    [InlineData("Diabolic Edict", "Instant",
        "Target player sacrifices a creature of their choice.")]
    [InlineData("Village Rites", "Instant",
        "As an additional cost to cast this spell, sacrifice a creature.\nDraw two cards.")]
    [InlineData("Cry of the Carnarium", "Sorcery",
        "All creatures get -2/-2 until end of turn. Exile all creature cards in all graveyards that were put "
        + "there from the battlefield this turn. If a creature would die this turn, exile it instead.")]
    [InlineData("Agent of the Iron Throne", "Legendary Enchantment — Background",
        "Commander creatures you own have \"Whenever an artifact or creature you control is put into a "
        + "graveyard from the battlefield, each opponent loses 1 life.\"")]
    [InlineData("Fatal Push", "Instant",
        "Destroy target creature if it has mana value 2 or less.\nRevolt — Destroy that creature if it has "
        + "mana value 4 or less instead if a permanent left the battlefield under your control this turn.")]
    [InlineData("Genku, Future Shaper", "Legendary Creature — Moonfolk Wizard",
        "Whenever another nontoken permanent you control leaves the battlefield, choose one that hasn't been "
        + "chosen this turn. Create a creature token with those characteristics.\n• 2/2 white Fox with "
        + "vigilance.\n• 1/2 blue Moonfolk with flying.\n• 1/1 black Rat with lifelink.\n{3}{W}{U}: Put a +1/+1 "
        + "counter on each creature you control.")]
    [InlineData("Lunarch Veteran // Luminous Phantom", "Creature — Human Cleric // Creature — Spirit Cleric",
        "Whenever another creature you control enters, you gain 1 life.\nDisturb {1}{W} (You may cast this "
        + "card from your graveyard transformed for its disturb cost.)\nFlying\nWhenever another creature you "
        + "control leaves the battlefield, you gain 1 life.\nIf Luminous Phantom would be put into a graveyard "
        + "from anywhere, exile it instead.")]
    public void Classify_ItsOwnDeathOrATribes_IsNotDeathAffinity(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.DeathAffinity));
    }
}
