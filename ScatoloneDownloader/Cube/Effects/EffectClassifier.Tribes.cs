using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// How a creature type is told from any other capital letter. Several tags read these. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private const string NotATribe =
            @"(?!(?:All|Each|Other|Those|These|Target|Attacking|Blocking|Untapped|Tapped|Enchanted|Equipped"
            + @"|Then|When|Whenever|If|And|But|Your|Their|Creature|Permanent|Token|Legendary|Multicolored"
            + @"|Colorless|White|Blue|Black|Red|Green|Artifact|Enchantment|Land|Non[\w-]*)s?\b)";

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

        // A reanimation or a cheat only a creature TYPE can use is neither tag,
        // ruled 2026-10-15 ("Reanimate e Cheat non dovrebbero contare" for the
        // tribal ones): a Pirate card back from the graveyard (Admiral Brass),
        // a Goblin card out of the hand (Goblin Wizard), Dragon spells cast free
        // (Dracogenesis), one that shares a creature type (Call to the
        // Kindred), and — asked with Kiora — one behind a tribal trigger: its
        // trigger and its look at the top are one sentence. Before it the hand
        // had tagged 7 such Reanimates and 6 such Cheats, all handed back. An
        // EXCLUSION is no tribe — Junji's "non-Dragon creature card" keeps
        // Reanimate. Nor, from 2026-10-30, is a type CHOSEN as the card enters
        // or resolves ("Se scegli tu il tipo quando gioco la carta è diverso da
        // un tribale fisso", in every tag): From the Rubble is Reanimate and
        // Belbe's Portal a Cheat again.
        // NB case-SENSITIVE: the type is what is capitalised, as for the tribal
        // pump and shield (NotATribe, NotACardType). The subtypes of the other
        // card types that these cards name are refused as well: an Aura
        // (Academy Researchers), an Equipment (Stoneforge Mystic), a Vehicle
        // (Fire Nation Salvagers), a Spacecraft — "creature or Spacecraft card"
        // is any creature (Scrounge for Eternity) — and a Cave (Glimpse the
        // Core). A "Saga card" was read as a type like a tribe, which is what the
        // hand had on Rydia, Summoner of Mist, until it was RULED 2026-11-06
        // ("Saga non è tribale"): the tribe is a creature type, the one a tribal
        // deck is built around, and a Saga is an enchantment as a Vehicle is an
        // artifact. Rydia's "return target Saga card … from your graveyard to the
        // battlefield" is Reanimate.
        private const string NotAnotherKindOfSubtype =
            @"(?!(?:Aura|Equipment|Vehicle|Spacecraft|Cave|Saga)s?\b)";

        // Nor the VERB that opens a sentence: Sarevok's Tome's "{3}, {T}: Exile
        // cards from the top of your library until you exile a nonland card"
        // read as a tribe called Exile and lost its Cheat (2026-10-16).
        private const string NotAVerb =
            @"(?!(?:Exile|Reveal|Return|Discard|Cast|Play|Put|Mill)\b)";

        private const string ACreatureType = @"(?<![Nn]on-)\b" + NotATribe + NotACardType + NotAnotherKindOfSubtype + NotAVerb + @"[A-Z][\w'-]+";

        // A LIST of types is a tribe as well, read 2026-11-03: Dr. Eggman's "a
        // Construct, Robot, or Vehicle card from your hand", untagged by hand on
        // 10-26 (the opponent chooses, too).
        private const string TribalCardWording =
            ACreatureType + @"(?:(?:,(?: or| and)?| or| and) [A-Z][\w'-]+)*" + @" (?:creature |permanent )?(?:cards?|spells?)\b"
            + @"|\bcreature cards? that shares? a creature type\b";

        private static readonly Regex TribalCard = new(TribalCardWording, RegexOptions.CultureInvariant);

        // …unless the same sentence names a card ANY creature could be: Thwart
        // the Grave returns "target creature card and up to one target Cleric,
        // Rogue, Warrior, or Wizard creature card", and the first is a
        // reanimation.
        private static readonly Regex UnrestrictedCard = Rx(@"\bcreature cards?\b");

        private static readonly Regex OneSentence = new(@"[^.\n]+", RegexOptions.CultureInvariant);

        // The same for an ability only OTHER members of a type pay for, ruled
        // with Kiora ("Vale per ogni Cheat o Reanimate dietro un trigger
        // tribale"): tap five untapped Zombies (Gravespawn Sovereign), sacrifice
        // another Cleric (Shadow-Rite Priest), tap another untapped Merfolk
        // (Meanders Guide). The whole ability line goes, its effect being the
        // next sentence. One creature of the type is no tribe — Slimefoot's
        // "Sacrifice a Saproling" — nor is a type the card makes tokens of
        // itself (Rat King, Verminister's "Sacrifice three Rats").
        private static readonly Regex TribalCost = new(
            @"\b(?:[Tt]ap|Sacrifice) (?:another|two|three|four|five|six|seven|eight|nine|ten|X) (?:untapped )?"
            + @"(?<type>" + ACreatureType + @")[^\n]*",
            RegexOptions.CultureInvariant);

        private static bool MakesTokensOf(string text, string type) =>
            Regex.IsMatch(text, @"\bcreate\b[^.\n]*\b" + Regex.Escape(type.TrimEnd('s')) + @" creature tokens?\b");

        /// <summary>The text without the sentences that reanimate or cheat only
        /// a creature type, and the abilities only that type pays for. See
        /// TribalCard and TribalCost.</summary>
        private static string WithoutTribalRecursion(string text) =>
            OneSentence.Replace(
                TribalCost.Replace(text, cost => MakesTokensOf(text, cost.Groups["type"].Value) ? cost.Value : " "),
                sentence => TribalCard.IsMatch(sentence.Value)
                    && !UnrestrictedCard.IsMatch(TribalCard.Replace(sentence.Value, " ")) ? " " : sentence.Value);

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
    }
}
