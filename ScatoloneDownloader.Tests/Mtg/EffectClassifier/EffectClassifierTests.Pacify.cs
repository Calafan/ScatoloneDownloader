using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // UNTAP target creature contains the letters of TAP target creature, so every
    // untapper in the library was proposed as a tap-down. Found 2026-09-15; it was
    // a quarter of Pacify's false positives.
    [InlineData("Fyndhorn Brownie", "Creature — Elf", "{2}{G}, {T}: Untap target creature.")]
    [InlineData("Jandor's Saddlebags", "Artifact", "{3}, {T}: Untap target creature.")]
    [InlineData("Infuse", "Instant", "Untap target artifact, creature, or land.\nDraw a card at the beginning of the next turn's upkeep.")]
    // The card's own untap tax, written with a pronoun or with its own name.
    [InlineData("Apes of Rath", "Creature — Ape",
        "Whenever this creature attacks, it doesn't untap during its controller's next untap step.")]
    [InlineData("Merieke Ri Berit", "Legendary Creature — Human Wizard",
        "Merieke Ri Berit doesn't untap during your untap step.\n{T}: Destroy target creature when Merieke Ri Berit leaves the battlefield or becomes untapped.")]
    // Tapping your own, and stopping your own from attacking, are prices you pay.
    [InlineData("Energy Tap", "Instant",
        "Tap target untapped creature you control. If you do, add an amount of {C} equal to that creature's mana value.")]
    [InlineData("Akron Legionnaire", "Creature — Giant Soldier",
        "Except for creatures named Akron Legionnaire and artifact creatures, creatures you control can't attack.")]
    public void Classify_UntappingAndSelfRestraint_AreNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Preventing what a creature DEALS neutralises it, which is what this tag is
    // for. Ruled 2026-09-05 and written into Protection as an exclusion, but not
    // added here until 2026-09-15 — so these were only ever tagged by accident,
    // through the untap bug above.
    [InlineData("Maze of Ith", "Land",
        "{T}: Untap target attacking creature. Prevent all combat damage that would be dealt to and dealt by that creature this turn.")]
    [InlineData("Gaseous Form", "Enchantment — Aura",
        "Enchant creature\nPrevent all combat damage that would be dealt to and dealt by enchanted creature.")]
    [InlineData("Lady Evangela", "Legendary Creature — Human Cleric",
        "{W}{B}, {T}: Prevent all combat damage that would be dealt by target creature this turn.")]
    public void Classify_PreventingWhatACreatureDeals_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // The same sentence pointed the wrong way, twice. Mtenda Lion blunts its own
    // attack, which is a price; Ebony Horse unhorses one of YOURS, which is
    // vigilance bought at instant speed. Foxfire says almost exactly what Ebony
    // Horse says and is Pacify, so the difference is only "you control".
    [InlineData("Mtenda Lion", "Creature — Cat",
        "Whenever this creature attacks, defending player may pay {U}. If that player does, prevent all combat damage that would be dealt by this creature this turn.")]
    [InlineData("Ebony Horse", "Artifact",
        "{2}, {T}: Untap target attacking creature you control. Prevent all combat damage that would be dealt to and dealt by that creature this turn.")]
    // Both of these say "dealt by IT", and the pronoun points somewhere different
    // in each: at the card itself, and at the creature you just untapped. Neither
    // is a lock, which is why the subject list has no bare pronoun in it.
    [InlineData("Goblin Snowman", "Creature — Goblin",
        "Whenever this creature blocks, prevent all combat damage that would be dealt to and dealt by it this turn.\n{T}: This creature deals 1 damage to target creature it's blocking.")]
    [InlineData("Elvish Scout", "Creature — Elf Scout",
        "{G}, {T}: Untap target attacking creature you control. Prevent all combat damage that would be dealt to and dealt by it this turn.")]
    public void Classify_PreventingWhatYourOwnDeals_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A lock the OPPONENT can buy out of is a tax, not a lock — whether anything
    // is neutralised is their decision. Ruled 2026-09-16.
    [InlineData("Heroism", "Enchantment",
        "Sacrifice a white creature: For each attacking red creature, prevent all combat damage that would be dealt by that creature this turn unless its controller pays {2}{R}.")]
    [InlineData("Winter's Chill", "Instant",
        "Cast this spell only during combat before blockers are declared.\nX can't be greater than the number of snow lands you control.\nChoose X target attacking creatures. For each of those creatures, its controller may pay {1} or {2}. If that player doesn't, destroy that creature at end of combat. If that player pays only {1}, prevent all combat damage that would be dealt to and dealt by that creature this combat.")]
    public void Classify_APreventionTheyCanPayToIgnore_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // And the three that say the same sentence as Horn of Deafening with nothing
    // conditional about them. Realigned by hand the same day.
    [InlineData("Safeguard", "Enchantment",
        "{2}{W}: Prevent all combat damage that would be dealt by target creature this turn.")]
    [InlineData("Warning", "Instant",
        "Prevent all combat damage that would be dealt by target attacking creature this turn.")]
    [InlineData("Subdue", "Instant",
        "Prevent all combat damage that would be dealt by target creature this turn. That creature gets +0/+X until end of turn, where X is its mana value.")]
    public void Classify_AnUnconditionalPrevention_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A Wall is not a Pacify effect. "This creature can't attack" is defender,
    // printed on the card, and its reminder text spells it out — which had every
    // Wall in the library proposed as pseudo-removal. A self-restriction on when
    // a creature may attack is the same shape.
    [InlineData("Wall of Ice", "Creature — Wall", "Defender (This creature can't attack.)")]
    [InlineData("Drift of the Dead", "Creature — Wall",
        "Defender (This creature can't attack.)\nThis creature's power and toughness are each equal to the number of snow lands you control.")]
    [InlineData("Deep-Sea Serpent", "Creature — Serpent", "This creature can't attack unless defending player controls an Island.")]
    public void Classify_ACreatureThatOnlyRestrainsItself_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Fact]
    public void Classify_AWallThatAlsoLocksSomebodyElse_StaysPacify()
    {
        // The exclusion asks whether anything is aimed OUTWARD, so a card that
        // both has defender and taps somebody down keeps the tag.
        CardEffect result = EffectClassifier.Classify(MakeCard("Kraken Wall", "Creature — Wall",
            "Defender (This creature can't attack.)\n{2}, {T}: Tap target creature an opponent controls."));

        Assert.True(result.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // "This artifact doesn't untap" is a tax the card pays itself. Neutralising
    // nobody is not Pacify — the same self-versus-other reading as Buff.
    [InlineData("Basalt Monolith", "Artifact", "This artifact doesn't untap during your untap step.\n{T}: Add {C}{C}{C}.\n{3}: Untap this artifact.")]
    [InlineData("Mana Vault", "Artifact", "This artifact doesn't untap during your untap step.\nAt the beginning of your upkeep, you may pay {4}. If you do, untap this artifact.")]
    [InlineData("Time Vault", "Artifact", "This artifact enters tapped.\nThis artifact doesn't untap during your untap step.")]
    public void Classify_SelfUntapTax_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A lock put on somebody else keeps the tag, whichever wording carries it.
    [InlineData("Icy Manipulator", "Artifact", "{1}, {T}: Tap target artifact, creature, or land.")]
    [InlineData("Frozen Solid", "Enchantment — Aura", "Enchant creature\nEnchanted creature doesn't untap during its controller's untap step.")]
    [InlineData("Kismet", "Enchantment", "Artifacts, creatures, and lands your opponents control enter tapped.\nEnchanted creature can't attack or block.")]
    public void Classify_LockOnSomebodyElse_StaysPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Behold the Unspeakable's -2/-0 to their creatures until your next turn
    // (tagged 2026-10-27; Mouth of the Storm, untagged 09-11 before the ruling,
    // handed back) and Swift Reconfiguration's creature made a noncreature
    // artifact (like Sugar Coat), read 2026-10-30.
    [InlineData("Behold the Unspeakable // Vision of the Unspeakable", "Enchantment — Saga // Enchantment Creature — Spirit",
        "(As this Saga enters and after your draw step, add a lore counter.)\nI — Creatures you don't control "
        + "get -2/-0 until your next turn.\nII — If you have one or fewer cards in hand, draw four cards. "
        + "Otherwise, scry 2, then draw two cards.\nIII — Exile this Saga, then return it to the battlefield "
        + "transformed under your control.\nFlying, trample\nThis creature gets +1/+1 for each card in your hand.")]
    [InlineData("Mouth of the Storm", "Creature — Elemental",
        "Flying\nWard {2} (Whenever this creature becomes the target of a spell or ability an opponent "
        + "controls, counter it unless that player pays {2}.)\nWhen this creature enters, creatures your "
        + "opponents control get -3/-0 until your next turn.")]
    [InlineData("Swift Reconfiguration", "Enchantment — Aura",
        "Flash\nEnchant creature or Vehicle\nEnchanted permanent is a Vehicle artifact with crew 5 and it loses "
        + "all other card types. (It's not a creature unless it's crewed.)")]
    public void Classify_AShrinkUntilYourNextTurnOrANoncreatureArtifact_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Tawnos's Coffin exiles a creature until the Coffin LEAVES OR BECOMES
    // UNTAPPED: a tapper's lock, Pacify's, not Removal (read 2026-10-16, with the
    // 10-14 reading that remains tapped is Pacify's). An O-Ring that gives the
    // card back only when it leaves stays Removal.
    [InlineData("Tawnos's Coffin", "Artifact",
        "You may choose not to untap this artifact during your untap step.\n{3}, {T}: Exile target creature "
        + "and all Auras attached to it. Note the number and kind of counters that were on that creature. When "
        + "this artifact leaves the battlefield or becomes untapped, return that exiled card to the battlefield "
        + "under its owner's control tapped with the noted number and kind of counters on it. If you do, return "
        + "the other exiled cards to the battlefield under their owner's control attached to that permanent.")]
    public void Classify_TheOctober16Pass_AnExileThatEndsOnUntap_IsPacify(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Pacify));
        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // An O-Ring on a SAGA gives the creature back when the Saga is sacrificed:
    // Pacify alone, not Removal, ruled 2026-10-16 'Si, solo Pacify' on Summon:
    // Ixion against Trial of a Time Lord.
    [InlineData("Summon: Ixion", "Enchantment Creature — Saga Unicorn",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — "
        + "Aerospark — Exile target creature an opponent controls until this Saga leaves the battlefield.\nII, "
        + "III — Put a +1/+1 counter on each of up to two target creatures you control. You gain 2 life.\nFirst "
        + "strike")]
    [InlineData("Trial of a Time Lord", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after IV.)\nI, II, III — "
        + "Exile target nontoken creature an opponent controls until this Saga leaves the battlefield.\nIV — "
        + "Starting with you, each player votes for innocent or guilty. If guilty gets more votes, the owner of "
        + "each card exiled with this Saga puts that card on the bottom of their library.")]
    public void Classify_TheOctober16Pass_ASagaORing_IsPacifyAlone(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Pacify));
        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // A TAP, in every shape the game prints it. Ruled 2026-09-22 after the hand
    // tags were found contradicting themselves on identical wording; the human
    // resolved six pairs the same way and rejected both proposed lines — the
    // lock need not LAST ("altrimenti saltano il punto e tutti i tappini") and
    // tapping need not be the card's main job. (Word of Binding and Tidal
    // Surge moved out on 2026-10-27: a bare tap at sorcery speed is not this
    // tag. See Classify_TheOctober27PacifyPass_IsNotPacify.)
    [InlineData("Twiddle", "Instant", "You may tap or untap target artifact, creature, or land.")]
    [InlineData("Riptide", "Instant", "Tap all blue creatures.")]
    [InlineData("Starport Security", "Artifact Creature — Robot Soldier",
        "{3}{W}, {T}: Tap another target creature. This ability costs {2} less to activate if you control "
        + "a creature with a +1/+1 counter on it.")]
    // A hyphen in the type line is not a reason to stop reading.
    [InlineData("Sterling Keykeeper", "Creature — Human Mercenary", "{2}, {T}: Tap target non-Mount creature.")]
    // A PERMANENT counts as much as a creature.
    [InlineData("Ring of the Lucii", "Legendary Artifact",
        "{T}: Add {C}{C}.\n{2}, {T}, Pay 1 life: Tap target nonland permanent.")]
    // The PLURAL untap lock, which is how every classic one is written and
    // which the rule only knew in the singular.
    [InlineData("Meekstone", "Artifact",
        "Creatures with power 3 or greater don't untap during their controllers' untap steps.")]
    // Nobody untaps at all.
    [InlineData("Stasis", "Enchantment",
        "Players skip their untap steps.\n"
        + "At the beginning of your upkeep, sacrifice this enchantment unless you pay {U}.")]
    // The Propaganda tax: the rule wanted punctuation straight after the verb.
    [InlineData("Propaganda", "Enchantment",
        "Creatures can't attack you unless their controller pays {2} for each creature they control "
        + "that's attacking you.")]
    // NEUTRALISING WITHOUT KILLING, ruled 2026-09-22 — the creature stays on
    // the board and stops mattering.
    [InlineData("Island of Wak-Wak", "Land", "{T}: Target creature with flying has base power 0 until end of turn.")]
    [InlineData("Spider-Man No More", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature is a Citizen with base power and toughness 1/1. It has "
        + "defender and loses all other abilities.")]
    [InlineData("Weakstone", "Artifact", "Attacking creatures get -1/-0.")]
    [InlineData("Fresh Start", "Enchantment — Aura",
        "Flash\nEnchant creature\nEnchanted creature gets -5/-0 and loses all abilities.")]
    // PHASING OUT, which earns this tag and Protection both.
    [InlineData("Vodalian Illusionist", "Creature — Merfolk Wizard",
        "{U}{U}, {T}: Target creature phases out.")]
    // Preventing damage to the PLAYER ALONE: nothing of yours is saved, the
    // attack simply stops mattering.
    [InlineData("Conservator", "Artifact",
        "{3}, {T}: Prevent the next 2 damage that would be dealt to you this turn.")]
    // An Aura's untap lock names neither a creature nor a land, and the land
    // veto must not swallow it.
    [InlineData("Flood the Engine", "Enchantment — Aura",
        "Enchant creature or Vehicle\nWhen this Aura enters, tap enchanted permanent.\n"
        + "Enchanted permanent loses all abilities and doesn't untap during its controller's untap step.")]
    // A Cursed Role ("Enchanted creature is 1/1") put on an opponent's creature:
    // Diminisher Witch, tagged by the human on 2026-09-29.
    [InlineData("Diminisher Witch", "Creature — Human Warlock",
        "Bargain (You may sacrifice an artifact, enchantment, or token as you cast this spell.)\nWhen this "
        + "creature enters, if it was bargained, create a Cursed Role token attached to target creature an "
        + "opponent controls. (If you control another Role on it, put that one into the graveyard. Enchanted "
        + "creature is 1/1.)")]
    // …without naming the controller, and on each of theirs (2026-10-13).
    [InlineData("Asinine Antics", "Sorcery",
        "You may cast this spell as though it had flash if you pay {2} more to cast it.\nFor each creature "
        + "your opponents control, create a Cursed Role token attached to that creature. (If you control "
        + "another Role on it, put that one into the graveyard. Enchanted creature is 1/1.)")]
    [InlineData("Gadwick's First Duel", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Create "
        + "a Cursed Role token attached to up to one target creature. (If you control another Role on it, put "
        + "that one into the graveyard. Enchanted creature is 1/1.)\nII — Scry 2.\nIII — When you next cast an "
        + "instant or sorcery spell with mana value 3 or less this turn, copy that spell. You may choose new "
        + "targets for the copy.")]
    // A power shrink that LASTS, ruled 2026-10-13 ("Pacify solo se dura"): an
    // Aura, or an activated one you can aim every turn.
    [InlineData("Morgul-Knife Wound", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets -3/-0 and has \"At the beginning of your upkeep, exile this "
        + "creature unless you pay 2 life.\"")]
    [InlineData("Pradesh Gypsies", "Creature — Human Nomad",
        "{1}{G}, {T}: Target creature gets -2/-0 until end of turn.")]
    // Four more shapes read the same day, one reviewed card each.
    [InlineData("Hunted by The Family", "Sorcery",
        "Choose up to four target creatures you don't control. For each of them, that creature's controller "
        + "faces a villainous choice — That creature becomes a 1/1 white Human creature and loses all "
        + "abilities, or you create a token that's a copy of it.")]
    [InlineData("The Eternal Wanderer", "Legendary Planeswalker",
        "No more than one creature can attack The Eternal Wanderer each combat.\n+1: Exile up to one target "
        + "artifact or creature. Return that card to the battlefield under its owner's control at the beginning "
        + "of that player's next end step.\n0: Create a 2/2 white Samurai creature token with double strike.\n−4: "
        + "For each player, choose a creature that player controls. Each player sacrifices all creatures they "
        + "control not chosen this way.")]
    [InlineData("Bewitching Leechcraft", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, tap enchanted creature.\nEnchanted creature has \"If this "
        + "creature would untap during your untap step, remove a +1/+1 counter from it instead. If you do, "
        + "untap it.\" (Otherwise, it doesn't untap.)")]
    [InlineData("The Pandorica", "Legendary Artifact",
        "You may choose not to untap The Pandorica during your untap step.\n{1}{W}, {T}: Untap another target "
        + "nonland permanent, then it phases out. It can't phase in for as long as The Pandorica remains "
        + "tapped. When The Pandorica becomes untapped or leaves the battlefield, that permanent phases in. "
        + "Activate only as a sorcery.")]
    // A stun counter "on it" when the card named the victim first.
    [InlineData("Trap the Trespassers", "Instant",
        "Secret council — Each player secretly votes for a creature you don't control, then those votes are "
        + "revealed. For each creature with one or more votes, put that many stun counters on it, then tap it. "
        + "(If a permanent with a stun counter would become untapped, remove one from it instead.)")]
    [InlineData("Shackle Slinger", "Creature — Human Soldier",
        "Whenever you cast your second spell each turn, choose target creature an opponent controls. If it's "
        + "tapped, put a stun counter on it. Otherwise, tap it. (If a permanent with a stun counter would "
        + "become untapped, remove one from it instead.)")]
    // Read 2026-10-16, one reviewed card each, tagged and never proposed: an
    // Aura's OTHERWISE base 1/1 (Burden of Proof), a target of theirs that loses
    // all abilities until your next turn (Azure Beastbinder), an attacker made
    // blocked (Dazzling Beauty), an Aura that removes its creature from combat
    // (Imprison), and damage dealt to you sent back to that creature (Mangara's
    // Equity).
    [InlineData("Burden of Proof", "Enchantment — Aura",
        "Flash\nEnchant creature\nEnchanted creature gets +2/+2 as long as it's a Detective you control. "
        + "Otherwise, it has base power and toughness 1/1 and can't block Detectives.")]
    [InlineData("Azure Beastbinder", "Creature — Rat Rogue",
        "Vigilance\nThis creature can't be blocked by creatures with power 2 or greater.\nWhenever this "
        + "creature attacks, up to one target artifact, creature, or planeswalker an opponent controls loses "
        + "all abilities until your next turn. If it's a creature, it also has base power and toughness 2/2 "
        + "until your next turn.")]
    [InlineData("Dazzling Beauty", "Instant",
        "Cast this spell only during the declare blockers step.\nTarget unblocked attacking creature becomes "
        + "blocked. (This spell works on creatures that can't be blocked.)\nDraw a card at the beginning of the "
        + "next turn's upkeep.")]
    [InlineData("Imprison", "Enchantment — Aura",
        "Enchant creature\nWhenever a player activates an ability of enchanted creature with {T} in its "
        + "activation cost that isn't a mana ability, you may pay {1}. If you do, counter that ability. If you "
        + "don't, destroy this Aura.\nWhenever enchanted creature attacks or blocks, you may pay {1}. If you do, "
        + "tap the creature, remove it from combat, and creatures it was blocking that had become blocked by "
        + "only that creature this combat become unblocked. If you don't, destroy this Aura.")]
    [InlineData("Mangara's Equity", "Enchantment",
        "As this enchantment enters, choose black or red.\nAt the beginning of your upkeep, sacrifice this "
        + "enchantment unless you pay {1}{W}.\nWhenever a creature of the chosen color deals damage to you or a "
        + "white creature you control, this enchantment deals that much damage to that creature.")]
    // An untap lock GIVEN to the creature a Wall blocked, ruled 2026-10-16
    // 'entrambe Pacify': the quoted 'this creature' is the victim, not the card. A
    // creature turned into an artifact by an AURA, ruled the same day 'Aura =
    // +Pacify' (Sugar Coat). And an Equipment whose lock lands on the creature
    // equipped one BLOCKS is still a lock.
    [InlineData("Mindbender Spores", "Creature — Fungus Wall",
        "Defender (This creature can't attack.)\nFlying\nWhenever this creature blocks a creature, put four "
        + "fungus counters on that creature. The creature gains \"This creature doesn't untap during your untap "
        + "step if it has a fungus counter on it\" and \"At the beginning of your upkeep, remove a fungus counter "
        + "from this creature.\"")]
    [InlineData("Glyph of Delusion", "Instant",
        "Put X glyph counters on target creature that target Wall blocked this turn, where X is the power of "
        + "that blocked creature. The creature gains \"This creature doesn't untap during your untap step if it "
        + "has a glyph counter on it\" and \"At the beginning of your upkeep, remove a glyph counter from this "
        + "creature.\"")]
    [InlineData("Sugar Coat", "Enchantment — Aura",
        "Flash\nEnchant creature or Food\nEnchanted permanent is a colorless Food artifact with \"{2}, {T}, "
        + "Sacrifice this artifact: You gain 3 life\" and loses all other card types and abilities.")]
    [InlineData("Shield of the Righteous", "Artifact — Equipment",
        "Equipped creature gets +0/+2 and has vigilance.\nWhenever equipped creature blocks a creature, that "
        + "creature doesn't untap during its controller's next untap step.\nEquip {2}")]
    public void Classify_TheWaysACreatureIsNeutralised_ArePacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // The tap must be able to land on a CREATURE. "Tap target artifact" is mana
    // denial and neutralises nobody.
    [InlineData("Relic Barrier", "Artifact", "{T}: Tap target artifact.")]
    [InlineData("Hyperion Blacksmith", "Creature — Human Artificer",
        "{T}: You may tap or untap target artifact an opponent controls.")]
    // Tapping on your own ATTACK TRIGGER is a combat trick: it clears one
    // blocker for a swing that is already happening. Seven reviewed cards do
    // it and none is tagged.
    [InlineData("Seasoned Marshal", "Creature — Human Soldier",
        "Whenever this creature attacks, you may tap target creature.")]
    [InlineData("Kimahri, Valiant Guardian", "Legendary Creature — Cat Warrior",
        "Vigilance\nRonso Rage — At the beginning of combat on your turn, put a +1/+1 counter on Kimahri "
        + "and tap target creature an opponent controls.")]
    // "<this creature> can't attack or block UNLESS …" is the price of a
    // statline, read per line, and an older card writes its own name.
    [InlineData("Tiger-Dillo", "Creature — Cat Armadillo",
        "This creature can't attack or block unless you control another creature with power 4 or greater.")]
    [InlineData("The Lion-Turtle", "Legendary Creature — Elder Cat Turtle",
        "Reach, vigilance\nWhen The Lion-Turtle enters, you gain 3 life.\n"
        + "The Lion-Turtle can't attack or block unless there are three or more Lesson cards in your "
        + "graveyard.\n{T}: Add one mana of any color.")]
    // A stun counter the card puts on ITSELF is a drawback, not a lock.
    [InlineData("Tonberry", "Creature — Salamander Horror",
        "This creature enters tapped with a stun counter on it.\n"
        + "Chef's Knife — During your turn, this creature has first strike and deathtouch.")]
    // An untap lock on LANDS is mana denial: "per le terre niente Pacify".
    [InlineData("Choke", "Enchantment", "Islands don't untap during their controllers' untap steps.")]
    [InlineData("Curse of Marit Lage", "Enchantment",
        "When this enchantment enters, tap all Islands.\n"
        + "Islands don't untap during their controllers' untap steps.")]
    // REMINDER TEXT and a worked EXAMPLE lock nobody down.
    [InlineData("Primal Clay", "Artifact Creature — Shapeshifter",
        "As this creature enters, it becomes your choice of a 3/3 artifact creature, a 2/2 artifact "
        + "creature with flying, or a 1/6 Wall artifact creature with defender in addition to its other "
        + "types. (A creature with defender can't attack.)")]
    // A shrink that does NOT last, ruled 2026-10-13: one-shot until end of
    // turn (Desperate Parry named), an activation that sacrifices the card
    // (Cabal Trainee), and an Aura on a creature that becomes yours
    // (Duskmourn's Domination). (Fear of Falling moved out on 2026-10-27: a
    // shrink until your next turn lasts on any trigger. See
    // Classify_TheOctober27PacifyPass_IsPacify.)
    [InlineData("Obyra's Attendants // Desperate Parry", "Creature — Faerie Wizard // Instant — Adventure",
        "Flying\nTarget creature gets -4/-0 until end of turn. (Then exile this card. You may cast the "
        + "creature later from exile.)")]
    [InlineData("Cabal Trainee", "Creature — Human Minion",
        "Sacrifice this creature: Target creature gets -2/-0 until end of turn.")]
    [InlineData("Duskmourn's Domination", "Enchantment — Aura",
        "Enchant creature\nYou control enchanted creature.\nEnchanted creature gets -3/-0 and loses all "
        + "abilities.")]
    // A tap fired at sorcery speed (ruled 2026-10-13, "gli incantesimi si
    // giocano come sorcery"), a creature you just reanimated, and an attack
    // trigger written "up to one target".
    [InlineData("Rimefur Reindeer", "Creature — Elk",
        "Whenever an enchantment you control enters, tap target creature an opponent controls.")]
    [InlineData("Extraction Specialist", "Creature — Human Rogue",
        "Lifelink\nWhen this creature enters, return target creature card with mana value 2 or less from your "
        + "graveyard to the battlefield. That creature can't attack or block for as long as you control this "
        + "creature.")]
    [InlineData("Baseball Bat", "Artifact — Equipment",
        "When this Equipment enters, attach it to target creature you control.\nEquipped creature gets "
        + "+1/+1.\nWhenever equipped creature attacks, tap up to one target creature.\nEquip {3} ({3}: Attach to "
        + "target creature you control. Equip only as a sorcery.)")]
    // Read 2026-10-16: an Equipment's lock and an Aura's on a creature put under
    // your control hold down your own (T-45 Power Armor, Dance of the Dead); can't
    // attack or block ALONE is a statline's price (Toby's token); a base 0 on a
    // creature you cast (Cycle of Life); a tap that makes the creature deal damage
    // (Deadshot); other creatures can't attack (Oracle en-Vec); a permanent
    // Treasure is Removal alone (Vraska); damage sent to the controller is Burn
    // (Backfire); and a flicker on the card's own attack clears a blocker for the
    // swing (Phelia: ruled "never Pacify" for every flicker that day, narrowed on
    // 2026-11-24 to the card's own attack).
    [InlineData("T-45 Power Armor", "Artifact — Equipment",
        "When this Equipment enters, you get {E}{E} (two energy counters).\nEquipped creature gets +3/+3 and "
        + "doesn't untap during its controller's untap step.\nAt the beginning of your upkeep, you may pay {E}. "
        + "If you do, untap equipped creature, then put your choice of a menace, trample, or lifelink counter "
        + "on it.\nEquip {3}")]
    [InlineData("Dance of the Dead", "Enchantment — Aura",
        "Enchant creature card in a graveyard\nWhen this Aura enters, if it's on the battlefield, it loses "
        + "\"enchant creature card in a graveyard\" and gains \"enchant creature put onto the battlefield with "
        + "this Aura.\" Put enchanted creature card onto the battlefield tapped under your control and attach "
        + "this Aura to it. When this Aura leaves the battlefield, that creature's controller sacrifices "
        + "it.\nEnchanted creature gets +1/+1 and doesn't untap during its controller's untap step.\nAt the "
        + "beginning of the upkeep of enchanted creature's controller, that player may pay {1}{B}. If the "
        + "player does, untap that creature.")]
    [InlineData("Toby, Beastie Befriender", "Legendary Creature — Human Wizard",
        "When Toby enters, create a 4/4 white Beast creature token with \"This token can't attack or block "
        + "alone.\"\nAs long as you control four or more creature tokens, creature tokens you control have "
        + "flying.")]
    [InlineData("Cycle of Life", "Enchantment",
        "Return this enchantment to its owner's hand: Target creature you cast this turn has base power and "
        + "toughness 0/1 until your next upkeep. At the beginning of your next upkeep, put a +1/+1 counter on "
        + "that creature.")]
    [InlineData("Deadshot", "Sorcery",
        "Tap target creature. It deals damage equal to its power to another target creature.")]
    [InlineData("Oracle en-Vec", "Creature — Human Wizard",
        "{T}: Target opponent chooses any number of creatures they control. During that player's next turn, "
        + "the chosen creatures attack if able, and other creatures can't attack. At the beginning of that "
        + "turn's end step, destroy each of the chosen creatures that didn't attack this turn. Activate only "
        + "during your turn.")]
    [InlineData("Vraska, Betrayal's Sting", "Legendary Planeswalker — Vraska",
        "Compleated ({B/P} can be paid with {B} or 2 life. If life was paid, this planeswalker enters with "
        + "two fewer loyalty counters.)\n0: You draw a card and lose 1 life. Proliferate.\n−2: Target creature "
        + "becomes a Treasure artifact with \"{T}, Sacrifice this artifact: Add one mana of any color\" and loses "
        + "all other card types and abilities.\n−9: If target player has fewer than nine poison counters, they "
        + "get a number of poison counters equal to the difference.")]
    [InlineData("Backfire", "Enchantment — Aura",
        "Enchant creature\nWhenever enchanted creature deals damage to you, this Aura deals that much damage "
        + "to that creature's controller.")]
    [InlineData("Phelia, Exuberant Shepherd", "Legendary Creature — Dog",
        "Flash\nWhenever Phelia attacks, exile up to one other target nonland permanent. At the beginning of "
        + "the next end step, return that card to the battlefield under its owner's control. If it entered "
        + "under your control, put a +1/+1 counter on Phelia.")]
    // Under 5 an instant's -N/-0 until end of turn stays a trick (P1, 2026-11-12:
    // 12 reviewed instants untagged); and a blink that returns the card under YOUR
    // control is a theft for the turn, not a tap (P2, Vindictive Triumph).
    [InlineData("Deceive the Messenger", "Instant",
        "Target creature gets -3/-0 until end of turn.\nAmass Orcs 1. (Put a +1/+1 counter on an Army you "
        + "control. It's also an Orc. If you don't control an Army, create a 0/0 black Orc Army creature token "
        + "first.)")]
    [InlineData("Vindictive Triumph", "Instant",
        "Exile target creature or planeswalker. If that permanent's mana value was 3 or less, return it to "
        + "the battlefield tapped under your control. Exile it at the beginning of the next end step.")]
    // A blink back tapped is a tap, with the tap's speed (P2, 2026-11-12): not on
    // an attack trigger (The Mighty Thor, Jane Foster) nor on a sorcery
    // (Morningtide's Light).
    [InlineData("The Mighty Thor, Jane Foster", "Legendary Creature — Human God Hero",
        "Flying\nWhenever The Mighty Thor attacks, exile up to one target nontoken artifact or creature, then "
        + "return that card to the battlefield tapped under its owner's control.\nWhenever an Equipment you "
        + "control enters, draw a card.")]
    [InlineData("Morningtide's Light", "Sorcery",
        "Exile any number of target creatures. At the beginning of the next end step, return those cards to "
        + "the battlefield tapped under their owners' control.\nUntil your next turn, prevent all damage that "
        + "would be dealt to you.\nExile Morningtide's Light.")]
    public void Classify_WhatOnlyLooksLikeALock_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-11-12. P1 ("Instant e -5 o più"): an instant's -N/-0 until end of
    // turn on one target, N of 5 or more — Twisted Reflection (-6), tagged by
    // hand, and Shrink (-5), handed back. P2 ("Torna tappato = Pacify"): a blink
    // that puts the target back tapped under its owner's control, at instant speed
    // — Disorder in the Court, Eldrazi Confluence; Mystifying Maze's activation,
    // unreviewed.
    [InlineData("Twisted Reflection", "Instant",
        "Choose one —\n• Target creature gets -6/-0 until end of turn.\n• Switch target creature's power and "
        + "toughness until end of turn.\nEntwine {B} (Choose both if you pay the entwine cost.)")]
    [InlineData("Shrink", "Instant",
        "Target creature gets -5/-0 until end of turn.")]
    [InlineData("Disorder in the Court", "Instant",
        "Exile X target creatures, then investigate X times. Return the exiled cards to the battlefield "
        + "tapped under their owners' control at the beginning of the next end step. (To investigate, create a "
        + "Clue token. It's an artifact with \"{2}, Sacrifice this token: Draw a card.\")")]
    [InlineData("Eldrazi Confluence", "Instant",
        "Choose three. You may choose the same mode more than once.\n• Target creature gets +3/-3 until end of "
        + "turn.\n• Exile target nonland permanent, then return it to the battlefield tapped under its owner's "
        + "control.\n• Create a 1/1 colorless Eldrazi Scion creature token with \"Sacrifice this token: Add {C}.\"")]
    [InlineData("Mystifying Maze", "Land",
        "{T}: Add {C}.\n{4}, {T}: Exile target attacking creature an opponent controls. At the beginning of "
        + "the next end step, return it to the battlefield tapped under its owner's control.")]
    public void Classify_TheNovember12Rulings_ABigShrinkOrABlinkBackTapped_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Fact]
    // Phasing out is BOTH tags, ruled 2026-09-22: the same words buy time
    // against a threat and save something of yours from an answer.
    public void Classify_PhasingSomethingOut_IsPacifyAndProtection()
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(
            "Reality Ripple", "Instant",
            "Target artifact, creature, or land phases out."));

        Assert.True(effects.HasFlag(CardEffect.Pacify));
        Assert.True(effects.HasFlag(CardEffect.Protection));
    }

    [Fact]
    // …and a prevention aimed at the PLAYER ALONE is Pacify and NOT Protection.
    // Pinned on Deep Wood, an instant, until 2026-10-13, when a Fog cast once
    // stopped being Pacify; a permanent that does it again and again still is.
    public void Classify_PreventingDamageToYouAlone_IsPacifyAndNotProtection()
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard(
            "Conservator", "Artifact",
            "{3}, {T}: Prevent the next 2 damage that would be dealt to you this turn."));

        Assert.True(effects.HasFlag(CardEffect.Pacify));
        Assert.False(effects.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // A prevention to you cast ONCE is a Fog, ruled 2026-10-13 ("Ultimate
    // Magic: Holy errore"); Holy keeps the Protection of its indestructible.
    [InlineData("Eerie Interference", "Instant",
        "Prevent all damage that would be dealt to you and creatures you control this turn by creatures.")]
    [InlineData("Ultimate Magic: Holy", "Instant",
        "Permanents you control gain indestructible until end of turn. If this spell was cast from exile, "
        + "prevent all damage that would be dealt to you this turn.\nForetell {2}{W} (During your turn, you may "
        + "pay {2} and exile this card from your hand face down. Cast it on a later turn for its foretell "
        + "cost.)")]
    // Vengeful Villagers, a stun bought with a sacrifice on its own attack, was
    // pinned here as the trick's price until 2026-11-24 ("Pacify, il costo è
    // tuo"): it moved to Classify_TheNovember24Definition_IsPacify.
    public void Classify_AFogCastOnce_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Fact]
    // …while a tap on the attack that STUNS every time outlasts the swing:
    // "Mjölnir lo fa sempre" (2026-10-13).
    public void Classify_ATapAndStunOnEveryAttack_IsPacify()
    {
        CardEffect effects = EffectClassifier.Classify(MakeCard("Mjölnir, Storm Hammer", "Legendary Artifact — Equipment",
            "When Mjölnir enters, attach it to target legendary creature you control.\nWhenever equipped creature "
            + "attacks, tap target creature defending player controls and put a stun counter on it. Then Mjölnir "
            + "deals damage to each opponent equal to the number of tapped creatures that opponent controls.\nEquip "
            + "{4}"));

        Assert.True(effects.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-10-25: target creatures phased out in the plural, with no
    // controller named, are Pacify beside Protection, the 2026-09-22 phasing
    // ruling (March of Swirling Mist).
    [InlineData("March of Swirling Mist", "Instant",
        "As an additional cost to cast this spell, you may exile any number of blue cards from your hand. "
        + "This spell costs {2} less to cast for each card exiled this way.\nUp to X target creatures phase out. "
        + "(While they're phased out, they're treated as though they don't exist. Each one phases in before its "
        + "controller untaps during their next untap step.)")]
    public void Classify_TheOctober25PhasingRuling_IsPacifyAndProtection(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Pacify));
        Assert.True(result.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // Pacify pass of 2026-10-27. A shrink until your next turn lasts into theirs
    // whatever fires it, with no threshold on N (All-Seeing Arbiter, Fear of
    // Falling, Wasp: 'durano fino al prossimo turno quindi funzionano sull'attacco
    // avversario'). A bare tap at instant speed stays: an activation (Ring of the
    // Lucii), a flash ETB (Chrome Prowler), an instant (Riptide), a sorcery
    // castable as though it had flash (Breaking Wave); and a tap at sorcery speed
    // with a lock stays (Summon: Shiva's stun, Croaking Curse's Cursed Role).
    // Readings: an Aura's base 1/1 'as long as enchanted permanent is a creature'
    // (Awakened Awareness), 'it doesn't untap' after the enchanted or copied
    // creature (Stunning Strike, Wall of Stolen Identity).
    [InlineData("All-Seeing Arbiter", "Creature — Avatar",
        "Flying\nWhenever this creature enters or attacks, draw two cards, then discard a card.\nWhenever you "
        + "discard a card, target creature an opponent controls gets -X/-0 until your next turn, where X is the "
        + "number of different mana values among cards in your graveyard.")]
    [InlineData("Fear of Falling", "Enchantment Creature — Nightmare",
        "Flying\nWhenever this creature attacks, target creature defending player controls gets -2/-0 and "
        + "loses flying until your next turn.")]
    [InlineData("Wasp, Shrinking Savior", "Legendary Creature — Human Hero",
        "Flying\nWhenever Wasp attacks, up to one other target creature gets -3/-0 until your next turn. Then "
        + "draw a card for each creature with power less than 0 on the battlefield.")]
    [InlineData("Chrome Prowler", "Artifact Creature — Phyrexian Cat",
        "Flash\nWhen this creature enters, tap target creature an opponent controls.")]
    [InlineData("Riptide", "Instant",
        "Tap all blue creatures.")]
    [InlineData("Breaking Wave", "Sorcery",
        "You may cast this spell as though it had flash if you pay {2} more to cast it. (You may cast it any "
        + "time you could cast an instant.)\nSimultaneously untap all tapped creatures and tap all untapped "
        + "creatures.")]
    [InlineData("Summon: Shiva", "Enchantment Creature — Saga Elemental",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Heavenly Strike — Tap target creature an opponent controls. Put a stun counter on it. (If a "
        + "permanent with a stun counter would become untapped, remove one from it instead.)\nIII — Diamond Dust "
        + "— Draw a card for each tapped creature your opponents control.")]
    [InlineData("Vantress Transmuter // Croaking Curse", "Creature — Human Wizard // Sorcery — Adventure",
        "Tap target creature. Create a Cursed Role token attached to it. (Enchanted creature is 1/1.)")]
    [InlineData("Awakened Awareness", "Enchantment — Aura",
        "Enchant artifact or creature\nWhen this Aura enters, put X +1/+1 counters on enchanted permanent.\nAs "
        + "long as enchanted permanent is a creature, it has base power and toughness 1/1.")]
    [InlineData("Stunning Strike", "Enchantment — Aura",
        "Flash\nEnchant creature\nWhen this Aura enters, tap enchanted creature and remove it from combat.\nAs "
        + "long as enchanted creature isn't legendary, it doesn't untap during its controller's untap step.")]
    [InlineData("Wall of Stolen Identity", "Creature — Shapeshifter Wall",
        "You may have this creature enter as a copy of any creature on the battlefield, except it's a Wall in "
        + "addition to its other types and has defender. When you do, tap the copied creature and it doesn't "
        + "untap during its controller's untap step for as long as you control this creature.")]
    // Blue Dragon writes "until your next turn" before the target, the second form
    // of the -N/-0 that lasts into their turn.
    [InlineData("Blue Dragon", "Creature — Dragon",
        "Flying\nLightning Breath — When this creature enters, until your next turn, target creature an "
        + "opponent controls gets -3/-0, up to one other target creature gets -2/-0, and up to one other target "
        + "creature gets -1/-0.")]
    // A lock on the tap's own line keeps the tag at sorcery speed (Abominable
    // Treefolk's ETB, Illithid Harvester's Adventure), and so does one on another
    // line (Wrath of Marit Lage, Cone of Cold's higher rolls).
    [InlineData("Abominable Treefolk", "Snow Creature — Treefolk",
        "Trample\nAbominable Treefolk's power and toughness are each equal to the number of snow permanents "
        + "you control.\nWhen this creature enters, tap target creature an opponent controls. That creature "
        + "doesn't untap during its controller's next untap step.")]
    [InlineData("Illithid Harvester // Plant Tadpoles", "Creature — Horror // Sorcery — Adventure",
        "Ceremorphosis — When this creature enters, turn any number of target tapped nontoken creatures face "
        + "down. They're 2/2 Horror creatures.\nTap X target creatures. They don't untap during their "
        + "controllers' next untap steps. (Then exile this card. You may cast the creature later from exile.)")]
    [InlineData("Wrath of Marit Lage", "Enchantment",
        "When this enchantment enters, tap all red creatures.\nRed creatures don't untap during their "
        + "controllers' untap steps.")]
    [InlineData("Cone of Cold", "Sorcery",
        "Roll a d20.\n1—9 | Tap all creatures your opponents control.\n10—19 | Tap all creatures your opponents "
        + "control. Those creatures don't untap during their controllers' next untap steps.\n20 | Tap all "
        + "creatures your opponents control. Those creatures don't untap during their controllers' next untap "
        + "steps. Until your next turn, creatures your opponents control enter tapped.")]
    public void Classify_TheOctober27PacifyPass_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Pacify pass of 2026-10-27, ruled on Harrier Strix: 'Se tappa e basta è un
    // Pacify ma deve essere instant. Se è sorcery o sull'attacco (senza mettere
    // uno stun counter) non è Pacify'. The card's own ETB without flash (Harrier
    // Strix, Network Disruptor, Oceanus Dragon, Ultimecia, Thundermare, Assassin
    // Gauntlet), a land of yours entering (Tiller Engine), a Saga chapter (Summon:
    // Alexander), a sorcery (Word of Binding, Tidal Surge, Winter Blast, Blinding
    // Light, Falling Star; the nine reviewed ones named, 'NON sono pacify').
    // Readings: an attack trigger 'attacks alone' (Imperial Subduer), your own
    // creature phased out (Haystack), your own tribe held back (Doomed Artisan),
    // and a shield 'until your next turn, whenever a creature attacks you, it gets
    // -1/-0' (Tamiyo).
    [InlineData("Harrier Strix", "Creature — Bird",
        "Flying\nWhen this creature enters, tap target permanent.\n{2}{U}: Draw a card, then discard a card.")]
    [InlineData("Network Disruptor", "Artifact Creature — Moonfolk Rogue",
        "Flying\nWhen this creature enters, tap target permanent.")]
    [InlineData("Oceanus Dragon", "Creature — Dragon",
        "Flying\nWhen this creature enters, tap target creature an opponent controls. Goad it. (Until your "
        + "next turn, that creature attacks each combat if able and attacks a player other than you if able.)")]
    [InlineData("Ultimecia, Temporal Threat", "Legendary Creature — Human Warlock",
        "When Ultimecia enters, tap all creatures your opponents control.\nWhenever a creature you control "
        + "deals combat damage to a player, draw a card.")]
    [InlineData("Thundermare", "Creature — Elemental Horse",
        "Haste (This creature can attack and {T} as soon as it comes under your control.)\nWhen this creature "
        + "enters, tap all other creatures.")]
    [InlineData("Assassin Gauntlet", "Artifact — Equipment",
        "When this Equipment enters, attach it to up to one target creature you control. Tap all creatures "
        + "target opponent controls.\nEquipped creature gets +1/+1 and has \"Whenever this creature deals combat "
        + "damage to a player, draw a card, then discard a card.\"\nEquip {2}")]
    [InlineData("Tiller Engine", "Artifact Creature — Construct",
        "Whenever a land you control enters tapped, choose one —\n• Untap that land.\n• Tap target nonland "
        + "permanent an opponent controls.")]
    [InlineData("Crystal Fragments // Summon: Alexander", "Artifact — Equipment // Enchantment Creature — Saga Construct",
        "Equipped creature gets +1/+1.\n{5}{W}{W}: Exile this Equipment, then return it to the battlefield "
        + "transformed under its owner's control. Activate only as a sorcery.\nEquip {1}\n(As this Saga enters "
        + "and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — Prevent all damage that "
        + "would be dealt to creatures you control this turn.\nIII — Tap all creatures your opponents "
        + "control.\nFlying")]
    [InlineData("Word of Binding", "Sorcery",
        "Tap X target creatures.")]
    [InlineData("Tidal Surge", "Sorcery",
        "Tap up to three target creatures without flying.")]
    [InlineData("Winter Blast", "Sorcery",
        "Tap X target creatures. Winter Blast deals 2 damage to each of those creatures with flying.")]
    [InlineData("Blinding Light", "Sorcery",
        "Tap all nonwhite creatures.")]
    [InlineData("Falling Star", "Sorcery",
        "Flip Falling Star onto the playing area from a height of at least one foot. Falling Star deals 3 "
        + "damage to each creature it lands on. Tap all creatures dealt damage by Falling Star. If Falling Star "
        + "doesn't turn completely over at least once during the flip, it has no effect.")]
    [InlineData("Imperial Subduer", "Creature — Human Samurai",
        "Whenever a Samurai or Warrior you control attacks alone, tap target creature you don't control.")]
    [InlineData("Haystack", "Artifact",
        "{2}, {T}: Target creature you control phases out. (Treat it and anything attached to it as though "
        + "they don't exist until your next turn.)")]
    [InlineData("Doomed Artisan", "Creature — Human Artificer",
        "Sculptures you control can't attack or block.\nAt the beginning of your end step, create a colorless "
        + "Sculpture artifact creature token with \"This token's power and toughness are each equal to the "
        + "number of Sculptures you control.\"")]
    [InlineData("Tamiyo, Inquisitive Student // Tamiyo, Seasoned Scholar", "Legendary Creature — Moonfolk Wizard // Legendary Planeswalker — Tamiyo",
        "Flying\nWhenever Tamiyo attacks, investigate. (Create a Clue token. It's an artifact with \"{2}, "
        + "Sacrifice this token: Draw a card.\")\nWhen you draw your third card in a turn, exile Tamiyo, then "
        + "return her to the battlefield transformed under her owner's control.\n+2: Until your next turn, "
        + "whenever a creature attacks you or a planeswalker you control, it gets -1/-0 until end of turn.\n−3: "
        + "Return target instant or sorcery card from your graveyard to your hand. If it's a green card, add "
        + "one mana of any color.\n−7: Draw cards equal to half the number of cards in your library, rounded up. "
        + "You get an emblem with \"You have no maximum hand size.\"")]
    // A sorcery's forecast taps in your own upkeep alone: every line of a sorcery
    // is sorcery speed.
    [InlineData("Piercing Rays", "Sorcery",
        "Exile target tapped creature.\nForecast — {2}{W}, Reveal this card from your hand: Tap target "
        + "untapped creature. (Activate this ability only during your upkeep and only once each turn.)")]
    // Landfall written with its ability word is the same land of yours entering.
    [InlineData("Makindi Ox", "Creature — Ox",
        "Landfall — Whenever a land you control enters, tap target creature an opponent controls.")]
    public void Classify_TheOctober27PacifyPass_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-05: a creature turned into a vanilla 0-2/1-1 body keeps nothing
    // worth blocking or attacking with (Witness Protection, the same family as the
    // base 0/1 and 1/1 auras), a tap that also keeps it tapped through the next
    // untap (Scion of Stygia, whose pronoun is the creature chosen, not an
    // enchanted one), and a phase-out of other creatures (Spectral Adversary, also
    // Protection).
    [InlineData("Witness Protection", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature loses all abilities and is a green and white Citizen creature "
        + "with base power and toughness 1/1 named Legitimate Businessperson. (It loses all other colors, card "
        + "types, creature types, and names.)")]
    [InlineData("Scion of Stygia", "Creature — Tiefling Shaman",
        "Flash\nCone of Cold — When this creature enters, choose target creature an opponent controls, then "
        + "roll a d20.\n1—9 | Tap that creature.\n10—20 | Tap that creature. It doesn't untap during its "
        + "controller's next untap step.")]
    [InlineData("Spectral Adversary", "Creature — Spirit",
        "Flash\nFlying\nWhen this creature enters, you may pay {1}{U} any number of times. When you pay this "
        + "cost one or more times, put that many +1/+1 counters on this creature, then up to that many other "
        + "target artifacts, creatures, and/or enchantments phase out.")]
    public void Classify_TheNovember5PacifyPass_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-05 under Pacify.md's ruling that tapping on your own attack
    // trigger is a combat trick and not a lock: a boast (Goldmaw Champion, untagged
    // by hand) and "activate only if <name> is attacking" (Gerrard Capashen,
    // unreviewed; its stored Pacify is an old proposal) are the same window.
    [InlineData("Goldmaw Champion", "Creature — Dwarf Warrior",
        "Boast — {1}{W}: Tap target creature. (Activate only if this creature attacked this turn and only "
        + "once each turn.)")]
    // Gerrard Capashen's activation window, unreviewed: the same reading.
    [InlineData("Gerrard Capashen", "Legendary Creature — Human Soldier",
        "At the beginning of your upkeep, you gain 1 life for each card in target opponent's hand.\n{3}{W}: "
        + "Tap target creature. Activate only if Gerrard Capashen is attacking.")]
    public void Classify_TheNovember5BoastTap_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-12: an Aura that strips the abilities and HAS a base 1/1, a
    // target named before 'tap that creature and it doesn't untap', and a creature
    // or planeswalker only an opponent controls phased out (Pacify alone).
    [InlineData("Kasmina's Transmutation", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature loses all abilities and has base power and toughness 1/1.")]
    [InlineData("Code of Constraint", "Instant",
        "Target creature gets -4/-0 until end of turn.\nDraw a card.\nAddendum — If you cast this spell during "
        + "your main phase, tap that creature and it doesn't untap during its controller's next untap step.")]
    [InlineData("Divine Smite", "Instant",
        "Target creature or planeswalker an opponent controls phases out. If that permanent is black, exile "
        + "it instead. (If it phases out, treat it and anything attached to it as though they don't exist until "
        + "its controller's next turn.)")]
    public void Classify_TheNovember12Readings_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-12: 'whenever you attack a player' is the attack trigger's tap
    // (Karazikar, untagged 2026-11-06). Utter Insignificance, the same base 1/1
    // on an Aura that can exile the creature later, was pinned here as Removal
    // alone until 2026-11-24 ("Removal + Pacify"): it moved to
    // Classify_TheNovember24Definition_IsPacify.
    [InlineData("Karazikar, the Eye Tyrant", "Legendary Creature — Beholder",
        "Whenever you attack a player, tap target creature that player controls and goad it. (Until your next "
        + "turn, that creature attacks each combat if able and attacks a player other than you if "
        + "able.)\nWhenever an opponent attacks another one of your opponents, you and the attacking player each "
        + "draw a card and lose 1 life.")]
    // The combat-damage lock after a lure that names a target creature first
    // (Matsu-Tribe Decoy, unreviewed).
    [InlineData("Matsu-Tribe Decoy", "Creature — Snake Warrior",
        "{2}{G}: Target creature blocks this creature this turn if able.\nWhenever this creature deals combat "
        + "damage to a creature, tap that creature and it doesn't untap during its controller's next untap "
        + "step.")]
    public void Classify_TheNovember12Readings_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-11-24, Pacify by hand: Labyrinth of Skophos (remove an attacking
    // or blocking creature from combat), One with the Stars (the Aura leaves an
    // enchantment), Threnody Singer (flash and a variable -X/-0, which overturns
    // P1 of 2026-11-12 for a card with flash). Yuriko, Hope from the Shadows,
    // unreviewed, is reached.
    [InlineData("Labyrinth of Skophos", "Land",
        "{T}: Add {C}.\n{4}, {T}: Remove target attacking or blocking creature from combat.")]
    [InlineData("One with the Stars", "Enchantment — Aura",
        "Enchant creature or enchantment\nEnchanted permanent is an enchantment and loses all other card "
        + "types. (It still has its abilities, but it's no longer a creature.)")]
    [InlineData("Threnody Singer", "Creature — Siren",
        "Flash\nFlying\nWhen this creature enters, target creature an opponent controls gets -X/-0 until end of "
        + "turn, where X is your devotion to blue. (Each {U} in the mana costs of permanents you control counts "
        + "toward your devotion to blue.)")]
    [InlineData("Yuriko, Hope from the Shadows", "Legendary Creature — Human Ninja",
        "Flash\nWhen Yuriko enters, choose one —\n• Target creature gets -X/-0 until end of turn, where X is "
        + "the number of cards in your graveyard.\n• Surveil 2. (Look at the top two cards of your library, then "
        + "put any number of them into your graveyard and the rest on top of your library in any order.)")]
    // Ruled 2026-11-25 (Solo Spectral Grasp): an Aura with no pump in front,
    // 'Enchanted creature can't attack you or planeswalkers you control.', the
    // twin of Fealty to the Realm.
    [InlineData("Spectral Grasp", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature can't attack you or planeswalkers you control.\nEnchanted "
        + "creature can't block creatures you control.")]
    public void Classify_TheNovember24Rulings_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-11-24, not Pacify: Gadrak's can't attack unless is its own price,
    // Blessed Sanctuary's prevention covers you and your creatures, and Escaped
    // Experiment's -X/-0 is an attack trigger with no flash.
    [InlineData("Gadrak, the Crown-Scourge", "Legendary Creature — Dragon",
        "Flying\nGadrak can't attack unless you control four or more artifacts.\nAt the beginning of your end "
        + "step, create a Treasure token for each nontoken creature that died this turn. (It's an artifact with "
        + "\"{T}, Sacrifice this token: Add one mana of any color.\")")]
    [InlineData("Blessed Sanctuary", "Enchantment",
        "Prevent all noncombat damage that would be dealt to you and creatures you control.\nWhenever a "
        + "nontoken creature you control enters, create a 2/2 white Unicorn creature token.")]
    [InlineData("Escaped Experiment", "Artifact Creature — Phyrexian Beast",
        "Whenever this creature attacks, target creature an opponent controls gets -X/-0 until end of turn, "
        + "where X is the number of artifacts you control.")]
    // The same answer leaves the group form out: Sandwurm Convergence's flyers
    // that can't attack you stay Tokens alone (2026-11-25).
    [InlineData("Sandwurm Convergence", "Enchantment",
        "Creatures with flying can't attack you or planeswalkers you control.\nAt the beginning of your end "
        + "step, create a 5/5 green Wurm creature token.")]
    public void Classify_TheNovember24Rulings_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // The Pacify definition of 2026-11-24 ('Neutralizzata, non tolta'): a creature
    // of somebody else's stops mattering without leaving for good. A bare tap
    // on a cast trigger is instant speed (Devoted Grafkeeper); an Aura making
    // it a noncreature Clue or Treasure (In Too Deep); an Aura that can also
    // exile it is Removal and Pacify (Utter Insignificance); a tax that lasts,
    // with planeswalkers (Sivitri, Nils); a stun bought with your own sacrifice
    // (Vengeful Villagers); target permanent phased out (Unite the Coalition);
    // a flicker of any creature at instant speed (Swift Spiral, Parting Gust,
    // Astral Drift's cycling trigger); a base 0-2 for the turn at instant speed
    // (Obscura Confluence, Turn to Frog).
    [InlineData("Devoted Grafkeeper // Departed Soulkeeper", "Creature — Human Peasant // Creature — Spirit",
        "When this creature enters, mill two cards.\nWhenever you cast a spell from your graveyard, tap target "
        + "creature you don't control.\nDisturb {1}{W}{U} (You may cast this card from your graveyard "
        + "transformed for its disturb cost.)\nFlying\nThis creature can block only creatures with flying.\nIf "
        + "Departed Soulkeeper would be put into a graveyard from anywhere, exile it instead.")]
    [InlineData("In Too Deep", "Enchantment — Aura",
        "Split second (As long as this spell is on the stack, players can't cast spells or activate abilities "
        + "that aren't mana abilities.)\nEnchant creature, planeswalker, or Clue\nEnchanted permanent is a "
        + "colorless Clue artifact with \"{2}, Sacrifice this artifact: Draw a card\" and loses all other "
        + "abilities. (It's no longer a creature or planeswalker.)")]
    [InlineData("Utter Insignificance", "Enchantment — Aura",
        "Flash\nEnchant creature\nEnchanted creature loses all abilities and has base power and toughness "
        + "1/1.\n{2}{C}: Exile enchanted creature.")]
    [InlineData("Sivitri, Dragon Master", "Legendary Planeswalker — Sivitri",
        "+1: Until your next turn, creatures can't attack you or planeswalkers you control unless their "
        + "controller pays 2 life for each of those creatures.\n−3: Search your library for a Dragon card, "
        + "reveal it, put it into your hand, then shuffle.\n−7: Destroy all non-Dragon creatures.\nSivitri, "
        + "Dragon Master can be your commander.")]
    [InlineData("Nils, Discipline Enforcer", "Legendary Creature — Human Cleric",
        "At the beginning of your end step, for each player, put a +1/+1 counter on up to one target creature "
        + "that player controls.\nEach creature with one or more counters on it can't attack you or "
        + "planeswalkers you control unless its controller pays {X}, where X is the number of counters on that "
        + "creature.")]
    [InlineData("Vengeful Villagers", "Creature — Human Citizen",
        "Whenever this creature attacks, choose target creature an opponent controls. Tap it, then you may "
        + "sacrifice an artifact or creature. If you do, put a stun counter on the chosen creature. (If a "
        + "permanent with a stun counter would become untapped, remove one from it instead.)")]
    [InlineData("Unite the Coalition", "Instant",
        "Choose five. You may choose the same mode more than once.\n• Target permanent phases out.\n• Target "
        + "player draws a card.\n• Exile target player's graveyard.\n• Unite the Coalition deals 2 damage to any "
        + "target.\n• Destroy target artifact or enchantment.")]
    [InlineData("Twining Twins // Swift Spiral", "Creature — Faerie Wizard // Instant — Adventure",
        "Flying, vigilance, ward {1}\nExile target nontoken creature. Return it to the battlefield under its "
        + "owner's control at the beginning of the next end step.")]
    [InlineData("Parting Gust", "Instant",
        "Gift a tapped Fish (You may promise an opponent a gift as you cast this spell. If you do, they "
        + "create a tapped 1/1 blue Fish creature token before its other effects.)\nExile target nontoken "
        + "creature. If the gift wasn't promised, return that card to the battlefield under its owner's control "
        + "with a +1/+1 counter on it at the beginning of the next end step.")]
    [InlineData("Astral Drift", "Enchantment",
        "Whenever you cycle this card or cycle another card while this enchantment is on the battlefield, you "
        + "may exile target creature. If you do, return that card to the battlefield under its owner's control "
        + "at the beginning of the next end step.\nCycling {2}{W} ({2}{W}, Discard this card: Draw a card.)")]
    [InlineData("Obscura Confluence", "Instant",
        "Choose three. You may choose the same mode more than once.\n• Until end of turn, target creature "
        + "loses all abilities and has base power and toughness 1/1.\n• Target creature connives. (Draw a card, "
        + "then discard a card. If you discarded a nonland card, put a +1/+1 counter on that creature.)\n• "
        + "Target player returns a creature card from their graveyard to their hand.")]
    [InlineData("Turn to Frog", "Instant",
        "Until end of turn, target creature loses all abilities and becomes a blue Frog with base power and "
        + "toughness 1/1.")]
    // Written 'target creature has base power and toughness 1/1 until end of
    // turn' on an instant (Diminish, unreviewed).
    [InlineData("Diminish", "Instant",
        "Target creature has base power and toughness 1/1 until end of turn.")]
    public void Classify_TheNovember24Definition_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // What the 2026-11-24 definition leaves out. The flicker at sorcery speed:
    // a creature's own enter trigger without flash (Flickerwisp), a sorcery
    // (Voidwalk), an enchantment of yours entering (Skybind, as Rimefur Reindeer's
    // tap); on the card's own attack (Phelia) or as it becomes tapped (Mistmeadow
    // Vanisher, 'Fuori, come Phelia'). A base 0-2 on its own attack trigger
    // (Warkite Marauder) or on a trigger without flash (Storvald), and the card's
    // own shape (Skinshifter). The planeswalker clause without a tax, measured and
    // rejected at 0 of 5 reviewed (Vow of Torment).
    [InlineData("Flickerwisp", "Creature — Elemental",
        "Flying\nWhen this creature enters, exile another target permanent. Return that card to the "
        + "battlefield under its owner's control at the beginning of the next end step.")]
    [InlineData("Voidwalk", "Sorcery",
        "Exile target creature. Return it to the battlefield under its owner's control at the beginning of "
        + "the next end step.\nCipher (Then you may exile this spell card encoded on a creature you control. "
        + "Whenever that creature deals combat damage to a player, its controller may cast a copy of the "
        + "encoded card without paying its mana cost.)")]
    [InlineData("Skybind", "Enchantment",
        "Constellation — Whenever this enchantment or another enchantment you control enters, exile target "
        + "nonenchantment permanent. Return that card to the battlefield under its owner's control at the "
        + "beginning of the next end step.")]
    [InlineData("Phelia, Exuberant Shepherd", "Legendary Creature — Dog",
        "Flash\nWhenever Phelia attacks, exile up to one other target nonland permanent. At the beginning of "
        + "the next end step, return that card to the battlefield under its owner's control. If it entered "
        + "under your control, put a +1/+1 counter on Phelia.")]
    [InlineData("Mistmeadow Vanisher", "Creature — Kithkin Wizard",
        "Whenever this creature becomes tapped, exile up to one target nonland, nontoken permanent. Return "
        + "that card to the battlefield under its owner's control at the beginning of the next end step.")]
    [InlineData("Warkite Marauder", "Creature — Human Pirate",
        "Flying\nWhenever this creature attacks, target creature defending player controls loses all abilities "
        + "and has base power and toughness 0/1 until end of turn.")]
    [InlineData("Storvald, Frost Giant Jarl", "Legendary Creature — Giant",
        "Ward {3}\nOther creatures you control have ward {3}.\nWhenever Storvald enters or attacks, choose one "
        + "or both —\n• Target creature has base power and toughness 7/7 until end of turn.\n• Target creature "
        + "has base power and toughness 1/1 until end of turn.")]
    [InlineData("Skinshifter", "Creature — Human Shaman",
        "{G}: Choose one. Activate only once each turn.\n• Until end of turn, this creature becomes a Rhino "
        + "with base power and toughness 4/4 and gains trample.\n• Until end of turn, this creature becomes a "
        + "Bird with base power and toughness 2/2 and gains flying.\n• Until end of turn, this creature becomes "
        + "a Plant with base power and toughness 0/8.")]
    [InlineData("Vow of Torment", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets +2/+2, has menace, and can't attack you or planeswalkers "
        + "you control. (It can't be blocked except by two or more creatures.)")]
    public void Classify_TheNovember24Definition_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-11-28 on Zhalfirin Decoy ("Le creature entrano per la maggior
    // parte dei casi a velocità sorcery quindi non funzionano come Pacify"): a
    // bare tap that in practice comes only on your turn clears a blocker, like
    // the attack trigger. Its activation condition (a creature of yours entered
    // this turn), a creature of yours entering as the trigger (Court Street
    // Denizen, Binding Mummy's Zombie), your own upkeep (Harrier Griffin), and an
    // artifact of yours entering ("Fuori, come gli altri": Lumengrid Sentinel).
    [InlineData("Zhalfirin Decoy", "Creature — Human Soldier",
        "{T}: Tap target creature. Activate only if you had a creature enter the battlefield under your "
        + "control this turn.")]
    [InlineData("Court Street Denizen", "Creature — Human Soldier",
        "Whenever another white creature you control enters, tap target creature an opponent controls.")]
    [InlineData("Binding Mummy", "Creature — Zombie",
        "Whenever another Zombie you control enters, you may tap target artifact or creature.")]
    [InlineData("Harrier Griffin", "Creature — Griffin",
        "Flying\nAt the beginning of your upkeep, tap target creature.")]
    [InlineData("Lumengrid Sentinel", "Creature — Human Wizard",
        "Flying\nWhenever an artifact you control enters, you may tap target permanent.")]
    public void Classify_TheNovember28Ruling_ATapOnlyOnYourTurn_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-28: "can't become untapped" is the "doesn't untap" lock
    // (Frozen in Ice, Pacify by hand; the Auras that keep a creature tapped are
    // 26 of 28 tagged). Blossombind, unreviewed, is the one card it adds.
    [InlineData("Frozen in Ice", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, tap enchanted creature.\nEnchanted creature loses all "
        + "abilities and can't become untapped.")]
    [InlineData("Blossombind", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, tap enchanted creature.\nEnchanted creature can't become "
        + "untapped and can't have counters put on it.")]
    public void Classify_TheNovember28Reading_CantBecomeUntapped_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-12: a creature only an opponent controls phased out saves
    // nothing of yours (Divine Smite; Sapphire Charm handed back).
    [InlineData("Divine Smite", "Instant",
        "Target creature or planeswalker an opponent controls phases out. If that permanent is black, exile "
        + "it instead. (If it phases out, treat it and anything attached to it as though they don't exist until "
        + "its controller's next turn.)")]
    [InlineData("Sapphire Charm", "Instant",
        "Choose one —\n• Target player draws a card at the beginning of the next turn's upkeep.\n• Target "
        + "creature gains flying until end of turn.\n• Target creature an opponent controls phases out. (While "
        + "it's phased out, it's treated as though it doesn't exist. It phases in before its controller untaps "
        + "during their next untap step.)")]
    public void Classify_TheNovember12Readings_AnOpponentsCreaturePhasedOut_IsNotProtection(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Protection));
    }

    [Theory]
    // Read 2026-12-06, Pacify by hand and never proposed: a target creature that
    // can't attack this turn (Change of Heart, an instant), an Aura that sends its
    // creature home after every attack (Contempt), a target creature that becomes
    // an enchantment and loses all abilities (Soul Sculptor, One with the Stars
    // from an activation), and a mass tap of permanents at instant speed
    // (Turnabout). Breath of the Sleepless casts its creature during an opponent's
    // turn and keeps the tag the Onslaught ruling takes away.
    [InlineData("Change of Heart", "Instant",
        "Buyback {3} (You may pay an additional {3} as you cast this spell. If you do, put this card into "
        + "your hand as it resolves.)\nTarget creature can't attack this turn.")]
    [InlineData("Contempt", "Enchantment — Aura",
        "Enchant creature\nWhen enchanted creature attacks, return it and this Aura to their owners' hands at "
        + "end of combat.")]
    [InlineData("Soul Sculptor", "Creature — Human",
        "{1}{W}, {T}: Target creature becomes an enchantment and loses all abilities until a player casts a "
        + "creature spell.")]
    [InlineData("Turnabout", "Instant",
        "Choose artifact, creature, or land. Tap all untapped permanents of the chosen type target player "
        + "controls, or untap all tapped permanents of that type that player controls.")]
    [InlineData("Breath of the Sleepless", "Enchantment",
        "You may cast Spirit spells as though they had flash.\nWhenever you cast a creature spell during an "
        + "opponent's turn, tap up to one target creature.")]
    public void Classify_TheDecember6Readings_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-12-06, untagged by hand and proposed until then: a tap of up to
    // two on the card's own attack (Cho-Arrim Bruiser), a 'can't attack or block
    // IF' about the card itself (Wirecat), damage prevented from a target instant
    // or sorcery SPELL (Hidden Retreat, Protection alone), and a tap on a creature
    // spell you cast, ruled 'Nessun Pacify' (Onslaught: a creature is cast at
    // sorcery speed). Mercenaries prevents its own damage to you and stays out of
    // the source-first prevention.
    [InlineData("Cho-Arrim Bruiser", "Creature — Ogre Rebel",
        "Whenever this creature attacks, you may tap up to two target creatures.")]
    [InlineData("Wirecat", "Artifact Creature — Cat",
        "This creature can't attack or block if an enchantment is on the battlefield.")]
    [InlineData("Hidden Retreat", "Enchantment",
        "Put a card from your hand on top of your library: Prevent all damage that would be dealt by target "
        + "instant or sorcery spell this turn.")]
    [InlineData("Onslaught", "Enchantment",
        "Whenever you cast a creature spell, tap target creature.")]
    [InlineData("Mercenaries", "Creature — Human Mercenary",
        "{3}: The next time this creature would deal damage to you this turn, prevent that damage. Any player "
        + "may activate this ability.")]
    public void Classify_TheDecember6Readings_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-12-06 ('Regole scritte'): the source-first prevention to you
    // alone, on a permanent that repeats it, is Pacify and not Protection. Rune of
    // Protection and Cho-Arrim Alchemist named; Forcefield's unblocked creature of
    // your choice, handed back, is reached.
    [InlineData("Rune of Protection: Red", "Enchantment",
        "{W}: The next time a red source of your choice would deal damage to you this turn, prevent that "
        + "damage.\nCycling {2} ({2}, Discard this card: Draw a card.)")]
    [InlineData("Cho-Arrim Alchemist", "Creature — Human Spellshaper",
        "{1}{W}{W}, {T}, Discard a card: The next time a source of your choice would deal damage to you this "
        + "turn, prevent that damage. You gain life equal to the damage prevented this way.")]
    [InlineData("Forcefield", "Artifact",
        "{1}: The next time an unblocked creature of your choice would deal combat damage to you this turn, "
        + "prevent all but 1 of that damage.")]
    // Moved here from Classify_PreventingDamageForSomebodyElse_IsProtection on
    // 2026-12-06, the ruling it pinned overturned; handed back +Pacify the next
    // day.
    [InlineData("Circle of Protection: Red", "Enchantment",
        "{1}: The next time a red source of your choice would deal damage to you this turn, prevent that "
        + "damage.")]
    public void Classify_TheDecember6Ruling_ASourceFirstPreventionToYou_IsPacifyAndNotProtection(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Pacify));
        Assert.False(result.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // The same ruling: cast once from a spell it is a Fog with no tag, and Reverse
    // Damage loses its Protection. Invulnerability was pinned here too until
    // 2026-12-12, when its Buyback made it a prevention that repeats and the human
    // tagged it Pacify (moved to Classify_TheDecember12Readings_ARepeatingLock_IsPacify).
    [InlineData("Reverse Damage", "Instant",
        "The next time a source of your choice would deal damage to you this turn, prevent that damage. You "
        + "gain life equal to the damage prevented this way.")]
    public void Classify_TheDecember6Ruling_ASourceFirstPreventionToYouCastOnce_IsNeither(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(result.HasFlag(CardEffect.Pacify));
        Assert.False(result.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // Read 2026-12-12, each Pacify by hand (12-09/10) and never proposed:
    // Invulnerability's Buyback makes its prevention to you a lock that repeats
    // (the Fog of 2026-10-13 is cast once), Web of Inertia's per-turn "creatures
    // they control can't attack you this turn", and Whipgrass Entangler's "target
    // creature gains 'This creature can't attack or block unless its controller
    // pays'", where the quoted this creature is the victim.
    [InlineData("Invulnerability", "Instant",
        "Buyback {3} (You may pay an additional {3} as you cast this spell. If you do, put this card into "
        + "your hand as it resolves.)\nThe next time a source of your choice would deal damage to you this turn, "
        + "prevent that damage.")]
    [InlineData("Web of Inertia", "Enchantment",
        "At the beginning of combat on each opponent's turn, that player may exile a card from their "
        + "graveyard. If the player doesn't, creatures they control can't attack you this turn.")]
    [InlineData("Whipgrass Entangler", "Creature — Human Cleric",
        "{1}{W}: Until end of turn, target creature gains \"This creature can't attack or block unless its "
        + "controller pays {1} for each Cleric on the battlefield.\"")]
    public void Classify_TheDecember12Readings_ARepeatingLock_IsPacify(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Pacify));
        Assert.False(result.HasFlag(CardEffect.Protection));
    }

    [Theory]
    // Vetoes of 2026-12-12, each untagged by hand: Elite Interceptor's twiddle is
    // the text of its prepared Sorcery half (a stop at sorcery speed; the tap-or-
    // untap family is 5 tagged of 6 reviewed), and Angel's Trumpet taps at the end
    // step the creatures that did not attack, a penalty and no lock (Burn alone;
    // Pacify removed on 12-09).
    [InlineData("Elite Interceptor // Rejoinder", "Creature — Human Wizard // Sorcery",
        "This creature enters prepared. (While it's prepared, you may cast a copy of its spell. Doing so "
        + "unprepares it.)\nYou may tap or untap target creature.\nDraw a card.")]
    [InlineData("Angel's Trumpet", "Artifact",
        "All creatures have vigilance.\nAt the beginning of each player's end step, tap all untapped creatures "
        + "that player controls that didn't attack this turn. This artifact deals damage to the player equal to "
        + "the number of creatures tapped this way.")]
    public void Classify_TheDecember12Vetoes_ASorceryTwiddleAndAnEndStepTap_AreNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-12-12: Orim's Chant's kicker (creatures can't attack this turn)
    // is no Pacify, like Festival's one-shot mass form (Pacify.md, 2026-12-06).
    // The code never proposed it.
    [InlineData("Orim's Chant", "Instant",
        "Kicker {W} (You may pay an additional {W} as you cast this spell.)\nTarget player can't cast spells "
        + "this turn. If this spell was kicked, creatures can't attack this turn.")]
    [InlineData("Festival", "Instant",
        "Cast this spell only during an opponent's upkeep.\nCreatures can't attack this turn.")]
    public void Classify_TheDecember12Answer_AKickedMassCantAttack_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled and read 2026-12-20: every creature of theirs at -4/-0 on an instant
    // (Hysterical Blindness); a permanent phased out for as long as you control a
    // Saga, beside its RemovePermanent (The Phasing of Zhalfir); an activation's
    // -X/+X (Belbe's Armor); a tap of one or two target creatures at instant speed
    // (Gaze in Wonder, Amazing Acrobatics).
    [InlineData("Hysterical Blindness", "Instant",
        "Creatures your opponents control get -4/-0 until end of turn.")]
    [InlineData("The Phasing of Zhalfir", "Enchantment — Saga",
        "Read ahead (Choose a chapter and start with that many lore counters. Add one after your draw step. "
        + "Skipped chapters don't trigger. Sacrifice after III.)\nI, II — Another target nonland permanent "
        + "phases out. It can't phase in for as long as you control this Saga.\nIII — Destroy all creatures. For "
        + "each creature destroyed this way, its controller creates a 2/2 black Phyrexian creature token.")]
    [InlineData("Belbe's Armor", "Artifact",
        "{X}, {T}: Target creature gets -X/+X until end of turn.")]
    [InlineData("Velvetwing Butterflies // Gaze in Wonder", "Creature — Insect // Instant — Adventure",
        "Flying\nTap one or two target creatures. (Then exile this card. You may cast the creature later from "
        + "exile.)")]
    [InlineData("Amazing Acrobatics", "Instant",
        "Choose one or both —\n• Counter target spell.\n• Tap one or two target creatures.")]
    public void Classify_TheDecember20Rulings_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled and read 2026-12-20: a mass -3/-0 on an instant is still a trick
    // (Bewildering Blizzard), and Sea Hag's -4/-0 comes from an enters trigger; a
    // twiddle on a plain sorcery is a stop at sorcery speed (Hidden Strings), and
    // so is a tap of one or two on a sorcery (Broken Dam); creatures you control
    // with base power 0 filter your own (Primo, the Unbounded).
    [InlineData("Bewildering Blizzard", "Instant",
        "Draw three cards. Creatures your opponents control get -3/-0 until end of turn.")]
    [InlineData("Sea Hag // Aquatic Ingress", "Creature — Hag // Instant — Adventure",
        "When this creature enters, creatures your opponents control get -4/-0 until end of turn.\nUp to two "
        + "target creatures each get +1/+0 until end of turn and can't be blocked this turn. (Then exile this "
        + "card. You may cast the creature later from exile.)")]
    [InlineData("Hidden Strings", "Sorcery",
        "You may tap or untap target permanent, then you may tap or untap another target permanent.\nCipher "
        + "(Then you may exile this spell card encoded on a creature you control. Whenever that creature deals "
        + "combat damage to a player, its controller may cast a copy of the encoded card without paying its "
        + "mana cost.)")]
    [InlineData("Broken Dam", "Sorcery",
        "Tap one or two target creatures without horsemanship.")]
    [InlineData("Primo, the Unbounded", "Legendary Creature — Fractal Wolf",
        "Trample\nPrimo enters with twice X +1/+1 counters on it.\nWhenever one or more creatures you control "
        + "with base power 0 deal combat damage to a player, create a 0/0 green and blue Fractal creature "
        + "token. Put a number of +1/+1 counters on it equal to the damage dealt.")]
    public void Classify_TheDecember20Rulings_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // One land tapped and kept tapped is mana denial, whatever creature the line
    // names beside it.
    [InlineData("Stensia Innkeeper", "Creature — Vampire",
        "When this creature enters, tap target land an opponent controls. That land doesn't untap during its "
        + "controller's next untap step.")]
    [InlineData("Mana Skimmer", "Creature — Leech",
        "Flying\nWhenever this creature deals damage to a player, tap target land that player controls. That "
        + "land doesn't untap during its controller's next untap step.")]
    [InlineData("Chandra's Revolution", "Sorcery",
        "Chandra's Revolution deals 4 damage to target creature. Tap target land. That land doesn't untap "
        + "during its controller's next untap step.")]
    public void Classify_TheDecember24Ruling_ALandTappedAndKeptTapped_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Your own tribe tapped as a cost, a loyalty ability, a twiddle on the attack.
    [InlineData("Master of the Wild Hunt", "Creature — Human Shaman",
        "At the beginning of your upkeep, create a 2/2 green Wolf creature token.\n{T}: Tap all untapped Wolf "
        + "creatures you control. Each Wolf tapped this way deals damage equal to its power to target creature. "
        + "That creature deals damage equal to its power divided as its controller chooses among any number of "
        + "those Wolves.")]
    [InlineData("Ral Zarek", "Legendary Planeswalker — Ral",
        "+1: Tap target permanent, then untap another target permanent.\n−2: Ral Zarek deals 3 damage to any "
        + "target.\n−7: Flip five coins. Take an extra turn after this one for each coin that comes up heads.")]
    [InlineData("Curse of Inertia", "Enchantment — Aura Curse",
        "Enchant player\nWhenever a player attacks enchanted player with one or more creatures, that attacking "
        + "player may tap or untap target permanent of their choice.")]
    [InlineData("Ghostly Touch", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has \"Whenever this creature attacks, you may tap or untap target "
        + "permanent.\"")]
    public void Classify_ATapThatStopsNoAttacker_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A creature that does not untap is stopped at any speed.
    [InlineData("Dovin, Architect of Law", "Legendary Planeswalker — Dovin",
        "+1: You gain 2 life and draw a card.\n−1: Tap target creature. It doesn't untap during its "
        + "controller's next untap step.\n−9: Tap all permanents target opponent controls. That player skips "
        + "their next untap step.")]
    public void Classify_ALoyaltyTapWithALock_IsPacify(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Fact]
    // Both locks are on the card itself: it does not untap, and it cannot attack without a Mountain.
    public void Classify_ACreatureThatRestrainsOnlyItself_IsNotPacify()
    {
        CardEffect result = EffectClassifier.Classify(MakeCard("Goblin Rock Sled", "Creature — Goblin",
            "Trample\nThis creature doesn't untap during your untap step if it attacked during your last turn.\nThis creature "
            + "can't attack unless defending player controls a Mountain."));

        Assert.False(result.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // The tap names its victim as the creature just damaged, and an activation
    // comes at instant speed.
    [InlineData("Stun Sniper", "Creature — Human Archer",
        "{1}, {T}: This creature deals 1 damage to target creature. Tap that creature.")]
    public void Classify_TheCreatureItShootsTapped_IsPacify(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A legend whose name has no comma calls itself by its first word, and the
    // restriction is the price of its own body.
    [InlineData("Kefnet the Mindful", "Legendary Creature — God",
        "Flying, indestructible\nKefnet can't attack or block unless you have seven or more cards in "
        + "hand.\n{3}{U}: Draw a card, then you may return a land you control to its owner's hand.")]
    [InlineData("Rhonas the Indomitable", "Legendary Creature — God",
        "Deathtouch, indestructible\nRhonas can't attack or block unless you control another creature with "
        + "power 4 or greater.\n{2}{G}: Another target creature gets +2/+0 and gains trample until end of turn.")]
    [InlineData("Hazoret the Fervent", "Legendary Creature — God",
        "Indestructible, haste\nHazoret can't attack or block unless you have one or fewer cards in "
        + "hand.\n{2}{R}, Discard a card: Hazoret deals 2 damage to each opponent.")]
    public void Classify_ALegendWithNoCommaThatRestrainsOnlyItself_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // A historic spell is hardly ever an instant, and combat damage of yours is
    // dealt on your own turn: the tap stops no attacker.
    [InlineData("D'Avenant Trapper", "Creature — Human Archer",
        "Whenever you cast a historic spell, tap target creature an opponent controls. (Artifacts, "
        + "legendaries, and Sagas are historic.)")]
    [InlineData("Derevi, Empyrial Tactician", "Legendary Creature — Bird Wizard",
        "Flying\nWhen Derevi enters and whenever a creature you control deals combat damage to a player, you "
        + "may tap or untap target permanent.\n{1}{G}{W}{U}: Put Derevi onto the battlefield from the command "
        + "zone.")]
    public void Classify_ATapOnYourOwnTurn_IsNotPacify(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Pacify));
    }
}
