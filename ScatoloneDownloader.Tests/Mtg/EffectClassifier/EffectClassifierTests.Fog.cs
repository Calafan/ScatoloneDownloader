using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // All combat damage of the turn, by an instant, a mode, a kicker or an ability. Ruled 2026-12-25.
    [InlineData("Fog", "Instant",
        "Prevent all combat damage that would be dealt this turn.")]
    [InlineData("Tangle", "Instant",
        "Prevent all combat damage that would be dealt this turn.\nEach attacking creature doesn't untap "
        + "during its controller's next untap step.")]
    [InlineData("Dawn Charm", "Instant",
        "Choose one —\n• Prevent all combat damage that would be dealt this turn.\n• Regenerate target "
        + "creature.\n• Counter target spell that targets you.")]
    [InlineData("Batwing Brume", "Instant",
        "Prevent all combat damage that would be dealt this turn if {W} was spent to cast this spell. Each "
        + "player loses 1 life for each attacking creature they control if {B} was spent to cast this spell. "
        + "(Do both if {W}{B} was spent.)")]
    [InlineData("Angus Mackenzie", "Legendary Creature — Human Cleric",
        "{G}{W}{U}, {T}: Prevent all combat damage that would be dealt this turn. Activate only before the "
        + "combat damage step.")]
    [InlineData("Spore Frog", "Creature — Frog",
        "Sacrifice this creature: Prevent all combat damage that would be dealt this turn.")]
    public void Classify_TheWholeCombatPrevented_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // Some creatures still deal their damage, or only theirs is prevented. Ruled 2026-12-25.
    [InlineData("Moonmist", "Instant",
        "Transform all Humans. Prevent all combat damage that would be dealt this turn by creatures other "
        + "than Werewolves and Wolves. (Only double-faced cards can be transformed.)")]
    [InlineData("Ethereal Haze", "Instant — Arcane",
        "Prevent all damage that would be dealt by creatures this turn.")]
    [InlineData("Snag", "Instant",
        "You may discard a Forest card rather than pay this spell's mana cost.\nPrevent all combat damage that "
        + "would be dealt by unblocked creatures this turn.")]
    [InlineData("Hunter's Ambush", "Instant",
        "Prevent all combat damage that would be dealt by nongreen creatures this turn.")]
    [InlineData("Terrifying Presence", "Instant",
        "Prevent all combat damage that would be dealt by creatures other than target creature this turn.")]
    [InlineData("Encircling Fissure", "Instant",
        "Prevent all combat damage that would be dealt this turn by creatures target opponent "
        + "controls.\nAwaken 2—{4}{W} (If you cast this spell for {4}{W}, also put two +1/+1 counters on target "
        + "land you control and it becomes a 0/0 Elemental creature with haste. It's still a land.)")]
    [InlineData("Obscuring Haze", "Instant",
        "If you control a commander, you may cast this spell without paying its mana cost.\nPrevent all damage "
        + "that would be dealt this turn by creatures your opponents control.")]
    [InlineData("Repel the Abominable", "Instant",
        "Prevent all damage that would be dealt this turn by non-Human sources.")]
    [InlineData("Haze Frog", "Creature — Frog",
        "Flash (You may cast this spell any time you could cast an instant.)\nWhen this creature enters, "
        + "prevent all combat damage that other creatures would deal this turn.")]
    [InlineData("Frontline Strategist", "Creature — Human Soldier",
        "Morph {W} (You may cast this card face down as a 2/2 creature for {3}. Turn it face up any time for "
        + "its morph cost.)\nWhen this creature is turned face up, prevent all combat damage non-Soldier "
        + "creatures would deal this turn.")]
    [InlineData("Radiant Kavu", "Creature — Kavu",
        "{R}{G}{W}: Prevent all combat damage blue creatures and black creatures would deal this turn.")]
    public void Classify_EveryCreatureButSome_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // Every source of a colour, printed or chosen. Ruled 2026-12-25.
    [InlineData("Prismatic Strands", "Instant",
        "Prevent all damage that sources of the color of your choice would deal this turn.\nFlashback—Tap an "
        + "untapped white creature you control. (You may cast this card from your graveyard for its flashback "
        + "cost. Then exile it.)")]
    [InlineData("Luminesce", "Instant",
        "Prevent all damage that black sources and red sources would deal this turn.")]
    public void Classify_AColour_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // Only the player is saved, once. Ruled 2026-12-25.
    [InlineData("Riot Control", "Instant",
        "You gain 1 life for each creature your opponents control. Prevent all damage that would be dealt to "
        + "you this turn.")]
    [InlineData("Inkshield", "Instant",
        "Prevent all combat damage that would be dealt to you this turn. For each 1 damage prevented this "
        + "way, create a 2/1 white and black Inkling creature token with flying.")]
    [InlineData("Selfless Squire", "Creature — Human Soldier",
        "Flash\nWhen this creature enters, prevent all damage that would be dealt to you this turn.\nWhenever "
        + "damage that would be dealt to you is prevented, put that many +1/+1 counters on this creature.")]
    [InlineData("Ultimate Magic: Holy", "Instant",
        "Permanents you control gain indestructible until end of turn. If this spell was cast from exile, "
        + "prevent all damage that would be dealt to you this turn.\nForetell {2}{W} (During your turn, you may "
        + "pay {2} and exile this card from your hand face down. Cast it on a later turn for its foretell "
        + "cost.)")]
    [InlineData("Defend the Hearth", "Instant",
        "Prevent all combat damage that would be dealt to players this turn.")]
    [InlineData("Chameleon Blur", "Instant",
        "Prevent all damage that creatures would deal to players this turn.")]
    [InlineData("Comeuppance", "Instant",
        "Prevent all damage that would be dealt to you and planeswalkers you control this turn by sources you "
        + "don't control. If damage from a creature source is prevented this way, Comeuppance deals that much "
        + "damage to that creature. If damage from a noncreature source is prevented this way, Comeuppance "
        + "deals that much damage to the source's controller.")]
    [InlineData("Morningtide's Light", "Sorcery",
        "Exile any number of target creatures. At the beginning of the next end step, return those cards to "
        + "the battlefield tapped under their owners' control.\nUntil your next turn, prevent all damage that "
        + "would be dealt to you.\nExile Morningtide's Light.")]
    public void Classify_ToYouAlone_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // The damage lands on something else. Ruled 2026-12-25.
    [InlineData("Gideon's Sacrifice", "Instant",
        "Choose a creature or planeswalker you control. All damage that would be dealt this turn to you and "
        + "permanents you control is dealt to the chosen permanent instead (if it's still on the battlefield).")]
    [InlineData("Heroic Sacrifice", "Instant",
        "Choose target creature you control. Until end of turn, all damage that would be dealt to you and "
        + "creatures you control is dealt to the chosen creature instead (if it's still on the battlefield). "
        + "When that creature dies this turn, put its counters on up to one target creature you control and "
        + "draw a card.")]
    [InlineData("Turn the Tables", "Instant",
        "All combat damage that would be dealt to you this turn is dealt to target attacking creature "
        + "instead.")]
    public void Classify_DamageSentElsewhere_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // The attack does not happen: ended, skipped, forbidden, or emptied of attackers. Ruled 2026-12-25.
    [InlineData("Mandate of Peace", "Instant",
        "Cast this spell only during combat.\nYour opponents can't cast spells this turn.\nEnd the combat "
        + "phase. (Remove all attackers and blockers from combat. Exile all spells and abilities from the "
        + "stack, including this spell.)")]
    [InlineData("Moment of Silence", "Instant",
        "Target player skips their next combat phase this turn.")]
    [InlineData("False Peace", "Sorcery",
        "Target player skips all combat phases of their next turn.")]
    [InlineData("Stonehorn Dignitary", "Creature — Rhino Soldier",
        "When this creature enters, target opponent skips their next combat phase.")]
    [InlineData("Orim's Chant", "Instant",
        "Kicker {W} (You may pay an additional {W} as you cast this spell.)\nTarget player can't cast spells "
        + "this turn. If this spell was kicked, creatures can't attack this turn.")]
    [InlineData("Peace Talks", "Sorcery",
        "This turn and next turn, creatures can't attack, and players and permanents can't be the targets of "
        + "spells or activated abilities.")]
    [InlineData("Chronomantic Escape", "Sorcery",
        "Until your next turn, creatures can't attack you. Exile Chronomantic Escape with three time counters "
        + "on it.\nSuspend 3—{2}{W} (Rather than cast this card from your hand, you may pay {2}{W} and exile it "
        + "with three time counters on it. At the beginning of your upkeep, remove a time counter. When the "
        + "last is removed, you may cast it without paying its mana cost.)")]
    [InlineData("Illusionist's Gambit", "Instant",
        "Cast this spell only during the declare blockers step on an opponent's turn.\nRemove all attacking "
        + "creatures from combat and untap them. After this phase, there is an additional combat phase. Each of "
        + "those creatures attacks that combat if able. They can't attack you or planeswalkers you control that "
        + "combat.")]
    public void Classify_NoCombat_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // Protection for the player, or a life total that cannot move, for the turn. Ruled 2026-12-25.
    [InlineData("Teferi's Protection", "Instant",
        "Until your next turn, your life total can't change and you gain protection from everything. All "
        + "permanents you control phase out. (While they're phased out, they're treated as though they don't "
        + "exist. They phase in before you untap during your untap step.)\nExile Teferi's Protection.")]
    [InlineData("The One Ring", "Legendary Artifact",
        "Indestructible\nWhen The One Ring enters, if you cast it, you gain protection from everything until "
        + "your next turn.\nAt the beginning of your upkeep, you lose 1 life for each burden counter on The One "
        + "Ring.\n{T}: Put a burden counter on The One Ring, then draw a card for each burden counter on The One "
        + "Ring.")]
    [InlineData("Seht's Tiger", "Creature — Cat",
        "Flash (You may cast this spell any time you could cast an instant.)\nWhen this creature enters, you "
        + "gain protection from the color of your choice until end of turn. (You can't be targeted, dealt "
        + "damage, or enchanted by anything of the chosen color.)")]
    [InlineData("Eon Frolicker", "Creature — Elemental Otter",
        "Flying\nWhen this creature enters, if you cast it, target opponent takes an extra turn after this "
        + "one. Until your next turn, you and planeswalkers you control gain protection from that player. (You "
        + "and planeswalkers you control can't be targeted, dealt damage, or enchanted by anything controlled "
        + "by that player.)")]
    [InlineData("Flare of Fortitude", "Instant",
        "You may sacrifice a nontoken white creature rather than pay this spell's mana cost.\nUntil end of "
        + "turn, your life total can't change, and permanents you control gain hexproof and indestructible.")]
    [InlineData("Everybody Lives!", "Instant",
        "All creatures gain hexproof and indestructible until end of turn. Players gain hexproof until end of "
        + "turn. Players can't lose life this turn and players can't lose the game or win the game this turn.")]
    public void Classify_YouOutOfReach_IsFog(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // One creature is Pacify, and one source stopped for everybody answers a threat. Ruled 2026-12-25.
    [InlineData("Maze of Ith", "Land",
        "{T}: Untap target attacking creature. Prevent all combat damage that would be dealt to and dealt by "
        + "that creature this turn.")]
    [InlineData("Feint", "Instant",
        "Tap all creatures blocking target attacking creature. Prevent all combat damage that would be dealt "
        + "this turn by that creature and each creature blocking it.")]
    [InlineData("Songstitcher", "Creature — Human Cleric",
        "{1}{W}: Prevent all combat damage that would be dealt this turn by target attacking creature with "
        + "flying.")]
    [InlineData("Pay No Heed", "Instant",
        "Prevent all damage a source of your choice would deal this turn.")]
    [InlineData("Mourner's Shield", "Artifact",
        "Imprint — When this artifact enters, you may exile target card from a graveyard.\n{2}, {T}: Prevent "
        + "all damage that would be dealt this turn by a source of your choice that shares a color with the "
        + "exiled card.")]
    [InlineData("Soul Parry", "Instant",
        "Prevent all damage one or two target creatures would deal this turn.")]
    [InlineData("Mirror Strike", "Instant",
        "All combat damage that would be dealt to you this turn by target unblocked creature is dealt to its "
        + "controller instead.")]
    public void Classify_OneCreatureOrOneSource_IsNotFog(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // The attack still hits you, or only yours are saved: Protection. Ruled 2026-12-25.
    [InlineData("Divine Light", "Sorcery",
        "Prevent all damage that would be dealt this turn to creatures you control.")]
    [InlineData("Forfend", "Instant",
        "Prevent all damage that would be dealt to creatures this turn.")]
    [InlineData("Sivvi's Ruse", "Instant",
        "If an opponent controls a Mountain and you control a Plains, you may cast this spell without paying "
        + "its mana cost.\nPrevent all damage that would be dealt this turn to creatures you control.")]
    [InlineData("Surge of Salvation", "Instant",
        "You and permanents you control gain hexproof until end of turn. Prevent all damage that black and/or "
        + "red sources would deal to creatures you control this turn.")]
    public void Classify_YourCreaturesAlone_IsNotFog(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // It only covers the creature that attacks. Ruled 2026-12-25.
    [InlineData("Leery Fogbeast", "Creature — Beast",
        "Whenever this creature becomes blocked, prevent all combat damage that would be dealt this turn.")]
    [InlineData("Loafing Giant", "Creature — Giant",
        "Whenever this creature attacks or blocks, mill a card. If a land card was milled this way, prevent "
        + "all combat damage this creature would deal this turn.")]
    public void Classify_TheCardsOwnAttack_IsNotFog(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Fog));
    }

    [Theory]
    // The attack is harmless and your creatures are saved with you: both tags. Ruled 2026-12-25.
    [InlineData("Safe Passage", "Instant",
        "Prevent all damage that would be dealt to you and creatures you control this turn.")]
    [InlineData("Endure", "Instant",
        "Prevent all damage that would be dealt to you and permanents you control this turn.")]
    [InlineData("Eerie Interference", "Instant",
        "Prevent all damage that would be dealt to you and creatures you control this turn by creatures.")]
    [InlineData("Channel Harm", "Instant",
        "Prevent all damage that would be dealt to you and permanents you control this turn by sources you "
        + "don't control. If damage is prevented this way, you may have Channel Harm deal that much damage to "
        + "target creature.")]
    [InlineData("You Look Upon the Tarrasque", "Instant",
        "Choose one —\n• Run and Hide — Prevent all combat damage that would be dealt to you and creatures you "
        + "control this turn.\n• Gather Your Courage — Target creature gets +5/+5 and gains indestructible until "
        + "end of turn. All creatures your opponents control able to block that creature this turn do so.")]
    public void Classify_YouAndYoursThisTurn_IsFogAndProtection(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog | CardEffect.Protection));
    }

    [Theory]
    // A shield on the player alone saves nothing else and stops no creature, repeated or not. Ruled
    // 2026-12-25.
    [InlineData("Conservator", "Artifact",
        "{3}, {T}: Prevent the next 2 damage that would be dealt to you this turn.")]
    [InlineData("Circle of Protection: Red", "Enchantment",
        "{1}: The next time a red source of your choice would deal damage to you this turn, prevent that "
        + "damage.")]
    [InlineData("Rune of Protection: Red", "Enchantment",
        "{W}: The next time a red source of your choice would deal damage to you this turn, prevent that "
        + "damage.\nCycling {2} ({2}, Discard this card: Draw a card.)")]
    [InlineData("Cho-Arrim Alchemist", "Creature — Human Spellshaper",
        "{1}{W}{W}, {T}, Discard a card: The next time a source of your choice would deal damage to you this "
        + "turn, prevent that damage. You gain life equal to the damage prevented this way.")]
    [InlineData("Forcefield", "Artifact",
        "{1}: The next time an unblocked creature of your choice would deal combat damage to you this turn, "
        + "prevent all but 1 of that damage.")]
    [InlineData("Invulnerability", "Instant",
        "Buyback {3} (You may pay an additional {3} as you cast this spell. If you do, put this card into "
        + "your hand as it resolves.)\nThe next time a source of your choice would deal damage to you this turn, "
        + "prevent that damage.")]
    [InlineData("Al-abara's Carpet", "Artifact",
        "{5}, {T}: Prevent all damage that would be dealt to you this turn by attacking creatures without "
        + "flying.")]
    [InlineData("Scarecrow", "Artifact Creature — Scarecrow",
        "{6}, {T}: Prevent all damage that would be dealt to you this turn by creatures with flying.")]
    [InlineData("Energy Field", "Enchantment",
        "Prevent all damage that would be dealt to you by sources you don't control.\nWhen a card is put into "
        + "your graveyard from anywhere, sacrifice this enchantment.")]
    [InlineData("Suppressor Skyguard", "Creature — Human Knight",
        "Flying\nWhenever a player attacks you, if that player has another opponent who isn't being attacked, "
        + "prevent all combat damage that would be dealt to you this combat.")]
    [InlineData("Samite Ministration", "Instant",
        "Prevent all damage that would be dealt to you this turn by a source of your choice. Whenever damage "
        + "from a black or red source is prevented this way this turn, you gain that much life.")]
    [InlineData("Deflecting Palm", "Instant",
        "The next time a source of your choice would deal damage to you this turn, prevent that damage. If "
        + "damage is prevented this way, Deflecting Palm deals that much damage to that source's controller.")]
    [InlineData("Reverse Damage", "Instant",
        "The next time a source of your choice would deal damage to you this turn, prevent that damage. You "
        + "gain life equal to the damage prevented this way.")]
    [InlineData("Auriok Replica", "Artifact Creature — Cleric",
        "{W}, Sacrifice this creature: Prevent all damage a source of your choice would deal to you this "
        + "turn.")]
    public void Classify_AShieldOnYouAlone_IsFogAlone(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog));
        Assert.False(effects.HasFlag(CardEffect.Pacify));
        Assert.False(effects.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // The attack is off for a turn, and no creature is locked. Ruled 2026-12-25.
    [InlineData("Selfless Squire", "Creature — Human Soldier",
        "Flash\nWhen this creature enters, prevent all damage that would be dealt to you this turn.\nWhenever "
        + "damage that would be dealt to you is prevented, put that many +1/+1 counters on this creature.")]
    [InlineData("Inspire Awe", "Instant",
        "Prevent all combat damage that would be dealt this turn except combat damage that would be dealt by "
        + "enchanted creatures and enchantment creatures. Scry 2.")]
    [InlineData("Peace Talks", "Sorcery",
        "This turn and next turn, creatures can't attack, and players and permanents can't be the targets of "
        + "spells or activated abilities.")]
    [InlineData("Chronomantic Escape", "Sorcery",
        "Until your next turn, creatures can't attack you. Exile Chronomantic Escape with three time counters "
        + "on it.\nSuspend 3—{2}{W} (Rather than cast this card from your hand, you may pay {2}{W} and exile it "
        + "with three time counters on it. At the beginning of your upkeep, remove a time counter. When the "
        + "last is removed, you may cast it without paying its mana cost.)")]
    public void Classify_AFogForTheTurn_IsNotPacify(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog));
        Assert.False(effects.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // The attackers also stay tapped. Ruled 2026-12-25.
    [InlineData("Tangle", "Instant",
        "Prevent all combat damage that would be dealt this turn.\nEach attacking creature doesn't untap "
        + "during its controller's next untap step.")]
    [InlineData("Spore Cloud", "Instant",
        "Tap all blocking creatures. Prevent all combat damage that would be dealt this turn. Each attacking "
        + "creature and each blocking creature doesn't untap during its controller's next untap step.")]
    [InlineData("Pollen Lullaby", "Instant",
        "Prevent all combat damage that would be dealt this turn. Clash with an opponent. If you win, "
        + "creatures that player controls don't untap during the player's next untap step. (Each clashing "
        + "player reveals the top card of their library, then puts that card on their choice of the top or "
        + "bottom. A player wins if their card had a greater mana value.)")]
    [InlineData("Clinging Mists", "Instant",
        "Prevent all combat damage that would be dealt this turn.\nFateful hour — If you have 5 or less life, "
        + "tap all attacking creatures. Those creatures don't untap during their controller's next untap step.")]
    public void Classify_AFogThatKeepsThemTapped_IsFogAndPacify(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog));
        Assert.True(effects.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // An attack tax that lasts is Pacify, an area shield is Protection, and the card's own damage is
    // neither. Ruled 2026-12-25.
    [InlineData("Propaganda", "Enchantment",
        "Creatures can't attack you unless their controller pays {2} for each creature they control that's "
        + "attacking you.")]
    [InlineData("Blazing Archon", "Creature — Archon",
        "Flying\nCreatures can't attack you.")]
    [InlineData("Blessed Sanctuary", "Enchantment",
        "Prevent all noncombat damage that would be dealt to you and creatures you control.\nWhenever a "
        + "nontoken creature you control enters, create a 2/2 white Unicorn creature token.")]
    [InlineData("Gideon's Intervention", "Enchantment",
        "As this enchantment enters, choose a card name.\nYour opponents can't cast spells with the chosen "
        + "name.\nPrevent all damage that would be dealt to you and permanents you control by sources with the "
        + "chosen name.")]
    [InlineData("Mercenaries", "Creature — Human Mercenary",
        "{3}: The next time this creature would deal damage to you this turn, prevent that damage. Any player "
        + "may activate this ability.")]
    public void Classify_ATaxOrAnAreaShield_IsNotFog(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(effects.HasFlag(CardEffect.Fog));
    }

    [Theory]
    // Cast on their turn it ends the attack, beside the stack. Ruled 2026-12-25.
    [InlineData("Time Stop", "Instant",
        "End the turn. (Exile all spells and abilities, including this spell. The player whose turn it is "
        + "discards down to their maximum hand size. Damage heals and \"this turn\" and \"until end of turn\" "
        + "effects end.)")]
    [InlineData("Discontinuity", "Instant",
        "During your turn, this spell costs {2}{U}{U} less to cast.\nEnd the turn. (Exile all spells and "
        + "abilities from the stack, including this card. The player whose turn it is discards down to their "
        + "maximum hand size. Damage wears off, and \"this turn\" and \"until end of turn\" effects end.)")]
    [InlineData("Glorious End", "Instant",
        "End the turn. (Exile all spells and abilities from the stack, including this card. The player whose "
        + "turn it is discards down to their maximum hand size. Damage wears off, and \"this turn\" and \"until "
        + "end of turn\" effects end.)\nAt the beginning of your next end step, you lose the game.")]
    [InlineData("Hurkyl's Final Meditation", "Instant",
        "During turns other than yours, this spell costs {3} more to cast.\nReturn all nonland permanents to "
        + "their owners' hands. End the turn. (Exile all spells and abilities from the stack, including this "
        + "card. The player whose turn it is discards down to their maximum hand size. Damage wears off, and "
        + "\"this turn\" and \"until end of turn\" effects end.)")]
    public void Classify_TheTurnEndedByAnInstant_IsFogAndCounter(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog | CardEffect.Counter));
    }

    [Theory]
    // Yours are saved with you, or in your place: both tags. Ruled 2026-12-25.
    [InlineData("Divine Deflection", "Instant",
        "Prevent the next X damage that would be dealt to you and/or permanents you control this turn. If "
        + "damage is prevented this way, Divine Deflection deals that much damage to any target.")]
    [InlineData("Shadowbane", "Instant",
        "The next time a source of your choice would deal damage to you and/or creatures you control this "
        + "turn, prevent that damage. If damage from a black source is prevented this way, you gain that much "
        + "life.")]
    [InlineData("Refraction Trap", "Instant — Trap",
        "If an opponent cast a red instant or sorcery spell this turn, you may pay {W} rather than pay this "
        + "spell's mana cost.\nPrevent the next 3 damage that a source of your choice would deal to you and/or "
        + "permanents you control this turn. If damage is prevented this way, Refraction Trap deals that much "
        + "damage to any target.")]
    public void Classify_YouAndOrYours_IsFogAndProtection(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(effects.HasFlag(CardEffect.Fog | CardEffect.Protection));
    }

    [Theory]
    // Your own turn ended, a defeat put off, and damage lessened or sent to a creature leave the attack
    // on. Ruled 2026-12-25.
    [InlineData("Ultima", "Sorcery",
        "Destroy all artifacts and creatures. End the turn. (Exile all spells and abilities from the stack, "
        + "including this card. The player whose turn it is discards down to their maximum hand size. Damage "
        + "wears off, and \"this turn\" and \"until end of turn\" effects end.)")]
    [InlineData("Obeka, Brute Chronologist", "Legendary Creature — Ogre Wizard",
        "{T}: The player whose turn it is may end the turn. (Exile all spells and abilities from the stack. "
        + "The player whose turn it is discards down to their maximum hand size. Damage wears off, and \"this "
        + "turn\" and \"until end of turn\" effects end.)")]
    [InlineData("Sundial of the Infinite", "Artifact",
        "{1}, {T}: End the turn. Activate only during your turn. (Exile all spells and abilities from the "
        + "stack. Discard down to your maximum hand size. Damage wears off, and \"this turn\" and \"until end of "
        + "turn\" effects end.)")]
    [InlineData("Angel's Grace", "Instant",
        "Split second (As long as this spell is on the stack, players can't cast spells or activate abilities "
        + "that aren't mana abilities.)\nYou can't lose the game this turn and your opponents can't win the game "
        + "this turn. Until end of turn, damage that would reduce your life total to less than 1 reduces it to "
        + "1 instead.")]
    [InlineData("Angel of Grace", "Creature — Angel",
        "Flash\nFlying\nWhen this creature enters, until end of turn, damage that would reduce your life total "
        + "to less than 1 reduces it to 1 instead.\n{4}{W}{W}, Exile this card from your graveyard: Your life "
        + "total becomes 10.")]
    [InlineData("Heart-Shaped Herb", "Artifact",
        "If a source an opponent controls would deal damage to you, prevent 1 of that damage.\n{2}, {T}, "
        + "Sacrifice this artifact: You may sacrifice a creature. If you do, return that card to the "
        + "battlefield under its owner's control with three +1/+1 counters on it and you become the monarch.")]
    [InlineData("Urza's Armor", "Artifact",
        "If a source would deal damage to you, prevent 1 of that damage.")]
    [InlineData("Pariah", "Enchantment — Aura",
        "Enchant creature\nAll damage that would be dealt to you is dealt to enchanted creature instead.")]
    [InlineData("Veteran Bodyguard", "Creature — Human",
        "As long as this creature is untapped, all damage that would be dealt to you by unblocked creatures "
        + "is dealt to this creature instead.")]
    [InlineData("Harm's Way", "Instant",
        "The next 2 damage that a source of your choice would deal to you and/or permanents you control this "
        + "turn is dealt to any target instead.")]
    public void Classify_TheAttackStillLands_IsNotFog(string name, string typeLine, string oracle)
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(effects.HasFlag(CardEffect.Fog));
    }
}
