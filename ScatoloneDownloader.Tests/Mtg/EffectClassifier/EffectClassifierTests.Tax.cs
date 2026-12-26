using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // For everybody or for the opponents.
    [InlineData("Sphere of Resistance", "Artifact",
        "Spells cost {1} more to cast.")]
    [InlineData("Thalia, Guardian of Thraben", "Legendary Creature — Human Soldier",
        "First strike\nNoncreature spells cost {1} more to cast.")]
    [InlineData("Aura of Silence", "Enchantment",
        "Artifact and enchantment spells your opponents cast cost {2} more to cast.\nSacrifice this "
        + "enchantment: Destroy target artifact or enchantment.")]
    [InlineData("Suppression Field", "Enchantment",
        "Activated abilities cost {2} more to activate unless they're mana abilities.")]
    [InlineData("Trinisphere", "Artifact",
        "As long as this artifact is untapped, each spell that would cost less than three mana to cast costs "
        + "three mana to cast. (Additional mana in the cost may be paid with any color of mana or colorless "
        + "mana. For example, a spell that would cost {1}{B} to cast costs {2}{B} to cast instead.)")]
    [InlineData("Damping Sphere", "Artifact",
        "If a land is tapped for two or more mana, it produces {C} instead of any other type and amount.\nEach "
        + "spell a player casts costs {1} more to cast for each other spell that player has cast this turn.")]
    [InlineData("Catalyst Stone", "Artifact",
        "Flashback costs you pay cost {2} less.\nFlashback costs your opponents pay cost {2} more.")]
    [InlineData("Brutal Suppression", "Enchantment",
        "Activated abilities of nontoken Rebels cost an additional \"Sacrifice a land\" to activate.")]
    [InlineData("Curse of Silence", "Enchantment — Aura Curse",
        "Enchant player\nAs this Aura enters, choose a card name.\nSpells with the chosen name enchanted player "
        + "casts cost {2} more to cast.\nWhenever enchanted player casts a spell with the chosen name, you may "
        + "sacrifice this Aura. If you do, draw a card.")]
    public void Classify_SpellsOrAbilitiesThatCostMore_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // One a turn, only on your own turn, a kind or a name.
    [InlineData("Rule of Law", "Enchantment",
        "Each player can't cast more than one spell each turn.")]
    [InlineData("Ethersworn Canonist", "Artifact Creature — Human Cleric",
        "Each player who has cast a nonartifact spell this turn can't cast additional nonartifact spells.")]
    [InlineData("Meddling Mage", "Creature — Human Wizard",
        "As this creature enters, choose a nonland card name.\nSpells with the chosen name can't be cast.")]
    [InlineData("Grand Abolisher", "Creature — Human Cleric",
        "During your turn, your opponents can't cast spells or activate abilities of artifacts, creatures, or "
        + "enchantments.")]
    [InlineData("Teferi, Mage of Zhalfir", "Legendary Creature — Human Wizard",
        "Flash\nCreature cards you own that aren't on the battlefield have flash.\nEach opponent can cast "
        + "spells only any time they could cast a sorcery.")]
    [InlineData("Dosan the Falling Leaf", "Legendary Creature — Human Monk",
        "Players can cast spells only during their own turns.")]
    [InlineData("Curse of Exhaustion", "Enchantment — Aura Curse",
        "Enchant player\nEnchanted player can't cast more than one spell each turn.")]
    [InlineData("Sen Triplets", "Legendary Artifact Creature — Human Wizard",
        "At the beginning of your upkeep, choose target opponent. This turn, that player can't cast spells or "
        + "activate abilities and plays with their hand revealed. You may play lands and cast spells from that "
        + "player's hand this turn.")]
    [InlineData("Mana Maze", "Enchantment",
        "Players can't cast spells that share a color with the spell most recently cast this turn.")]
    [InlineData("Yasharn, Implacable Earth", "Legendary Creature — Elemental Boar",
        "When Yasharn enters, search your library for a basic Forest card and a basic Plains card, reveal "
        + "those cards, put them into your hand, then shuffle.\nPlayers can't pay life or sacrifice nonland "
        + "permanents to cast spells or activate abilities.")]
    [InlineData("Containment Priest", "Creature — Human Cleric",
        "Flash\nIf a nontoken creature would enter and it wasn't cast, exile it instead.")]
    public void Classify_SpellsThatCannotBeCast_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // Of a kind, of a name, or on entering.
    [InlineData("Null Rod", "Artifact",
        "Activated abilities of artifacts can't be activated.")]
    [InlineData("Pithing Needle", "Artifact",
        "As this artifact enters, choose a card name.\nActivated abilities of sources with the chosen name "
        + "can't be activated unless they're mana abilities.")]
    [InlineData("Torpor Orb", "Artifact",
        "Creatures entering don't cause abilities to trigger.")]
    [InlineData("The Immortal Sun", "Legendary Artifact",
        "Players can't activate planeswalkers' loyalty abilities.\nAt the beginning of your draw step, draw an "
        + "additional card.\nSpells you cast cost {1} less to cast.\nCreatures you control get +1/+1.")]
    [InlineData("Strict Proctor", "Creature — Spirit Cleric",
        "Flying\nWhenever a permanent entering causes a triggered ability to trigger, counter that ability "
        + "unless its controller pays {2}.")]
    [InlineData("Karn, Argent Defender", "Legendary Artifact Creature — Golem",
        "Artifacts and creatures entering the battlefield don't cause abilities to trigger.")]
    public void Classify_AbilitiesSwitchedOff_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // Lands and permanents.
    [InlineData("Winter Orb", "Artifact",
        "As long as this artifact is untapped, players can't untap more than one land during their untap "
        + "steps.")]
    [InlineData("Hokori, Dust Drinker", "Legendary Creature — Spirit",
        "Lands don't untap during their controllers' untap steps.\nAt the beginning of each player's upkeep, "
        + "that player untaps a land they control.")]
    [InlineData("Stasis", "Enchantment",
        "Players skip their untap steps.\nAt the beginning of your upkeep, sacrifice this enchantment unless "
        + "you pay {U}.")]
    [InlineData("Choke", "Enchantment",
        "Islands don't untap during their controllers' untap steps.")]
    public void Classify_UntappingRationed_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // What the opponents play, or everything.
    [InlineData("Kismet", "Enchantment",
        "Artifacts, creatures, and lands your opponents control enter tapped.")]
    [InlineData("Urabrask the Hidden", "Legendary Creature — Phyrexian Praetor",
        "Creatures you control have haste.\nCreatures your opponents control enter tapped.")]
    [InlineData("Orb of Dreams", "Artifact",
        "Permanents enter tapped.")]
    [InlineData("Spider-Woman, Stunning Savior", "Legendary Creature — Spider Human Hero",
        "Flying\nVenom Blast — Artifacts and creatures your opponents control enter tapped.")]
    public void Classify_EnteringTapped_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // The ban stays.
    [InlineData("Leonin Arbiter", "Creature — Cat Cleric",
        "Players can't search libraries. Any player may pay {2} for that player to ignore this effect until "
        + "end of turn.")]
    [InlineData("Narset, Parter of Veils", "Legendary Planeswalker — Narset",
        "Each opponent can't draw more than one card each turn.\n−2: Look at the top four cards of your "
        + "library. You may reveal a noncreature, nonland card from among them and put it into your hand. Put "
        + "the rest on the bottom of your library in a random order.")]
    [InlineData("Territorial Dispute", "Enchantment",
        "At the beginning of your upkeep, sacrifice this enchantment unless you sacrifice a land.\nPlayers "
        + "can't play lands.")]
    [InlineData("City in a Bottle", "Artifact",
        "Whenever one or more other nontoken permanents with a name originally printed in the Arabian Nights "
        + "expansion are on the battlefield, their controllers sacrifice them.\nPlayers can't cast spells or "
        + "play lands with a name originally printed in the Arabian Nights expansion.")]
    [InlineData("Notion Thief", "Creature — Human Rogue",
        "Flash\nIf an opponent would draw a card except the first one they draw in each of their draw steps, "
        + "instead that player skips that draw and you draw a card.")]
    [InlineData("Possessed Portal", "Artifact",
        "If a player would draw a card, that player skips that draw instead.\nAt the beginning of each end "
        + "step, each player sacrifices a permanent of their choice unless they discard a card.")]
    [InlineData("Opposition Agent", "Creature — Human Rogue",
        "Flash\nYou control your opponents while they're searching their libraries.\nWhile an opponent is "
        + "searching their library, they exile each card they find. You may play those cards for as long as "
        + "they remain exiled, and you may spend mana as though it were mana of any color to cast them.")]
    [InlineData("Ashiok, Dream Render", "Legendary Planeswalker — Ashiok",
        "Spells and abilities your opponents control can't cause their controller to search their "
        + "library.\n−1: Target player mills four cards. Then exile each opponent's graveyard.")]
    public void Classify_NoSearchingNoExtraCardsNoLands_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // By a permanent, on every spell of a kind.
    [InlineData("Chalice of the Void", "Artifact",
        "This artifact enters with X charge counters on it.\nWhenever a player casts a spell with mana value "
        + "equal to the number of charge counters on this artifact, counter that spell.")]
    [InlineData("Nether Void", "World Enchantment",
        "Whenever a player casts a spell, counter it unless that player pays {3}.")]
    [InlineData("Spelltithe Enforcer", "Creature — Elephant Wizard",
        "Whenever an opponent casts a spell, that player sacrifices a permanent of their choice unless they "
        + "pay {1}.")]
    public void Classify_EachSpellCounteredOrPaidFor_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // Paid for or lost.
    [InlineData("The Tabernacle at Pendrell Vale", "Legendary Land",
        "All creatures have \"At the beginning of your upkeep, destroy this creature unless you pay {1}.\"")]
    [InlineData("Kataki, War's Wage", "Legendary Creature — Spirit",
        "All artifacts have \"At the beginning of your upkeep, sacrifice this artifact unless you pay {1}.\"")]
    public void Classify_AnUpkeepForEverybody_IsTax(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }

    [Theory]
    // A ban of one turn, one permanent locked, your own spells, a price for aiming at yours, a price for more targets, creatures kept tapped, a card drawn if they do not pay.
    [InlineData("Silence", "Instant",
        "Your opponents can't cast spells this turn.")]
    [InlineData("Orim's Chant", "Instant",
        "Kicker {W} (You may pay an additional {W} as you cast this spell.)\nTarget player can't cast spells "
        + "this turn. If this spell was kicked, creatures can't attack this turn.")]
    [InlineData("Abeyance", "Instant",
        "Until end of turn, target player can't cast instant or sorcery spells, and that player can't "
        + "activate abilities that aren't mana abilities.\nDraw a card.")]
    [InlineData("Hope of Ghirapur", "Legendary Artifact Creature — Thopter",
        "Flying\nSacrifice Hope of Ghirapur: Until your next turn, target player who was dealt combat damage "
        + "by Hope of Ghirapur this turn can't cast noncreature spells.")]
    [InlineData("Elspeth Conquers Death", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Exile "
        + "target permanent an opponent controls with mana value 3 or greater.\nII — Noncreature spells your "
        + "opponents cast cost {2} more to cast until your next turn.\nIII — Return target creature or "
        + "planeswalker card from your graveyard to the battlefield. Put a +1/+1 counter or a loyalty counter "
        + "on it.")]
    [InlineData("Arrest", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature can't attack or block, and its activated abilities can't be "
        + "activated.")]
    [InlineData("Derelor", "Creature — Thrull",
        "Black spells you cast cost {B} more to cast.")]
    [InlineData("Icefall Regent", "Creature — Dragon",
        "Flying\nWhen this creature enters, tap target creature an opponent controls. That creature doesn't "
        + "untap during its controller's untap step for as long as you control this creature.\nSpells your "
        + "opponents cast that target this creature cost {2} more to cast.")]
    [InlineData("Fireball", "Sorcery",
        "This spell costs {1} more to cast for each target beyond the first.\nFireball deals X damage divided "
        + "evenly, rounded down, among any number of targets.")]
    [InlineData("Meekstone", "Artifact",
        "Creatures with power 3 or greater don't untap during their controllers' untap steps.")]
    [InlineData("Rhystic Study", "Enchantment",
        "Whenever an opponent casts a spell, you may draw a card unless that player pays {1}.")]
    [InlineData("Blood Moon", "Enchantment",
        "Nonbasic lands are Mountains.")]
    [InlineData("Humility", "Enchantment",
        "All creatures lose all abilities and have base power and toughness 1/1.")]
    [InlineData("Propaganda", "Enchantment",
        "Creatures can't attack you unless their controller pays {2} for each creature they control that's "
        + "attacking you.")]
    [InlineData("Mana Vapors", "Sorcery",
        "Lands target player controls don't untap during their next untap step.")]
    [InlineData("Ashes of the Abhorrent", "Enchantment",
        "Players can't cast spells from graveyards or activate abilities of cards in graveyards.\nWhenever a "
        + "creature dies, you gain 1 life.")]
    [InlineData("Turf Wound", "Instant",
        "Target player can't play lands this turn.\nDraw a card.")]
    [InlineData("Charix, the Raging Isle", "Legendary Creature — Leviathan Crab",
        "Spells your opponents cast that target Charix cost {2} more to cast.\n{3}: Charix gets +X/-X until "
        + "end of turn, where X is the number of Islands you control.")]
    [InlineData("Oppressive Rays", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature can't attack or block unless its controller pays {3}.\nActivated "
        + "abilities of enchanted creature cost {3} more to activate.")]
    [InlineData("Elite Spellbinder", "Creature — Human Cleric",
        "Flying\nWhen this creature enters, look at target opponent's hand. You may exile a nonland card from "
        + "it. For as long as that card remains exiled, its owner may play it. A spell cast this way costs {2} "
        + "more to cast.")]
    [InlineData("Academy Loremaster", "Creature — Human Wizard",
        "At the beginning of each player's draw step, that player may draw an additional card. If they do, "
        + "spells they cast this turn cost {2} more to cast.")]
    [InlineData("Thran Portal", "Land — Gate",
        "This land enters tapped unless you control two or fewer other lands.\nAs this land enters, choose a "
        + "basic land type.\nThis land is the chosen type in addition to its other types.\nMana abilities of this "
        + "land cost an additional 1 life to activate.")]
    public void Classify_OneTurnOnePermanentOrYours_IsNotTax(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Tax));
    }
}
