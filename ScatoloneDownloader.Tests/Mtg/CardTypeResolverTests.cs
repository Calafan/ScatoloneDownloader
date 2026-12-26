using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

/// <summary>
/// The card types the tagger's type filter offers: every card type on every
/// face, supertypes and subtypes left out, in the order of CardTypeResolver.All.
/// </summary>
public sealed class CardTypeResolverTests
{
    [Theory]
    [InlineData("Instant", "Instant")]
    [InlineData("Creature — Goblin", "Creature")]
    [InlineData("Artifact Creature — Construct", "Creature,Artifact")]
    [InlineData("Land Creature — Forest Dryad", "Creature,Land")]
    [InlineData("Legendary Enchantment Creature — God", "Creature,Enchantment")]
    [InlineData("Legendary Planeswalker — Jace", "Planeswalker")]
    [InlineData("Battle — Siege", "Battle")]
    public void Resolve_KeepsEveryCardTypeOfTheLine(string typeLine, string expected)
    {
        Assert.Equal(expected.Split(','), CardTypeResolver.Resolve(typeLine));
    }

    [Theory]
    // Supertypes are not card types, and a subtype that reads like a word of
    // its own (Arcane, Equipment) sits after the dash.
    [InlineData("Basic Snow Land — Forest", "Land")]
    [InlineData("Legendary Artifact — Equipment", "Artifact")]
    [InlineData("Instant — Arcane", "Instant")]
    // A token's "Token" is not a type: the Reference status already asks for it.
    [InlineData("Token Creature — Goblin", "Creature")]
    public void Resolve_LeavesOutSupertypesSubtypesAndToken(string typeLine, string expected)
    {
        Assert.Equal(expected.Split(','), CardTypeResolver.Resolve(typeLine));
    }

    [Theory]
    // Every face counts, and a type on both faces is listed once.
    [InlineData("Sorcery // Land", "Sorcery,Land")]
    [InlineData("Creature — Human Werewolf // Creature — Werewolf", "Creature")]
    [InlineData("Legendary Artifact // Legendary Creature — God", "Creature,Artifact")]
    // The back face's types sit after the front's dash: cut the line before
    // splitting it into faces and the planeswalker is lost.
    [InlineData("Legendary Creature — Human Wizard // Legendary Planeswalker — Jace", "Creature,Planeswalker")]
    public void Resolve_ReadsEveryFace(string typeLine, string expected)
    {
        Assert.Equal(expected.Split(','), CardTypeResolver.Resolve(typeLine));
    }

    [Theory]
    [InlineData("Tribal Instant — Goblin")]
    [InlineData("Kindred Instant — Goblin")]
    public void Resolve_ReadsTribalAsKindred(string typeLine)
    {
        Assert.Equal(["Instant", "Kindred"], CardTypeResolver.Resolve(typeLine));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Emblem — Ajani")]
    public void Resolve_ALineWithNoCardType_HasNone(string typeLine)
    {
        Assert.Empty(CardTypeResolver.Resolve(typeLine));
    }
}
