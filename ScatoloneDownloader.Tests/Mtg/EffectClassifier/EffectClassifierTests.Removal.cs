using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Tests.Mtg;

public sealed partial class EffectClassifierTests
{
    [Theory]
    // ONE creature each is an edict, ruled Removal on 2026-09-27 ("un singolo
    // sacrifice lo mettiamo removal"); the hand tags had split three to two.
    // OVERTURNS Classify_ASymmetricEdict_IsNotRemoval, which pinned Abyssal
    // Gatekeeper as NOT Removal on the reading that the edict costs you one too;
    // it was removed the same day and Abyssal Gatekeeper is pinned here instead.
    [InlineData("Abyssal Gatekeeper", "Creature — Horror",
        "When this creature dies, each player sacrifices a creature of their choice.")]
    [InlineData("Accursed Marauder", "Creature — Zombie Warrior",
        "When this creature enters, each player sacrifices a nontoken creature of their choice.")]
    [InlineData("Tariff", "Sorcery",
        "Each player sacrifices the creature they control with the greatest mana value unless they pay that "
        + "creature's mana cost. If two or more creatures a player controls are tied for greatest, that player "
        + "chooses one.")]
    public void Classify_EachPlayerSacrificesOne_IsRemovalNotWipe(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.False(result.HasFlag(CardEffect.Wipe));
    }

    [Fact]
    public void Classify_AnEdictThatExiles_IsRemovalNotWipe()
    {
        // Ruled 2026-09-28: Sothera's edict comes back every time one of yours
        // dies, but it only ever lands on the opponents, so it is Removal.
        CardEffect result = EffectClassifier.Classify(MakeCard("Sothera, the Supervoid", "Legendary Enchantment",
            "Whenever a creature you control dies, each opponent chooses a creature they control and exiles "
            + "it.\nAt the beginning of your end step, if a player controls no creatures, sacrifice Sothera, then "
            + "put a creature card exiled with it onto the battlefield under your control with two additional +1/+1 "
            + "counters on it."));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.False(result.HasFlag(CardEffect.Wipe));
    }

