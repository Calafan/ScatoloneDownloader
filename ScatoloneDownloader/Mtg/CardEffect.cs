namespace ScatoloneDownloader.Mtg
{
    /// <summary>
    /// Informal effect ontology applied to cube cards. A card can carry several
    /// effects at once (e.g. an ETB creature that also removes a permanent), so
    /// this is a <see cref="FlagsAttribute"/> bitset combined with <c>|</c>.
    ///
    /// Structural buckets Creature and Land are intentionally NOT effects — they
    /// are covered by <see cref="MacroType"/>. This enum holds
    /// only functional effects. Members are authored via the tagging tool and
    /// persisted by name (not packed int) for readable git diffs.
    ///
    /// A card earns a tag only for what it can do ON ITS OWN, not for what depends
    /// on something outside it: mana granted to tokens the card never makes
    /// (Jaheira, Friend of the Forest), a land on somebody else's explore
    /// (Nicanzil), a drain on another Faerie entering (Obyra), a removal that
    /// needs a second card (Season of the Bold). The mirror is a card that
    /// ENABLES itself, which counts: Blossoming Tortoise mills its own
    /// graveyard before returning a land from it, and is Ramp.
    ///
    /// A card nobody CASTS carries no tags at all: the printed tokens the
    /// library keeps (Treasure, Blood, Map, the Roles), the dungeons, the
    /// emblem of The Ring and the designations (The Monarch, City's Blessing).
    /// What they do is the effect of the card that makes them. Ante cards are the
    /// same (docs/ontology/CardAdvantage.md).
    ///
    /// A cube game has no COMMANDER, so a Lieutenant line never counts, nor does
    /// a commander sent to the command zone (Leadership Vacuum,
    /// docs/ontology/Bounce.md). A CLEAVE card is read twice, with the words in
    /// square brackets and without, and keeps what either reading earns, for
    /// every tag (docs/ontology/Bounce.md, "Other borders").
    ///
    /// The rulings for each member — every boundary as it stands today, with the
    /// date of its latest decision — are in docs/ontology/, one file per member
    /// (docs/ontology/Removal.md, …).
    /// </summary>
    [Flags]
    public enum CardEffect : long
    {
        None            = 0,
        Tokens          = 1L << 0,   // rulings: docs/ontology/Tokens.md
        Removal         = 1L << 1,   // rulings: docs/ontology/Removal.md
        Counter         = 1L << 2,   // rulings: docs/ontology/Counter.md
        RemovePermanent = 1L << 3,   // rulings: docs/ontology/RemovePermanent.md
        Wipe            = 1L << 4,   // rulings: docs/ontology/Wipe.md
        Bounce          = 1L << 5,   // rulings: docs/ontology/Bounce.md
        Ramp            = 1L << 6,   // rulings: docs/ontology/Ramp.md
        Disenchant      = 1L << 7,   // rulings: docs/ontology/Disenchant.md
        Discard         = 1L << 8,   // rulings: docs/ontology/Discard.md
        CardAdvantage   = 1L << 9,   // rulings: docs/ontology/CardAdvantage.md
        Filter          = 1L << 10,  // rulings: docs/ontology/Filter.md
        Reanimate       = 1L << 11,  // rulings: docs/ontology/Reanimate.md
        Buff            = 1L << 12,   // rulings: docs/ontology/Buff.md
        Protection      = 1L << 13,   // rulings: docs/ontology/Protection.md
        Burn            = 1L << 14,   // rulings: docs/ontology/Burn.md
        Sacrifice       = 1L << 15,   // rulings: docs/ontology/Sacrifice.md
        Steal           = 1L << 16,   // rulings: docs/ontology/Steal.md
        Tutor           = 1L << 17,   // rulings: docs/ontology/Tutor.md
        ManaFixing      = 1L << 18,   // rulings: docs/ontology/ManaFixing.md
        Pacify          = 1L << 19,   // rulings: docs/ontology/Pacify.md
        LandDestruction = 1L << 20,   // rulings: docs/ontology/LandDestruction.md
        Mill            = 1L << 21,   // rulings: docs/ontology/Mill.md
        Regrowth        = 1L << 22,  // rulings: docs/ontology/Regrowth.md
        Redirect        = 1L << 23,   // rulings: docs/ontology/Redirect.md
        Cheat           = 1L << 24,   // rulings: docs/ontology/Cheat.md
        Fog             = 1L << 25,   // rulings: docs/ontology/Fog.md
        GraveyardHate   = 1L << 26,   // rulings: docs/ontology/GraveyardHate.md
        Tax             = 1L << 27,   // rulings: docs/ontology/Tax.md
        LifeGain        = 1L << 28,   // rulings: docs/ontology/LifeGain.md
        LifeGainAffinity  = 1L << 29,   // rulings: docs/ontology/LifeGainAffinity.md
        DeathAffinity     = 1L << 30,   // rulings: docs/ontology/DeathAffinity.md
        ExtraTurn         = 1L << 31,   // rulings: docs/ontology/ExtraTurn.md
        Clone             = 1L << 32,   // rulings: docs/ontology/Clone.md
        Draft             = 1L << 33,   // rulings: docs/ontology/Draft.md
    }
}
