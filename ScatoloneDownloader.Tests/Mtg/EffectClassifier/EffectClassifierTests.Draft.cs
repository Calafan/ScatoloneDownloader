using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // While drafting, on what was noted as the card was drafted, or on a card drafted and left out of the
    // deck. The tag is added to what the card does in the game.
    [InlineData("Cogwork Librarian", "Artifact Creature — Construct",
        "Draft this card face up.\nAs you draft a card, you may draft an additional card from that booster "
        + "pack. If you do, put this card into that booster pack.", CardEffect.Draft)]
    [InlineData("Garbage Fire", "Instant",
        "Reveal this card as you draft it and note how many cards you've drafted this draft round, including "
        + "this card.\nGarbage Fire deals damage to target creature equal to the highest number you noted for "
        + "cards named Garbage Fire.", CardEffect.Removal | CardEffect.Draft)]
    [InlineData("Paliano, the High City", "Legendary Land",
        "Reveal this card as you draft it. The player to your right chooses a color, you choose another "
        + "color, then the player to your left chooses a third color.\n{T}: Add one mana of any color chosen as "
        + "you drafted cards named Paliano, the High City.", CardEffect.ManaFixing | CardEffect.Draft)]
    // The only form of the word on the card is "drafted".
    [InlineData("Arcane Savant", "Creature — Human Wizard",
        "Before you shuffle your deck to start the game, you may reveal this card from your deck and exile an "
        + "instant or sorcery card you drafted that isn't in your deck.\nWhen this creature enters, copy a card "
        + "you exiled with cards named Arcane Savant. You may cast the copy without paying its mana cost.",
        CardEffect.Draft)]
    public void Classify_WorkingOnTheDraft_IsDraftBesideTheOtherTags(string name, string typeLine, string oracle, CardEffect expected)
    {
        Assert.Equal(expected, EffectClassifier.Classify(MakeCard(name, typeLine, oracle)));
    }

    [Theory]
    // The type is enough: none of them writes the word.
    [InlineData("Backup Plan", "Conspiracy",
        "(Start the game with this conspiracy face up in the command zone.)\nDraw an additional hand of seven "
        + "cards as the game begins. Before taking mulligans, shuffle all but one of your hands into your "
        + "library.", CardEffect.Draft)]
    [InlineData("Double Stroke", "Conspiracy",
        "Hidden agenda (Start the game with this conspiracy face down in the command zone and secretly choose "
        + "a card name. You may turn this conspiracy face up any time and reveal that name.)\nWhenever you cast "
        + "an instant or sorcery spell with the chosen name, you may copy it. You may choose new targets for "
        + "the copy.", CardEffect.Redirect | CardEffect.Draft)]
    public void Classify_AConspiracy_IsDraftBesideTheOtherTags(string name, string typeLine, string oracle, CardEffect expected)
    {
        Assert.Equal(expected, EffectClassifier.Classify(MakeCard(name, typeLine, oracle)));
    }

    [Theory]
    // The word is in the name, not in the type.
    [InlineData("Conspiracy Theorist", "Creature — Human Shaman",
        "Whenever this creature attacks, you may pay {1} and discard a card. If you do, draw a card.\nWhenever "
        + "you discard one or more nonland cards, you may exile one of them from your graveyard. If you do, you "
        + "may cast it this turn.")]
    [InlineData("Thunderbolts Conspiracy", "Enchantment",
        "Flash\nWhenever a Villain you control dies, return it to the battlefield under its owner's control "
        + "with a finality counter on it. That creature is a Hero in addition to its other types. (If a "
        + "creature with a finality counter on it would die, exile it instead.)")]
    public void Classify_ConspiracyInTheNameAlone_IsNotDraft(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Draft));
    }
}