    [Theory]
    // A shrink is an answer — a creature at zero toughness is as dead as a
    // destroyed one, in both vocabularies. Ruled 2026-09-15.
    [InlineData("Locust Spray", "Instant",
        "Target creature gets -1/-1 until end of turn.\nCycling {B} ({B}, Discard this card: Draw a card.)")]
    [InlineData("Grandmother Sengir", "Legendary Creature — Human Wizard",
        "{1}{B}, {T}: Target creature gets -1/-1 until end of turn.")]
    [InlineData("Fevered Convulsions", "Enchantment",
        "{2}{B}{B}: Put a -1/-1 counter on target creature.")]
    public void Classify_AShrink_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The two edges of that reading. Taking the power off leaves the creature
    // standing, which is Pacify's job; and a shrink aimed at everybody is a Wipe.
    [InlineData("Pradesh Gypsies", "Creature — Human Nomad",
        "{1}{G}, {T}: Target creature gets -2/-0 until end of turn.")]
    [InlineData("Dread of Night", "Enchantment", "White creatures get -1/-1.")]
    public void Classify_AShrinkThatKillsNothingOrKillsEverything_IsNotRemoval(
        string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The Removal rules could not cross a comma, so every "destroy target
    // artifact, creature, or land" went unread; nor could they cross the filler
    // in front of "target", so every "exile up to one target creature" O-ring
    // did too. Between them that was 49 of 189 misses.
    [InlineData("Aftershock", "Sorcery", "Destroy target artifact, creature, or land. Aftershock deals 3 damage to you.")]
    [InlineData("Shattered Wings", "Instant", "Destroy target artifact, enchantment, or creature with flying. Surveil 1.")]
    [InlineData("All-Fates Stalker", "Creature — Assassin",
        "When this creature enters, exile up to one target non-Assassin creature until this creature leaves the battlefield.")]
    // Damage sized by a count kills exactly as damage sized by a digit does.
    [InlineData("Cat-Gator", "Creature — Cat Crocodile",
        "Lifelink\nWhen this creature enters, it deals damage equal to the number of Swamps you control to any target.")]
    public void Classify_KillsTheRuleCouldNotRead_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The damage rules could not read a QUALIFIED target: the adjective sits
    // between "target" and "creature", where nothing was allowed to.
    [InlineData("D'Avenant Archer", "Creature — Human Soldier Archer",
        "{T}: This creature deals 1 damage to target attacking or blocking creature.")]
    [InlineData("Femeref Archers", "Creature — Human Archer",
        "{T}: This creature deals 4 damage to target attacking creature with flying.")]
    [InlineData("Cloud of Darkness", "Creature — Elemental",
        "Flying\nParticle Beam — When Cloud of Darkness enters, target creature an opponent controls gets -X/-X until end of turn.")]
    // And the amount is allowed to come after the target.
    [InlineData("Divine Retribution", "Instant",
        "Divine Retribution deals damage to target attacking creature equal to the number of creatures defending player controls.")]
    // A fireball split between several things still kills one of them.
    [InlineData("Fiery Justice", "Sorcery",
        "Fiery Justice deals 5 damage divided as you choose among any number of targets. Target opponent gains 5 life.")]
    [InlineData("Dwarven Catapult", "Sorcery",
        "Dwarven Catapult deals X damage divided evenly, rounded down, among all creatures your opponents control.")]
    // An edict aimed at them, in a wording the single shipped pattern missed.
    [InlineData("Cornered by Black Mages", "Sorcery",
        "Target opponent sacrifices a creature of their choice.\nCreate a 0/1 black Wizard creature token.")]
    public void Classify_KillsTheDamageRulesCouldNotRead_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // NONCREATURE ends in "creature", so these read as kills. The same bug the
    // tap/untap pair had, found the same way.
    [InlineData("Gorilla Shaman", "Creature — Ape",
        "{X}{X}{1}: Destroy target noncreature artifact with mana value X.")]
    [InlineData("Joven", "Legendary Creature — Human Rogue",
        "{R}{R}{R}, {T}: Destroy target noncreature artifact.")]
    // And an answer that can only ever touch what is already blocking the card
    // is a combat trick, not removal — the reading Wipe already had.
    [InlineData("Knight of Dusk", "Creature — Human Knight",
        "{B}{B}: Destroy target creature blocking this creature.")]
    [InlineData("Flowstone Salamander", "Creature — Elemental Lizard",
        "{R}: This creature deals 1 damage to target creature blocking it.")]
    public void Classify_NoncreatureAndCombatTricks_AreNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Two families the wider reading has to keep out. A blink returns the card,
    // so it answers nothing; a card already in a graveyard is already dead.
    [InlineData("Explosive Getaway", "Instant",
        "Exile up to one target artifact or creature. Return it to the battlefield under its owner's control at the beginning of the next end step.")]
    [InlineData("Nyla, Shirshu Sleuth", "Legendary Creature — Elf Detective",
        "When Nyla enters, exile up to one target creature card from your graveyard.")]
    public void Classify_BlinkAndGraveyardHate_AreNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Targeted damage answers a threat, so it is Removal as well as Burn. The
    // scaling ones matter most: "deals X damage" is how the whole pre-modern
    // library writes a kill spell.
    [InlineData("Blaze", "Sorcery", "Blaze deals X damage to any target.")]
    [InlineData("Broadside Barrage", "Instant", "Broadside Barrage deals 5 damage to target creature or planeswalker. Draw a card, then discard a card.")]
    [InlineData("Char", "Instant", "Char deals 4 damage to any target and 2 damage to you.")]
    // Fight is the same act with the damage delegated; an edict never says "target".
    [InlineData("Prey Upon", "Sorcery", "Target creature you control fights target creature you don't control.")]
    [InlineData("Diabolic Edict", "Instant", "Target player sacrifices a creature.")]
    // An edict aimed at DEFENDING PLAYER on every attack, tagged Removal by the
    // human on 2026-09-29.
    [InlineData("Witch-king, Bringer of Ruin", "Legendary Creature — Wraith Noble",
        "Flying\nWhenever Witch-king attacks, defending player sacrifices a creature with the least power "
        + "among creatures they control.")]
    public void Classify_DamageAndItsCousins_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Damage that can only ever hit a creature answers a threat, and answering a
    // threat is Removal. Reading it as Burn too was worth 129 false positives.
    // A variable amount changes nothing: measured, "deals X damage to target
    // creature" is hand-tagged Burn on none of the six reviewed cards that say it.
    [InlineData("Explosive Shot", "Instant", "Explosive Shot deals 4 damage to target creature.")]
    [InlineData("Thunder Salvo", "Instant",
        "Thunder Salvo deals X damage to target creature, where X is 2 plus the number of other spells you've cast this turn.")]
    // A player named only as the controller of the creature hit is no face: the
    // human took Burn off Lothlórien Blade on 2026-09-29.
    [InlineData("Lothlórien Blade", "Artifact — Equipment",
        "Whenever equipped creature attacks, it deals damage equal to its power to target creature defending "
        + "player controls.\nEquip Elf {2}\nEquip {5}")]
    public void Classify_DamageAtACreature_IsRemovalNotBurn(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.False(result.HasFlag(CardEffect.Burn));
    }

    [Fact]
    // A SPELL that only sets up damage on your next casts removes nothing by
    // itself (Season of the Bold, 2026-10-13: "deve aggiungere un altro effetto").
    public void Classify_ASpellDamagingOnYourNextCasts_IsNotRemoval()
    {
        CardEffect result = EffectClassifier.Classify(MakeCard("Season of the Bold", "Sorcery",
            "Choose up to five {P} worth of modes. You may choose the same mode more than once.\n{P} — Create a "
            + "tapped Treasure token.\n{P}{P} — Exile the top two cards of your library. Until the end of your next "
            + "turn, you may play them.\n{P}{P}{P} — Until the end of your next turn, whenever you cast a spell, "
            + "Season of the Bold deals 2 damage to up to one target creature."));

        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Attempted Murder's two -1/-1 counters per even result on the creature chosen
    // first, Removal by hand (2026-10-27).
    [InlineData("Attempted Murder", "Sorcery",
        "Choose target creature. Roll X six-sided dice. For each even result, put two -1/-1 counters on that "
        + "creature. For each odd result, create a 1/2 blue Bird creature token with flying named Storm Crow.")]
    public void Classify_ACreatureChosenThenShrunkByADieRoll_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal, widened 2026-09-19. "Equal to" is how the game writes a creature
    // hitting another creature, and the rule read one word order, one length of
    // filler and four destinations.
    [InlineData("Repentance", "Instant", "Target creature deals damage to itself equal to its power.")]
    [InlineData("Allies at Last", "Sorcery",
        "Affinity for Allies (This spell costs {1} less to cast for each Ally you control.)\n"
        + "Up to two target creatures you control each deal damage equal to their power to target "
        + "creature an opponent controls.")]
    [InlineData("Betrayal at the Vault", "Sorcery",
        "Target creature you control deals damage equal to its power to each of two other target creatures.")]
    [InlineData("Slash of Light", "Instant",
        "Slash of Light deals damage equal to the number of creatures you control plus the number of "
        + "Equipment you control to target creature.")]
    // The amount is written as freely as the target.
    [InlineData("Banshee", "Creature — Spirit",
        "{X}, {T}: This creature deals half X damage, rounded down, to any target, and half X damage, "
        + "rounded up, to you.")]
    [InlineData("Firestorm", "Instant",
        "As an additional cost to cast this spell, discard X cards.\n"
        + "Firestorm deals X damage to each of X targets.")]
    // "Destroy UP TO ONE OTHER target creature" is sixteen characters of filler.
    [InlineData("Faller's Faithful", "Creature — Human",
        "When this creature enters, destroy up to one other target creature. If that creature wasn't "
        + "dealt damage this turn, its controller draws two cards.")]
    // An Aura shrinks without ever saying "target", and the counter can land on
    // the victim after one has landed on the card itself.
    [InlineData("Weakness", "Enchantment — Aura", "Enchant creature\nEnchanted creature gets -2/-1.")]
    [InlineData("Immolation", "Enchantment — Aura", "Enchant creature\nEnchanted creature gets +2/-2.")]
    [InlineData("Serrated Biskelion", "Artifact Creature — Construct",
        "{T}: Put a -1/-1 counter on this creature and a -1/-1 counter on target creature.")]
    // ANY toughness malus counts, ruled 2026-09-19 — the size is not the question
    // and neither is what happens to the power.
    [InlineData("Funeral Charm", "Instant",
        "Choose one —\n• Target player discards a card.\n• Target creature gets +2/-1 until end of turn.\n"
        + "• Target creature gains swampwalk until end of turn.")]
    [InlineData("Coils of the Medusa", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets +1/-1.\n"
        + "Sacrifice this Aura: Destroy all non-Wall creatures blocking enchanted creature.")]
    [InlineData("Ironclaw Curse", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature gets -0/-1.\n"
        + "Enchanted creature can't block creatures with power equal to or greater than the enchanted "
        + "creature's toughness.")]
    [InlineData("Contagion", "Instant",
        "You may pay 1 life and exile a black card from your hand rather than pay this spell's mana cost.\n"
        + "Distribute two -2/-1 counters among one or two target creatures.")]
    // A creature that ends up on the BOTTOM of a library is as answered as one
    // that is destroyed.
    [InlineData("The Spot's Portal", "Instant",
        "Put target creature on the bottom of its owner's library. You lose 2 life unless you control "
        + "a Villain.")]
    [InlineData("Dramatic Accusation", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, tap enchanted creature.\n"
        + "Enchanted creature doesn't untap during its controller's untap step.\n"
        + "{U}{U}: Shuffle enchanted creature into its owner's library.")]
    public void Classify_AnswersOneCreature_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Your OWN creature is a blink, an outlet or a way to hide it from a Wrath.
    [InlineData("Cold Storage", "Artifact",
        "{3}: Exile target creature you control.\n"
        + "Sacrifice this artifact: Return each creature card exiled with this artifact to the "
        + "battlefield under your control.")]
    // A creature CARD IN A GRAVEYARD is already dead.
    [InlineData("Eater of the Dead", "Creature — Horror",
        "{0}: If this creature is tapped, exile target creature card from a graveyard and untap this creature.")]
    // An answer that can only touch what it is already fighting is a combat
    // trick, in the active voice as much as the passive.
    [InlineData("Wall of Corpses", "Creature — Wall",
        "Defender (This creature can't attack.)\n"
        + "{B}, Sacrifice this creature: Destroy target creature this creature is blocking.")]
    [InlineData("Elite Javelineer", "Creature — Human Soldier",
        "Whenever this creature blocks, it deals 1 damage to target attacking creature.")]
    // A shrink aimed at YOUR OWN creature is a pump with a price.
    [InlineData("Ashnod's Battle Gear", "Artifact",
        "You may choose not to untap this artifact during your untap step.\n"
        + "{2}, {T}: Target creature you control gets +2/-2 for as long as this artifact remains tapped.")]
    // A fight has to name what it fights: "Fight Crime" is the name of a mode.
    [InlineData("School Daze", "Instant",
        "Choose one —\n• Do Homework — Draw three cards.\n• Fight Crime — Counter target spell. Draw a card.")]
    // A COLOUR-restricted permanent kill is RemovePermanent, not this: the
    // breadth is the point, exactly as it is for Vindicate. Ruled 2026-09-20,
    // reversing the reading of the day before.
    [InlineData("Northern Paladin", "Creature — Human Knight",
        "{W}{W}, {T}: Destroy target black permanent.")]
    // "That creature's CONTROLLER" is a face, not the creature.
    [InlineData("Dingus Staff", "Artifact",
        "Whenever a creature dies, this artifact deals 2 damage to that creature's controller.")]
    // And the TOP of a library hands the card straight back.
    [InlineData("Time Ebb", "Sorcery", "Put target creature on top of its owner's library.")]
    // …but UNLESS defending player sacrifices one is the opponent's choice of a
    // price, not an edict.
    [InlineData("Ogre Marauder", "Creature — Ogre Warrior",
        "Whenever this creature attacks, it gains \"this creature can't be blocked\" until end of turn unless "
        + "defending player sacrifices a creature of their choice.")]
    public void Classify_WhatOnlyReadsLikeAnAnswer_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // A creature SHUFFLED into its owner's library, from a spell or an ability.
    [InlineData("This Is How It Ends", "Instant",
        "Target creature's owner shuffles it into their library, then faces a villainous choice — They lose "
        + "5 life, or they shuffle another creature they own into their library.")]
    [InlineData("Zoyowa's Justice", "Instant",
        "The owner of target artifact or creature with mana value 1 or greater shuffles it into their "
        + "library. Then that player discovers X, where X is its mana value. (They exile cards from the top of "
        + "their library until they exile a nonland card with that mana value or less. They cast it without "
        + "paying its mana cost or put it into their hand. They put the rest on the bottom in a random order.)")]
    [InlineData("Blink", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after IV.)\nI, III — "
        + "Choose target creature. Its owner shuffles it into their library, then investigates. (They create a "
        + "Clue token.)\nII, IV — Create a 2/2 black Alien Angel artifact creature token with first strike, "
        + "vigilance, and \"Whenever an opponent casts a creature spell, this token isn't a creature until end "
        + "of turn.\"")]
    // The edict that EXILES, the one offered as a villainous choice, and the
    // life-or-creature price every player pays.
    [InlineData("Blot Out", "Instant",
        "Target opponent exiles a creature or planeswalker they control with the greatest mana value among "
        + "creatures and planeswalkers they control.")]
    [InlineData("Midnight Crusader Shuttle", "Artifact — Vehicle",
        "Midnight Entity — Whenever this Vehicle attacks, defending player faces a villainous choice — That "
        + "player sacrifices a creature of their choice, or you gain control of a creature of your choice that "
        + "player controls until end of turn. If you gain control of a creature this way, tap it, and it's "
        + "attacking that player.\nCrew 2")]
    [InlineData("Bellowing Mauler", "Creature — Ogre Warrior",
        "At the beginning of your end step, each player loses 4 life unless they sacrifice a nontoken "
        + "creature of their choice.")]
    // A creature that stops being one: a Treasure, a Clue, a face-down 2/2.
    [InlineData("Kitesail Larcenist", "Creature — Human Pirate",
        "Flying, ward {1}\nWhen this creature enters, for each player, choose up to one other target "
        + "artifact or creature that player controls. For as long as this creature remains on the battlefield, "
        + "the chosen permanents become Treasure artifacts with \"{T}, Sacrifice this artifact: Add one mana "
        + "of any color\" and lose all other abilities.")]
    [InlineData("In Too Deep", "Enchantment — Aura",
        "Split second (As long as this spell is on the stack, players can't cast spells or activate "
        + "abilities that aren't mana abilities.)\nEnchant creature, planeswalker, or Clue\nEnchanted "
        + "permanent is a colorless Clue artifact with \"{2}, Sacrifice this artifact: Draw a card\" and loses "
        + "all other abilities. (It's no longer a creature or planeswalker.)")]
    [InlineData("Cyber Conversion", "Instant",
        "Turn target creature face down. It's a 2/2 Cyberman artifact creature.")]
    // Damage whose amount is written any other way.
    [InlineData("Fires of Victory", "Instant",
        "Kicker {2}{U} (You may pay an additional {2}{U} as you cast this spell.)\nIf this spell was kicked, "
        + "draw a card. Fires of Victory deals damage to target creature or planeswalker equal to the number "
        + "of cards in your hand.")]
    [InlineData("Spinning Wheel Kick", "Sorcery",
        "Target creature you control deals damage equal to its power to each of X target creatures and/or "
        + "planeswalkers.")]
    [InlineData("Borborygmos and Fblthp", "Legendary Creature — Cyclops Homunculus",
        "Whenever Borborygmos and Fblthp enters or attacks, draw a card, then you may discard any number of "
        + "land cards. When you discard one or more cards this way, Borborygmos and Fblthp deals twice that "
        + "much damage to target creature.\n{1}{U}: Put Borborygmos and Fblthp into its owner's library third "
        + "from the top.")]
    [InlineData("The Sea Devils", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Create a 2/2 green Alien Salamander creature token with islandwalk. (It can't be blocked as long as "
        + "defending player controls an Island.)\nIII — Until end of turn, whenever a Salamander deals combat "
        + "damage to a player, it deals that much damage to target creature that player controls.")]
    [InlineData("Invasion of Regatha", "Battle — Siege",
        "(As a Siege enters, choose an opponent to protect it. You and others can attack it. When it's "
        + "defeated, exile it, then cast it transformed.)\nWhen this Siege enters, it deals 4 damage to "
        + "another target battle or opponent and 1 damage to up to one target creature.\nProwess (Whenever you "
        + "cast a noncreature spell, this creature gets +1/+1 until end of turn.)\nIf a noncreature source you "
        + "control would deal damage to a creature, battle, or opponent, it deals that much damage plus 2 "
        + "instead.")]
    [InlineData("Chandra, Hope's Beacon", "Legendary Planeswalker — Chandra",
        "Whenever you cast an instant or sorcery spell, copy it. You may choose new targets for the copy. "
        + "This ability triggers only once each turn.\n+2: Add two mana in any combination of colors.\n+1: "
        + "Exile the top five cards of your library. Until the end of your next turn, you may cast an instant "
        + "or sorcery spell from among those exiled cards.\n−X: Chandra deals X damage to each of up to two "
        + "targets.")]
    [InlineData("Jaya's Immolating Inferno", "Legendary Sorcery",
        "(You may cast a legendary sorcery only if you control a legendary creature or planeswalker.)\nJaya's "
        + "Immolating Inferno deals X damage to each of up to three targets.")]
    // A creature that stops being one, continued: a Treasure from a −2, a Food
    // from an Aura (Sugar Coat, In Too Deep's twin).
    [InlineData("Vraska, Betrayal's Sting", "Legendary Planeswalker — Vraska",
        "−2: Target creature becomes a Treasure artifact with \"{T}, Sacrifice this artifact: Add one mana "
        + "of any color\" and loses all other card types and abilities.")]
    [InlineData("Sugar Coat", "Enchantment — Aura",
        "Flash\nEnchant creature or Food\nEnchanted permanent is a colorless Food artifact with \"{2}, {T}, "
        + "Sacrifice this artifact: You gain 3 life\" and loses all other card types and abilities.")]
    // An Aura that can exile what it holds; a phasing that lasts as long as
    // the card does. (The Phasing of Zhalfir, a nonland PERMANENT phased out so,
    // moved on 2026-11-08 to RemovePermanent alone, in that tag's file.)
    [InlineData("Cooped Up", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature can't attack or block.\n{2}{W}: Exile enchanted creature.")]
    [InlineData("Oubliette", "Enchantment",
        "When this enchantment enters, target creature phases out until this enchantment leaves the "
        + "battlefield. Tap that creature as it phases in this way. (Auras and Equipment phase out with it. "
        + "While permanents are phased out, they're treated as though they don't exist.)")]
    // Sentinel: a blink beside DAMAGE of its own keeps the damage's tag.
    [InlineData("Immersturm", "Plane — Valla",
        "Whenever a creature enters, that creature's controller may have it deal damage equal to its power "
        + "to any target of their choice.\nWhenever chaos ensues, exile target creature, then return it to the "
        + "battlefield under its owner's control.")]
    // Sentinel: TWO points from a token that leaves still kill something.
    [InlineData("Weapons Manufacturing", "Enchantment",
        "Whenever a nontoken artifact you control enters, create a colorless artifact token named Munitions "
        + "with \"When this token leaves the battlefield, it deals 2 damage to any target.\"")]
    public void Classify_TheOctoberRemovalGaps_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // A CARD exiled from a graveyard, however long the sentence runs.
    [InlineData("Armored Scrapgorger", "Creature — Phyrexian Beast",
        "This creature gets +3/+0 as long as it has three or more oil counters on it.\n{T}: Add one mana of "
        + "any color.\nWhenever this creature becomes tapped, exile target card from a graveyard and put an "
        + "oil counter on this creature.")]
    [InlineData("Lobelia Sackville-Baggins", "Legendary Creature — Halfling Citizen",
        "Flash\nMenace\nWhen Lobelia enters, exile target creature card from an opponent's graveyard that "
        + "was put there from the battlefield this turn, then create X Treasure tokens, where X is the exiled "
        + "card's power.")]
    // A blink of any creature, and of one you own.
    [InlineData("Twining Twins", "Creature — Faerie Wizard",
        "Flying, vigilance, ward {1}\nExile target nontoken creature. Return it to the battlefield under its "
        + "owner's control at the beginning of the next end step.")]
    [InlineData("Slip On the Ring", "Instant",
        "Exile target creature you own, then return it to the battlefield under your control. The Ring "
        + "tempts you.")]
    [InlineData("Northampton Farm", "Land",
        "{T}: Add {C}.\n{1}, {T}: Exile target creature you own.\n{2}, {T}, Sacrifice this land: Return a "
        + "creature card exiled with this land to the battlefield under your control. Return each other card "
        + "exiled with this land to its owner's hand.")]
    // The Devil's one-point ping is the Devil's.
    [InlineData("Pugnacious Pugilist", "Creature — Ogre Warrior",
        "Whenever this creature attacks, create a tapped and attacking 1/1 red Devil creature token with "
        + "\"When this token dies, it deals 1 damage to any target.\"\nBlitz {3}{R} (If you cast this spell "
        + "for its blitz cost, it gains haste and \"When this creature dies, draw a card.\" Sacrifice it at "
        + "the beginning of the next end step.)")]
    // Sentinels: a phasing held by a TAPPED artifact is a tapper's lock; the
    // price of "a creature, artifact, or land" is not an edict; an Aura that
    // exiles its creature AND ITS AURAS is a blink.
    [InlineData("The Pandorica", "Legendary Artifact",
        "You may choose not to untap The Pandorica during your untap step.\n{1}{W}, {T}: Untap another "
        + "target nonland permanent, then it phases out. It can't phase in for as long as The Pandorica "
        + "remains tapped. When The Pandorica becomes untapped or leaves the battlefield, that permanent "
        + "phases in. Activate only as a sorcery.")]
    [InlineData("Tomb of Annihilation", "Dungeon",
        "Trapped Entry — Each player loses 1 life. (Leads to: Veils of Fear, Oubliette)\nVeils of Fear — "
        + "Each player loses 2 life unless they discard a card. (Leads to: Sandfall Cell)\nSandfall Cell — "
        + "Each player loses 2 life unless they sacrifice a creature, artifact, or land of their choice. "
        + "(Leads to: Cradle of the Death God)\nOubliette — Discard a card and sacrifice a creature, an "
        + "artifact, and a land. (Leads to: Cradle of the Death God)\nCradle of the Death God — Create The "
        + "Atropal, a legendary 4/4 black God Horror creature token with deathtouch.")]
    [InlineData("Flickerform", "Enchantment — Aura",
        "Enchant creature\n{2}{W}{W}: Exile enchanted creature and all Auras attached to it. At the "
        + "beginning of the next end step, return that card to the battlefield under its owner's control. If "
        + "you do, return the other cards exiled this way to the battlefield under their owners' control "
        + "attached to that creature.")]
    public void Classify_TheOctoberRemovalGaps_AreNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The Removal pass of 2026-10-16. PUNISHER: an opponent or each player
    // choosing between a creature and something else is an edict (Fandaniel, Fatal
    // Lore, Bellowing Mauler; Mogis, Tomb Blade, Unnatural Hunger, Demanding
    // Dragon; Pillar Tombs of Aku). Chandra's emblem. A removal ability
    // granted for one turn (Dead Before Sunrise, Vorinclex, Gaze of Pain). Chaos
    // Charm and Reign of Chaos stay on their other clause. The majority
    // outliers the code already proposed, and the twenty readings.
    [InlineData("Fandaniel, Telophoroi Ascian", "Legendary Creature — Elder Wizard",
        "Whenever you cast an instant or sorcery spell, surveil 1.\nAt the beginning of your end step, each "
        + "opponent may sacrifice a nontoken creature of their choice. Each opponent who doesn't loses 2 life "
        + "for each instant and sorcery card in your graveyard.")]
    [InlineData("Fatal Lore", "Sorcery",
        "An opponent chooses one —\n• You draw three cards.\n• You destroy up to two target creatures that "
        + "player controls. They can't be regenerated. That player draws up to three cards.")]
    [InlineData("Mogis, God of Slaughter", "Legendary Enchantment Creature — God",
        "Indestructible\nAs long as your devotion to black and red is less than seven, Mogis isn't a "
        + "creature.\nAt the beginning of each opponent's upkeep, Mogis deals 2 damage to that player unless "
        + "they sacrifice a creature of their choice.")]
    [InlineData("Tomb Blade", "Artifact Creature — Necron",
        "Flying\nWhenever this creature deals combat damage to a player, that player loses life equal to the "
        + "number of creatures they control unless they sacrifice a creature of their choice.\nUnearth {6}{B}{B}")]
    [InlineData("Unnatural Hunger", "Enchantment — Aura",
        "Enchant creature\nAt the beginning of the upkeep of enchanted creature's controller, this Aura deals "
        + "damage equal to that creature's power to that player unless they sacrifice another creature of their "
        + "choice.")]
    [InlineData("Demanding Dragon", "Creature — Dragon",
        "Flying\nWhen this creature enters, it deals 5 damage to target opponent unless that player sacrifices "
        + "a creature of their choice.")]
    [InlineData("Pillar Tombs of Aku", "World Enchantment",
        "At the beginning of each player's upkeep, that player may sacrifice a creature of their choice. If "
        + "that player doesn't, they lose 5 life and you sacrifice this enchantment.")]
    [InlineData("Chaos Charm", "Instant",
        "Choose one —\n• Destroy target Wall.\n• Chaos Charm deals 1 damage to target creature.\n• Target "
        + "creature gains haste until end of turn.")]
    [InlineData("Reign of Chaos", "Sorcery",
        "Choose one —\n• Destroy target Plains and target white creature.\n• Destroy target Island and target "
        + "blue creature.")]
    [InlineData("Chandra, Spark Hunter", "Legendary Planeswalker — Chandra",
        "At the beginning of combat on your turn, choose up to one target Vehicle you control. Until end of "
        + "turn, it becomes an artifact creature and gains haste.\n+2: You may sacrifice an artifact or discard "
        + "a card. If you do, draw a card.\n0: Create a 3/2 colorless Vehicle artifact token with crew 1.\n−7: "
        + "You get an emblem with \"Whenever an artifact you control enters, this emblem deals 3 damage to any "
        + "target.\"")]
    [InlineData("Dead Before Sunrise", "Instant",
        "Until end of turn, outlaw creatures you control get +1/+0 and gain \"{T}: This creature deals damage "
        + "equal to its power to target creature.\" (Assassins, Mercenaries, Pirates, Rogues, and Warlocks are "
        + "outlaws.)")]
    [InlineData("Vorinclex // The Grand Evolution", "Legendary Creature — Phyrexian Praetor // Enchantment — Saga",
        "Reach, trample\nWhen Vorinclex enters, search your library for up to two Forest cards, reveal them, "
        + "put them into your hand, then shuffle.\n{6}{G}{G}: Exile Vorinclex, then return it to the battlefield "
        + "transformed under its owner's control. Activate only as a sorcery.\n(As this Saga enters and after "
        + "your draw step, add a lore counter.)\nI — Mill ten cards. Put up to two creature cards from among the "
        + "milled cards onto the battlefield.\nII — Distribute seven +1/+1 counters among any number of target "
        + "creatures you control.\nIII — Until end of turn, creatures you control gain \"{1}: This creature "
        + "fights target creature you don't control.\" Exile this Saga, then return it to the battlefield (front "
        + "face up).")]
    [InlineData("Gaze of Pain", "Sorcery",
        "Until end of turn, whenever a creature you control attacks and isn't blocked, you may choose to have "
        + "it deal damage equal to its power to a target creature. If you do, it assigns no combat damage this "
        + "turn.")]
    [InlineData("Spider-Man 2099", "Legendary Creature — Spider Human Hero",
        "From the Future — You can't cast Spider-Man 2099 during your first, second, or third turns of the "
        + "game.\nDouble strike, vigilance\nAt the beginning of your end step, if you've played a land or cast a "
        + "spell this turn from anywhere other than your hand, Spider-Man 2099 deals damage equal to his power "
        + "to any target.")]
    [InlineData("Sawblade Skinripper", "Creature — Human Assassin",
        "Menace\n{2}, Sacrifice another creature or enchantment: Put a +1/+1 counter on this creature.\nAt the "
        + "beginning of your end step, if you sacrificed one or more permanents this turn, this creature deals "
        + "that much damage to any target.")]
    [InlineData("Crimson Manticore", "Creature — Manticore",
        "Flying\n{R}, {T}: This creature deals 1 damage to target attacking or blocking creature.")]
    [InlineData("Marjhan", "Creature — Serpent",
        "This creature doesn't untap during your untap step.\n{U}{U}, Sacrifice a creature: Untap this "
        + "creature. Activate only during your upkeep.\nThis creature can't attack unless defending player "
        + "controls an Island.\n{U}{U}: This creature gets -1/-0 until end of turn and deals 1 damage to target "
        + "attacking creature without flying.\nWhen you control no Islands, sacrifice this creature.")]
    [InlineData("Sawback Manticore", "Creature — Manticore",
        "{4}: This creature gains flying until end of turn.\n{1}: This creature deals 2 damage to target "
        + "attacking or blocking creature. Activate only if this creature is attacking or blocking and only "
        + "once each turn.")]
    [InlineData("Gargantuan Gorilla", "Creature — Ape",
        "At the beginning of your upkeep, you may sacrifice a Forest. If you sacrifice a snow Forest this "
        + "way, this creature gains trample until end of turn. If you don't sacrifice a Forest, sacrifice this "
        + "creature and it deals 7 damage to you.\n{T}: This creature deals damage equal to its power to another "
        + "target creature. That creature deals damage equal to its power to this creature.")]
    [InlineData("Papalymo Totolymo", "Legendary Creature — Dwarf Wizard",
        "Whenever you cast a noncreature spell, Papalymo Totolymo deals 1 damage to each opponent and you "
        + "gain 1 life.\n{4}, {T}, Sacrifice Papalymo Totolymo: Each opponent who lost life this turn sacrifices "
        + "a creature with the greatest power among creatures they control.")]
    [InlineData("Case of the Gateway Express", "Enchantment — Case",
        "When this Case enters, choose target creature you don't control. Each creature you control deals 1 "
        + "damage to that creature.\nTo solve — Three or more creatures attacked this turn. (If unsolved, solve "
        + "at the beginning of your end step.)\nSolved — Creatures you control get +1/+0.")]
    [InlineData("Transforming Flourish", "Instant",
        "Demonstrate (When you cast this spell, you may copy it. If you do, choose an opponent to also copy "
        + "it. Players may choose new targets for their copies.)\nDestroy target artifact or creature you don't "
        + "control. If that permanent is destroyed this way, its controller exiles cards from the top of their "
        + "library until they exile a nonland card, then they may cast that card without paying its mana cost.")]
    [InlineData("Farrel's Mantle", "Enchantment — Aura",
        "Enchant creature\nWhenever enchanted creature attacks and isn't blocked, its controller may have it "
        + "deal damage equal to its power plus 2 to another target creature. If that player does, the attacking "
        + "creature assigns no combat damage this turn.")]
    [InlineData("Hearth Charm", "Instant",
        "Choose one —\n• Destroy target artifact creature.\n• Attacking creatures get +1/+0 until end of "
        + "turn.\n• Target creature with power 2 or less can't be blocked this turn.")]
    [InlineData("Summon: Magus Sisters", "Enchantment Creature — Saga Faerie",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II, III "
        + "— Choose one at random —\n• Combine Powers! — Put three +1/+1 counters on target creature.\n• Defense! "
        + "— Put a shield counter on target creature. You gain 3 life.\n• Fight! — This creature fights up to "
        + "one target creature an opponent controls.\nHaste")]
    [InlineData("Beastie Beatdown", "Sorcery",
        "Choose target creature you control and target creature an opponent controls.\nDelirium — If there are "
        + "four or more card types among cards in your graveyard, put two +1/+1 counters on the creature you "
        + "control.\nThe creature you control deals damage equal to its power to the creature an opponent "
        + "controls.")]
    [InlineData("Blood Frenzy", "Instant",
        "Cast this spell only before the combat damage step.\nTarget attacking or blocking creature gets +4/+0 "
        + "until end of turn. Destroy that creature at the beginning of the next end step.")]
    [InlineData("Depressurize", "Instant",
        "Target creature gets -3/-0 until end of turn. Then if that creature's power is 0 or less, destroy "
        + "it.")]
    [InlineData("Drop of Honey", "Enchantment",
        "At the beginning of your upkeep, destroy the creature with the least power. It can't be regenerated. "
        + "If two or more creatures are tied for least power, you choose one of them.\nWhen there are no "
        + "creatures on the battlefield, sacrifice this enchantment.")]
    [InlineData("Expel the Unworthy", "Sorcery",
        "Kicker {2}{W} (You may pay an additional {2}{W} as you cast this spell.)\nChoose target creature with "
        + "mana value 3 or less. If this spell was kicked, instead choose target creature. Exile the chosen "
        + "creature, then its controller gains life equal to its mana value.")]
    [InlineData("V.A.T.S.", "Instant",
        "Split second (As long as this spell is on the stack, players can't cast spells or activate abilities "
        + "that aren't mana abilities.)\nChoose any number of target creatures with equal toughness. Destroy the "
        + "chosen creatures.")]
    [InlineData("Sadistic Shell Game", "Sorcery",
        "Starting with the next opponent in turn order, each player chooses a creature you don't control. "
        + "Destroy the chosen creatures.")]
    [InlineData("Fear of Burning Alive", "Enchantment Creature — Nightmare",
        "When this creature enters, it deals 4 damage to each opponent.\nDelirium — Whenever a source you "
        + "control deals noncombat damage to an opponent, if there are four or more card types among cards in "
        + "your graveyard, this creature deals that amount of damage to target creature that player controls.")]
    [InlineData("Torch the Witness", "Sorcery",
        "Torch the Witness deals twice X damage to target creature. If excess damage was dealt to that "
        + "creature this way, investigate. (Create a Clue token. It's an artifact with \"{2}, Sacrifice this "
        + "token: Draw a card.\")")]
    [InlineData("Floodpits Drowner", "Creature — Merfolk",
        "Flash\nVigilance\nWhen this creature enters, tap target creature an opponent controls and put a stun "
        + "counter on it.\n{1}{U}, {T}: Shuffle this creature and target creature with a stun counter on it into "
        + "their owners' libraries.")]
    [InlineData("Galvanic Discharge", "Instant",
        "Choose target creature or planeswalker. You get {E}{E}{E} (three energy counters), then you may pay "
        + "any amount of {E}. Galvanic Discharge deals that much damage to that permanent.")]
    [InlineData("Giant Oyster", "Creature — Oyster",
        "You may choose not to untap this creature during your untap step.\n{T}: For as long as this creature "
        + "remains tapped, target tapped creature doesn't untap during its controller's untap step, and at the "
        + "beginning of each of your draw steps, put a -1/-1 counter on that creature. When this creature "
        + "leaves the battlefield or becomes untapped, remove all -1/-1 counters from the creature.")]
    [InlineData("Mana Chains", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has \"Cumulative upkeep {1}.\" (At the beginning of its "
        + "controller's upkeep, that player puts an age counter on it, then sacrifices it unless they pay its "
        + "upkeep cost for each age counter on it.)")]
    [InlineData("Retribution", "Sorcery",
        "Choose two target creatures controlled by the same opponent. That player chooses and sacrifices one "
        + "of those creatures. Put a -1/-1 counter on the other.")]
    // Rush of Dread's half moved to Wipe on 2026-11-08, see
    // Classify_TheNovember8Ruling_SeveralCreaturesFromOneSide_IsWipeNotRemoval.
    [InlineData("Soltari Guerrillas", "Creature — Soltari Soldier",
        "Shadow (This creature can block or be blocked by only creatures with shadow.)\n{0}: The next time "
        + "this creature would deal combat damage to an opponent this turn, it deals that damage to target "
        + "creature instead.")]
    [InlineData("Sonar Strike", "Instant",
        "Sonar Strike deals 4 damage to target attacking, blocking, or tapped creature. You gain 3 life if "
        + "you control a Bat.")]
    [InlineData("Vault 11: Voter's Dilemma", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — For "
        + "each opponent, you create a 1/1 white Human Soldier creature token.\nII, III — Each player secretly "
        + "votes for up to one creature, then those votes are revealed. If no creature got votes, each player "
        + "draws a card. Otherwise, destroy each creature with the most votes or tied for most votes.")]
    [InlineData("Vile Mutilator", "Creature — Demon",
        "As an additional cost to cast this spell, sacrifice a creature or enchantment.\nFlying, trample\nWhen "
        + "this creature enters, each opponent sacrifices a nontoken enchantment of their choice, then "
        + "sacrifices a nontoken creature of their choice.")]
    [InlineData("Winter Blast", "Sorcery",
        "Tap X target creatures. Winter Blast deals 2 damage to each of those creatures with flying.")]
    // Paid in LIFE it is the same Aura, ruled 2026-10-16 'Removal, no Pacify'
    // (Decomposition).
    [InlineData("Decomposition", "Enchantment — Aura",
        "Enchant black creature\nEnchanted creature has \"Cumulative upkeep—Pay 1 life.\" (At the beginning of "
        + "its controller's upkeep, that player puts an age counter on it, then sacrifices it unless they pay "
        + "its upkeep cost for each age counter on it.)\nWhen enchanted creature dies, its controller loses 2 "
        + "life.")]
    public void Classify_TheOctober16RemovalPassGains_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The Removal pass of 2026-10-16, what stays out. A target limited to a
    // creature type is never Removal (Rashida Scalebane, Phoenix Down, Tunnel,
    // Word of Blasting, King Suleiman, Human Frailty; Thraben Exorcism was here
    // until 2026-11-24 and is in the theory for that ruling).
    // Goblin Vandal's own creature is not a second victim (Floral Spuzzem as it
    // was). Tomb of Annihilation asks for a card or a creature, artifact or land.
    // Neighbours: Mogg Cannon and Stone Giant sentence a creature YOU
    // control, Plasma Caster chooses only the creature blocking it, Sail into the
    // West votes on a mode. Misfortune and Withering Wisps are the pure Wipe pins.
    [InlineData("Rashida Scalebane", "Legendary Creature — Human Soldier",
        "{T}: Destroy target attacking or blocking Dragon. It can't be regenerated. You gain life equal to "
        + "its power.")]
    [InlineData("Phoenix Down", "Artifact",
        "{1}{W}, {T}, Exile this artifact: Choose one —\n• Return target creature card with mana value 4 or "
        + "less from your graveyard to the battlefield tapped.\n• Exile target Skeleton, Spirit, or Zombie.")]
    [InlineData("Tunnel", "Instant",
        "Destroy target Wall. It can't be regenerated.")]
    [InlineData("Word of Blasting", "Instant",
        "Destroy target Wall. It can't be regenerated. Word of Blasting deals damage equal to that Wall's "
        + "mana value to the Wall's controller.")]
    [InlineData("King Suleiman", "Creature — Human Noble",
        "{T}: Destroy target Djinn or Efreet.")]
    [InlineData("Human Frailty", "Instant",
        "Destroy target Human creature.")]
    [InlineData("Goblin Vandal", "Creature — Goblin Rogue",
        "Whenever this creature attacks and isn't blocked, you may pay {R}. If you do, destroy target "
        + "artifact defending player controls and this creature assigns no combat damage this turn.")]
    [InlineData("Floral Spuzzem", "Creature — Elemental",
        "Whenever this creature attacks and isn't blocked, you may destroy target artifact defending player "
        + "controls. If you do, this creature assigns no combat damage this turn.")]
    [InlineData("Mogg Cannon", "Artifact",
        "{T}: Target creature you control gets +1/+0 and gains flying until end of turn. Destroy that "
        + "creature at the beginning of the next end step.")]
    [InlineData("Stone Giant", "Creature — Giant",
        "{T}: Target creature you control with toughness less than this creature's power gains flying until "
        + "end of turn. Destroy that creature at the beginning of the next end step.")]
    [InlineData("Plasma Caster", "Artifact — Equipment",
        "Equipped creature gets +1/+1.\nWhenever equipped creature attacks, you get {E}{E} (two energy "
        + "counters).\nPay {E}{E}: Choose target creature that's blocking equipped creature. Flip a coin. If you "
        + "win the flip, exile the chosen creature. Otherwise, this Equipment deals 1 damage to it.\nEquip {2}")]
    [InlineData("Sail into the West", "Instant",
        "Will of the council — Starting with you, each player votes for return or embark. If return gets more "
        + "votes, each player returns up to two cards from their graveyard to their hand, then you exile Sail "
        + "into the West. If embark gets more votes or the vote is tied, each player may discard their hand and "
        + "draw seven cards.")]
    [InlineData("Misfortune", "Sorcery",
        "An opponent chooses one —\n• You put a +1/+1 counter on each creature you control and gain 4 life.\n• "
        + "You put a -1/-1 counter on each creature that player controls and Misfortune deals 4 damage to that "
        + "player.")]
    [InlineData("Withering Wisps", "Enchantment",
        "At the beginning of the end step, if no creatures are on the battlefield, sacrifice this "
        + "enchantment.\n{B}: This enchantment deals 1 damage to each creature and each player. Activate no more "
        + "times each turn than the number of snow Swamps you control.")]
    public void Classify_TheOctober16RemovalPassRemovals_AreNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-10-27, every card tagged Removal
    // by hand: damage EQUAL TO something divided among targets (Captain America,
    // Orca); a target chosen first and hit after, 'damage to it' (Grisly Sigil),
    // 'the chosen permanent' (Quag Feast), 'each of the chosen creatures' (Mega
    // Flare); the edict between two targets of the same PLAYER (Incriminate), the
    // secret choice among theirs (Malik), one creature each player chooses (The
    // Horus Heresy) and one per opponent by its power (Highcliff Felidar); and the
    // Aura shrink of an 'artifact or creature' (Clawing Torment).
    [InlineData("Captain America, First Avenger", "Legendary Creature — Human Soldier Hero",
        "Throw ... — {3}, Unattach an Equipment from Captain America: He deals damage equal to that "
        + "Equipment's mana value divided as you choose among one, two, or three targets.\n... Catch — At the "
        + "beginning of combat on your turn, attach up to one target Equipment you control to Captain America.")]
    [InlineData("Orca, Siege Demon", "Legendary Creature — Demon",
        "Trample\nWhenever another creature dies, put a +1/+1 counter on Orca.\nWhen Orca dies, it deals damage "
        + "equal to its power divided as you choose among any number of targets.")]
    [InlineData("Grisly Sigil", "Sorcery",
        "Casualty 1 (As you cast this spell, you may sacrifice a creature with power 1 or greater. When you "
        + "do, copy this spell and you may choose a new target for the copy.)\nChoose target creature or "
        + "planeswalker. If it was dealt noncombat damage this turn, Grisly Sigil deals 3 damage to it and you "
        + "gain 3 life. Otherwise, Grisly Sigil deals 1 damage to it and you gain 1 life.")]
    [InlineData("Quag Feast", "Sorcery",
        "Choose target creature, planeswalker, or Vehicle. Mill two cards, then destroy the chosen permanent "
        + "if its mana value is less than or equal to the number of cards in your graveyard.")]
    [InlineData("Mega Flare", "Sorcery",
        "Kicker {3}{R}{R}\nIf this spell was kicked, create a 6/6 red Dragon creature token with flying.\nFor "
        + "each opponent, choose up to one target creature that player controls. Mega Flare deals damage equal "
        + "to the greatest power among creatures you control to each of the chosen creatures.")]
    [InlineData("Incriminate", "Sorcery",
        "Choose two target creatures controlled by the same player. That player sacrifices one of them of "
        + "their choice.")]
    [InlineData("Malik, Grim Manipulator", "Legendary Creature — Human Rogue",
        "When Malik, Grim Manipulator enters, you and target opponent each secretly choose a creature that "
        + "player controls. Then those choices are revealed, and that player sacrifices those "
        + "creatures.\nWhenever an opponent sacrifices a creature, you create a Treasure token.")]
    [InlineData("The Horus Heresy", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — For "
        + "each opponent, gain control of up to one target nonlegendary creature that player controls for as "
        + "long as this Saga remains on the battlefield.\nII — Draw a card for each creature you control but "
        + "don't own.\nIII — Starting with you, each player chooses a creature. Destroy each creature chosen "
        + "this way.")]
    [InlineData("Highcliff Felidar", "Creature — Cat Beast",
        "Vigilance\nWhen this creature enters, for each opponent, choose a creature with the greatest power "
        + "among creatures that player controls. Destroy those creatures.")]
    [InlineData("Clawing Torment", "Enchantment — Aura",
        "Enchant artifact or creature\nAs long as enchanted permanent is a creature, it gets -1/-1 and can't "
        + "block.\nEnchanted permanent has \"At the beginning of your upkeep, you lose 1 life.\"")]
    public void Classify_TheOctober27RemovalPass_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-10-27: a blink whose return follows 'If you do,' (Astral Drift,
    // Protection alone by hand); an exile its owner may play 'for as long as that
    // card remains exiled' (Prowl, Bounce by hand); a FIGHTER limited to a
    // creature type, with the tribal rulings (Ayula, untagged); and ANNIHILATOR,
    // ruled not Removal on 2026-10-27 (Nazgul Battle-Mace corrected by name, 6 of
    // the 7 reviewed untagged).
    [InlineData("Astral Drift", "Enchantment",
        "Whenever you cycle this card or cycle another card while this enchantment is on the battlefield, you "
        + "may exile target creature. If you do, return that card to the battlefield under its owner's control "
        + "at the beginning of the next end step.\nCycling {2}{W} ({2}{W}, Discard this card: Draw a card.)")]
    [InlineData("Prowl, Stoic Strategist // Prowl, Pursuit Vehicle", "Legendary Artifact Creature — Robot // Legendary Artifact — Vehicle",
        "More Than Meets the Eye {2}{W} (You may cast this card converted for {2}{W}.)\nWhenever Prowl "
        + "attacks, exile up to one other target tapped creature or Vehicle. For as long as that card remains "
        + "exiled, its owner may play it.\nWhenever a player plays a card exiled with Prowl, you draw a card and "
        + "convert Prowl.\nLiving metal (During your turn, this Vehicle is also a creature.)\nWhenever another "
        + "creature or Vehicle you control enters, put a +1/+1 counter on Prowl. If this is the second time "
        + "this ability has resolved this turn, convert Prowl.")]
    [InlineData("Ayula, Queen Among Bears", "Legendary Creature — Bear",
        "Whenever another Bear you control enters, choose one —\n• Put two +1/+1 counters on target Bear.\n• "
        + "Target Bear you control fights target creature you don't control.")]
    [InlineData("Nazgûl Battle-Mace", "Artifact — Equipment",
        "Equipped creature has menace, deathtouch, annihilator 1, and \"Whenever an opponent sacrifices a "
        + "nontoken permanent, put that card onto the battlefield under your control unless that player pays 3 "
        + "life.\" (Whenever a creature with annihilator 1 attacks, defending player sacrifices a permanent of "
        + "their choice.)\nEquip {3}")]
    public void Classify_TheOctober27RemovalPass_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // A target creature CARD is in a graveyard, not on the battlefield.
    [InlineData("Lazotep Quarry", "Land — Desert",
        "{T}: Add {C}.\n{T}, Sacrifice a creature: Add one mana of any color.\n{X}{2}, {T}, Sacrifice a Desert: "
        + "Exile target creature card with mana value X from your graveyard. Create a token that's a copy of "
        + "it, except it's a 4/4 black Zombie. Activate only as a sorcery.")]
    public void Classify_TheOctober16Pass_ATargetCreatureCard_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-05: the statistic edict (Fall of the Impostor: the creature
    // with the greatest power among those a target opponent controls), loyalty
    // counters taken off a planeswalker an opponent controls (Confront the Past),
    // and a target that may be a creature on the battlefield OR a card in a
    // graveyard (Savior of Ollenbock, so the graveyard half does not make the
    // whole an answer to nobody). The edict by piles read the same day (Make an
    // Example) moved to Wipe on 2026-11-08.
    [InlineData("Fall of the Impostor", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — Put "
        + "a +1/+1 counter on up to one target creature.\nIII — Exile a creature with the greatest power among "
        + "creatures target opponent controls.")]
    [InlineData("Confront the Past", "Sorcery — Lesson",
        "Choose one —\n• Return target planeswalker card with mana value X or less from your graveyard to the "
        + "battlefield.\n• Remove twice X loyalty counters from target planeswalker an opponent controls.")]
    [InlineData("Savior of Ollenbock", "Creature — Human Soldier",
        "Training (Whenever this creature attacks with another creature with greater power, put a +1/+1 "
        + "counter on this creature.)\nWhenever this creature trains, exile up to one other target creature from "
        + "the battlefield or creature card from a graveyard.\nWhen this creature leaves the battlefield, put "
        + "the exiled cards onto the battlefield under their owners' control.")]
    public void Classify_TheNovember5RemovalPass_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // RULED 2026-11-05, corrected 2026-11-06: an Aura that makes any nonland
    // permanent a Treasure that loses all other abilities is RemovePermanent and
    // not Removal (Minimus Containment): "è sia removal che remove permanent ma
    // basta solo questo secondo me per l'ontologia attuale". Its "not Pacify"
    // was OVERTURNED 2026-11-24 ("Pacify a tutte": the Aura holds it only while
    // it stays), so the theory now asserts Pacify.
    [InlineData("Minimus Containment", "Enchantment — Aura",
        "Enchant nonland permanent\nEnchanted permanent is a Treasure artifact with \"{T}, Sacrifice this "
        + "artifact: Add one mana of any color,\" and it loses all other abilities. (If it was a creature, it's "
        + "no longer a creature.)")]
    public void Classify_TheNovember5Ruling_MinimusContainment_IsRemovePermanentAndPacifyNotRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.RemovePermanent));
        Assert.True(result.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Ruled 2026-11-06 with the Burn definition (Steal + Removal): a creature
    // stolen and sacrificed at the next end step is gone from its owner for good,
    // a kill beside the theft; the attack itself is Act of Treason's and no Burn.
    // In Thrall to the Pit sacrifices only when kicked and was handed back with
    // the tag.
    [InlineData("Slave of Bolas", "Sorcery",
        "Gain control of target creature. Untap that creature. It gains haste until end of turn. Sacrifice it "
        + "at the beginning of the next end step.")]
    [InlineData("In Thrall to the Pit", "Sorcery",
        "Kicker {2}{B} (You may pay an additional {2}{B} as you cast this spell.)\nGain control of target "
        + "creature until end of turn. Untap that creature. It gains haste until end of turn. If this spell was "
        + "kicked, sacrifice that creature at the beginning of the next end step.")]
    public void Classify_TheNovember6Ruling_AStolenCreatureSacrificed_IsRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Steal));
    }

    [Theory]
    // Read 2026-11-10: 'exile target creature or Equipment card ... from your
    // graveyard' is a card already dead, as 'target creature card' (Nahiri, the
    // Unforgiving, Removal never tagged by hand; AnswersNobody).
    [InlineData("Nahiri, the Unforgiving", "Legendary Planeswalker — Nahiri",
        "Compleated ({R/W/P} can be paid with {R}, {W}, or 2 life. If life was paid, this planeswalker enters "
        + "with two fewer loyalty counters.)\n+1: Until your next turn, up to one target creature attacks a "
        + "player each combat if able.\n+1: Discard a card, then draw a card.\n0: Exile target creature or "
        + "Equipment card with mana value less than Nahiri's loyalty from your graveyard. Create a token that's "
        + "a copy of it. That token gains haste. Exile it at the beginning of the next end step.")]
    public void Classify_TheNovember10Reading_ACreatureOrOtherCardInAGraveyard_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-12: a type list closing on the planeswalker, any number of
    // planeswalkers, a colour that turns the answer into an exile, and a chosen
    // target all your big creatures hit.
    [InlineData("Fracture", "Instant",
        "Destroy target artifact, enchantment, or planeswalker.")]
    [InlineData("The Elderspell", "Sorcery",
        "Destroy any number of target planeswalkers. Choose a planeswalker you control. Put two loyalty "
        + "counters on it for each planeswalker destroyed this way.")]
    [InlineData("Divine Smite", "Instant",
        "Target creature or planeswalker an opponent controls phases out. If that permanent is black, exile "
        + "it instead. (If it phases out, treat it and anything attached to it as though they don't exist until "
        + "its controller's next turn.)")]
    [InlineData("The Bears of Littjara", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Create "
        + "a 2/2 blue Shapeshifter creature token with changeling.\nII — Any number of target Shapeshifter "
        + "creatures you control have base power and toughness 4/4.\nIII — Choose up to one target creature or "
        + "planeswalker. Each creature with power 4 or greater you control deals damage equal to its power to "
        + "that permanent.")]
    public void Classify_TheNovember12Readings_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-12: a fight with a target of one tribe (Sawblade Slinger) and
    // each creature dealing its power to itself, a Wipe (Solar Blaze).
    [InlineData("Sawblade Slinger", "Creature — Human Archer",
        "When this creature enters, choose up to one —\n• Destroy target artifact an opponent controls.\n• This "
        + "creature fights target Zombie an opponent controls.")]
    [InlineData("Solar Blaze", "Sorcery",
        "Each creature deals damage to itself equal to its power.")]
    public void Classify_TheNovember12Readings_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-24, Removal by hand: a hyphen in the type that is left out of
    // the target or of the edict (Gelatinous Cube's non-Ooze creature, Pharika's
    // Spawn's non-Gorgon creature).
    [InlineData("Gelatinous Cube", "Creature — Ooze",
        "Engulf — When this creature enters, exile target non-Ooze creature an opponent controls until this "
        + "creature leaves the battlefield.\nDissolve — {X}{B}: Put target creature card with mana value X "
        + "exiled with this creature into its owner's graveyard.")]
    [InlineData("Pharika's Spawn", "Creature — Gorgon",
        "Escape—{5}{B}, Exile three other cards from your graveyard. (You may cast this card from your "
        + "graveyard for its escape cost.)\nThis creature escapes with two +1/+1 counters on it. When it enters "
        + "this way, each opponent sacrifices a non-Gorgon creature of their choice.")]
    public void Classify_TheNovember24Readings_AHyphenInTheType_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-24 with the hyphen of Pharika's Spawn, on the each-player
    // edict: Anowon, the Ruin Sage, unreviewed, makes each player sacrifice a non-
    // Vampire creature.
    [InlineData("Anowon, the Ruin Sage", "Legendary Creature — Vampire Shaman",
        "At the beginning of your upkeep, each player sacrifices a non-Vampire creature of their choice.")]
    public void Classify_TheNovember24Reading_ANonTypeEdictOnEveryPlayer_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-11-24 (overturns the Removal pass of 2026-10-16 for this card):
    // Thraben Exorcism's list goes on past the Spirit into a plain creature with
    // disturb and an enchantment, so it is not limited to a creature type.
    // Removal and Disenchant by hand.
    [InlineData("Thraben Exorcism", "Instant",
        "Exile target Spirit, creature with disturb, or enchantment.")]
    public void Classify_TheNovember24Ruling_AListThatContinuesIntoAnyCreature_IsRemovalAndDisenchant(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Disenchant));
    }

