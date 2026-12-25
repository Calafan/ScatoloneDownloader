using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Patterns for the tags that act on the BOARD and on mana: Ramp, Removal,
    /// Buff, Protection, Pacify and ManaFixing, plus the Wipe and Tokens fields
    /// that read board text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {

        // An O-Ring on a SAGA gives the creature back within a few turns, when
        // the Saga is sacrificed after its last chapter: Pacify ALONE, not
        // Removal, ruled 2026-10-16 ("Sì, solo Pacify") on Summon: Ixion
        // (Removal and Pacify by hand) against Trial of a Time Lord (Removal
        // alone), both corrected by name. An O-Ring on any other permanent stays
        // Removal — 23 reviewed, none tagged Pacify.
        // The same Saga that gives the creature back at a LATER CHAPTER, ruled
        // 2026-11-24 ("Come il 10-16: Pacify"): The
        // Princess Takes Flight's "I — Exile up to one target creature. … III —
        // Return the exiled card to the battlefield under its owner's control"
        // (Removal by hand since 10-08, handed back); The Measure of a Man is the
        // only other card written so. Only the exile sentence is matched, so the
        // chapters between keep what they earn.
        private const string ExileReturnedAtALaterChapter =
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature\.(?=[^\n]*(?:\n[^\n]*){0,2}\n[IV, ]+ — return the exiled card to the battlefield)";

        // The later-chapter form alone is not Disenchant either, ruled 2026-11-25
        // ("Solo Pacify") on The Measure of a Man, which exiles "target nontoken
        // artifact or creature" and gives it back at III. "Until this Saga
        // leaves" stays Disenchant: Vault 13: Dweller's Journey, Disenchant by
        // hand on 2026-10-16, returns two of the exiled and puts the rest on the
        // bottom of their libraries, which is for good (measured: the whole
        // ExileEndsWithTheSaga took Disenchant from it).
        private static readonly Regex SagaGivesTheExiledBack = Rx(ExileReturnedAtALaterChapter);

        // A +1/+1 COUNTER is Buff, ruled 2026-09-15: it is the second vocabulary
        // for raising power and toughness. What ONE counter is worth is the size
        // question of 2026-09-25 (see PumpCounts): a single counter as a one-shot
        // counts only on a spell that is only the pump (Honor), while one put
        // again and again on another creature is an engine (Galadriel).
        // See OnlyPumpsInsideQuotes.
        private static readonly Regex Quoted = Rx("\"[^\"\\n]*\"");
        // Reminder text, and the three rulings of 2026-09-21 that read it. A
        // pump printed inside PARENTHESES is explaining a keyword, not doing
        // anything: rampage, melee and prowess all say "it gets +N/+N" in their
        // reminder and none of the four cards carrying one is tagged Buff
        // (Gabriel Angelfire, Depthshaker Titan, Aligned Heart, Otterball
        // Antics).
        private static readonly Regex Parenthetical = Rx(@"\([^)\n]*\)");

        // A pump restricted to one creature TYPE is not Buff, ruled 2026-09-15:
        // "Minotaur creatures get +1/+0" helps a Minotaur deck, and this cube has
        // none, so the tag would promise a payoff the card cannot deliver. A
        // COLOUR is not a tribe — Crusade and Bad Moon keep the tag; COLORLESS is,
        // ruled 2026-09-25, and is read at the end of TribalPump — and neither
        // is a state, which is why Castle's "untapped creatures you control" and
        // Weakstone's "attacking creatures" stay in.
        //
        // The test is capitalisation, because oracle text capitalises a creature
        // type and nothing else in this slot, minus the English words that can
        // stand there. Scored against a version built from every creature subtype
        // in the Scryfall bulk: this one agrees everywhere and does better on the
        // irregular plurals the type list cannot form (Elves, Allies).
        // NB a CARD TYPE opening the clause is capitalised too, so "Artifact
        // creatures you control get +2/+2" (Urza, Prince of Kroog, Tempered
        // Steel) and "Land creatures you control" (Blossoming Tortoise) read as
        // a tribe, while "Other artifact creatures you control get" (7 of 7
        // reviewed tagged) does not. Ruled 2026-12-13 ("A CARD TYPE is no tribe
        // either: an anthem for artifact, enchantment or land creatures is Buff
        // like the team's, however it is written", Buff.md) and read here, in
        // NotATribe: Artifact, Enchantment and Land are no tribe, whatever
        // their place in the clause. Measured: 7 reviewed cards gain Buff, all
        // 7 untagged by hand before the ruling: the five it names (Urza, Prince
        // of Kroog, Class-4 Tactical Cube, The Best of Both Worlds, Blossoming
        // Tortoise, Toph, Greatest Earthbender) and two it does not
        // (Artificer's Dragon's "{R}: Artifact creatures you control get +1/+0
        // until end of turn", Supplementation Node's quoted counter). Seven
        // unreviewed cards gain it too: Tempered Steel and six Borg.
        // A STATE may stand in front of the tribe without making it any less
        // one: Gornog's "Attacking Warriors you control get +X/+0" pumps
        // Warriors. Ruled not Buff 2026-09-25. The state alone is still not a
        // tribe — Weakstone's "attacking creatures" keeps the tag, because
        // NotATribe refuses the word when it is the only one there.
        private const string StateBeforeATribe = @"(?:[Aa]ttacking |[Bb]locking |[Uu]ntapped |[Tt]apped )?";

        private const string NotATribe =
            @"(?!(?:All|Each|Other|Those|These|Target|Attacking|Blocking|Untapped|Tapped|Enchanted|Equipped"
            + @"|Then|When|Whenever|If|And|But|Your|Their|Creature|Permanent|Token|Legendary|Multicolored"
            + @"|Colorless|White|Blue|Black|Red|Green|Artifact|Enchantment|Land|Non[\w-]*)s?\b)";

        // NB case-SENSITIVE, unlike everything else here. The clause openers were
        // widened on 2026-09-17: a lord can sit behind an activation cost
        // ("{T}: Other Faerie creatures get +2/+0") or inside a condition ("As
        // long as enchanted land is a basic Mountain, Goblin creatures get
        // +1/+2"), and the word "creatures" is optional — Lord of Atlantis says
        // "Other Merfolk get +1/+1".
        // An ABILITY WORD's dash opens a clause too, read 2026-11-12 on
        // Scuttletide's "Delirium — Crabs you control get +1/+1" (Tokens alone
        // by hand: the Crabs are the tokens it makes, the tribe of 2026-09-25).
        private const string ClauseStart = @"(?:^|\n|\. |: |, |— )";

        // A shield handed to ONE TRIBE — or to TOKENS, which the Buff ruling of
        // 2026-09-21 calls a tribe by another name — belongs to that deck's
        // payoff and not to this tag: Basri's Cats, Azlask's Scions and Spawns,
        // Ainok Strike Leader's creature tokens, Goblin Wizard's "target
        // Goblin". None of the four is tagged. Case-SENSITIVE like TribalPump,
        // and neither a CARD TYPE opening the sentence ("Artifacts you control
        // gain hexproof") nor a PRONOUN ("It gains indestructible" — Lightfoot
        // Technique) is a tribe.
        private const string NotACardType =
            @"(?!(?:Artifact|Land|Planeswalker|Enchantment|Battle|It|They|This|That|He|She|You)s?\b)";

        // PREVENTING DAMAGE TO THE PLAYER ALONE is this tag and not Protection,
        // ruled 2026-09-22: "le prevenzioni al solo giocatore mettiamole come
        // solo Pacify" — nothing of yours is being saved, the attack simply
        // stops mattering. A prevention that also covers your creatures or
        // permanents is not the player alone (PreventsDamageToThePlayerAlone).
        // The words are shared with PreventsDamageToYouOnce and
        // PreventsDamageToThePlayerAlone.
        // The SOURCE-FIRST wording to you alone is the same, ruled 2026-12-06
        // ("Regole scritte"): "The next time a source of your choice would deal
        // damage to you this turn, prevent that damage" on a permanent is Pacify
        // alone (Rune of Protection x7 and Cho-Arrim Alchemist named; the
        // Circles of Protection, Seasoned Tactician and the rest reached, and
        // Forcefield's "unblocked creature of your choice"), and from a spell a
        // Fog with no tag (Reverse Damage; Invulnerability's buyback repeats it
        // and is Pacify, 2026-12-12). "This creature"
        // is Mercenaries' own damage, and Nine Lives' "If a source would" was
        // ruled out by name on 2026-12-07.
        private const string PreventsDamageToYouText =
            // "You and/or PERMANENTS you control" is not you alone (Divine Deflection).
            @"(?:prevent (?:all|the next)[\w \d]{0,25}damage that would be dealt to you(?! and/or permanents you control)"
            + @"|\bthe next time (?!(?:this|it)\b)[^.\n]{0,60}would deal (?:combat )?damage to you this turn, prevent (?:that|all))";

        // …unless the spell BUYS ITSELF BACK, which makes it a prevention that
        // repeats like the permanent's: Invulnerability's "Buyback {3}" and "the
        // next time a source of your choice would deal damage to you this turn,
        // prevent that damage", Pacify by hand on 2026-12-09 (1 of 1 reviewed;
        // the only buyback spell that prevents damage to you in the store —
        // Constant Mists prevents combat damage to everybody, Anoint's is aimed
        // at a creature). Read 2026-12-12, one reading under the 2026-12-06 ruling
        // that a Fog cast once is no tag.
        private static readonly Regex BuybackSpell = Rx(@"^buyback\b", RegexOptions.Multiline);

        // See the two guards these feed, down in Classify.
        // Shared by Wipe and Removal: an answer that can only ever touch what is
        // already fighting the card is a combat trick. "Destroy all creatures
        // blocking or blocked by this creature" reads like a sweeper (Abu Ja'far,
        // the Glyph cycle) and "destroy target creature blocking it" reads like a
        // kill (Knight of Dusk, Flowstone Salamander, Urborg Panther). Neither
        // answers anything you were not already in combat with.
        // Widened 2026-09-19 for the active voice. The rule read the victim's
        // side of the sentence ("target creature BLOCKING IT") and the game just
        // as often writes the card's ("target creature IT'S BLOCKING" — Goblin
        // Snowman, Tinder Wall; "this creature is blocking" — Wall of Corpses),
        // or puts the restriction in the trigger instead ("WHENEVER THIS CREATURE
        // BLOCKS, it deals 1 damage to target attacking creature" — Elite
        // Javelineer, Sawtooth Ogre).
        private static readonly Regex OnlyWhatIsInCombatWithIt = Rx(
            @"blocking or blocked by|blocking (?:this creature|it)\b|blocked by (?:this creature|it)\b"
            + @"|it'?s blocking\b|this creature is blocking\b"
            + @"|whenever this creature blocks\b|whenever this creature becomes blocked\b"
            // …or looks back at the block once the card has died (Cathedral Membrane, no tag,
            // ruled 2026-12-24).
            + @"|\bit blocked this combat\b");

        private static readonly Regex EntersTrigger = Rx(@"^when [^,\n]{1,60}\benters\b");

        // A Saga line with several chapter numerals ("I, II —"): asked per line
        // here, and on the whole ability by AbilityRepeats and
        // WithoutAFewMilledOnce, hence Multiline.
        private static readonly Regex SeveralChapters = Rx(@"^[ivx]+(?:, [ivx]+)+ —", RegexOptions.Multiline);
        private static readonly Regex LoyaltyCost = Rx(@"^\[?[+−-]?[\dx]+\]?:");
    }
}
