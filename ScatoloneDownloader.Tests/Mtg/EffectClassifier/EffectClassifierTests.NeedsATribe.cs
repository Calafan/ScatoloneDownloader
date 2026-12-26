using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    // What the card does only if you control a creature type, or if the creature is one. A printed type
    // on the board counts for every tag.
    [Theory]
    [InlineData("Arterial Flow", "Sorcery", CardEffect.Burn,
        "Each opponent discards two cards. If you control a Vampire, each opponent loses 2 life and you gain "
        + "2 life.")]
    [InlineData("Take Out the Trash", "Instant", CardEffect.Filter,
        "Take Out the Trash deals 3 damage to target creature or planeswalker. If you control a Raccoon, you "
        + "may discard a card. If you do, draw a card.")]
    [InlineData("Compelling Deterrence", "Instant", CardEffect.Discard,
        "Return target nonland permanent to its owner's hand. Then that player discards a card if you control "
        + "a Zombie.")]
    [InlineData("Avacyn's Collar", "Artifact — Equipment", CardEffect.Tokens,
        "Equipped creature gets +1/+0 and has vigilance.\nWhenever equipped creature dies, if it was a Human, "
        + "create a 1/1 white Spirit creature token with flying.\nEquip {2}")]
    [InlineData("Butcher's Cleaver", "Artifact — Equipment", CardEffect.LifeGain,
        "Equipped creature gets +3/+0.\nAs long as equipped creature is a Human, it has lifelink.\nEquip {3}")]
    [InlineData("Fathom Fleet Captain", "Creature — Human Pirate", CardEffect.Tokens,
        "Menace\nWhenever this creature attacks, if you control another nontoken Pirate, you may pay {2}. If "
        + "you do, create a 2/2 black Pirate creature token with menace.")]
    [InlineData("Altar of the Pantheon", "Artifact", CardEffect.LifeGain,
        "Your devotion to each color and each combination of colors is increased by one.\n{T}: Add one mana of "
        + "any color. If you control a God, a Demigod, or a legendary enchantment, you gain 1 life.")]
    [InlineData("Clutch of Undeath", "Enchantment — Aura", CardEffect.Buff,
        "Enchant creature\nEnchanted creature gets +3/+3 as long as it's a Zombie. Otherwise, it gets -3/-3.")]
    [InlineData("Bonds of Faith", "Enchantment — Aura", CardEffect.Buff,
        "Enchant creature\nEnchanted creature gets +2/+2 as long as it's a Human. Otherwise, it can't attack "
        + "or block.")]
    [InlineData("Protocol Knight", "Creature — Human Knight", CardEffect.Pacify,
        "When this creature enters, tap target creature an opponent controls. Put a stun counter on that "
        + "creature if you control another Knight. (If a permanent with a stun counter would become untapped, "
        + "remove one from it instead.)")]
    [InlineData("Thranduil's Company", "Creature — Elf Soldier", CardEffect.Ramp,
        "As long as you control another Elf, you may play an additional land on each of your turns.\nLandfall "
        + "— Whenever a land you control enters, put two +1/+1 counters on target creature you control. It "
        + "gains vigilance until end of turn.")]
    [InlineData("Scroll of Griselbrand", "Artifact", CardEffect.Burn,
        "{1}, Sacrifice this artifact: Target opponent discards a card. If you control a Demon, that player "
        + "loses 3 life.")]
    [InlineData("Sharpened Pitchfork", "Artifact — Equipment", CardEffect.Buff,
        "Equipped creature has first strike.\nAs long as equipped creature is a Human, it gets +1/+1.\nEquip "
        + "{1}")]
    [InlineData("Foul-Tongue Invocation", "Instant", CardEffect.LifeGain,
        "As an additional cost to cast this spell, you may reveal a Dragon card from your hand.\nTarget player "
        + "sacrifices a creature of their choice. If you revealed a Dragon card or controlled a Dragon as you "
        + "cast this spell, you gain 4 life.")]
    [InlineData("Lovisa Coldeyes", "Legendary Creature — Human", CardEffect.Buff,
        "Each creature that's a Barbarian, a Warrior, or a Berserker gets +2/+2 and has haste.")]
    [InlineData("Relic Vial", "Artifact", CardEffect.Burn,
        "{2}, {T}, Sacrifice a creature: Draw a card.\nAs long as you control a Cleric, this artifact has "
        + "\"Whenever a creature you control dies, each opponent loses 1 life and you gain 1 life.\"")]
    [InlineData("Aspiring Champion", "Creature — Astartes Warrior", CardEffect.Burn,
        "Menace\nRuinous Ascension — When this creature deals combat damage to a player, sacrifice it. If you "
        + "do, reveal cards from the top of your library until you reveal a creature card. Put that card onto "
        + "the battlefield, then shuffle the rest into your library. If that creature is a Demon, it deals "
        + "damage equal to its power to each opponent.")]
    public void Classify_TheDecember26Ruling_ConditionOnATribe_EarnsNoTag(string name, string typeLine, CardEffect effect, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(effect));
    }

    // Several members tapped, or another one sacrificed.
    [Theory]
    [InlineData("Catapult Master", "Creature — Human Soldier", CardEffect.Removal,
        "Tap five untapped Soldiers you control: Exile target creature.")]
    [InlineData("Shadow-Rite Priest", "Creature — Human Cleric", CardEffect.Tutor,
        "Other Clerics you control get +1/+1.\n{3}{B}{B}, {T}, Sacrifice another Cleric: Search your library "
        + "for a black creature card, put it onto the battlefield, then shuffle.")]
    [InlineData("Captivating Vampire", "Creature — Vampire", CardEffect.Steal,
        "Other Vampire creatures you control get +1/+1.\nTap five untapped Vampires you control: Gain control "
        + "of target creature. It becomes a Vampire in addition to its other types.")]
    [InlineData("Voice of the Woods", "Creature — Elf", CardEffect.Tokens,
        "Tap five untapped Elves you control: Create a 7/7 green Elemental creature token with trample. (It "
        + "can deal excess combat damage to the player or planeswalker it's attacking.)")]
    [InlineData("Heritage Druid", "Creature — Elf Druid", CardEffect.Ramp,
        "Tap three untapped Elves you control: Add {G}{G}{G}.")]
    [InlineData("Supreme Inquisitor", "Creature — Human Wizard", CardEffect.Mill,
        "Tap five untapped Wizards you control: Search target player's library for up to five cards and exile "
        + "them. Then that player shuffles.")]
    [InlineData("Kumena, Tyrant of Orazca", "Legendary Creature — Merfolk Shaman", CardEffect.CardAdvantage,
        "Tap another untapped Merfolk you control: Kumena can't be blocked this turn.\nTap three untapped "
        + "Merfolk you control: Draw a card.\nTap five untapped Merfolk you control: Put a +1/+1 counter on each "
        + "Merfolk you control.")]
    [InlineData("Skirk Fire Marshal", "Creature — Goblin", CardEffect.Wipe,
        "Protection from red\nTap five untapped Goblins you control: This creature deals 10 damage to each "
        + "creature and each player.")]
    [InlineData("Gallows at Willow Hill", "Artifact", CardEffect.Removal,
        "{3}, {T}, Tap three untapped Humans you control: Destroy target creature. Its controller creates a "
        + "1/1 white Spirit creature token with flying.")]
    [InlineData("Keeper of the Nine Gales", "Creature — Bird Wizard", CardEffect.Bounce,
        "Flying\n{T}, Tap two untapped Birds you control: Return target permanent to its owner's hand.")]
    [InlineData("Inalla, Archmage Ritualist", "Legendary Creature — Human Wizard", CardEffect.Burn,
        "Eminence — Whenever another nontoken Wizard you control enters, if Inalla is in the command zone or "
        + "on the battlefield, you may pay {1}. If you do, create a token that's a copy of that Wizard. The "
        + "token gains haste. Exile it at the beginning of the next end step.\nTap five untapped Wizards you "
        + "control: Target player loses 7 life.")]
    public void Classify_TheDecember26Ruling_CostOtherMembersPay_EarnsNoTag(string name, string typeLine, CardEffect effect, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(effect));
    }

    // Damage, life or cards when another member does something or is cast, a member looked for among the
    // first cards, lifelink lent to the tribe.
    [Theory]
    [InlineData("Mary Jane Watson", "Legendary Creature — Human Performer", CardEffect.CardAdvantage,
        "Whenever a Spider you control enters, draw a card. This ability triggers only once each turn.")]
    [InlineData("Skemfar Avenger", "Creature — Elf Berserker", CardEffect.CardAdvantage,
        "Whenever another nontoken Elf or Berserker you control dies, you draw a card and you lose 1 life.")]
    [InlineData("Invasion Tactics", "Enchantment", CardEffect.CardAdvantage,
        "When this enchantment enters, creatures you control get +2/+2 until end of turn.\nWhenever one or "
        + "more Allies you control deal combat damage to a player, draw a card.")]
    [InlineData("The Great Goblin", "Legendary Creature — Goblin Noble", CardEffect.CardAdvantage,
        "Whenever you put one or more counters on a Goblin, Orc, or Army you control, The Great Goblin deals "
        + "2 damage to target opponent.\nWhenever another Goblin, Orc, or Army you control dies, exile the top "
        + "card of your library. You may play it until the end of your next turn.")]
    [InlineData("Kiora, Sovereign of the Deep", "Legendary Creature — Merfolk Noble", CardEffect.CardAdvantage,
        "Vigilance, ward {3}\nWhenever you cast a Kraken, Leviathan, Octopus, or Serpent spell from your hand, "
        + "look at the top X cards of your library, where X is that spell's mana value. You may cast a spell "
        + "with mana value less than X from among them without paying its mana cost. Put the rest on the bottom "
        + "of your library in a random order.")]
    [InlineData("Laid to Rest", "Enchantment", CardEffect.CardAdvantage,
        "Whenever a Human you control dies, draw a card.\nWhenever a creature you control with a +1/+1 counter "
        + "on it dies, you gain 2 life.")]
    [InlineData("Winota, Joiner of Forces", "Legendary Creature — Human Warrior", CardEffect.CardAdvantage,
        "Whenever a non-Human creature you control attacks, look at the top six cards of your library. You "
        + "may put a Human creature card from among them onto the battlefield tapped and attacking. It gains "
        + "indestructible until end of turn. Put the rest of the cards on the bottom of your library in a "
        + "random order.")]
    [InlineData("Ureni of the Unwritten", "Legendary Creature — Spirit Dragon", CardEffect.CardAdvantage,
        "Flying, trample\nWhenever Ureni enters or attacks, look at the top eight cards of your library. You "
        + "may put a Dragon creature card from among them onto the battlefield. Put the rest on the bottom of "
        + "your library in a random order.")]
    [InlineData("Gishath, Sun's Avatar", "Legendary Creature — Dinosaur Avatar", CardEffect.CardAdvantage,
        "Vigilance, trample, haste\nWhenever Gishath deals combat damage to a player, reveal that many cards "
        + "from the top of your library. Put any number of Dinosaur creature cards from among them onto the "
        + "battlefield and the rest on the bottom of your library in a random order.")]
    [InlineData("Avengers Tower", "Land", CardEffect.CardAdvantage,
        "{T}: Add {C}.\n{T}: Add one mana of any color. Spend this mana only to cast a Hero spell or to "
        + "activate an ability of a Hero source.\n{4}, {T}: Look at the top three cards of your library. You may "
        + "reveal a Hero card from among them and put it into your hand. Put the rest on the bottom of your "
        + "library in any order.")]
    [InlineData("Righteous Valkyrie", "Creature — Angel Cleric", CardEffect.LifeGain,
        "Flying\nWhenever another Angel or Cleric you control enters, you gain life equal to that creature's "
        + "toughness.\nAs long as you have at least 7 life more than your starting life total, creatures you "
        + "control get +2/+2.")]
    [InlineData("Circle of Confinement", "Enchantment", CardEffect.LifeGain,
        "When this enchantment enters, exile target creature an opponent controls with mana value 3 or less "
        + "until this enchantment leaves the battlefield.\nWhenever an opponent casts a Vampire spell with the "
        + "same name as a card exiled with this enchantment, you gain 2 life.")]
    [InlineData("Bog-Strider Ash", "Creature — Treefolk Shaman", CardEffect.LifeGain,
        "Swampwalk (This creature can't be blocked as long as defending player controls a Swamp.)\nWhenever a "
        + "player casts a Goblin spell, you may pay {G}. If you do, you gain 2 life.")]
    [InlineData("Sokka's Charge", "Enchantment", CardEffect.LifeGain,
        "During your turn, Allies you control have double strike and lifelink.")]
    [InlineData("Lo and Li, Twin Tutors", "Legendary Creature — Human Advisor", CardEffect.LifeGain,
        "When Lo and Li enter, search your library for a Lesson or Noble card, reveal it, put it into your "
        + "hand, then shuffle.\nNoble creatures you control and Lesson spells you control have lifelink.")]
    [InlineData("Valko Indorian", "Legendary Creature — Human Wizard", CardEffect.LifeGain,
        "Rulebreaker — A deck with this commander can have Phyrexian cards of any color identity and any "
        + "basic land cards.\nPhyrexian creatures you control have menace and lifelink.")]
    [InlineData("Be'lakor, the Dark Master", "Legendary Creature — Demon Noble", CardEffect.Burn,
        "Flying\nPrince of Chaos — When Be'lakor enters, you draw X cards and you lose X life, where X is the "
        + "number of Demons you control.\nLord of Torment — Whenever another Demon you control enters, it deals "
        + "damage equal to its power to any target.")]
    [InlineData("Be'lakor, the Dark Master", "Legendary Creature — Demon Noble", CardEffect.Removal,
        "Flying\nPrince of Chaos — When Be'lakor enters, you draw X cards and you lose X life, where X is the "
        + "number of Demons you control.\nLord of Torment — Whenever another Demon you control enters, it deals "
        + "damage equal to its power to any target.")]
    [InlineData("Quill-Slinger Boggart", "Creature — Goblin Warrior", CardEffect.Burn,
        "Whenever a player casts a Kithkin spell, you may have target player lose 1 life.")]
    [InlineData("Champion of the Path", "Creature — Elemental Sorcerer", CardEffect.Burn,
        "As an additional cost to cast this spell, behold an Elemental and exile it. (Exile an Elemental you "
        + "control or an Elemental card from your hand.)\nWhenever another Elemental you control enters, it "
        + "deals damage equal to its power to each opponent.\nWhen this creature leaves the battlefield, return "
        + "the exiled card to its owner's hand.")]
    public void Classify_TheDecember26Ruling_PayoffForATribe_EarnsNoTag(string name, string typeLine, CardEffect effect, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(effect));
    }

    // Two lords in one sentence, the tribe after the noun, a target, a counter, the member that sets it
    // off.
    [Theory]
    [InlineData("Death Baron", "Creature — Zombie Wizard", CardEffect.Buff,
        "Skeletons you control and other Zombies you control get +1/+1 and have deathtouch. (Any amount of "
        + "damage they deal to a creature is enough to destroy it.)")]
    [InlineData("Verdeloth the Ancient", "Legendary Creature — Treefolk", CardEffect.Buff,
        "Kicker {X} (You may pay an additional {X} as you cast this spell.)\nSaproling creatures and other "
        + "Treefolk creatures get +1/+1.\nWhen Verdeloth enters, if it was kicked, create X 1/1 green Saproling "
        + "creature tokens.")]
    [InlineData("Brenard, Ginger Sculptor", "Legendary Creature — Human Artificer", CardEffect.Buff,
        "Each creature you control that's a Food or a Golem gets +2/+2 and has trample.\nWhenever another "
        + "nontoken creature you control dies, you may exile it. If you do, create a token that's a copy of "
        + "that creature, except it's a 1/1 Food Golem artifact creature in addition to its other types and it "
        + "has \"{2}, {T}, Sacrifice this token: You gain 3 life.\"")]
    [InlineData("Broodwarden", "Creature — Eldrazi Drone", CardEffect.Buff,
        "Eldrazi Spawn creatures you control get +2/+1.")]
    [InlineData("Akoum Battlesinger", "Creature — Human Berserker Ally", CardEffect.Buff,
        "Haste\nWhenever this creature or another Ally you control enters, you may have Ally creatures you "
        + "control get +1/+0 until end of turn.")]
    [InlineData("Grassland Crusader", "Creature — Human Cleric Soldier", CardEffect.Buff,
        "{T}: Target Elf or Soldier creature gets +2/+2 until end of turn.")]
    [InlineData("Test of Identity", "Instant", CardEffect.Buff,
        "Choose one —\n• I Am Klingon — Target Klingon gets +1/+1 and gains double strike until end of turn.\n• "
        + "I Am Starfleet — Discard a card. If you do, draw two cards.")]
    [InlineData("Griffin Canyon", "Land", CardEffect.Buff,
        "{T}: Add {C}.\n{T}: Untap target Griffin. If it's a creature, it gets +1/+1 until end of turn.")]
    [InlineData("Spined Sliver", "Creature — Sliver", CardEffect.Buff,
        "Whenever a Sliver becomes blocked, that Sliver gets +1/+1 until end of turn for each creature "
        + "blocking it.")]
    [InlineData("Asari Captain", "Creature — Human Samurai", CardEffect.Buff,
        "Haste\nWhenever a Samurai or Warrior you control attacks alone, it gets +1/+0 until end of turn for "
        + "each Samurai or Warrior you control.")]
    [InlineData("Tattered Ratter", "Creature — Human Peasant", CardEffect.Buff,
        "Whenever a Rat you control becomes blocked, it gets +2/+0 until end of turn.")]
    [InlineData("Vineshaper Mystic", "Creature — Merfolk Shaman", CardEffect.Buff,
        "When this creature enters, put a +1/+1 counter on each of up to two target Merfolk you control.")]
    [InlineData("SOLDIER Military Program", "Enchantment", CardEffect.Buff,
        "At the beginning of combat on your turn, choose one. If you control a commander, you may choose both "
        + "instead.\n• Create a 1/1 white Soldier creature token.\n• Put a +1/+1 counter on each of up to two "
        + "Soldiers you control.")]
    [InlineData("Iron-Heart Chimera", "Artifact Creature — Chimera", CardEffect.Buff,
        "Vigilance\nSacrifice this creature: Put a +2/+2 counter on target Chimera creature. It gains "
        + "vigilance. (This effect lasts indefinitely.)")]
    [InlineData("Haldir, Lórien Lieutenant", "Legendary Creature — Elf Soldier", CardEffect.Buff,
        "Haldir enters with X +1/+1 counters on it.\nVigilance\n{5}{G}: Until end of turn, other Elves you "
        + "control gain vigilance and get +1/+1 for each +1/+1 counter on Haldir.")]
    [InlineData("Kaheera, the Orphanguard", "Legendary Creature — Cat Beast", CardEffect.Buff,
        "Companion — Each creature card in your starting deck is a Cat, Elemental, Nightmare, Dinosaur, or "
        + "Beast card. (If this card is your chosen companion, you may put it into your hand from outside the "
        + "game for {3} as a sorcery.)\nVigilance\nEach other creature you control that's a Cat, Elemental, "
        + "Nightmare, Dinosaur, or Beast gets +1/+1 and has vigilance.")]
    [InlineData("Auriok Steelshaper", "Creature — Human Soldier", CardEffect.Buff,
        "Equip costs you pay cost {1} less.\nAs long as this creature is equipped, each creature you control "
        + "that's a Soldier or a Knight gets +1/+1.")]
    [InlineData("Iizuka the Ruthless", "Legendary Creature — Human Samurai", CardEffect.Buff,
        "Bushido 2 (Whenever this creature blocks or becomes blocked, it gets +2/+2 until end of "
        + "turn.)\n{2}{R}, Sacrifice a Samurai: Samurai creatures you control gain double strike until end of "
        + "turn.")]
    [InlineData("Vampire Nocturnus", "Creature — Vampire", CardEffect.Buff,
        "Play with the top card of your library revealed.\nAs long as the top card of your library is black, "
        + "this creature and other Vampire creatures you control get +2/+1 and have flying.")]
    [InlineData("Kor, Cause of Vengeance", "Legendary Creature — Klingon Warrior Officer", CardEffect.Buff,
        "Whenever you attack, you may sacrifice another creature. If you do, draw a card, then Klingons and "
        + "Warriors you control get +2/+2 until end of turn.")]
    [InlineData("Arashin Foremost", "Creature — Human Warrior", CardEffect.Buff,
        "Double strike\nWhenever this creature enters or attacks, another target Warrior creature you control "
        + "gains double strike until end of turn.")]
    [InlineData("Immerwolf", "Creature — Wolf", CardEffect.Buff,
        "Intimidate (This creature can't be blocked except by artifact creatures and/or creatures that share "
        + "a color with it.)\nEach other creature you control that's a Wolf or a Werewolf gets +1/+1.\nNon-Human "
        + "Werewolves you control can't transform.")]
    [InlineData("Command the Stage", "Sorcery", CardEffect.Buff,
        "Create a 2/2 colorless Wizard Soldier creature token named Cadet, then put a +1/+1 counter on each "
        + "other Wizard token you control.\nAt the beginning of each upkeep, if an opponent was dealt noncombat "
        + "damage last turn, return this card from your graveyard to your hand.")]
    [InlineData("Vodalian Wave-Knight", "Creature — Merfolk Knight", CardEffect.Buff,
        "Whenever you draw a card, put a +1/+1 counter on each other Merfolk and/or Knight you control.")]
    [InlineData("Bishop of Binding", "Creature — Vampire Cleric", CardEffect.Buff,
        "When this creature enters, exile target creature an opponent controls until this creature leaves the "
        + "battlefield.\nWhenever this creature attacks, target Vampire gets +X/+X until end of turn, where X is "
        + "the power of the exiled card.")]
    [InlineData("Takeno, Samurai General", "Legendary Creature — Human Samurai", CardEffect.Buff,
        "Bushido 2 (Whenever this creature blocks or becomes blocked, it gets +2/+2 until end of turn.)\nEach "
        + "other Samurai creature you control gets +1/+1 for each point of bushido it has.")]
    [InlineData("Mirkwood Channeler", "Creature — Elf Druid", CardEffect.Buff,
        "At the beginning of combat on your turn, target Elf you control gains trample and gets +X/+X until "
        + "end of turn, where X is the number of Forests you control.")]
    [InlineData("Spirit of the Hunt", "Creature — Wolf Spirit", CardEffect.Buff,
        "Flash\nWhen this creature enters, each other creature you control that's a Wolf or a Werewolf gets "
        + "+0/+3 until end of turn.")]
    [InlineData("Howlpack Resurgence", "Enchantment", CardEffect.Buff,
        "Flash\nEach creature you control that's a Wolf or a Werewolf gets +1/+1 and has trample.")]
    [InlineData("Anointed Deacon", "Creature — Vampire Cleric", CardEffect.Buff,
        "At the beginning of combat on your turn, you may have target Vampire get +2/+0 until end of turn.")]
    public void Classify_TheDecember26Ruling_PumpOfATribe_IsNotBuff(string name, string typeLine, CardEffect effect, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(effect));
    }

    // It makes the tribe, is of it or becomes it; a planeswalker's name, a card type beside the type,
    // the opponent's creatures; a -1/-1 on the trigger.
    [Theory]
    [InlineData("Skystrike Officer", "Creature — Human Soldier", CardEffect.CardAdvantage,
        "Flying\nWhenever this creature attacks, create a 1/1 colorless Soldier artifact creature token.\nTap "
        + "three untapped Soldiers you control: Draw a card.")]
    [InlineData("Lathril, Blade of the Elves", "Legendary Creature — Elf Noble", CardEffect.Burn,
        "Menace (This creature can't be blocked except by two or more creatures.)\nWhenever Lathril deals "
        + "combat damage to a player, create that many 1/1 green Elf Warrior creature tokens.\n{T}, Tap ten "
        + "untapped Elves you control: Each opponent loses 10 life and you gain 10 life.")]
    [InlineData("Ob Nixilis, the Adversary", "Legendary Planeswalker — Nixilis", CardEffect.LifeGain,
        "Casualty X. The copy isn't legendary and has starting loyalty X. (As you cast this spell, you may "
        + "sacrifice a creature with power X. When you do, copy this spell. The copy becomes a token.)\n+1: Each "
        + "opponent loses 2 life unless they discard a card. If you control a Demon or Devil, you gain 2 "
        + "life.\n−2: Create a 1/1 red Devil creature token with \"When this token dies, it deals 1 damage to any "
        + "target.\"\n−7: Target player draws seven cards and loses 7 life.")]
    [InlineData("HYDRA Assault Robot", "Artifact Creature — Robot Villain", CardEffect.Burn,
        "Whenever another Villain and/or artifact you control enters, this creature deals 1 damage to target "
        + "opponent.")]
    [InlineData("Kíli the Resourceful", "Legendary Creature — Dwarf Scout", CardEffect.CardAdvantage,
        "Storied (If you control three or more artifacts, legendaries, and/or Sagas, you have an enduring "
        + "story for the rest of the game.)\nAs long as you have an enduring story, you may pay {0} rather than "
        + "pay the equip cost of the first equip ability you activate each turn.\nWhenever another Dwarf or "
        + "Equipment you control enters, draw a card. This ability triggers only once each turn.")]
    [InlineData("Chainer, Dementia Master", "Legendary Creature — Human Minion", CardEffect.Buff,
        "All Nightmares get +1/+1.\n{B}{B}{B}, Pay 3 life: Put target creature card from a graveyard onto the "
        + "battlefield under your control. That creature is black and is a Nightmare in addition to its other "
        + "creature types.\nWhen Chainer leaves the battlefield, exile all Nightmares.")]
    [InlineData("Lagorin, Soul of Alacria", "Legendary Creature — Beast Mount", CardEffect.Buff,
        "Flying\nWhenever Lagorin attacks while saddled, put a +1/+1 counter on each of up to two target "
        + "Mounts and/or Vehicles.\nSaddle 1 (Tap any number of other creatures you control with total power 1 "
        + "or more: This Mount becomes saddled until end of turn. Saddle only as a sorcery.)")]
    [InlineData("Chatterfang, Squirrel General", "Legendary Creature — Squirrel Warrior", CardEffect.Removal,
        "Forestwalk (This creature can't be blocked as long as defending player controls a Forest.)\nIf one or "
        + "more tokens would be created under your control, those tokens plus that many 1/1 green Squirrel "
        + "creature tokens are created instead.\n{B}, Sacrifice X Squirrels: Target creature gets +X/-X until "
        + "end of turn.")]
    [InlineData("Preston, the Vanisher", "Legendary Creature — Rabbit Wizard", CardEffect.RemovePermanent,
        "Whenever another nontoken creature you control enters, if it wasn't cast, create a token that's a "
        + "copy of that creature, except it's a 0/1 white Illusion.\n{1}{W}, Sacrifice five Illusions: Exile "
        + "target nonland permanent.")]
    [InlineData("Ardyn, the Usurper", "Legendary Creature — Elder Human Noble", CardEffect.LifeGain,
        "Demons you control have menace, lifelink, and haste.\nStarscourge — At the beginning of combat on "
        + "your turn, exile up to one target creature card from a graveyard. If you exiled a card this way, "
        + "create a token that's a copy of that card, except it's a 5/5 black Demon.")]
    [InlineData("Jenova, Ancient Calamity", "Legendary Creature — Alien", CardEffect.CardAdvantage,
        "At the beginning of combat on your turn, put a number of +1/+1 counters equal to Jenova's power on "
        + "up to one other target creature. That creature becomes a Mutant in addition to its other "
        + "types.\nWhenever a Mutant you control dies during your turn, you draw cards equal to its power.")]
    [InlineData("Locthwain Lancer", "Creature — Human Knight", CardEffect.Burn,
        "Menace\nWhenever a nontoken Knight you control dies, each opponent loses 1 life and you draw a card.")]
    [InlineData("Thunderbreak Regent", "Creature — Dragon", CardEffect.Burn,
        "Flying\nWhenever a Dragon you control becomes the target of a spell or ability an opponent controls, "
        + "this creature deals 3 damage to that player.")]
    [InlineData("Mishra's Factory", "Land", CardEffect.Buff,
        "{T}: Add {C}.\n{1}: This land becomes a 2/2 Assembly-Worker artifact creature until end of turn. It's "
        + "still a land.\n{T}: Target Assembly-Worker creature gets +1/+1 until end of turn.")]
    [InlineData("Alandra, Sky Dreamer", "Legendary Creature — Merfolk Wizard", CardEffect.Buff,
        "Whenever you draw your second card each turn, create a 2/2 blue Drake creature token with "
        + "flying.\nWhenever you draw your fifth card each turn, Alandra and Drakes you control each get +X/+X "
        + "until end of turn, where X is the number of cards in your hand.")]
    [InlineData("Beorn the Fierce", "Legendary Creature — Bear Shapeshifter Warrior", CardEffect.Buff,
        "Trample\nOther Bears you control get +2/+2.\nAt the beginning of combat on your turn, put a trample "
        + "counter on up to one target creature you control. It becomes a Bear in addition to its other types. "
        + "Then if you control three or more Bears, draw two cards.")]
    [InlineData("Pact Weapon", "Artifact — Equipment", CardEffect.Buff,
        "As long as this Equipment is attached to a creature, you don't lose the game for having 0 or less "
        + "life.\nWhenever equipped creature attacks, draw a card and reveal it. The creature gets +X/+X until "
        + "end of turn and you lose X life, where X is that card's mana value.\nEquip—Discard a card.")]
    [InlineData("Ixidor, Reality Sculptor", "Legendary Creature — Human Wizard", CardEffect.Buff,
        "Face-down creatures get +1/+1.\n{2}{U}: Turn target face-down creature face up.")]
    [InlineData("Envoy of the Ancestors", "Creature — Human Cleric", CardEffect.LifeGain,
        "Outlast {W} ({W}, {T}: Put a +1/+1 counter on this creature. Outlast only as a sorcery.)\nModified "
        + "creatures you control have lifelink. (Equipment, Auras you control, and counters are modifications.)")]
    [InlineData("Liliana's Triumph", "Instant", CardEffect.Discard,
        "Each opponent sacrifices a creature of their choice. If you control a Liliana planeswalker, each "
        + "opponent also discards a card.")]
    [InlineData("Nahiri, Forged in Fury", "Legendary Creature — Kor Artificer", CardEffect.CardAdvantage,
        "Affinity for Equipment (This spell costs {1} less to cast for each Equipment you control.)\nWhenever "
        + "an equipped creature you control attacks, exile the top card of your library. You may play that card "
        + "this turn. You may cast Equipment spells this way without paying their mana costs.")]
    [InlineData("Hansk, Slayer Zealot", "Legendary Creature — Human Archer", CardEffect.CardAdvantage,
        "At the beginning of your upkeep, target opponent creates three Walker tokens. (They're 2/2 black "
        + "Zombie creatures.)\n{T}: Hansk, Slayer Zealot deals 2 damage to target creature.\nWhenever a Zombie an "
        + "opponent controls dies, draw a card.")]
    [InlineData("Harald Unites the Elves", "Enchantment — Saga", CardEffect.Removal,
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Mill "
        + "three cards. You may put an Elf or Tyvar card from your graveyard onto the battlefield.\nII — Put a "
        + "+1/+1 counter on each Elf you control.\nIII — Whenever an Elf you control attacks this turn, target "
        + "creature an opponent controls gets -1/-1 until end of turn.")]
    [InlineData("Bucolic Ranch", "Land — Desert", CardEffect.Filter,
        "{T}: Add {C}.\n{T}: Add one mana of any color. Spend this mana only to cast a Mount spell.\n{3}, {T}: "
        + "Look at the top card of your library. If it's a Mount card, you may reveal it and put it into your "
        + "hand. If you don't put it into your hand, you may put it on the bottom of your library.")]
    [InlineData("Boromir, Gondor's Hope", "Legendary Creature — Human Warrior", CardEffect.CardAdvantage,
        "Whenever Boromir enters or attacks, look at the top six cards of your library. You may reveal a "
        + "Human or artifact card from among them and put it into your hand. Put the rest on the bottom of your "
        + "library in a random order.")]
    [InlineData("Depala, Pilot Exemplar", "Legendary Creature — Dwarf Pilot", CardEffect.CardAdvantage,
        "Other Dwarves you control get +1/+1.\nEach Vehicle you control gets +1/+1 as long as it's a "
        + "creature.\nWhenever Depala becomes tapped, you may pay {X}. If you do, reveal the top X cards of your "
        + "library, put all Dwarf and Vehicle cards from among them into your hand, then put the rest on the "
        + "bottom of your library in a random order.")]
    public void Classify_TheDecember26Ruling_TheCardNeedsNoTribe_KeepsTheTag(string name, string typeLine, CardEffect effect, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(effect));
    }
}
