using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // A trigger, once a turn too, or together with the life lost.
    [InlineData("Ajani's Pridemate", "Creature — Cat Soldier",
        "Whenever you gain life, put a +1/+1 counter on this creature.")]
    [InlineData("Archangel of Thune", "Creature — Angel",
        "Flying\nLifelink (Damage dealt by this creature also causes you to gain that much life.)\nWhenever you "
        + "gain life, put a +1/+1 counter on each creature you control.")]
    [InlineData("Epicure of Blood", "Creature — Vampire",
        "Whenever you gain life, each opponent loses 1 life.")]
    [InlineData("Firesong and Sunspeaker", "Legendary Creature — Minotaur Cleric",
        "Red instant and sorcery spells you control have lifelink.\nWhenever a white instant or sorcery spell "
        + "causes you to gain life, Firesong and Sunspeaker deals 3 damage to target creature or player.")]
    [InlineData("Starseer Mentor", "Creature — Bat Warlock",
        "Flying, vigilance\nAt the beginning of your end step, if you gained or lost life this turn, target "
        + "opponent loses 3 life unless they sacrifice a nonland permanent of their choice or discard a card.")]
    [InlineData("Lyra, Archangel of Dawn", "Legendary Creature — Angel Knight",
        "Flying\nWhenever you gain life, put a +1/+1 counter on each Angel you control.")]
    public void Classify_EachTimeYouGainLife_IsLifeGainAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGainAffinity));
    }

    [Theory]
    // A condition, or as much as was gained.
    [InlineData("Resplendent Angel", "Creature — Angel",
        "Flying\nAt the beginning of each end step, if you gained 5 or more life this turn, create a 4/4 white "
        + "Angel creature token with flying and vigilance.\n{3}{W}{W}{W}: Until end of turn, this creature gets "
        + "+2/+2 and gains lifelink.")]
    [InlineData("Tragedy Feaster", "Creature — Demon",
        "Trample\nWard—Discard a card.\nInfusion — At the beginning of your end step, sacrifice a permanent "
        + "unless you gained life this turn.")]
    [InlineData("Gumdrop Poisoner // Tempt with Treats", "Creature — Human Warlock // Instant — Adventure",
        "Lifelink\nWhen this creature enters, up to one target creature gets -X/-X until end of turn, where X "
        + "is the amount of life you gained this turn.\nCreate a Food token. (Then exile this card. You may cast "
        + "the creature later from exile.)")]
    [InlineData("Case of the Uneaten Feast", "Enchantment — Case",
        "Whenever a creature you control enters, you gain 1 life.\nTo solve — You've gained 5 or more life "
        + "this turn. (If unsolved, solve at the beginning of your end step.)\nSolved — Sacrifice this Case: "
        + "Creature cards in your graveyard gain \"You may cast this card from your graveyard\" until end of "
        + "turn.")]
    public void Classify_LifeGainedThisTurn_IsLifeGainAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGainAffinity));
    }

    [Theory]
    // The gain itself is made bigger, or turned into something else.
    [InlineData("Boon Reflection", "Enchantment",
        "If you would gain life, you gain twice that much life instead.")]
    [InlineData("Rhox Faithmender", "Creature — Rhino Monk",
        "Lifelink (Damage dealt by this creature also causes you to gain that much life.)\nIf you would gain "
        + "life, you gain twice that much life instead.")]
    [InlineData("Lich", "Enchantment",
        "As this enchantment enters, you lose life equal to your life total.\nYou don't lose the game for "
        + "having 0 or less life.\nIf you would gain life, draw that many cards instead.\nWhenever you're dealt "
        + "damage, sacrifice that many nontoken permanents. If you can't, you lose the game.\nWhen this "
        + "enchantment is put into a graveyard from the battlefield, you lose the game.")]
    public void Classify_MoreLifeThanWritten_IsLifeGainAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGainAffinity));
    }

    [Theory]
    // Twenty-five or more, above the starting one, or a price that high.
    [InlineData("Ayli, Eternal Pilgrim", "Legendary Creature — Kor Cleric",
        "Deathtouch (Any amount of damage this deals to a creature is enough to destroy it.)\n{1}, Sacrifice "
        + "another creature: You gain life equal to the sacrificed creature's toughness.\n{1}{W}{B}, Sacrifice "
        + "another creature: Exile target nonland permanent. Activate only if you have at least 10 life more "
        + "than your starting life total.")]
    [InlineData("Felidar Sovereign", "Creature — Cat Beast",
        "Vigilance (Attacking doesn't cause this creature to tap.)\nLifelink (Damage dealt by this creature "
        + "also causes you to gain that much life.)\nAt the beginning of your upkeep, if you have 40 or more "
        + "life, you win the game.")]
    [InlineData("Righteous Valkyrie", "Creature — Angel Cleric",
        "Flying\nWhenever another Angel or Cleric you control enters, you gain life equal to that creature's "
        + "toughness.\nAs long as you have at least 7 life more than your starting life total, creatures you "
        + "control get +2/+2.")]
    [InlineData("Elenda, Saint of Dusk", "Legendary Creature — Vampire Knight",
        "Lifelink, hexproof from instants\nAs long as your life total is greater than your starting life "
        + "total, Elenda gets +1/+1 and has menace. Elenda gets an additional +5/+5 as long as your life total "
        + "is at least 10 greater than your starting life total.")]
    [InlineData("Aetherflux Reservoir", "Artifact",
        "Whenever you cast a spell, you gain 1 life for each spell you've cast this turn.\nPay 50 life: This "
        + "artifact deals 50 damage to any target.")]
    public void Classify_ALifeTotalOnlyGainsReach_IsLifeGainAffinity(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGainAffinity));
    }

    [Theory]
    // The gain with no payoff, the opponents' gain, an amount equal to your life total.
    [InlineData("Soul Warden", "Creature — Human Cleric",
        "Whenever another creature enters, you gain 1 life.")]
    [InlineData("Lightning Helix", "Instant",
        "Lightning Helix deals 3 damage to any target and you gain 3 life.")]
    [InlineData("Tainted Remedy", "Enchantment",
        "If an opponent would gain life, that player loses that much life instead.")]
    [InlineData("Punishing Fire", "Instant",
        "Punishing Fire deals 2 damage to any target.\nWhenever an opponent gains life, you may pay {R}. If "
        + "you do, return this card from your graveyard to your hand.")]
    [InlineData("Kavu Predator", "Creature — Kavu",
        "Trample\nWhenever an opponent gains life, put that many +1/+1 counters on this creature.")]
    [InlineData("Sulfuric Vortex", "Enchantment",
        "At the beginning of each player's upkeep, this enchantment deals 2 damage to that player.\nIf a "
        + "player would gain life, that player gains no life instead.")]
    [InlineData("Serra Avatar", "Creature — Avatar",
        "Serra Avatar's power and toughness are each equal to your life total.\nWhen Serra Avatar is put into "
        + "a graveyard from anywhere, shuffle it into its owner's library.")]
    public void Classify_LifeGainedAloneOrByOthers_IsNotLifeGainAffinity(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGainAffinity));
    }
}