    [Theory]
    // The Removal definition of 2026-11-24: one creature or planeswalker of theirs
    // gone for good, aimed at or one each by a rule. 'Removal a tutte': damage
    // at a creature of the player your source has just hit, the condition only the
    // trigger (Chandra's Incinerator named, The Sea Devils since 10-15).
    // 'Removal': the edict on combat damage, like Witch-king's on the attack
    // (Demon of Loathing named; Cabal Executioner follows). Fiend Hunter's O-Ring
    // returns 'the exiled card' when it leaves and stays Removal: the blink
    // reading of the same day takes the plural only.
    [InlineData("Chandra's Incinerator", "Creature — Elemental",
        "This spell costs {X} less to cast, where X is the total amount of noncombat damage dealt to your "
        + "opponents this turn.\nTrample\nWhenever a source you control deals noncombat damage to an opponent, "
        + "this creature deals that much damage to target creature or planeswalker that player controls.")]
    [InlineData("The Sea Devils", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI, II — "
        + "Create a 2/2 green Alien Salamander creature token with islandwalk. (It can't be blocked as long as "
        + "defending player controls an Island.)\nIII — Until end of turn, whenever a Salamander deals combat "
        + "damage to a player, it deals that much damage to target creature that player controls.")]
    [InlineData("Demon of Loathing", "Creature — Demon",
        "Flying, trample\nWhenever this creature deals combat damage to a player, that player sacrifices a "
        + "creature of their choice.")]
    [InlineData("Cabal Executioner", "Creature — Human Cleric",
        "Whenever this creature deals combat damage to a player, that player sacrifices a creature of their "
        + "choice.\nMorph {3}{B}{B} (You may cast this card face down as a 2/2 creature for {3}. Turn it face up "
        + "any time for its morph cost.)")]
    [InlineData("Fiend Hunter", "Creature — Human Cleric",
        "When this creature enters, you may exile another target creature.\nWhen this creature leaves the "
        + "battlefield, return the exiled card to the battlefield under its owner's control.")]
    public void Classify_TheNovember24Definition_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The Removal definition of 2026-11-24, the other way. Read: Disorder in the
    // Court's X creatures come back at the next end step ('Return the exiled cards
    // to the battlefield'), a blink, Removal never by hand. 'Tieni
    // l'eccezione': a token's one-point ping stays out (0 of 10 reviewed tagged),
    // the token is the card's body and one point is not its answer.
    [InlineData("Disorder in the Court", "Instant",
        "Exile X target creatures, then investigate X times. Return the exiled cards to the battlefield "
        + "tapped under their owners' control at the beginning of the next end step. (To investigate, create a "
        + "Clue token. It's an artifact with \"{2}, Sacrifice this token: Draw a card.\")")]
    [InlineData("Tibalt, Rakish Instigator", "Legendary Planeswalker — Tibalt",
        "Your opponents can't gain life.\n−2: Create a 1/1 red Devil creature token with \"When this token "
        + "dies, it deals 1 damage to any target.\"")]
    public void Classify_TheNovember24Definition_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-11-24 ('Come il 10-16: Pacify'): a
    // Saga that exiles a creature at chapter I and returns 'the exiled card' at a
    // later chapter gives it back within a few turns, the O-Ring on a Saga of
    // 2026-10-16. The Princess Takes Flight was Removal by hand since 10-08 and is
    // handed back; The Measure of a Man is the only other card written so.
    [InlineData("The Princess Takes Flight", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Exile "
        + "up to one target creature.\nII — Target creature you control gets +2/+2 and gains flying until end of "
        + "turn.\nIII — Return the exiled card to the battlefield under its owner's control.")]
    [InlineData("The Measure of a Man", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — Exile "
        + "up to one target nontoken artifact or creature.\nII — Investigate. (Create a Clue token. It's an "
        + "artifact with \"{2}, Sacrifice this token: Draw a card.\")\nIII — Return the exiled card to the "
        + "battlefield under its owner's control. You gain 2 life.")]
    public void Classify_TheNovember24Ruling_ASagaThatReturnsTheCreature_IsPacifyNotRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Pacify));
    }

    [Theory]
    // Read 2026-11-29: the exile filler stopped on the card's own 'until THIS
    // CREATURE leaves the battlefield', so an O-Ring on any nonland permanent read
    // as a creature kill. Deputy of Detention is RemovePermanent alone by hand
    // (the 2026-11-06 ruling, 99 of 101); Angel of Sanctions, unreviewed, is the
    // plain form.
    [InlineData("Deputy of Detention", "Creature — Vedalken Wizard",
        "When this creature enters, exile target nonland permanent an opponent controls and all other nonland "
        + "permanents that player controls with the same name as that permanent until this creature leaves the "
        + "battlefield.")]
    [InlineData("Angel of Sanctions", "Creature — Angel",
        "Flying\nWhen this creature enters, you may exile target nonland permanent an opponent controls until "
        + "this creature leaves the battlefield.\nEmbalm {5}{W} ({5}{W}, Exile this card from your graveyard: "
        + "Create a token that's a copy of it, except it's a white Zombie Angel with no mana cost. Embalm only "
        + "as a sorcery.)")]
    public void Classify_TheNovember29Reading_AnORingUntilThisCreatureLeaves_IsRemovePermanentNotRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.RemovePermanent));
        Assert.False(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-29: 'faces a villainous choice — THEY sacrifice a nontoken
    // creature' is the villainous edict of 2026-10-14 in the other subject
    // (Damocles Base, Removal by hand; 3 of 3 reviewed villainous sacrifices
    // tagged).
    [InlineData("Damocles Base, Sword of Kang", "Legendary Artifact — Vehicle",
        "Flying, deathtouch\nWhenever Damocles Base deals combat damage to a player, that player faces a "
        + "villainous choice — They sacrifice a nontoken creature of their choice, or they lose 2 life and you "
        + "draw two cards.\nCrew 3")]
    public void Classify_TheNovember29Reading_AVillainousChoiceTheySacrifice_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-29: an Aura that hands its creature 'At the beginning of your
    // upkeep, sacrifice a creature.' is one player's edict every turn, beside Mana
    // Chains' cumulative upkeep (Inevitable End, Removal by hand). Not the every-
    // player edict Wipe keeps (Wipe, 2026-11-08).
    [InlineData("Inevitable End", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has \"At the beginning of your upkeep, sacrifice a creature.\"")]
    public void Classify_TheNovember29Reading_AnAuraHandingAnUpkeepEdict_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-11-29 (2 of 2 with Mega Flare): one target per opponent hit
    // 'to each of THOSE creatures' is Mega Flare's 'each of the chosen creatures'
    // again (Shellshock's X damage, Removal by hand).
    [InlineData("Shellshock", "Instant",
        "For each opponent, choose up to one target creature that player controls. Shellshock deals X damage "
        + "to each of those creatures. You create a Mutagen token for each creature dealt damage this way. "
        + "(They're artifacts with \"{1}, {T}, Sacrifice this token: Put a +1/+1 counter on target creature. "
        + "Activate only as a sorcery.\")")]
    public void Classify_TheNovember29Reading_OneTargetPerOpponentHitAsThoseCreatures_IsRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.False(result.HasFlag(CardEffect.Wipe));
    }

    [Theory]
    // Read 2026-12-08, each card Removal by hand on
    // 12-06 and none proposed before: the opponent who chooses the victim and then
    // sees it destroyed (Imperial Edict), 'each other player' as each opponent on
    // Sothera's trigger (Grave Pact; Rampage of the Valkyries handed back with the
    // tag the same day), an Aura that makes the creature pay its mana cost every
    // upkeep, like Mana Chains (Pendrell Flux), the damage edict on the smallest
    // (Purging Scythe), the creature of theirs you chose, killed on a coin flip
    // (Mogg Assassin), damage redirected onto another target creature (Kor Chant),
    // and the pair of one player's creatures of which you exile one (Cannibalize).
    [InlineData("Imperial Edict", "Sorcery",
        "Target opponent chooses a creature they control. Destroy that creature.")]
    [InlineData("Grave Pact", "Enchantment",
        "Whenever a creature you control dies, each other player sacrifices a creature of their choice.")]
    [InlineData("Pendrell Flux", "Enchantment — Aura",
        "Enchant creature\nEnchanted creature has \"At the beginning of your upkeep, sacrifice this creature "
        + "unless you pay its mana cost.\"")]
    [InlineData("Purging Scythe", "Artifact",
        "At the beginning of your upkeep, this artifact deals 2 damage to the creature with the least "
        + "toughness. If two or more creatures are tied for least toughness, you choose one of them.")]
    [InlineData("Mogg Assassin", "Creature — Goblin Assassin",
        "{T}: You choose target creature an opponent controls, and that opponent chooses target creature. "
        + "Flip a coin. If you win the flip, destroy the creature you chose. If you lose the flip, destroy the "
        + "creature your opponent chose.")]
    [InlineData("Kor Chant", "Instant",
        "All damage that would be dealt this turn to target creature you control by a source of your choice "
        + "is dealt to another target creature instead.")]
    [InlineData("Cannibalize", "Sorcery",
        "Choose two target creatures controlled by the same player. Exile one of those creatures and put two "
        + "+1/+1 counters on the other.")]
    // Retribution's edict between two of one player's creatures, written 'their
    // controller chooses and sacrifices one of them' (Barrin's Spite, unreviewed,
    // read the same day).
    [InlineData("Barrin's Spite", "Sorcery",
        "Choose two target creatures controlled by the same player. Their controller chooses and sacrifices "
        + "one of them. Return the other to its owner's hand.")]
    // 'Deal damage equal to its power to YOU AND any target', the damage to you
    // its price, read 2026-12-08 in the Burn session ('+Burn e +Removal'; Ian the
    // Reckless, reviewed 09-12 without tags, handed back with both).
    [InlineData("Ian the Reckless", "Legendary Creature — Human Warrior",
        "Whenever Ian the Reckless attacks, if it's modified, you may have it deal damage equal to its power "
        + "to you and any target. (Equipment, Auras you control, and counters are modifications.)")]
    public void Classify_TheDecember8Readings_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal by hand, 1 of 1: Batroc the Leaper's
    // multikicker bite 'deals damage equal to his power to each of up to X
    // targets' is a bite at any target, like 'to any target' (Removal.md,
    // 2026-12-12).
    [InlineData("Batroc the Leaper", "Legendary Creature — Human Villain",
        "Multikicker {2} (You may pay an additional {2} any number of times as you cast this spell.)\nBatroc "
        + "enters with a +1/+1 counter on him for each time he was kicked.\nWhen Batroc enters, he deals damage "
        + "equal to his power to each of up to X targets, where X is the number of times he was kicked.")]
    public void Classify_TheDecember12Reading_DamageEqualToEachOfUpToXTargets_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal by hand, 1 of 1: Goblin Assassin's
    // 'each player whose coin comes up tails sacrifices a creature of their
    // choice' is ONE creature per player taken by a rule, the edict of Mogg
    // Assassin's flip (Removal.md, 2026-12-12).
    [InlineData("Goblin Assassin", "Creature — Goblin Assassin",
        "Whenever this creature or another Goblin enters, each player flips a coin. Each player whose coin "
        + "comes up tails sacrifices a creature of their choice.")]
    public void Classify_TheDecember12Reading_TheCoinThatPicksWhoSacrifices_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal by hand, 1 of 1: High Perfect Morcant's
    // 'each opponent blights 1' puts a -1/-1 counter on a creature the opponent
    // controls, the shrink of 2026-09-15 aimed by a rule (Removal.md, 2026-12-12).
    [InlineData("High Perfect Morcant", "Legendary Creature — Elf Noble",
        "Whenever High Perfect Morcant or another Elf you control enters, each opponent blights 1. (They each "
        + "put a -1/-1 counter on a creature they control.)\nTap three untapped Elves you control: Proliferate. "
        + "Activate only as a sorcery. (Choose any number of permanents and/or players, then give each another "
        + "counter of each kind already there.)")]
    public void Classify_TheDecember12Reading_EachOpponentBlights_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal by hand, 1 of 1: Lingering Death's 'At
    // the beginning of the end step of enchanted creature's controller, that
    // player sacrifices that creature.' is Mana Chains' and Inevitable End's Aura
    // of 2026-10-16 and 11-29 with no price (Removal.md, 2026-12-12).
    [InlineData("Lingering Death", "Enchantment — Aura",
        "Enchant creature\nAt the beginning of the end step of enchanted creature's controller, that player "
        + "sacrifices that creature.")]
    public void Classify_TheDecember12Reading_AnAuraThatSacrificesItsCreatureAtTheEndStep_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-12-13 (Removal.md) and read 2026-12-14, each untagged by hand and
    // the only card written so: Choking Vines's 'X target attacking creatures
    // become blocked' and its damage to each of those creatures (Winter Blast's
    // shape, aimed at attackers like Desert), Slow Motion's Aura that sacrifices
    // its creature unless they pay {2} (Pendrell Flux's tax in another coin; the
    // return to the hand is a rider), Champion of the Weird's 'Target opponent
    // blights 2' (High Perfect Morcant's blight at one opponent, the life and the
    // blight of your own being the price), and Crackle with Power's 'five times X
    // damage to each of up to X targets' (Firestorm's damage to each of X
    // targets). Champion of the Weird and Slow Motion were pinned as not Removal
    // here until 2026-12-13.
    [InlineData("Choking Vines", "Instant",
        "Cast this spell only during the declare blockers step.\nX target attacking creatures become blocked. "
        + "Choking Vines deals 1 damage to each of those creatures. (This spell works on creatures that can't "
        + "be blocked.)")]
    [InlineData("Slow Motion", "Enchantment — Aura",
        "Enchant creature\nAt the beginning of the upkeep of enchanted creature's controller, that player "
        + "sacrifices that creature unless they pay {2}.\nWhen this Aura is put into a graveyard from the "
        + "battlefield, return it to its owner's hand.")]
    [InlineData("Champion of the Weird", "Creature — Goblin Berserker",
        "As an additional cost to cast this spell, behold a Goblin and exile it. (Exile a Goblin you control "
        + "or a Goblin card from your hand.)\nPay 1 life, Blight 2: Target opponent blights 2. Activate only as "
        + "a sorcery.\nWhen this creature leaves the battlefield, return the exiled card to its owner's hand.")]
    [InlineData("Crackle with Power", "Sorcery",
        "Crackle with Power deals five times X damage to each of up to X targets.")]
    public void Classify_TheDecember13Rulings_NowRead_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-12-13 ('Palazzo Archers e Sarkhan perdono Removal'): damage dealt
    // to the creature that attacks you answers only what came at you. Storm, Queen
    // of Wakanda (untagged 12-09), Palazzo Archers (Removal 09-23) and Sarkhan the
    // Masterless (Removal 11-28) lose it; a target ATTACKING creature (Femeref
    // Archers, Divine Retribution) is aimed and stays.
    [InlineData("Palazzo Archers", "Creature — Human Archer",
        "Reach\nWhenever a creature with flying attacks you or a planeswalker you control, this creature deals "
        + "damage equal to its power to that creature.")]
    [InlineData("Storm, Queen of Wakanda", "Legendary Creature — Mutant Noble Hero",
        "Flying\nWhenever Storm attacks, until end of turn, another target attacking creature gains flying and "
        + "gets +X/+0, where X is Storm's power.\nWhenever a creature with flying attacks you, Storm deals "
        + "damage equal to her power to that creature.")]
    [InlineData("Sarkhan the Masterless", "Legendary Planeswalker — Sarkhan",
        "Whenever a creature attacks you or a planeswalker you control, each Dragon you control deals 1 "
        + "damage to that creature.\n+1: Until end of turn, each planeswalker you control becomes a 4/4 red "
        + "Dragon creature and gains flying.\n−3: Create a 4/4 red Dragon creature token with flying.")]
    public void Classify_TheDecember13Answer_DamageToTheCreatureThatAttacksYou_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Wipe.md, 'An edict that only ever lands on the OPPONENTS is Removal however
    // often it comes back': Sheoldred's upkeep edict and the emblem of Sorin,
    // Solemn Visitor's -6 (2026-12-19). The every-player upkeep edict stays
    // Wipe's.
    [InlineData("Sheoldred, Whispering One", "Legendary Creature — Phyrexian Praetor",
        "Swampwalk (This creature can't be blocked as long as defending player controls a Swamp.)\nAt the "
        + "beginning of your upkeep, return target creature card from your graveyard to the battlefield.\nAt the "
        + "beginning of each opponent's upkeep, that player sacrifices a creature of their choice.")]
    [InlineData("Sorin, Solemn Visitor", "Legendary Planeswalker — Sorin",
        "+1: Until your next turn, creatures you control get +1/+0 and gain lifelink.\n−2: Create a 2/2 black "
        + "Vampire creature token with flying.\n−6: You get an emblem with \"At the beginning of each opponent's "
        + "upkeep, that player sacrifices a creature of their choice.\"")]
    public void Classify_TheDecember19Reading_AnEdictOnEachOpponentsUpkeep_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal.md, Auras and upkeeps: Pendrell Flux's tax in another coin; Coral
    // Net's 'sacrifice this creature unless you discard a card' (Removal by hand
    // 12-15, 2026-12-19).
    [InlineData("Coral Net", "Enchantment — Aura",
        "Enchant green or white creature\nEnchanted creature has \"At the beginning of your upkeep, sacrifice "
        + "this creature unless you discard a card.\"")]
    public void Classify_TheDecember19Reading_AnAuraThatTaxesItsCreatureWithADiscard_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal.md, Damage: damage REDIRECTED onto another target creature;
    // Captain's Maneuver names creature, planeswalker or player (Removal by hand
    // 12-15, 2026-12-19).
    [InlineData("Captain's Maneuver", "Instant",
        "The next X damage that would be dealt to target creature, planeswalker, or player this turn is dealt "
        + "to another target creature, planeswalker, or player instead.")]
    public void Classify_TheDecember19Reading_DamageRedirectedToAnyOfThreeTargets_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Removal.md, Fights: the creature an opponent controls; Time to Feed chooses
    // it first and the fight comes after (Removal by hand 12-17, 2026-12-19).
    [InlineData("Time to Feed", "Sorcery",
        "Choose target creature an opponent controls. When that creature dies this turn, you gain 3 life. "
        + "Target creature you control fights that creature. (Each deals damage equal to its power to the "
        + "other.)")]
    public void Classify_TheDecember19Reading_AFightAgainstACreatureChosenFirst_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The steal that ends sacrificed, worded with the timing first: Spinal Embrace
    // (Removal and Steal by hand 12-17, 2026-12-19); In Thrall to the Pit is the
    // other order.
    [InlineData("Spinal Embrace", "Instant",
        "Cast this spell only during combat.\nUntap target creature you don't control and gain control of it. "
        + "It gains haste until end of turn. At the beginning of the next end step, sacrifice it. If you do, "
        + "you gain life equal to its toughness.")]
    public void Classify_TheDecember19Reading_AStealSacrificedWithTheTimingFirst_IsRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Steal));
    }

    [Theory]
    // Guilty Conscience hands back to its creature the damage that creature deals
    // (Removal by hand 12-15, 2026-12-19); Backfire and Binding Agony hit the
    // controller and stay out.
    [InlineData("Guilty Conscience", "Enchantment — Aura",
        "Enchant creature\nWhenever enchanted creature deals damage, this Aura deals that much damage to that "
        + "creature.")]
    public void Classify_TheDecember19Reading_AnAuraThatDealsBackTheDamage_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // False positives of 2026-12-19, untagged by hand 12-15/12-17: Benediction of
    // Moons (haunt names a creature without removing it), Defiant Greatmaw (-1/-1
    // counters on a creature you control), Dwarven Driller (destroy target land;
    // 'this creature' is its own body).
    [InlineData("Benediction of Moons", "Sorcery",
        "You gain 1 life for each player.\nHaunt (When this spell card is put into a graveyard after "
        + "resolving, exile it haunting target creature.)\nWhen the creature this card haunts dies, you gain 1 "
        + "life for each player.")]
    [InlineData("Defiant Greatmaw", "Creature — Hippo",
        "When this creature enters, put two -1/-1 counters on target creature you control.\nWhenever you put "
        + "one or more -1/-1 counters on this creature, remove a -1/-1 counter from another target creature you "
        + "control.")]
    [InlineData("Dwarven Driller", "Creature — Dwarf",
        "{T}: Destroy target land unless its controller has this creature deal 2 damage to them.")]
    public void Classify_TheDecember19Reading_HauntOwnCountersAndThisCreature_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-12-19. Every creature dealt damage destroyed, for a turn or for
    // good (Shriveling Rot, Death Pits of Rath); a token destroyed, a creature
    // token being a creature (Kraul Whipcracker).
    [InlineData("Shriveling Rot", "Instant",
        "Choose one —\n• Until end of turn, whenever a creature is dealt damage, destroy it.\n• Until end of "
        + "turn, whenever a creature dies, that creature's controller loses life equal to its "
        + "toughness.\nEntwine {2}{B} (Choose both if you pay the entwine cost.)")]
    [InlineData("Death Pits of Rath", "Enchantment",
        "Whenever a creature is dealt damage, destroy it. It can't be regenerated.")]
    [InlineData("Kraul Whipcracker", "Creature — Insect Assassin",
        "Reach\nWhen this creature enters, destroy target token an opponent controls.")]
    public void Classify_TheDecember19Rulings_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Read 2026-12-20, each under a rule already in Removal.md: any target chosen
    // first and hit after, the base toughness set to zero, the chosen creature at
    // the end of a list the card may exile until it leaves, and a creature or
    // planeswalker of theirs shuffled into its owner's library.
    [InlineData("Erratic Explosion", "Sorcery",
        "Choose any target. Reveal cards from the top of your library until you reveal a nonland card. "
        + "Erratic Explosion deals damage equal to that card's mana value to that permanent or player. Put the "
        + "revealed cards on the bottom of your library in any order.")]
    [InlineData("Multiply by Zero", "Instant",
        "Target creature has base power and toughness 0/0 until end of turn.")]
    [InlineData("Cloak and Dagger, Entwined", "Legendary Creature — Human Hero",
        "Deathtouch, lifelink\nWhen Cloak and Dagger enter, choose target opponent and up to one target "
        + "creature they control. They reveal their hand. You may exile a nonland card from their hand or the "
        + "chosen creature until Cloak and Dagger leave the battlefield.")]
    [InlineData("Living Library", "Artifact Creature — Book Illusion",
        "{6}, Sacrifice this creature: Choose target creature or planeswalker an opponent controls. Its owner "
        + "shuffles it into their library.")]
    public void Classify_TheDecember20Readings_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Ruled 2026-12-20: damage that fires when another member of a tribe enters,
    // or when a spell of the tribe is cast, needs a tribal deck, for this tag as
    // for Burn.
    [InlineData("Dragon Tempest", "Enchantment",
        "Whenever a creature you control with flying enters, it gains haste until end of turn.\nWhenever a "
        + "Dragon you control enters, it deals X damage to any target, where X is the number of Dragons you "
        + "control.")]
    [InlineData("Vigilante Justice", "Enchantment",
        "Whenever a Human you control enters, this enchantment deals 1 damage to any target.")]
    [InlineData("Lys Alana Bowmaster", "Creature — Elf Archer",
        "Reach\nWhenever you cast an Elf spell, you may have this creature deal 2 damage to target creature "
        + "with flying.")]
    public void Classify_TheDecember20Ruling_DamageWaitingOnAnotherCardOfATribe_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The Aura deals damage to the creature it is on every upkeep.
    [InlineData("Fatal Attraction", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, it deals 2 damage to enchanted creature.\nAt the beginning of "
        + "your upkeep, this Aura deals 4 damage to enchanted creature.")]
    public void Classify_TheDecember23Reading_AnAuraThatBurnsItsCreatureEveryUpkeep_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // One damage as the Aura enters is the price of its pump.
    [InlineData("Tilonalli's Crown", "Enchantment — Aura",
        "Enchant creature\nWhen this Aura enters, it deals 1 damage to enchanted creature.\nEnchanted creature "
        + "gets +3/+0 and has trample.")]
    public void Classify_TheDecember23Border_DamageAsThePriceOfAnAurasPump_IsNotRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.False(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Buff));
    }

    [Theory]
    // The creature comes back at the next end step, wherever the sentence puts the
    // moment.
    [InlineData("Otherworldly Journey", "Instant — Arcane",
        "Exile target creature. At the beginning of the next end step, return that card to the battlefield "
        + "under its owner's control with a +1/+1 counter on it.")]
    [InlineData("Long Road Home", "Instant",
        "Exile target creature. At the beginning of the next end step, return that card to the battlefield "
        + "under its owner's control with a +1/+1 counter on it.")]
    [InlineData("Voyager Staff", "Artifact",
        "{2}, Sacrifice this artifact: Exile target creature. Return the exiled card to the battlefield under "
        + "its owner's control at the beginning of the next end step.")]
    [InlineData("Mystifying Maze", "Land",
        "{T}: Add {C}.\n{4}, {T}: Exile target attacking creature an opponent controls. At the beginning of "
        + "the next end step, return it to the battlefield tapped under its owner's control.")]
    [InlineData("Identity Thief", "Creature — Shapeshifter",
        "Whenever this creature attacks, you may exile another target nontoken creature. If you do, this "
        + "creature becomes a copy of that creature until end of turn. Return the exiled card to the "
        + "battlefield under its owner's control at the beginning of the next end step.")]
    public void Classify_TheDecember24Veto_ABlinkWhoseReturnIsWrittenAfter_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // Damage to a target player and each creature they control, in one amount or
    // two, is a sweep of one side, and a creature it blocked is combat.
    [InlineData("Radiating Lightning", "Instant",
        "Radiating Lightning deals 3 damage to target player and 1 damage to each creature that player "
        + "controls.")]
    [InlineData("Cathedral Membrane", "Artifact Creature — Phyrexian Wall",
        "({W/P} can be paid with either {W} or 2 life.)\nDefender\nWhen this creature dies during combat, it "
        + "deals 6 damage to each creature it blocked this combat.")]
    // One amount for the player and their creatures alike.
    [InlineData("Chandra's Flame Wave", "Sorcery",
        "Chandra's Flame Wave deals 2 damage to target player and each creature that player controls. Search "
        + "your library and/or graveyard for a card named Chandra, Flame's Fury, reveal it, and put it into "
        + "your hand. If you search your library this way, shuffle.")]
    [InlineData("Urabrask // The Great Work", "Legendary Creature — Phyrexian Praetor // Enchantment — Saga",
        "First strike\nWhenever you cast an instant or sorcery spell, Urabrask deals 1 damage to target "
        + "opponent. Add {R}.\n{R}: Exile Urabrask, then return it to the battlefield transformed under its "
        + "owner's control. Activate only as a sorcery and only if you've cast three or more instant and/or "
        + "sorcery spells this turn.\n(As this Saga enters and after your draw step, add a lore counter.)\nI — "
        + "This Saga deals 3 damage to target opponent and each creature they control.\nII — Create three "
        + "Treasure tokens.\nIII — Until end of turn, you may cast instant and sorcery spells from any "
        + "graveyard. If a spell cast this way would be put into a graveyard, exile it instead. Exile this "
        + "Saga, then return it to the battlefield (front face up).")]
    public void Classify_TheDecember24Veto_APlayerAndTheirCreatures_IsNotRemoval(string name, string typeLine, string oracle)
    {
        Assert.False(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // A Curse's edict at the enchanted player's upkeep, and a creature its owner
    // shuffles away after drawing.
    [InlineData("Cruel Reality", "Enchantment — Aura Curse",
        "Enchant player\nAt the beginning of enchanted player's upkeep, that player sacrifices a creature or "
        + "planeswalker of their choice. If the player can't, they lose 5 life.")]
    [InlineData("Unification", "Enchantment — Saga",
        "(As this Saga enters and after your draw step, add a lore counter. Sacrifice after III.)\nI — The "
        + "owner of up to one target creature draws two cards, then shuffles that creature into their "
        + "library.\nII — You may put a Spacecraft card from your hand or graveyard onto the battlefield.\nIII — "
        + "You and target opponent each draw two cards.")]
    public void Classify_TheDecember24Readings_AreRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // The punisher keeps the tag when a discard is offered beside the creature.
    [InlineData("Remorseless Punishment", "Sorcery",
        "Target opponent loses 5 life unless that player discards two cards or sacrifices a creature or "
        + "planeswalker of their choice. Repeat this process once.")]
    [InlineData("Polygraph Orb", "Artifact",
        "When this artifact enters, look at the top four cards of your library. Put two of them into your "
        + "hand and the rest into your graveyard. You lose 2 life.\n{2}, {T}, Collect evidence 3: Each opponent "
        + "loses 3 life unless they discard a card or sacrifice a creature. (To collect evidence 3, exile cards "
        + "with total mana value 3 or greater from your graveyard.)")]
    public void Classify_ACreatureOrADiscardUnlessTheyLoseLife_IsRemoval(string name, string typeLine, string oracle)
    {
        Assert.True(EffectClassifier.Classify(MakeCard(name, typeLine, oracle)).HasFlag(CardEffect.Removal));
    }

    [Theory]
    // One creature and one land each: two edicts at once.
    [InlineData("Catch // Release", "Sorcery // Sorcery",
        "Gain control of target permanent until end of turn. Untap it. It gains haste until end of turn.\nFuse "
        + "(You may cast one or both halves of this card from your hand.)\nEach player sacrifices an artifact, a "
        + "creature, an enchantment, a land, and a planeswalker of their choice.\nFuse (You may cast one or both "
        + "halves of this card from your hand.)")]
    public void Classify_OnePermanentOfEachTypeSacrificed_IsRemovalAndLandDestruction(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.LandDestruction));
    }

    [Theory]
    // One creature each is an edict wherever the list puts it.
    [InlineData("Smallpox", "Sorcery",
        "Each player loses 1 life, discards a card, sacrifices a creature of their choice, then sacrifices a "
        + "land of their choice.")]
    public void Classify_ACreatureInTheListOfWhatEachPlayerLoses_IsRemoval(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.LandDestruction));
        Assert.False(result.HasFlag(CardEffect.Wipe));
    }

    [Fact]
    // On a permanent every cast is a shot. On a spell the same words only set up the next ones (Season of
    // the Bold).
    public void Classify_APermanentThatShootsWheneverYouCast_IsRemoval()
    {
        CardEffect result = EffectClassifier.Classify(MakeCard("Dreamstalker Manticore", "Enchantment Creature — Manticore",
            "Whenever you cast your first spell during each opponent's turn, this creature deals 1 damage to any target."));

        Assert.True(result.HasFlag(CardEffect.Removal));
    }

    [Theory]
    // One amount dealt to the creature and to the player who controls it.
    [InlineData("Friendly Fire", "Instant",
        "Target creature's controller reveals a card at random from their hand. Friendly Fire deals damage to "
        + "that creature and that player equal to the revealed card's mana value.")]
    public void Classify_DamageToThatCreatureAndItsController_IsRemovalAndBurn(string name, string typeLine, string oracle)
    {
        CardEffect result = EffectClassifier.Classify(MakeCard(name, typeLine, oracle));

        Assert.True(result.HasFlag(CardEffect.Removal));
        Assert.True(result.HasFlag(CardEffect.Burn));
    }
}
