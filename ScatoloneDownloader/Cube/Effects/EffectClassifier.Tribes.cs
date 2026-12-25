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
        // Oracle text capitalises a creature type and little else in this slot: these are the other words
        // that can stand there. It copes with plurals that a list of types would miss (Elves).
        // Case-sensitive.
        private const string NotATribe =
            @"(?!(?:All|Each|Other|Those|These|Target|Attacking|Blocking|Untapped|Tapped|Enchanted|Equipped"
            + @"|Then|When|Whenever|If|And|But|Your|Their|Creature|Permanent|Token|Legendary|Multicolored"
            + @"|Colorless|White|Blue|Black|Red|Green|Artifact|Enchantment|Land|Non[\w-]*)s?\b)";

        private const string NotACardType =
            @"(?!(?:Artifact|Land|Planeswalker|Enchantment|Battle|It|They|This|That|He|She|You)s?\b)";

        // A subtype of another card type is no tribe (Stoneforge Mystic's Equipment, Rydia's Saga).
        private const string NotAnotherKindOfSubtype =
            @"(?!(?:Aura|Equipment|Vehicle|Spacecraft|Cave|Saga)s?\b)";

        // Nor the verb that opens a sentence (Sarevok's Tome's "Exile").
        private const string NotAVerb =
            @"(?!(?:Exile|Reveal|Return|Discard|Cast|Play|Put|Mill)\b)";

        private const string ACreatureType = @"(?<![Nn]on-)\b" + NotATribe + NotACardType + NotAnotherKindOfSubtype + NotAVerb + @"[A-Z][\w'-]+";

        // A card only a tribe can use is a payoff this cube does not have, also in a list of types (Dr.
        // Eggman). Not an exclusion ("non-Dragon"), nor a type chosen as you play (Belbe's Portal). The type
        // is told by its capital letter, hence case-sensitive.
        private const string TribalCardWording =
            ACreatureType + @"(?:(?:,(?: or| and)?| or| and) [A-Z][\w'-]+)*" + @" (?:creature |permanent )?(?:cards?|spells?)\b"
            + @"|\bcreature cards? that shares? a creature type\b";

        private static readonly Regex TribalCard = new(TribalCardWording, RegexOptions.CultureInvariant);

        // Any creature will do for this one, so the sentence stays (Thwart the Grave).
        private static readonly Regex UnrestrictedCard = Rx(@"\bcreature cards?\b");

        private static readonly Regex OneSentence = new(@"[^.\n]+", RegexOptions.CultureInvariant);

        // Paid with other members of the tribe (Gravespawn Sovereign). One is no tribe (Slimefoot), nor is a
        // type the card makes itself (Rat King).
        private static readonly Regex TribalCost = new(
            @"\b(?:[Tt]ap|Sacrifice) (?:another|two|three|four|five|six|seven|eight|nine|ten|X) (?:untapped )?"
            + @"(?<type>" + ACreatureType + @")[^\n]*",
            RegexOptions.CultureInvariant);

        private static bool MakesTokensOf(string text, string type) =>
            Regex.IsMatch(text, @"\bcreate\b[^.\n]*\b" + Regex.Escape(type.TrimEnd('s')) + @" creature tokens?\b");

        // /// <summary>The text without what only a tribe can use: the sentences of <see cref="TribalCard"/>
        // and the /// abilities of <see cref="TribalCost"/>.</summary>
        private static string WithoutTribalRecursion(string text) =>
            OneSentence.Replace(
                TribalCost.Replace(text, cost => MakesTokensOf(text, cost.Groups["type"].Value) ? cost.Value : " "),
                sentence => TribalCard.IsMatch(sentence.Value)
                    && !UnrestrictedCard.IsMatch(TribalCard.Replace(sentence.Value, " ")) ? " " : sentence.Value);

        // A lord can follow a cost, a condition or an ability word (Scuttletide).
        private const string ClauseStart = @"(?:^|\n|\. |: |, |— )";

        // A state in front leaves it a tribe (Gornog's "Attacking Warriors"); alone it is none (Weakstone).
        private const string StateBeforeATribe = @"(?:[Aa]ttacking |[Bb]locking |[Uu]ntapped |[Tt]apped )?";
    }
}
