using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // Even one: a trigger, an activation, a loyalty ability that adds.
    [InlineData("Soul Warden", "Creature — Human Cleric",
        "Whenever another creature enters, you gain 1 life.")]
    [InlineData("Angel's Feather", "Artifact",
        "Whenever a player casts a white spell, you may gain 1 life.")]
    [InlineData("Honden of Cleansing Fire", "Legendary Enchantment — Shrine",
        "At the beginning of your upkeep, you gain 2 life for each Shrine you control.")]
    [InlineData("Mine Worker", "Artifact Creature — Assembly-Worker",
        "{T}: You gain 1 life. If you control creatures named Power Plant Worker and Tower Worker, you gain 3 "
        + "life instead.")]
    [InlineData("Queza, Augur of Agonies", "Legendary Creature — Octopus Advisor",
        "Whenever you draw a card, target opponent loses 1 life and you gain 1 life.")]
    [InlineData("Tonic Peddler", "Creature — Human Spellshaper",
        "{W}, {T}, Discard a card: Target player gains 3 life.")]
    [InlineData("Necravolver", "Creature — Volver",
        "Kicker {1}{G} and/or {W} (You may pay an additional {1}{G} and/or {W} as you cast this spell.)\nIf "
        + "this creature was kicked with its {1}{G} kicker, it enters with two +1/+1 counters on it and with "
        + "trample.\nIf this creature was kicked with its {W} kicker, it enters with a +1/+1 counter on it and "
        + "with \"Whenever this creature deals damage, you gain that much life.\"")]
    [InlineData("Essence Sliver", "Creature — Sliver",
        "Whenever a Sliver deals damage, its controller gains that much life.")]
    [InlineData("Genju of the Fields", "Enchantment — Aura",
        "Enchant Plains\n{2}: Until end of turn, enchanted Plains becomes a 2/5 white Spirit creature with "
        + "\"Whenever this creature deals damage, its controller gains that much life.\" It's still a land.\nWhen "
        + "enchanted Plains is put into a graveyard, you may return this card from your graveyard to your hand.")]
    public void Classify_LifeGainedAgainAndAgain_IsLifeGain(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGain));
    }

    [Theory]
    // Four or more, or an amount that grows.
    [InlineData("Sacred Nectar", "Sorcery",
        "You gain 4 life.")]
    [InlineData("Ribbons of Night", "Sorcery",
        "Ribbons of Night deals 4 damage to target creature and you gain 4 life. If {U} was spent to cast "
        + "this spell, draw a card.")]
    [InlineData("Dwarven Priest", "Creature — Dwarf Cleric",
        "When this creature enters, you gain 1 life for each creature you control.")]
    [InlineData("Setessan Petitioner", "Creature — Human Druid",
        "When this creature enters, you gain life equal to your devotion to green. (Each {G} in the mana "
        + "costs of permanents you control counts toward your devotion to green.)")]
    [InlineData("Martyr of Sands", "Creature — Human Cleric",
        "{1}, Reveal X white cards from your hand, Sacrifice this creature: You gain three times X life.")]
    [InlineData("An-Havva Inn", "Sorcery",
        "You gain X plus 1 life, where X is the number of green creatures on the battlefield.")]
    [InlineData("Beacon of Immortality", "Instant",
        "Double target player's life total. Shuffle Beacon of Immortality into its owner's library.")]
    [InlineData("Hunters' Feast", "Sorcery",
        "Any number of target players each gain 6 life.")]
    [InlineData("Lifeblood Hydra", "Creature — Hydra",
        "Trample\nThis creature enters with X +1/+1 counters on it.\nWhen this creature dies, you gain life and "
        + "draw cards equal to its power.")]
    public void Classify_ALotOfLifeAtOnce_IsLifeGain(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGain));
    }

    [Theory]
    // Printed, given, or of a big token that stays.
    [InlineData("Vampire Nighthawk", "Creature — Vampire Shaman",
        "Flying\nDeathtouch (Any amount of damage this deals to a creature is enough to destroy it.)\nLifelink "
        + "(Damage dealt by this creature also causes you to gain that much life.)")]
    [InlineData("Basilisk Collar", "Artifact — Equipment",
        "Equipped creature has deathtouch and lifelink. (Any amount of damage it deals to a creature is "
        + "enough to destroy it. Damage dealt by this creature also causes you to gain that much life.)\nEquip "
        + "{2} ({2}: Attach to target creature you control. Equip only as a sorcery.)")]
    [InlineData("Windbrisk Raptor", "Creature — Bird",
        "Flying\nAttacking creatures you control have lifelink.")]
    [InlineData("Teysa Karlov", "Legendary Creature — Human Advisor",
        "If a creature dying causes a triggered ability of a permanent you control to trigger, that ability "
        + "triggers an additional time.\nCreature tokens you control have vigilance and lifelink.")]
    [InlineData("Mechtitan Core", "Artifact — Vehicle",
        "{5}, Exile this Vehicle and four other artifact creatures and/or Vehicles you control: Create "
        + "Mechtitan, a legendary 10/10 Construct artifact creature token with flying, vigilance, trample, "
        + "lifelink, and haste that's all colors. When that token leaves the battlefield, return all cards "
        + "exiled with this Vehicle except this card to the battlefield tapped under their owners' "
        + "control.\nCrew 2")]
    public void Classify_LifelinkForGood_IsLifeGain(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGain));
    }

    [Theory]
    // The gain is written in the reminder text alone.
    [InlineData("Syndic of Tithes", "Creature — Human Cleric",
        "Extort (Whenever you cast a spell, you may pay {W/B}. If you do, each opponent loses 1 life and you "
        + "gain that much life.)")]
    public void Classify_Extort_IsLifeGain(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGain));
    }

    [Theory]
    // One to three once, also as the card dies or is used up; lifelink for a turn or a small token's; Food; a victim's life.
    [InlineData("Lightning Helix", "Instant",
        "Lightning Helix deals 3 damage to any target and you gain 3 life.")]
    [InlineData("Swords to Plowshares", "Instant",
        "Exile target creature. Its controller gains life equal to its power.")]
    [InlineData("Swift Justice", "Instant",
        "Until end of turn, target creature gets +1/+0 and gains first strike and lifelink.")]
    [InlineData("Return to Action", "Instant",
        "Until end of turn, target creature gets +1/+0 and gains lifelink and \"When this creature dies, "
        + "return it to the battlefield tapped under its owner's control.\"")]
    [InlineData("Queen's Commission", "Sorcery",
        "Create two 1/1 white Vampire creature tokens with lifelink.")]
    [InlineData("Hungry for More", "Sorcery",
        "Create a 3/1 black and red Vampire creature token with trample, lifelink, and haste. Sacrifice it at "
        + "the beginning of the next end step.\nFlashback {1}{B}{R} (You may cast this card from your graveyard "
        + "for its flashback cost. Then exile it.)")]
    [InlineData("Bake into a Pie", "Instant",
        "Destroy target creature. Create a Food token. (It's an artifact with \"{2}, {T}, Sacrifice this "
        + "token: You gain 3 life.\")")]
    [InlineData("Alms Beast", "Creature — Beast",
        "Creatures blocking or blocked by this creature have lifelink.")]
    [InlineData("Fall to Earth", "Instant",
        "Exile target creature. Each player gains 3 life.\nBasic landcycling {2} ({2}, Discard this card: "
        + "Search your library for a basic land card, reveal it, put it into your hand, then shuffle.)")]
    public void Classify_ALittleOnceOrSomebodyElses_IsNotLifeGain(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.LifeGain));
    }
}
