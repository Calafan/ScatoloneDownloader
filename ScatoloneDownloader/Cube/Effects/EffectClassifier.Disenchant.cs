using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Disenchant"/>. The rulings are in
    /// docs/ontology/Disenchant.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>Whether some ONE line of the card is a real answer to an
        /// artifact or an enchantment. Read line by line rather than whole, so a
        /// modal card is judged mode by mode: Pyramids offers "destroy target Aura
        /// attached to a land" next to a damage-prevention mode, and neither
        /// should be able to excuse or condemn the other. See
        /// <see cref="TargetCardInAGraveyard"/>, blanked before the patterns are
        /// asked, and <see cref="SweepsCreaturesToo"/>,
        /// <see cref="ExileThatComesBack"/> and <see cref="DisenchantsYourOwn"/>
        /// for what each veto costs and buys. The exile of a Saga that gives the
        /// card back at a later chapter (<see cref="SagaGivesTheExiledBack"/>) is
        /// blanked first: it is Pacify, not Disenchant, as it is not Removal.</summary>
        private static bool IsDisenchant(string text) =>
            SagaGivesTheExiledBack.Replace(text, " ").Split('\n').Any(AnswersAnArtifactOrEnchantment);

        private static bool AnswersAnArtifactOrEnchantment(string line) =>
            DisenchantPatterns.Any(p => p.IsMatch(TargetCardInAGraveyard.Replace(line, " ")))
            && !SweepsCreaturesToo.IsMatch(line)
            && !ExileThatComesBack.IsMatch(line)
            && !DisenchantsYourOwn.IsMatch(line);

        /// <summary>The noun Disenchant answers, with the traps built in: the
        /// filler in front of it is short enough that it cannot reach across a
        /// sentence, "non"/"non-" may not be crossed to get to it, an artifact
        /// CREATURE is a creature rather than an artifact, and Auras attached to
        /// IT, THEM, THAT creature or a name leave WITH that permanent (Silence
        /// the Believers, Gauntlets of Chaos, Hakim) or in a fight (Treefolk
        /// Mystic), so they are not what the card answers.
        /// <para>
        /// An Aura attached to "a"/"an"/"target" thing IS the answer, ruled
        /// 2026-11-10 ("Disenchant a tutte"), overturning the 2026-09-19 reading
        /// that it was about the thing: the Pacifism on your creature is somebody
        /// else's enchantment. Miracle Worker, Savaen Elves and Pyramids were 0 of
        /// 3 reviewed and are tagged by that ruling; Devout Harpist, Piety Charm,
        /// Street Sweeper and Strip Bare, unreviewed, follow.
        /// </para>
        /// <para>
        /// No other SUBTYPE is read, ruled 2026-11-10 ("nessun sottotipo",
        /// "risposta stretta"): Equipment, Vehicle, Room or Curse is a niche answer
        /// to one kind of permanent (Molten Rebuke, Anthropede, Crash and Burn: 0
        /// of 6 reviewed), while the Aura is the shape in which an enchantment
        /// takes a creature out, the answer Disenchant is for.
        /// </para>
        /// See the rule table and <see cref="AnswersAnArtifactOrEnchantment"/>
        /// for the cards that taught each clause.</summary>
        private const string DisenchantNoun =
            @"[\w '\-]{0,14}(?<!non)(?<!non-)(?:artifact|enchantment|aura)s?\b(?! creature)(?! attached to (?!(?:a|an|target) ))";

        // The filler before the noun is bounded and cannot cross "non" or
        // "non-": "destroy target NONartifact, nonblack creature" (Terror,
        // Nekrataal, The Abyss) and "exile target nonland permanent … until
        // this ENCHANTMENT leaves the battlefield" (Web Up, Seam Rip, White
        // Auracite) do not reach the noun.
        //
        // A counting word in front of the noun does not change the tag
        // ("UP TO ONE target", "X target", "TWO target", "ANOTHER target",
        // "destroy all enchantments"). AURA is the third noun: Serene Heart
        // and Hope Charm answer the same cards this tag exists for.
        //
        // An ARTIFACT CREATURE is a creature, and the human tags it Removal:
        // Chandler and Hearth Charm both read "destroy target artifact
        // creature" and neither is tagged here, so the noun refuses to be
        // followed by "creature".
        //
        // An AURA ATTACHED TO something named is about that thing, not about
        // the Aura: Savaen Elves and Pyramids ("destroy target Aura attached
        // to a land") are land protection, Miracle Worker pulls an Aura off
        // your own creature, and Hakim and Gauntlets of Chaos strip the ones
        // on a permanent the card itself just touched. A bare "destroy target
        // Aura" (Hope Charm) or "destroy all Auras" (Serene Heart) still
        // counts, which is why the noun tests only for the words that follow.
        //
        // Three more shapes match the words and are not this tag (a sweep
        // that takes the creatures too, an exile that comes back, your own
        // permanent), nor is a CARD in a graveyard (2026-10-16); all four
        // are read line by line in AnswersAnArtifactOrEnchantment.
        // Hoisted out of the rule table: the guard below re-runs
        // them one line at a time, so a card with two modes is judged mode by
        // mode rather than on the words its whole text happens to contain.
        private static readonly Regex[] DisenchantPatterns =
        [
            // A target PERMANENT destroyed when it turns out to be an artifact,
            // read 2026-11-12 on Topple the Statue ("Tap target permanent. If
            // it's an artifact, destroy it", Disenchant and Pacify by hand, the
            // one reviewed card written so).
            Rx(@"\btarget permanent\. if it's an? (?:artifact|enchantment)(?: or (?:artifact|enchantment))?, destroy it\b"),
            // The noun may come second in a type list, "destroy target creature,
            // enchantment, or planeswalker" (Get Lost), and the count may say
            // "up to one OTHER target" (Vault 13), both read 2026-10-15.
            // "Destroy ANY NUMBER OF target artifacts and/or enchantments"
            // (Rampaging Yao Guai, 2026-10-16).
            // Two items may come before it, ruled 2026-11-24: Thraben Exorcism's
            // "exile target Spirit, creature with disturb, or enchantment"
            // (Removal and Disenchant by hand, 1 of 1; no other card words it so).
            Rx(@"(?:destroy|exile) (?:up to \w+ (?:other )?|another |any number of |x |two |three |four |\d+ )?target (?:[\w '\-]{1,24}, ){0,2}" + DisenchantNoun),
            // The enchantment past a type list with a colour in it (Radiant Purge).
            Rx(@"(?:destroy|exile) target [\w ]{1,30} or multicolored enchantment\b"),
            // The SOURCE of the ability it counters destroyed, when the card says it is an
            // artifact or an enchantment, ruled 2026-12-24 (Ouphe Vandals, Green Slime). Teferi's
            // Response destroys any permanent and names no type.
            Rx(@"\bability from an artifact(?: or enchantment)? source\b[^\n]*\bdestroy that (?:artifact|permanent)\b"),
            Rx(@"(?:destroy|exile) (?:all|each) " + DisenchantNoun),
            // An edict aimed at an artifact answers one all the same, and unlike
            // the creature edict it cannot be blanked by a token: Pick Your Poison
            // and Gaius van Baelsar both read "each opponent sacrifices an
            // artifact of their choice" and the human tags both here.
            // A TRIGGER on the opponent's own sacrifice is no edict: "whenever an
            // opponent sacrifices an artifact, this creature deals 2 damage to
            // them" (Vengeful Tracker, untagged; 2026-10-16).
            // An edict whose victim CHOOSES among types counts for each type it
            // names (Mire in Misery, Pyretic Prankster). Read 2026-12-14 under the
            // 2026-12-13 ruling: with a LAND among the choices no type is forced,
            // every player having a land to give, so Braids, Cabal Minion's "that
            // player sacrifices an artifact, creature, or land of their choice"
            // (Disenchant by hand and proposed until then, 1 of 1 reviewed with
            // the wording) is not this. The veto is a land OFFERED as a choice,
            // "or land" / "land or", in the same sentence after "sacrifices", as
            // the permanent a victim picks is no Bounce either (Teferi, Temporal
            // Pilgrim's -12). Measured and rejected: the bare word "land" after
            // "sacrifices", which also took Structural Collapse ("sacrifices an
            // artifact AND a land of their choice", unreviewed, proposed): both
            // are sacrificed, so the artifact is forced.
            Rx(OtherPlayer + @"(?<!\bwhenever [\w ]{1,20}) sacrifices?(?![\w ,]{0,40}(?:\bor (?:an? )?land\b|\bland,? or\b))[\w ]{0,20}" + DisenchantNoun),
            // …and the edict on EACH OTHER PLAYER, read 2026-12-23 (Shattergang
            // Brothers), as the creature edict reads it for Removal.
            Rx(@"\beach other player sacrifices an? " + DisenchantNoun),
            // …and so is the one EXILED by its controller, "target opponent
            // exiles an enchantment they control" (Debt to the Kami, Early
            // Winter), read 2026-10-15.
            Rx(OtherPlayer + @" exiles? an? " + DisenchantNoun),
            // Ultimate Magic: Meteor names no target at all — "for each opponent,
            // choose an artifact or land that player controls. Destroy the chosen
            // permanents." The same clause is LandDestruction's last miss.
            //
            // "Each permanent chosen this way" is the same clause, and the choosing
            // may be EVERY player's: Druid of Purification's "starting with you,
            // each player may choose an artifact or enchantment you don't control.
            // Destroy each permanent chosen this way" (Disenchant by hand, read
            // 2026-11-06). Counted broad, "choose an artifact/enchantment ...
            // destroy the chosen / each permanent chosen": 2 reviewed cards, both
            // tagged (Ultimate Magic: Meteor, Druid), no untagged, no unreviewed.
            // "Choose an ENCHANTMENT" first was in the count and moves no card
            // (no card says it), so it is not written.
            Rx(@"choose an? [\w ,'\-]{0,30}\bartifacts?\b[^\n]{0,40}destroy (?:the chosen|each permanent chosen)"),
            // A SECOND target after "and": "destroy up to one target planeswalker
            // and up to one target artifact" (Sword of Sinew and Steel, tagged
            // by hand, 2026-10-20). Counted broad, "destroy/exile ... and
            // (up to N) target <artifact/enchantment>": 2 reviewed cards, both
            // tagged (Convert to Slime reads it already), no untagged, 3
            // unreviewed all proposed.
            Rx(@"(?:destroy|exile) [^.\n]{0,60}? and up to \w+ (?:other )?target (?:[\w '\-]{1,14}, )?" + DisenchantNoun),
            // The edict repeated for another noun: Invoke Despair's "target
            // opponent sacrifices a creature of their choice. If they can't, they
            // lose 2 life and you draw a card. Then repeat this process for an
            // enchantment and a planeswalker" (Removal and Disenchant by hand,
            // 2026-10-22), the edict of Pick Your Poison and Gaius van Baelsar
            // read for the second noun. The only card that says it (1 of 1
            // tagged), so the wording is unique.
            Rx(@"\brepeat this process for an? (?:artifact|enchantment)\b"),
            // …and the TYPE chosen rather than the permanent: "Choose artifact or
            // enchantment. Destroy all permanents of the chosen type" (Season of
            // Gathering, 2026-10-16).
            Rx(@"choose (?:artifact|enchantment)[\w ,]{0,25}\. (?:destroy|exile) all permanents of the chosen type"),
            // A tuck answers one too: "the owner of target artifact or
            // enchantment an opponent controls SHUFFLES IT INTO their library"
            // (Cathartic Parting, 2026-10-16).
            Rx(@"target " + DisenchantNoun + @"[^.\n]{0,40}shuffles? it into"),
            // …and so does the BOTTOM of the library, which is gone for good as the
            // shuffle is: Mystic Repeal's "put target enchantment on the bottom of
            // its owner's library", Disenchant by hand (11-13), ruled 2026-11-24
            // ("in fondo al grimorio = via per sempre"). A CARD in a graveyard is
            // blanked before the patterns are asked (Keeper of the Cadence, 0 of 1
            // reviewed). Counted broad, "put target artifact/enchantment … on the
            // bottom of its owner's library": 1 reviewed tagged, 1 untagged (that
            // graveyard card); Banishing Stroke, Hide // Seek and Natural
            // Obsolescence, unreviewed, follow. NOT any permanent put on the bottom:
            // "on the bottom of its owner's library" alone is 1 reviewed card tagged
            // of 27 (Eternal Isolation, The Spot's Portal Removal, Ether Well and
            // Rona's Vortex Bounce), measured 2026-11-24 and rejected.
            Rx(@"\bput (?:up to \w+ )?target (?:[\w '\-]{1,24}, ){0,2}" + DisenchantNoun + @"[^.\n]{0,20}\bon the bottom of its owner's library"),
        ];

        /// <summary>A CARD in a graveyard is graveyard hate, not an answer to a
        /// permanent: "exile target artifact card from a graveyard" (Grave
        /// Robbers), "exile target enchantment, instant, or sorcery card … from
        /// an opponent's graveyard" (Saruman of Many Colors). 0 of 31 reviewed
        /// cards that say it are tagged for it (2026-10-16). Blanked on the line
        /// before the patterns are asked.
        /// <para>
        /// ALL the cards of a kind are the same, read 2026-12-12 on Saprazzan
        /// Bailiff ("exile all artifact and enchantment cards from all
        /// graveyards", Regrowth by hand through its other line): a card in a
        /// graveyard is not a permanent. Counted broad, "destroy or exile all …
        /// cards from a graveyard": 0 of 10 reviewed tagged Disenchant (Cry of
        /// the Carnarium, Decree of Annihilation, Shadow of the Enemy, Kaya,
        /// Geist Hunter, Yggdrasil, Rebirth Engine …). The words in front of
        /// "cards" may not say "from": a sweep of the battlefield and the
        /// graveyards in one line (Decree of Annihilation) is read as before.
        /// </para></summary>
        private static readonly Regex TargetCardInAGraveyard = Rx(
            @"target [^.\n]{0,60}?\bcards?\b[^.\n]{0,60}?from (?:a|an opponent's|your|that player's|their|target player's) graveyard"
            + @"|\b(?:destroy|exile) (?:all|each) (?:(?!\bfrom\b)[\w ,'\-]){0,60}?\bcards?\b[^.\n]{0,20}?from (?:all|each|a|an opponent's|your|that player's|their) graveyards?");

        /// <summary>A sweeper that happens to name artifacts is Wipe: Jokulhaups,
        /// Nevinyrral's Disk, Ultima and Death Begets Life all take the creatures
        /// in the same breath and the human tags none of them Disenchant, while
        /// every mass Disenchant that IS tagged — Shatterstorm, Tranquility,
        /// Serenity, Seeds of Innocence — leaves creatures alone.
        /// <para>
        /// The creature an Aura is attached to is not swept: "destroy all Auras and
        /// Equipment attached to target creature" (Strip Bare) leaves it where it
        /// is, read with the 2026-11-10 Aura ruling.
        /// </para></summary>
        private static readonly Regex SweepsCreaturesToo = Rx(
            @"(?:destroy|exile) (?:all|each)[\w ,'\-]{0,40}(?<!attached to (?:a|an|target) )creatures?\b");

        /// <summary>Exile that hands the card straight back is a blink, not an
        /// answer: Hide on the Ceiling and Explosive Getaway both "return … to the
        /// battlefield … at the beginning of the next end step".
        /// <para>
        /// "Exile … UNTIL THIS LEAVES THE BATTLEFIELD" deliberately does NOT
        /// appear here, although it was tried. The O-ring family splits on what it
        /// names, not on the exile coming back: Mystical Tether, Detention Chariot
        /// and Trapped in the Screen all say "exile target ARTIFACT or creature"
        /// and the human tags all three, while Web Up, Seam Rip, White Auracite
        /// and Perilous Snare say "target nonland permanent" and are tagged
        /// RemovePermanent instead — and the noun above already refuses to reach a
        /// generic permanent. Vetoing the wording cost those three and bought only
        /// Earth Kingdom Jailer, which names an artifact and was then tagged here
        /// by hand too (2026-10-15).
        /// </para>
        /// <para>
        /// "Return THOSE CARDS" is the same blink, read 2026-11-30: Ghostly
        /// Flicker's "Exile two target artifacts, creatures, and/or lands you
        /// control, then return those cards to the battlefield" (Protection,
        /// unreviewed) was proposed Disenchant. It was the one card in the store
        /// with this wording and a Disenchant proposal.
        /// </para></summary>
        private static readonly Regex ExileThatComesBack = Rx(
            @"return (?:it|them|the exiled cards?|that card|those cards)[\w ,'\-]{0,40}to the battlefield");

        /// <summary>Destroying your own is never an answer: Rats of Rath reads
        /// "destroy target artifact, creature, or land you control".
        /// <para>
        /// "You control" after "ATTACHED TO" is the creature's, not the Aura's:
        /// Miracle Worker's "destroy target Aura attached to a creature you
        /// control" takes the opponent's Pacifism off your creature (ruled
        /// 2026-11-10).
        /// </para></summary>
        private static readonly Regex DisenchantsYourOwn = Rx(
            @"(?:destroy|exile) (?:up to \w+ |another |x |\d+ )?target(?:(?!attached to\b)[\w ,'\-]){0,40}you control");
    }
}
