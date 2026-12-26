using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // Mill has to be aimed at somebody else. Everything here fills the caster's
    // own graveyard: as an upkeep tax (Deep Spawn), as an activation cost
    // (Millikin), as a recursion cost (Rot Farm Skeleton), or as the whole point
    // of a graveyard deck (Ooze Patrol). The verb alone would fire on all four;
    // naming the victim keeps them out.
    [InlineData("Deep Spawn", "Creature — Kraken",
        "Trample\nAt the beginning of your upkeep, sacrifice this creature unless you mill two cards.\n{U}: This creature gains shroud until end of turn.")]
    [InlineData("Millikin", "Artifact Creature — Construct", "{T}, Mill a card: Add {C}.")]
    [InlineData("Rot Farm Skeleton", "Creature — Plant Skeleton",
        "This creature can't block.\n{2}{B}{G}, Mill four cards: Return this card from your graveyard to the battlefield. Activate only as a sorcery.")]
    [InlineData("Ooze Patrol", "Creature — Ooze",
        "When this creature enters, mill two cards, then put a +1/+1 counter on this creature for each creature card in your graveyard.")]
    public void Classify_MillingYourself_IsNotMill(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.False(EffectClassifier.Classify(card).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The shapes the victim gets named in. Altar of Dementia puts it after a
    // cost, Millstone in front of the spelled-out pre-2021 wording, Specimen
    // Freighter names the defending player, and Bruvac's only mill wording is
    // reminder text — which is part of oracle_text and counts.
    [InlineData("Altar of Dementia", "Artifact", "Sacrifice a creature: Target player mills cards equal to the sacrificed creature's power.")]
    [InlineData("Millstone", "Artifact", "{2}, {T}: Target player puts the top two cards of their library into their graveyard.")]
    [InlineData("Specimen Freighter", "Artifact — Spacecraft", "Whenever this Spacecraft attacks, defending player mills four cards.")]
    [InlineData("Bruvac the Grandiloquent", "Legendary Creature — Human Advisor",
        "If an opponent would mill one or more cards, they mill twice that many cards instead. (To mill a card, a player puts the top card of their library into their graveyard.)")]
    public void Classify_MillingSomebodyElse_IsMill(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.True(EffectClassifier.Classify(card).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Read 2026-11-06 under the 2026-10-15 ruling that the top of their library
    // EXILED is Mill: 'exiles cards from the top of their library until they exile
    // a land card' is the same attack with the words in the other order (Umbris,
    // Fear Manifest, Mill by hand).
    [InlineData("Umbris, Fear Manifest", "Legendary Creature — Nightmare Horror",
        "Umbris gets +1/+1 for each card your opponents own in exile.\nWhenever Umbris or another Nightmare or "
        + "Horror you control enters, target opponent exiles cards from the top of their library until they "
        + "exile a land card.")]
    public void Classify_TheNovember6Readings_ExilingTheTopUntilALandCard_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Read 2026-11-06 under 'a bare mill fills your own graveyard': 'for each
    // opponent, you mill a card' names an opponent and mills YOU (Sivriss,
    // Nightmare Speaker, untagged for Mill by hand).
    [InlineData("Sivriss, Nightmare Speaker", "Legendary Creature — Snake Cleric Warlock",
        "{T}, Sacrifice another creature or an artifact: For each opponent, you mill a card, then return that "
        + "card from your graveyard to your hand unless that player pays 3 life. (To mill a card, put the top "
        + "card of your library into your graveyard.)\nChoose a Background (You can have a Background as a "
        + "second commander.)")]
    public void Classify_TheNovember6Readings_ForEachOpponentYouMill_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // RULED 2026-11-06 (Sì, entrambe Mill): an opponent who reveals from the top
    // of their library until a card, that card taken, and the rest put into their
    // graveyard is Mill, in both wordings: 'That player puts the rest of the
    // revealed cards into their graveyard' (Curse of Unbinding) and 'and the rest
    // into their graveyard' (Smeagol, Helpful Guide).
    [InlineData("Curse of Unbinding", "Enchantment — Aura Curse",
        "Enchant player\nAt the beginning of enchanted player's upkeep, that player reveals cards from the top "
        + "of their library until they reveal a creature card. Put that card onto the battlefield under your "
        + "control. That player puts the rest of the revealed cards into their graveyard.")]
    [InlineData("Sméagol, Helpful Guide", "Legendary Creature — Halfling Horror",
        "At the beginning of your end step, if a creature died under your control this turn, the Ring tempts "
        + "you.\nWhenever the Ring tempts you, target opponent reveals cards from the top of their library until "
        + "they reveal a land card. Put that card onto the battlefield tapped under your control and the rest "
        + "into their graveyard.")]
    [InlineData("Thought Dissector", "Artifact",
        "{X}, {T}: Target opponent reveals cards from the top of their library until an artifact card or X "
        + "cards are revealed, whichever comes first. If an artifact card is revealed this way, put it onto the "
        + "battlefield under your control and sacrifice this artifact. Put the rest of the revealed cards into "
        + "that player's graveyard.")]
    public void Classify_TheNovember6Ruling_ARevealUntilWithTheRestInTheirGraveyard_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Another player's library only: Oath of Druids has the first player reveal
    // from their own library and put the rest into their own graveyard.
    [InlineData("Oath of Druids", "Enchantment",
        "At the beginning of each player's upkeep, that player chooses target player who controls more "
        + "creatures than they do and is their opponent. The first player may reveal cards from the top of "
        + "their library until they reveal a creature card. If the first player does, that player puts that "
        + "card onto the battlefield and all other cards revealed this way into their graveyard.")]
    public void Classify_TheNovember6Ruling_ARevealUntilOfTheirOwnLibrary_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The definition of 2026-11-10 (Glimpse the Unthinkable): ANOTHER player loses
    // cards off the top of their library to your card, into their graveyard, or
    // exiled when the card plays none of them. Read on the reveal wordings (Mind
    // Funeral's 'all cards revealed this way', Telemin Performance's 'all
    // noncreature cards', Destroy the Evidence's 'its controller', Dakra Mystic's
    // 'their owners' graveyards'); 'Mill', a top looked at and the card for the
    // graveyard chosen by you (Wand of Denial, Thief of Sanity); 'each player'
    // exiling (Timesifter, OVERTURNED 2026-12-12 by 'lasciare senza Mill': it
    // moved to Classify_TheDecember12Ruling_AnExileOfTheTopThatOnlyFeedsAComparison_IsNotMill);
    // Ashiok, Nightmare Muse ('Conta, come Burn', a token's quoted ability)
    // was here until 2026-12-13, when Mill.md's Tokens ruling overturned it: it is
    // in Classify_TheDecember13Ruling_WhatATokenMills_IsTheTokensAndNotMill now.
    // Cruel Fate and Eye Spy, one card once, were here until the 2026-11-12
    // threshold moved them to
    // Classify_TheNovember12Ruling_OneOrTwoCardsMilledOnce_IsNotMill.
    [InlineData("Mind Funeral", "Sorcery",
        "Target opponent reveals cards from the top of their library until four land cards are revealed. That "
        + "player puts all cards revealed this way into their graveyard.")]
    [InlineData("Telemin Performance", "Sorcery",
        "Target opponent reveals cards from the top of their library until they reveal a creature card. That "
        + "player puts all noncreature cards revealed this way into their graveyard, then you put the creature "
        + "card onto the battlefield under your control.")]
    [InlineData("Destroy the Evidence", "Sorcery",
        "Destroy target land. Its controller reveals cards from the top of their library until they reveal a "
        + "land card, then puts those cards into their graveyard.")]
    [InlineData("Dakra Mystic", "Creature — Merfolk Wizard",
        "{U}, {T}: Each player reveals the top card of their library. You may put the revealed cards into "
        + "their owners' graveyards. If you don't, each player draws a card.")]
    [InlineData("Wand of Denial", "Artifact",
        "{T}: Look at the top card of target player's library. If it's a nonland card, you may pay 2 life. If "
        + "you do, put it into that player's graveyard.")]
    [InlineData("Thief of Sanity", "Creature — Specter",
        "Flying\nWhenever this creature deals combat damage to a player, look at the top three cards of that "
        + "player's library, exile one of them face down, then put the rest into their graveyard. You may cast "
        + "that card for as long as it remains exiled, and mana of any type can be spent to cast that spell.")]
    public void Classify_TheNovember10Definition_AnotherPlayersTopIntoTheirGraveyard_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Ruled 2026-11-10 'Fuori': the player who reveals their top KEEPS part of
    // it, the named card into their hand (Petra Sphinx, Vexing Arcanix) or the
    // permanents onto their own battlefield (Over the Top, Guild Feud, Pyxis of
    // Pandemonium), so the card hands them something and is no attack on their
    // library.
    [InlineData("Over the Top", "Sorcery",
        "Each player reveals a number of cards from the top of their library equal to the number of nonland "
        + "permanents they control, puts all permanent cards they revealed this way onto the battlefield, and "
        + "puts the rest into their graveyard.")]
    [InlineData("Petra Sphinx", "Creature — Sphinx",
        "{T}: Target player chooses a card name, then reveals the top card of their library. If that card has "
        + "the chosen name, that player puts it into their hand. If it doesn't, the player puts it into their "
        + "graveyard.")]
    [InlineData("Vexing Arcanix", "Artifact",
        "{3}, {T}: Target player chooses a card name, then reveals the top card of their library. If that "
        + "card has the chosen name, that player puts it into their hand. Otherwise, they put it into their "
        + "graveyard and this artifact deals 2 damage to them.")]
    [InlineData("Guild Feud", "Enchantment",
        "At the beginning of your upkeep, target opponent reveals the top three cards of their library, may "
        + "put a creature card from among them onto the battlefield, then puts the rest into their graveyard. "
        + "You do the same with the top three cards of your library. If two creatures are put onto the "
        + "battlefield this way, those creatures fight each other.")]
    [InlineData("Pyxis of Pandemonium", "Artifact",
        "{T}: Each player exiles the top card of their library face down.\n{7}, {T}, Sacrifice this artifact: "
        + "Each player turns face up all cards they own exiled with this artifact, then puts all permanent "
        + "cards among them onto the battlefield.")]
    public void Classify_TheNovember10Ruling_ARevealThePlayerKeepsPartOf_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Ruled 2026-11-10, 'Cellar Door è in effetti macina': the bottom card of
    // their library put into their graveyard is the same attack as the top.
    [InlineData("Cellar Door", "Artifact",
        "{3}, {T}: Target player puts the bottom card of their library into their graveyard. If it's a "
        + "creature card, you create a 2/2 black Zombie creature token.")]
    public void Classify_TheNovember10Ruling_TheBottomOfTheirLibrary_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // RULED 2026-11-12 ('Almeno 3 o ripetuto'): a mill made once has to take three
    // cards or more. One or two, once, is a rider: 'mills a card' (Ray of
    // Erasure), 'mills two cards' on entering (Watcher of the Wayside) or for each
    // player (Halo-Charged Skaab), a top looked at with one card or that card put
    // into their graveyard (Cruel Fate, Eye Spy, Wu Spy), and three looked at with
    // one put back and the rest binned (Dimir Charm). Cruel Fate and Eye Spy
    // pinned the 11-10 definition as Mill.
    [InlineData("Ray of Erasure", "Instant",
        "Target player mills a card.\nDraw a card at the beginning of the next turn's upkeep.")]
    [InlineData("Watcher of the Wayside", "Artifact Creature — Golem",
        "When this creature enters, target player mills two cards. You gain 2 life. (To mill two cards, a "
        + "player puts the top two cards of their library into their graveyard.)")]
    [InlineData("Halo-Charged Skaab", "Creature — Zombie",
        "When this creature enters, each player mills two cards. Then you may put an instant, sorcery, or "
        + "battle card from your graveyard on top of your library. (To mill two cards, a player puts the top "
        + "two cards of their library into their graveyard.)")]
    [InlineData("Cruel Fate", "Sorcery",
        "Look at the top five cards of target opponent's library. Put one of those cards into that player's "
        + "graveyard and the rest on top of their library in any order.")]
    [InlineData("Eye Spy", "Sorcery",
        "Look at the top card of target player's library. You may put that card into their graveyard.")]
    [InlineData("Wu Spy", "Creature — Human Soldier Rogue",
        "When this creature enters, look at the top two cards of target player's library. Put one of them "
        + "into their graveyard.")]
    [InlineData("Dimir Charm", "Instant",
        "Choose one —\n• Counter target sorcery spell.\n• Destroy target creature with power 2 or less.\n• Look "
        + "at the top three cards of target player's library. Put one back and the rest into that player's "
        + "graveyard.")]
    public void Classify_TheNovember12Ruling_OneOrTwoCardsMilledOnce_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The same ruling's other side: three cards once is Mill (Drownyard Amalgam),
    // and so is a mill of one or two that comes again, a trigger (Scrabbling
    // Skullcrab), a saga chapter that comes twice (Death in Heaven's 'I, II'), an
    // activation the card grants in quotes (Stern Mentor), or an amount counted
    // 'for each' (Sanity Grinding).
    [InlineData("Drownyard Amalgam", "Creature — Zombie Horror",
        "When this creature enters, target player mills three cards. (They put the top three cards of their "
        + "library into their graveyard.)\n{2}{U}: This creature can't be blocked this turn.")]
    [InlineData("Scrabbling Skullcrab", "Creature — Crab Skeleton",
        "Eerie — Whenever an enchantment you control enters and whenever you fully unlock a Room, target "
        + "player mills two cards. (They put the top two cards of their library into their graveyard.)")]
    [InlineData("Death in Heaven", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Target player mills two cards, then exiles their graveyard.\nIII — Put all creature cards exiled with "
        + "this enchantment onto the battlefield face down under your control. They're 2/2 Cyberman artifact "
        + "creatures.")]
    [InlineData("Stern Mentor", "Creature — Human Wizard",
        "Soulbond (You may pair this creature with another unpaired creature when either enters. They remain "
        + "paired for as long as you control both of them.)\nAs long as this creature is paired with another "
        + "creature, each of those creatures has \"{T}: Target player mills two cards.\"")]
    [InlineData("Sanity Grinding", "Sorcery",
        "Chroma — Reveal the top ten cards of your library. For each blue mana symbol in the mana costs of "
        + "the revealed cards, target opponent mills a card. Then put the cards you revealed this way on the "
        + "bottom of your library in any order.")]
    public void Classify_TheNovember12Ruling_AMillRepeatedOrOfThreeOrCounted_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // RULED 2026-11-28 'Mill quando sono più carte' and 'Da 3': another
    // player's top exiled for three cards or more (X, that many) that YOU may play
    // is Mill, the cards you do not play lost (Dragon's Smile named; Outrageous
    // Robbery, Bloodsoaked Insight). Read with it: lands only (Cosima), one chosen
    // out of several (You Find Some Prisoners), put under your control (Oblivion
    // Sower), the play on the next line (Jeleva), and the verb in front (Kotis,
    // Gix).
    [InlineData("Dragon's Smile", "Legendary Artifact — Vehicle",
        "Flying\nOnce during each of your turns, you may pay {0} rather than pay the mana cost for a spell you "
        + "cast from exile.\nWhenever Dragon's Smile deals combat damage to a player, that player exiles that "
        + "many cards from the top of their library. You may play those cards this turn.\nCrew 3")]
    [InlineData("Outrageous Robbery", "Instant",
        "Target opponent exiles the top X cards of their library face down. You may look at and play those "
        + "cards for as long as they remain exiled. If you cast a spell this way, you may spend mana as though "
        + "it were mana of any type to cast it.")]
    [InlineData("Bloodsoaked Insight // Sanguine Morass", "Sorcery // Land",
        "This spell costs {1} less to cast for each 1 life your opponents have lost this turn.\nTarget "
        + "opponent exiles the top three cards of their library. Until the end of your next turn, you may play "
        + "those cards. If you cast a spell this way, mana of any type can be spent to cast it.\nThis land "
        + "enters tapped.\n{T}: Add {B} or {R}.")]
    [InlineData("Cosima, God of the Voyage // The Omenkeel", "Legendary Creature — God // Legendary Artifact — Vehicle",
        "At the beginning of your upkeep, you may exile Cosima. If you do, it gains \"Whenever a land you "
        + "control enters, if Cosima is exiled, you may put a voyage counter on it. If you don't, return Cosima "
        + "to the battlefield with X +1/+1 counters on it and draw X cards, where X is the number of voyage "
        + "counters on it.\"\nWhenever a Vehicle you control deals combat damage to a player, that player exiles "
        + "that many cards from the top of their library. You may play lands from among those cards for as long "
        + "as they remain exiled.\nCrew 1")]
    [InlineData("You Find Some Prisoners", "Instant",
        "Choose one —\n• Break Their Chains — Destroy target artifact.\n• Interrogate Them — Exile the top "
        + "three cards of target opponent's library. Choose one of them. Until the end of your next turn, you "
        + "may play that card, and you may spend mana as though it were mana of any color to cast it.")]
    [InlineData("Oblivion Sower", "Creature — Eldrazi",
        "When you cast this spell, target opponent exiles the top four cards of their library, then you may "
        + "put any number of land cards that player owns from exile onto the battlefield under your control.")]
    [InlineData("Jeleva, Nephalia's Scourge", "Legendary Creature — Vampire Wizard",
        "Flying\nWhen Jeleva enters, each player exiles the top X cards of their library, where X is the "
        + "amount of mana spent to cast Jeleva.\nWhenever Jeleva attacks, you may cast an instant or sorcery "
        + "spell from among cards exiled with Jeleva without paying its mana cost.")]
    [InlineData("Kotis, the Fangkeeper", "Legendary Creature — Zombie Warrior",
        "Indestructible\nWhenever Kotis deals combat damage to a player, exile the top X cards of their "
        + "library, where X is the amount of damage dealt. You may cast any number of spells with mana value X "
        + "or less from among them without paying their mana costs.")]
    [InlineData("Gix, Yawgmoth Praetor", "Legendary Creature — Phyrexian Praetor",
        "Whenever a creature deals combat damage to one of your opponents, its controller may pay 1 life. If "
        + "they do, they draw a card.\n{4}{B}{B}{B}, Discard X cards: Exile the top X cards of target opponent's "
        + "library. You may play lands and cast spells from among cards exiled this way without paying their "
        + "mana costs.")]
    // One chosen out of seven, put under your control, the rest lost (Lord of the
    // Void, unreviewed): 'that player's library' after the verb in front.
    [InlineData("Lord of the Void", "Creature — Demon",
        "Flying\nWhenever this creature deals combat damage to a player, exile the top seven cards of that "
        + "player's library, then put a creature card from among them onto the battlefield under your control.")]
    public void Classify_TheNovember28Ruling_ThreeOrMoreOfTheirTopExiledForYouToPlay_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The same ruling's other side: one card exiled for you to play stays
    // CardAdvantage alone (The Madcap Jester), and so do two (Fallen Shinobi, 'Da
    // 3'), and a reveal until a nonland card that plays the one card it finds (The
    // Caretaker). Not when the rest go back to their library (Lieutenant Nyota
    // Uhura), nor when the players play their own cards (Memory Vessel, Expedited
    // Inheritance, Knowledge Pool).
    [InlineData("The Madcap Jester", "Legendary Creature — Clown Wizard",
        "Whenever The Madcap Jester attacks, each opponent exiles the top card of their library.\nWhenever a "
        + "spell or ability you control causes one or more cards to be exiled from an opponent's library, you "
        + "may play those cards until the end of your next turn. Mana of any type can be spent to cast spells "
        + "this way.")]
    [InlineData("Fallen Shinobi", "Creature — Zombie Ninja",
        "Ninjutsu {2}{U}{B} ({2}{U}{B}, Return an unblocked attacker you control to hand: Put this card onto "
        + "the battlefield from your hand tapped and attacking.)\nWhenever this creature deals combat damage to "
        + "a player, that player exiles the top two cards of their library. Until end of turn, you may play "
        + "those cards without paying their mana costs.")]
    [InlineData("The Caretaker", "Legendary Creature — Elemental",
        "Vigilance, ward {2}\nAt the beginning of each end step, if you faced a dilemma this turn, target "
        + "opponent exiles cards from the top of their library until they exile a nonland card. You may cast "
        + "that card without paying its mana cost. (You face a dilemma as you choose one or more modes for a "
        + "spell or ability.)")]
    [InlineData("Lieutenant Nyota Uhura", "Legendary Creature — Human Officer",
        "Strange new worlds — {4}, {T}: Target opponent exiles the top X cards of their library, where X is "
        + "the number of differently named lands you control. You may cast an instant or sorcery spell from "
        + "among them without paying its mana cost. Then that player puts the rest on the bottom of their "
        + "library in a random order.")]
    [InlineData("Memory Vessel", "Artifact",
        "{T}, Exile this artifact: Each player exiles the top seven cards of their library. Until your next "
        + "turn, players may play cards they exiled this way, and they can't play cards from their hand. "
        + "Activate only as a sorcery.")]
    [InlineData("Expedited Inheritance", "Enchantment",
        "Whenever a creature is dealt damage, its controller may exile that many cards from the top of their "
        + "library. They may play those cards until the end of their next turn.")]
    [InlineData("Knowledge Pool", "Artifact",
        "Imprint — When this artifact enters, each player exiles the top three cards of their "
        + "library.\nWhenever a player casts a spell from their hand, that player exiles it. If the player does, "
        + "they may cast a spell from among other cards exiled with this artifact without paying its mana cost.")]
    public void Classify_TheNovember28Ruling_FewerThanThreeOrNotLostOrTheirOwn_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // 2026-12-12: 'Whenever a permanent becomes untapped, that permanent's
    // controller mills a card' (Mesmeric Orb, Mill by hand 12-10).
    [InlineData("Mesmeric Orb", "Artifact",
        "Whenever a permanent becomes untapped, that permanent's controller mills a card.")]
    public void Classify_TheDecember12Reading_AnUntapMillsItsController_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // 2026-12-12 (lasciare senza Mill): 'each player exiles the top card of
    // their library' that only feeds the extra-turn comparison is not Mill
    // (Timesifter, untagged by hand 12-10).
    [InlineData("Timesifter", "Artifact",
        "At the beginning of each upkeep, each player exiles the top card of their library. The player who "
        + "exiled the card with the greatest mana value takes an extra turn after this one. If two or more "
        + "players' cards are tied for greatest, the tied players repeat this process until the tie is broken.")]
    public void Classify_TheDecember12Ruling_AnExileOfTheTopThatOnlyFeedsAComparison_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // 2026-12-14, reading of Mill.md (Exiled tops: exiled when the card plays none
    // of them): 'exile the top three cards of target opponent's library' with
    // nothing played, the verb in front (Grimoire Thief, Mindreaver, Jester's
    // Scepter, unreviewed).
    [InlineData("Grimoire Thief", "Creature — Merfolk Rogue",
        "Whenever this creature becomes tapped, exile the top three cards of target opponent's library face "
        + "down.\nYou may look at cards exiled with this creature.\n{U}, Sacrifice this creature: Turn all cards "
        + "exiled with this creature face up. Counter all spells with those names.")]
    [InlineData("Mindreaver", "Creature — Human Wizard",
        "Heroic — Whenever you cast a spell that targets this creature, exile the top three cards of target "
        + "player's library.\n{U}{U}, Sacrifice this creature: Counter target spell with the same name as a card "
        + "exiled with this creature.")]
    [InlineData("Jester's Scepter", "Artifact",
        "When this artifact enters, exile the top five cards of target player's library face down. You may "
        + "look at those cards for as long as they remain exiled.\n{2}, {T}, Put a card exiled with this "
        + "artifact into its owner's graveyard: Counter target spell if it has the same name as that card.")]
    public void Classify_TheDecember14Reading_ThreeOrMoreExiledWithNothingPlayed_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // 2026-12-13 (Mill da 3 carte cercate): a library SEARCHED for three cards
    // or more and the cards exiled is Mill, up to seven (Denying Wind, Mill by
    // hand), three (Jester's Cap, Earwig Squad), up to five (Supreme Inquisitor),
    // up to three (Sadistic Sacrament) and X, the definition's amount not fixed
    // (Neverending Torment, Nightmare Incursion).
    [InlineData("Denying Wind", "Sorcery",
        "Search target player's library for up to seven cards and exile them. Then that player shuffles.")]
    [InlineData("Jester's Cap", "Artifact",
        "{2}, {T}, Sacrifice this artifact: Search target player's library for three cards and exile them. "
        + "Then that player shuffles.")]
    [InlineData("Earwig Squad", "Creature — Goblin Rogue",
        "Prowl {2}{B} (You may cast this for its prowl cost if you dealt combat damage to a player this turn "
        + "with a Goblin or Rogue.)\nWhen this creature enters, if its prowl cost was paid, search target "
        + "opponent's library for three cards and exile them. Then that player shuffles.")]
    [InlineData("Supreme Inquisitor", "Creature — Human Wizard",
        "Tap five untapped Wizards you control: Search target player's library for up to five cards and exile "
        + "them. Then that player shuffles.")]
    [InlineData("Sadistic Sacrament", "Sorcery",
        "Kicker {7} (You may pay an additional {7} as you cast this spell.)\nSearch target player's library "
        + "for up to three cards, exile them, then that player shuffles. If this spell was kicked, instead "
        + "search that player's library for up to fifteen cards, exile them, then that player shuffles.")]
    [InlineData("Neverending Torment", "Sorcery",
        "Search target player's library for X cards, where X is the number of cards in your hand, and exile "
        + "them. Then that player shuffles.\nEpic (For the rest of the game, you can't cast spells. At the "
        + "beginning of each of your upkeeps, copy this spell except for its epic ability. You may choose a new "
        + "target for the copy.)")]
    [InlineData("Nightmare Incursion", "Sorcery",
        "Search target player's library for up to X cards, where X is the number of Swamps you control, and "
        + "exile them. Then that player shuffles.")]
    public void Classify_TheDecember13Ruling_ThreeOrMoreSearchedAndExiled_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The same ruling's other side: one searched card exiled stays out (Rootwater
    // Thief, Extract, Praetor's Grasp, Grinning Totem).
    [InlineData("Rootwater Thief", "Creature — Merfolk Rogue",
        "{U}: This creature gains flying until end of turn.\nWhenever this creature deals combat damage to a "
        + "player, you may pay {2}. If you do, search that player's library for a card and exile it, then the "
        + "player shuffles.")]
    [InlineData("Extract", "Sorcery",
        "Search target player's library for a card and exile it. Then that player shuffles.")]
    [InlineData("Praetor's Grasp", "Sorcery",
        "Search target opponent's library for a card and exile it face down. Then that player shuffles. You "
        + "may play that card for as long as it remains exiled.")]
    [InlineData("Grinning Totem", "Artifact",
        "{2}, {T}, Sacrifice this artifact: Search target opponent's library for a card and exile it. Then "
        + "that player shuffles. Until the beginning of your next upkeep, you may play that card. At the "
        + "beginning of your next upkeep, if you haven't played it, put it into its owner's graveyard.")]
    public void Classify_TheDecember13Ruling_OneSearchedCardExiled_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // 2026-12-13 (Mill.md, Tokens): what a token the card makes does afterwards is
    // the token's, as for Burn and Steal; Ashiok, Nightmare Muse's Nightmare token
    // exiles the top two cards, and the card earns no Mill (Mill by hand until
    // then).
    [InlineData("Ashiok, Nightmare Muse", "Legendary Planeswalker — Ashiok",
        "+1: Create a 2/3 blue and black Nightmare creature token with \"Whenever this token attacks or "
        + "blocks, each opponent exiles the top two cards of their library.\"\n−3: Return target nonland "
        + "permanent to its owner's hand, then that player exiles a card from their hand.\n−7: You may cast up "
        + "to three spells from among face-up cards your opponents own from exile without paying their mana "
        + "costs.")]
    public void Classify_TheDecember13Ruling_WhatATokenMills_IsTheTokensAndNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The player just hit, called "they", mills on every hit.
    [InlineData("The Weaver King", "Legendary Creature — Horror Wizard",
        "Shadow (This creature can block or be blocked by only creatures with shadow.)\nWhenever The Weaver "
        + "King deals combat damage to a player, they mill that many cards. Then for each opponent, put a "
        + "creature card from that player's graveyard that was put there from their library this turn onto the "
        + "battlefield under your control.")]
    [InlineData("Rex, Cyber-Hound", "Legendary Artifact Creature — Robot Dog",
        "Whenever Rex deals combat damage to a player, they mill two cards and you get {E}{E} (two energy "
        + "counters).\nPay {E}{E}: Choose target creature card in a graveyard. Exile it with a brain counter on "
        + "it. Activate only as a sorcery.\nRex has all activated abilities of all cards in exile with brain "
        + "counters on them.")]
    public void Classify_TheDecember23Ruling_ThePlayerJustHitMills_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Nearly the whole library is exiled, however hard the ability is to reach.
    [InlineData("Nicol Bolas, the Ravager // Nicol Bolas, the Arisen", "Legendary Creature — Elder Dragon // Legendary Planeswalker — Bolas",
        "Flying\nWhen Nicol Bolas enters, each opponent discards a card.\n{4}{U}{B}{R}: Exile Nicol Bolas, then "
        + "return him to the battlefield transformed under his owner's control. Activate only as a sorcery.\n+2: "
        + "Draw two cards.\n−3: Nicol Bolas deals 10 damage to target creature or planeswalker.\n−4: Put target "
        + "creature or planeswalker card from a graveyard onto the battlefield under your control.\n−12: Exile "
        + "all but the bottom card of target player's library.")]
    [InlineData("Jace, Reality Sculptor", "Legendary Planeswalker — Jace",
        "+1: Empower Jace X, where X is the number of Islands you control.\n−3: Until your next turn, whenever "
        + "a creature attacks you or a planeswalker you control, it gets -5/-0 until end of turn.\n0: Exile all "
        + "but the bottom card of each opponent's library. Activate only if there are twenty-five or more "
        + "loyalty counters among Jaces you control.")]
    [InlineData("Doomsday Excruciator", "Creature — Demon",
        "Flying\nWhen this creature enters, if it was cast, each player exiles all but the bottom six cards of "
        + "their library face down.\nAt the beginning of your upkeep, draw a card.")]
    public void Classify_AllButTheBottomOfTheirLibraryExiled_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // The whole library of another player exiled.
    [InlineData("Jace, the Mind Sculptor", "Legendary Planeswalker — Jace",
        "+2: Look at the top card of target player's library. You may put that card on the bottom of that "
        + "player's library.\n0: Draw three cards, then put two cards from your hand on top of your library in "
        + "any order.\n−1: Return target creature to its owner's hand.\n−12: Exile all cards from target player's "
        + "library, then that player shuffles their hand into their library.")]
    public void Classify_TheirWholeLibraryExiled_IsMill(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }

    [Theory]
    // Your own library is no attack.
    [InlineData("Leveler", "Artifact Creature — Juggernaut",
        "When this creature enters, exile all cards from your library.")]
    [InlineData("Paradigm Shift", "Sorcery",
        "Exile all cards from your library. Then shuffle your graveyard into your library.")]
    public void Classify_YourWholeLibraryExiled_IsNotMill(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Mill));
    }
}
