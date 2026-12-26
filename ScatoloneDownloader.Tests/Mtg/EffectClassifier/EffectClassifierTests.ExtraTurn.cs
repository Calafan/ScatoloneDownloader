using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // Taken by you or by whoever you choose, also if the game is lost after it.
    [InlineData("Time Walk", "Sorcery",
        "Take an extra turn after this one.")]
    [InlineData("Time Warp", "Sorcery",
        "Target player takes an extra turn after this one.")]
    [InlineData("Time Stretch", "Sorcery",
        "Target player takes two extra turns after this one.")]
    [InlineData("Final Fortune", "Instant",
        "Take an extra turn after this one. At the beginning of that turn's end step, you lose the game.")]
    [InlineData("Time Vault", "Artifact",
        "This artifact enters tapped.\nThis artifact doesn't untap during your untap step.\nIf you would begin "
        + "your turn while this artifact is tapped, you may skip that turn instead. If you do, untap this "
        + "artifact.\n{T}: Take an extra turn after this one.")]
    [InlineData("Emrakul, the Aeons Torn", "Legendary Creature — Eldrazi",
        "This spell can't be countered.\nWhen you cast this spell, take an extra turn after this one.\nFlying, "
        + "protection from spells that are one or more colors, annihilator 6\nWhen Emrakul is put into a "
        + "graveyard from anywhere, its owner shuffles their graveyard into their library.")]
    public void Classify_OneMoreTurn_IsExtraTurn(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.ExtraTurn));
    }

    [Theory]
    // Another combat phase in the same turn.
    [InlineData("Relentless Assault", "Sorcery",
        "Untap all creatures that attacked this turn. After this main phase, there is an additional combat "
        + "phase followed by an additional main phase.")]
    [InlineData("Aurelia, the Warleader", "Legendary Creature — Angel",
        "Flying, vigilance, haste\nWhenever Aurelia attacks for the first time each turn, untap all creatures "
        + "you control. After this phase, there is an additional combat phase.")]
    [InlineData("Karlach, Fury of Avernus", "Legendary Creature — Tiefling Barbarian",
        "Whenever you attack, if it's the first combat phase of the turn, untap all attacking creatures. They "
        + "gain first strike until end of turn. After this phase, there is an additional combat phase.\nChoose a "
        + "Background (You can have a Background as a second commander.)")]
    public void Classify_OneMoreCombat_IsExtraTurn(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.ExtraTurn));
    }

    [Theory]
    // The turn or the combat is somebody else's, a tribe earns it, or only a step is added.
    [InlineData("Emrakul, the Promised End", "Legendary Creature — Eldrazi",
        "This spell costs {1} less to cast for each card type among cards in your graveyard.\nWhen you cast "
        + "this spell, you gain control of target opponent during that player's next turn. After that turn, "
        + "that player takes an extra turn.\nFlying, trample, protection from instants")]
    [InlineData("Eon Frolicker", "Creature — Elemental Otter",
        "Flying\nWhen this creature enters, if you cast it, target opponent takes an extra turn after this "
        + "one. Until your next turn, you and planeswalkers you control gain protection from that player. (You "
        + "and planeswalkers you control can't be targeted, dealt damage, or enchanted by anything controlled "
        + "by that player.)")]
    [InlineData("Timesifter", "Artifact",
        "At the beginning of each upkeep, each player exiles the top card of their library. The player who "
        + "exiled the card with the greatest mana value takes an extra turn after this one. If two or more "
        + "players' cards are tied for greatest, the tied players repeat this process until the tie is broken.")]
    [InlineData("H.M.S. Bounty, Unlikely Timeship", "Legendary Artifact — Spacecraft",
        "When H.M.S. Bounty enters, you may search your library for a Whale card, reveal it, put it into your "
        + "hand, then shuffle.\nStation\n8+ | Flying\nWhenever H.M.S. Bounty deals combat damage to a player, draw "
        + "a card. If you control a Whale and haven't begun an extra turn this game, take an extra turn after "
        + "this one.")]
    [InlineData("Illusionist's Gambit", "Instant",
        "Cast this spell only during the declare blockers step on an opponent's turn.\nRemove all attacking "
        + "creatures from combat and untap them. After this phase, there is an additional combat phase. Each of "
        + "those creatures attacks that combat if able. They can't attack you or planeswalkers you control that "
        + "combat.")]
    [InlineData("Take the Bait", "Instant",
        "Cast this spell only during combat on an opponent's turn.\nPrevent all combat damage that would be "
        + "dealt to you and planeswalkers you control this turn. Untap all attacking creatures and goad them. "
        + "After this phase, there is an additional combat phase.")]
    [InlineData("Paradox Haze", "Enchantment — Aura",
        "Enchant player\nAt the beginning of enchanted player's first upkeep each turn, that player gets an "
        + "additional upkeep step after this step.")]
    [InlineData("Vitalize", "Instant",
        "Untap all creatures you control.")]
    public void Classify_AnOpponentsTurnOrAnotherStep_IsNotExtraTurn(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.ExtraTurn));
    }
}
