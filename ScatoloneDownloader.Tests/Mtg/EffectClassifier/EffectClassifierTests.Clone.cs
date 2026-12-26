using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // Of a permanent or of a card, itself or something else.
    [InlineData("Clone", "Creature — Shapeshifter",
        "You may have this creature enter as a copy of any creature on the battlefield.")]
    [InlineData("Sculpting Steel", "Artifact",
        "You may have this artifact enter as a copy of any artifact on the battlefield.")]
    [InlineData("Body Double", "Creature — Shapeshifter",
        "You may have this creature enter as a copy of any creature card in a graveyard.")]
    [InlineData("Mystic Reflection", "Instant",
        "Choose target nonlegendary creature. The next time one or more creatures or planeswalkers enter this "
        + "turn, they enter as copies of the chosen creature.\nForetell {U} (During your turn, you may pay {2} "
        + "and exile this card from your hand face down. Cast it on a later turn for its foretell cost.)")]
    public void Classify_EntersAsACopy_IsClone(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }

    [Theory]
    // For good or for a turn, one or all.
    [InlineData("Mirrorweave", "Instant",
        "Each other creature becomes a copy of target nonlegendary creature until end of turn.")]
    [InlineData("Oko, the Ringleader", "Legendary Planeswalker — Oko",
        "At the beginning of combat on your turn, Oko becomes a copy of up to one target creature you control "
        + "until end of turn, except he has hexproof.\n+1: Draw two cards. If you've committed a crime this "
        + "turn, discard a card. Otherwise, discard two cards.\n−1: Create a 3/3 green Elk creature token.\n−5: "
        + "For each other nonland permanent you control, create a token that's a copy of that permanent.")]
    [InlineData("Niko, Light of Hope", "Legendary Creature — Human Wizard",
        "When Niko enters, create two Shard tokens. (They're enchantments with \"{2}, Sacrifice this token: "
        + "Scry 1, then draw a card.\")\n{2}, {T}: Exile target nonlegendary creature you control. Shards you "
        + "control become copies of it until the next end step. Return it to the battlefield under its owner's "
        + "control at the beginning of the next end step.")]
    public void Classify_BecomesACopy_IsClone(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }

    [Theory]
    // Of a permanent or of a dead card.
    [InlineData("Rite of Replication", "Sorcery",
        "Kicker {5} (You may pay an additional {5} as you cast this spell.)\nCreate a token that's a copy of "
        + "target creature. If this spell was kicked, create five of those tokens instead.")]
    [InlineData("Flameshadow Conjuring", "Enchantment",
        "Whenever a nontoken creature you control enters, you may pay {R}. If you do, create a token that's a "
        + "copy of that creature. That token gains haste. Exile it at the beginning of the next end step.")]
    [InlineData("God-Pharaoh's Gift", "Artifact",
        "At the beginning of combat on your turn, you may exile a creature card from your graveyard. If you "
        + "do, create a token that's a copy of that card, except it's a 4/4 black Zombie. It gains haste until "
        + "end of turn.")]
    [InlineData("Stangg, Echo Warrior", "Legendary Creature — Human Warrior",
        "Whenever Stangg attacks, create Stangg Twin, a legendary 3/4 red and green Human Warrior creature "
        + "token. It enters tapped and attacking. For each Aura and Equipment attached to Stangg, create a "
        + "token that's a copy of it attached to Stangg Twin. Sacrifice all tokens created this way at the "
        + "beginning of the next end step.")]
    [InlineData("Esix, Fractal Bloom", "Legendary Creature — Fractal",
        "Flying\nThe first time you would create one or more tokens during each of your turns, you may instead "
        + "choose a creature other than Esix and create that many tokens that are copies of that creature.")]
    [InlineData("The Apprentice's Folly", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Choose target nontoken creature you control that doesn't have the same name as a token you control. "
        + "Create a token that's a copy of it, except it isn't legendary, is a Reflection in addition to its "
        + "other types, and has haste.\nIII — Sacrifice all Reflections you control.")]
    [InlineData("Tawnos, Solemn Survivor", "Legendary Creature — Human Artificer",
        "{2}, {T}: Create a token that's a copy of up to one target artifact token you control. Mill two "
        + "cards.\n{1}{W}{U}{B}, {T}, Sacrifice two artifact tokens, Exile an artifact or creature card from "
        + "your graveyard: Create a token that's a copy of the exiled card, except it's an artifact in addition "
        + "to its other types. Activate only as a sorcery.")]
    public void Classify_ATokenCopyOfAnotherCard_IsClone(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }

    [Theory]
    // Another creature makes the copies.
    [InlineData("Blade of Selves", "Artifact — Equipment",
        "Equipped creature has myriad. (Whenever it attacks, for each opponent other than defending player, "
        + "you may create a token copy that's tapped and attacking that player or a planeswalker they control. "
        + "Exile the tokens at end of combat.)\nEquip {4}")]
    [InlineData("Firbolg Flutist", "Creature — Giant Bard",
        "Enthralling Performance — When this creature enters, gain control of target creature you don't "
        + "control until end of turn. Untap it. It gains haste and myriad until end of turn. (Whenever it "
        + "attacks, for each opponent other than defending player, you may create a token copy that's tapped "
        + "and attacking that player or a planeswalker they control. Exile the tokens at end of combat.)")]
    [InlineData("Splinter Twin", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has \"{T}: Create a token that's a copy of this creature, except "
        + "it has haste. Exile that token at the beginning of the next end step.\"")]
    public void Classify_CopyingLentToAnother_IsClone(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }

    [Theory]
    // The token chosen, one for each, or populate.
    [InlineData("Esika's Chariot", "Legendary Artifact — Vehicle",
        "When Esika's Chariot enters, create two 2/2 green Cat creature tokens.\nWhenever Esika's Chariot "
        + "attacks, create a token that's a copy of target token you control.\nCrew 4")]
    [InlineData("Ocelot Pride", "Creature — Cat",
        "First strike, lifelink\nAscend (If you control ten or more permanents, you get the city's blessing "
        + "for the rest of the game.)\nAt the beginning of your end step, if you gained life this turn, create a "
        + "1/1 white Cat creature token. Then if you have the city's blessing, for each token you control that "
        + "entered this turn, create a token that's a copy of it.")]
    [InlineData("Rhys the Redeemed", "Legendary Creature — Elf Warrior",
        "{2}{G/W}, {T}: Create a 1/1 green and white Elf Warrior creature token.\n{4}{G/W}{G/W}, {T}: For each "
        + "creature token you control, create a token that's a copy of that creature.")]
    [InlineData("Kambal, Profiteering Mayor", "Legendary Creature — Human Advisor",
        "Whenever one or more tokens your opponents control enter, for each of them, create a tapped token "
        + "that's a copy of it. This ability triggers only once each turn.\nWhenever one or more tokens you "
        + "control enter, each opponent loses 1 life and you gain 1 life.")]
    [InlineData("Battle for Bretagard", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Create "
        + "a 1/1 white Human Warrior creature token.\nII — Create a 1/1 green Elf Warrior creature token.\nIII — "
        + "Choose any number of artifact tokens and/or creature tokens you control with different names. For "
        + "each of them, create a token that's a copy of it.")]
    [InlineData("Hazel of the Rootbloom", "Legendary Creature — Squirrel Druid",
        "{T}, Pay 2 life, Tap X untapped tokens you control: Add X mana in any combination of colors.\nAt the "
        + "beginning of your end step, create a token that's a copy of target token you control. If that token "
        + "is a Squirrel, instead create two tokens that are copies of it.")]
    [InlineData("Sundering Growth", "Instant",
        "Destroy target artifact or enchantment, then populate. (Create a token that's a copy of a creature "
        + "token you control.)")]
    public void Classify_ACopyOfAToken_IsNotClone(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }

    [Theory]
    // Its own token copy, also when it dies or is cast; a spell; only a tribe's members; a commander.
    [InlineData("Mist-Syndicate Naga", "Creature — Snake Ninja",
        "Ninjutsu {2}{U} ({2}{U}, Return an unblocked attacker you control to hand: Put this card onto the "
        + "battlefield from your hand tapped and attacking.)\nWhenever this creature deals combat damage to a "
        + "player, create a token that's a copy of this creature.")]
    [InlineData("Vaultborn Tyrant", "Creature — Dinosaur",
        "Trample\nWhenever this creature or another creature you control with power 4 or greater enters, you "
        + "gain 3 life and draw a card.\nWhen this creature dies, if it's not a token, create a token that's a "
        + "copy of it, except it's an artifact in addition to its other types.")]
    [InlineData("Osgood, Operation Double", "Legendary Creature — Human Alien Shapeshifter",
        "When you cast this spell, create a token that's a copy of it, except it isn't legendary.\n{T}: Add "
        + "{C}. Spend this mana only to cast an artifact spell or activate an ability of an artifact.\nParadox — "
        + "Whenever you cast a spell from anywhere other than your hand, investigate. (Create a Clue token. "
        + "It's an artifact with \"{2}, Sacrifice this token: Draw a card.\")")]
    [InlineData("Nacatl War-Pride", "Creature — Cat Warrior",
        "This creature must be blocked by exactly one creature if able.\nWhenever this creature attacks, "
        + "create X tokens that are copies of it and that are tapped and attacking, where X is the number of "
        + "creatures defending player controls. Exile the tokens at the beginning of the next end step.")]
    [InlineData("Wedding Ring", "Artifact",
        "When this artifact enters, if it was cast, target opponent creates a token that's a copy of "
        + "it.\nWhenever an opponent who controls an artifact named Wedding Ring draws a card during their turn, "
        + "you draw a card.\nWhenever an opponent who controls an artifact named Wedding Ring gains life during "
        + "their turn, you gain that much life.")]
    [InlineData("Twincast", "Instant",
        "Copy target instant or sorcery spell. You may choose new targets for the copy.")]
    [InlineData("Double Major", "Instant",
        "Copy target creature spell you control, except it isn't legendary if the spell is legendary. (A copy "
        + "of a creature spell becomes a token.)")]
    [InlineData("Jwari Shapeshifter", "Creature — Shapeshifter Ally",
        "You may have this creature enter as a copy of any Ally creature on the battlefield.")]
    [InlineData("Absorb Identity", "Instant",
        "Return target creature to its owner's hand. You may have Shapeshifters you control become copies of "
        + "that creature until end of turn.")]
    [InlineData("Brigid's Command", "Kindred Sorcery — Kithkin",
        "Choose two —\n• Create a token that's a copy of target Kithkin you control.\n• Target player creates a "
        + "1/1 green and white Kithkin creature token.\n• Target creature you control gets +3/+3 until end of "
        + "turn.\n• Target creature you control fights target creature an opponent controls.")]
    [InlineData("Cleaver Skaab", "Creature — Zombie Horror",
        "{3}, {T}, Sacrifice another Zombie: Create two tokens that are copies of the sacrificed creature.")]
    [InlineData("Miirym, Sentinel Wyrm", "Legendary Creature — Dragon Spirit",
        "Flying, ward {2}\nWhenever another nontoken Dragon you control enters, create a token that's a copy "
        + "of it, except the token isn't legendary.")]
    [InlineData("Scion of the Ur-Dragon", "Legendary Creature — Dragon Avatar",
        "Flying\n{2}: Search your library for a Dragon permanent card and put it into your graveyard. If you "
        + "do, Scion of the Ur-Dragon becomes a copy of that card until end of turn. Then shuffle.")]
    [InlineData("Permeating Mass", "Creature — Spirit",
        "Whenever this creature deals combat damage to a creature, that creature becomes a copy of this "
        + "creature.")]
    [InlineData("Shameless Charlatan", "Legendary Enchantment — Background",
        "Commander creatures you own have \"{2}{U}: This creature becomes a copy of another target creature.\"")]
    [InlineData("Scurry of Squirrels", "Creature — Squirrel Scout",
        "Myriad, myriad (Whenever this creature attacks, for each opponent other than defending player, you "
        + "may create a token that's a copy of this creature that's tapped and attacking that player or a "
        + "planeswalker they control. Then do it again. Exile the tokens at end of combat.)\nWhenever this "
        + "creature deals combat damage to a player, put a +1/+1 counter on target creature you control.")]
    public void Classify_ACopyOfItselfOrOfASpell_IsNotClone(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Clone));
    }
}
