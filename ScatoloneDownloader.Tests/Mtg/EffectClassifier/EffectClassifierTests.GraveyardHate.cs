using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // One at a time, as a cost, by a creature or beside something else.
    [InlineData("Scavenging Ooze", "Creature — Ooze",
        "{G}: Exile target card from a graveyard. If it was a creature card, put a +1/+1 counter on this "
        + "creature and you gain 1 life.")]
    [InlineData("Withered Wretch", "Creature — Zombie Cleric",
        "{1}: Exile target card from a graveyard.")]
    [InlineData("Carrion Imp", "Creature — Imp",
        "Flying\nWhen this creature enters, you may exile target creature card from a graveyard. If you do, "
        + "you gain 2 life.")]
    [InlineData("Night Soil", "Enchantment",
        "{1}, Exile two creature cards from a single graveyard: Create a 1/1 green Saproling creature token.")]
    [InlineData("Deathrite Shaman", "Creature — Elf Shaman",
        "{T}: Exile target land card from a graveyard. Add one mana of any color. (Activate only as an "
        + "instant.)\n{B}, {T}: Exile target instant or sorcery card from a graveyard. Each opponent loses 2 "
        + "life.\n{G}, {T}: Exile target creature card from a graveyard. You gain 2 life.")]
    [InlineData("Unlicensed Hearse", "Artifact — Vehicle",
        "{T}: Exile up to two target cards from a single graveyard.\nUnlicensed Hearse's power and toughness "
        + "are each equal to the number of cards exiled with it.\nCrew 2")]
    [InlineData("Nihil Spellbomb", "Artifact",
        "{T}, Sacrifice this artifact: Exile target player's graveyard.\nWhen this artifact is put into a "
        + "graveyard from the battlefield, you may pay {B}. If you do, draw a card.")]
    [InlineData("Spelltwine", "Sorcery",
        "Exile target instant or sorcery card from your graveyard and target instant or sorcery card from an "
        + "opponent's graveyard. Copy those cards. Cast the copies if able without paying their mana costs. "
        + "Exile Spelltwine.")]
    [InlineData("Watchers of the Dead", "Artifact Creature — Cat",
        "Exile this creature: Each opponent chooses two cards in their graveyard and exiles the rest.")]
    public void Classify_CardsTakenOutOfAnyGraveyard_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // One, all of them, or with the rest of the table.
    [InlineData("Tormod's Crypt", "Artifact",
        "{T}, Sacrifice this artifact: Exile target player's graveyard.")]
    [InlineData("Bojuka Bog", "Land",
        "This land enters tapped.\nWhen this land enters, exile target player's graveyard.\n{T}: Add {B}.")]
    [InlineData("Farewell", "Sorcery",
        "Choose one or more —\n• Exile all artifacts.\n• Exile all creatures.\n• Exile all enchantments.\n• Exile "
        + "all graveyards.")]
    [InlineData("Morningtide", "Sorcery",
        "Exile all graveyards.")]
    [InlineData("Decree of Annihilation", "Sorcery",
        "Exile all artifacts, creatures, and lands from the battlefield, all cards from all graveyards, and "
        + "all cards from all hands.\nCycling {5}{R}{R} ({5}{R}{R}, Discard this card: Draw a card.)\nWhen you "
        + "cycle this card, destroy all lands.")]
    public void Classify_AWholeGraveyardExiled_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // The exile or the shuffle is in the next sentence.
    [InlineData("Surgical Extraction", "Instant",
        "({B/P} can be paid with either {B} or 2 life.)\nChoose target card in a graveyard other than a basic "
        + "land card. Search its owner's graveyard, hand, and library for any number of cards with the same "
        + "name as that card and exile them. Then that player shuffles.")]
    [InlineData("Agonizing Remorse", "Sorcery",
        "Target opponent reveals their hand. You choose a nonland card from it or a card from their "
        + "graveyard. Exile that card. You lose 1 life.")]
    [InlineData("Memory Leak", "Sorcery",
        "Target opponent reveals their hand. You choose a nonland card from that player's graveyard or hand "
        + "and exile it.\nCycling {1} ({1}, Discard this card: Draw a card.)")]
    [InlineData("Turn the Earth", "Instant",
        "Choose up to three target cards in graveyards. The owners of those cards shuffle them into their "
        + "libraries. You gain 2 life.\nFlashback {1}{G} (You may cast this card from your graveyard for its "
        + "flashback cost. Then exile it.)")]
    [InlineData("The Three Seasons", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Mill "
        + "three cards.\nII — Return up to two target snow permanent cards from your graveyard to your hand.\nIII "
        + "— Choose three cards in each graveyard. Their owners shuffle those cards into their libraries.")]
    [InlineData("Dreams of Steel and Oil", "Sorcery",
        "Target opponent reveals their hand. You choose an artifact or creature card from it, then choose an "
        + "artifact or creature card from their graveyard. Exile the chosen cards.")]
    [InlineData("Superior Spider-Man", "Legendary Creature — Spider Human Hero",
        "Mind Swap — You may have Superior Spider-Man enter as a copy of any creature card in a graveyard, "
        + "except his name is Superior Spider-Man and he's a 4/4 Spider Human Hero in addition to his other "
        + "types. When you do, exile that card.")]
    [InlineData("Rex, Cyber-Hound", "Legendary Artifact Creature — Robot Dog",
        "Whenever Rex deals combat damage to a player, they mill two cards and you get {E}{E} (two energy "
        + "counters).\nPay {E}{E}: Choose target creature card in a graveyard. Exile it with a brain counter on "
        + "it. Activate only as a sorcery.\nRex has all activated abilities of all cards in exile with brain "
        + "counters on them.")]
    public void Classify_TheCardChosenFirst_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // Always, by replacement or by trigger.
    [InlineData("Leyline of the Void", "Enchantment",
        "If this card is in your opening hand, you may begin the game with it on the battlefield.\nIf a card "
        + "would be put into an opponent's graveyard from anywhere, exile it instead.")]
    [InlineData("Rest in Peace", "Enchantment",
        "When this enchantment enters, exile all graveyards.\nIf a card or token would be put into a graveyard "
        + "from anywhere, exile it instead.")]
    [InlineData("Kalitas, Traitor of Ghet", "Legendary Creature — Vampire Warrior",
        "Lifelink\nIf a nontoken creature an opponent controls would die, instead exile that card and create a "
        + "2/2 black Zombie creature token.\n{2}{B}, Sacrifice another Vampire or Zombie: Put two +1/+1 counters "
        + "on Kalitas.")]
    [InlineData("Wheel of Sun and Moon", "Enchantment — Aura",
        "Enchant player\nIf a card would be put into enchanted player's graveyard from anywhere, instead that "
        + "card is revealed and put on the bottom of that player's library.")]
    [InlineData("Dryad Militant", "Creature — Dryad Soldier",
        "({G/W} can be paid with either {G} or {W}.)\nIf an instant or sorcery card would be put into a "
        + "graveyard from anywhere, exile it instead.")]
    [InlineData("Planar Void", "Enchantment",
        "Whenever another card is put into a graveyard from anywhere, exile that card.")]
    [InlineData("Patron of the Vein", "Creature — Vampire Shaman",
        "Flying\nWhen this creature enters, destroy target creature an opponent controls.\nWhenever a creature "
        + "an opponent controls dies, exile it and put a +1/+1 counter on each Vampire you control.")]
    [InlineData("Tinybones, Bauble Burglar", "Legendary Creature — Skeleton Rogue",
        "Whenever an opponent discards a card, exile it from their graveyard with a stash counter on "
        + "it.\nDuring your turn, you may play cards you don't own with stash counters on them from exile, and "
        + "mana of any type can be spent to cast those spells.\n{3}{B}, {T}: Each opponent discards a card. "
        + "Activate only as a sorcery.")]
    [InlineData("Curse of Clinging Webs", "Enchantment — Aura Curse",
        "Enchant player\nWhenever a nontoken creature enchanted player controls dies, exile it and you create "
        + "a 1/2 green Spider creature token with reach.")]
    // Every creature that dies, and none goes back.
    [InlineData("Koh, the Face Stealer", "Legendary Creature — Shapeshifter Spirit",
        "When Koh enters, exile up to one other target creature.\nWhenever another nontoken creature dies, you "
        + "may exile it.\nPay 1 life: Choose a creature card exiled with Koh.\nKoh has all activated and "
        + "triggered abilities of the last chosen card.")]
    public void Classify_ExiledBeforeItGetsThere_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // The cards stay there and are worth nothing.
    [InlineData("Ground Seal", "Enchantment",
        "When this enchantment enters, draw a card.\nCards in graveyards can't be the targets of spells or "
        + "abilities.")]
    [InlineData("Yixlid Jailer", "Creature — Zombie Wizard",
        "Cards in graveyards lose all abilities.")]
    [InlineData("Ashes of the Abhorrent", "Enchantment",
        "Players can't cast spells from graveyards or activate abilities of cards in graveyards.\nWhenever a "
        + "creature dies, you gain 1 life.")]
    [InlineData("Shaman's Trance", "Instant",
        "Other players can't play lands or cast spells from their graveyards this turn. You may play lands "
        + "and cast spells from other players' graveyards this turn as though those cards were in your "
        + "graveyard.")]
    public void Classify_GraveyardsThatCannotBeUsed_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // Target player's cards, or a card of any graveyard.
    [InlineData("Gaea's Blessing", "Sorcery",
        "Target player shuffles up to three target cards from their graveyard into their library.\nDraw a "
        + "card.\nWhen this card is put into your graveyard from your library, shuffle your graveyard into your "
        + "library.")]
    [InlineData("Junktroller", "Artifact Creature — Golem",
        "Defender\n{T}: Put target card from a graveyard on the bottom of its owner's library.")]
    [InlineData("Endless Detour", "Instant",
        "The owner of target spell, nonland permanent, or card in a graveyard puts it on their choice of the "
        + "top or bottom of their library.")]
    [InlineData("Mnemonic Nexus", "Instant",
        "Each player shuffles their graveyard into their library.")]
    public void Classify_BackIntoTheLibrary_IsGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }

    [Theory]
    // Your cards as a price, a spell exiled as it is countered, one creature's death, their card cast or put into play, a new hand for everybody.
    [InlineData("Yawgmoth's Agenda", "Enchantment",
        "You can't cast more than one spell each turn.\nYou may play lands and cast spells from your "
        + "graveyard.\nIf a card would be put into your graveyard from anywhere, exile it instead.")]
    [InlineData("Dissipate", "Instant",
        "Counter target spell. If that spell is countered this way, exile it instead of putting it into its "
        + "owner's graveyard.")]
    [InlineData("Anger of the Gods", "Sorcery",
        "Anger of the Gods deals 3 damage to each creature. If a creature dealt damage this way would die "
        + "this turn, exile it instead.")]
    [InlineData("Memory Plunder", "Instant",
        "You may cast target instant or sorcery card from an opponent's graveyard without paying its mana "
        + "cost.")]
    [InlineData("Living Death", "Sorcery",
        "Each player exiles all creature cards from their graveyard, then sacrifices all creatures they "
        + "control, then puts all cards they exiled this way onto the battlefield.")]
    [InlineData("Timetwister", "Sorcery",
        "Each player shuffles their hand and graveyard into their library, then draws seven cards. (Then put "
        + "Timetwister into its owner's graveyard.)")]
    [InlineData("Carrion Rats", "Creature — Rat",
        "Whenever this creature attacks or blocks, any player may exile a card from their graveyard. If a "
        + "player does, this creature assigns no combat damage this turn.")]
    [InlineData("Grip of Amnesia", "Instant",
        "Counter target spell unless its controller exiles all cards from their graveyard.\nDraw a card.")]
    [InlineData("Wasteland Strangler", "Creature — Eldrazi Processor",
        "Devoid (This card has no color.)\nWhen this creature enters, you may put a card an opponent owns from "
        + "exile into that player's graveyard. If you do, target creature gets -3/-3 until end of turn.")]
    [InlineData("Feldon's Cane", "Artifact",
        "{T}, Exile this artifact: Shuffle your graveyard into your library.")]
    [InlineData("Noxious Revival", "Instant",
        "({G/P} can be paid with either {G} or 2 life.)\nPut target card from a graveyard on top of its "
        + "owner's library.")]
    [InlineData("Balthor the Defiled", "Legendary Creature — Zombie Dwarf",
        "Minion creatures get +1/+1.\n{B}{B}{B}, Exile Balthor: Each player returns all black and all red "
        + "creature cards from their graveyard to the battlefield.")]
    [InlineData("Eradicate", "Sorcery",
        "Exile target nonblack creature. Search its controller's graveyard, hand, and library for all cards "
        + "with the same name as that creature and exile them. Then that player shuffles.")]
    [InlineData("Cranial Extraction", "Sorcery — Arcane",
        "Choose a nonland card name. Search target player's graveyard, hand, and library for all cards with "
        + "that name and exile them. Then that player shuffles.")]
    [InlineData("Abhorrent Oculus", "Creature — Eye",
        "As an additional cost to cast this spell, exile six cards from your graveyard.\nFlying\nAt the "
        + "beginning of each opponent's upkeep, manifest dread. (Look at the top two cards of your library. Put "
        + "one onto the battlefield face down as a 2/2 creature and the other into your graveyard. Turn it face "
        + "up any time for its mana cost if it's a creature card.)")]
    [InlineData("Lorcan, Warlock Collector", "Legendary Creature — Devil",
        "Flying\nWhenever a creature card is put into an opponent's graveyard from anywhere, you may pay life "
        + "equal to its mana value. If you do, put it onto the battlefield under your control. It's a Warlock "
        + "in addition to its other types.\nIf a Warlock you control would die, exile it instead.")]
    [InlineData("Kumano, Master Yamabushi", "Legendary Creature — Human Shaman",
        "{1}{R}: Kumano deals 1 damage to any target.\nIf a creature dealt damage by Kumano this turn would "
        + "die, exile it instead.")]
    // The cards exiled before go back to the graveyard: one is out at a time.
    [InlineData("Mimic Vat", "Artifact",
        "Imprint — Whenever a nontoken creature dies, you may exile that card. If you do, return each other "
        + "card exiled with this artifact to its owner's graveyard.\n{3}, {T}: Create a token that's a copy of a "
        + "card exiled with this artifact. It gains haste. Exile it at the beginning of the next end step.")]
    public void Classify_YourOwnGraveyardOrAUseOfTheirs_IsNotGraveyardHate(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.GraveyardHate));
    }
}
