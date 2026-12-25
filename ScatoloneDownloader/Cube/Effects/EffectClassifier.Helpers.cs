using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// What several tags ask of the card itself, and the clauses that more than one of them reads. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>The name a card uses to refer to itself in its own rules text:
        /// the front face, cut at the comma ("Multani, Yavimaya's Avatar" writes
        /// "Multani gets +1/+1").</summary>
        private static string ShortName(Card card)
        {
            string name = card.Name ?? string.Empty;

            int slash = name.IndexOf(" //", StringComparison.Ordinal);
            if (slash > 0)
            {
                name = name.Substring(0, slash);
            }

            int comma = name.IndexOf(',');
            if (comma > 0)
            {
                name = name.Substring(0, comma);
            }

            return name.Trim();
        }

        private static bool FrontFaceIsACreature(Card card) =>
            (card.TypeLine ?? string.Empty).Split("//")[0]
                .Contains("Creature", StringComparison.OrdinalIgnoreCase);

        /// <summary>The type line of the card's second face when that face is an
        /// instant or a sorcery, else null.</summary>
        private static string? SpellFaceTypeLine(Card card)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            bool castOnItsOwn = faces.Length >= 2
                && (faces[1].Contains("Instant", StringComparison.Ordinal) || faces[1].Contains("Sorcery", StringComparison.Ordinal));

            return castOnItsOwn ? faces[1] : null;
        }

        /// <summary>Whether the card's effect can be deployed in response: an
        /// instant, a card with flash, or anything with an activated ability (a
        /// cost, then a colon — Mother of Runes' <c>{T}:</c>, a Circle of
        /// Protection's <c>{1}:</c>). Sorceries, static abilities and
        /// enter-the-battlefield triggers do not qualify.</summary>
        private static bool IsInstantSpeed(Card card)
        {
            if (IsCastInResponse(card))
            {
                return true;
            }

            string text = card.OracleText ?? string.Empty;

            foreach (Regex pattern in ActivatedAbility)
            {
                if (pattern.IsMatch(text))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether the CARD itself is cast in response: an instant, a
        /// card with flash, or one that "may cast this spell as though it had
        /// flash" — the old Auras' way of saying it (Mystic Veil, Relic Ward,
        /// Ward of Lights, all tagged Protection and none read before
        /// 2026-09-28).</summary>
        private static bool IsCastInResponse(Card card)
        {
            if ((card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (string keyword in card.Keywords ?? [])
            {
                if (string.Equals(keyword, "Flash", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            string text = card.OracleText ?? string.Empty;

            return FlashLine.IsMatch(text) || CastAsThoughItHadFlash.IsMatch(text) || AttachedAsItTurnsFaceUp.IsMatch(text);
        }

        // A MORPH Aura goes on the creature as it is turned face up, a special
        // action taken any time, so it lands at instant speed like a flash Aura:
        // Gift of Doom's "As this Aura is turned face up, you may attach it to a
        // creature" (1 of 1 reviewed, tagged). A reading of two 2026-09-28/29
        // lines in docs/ontology/Protection.md: a card "turned FACE UP (Essence
        // of Antiquity) ... counts as held up", and "A FLASH Aura still answers".
        private static readonly Regex AttachedAsItTurnsFaceUp = Rx(@"\bas this aura is turned face up, you may attach it\b");

        // The keyword as printed, for a card whose keyword list is missing.
        private static readonly Regex FlashLine = Rx(@"^flash\b", RegexOptions.Multiline);

        // …unless only for a COMMANDER, which a cube never has (Timely Ward).
        private static readonly Regex CastAsThoughItHadFlash = Rx(@"cast this spell as though it had flash(?! if it targets a commander)");

        // The two shapes an activated ability's cost takes before its colon. Both
        // are bounded to a single line so an unrelated symbol cannot pair with a
        // later colon.
        //
        // Loyalty abilities ("+1:", "-2:") are deliberately NOT here: a
        // planeswalker activates at sorcery speed, so it fails the gate the same
        // way a sorcery does. That is also why this cannot simply look for "any
        // short prefix then a colon".
        private static readonly Regex[] ActivatedAbility =
        [
            // 60, not 40, since 2026-10-14: Arwen, Mortal Queen's "{1}, Remove
            // an indestructible counter from Arwen:" is 45 characters past the
            // brace.
            Rx(@"\{[^}\n]+\}[^:\n]{0,60}:"),
            // "put" joined 2026-12-08: Hidden
            // Retreat's and Penance's "Put a card from your hand on top of your
            // library:" is held up like any cost (Protection by hand, 2 of 2).
            // Every line of the store that opens with it before a colon is a
            // cost: the five others put a -1/-1 counter (Wall of Roots, Devoted
            // Druid) or the card on top (Leashling).
            Rx(@"^(?:sacrifice|discard|pay|exile|tap|untap|remove|return|reveal|put)\b[^:\n]{0,50}:",
                RegexOptions.Multiline),
        ];

        // Mill has to name SOMEBODY ELSE'S library. A bare "mill three cards" is
        // you filling your own graveyard, which is fuel for whatever the card
        // does next (Ooze Patrol's counters, Fell Gravship's recursion) rather
        // than an attack on anybody — the reading settled on 2026-09-15, and the
        // one that makes the tag mean "this is how the deck mills somebody out".
        // Measured against 5035 reviewed cards it is decisive: the old bare-verb
        // rule fired on 79 cards and was wrong on 51 of them; this one fires on
        // 28 and is wrong on none.
        //
        // The run between the player and the verb is what admits "an opponent
        // WOULD mill", "each player MAY mill" and "any number of target players
        // EACH mill". "Mill" only became keyword wording in 2021 and Oracle
        // text has been rewritten with it since: the spelled-out form survives
        // only with the victim in front of the verb (Cellar Door, Eye Collector,
        // Aether Syphon), which keeps its own pattern in MillPatterns; the
        // verb-first one was removed on 2026-11-24, at 0 of 32580 store cards.
        //
        // Naming the victim also SUBSUMES the old cost guard, which existed to
        // drop Deep Spawn's "unless you mill two cards" and Millikin's
        // "{T}, Mill a card:". Both are things a card does to itself, so neither
        // matches any more and the guard is gone.
        private const string OtherPlayer =
            @"(?:target player|target opponent|each opponent|an opponent|that player|each player"
            + @"|defending player|its controller|opponents?)";

        // Read by Tutor and LandDestruction.
        private const string BasicLandType = @"\b(?:plains|islands?|swamps?|mountains?|forests?)\b";

        // …unless the spell BUYS ITSELF BACK, which makes it a prevention that
        // repeats like the permanent's: Invulnerability's "Buyback {3}" and "the
        // next time a source of your choice would deal damage to you this turn,
        // prevent that damage", Pacify by hand on 2026-12-09 (1 of 1 reviewed;
        // the only buyback spell that prevents damage to you in the store —
        // Constant Mists prevents combat damage to everybody, Anoint's is aimed
        // at a creature). Read 2026-12-12, one reading under the 2026-12-06 ruling
        // that a Fog cast once is no tag.
        private static readonly Regex BuybackSpell = Rx(@"^buyback\b", RegexOptions.Multiline);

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

        //   A LAND KEPT IN HAND out of the few milled, revealed or looked at is
        //   ManaFixing, ruled 2026-09-27 — "in caso di terre è ManaFix". Ainok
        //   Wayfarer, Ostrich-Horse and Town Greeter mill a few and keep a land,
        //   the land fetched to hand the ManaFixing ruling already names.
        //   The keep said "THIS WAY" with no "from among" was not read until
        //   2026-12-08 ("MF a tutte"): Mulch's
        //   "put all land cards revealed this way into your hand", tagged, said
        //   word for word by Wrenn and Seven's +1, untagged on 11-06, and Sparring
        //   Dummy's repeating "put a land card milled this way into your hand",
        //   CardAdvantage alone on 10-16 — both handed back with the tag. A basic
        //   type counts as the land search to hand does (Merfolk Wayfinder's
        //   "Island cards", unreviewed); "all creature and land cards" stays out,
        //   a tutor like Archdruid's Charm (Lair Delve, unreviewed).
        private static readonly Regex LandFromAmongThemToHand = Rx(
            @"(?:\bmill|reveal the top|look at the top) (?:\w+|x) cards?[^\n]{0,120}?"
            + @"(?:put|reveal) (?:a|up to \w+|any number of) (?:basic )?land cards? from among (?:them|the cards milled this way|the milled cards)"
            + @"(?: and put (?:it|them))? into your hand"
            + @"|\bput (?:all|a) (?:basic )?(?:land|plains|island|swamp|mountain|forest) cards? (?:revealed|milled) this way into your hand");
    }
}
