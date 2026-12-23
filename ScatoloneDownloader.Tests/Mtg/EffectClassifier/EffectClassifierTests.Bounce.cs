using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Fact]
    // The owner's choice of top or bottom of the library: 9 of 9 reviewed
    // cards are tagged Bounce (2026-09-25).
    public void Classify_TopOrBottomOfTheLibrary_IsBounce()
    {
        Assert.True(EffectClassifier.Classify(MakeCard("Trip Up", "Instant",
            "Target nonland permanent's owner puts it on their choice of the top or bottom of their "
            + "library.\nCycling {2} ({2}, Discard this card: Draw a card.)")).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Returning something to hand is Bounce only when it names what goes back.
    // Ovinomancer pays its own return as an activation cost and Fleeting Effigy
    // pays it as a drawback; neither answers anything.
    [InlineData("Ovinomancer", "Creature — Human Wizard",
        "{T}, Return this creature to its owner's hand: Destroy target creature. It can't be regenerated.")]
    [InlineData("Fleeting Effigy", "Creature — Spirit",
        "Haste\nAt the beginning of your end step, return this creature to its owner's hand.")]
    public void Classify_ReturningItself_IsNotBounce(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.False(EffectClassifier.Classify(card).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    [InlineData("Unsummon", "Instant", "Return target creature to its owner's hand.")]
    // "up to one other" sits between the verb and "target", and the plural form
    // is "to their owners' hands" — both broke a tighter first draft.
    [InlineData("Spider-Byte, Web Warden", "Creature — Spider",
        "When Spider-Byte enters, return up to one target nonland permanent to its owner's hand.")]
    [InlineData("Undo", "Instant", "Return two target creatures to their owners' hands.")]
    [InlineData("Evacuation", "Instant", "Return all creatures to their owners' hands.")]
    public void Classify_ReturningSomethingNamed_IsBounce(string name, string typeLine, string oracle)
    {
        Card card = MakeCard(name, typeLine, oracle);

        Assert.True(EffectClassifier.Classify(card).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Read 2026-09-29, each shape tagged on every reviewed card using it: a
    // target put on TOP of its owner's library (Time Ebb, Ether Well), SECOND or
    // THIRD from the top (Deem Inferior, Riptide Gearhulk), "the OWNER OF TARGET
    // … puts it on their choice of the top or bottom" (Riverwalk Technique), the
    // owner as the target (Hurkyl's Recall), creatures the opponents chose
    // (Summon: Valefor). A permanent of YOURS in the same clause as one of theirs
    // still bounces theirs (Aether Tradewinds), the Auras you own on the target
    // are not the target (Word of Undoing), and lands paid as a cost do not
    // hide the creature bounced (Flooded Shoreline).
    [InlineData("Time Ebb", "Sorcery",
        "Put target creature on top of its owner's library.")]
    [InlineData("Ether Well", "Instant",
        "Put target creature on top of its owner's library. If that creature is red, you may put it on the "
        + "bottom of its owner's library instead.")]
    [InlineData("Deem Inferior", "Sorcery",
        "This spell costs {1} less to cast for each card you've drawn this turn.\nThe owner of target nonland "
        + "permanent puts it into their library second from the top or on the bottom.")]
    [InlineData("Riptide Gearhulk", "Artifact Creature — Construct",
        "Double strike\nProwess (Whenever you cast a noncreature spell, this creature gets +1/+1 until end of "
        + "turn.)\nWhen this creature enters, for each opponent, put up to one target nonland permanent that "
        + "player controls into its owner's library third from the top.")]
    [InlineData("Riverwalk Technique", "Instant",
        "Choose one —\n• The owner of target nonland permanent puts it on their choice of the top or bottom of "
        + "their library.\n• Counter target noncreature spell.")]
    [InlineData("Hurkyl's Recall", "Instant",
        "Return all artifacts target player owns to their hand.")]
    [InlineData("Summon: Valefor", "Enchantment Creature — Saga Drake",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after IV.)\nI — Sonic "
        + "Wings — Each opponent chooses a creature with the greatest mana value among creatures they control. "
        + "Return those creatures to their owners' hands.\nII, III, IV — Tap up to one target creature and put a "
        + "stun counter on it.\nFlying")]
    [InlineData("Word of Undoing", "Instant",
        "Return target creature and all white Auras you own attached to it to their owners' hands.")]
    [InlineData("Aether Tradewinds", "Instant",
        "Return target permanent you control and target permanent you don't control to their owners' hands.")]
    [InlineData("Flooded Shoreline", "Enchantment",
        "{U}{U}, Return two Islands you control to their owner's hand: Return target creature to its owner's "
        + "hand.")]
    public void Classify_AReturnThatAnswersSomething_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Returns that answer nobody, each untagged on (nearly) every reviewed card:
    // your OWN permanent (3 of 31 tagged, taken to the human as slips), a LAND
    // (0 of 5), the Auras on your own permanent, a card EXILED WITH the card;
    // and the library placements of a creature of YOURS (Civic Guildmage), of
    // the card ITSELF (God-Eternal Kefnet) and of a card from a HAND (Lost Hours).
    [InlineData("Exosuit Savior", "Creature — Human Soldier",
        "Flying\nWhen this creature enters, return up to one other target permanent you control to its owner's "
        + "hand.")]
    [InlineData("Essence Reliquary", "Artifact",
        "{T}: Return another target permanent you control and all Auras you control attached to it to their "
        + "owner's hand. Activate only during your turn.")]
    [InlineData("Scarab of the Unseen", "Artifact",
        "{T}, Sacrifice this artifact: Return all Auras attached to target permanent you own to their owners' "
        + "hands. Draw a card at the beginning of the next turn's upkeep.")]
    [InlineData("Active Volcano", "Instant",
        "Choose one —\n• Destroy target blue permanent.\n• Return target Island to its owner's hand.")]
    [InlineData("Nyla, Shirshu Sleuth", "Legendary Creature — Mole Beast",
        "When Nyla enters, exile up to one target creature card from your graveyard. If you do, you lose X "
        + "life and create X Clue tokens, where X is that card's mana value. (A Clue token is an artifact with "
        + "\"{2}, Sacrifice this token: Draw a card.\")\nAt the beginning of your end step, if you control no "
        + "Clues, return target card exiled with Nyla to its owner's hand.")]
    [InlineData("Civic Guildmage", "Creature — Human Wizard",
        "{G}, {T}: Target creature gets +0/+1 until end of turn.\n{U}, {T}: Put target creature you control on "
        + "top of its owner's library.")]
    [InlineData("God-Eternal Kefnet", "Legendary Creature — Zombie God",
        "Flying\nYou may reveal the first card you draw each turn as you draw it. Whenever you reveal an "
        + "instant or sorcery card this way, copy that card and you may cast the copy. That copy costs {2} less "
        + "to cast.\nWhen God-Eternal Kefnet dies or is put into exile from the battlefield, you may put it into "
        + "its owner's library third from the top.")]
    [InlineData("Lost Hours", "Sorcery",
        "Target player reveals their hand. You choose a nonland card from it. That player puts that card into "
        + "their library third from the top.")]
    public void Classify_AReturnThatAnswersNobody_IsNotBounce(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Ruled 2026-09-29: AIRBEND aimed where an opponent's permanent can be is
    // Bounce (Airbending Lesson, Aang the Last Airbender, Avatar's Wrath); an
    // Aura's creature returned is Bounce whoever pays (Phantom Wings, Sun Clasp —
    // "bounce entrambe"); and a permanent exiled until the card leaves or dies,
    // then returned to its owner's hand, is Bounce and — for the graveyard cards
    // exiled with it — Regrowth (Aurelia's Vindicator, The Spot).
    [InlineData("Airbending Lesson", "Instant — Lesson",
        "Airbend target nonland permanent. (Exile it. While it's exiled, its owner may cast it for {2} rather "
        + "than its mana cost.)\nDraw a card.")]
    [InlineData("Aang, the Last Airbender", "Legendary Creature — Human Avatar Ally",
        "Flying\nWhen Aang enters, airbend up to one other target nonland permanent. (Exile it. While it's "
        + "exiled, its owner may cast it for {2} rather than its mana cost.)\nWhenever you cast a Lesson spell, "
        + "Aang gains lifelink until end of turn.")]
    [InlineData("Avatar's Wrath", "Sorcery",
        "Choose up to one target creature, then airbend all other creatures. (Exile them. While each one is "
        + "exiled, its owner may cast it for {2} rather than its mana cost.)\nUntil your next turn, your "
        + "opponents can't cast spells from anywhere other than their hands.\nExile Avatar's Wrath.")]
    [InlineData("Sun Clasp", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets +1/+3.\n{W}: Return enchanted creature to its owner's hand.")]
    [InlineData("Phantom Wings", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has flying.\nSacrifice this Aura: Return enchanted creature to "
        + "its owner's hand.")]
    [InlineData("Aurelia's Vindicator", "Creature — Angel",
        "Flying, lifelink, ward {2}\nDisguise {X}{3}{W}\nWhen this creature is turned face up, exile up to X "
        + "other target creatures from the battlefield and/or creature cards from graveyards.\nWhen this "
        + "creature leaves the battlefield, return the exiled cards to their owners' hands.")]
    [InlineData("The Spot, Living Portal", "Legendary Creature — Human Scientist Villain",
        "When The Spot enters, exile up to one target nonland permanent and up to one target nonland "
        + "permanent card from a graveyard.\nWhen The Spot dies, put him on the bottom of his owner's library. "
        + "If you do, return the exiled cards to their owners' hands.")]
    public void Classify_ABounceRuledIn_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Fact]
    // A spell returned to hand is Counter and not Bounce; "spell OR nonland
    // permanent" keeps Bounce for its permanent (2026-10-13).
    public void Classify_ASpellReturnedToHand_IsNotBounceUnlessAPermanentIsToo()
    {
        Assert.False(EffectClassifier.Classify(MakeCard("Reprieve", "Instant",
            "Return target spell to its owner's hand.\nDraw a card.")).HasFlag(CardEffect.Bounce));
        Assert.True(EffectClassifier.Classify(MakeCard("Sink into Stupor", "Instant",
            "Return target spell or nonland permanent an opponent controls to its owner's hand."))
            .HasFlag(CardEffect.Bounce));
    }

    [Fact]
    public void Classify_AnExileItsOwnerMayPlayFrom_IsBounceNotRemoval()
    {
        // The card is as good as back in its owner's hand (2026-10-09).
        var effect = EffectClassifier.Classify(MakeCard("Extraordinary Journey", "Enchantment",
            "When this enchantment enters, exile up to X target creatures. For each of those cards, its owner "
            + "may play it for as long as it remains exiled.\nWhenever one or more nontoken creatures enter, if "
            + "one or more of them entered from exile or was cast from exile, you draw a card. This ability "
            + "triggers only once each turn."));
        Assert.True(effect.HasFlag(CardEffect.Bounce));
        Assert.False(effect.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The owner may play it 'for as long as that card remains exiled', the other
    // word order of Extraordinary Journey (Prowl, Bounce by hand), read
    // 2026-10-27.
    [InlineData("Prowl, Stoic Strategist // Prowl, Pursuit Vehicle", "Legendary Artifact Creature — Robot // Legendary Artifact — Vehicle",
        "More Than Meets the Eye {2}{W} (You may cast this card converted for {2}{W}.)\nWhenever Prowl "
        + "attacks, exile up to one other target tapped creature or Vehicle. For as long as that card remains "
        + "exiled, its owner may play it.\nWhenever a player plays a card exiled with Prowl, you draw a card and "
        + "convert Prowl.\nLiving metal (During your turn, this Vehicle is also a creature.)\nWhenever another "
        + "creature or Vehicle you control enters, put a +1/+1 counter on Prowl. If this is the second time "
        + "this ability has resolved this turn, convert Prowl.")]
    public void Classify_TheOctober27RemovalPass_OwnerMayPlayWhileExiled_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Defined 2026-11-08 from Unsummon: a nonland permanent that can be somebody
    // else's leaves the battlefield and stays its owner's, in hand, on or near the
    // top of the library. Read the same day: the owner of a longer target list
    // (Endless Detour) or of up to one other target (Plan for All Outcomes); any
    // nonland permanent put on top, not a creature alone (Disempower, corrected by
    // name; Temporal Eddy, Metamorphose, Dovin's Dismissal); 'and/or' and 'non-
    // Spacecraft' in the list (Sea God's Scorn, Roaming Ghostlight, Specimen
    // Freighter, handed back); an Aura's creature put near the top (Shattered
    // Ego); a CLEAVE card read with the cost paid (Lunar Rejection, Alchemist's
    // Retrieval). Creatures on the battlefield beside creature cards in graveyards
    // still bounce (Soulquake).
    [InlineData("Endless Detour", "Instant",
        "The owner of target spell, nonland permanent, or card in a graveyard puts it on their choice of the "
        + "top or bottom of their library.")]
    [InlineData("Plan for All Outcomes", "Enchantment",
        "When this enchantment enters, the owner of up to one other target nonland permanent puts it on their "
        + "choice of the top or bottom of their library.\nWhenever you cast your first noncreature spell each "
        + "turn, empower Jace 1. (Put a loyalty counter on a Jace token you control. If you don't control one, "
        + "first create a blue Jace planeswalker token with \"[−1]: Surveil 1\" and \"[−3]: Draw a card.\")")]
    [InlineData("Disempower", "Instant",
        "Put target artifact or enchantment on top of its owner's library.")]
    [InlineData("Temporal Eddy", "Sorcery",
        "Put target creature or land on top of its owner's library.")]
    [InlineData("Metamorphose", "Instant",
        "Put target permanent an opponent controls on top of its owner's library. That opponent may put an "
        + "artifact, creature, enchantment, or land card from their hand onto the battlefield.")]
    [InlineData("Dovin's Dismissal", "Instant",
        "Put up to one target tapped creature on top of its owner's library. You may search your library "
        + "and/or graveyard for a card named Dovin, Architect of Law, reveal it, and put it into your hand. If "
        + "you search your library this way, shuffle.")]
    [InlineData("Sea God's Scorn", "Sorcery",
        "Return up to three target creatures and/or enchantments to their owners' hands.")]
    [InlineData("Roaming Ghostlight", "Creature — Spirit",
        "Flying\nWhen this creature enters, return up to one target non-Spirit creature to its owner's hand.")]
    [InlineData("Specimen Freighter", "Artifact — Spacecraft",
        "When this Spacecraft enters, return up to two target non-Spacecraft creatures to their owners' "
        + "hands.\nStation (Tap another creature you control: Put charge counters equal to its power on this "
        + "Spacecraft. Station only as a sorcery. It's an artifact creature at 9+.)\n9+ | Flying\nWhenever this "
        + "Spacecraft attacks, defending player mills four cards.")]
    [InlineData("Shattered Ego", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets -3/-0.\n{3}{U}{U}: Put enchanted creature into its owner's "
        + "library third from the top.")]
    [InlineData("Lunar Rejection", "Instant",
        "Cleave {3}{U} (You may cast this spell for its cleave cost. If you do, remove the words in square "
        + "brackets.)\nReturn target [Wolf or Werewolf] creature to its owner's hand.\nDraw a card.")]
    [InlineData("Alchemist's Retrieval", "Instant",
        "Cleave {1}{U} (You may cast this spell for its cleave cost. If you do, remove the words in square "
        + "brackets.)\nReturn target nonland permanent [you control] to its owner's hand.")]
    [InlineData("Soulquake", "Sorcery",
        "Return all creatures on the battlefield and all creature cards in graveyards to their owners' hands.")]
    public void Classify_TheNovember8BounceDefinition_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Not a permanent, 2026-11-08: every card exiled with the card (Bag of
    // Holding, untagged by hand; Asmodeus, Northampton Farm) and a card from a
    // graveyard, which is Regrowth (Disturbing Plot, Saprazzan Bailiff). A
    // commander sent to the command zone: a cube game has no commander, as for
    // Lieutenant (Leadership Vacuum, corrected by name). A land alone on top stays
    // out (Uproot).
    [InlineData("Bag of Holding", "Artifact",
        "Whenever you discard a card, exile that card from your graveyard.\n{2}, {T}: Draw a card, then "
        + "discard a card.\n{4}, {T}, Sacrifice this artifact: Return all cards exiled with this artifact to "
        + "their owner's hand.")]
    [InlineData("Asmodeus the Archfiend", "Legendary Creature — Devil God",
        "Binding Contract — If you would draw a card, exile the top card of your library face down "
        + "instead.\n{B}{B}{B}: Draw seven cards.\n{B}: Return all cards exiled with Asmodeus to their owner's "
        + "hand and you lose that much life.")]
    [InlineData("Northampton Farm", "Land",
        "{T}: Add {C}.\n{1}, {T}: Exile target creature you own.\n{2}, {T}, Sacrifice this land: Return a "
        + "creature card exiled with this land to the battlefield under your control. Return each other card "
        + "exiled with this land to its owner's hand.")]
    [InlineData("Disturbing Plot", "Sorcery",
        "Return target creature card from a graveyard to its owner's hand.\nConspire (As you cast this spell, "
        + "you may tap two untapped creatures you control that share a color with it. When you do, copy it and "
        + "you may choose a new target for the copy.)")]
    [InlineData("Saprazzan Bailiff", "Creature — Merfolk",
        "When this creature enters, exile all artifact and enchantment cards from all graveyards.\nWhen this "
        + "creature leaves the battlefield, return all artifact and enchantment cards from all graveyards to "
        + "their owners' hands.")]
    [InlineData("Leadership Vacuum", "Instant",
        "Target player returns each commander they control from the battlefield to the command zone.\nDraw a "
        + "card.")]
    [InlineData("Uproot", "Sorcery — Arcane",
        "Put target land on top of its owner's library.")]
    public void Classify_TheNovember8BounceDefinition_IsNotBounce(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Ruled 2026-11-08: an exile its owner may play only until the end of their
    // next turn is played again at once, a bounce like Soul Partition.
    [InlineData("Suspend Aggression", "Instant",
        "Exile target nonland permanent and the top card of your library. For each of those cards, its owner "
        + "may play it until the end of their next turn.")]
    public void Classify_AnExileItsOwnerMayPlayUntilTheirNextTurn_IsBounceNotRemovePermanent(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Bounce));
        Assert.False(result.HasFlag(CardEffect.RemovePermanent));
    }

    [Theory]
    // Ruled and read 2026-11-24, Bounce by hand on each reviewed card: Underdark
    // Rift (into its owner's library just beneath the top X cards, so Quarry
    // Colossus and Unexpectedly Absent, unreviewed, come with it), Split the Party
    // (half the creatures a player controls), Decoy Gambit (returned unless its
    // controller pays the price), Multiple Choice (a chosen player returns a
    // creature they control).
    [InlineData("Underdark Rift", "Land",
        "{T}: Add {C}.\n{5}, {T}, Exile this land: Roll a d10. Put target artifact, creature, or planeswalker "
        + "into its owner's library just beneath the top X cards of that library, where X is the result. "
        + "Activate only as a sorcery.")]
    [InlineData("Quarry Colossus", "Creature — Giant",
        "When this creature enters, put target creature into its owner's library just beneath the top X cards "
        + "of that library, where X is the number of Plains you control.")]
    [InlineData("Unexpectedly Absent", "Instant",
        "Put target nonland permanent into its owner's library just beneath the top X cards of that library.")]
    [InlineData("Split the Party", "Sorcery",
        "Choose target player. Return half the creatures they control to their owner's hand, rounded up.")]
    [InlineData("Decoy Gambit", "Instant",
        "For each opponent, choose up to one target creature that player controls, then return that creature "
        + "to its owner's hand unless its controller has you draw a card.")]
    [InlineData("Multiple Choice", "Sorcery",
        "If X is 1, scry 1, then draw a card.\nIf X is 2, you may choose a player. They return a creature they "
        + "control to its owner's hand.\nIf X is 3, create a 4/4 blue and red Elemental creature token.\nIf X is "
        + "4 or more, do all of the above.")]
    public void Classify_TheNovember24Readings_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Ruled 2026-12-13, read 2026-12-14: a PERMANENT the victim picks, a land
    // allowed, is not Bounce, the land being their way out as for a choice edict;
    // they return a land and play it again, so no nonland permanent is forced.
    // Teferi, Temporal Pilgrim's -12 was Bounce by hand and proposed until then
    // (the store hand tag is proposed -Bounce); the others were never proposed and
    // stay out.
    [InlineData("Teferi, Temporal Pilgrim", "Legendary Planeswalker — Teferi",
        "Whenever you draw a card, put a loyalty counter on Teferi.\n0: Draw a card.\n−2: Create a 2/2 blue "
        + "Spirit creature token with vigilance and \"Whenever you draw a card, put a +1/+1 counter on this "
        + "token.\"\n−12: Target opponent chooses a permanent they control and returns it to its owner's hand. "
        + "Then they shuffle each nonland permanent they control into its owner's library.")]
    [InlineData("Blizzard Specter", "Snow Creature — Specter",
        "Flying\nWhenever this creature deals combat damage to a player, choose one —\n• That player returns a "
        + "permanent they control to its owner's hand.\n• That player discards a card.")]
    [InlineData("Blood Clock", "Artifact",
        "At the beginning of each player's upkeep, that player returns a permanent they control to its "
        + "owner's hand unless they pay 2 life.")]
    [InlineData("Words of Wind", "Enchantment",
        "{1}: The next time you would draw a card this turn, each player returns a permanent they control to "
        + "its owner's hand instead.")]
    public void Classify_APermanentTheVictimPicks_IsNotBounce(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Ruled 2026-11-24: an exile with time counters that gives the creature
    // suspend is Bounce and not Removal, because its owner casts it again for free
    // (Suspend, Bounce by hand). The same effect with UP TO ONE target on a death
    // trigger goes with it, ruled the same day ("Concierge Bounce": Sinister
    // Concierge, Removal by hand since 2026-10-11).
    [InlineData("Suspend", "Instant",
        "Exile target creature and put two time counters on it. If it doesn't have suspend, it gains suspend. "
        + "(At the beginning of its owner's upkeep, they remove a time counter. When the last is removed, they "
        + "may play it without paying its mana cost. If it's a creature, it has haste.)")]
    [InlineData("Sinister Concierge", "Creature — Human Wizard",
        "When this creature dies, you may exile it and put three time counters on it. If you do, exile up to "
        + "one target creature and put three time counters on it. Each card exiled this way that doesn't have "
        + "suspend gains suspend. (For each card with suspend, its owner removes a time counter from it at the "
        + "beginning of their upkeep. When the last is removed, they may cast it without paying its mana cost. "
        + "Those creature spells have haste.)")]
    public void Classify_TheNovember24Ruling_ASuspendExile_IsBounceNotRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Bounce));
        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // 2026-12-12: 'Their controller chooses and sacrifices one of them. Return the
    // other to its owner's hand' returns a target of the card (Barrin's Spite,
    // Bounce by hand, 1 of 1 reviewed).
    [InlineData("Barrin's Spite", "Sorcery",
        "Choose two target creatures controlled by the same player. Their controller chooses and sacrifices "
        + "one of them. Return the other to its owner's hand.")]
    public void Classify_TheDecember12Reading_AnEdictThatReturnsTheOtherTarget_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // On top of its owner's library is Bounce when the owner may choose it at a
    // price, and when several targets go there at once.
    [InlineData("Clash of Elements", "Instant",
        "Choose target nonland permanent. Its owner may put it on top of their library. If they do, Clash of "
        + "Elements deals 2 damage to them. If they didn't put the card on top of their library, they put it on "
        + "the bottom.")]
    [InlineData("Rebuking Ceremony", "Sorcery",
        "Put two target artifacts on top of their owners' libraries.")]
    public void Classify_TheDecember23Reading_OnTopOfTheLibraryByChoiceOrInPairs_IsBounce(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }

    [Theory]
    // Lands alone are the mana base set back, not a permanent bounced.
    [InlineData("Plow Under", "Sorcery",
        "Put two target lands on top of their owners' libraries.")]
    public void Classify_TheDecember23Border_LandsAlonePutOnTop_IsNotBounce(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Bounce));
    }
}
