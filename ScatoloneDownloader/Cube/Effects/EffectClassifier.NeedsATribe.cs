using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// What only a deck of one creature type can use, taken off the tags a card has. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private const CardEffect TribalPayoffs =
            CardEffect.Burn | CardEffect.Removal | CardEffect.CardAdvantage | CardEffect.LifeGain;

        /// <summary>The tags the card still earns without the abilities that need a tribe.</summary>
        private static CardEffect WithoutWhatNeedsATribe(Card card, string text, CardEffect found)
        {
            string open = NeedsATribe.Replace(text, m => TurnsItselfOn(card, text, m) ? m.Value : " ");
            string unpaid = PaysForATribe.Replace(open, m => TurnsItselfOn(card, text, m) ? m.Value : " ");
            string unpumped = PumpsATribeItMakes(text)
                ? open
                : PumpsATribe.Replace(open, m => BecomesOne(text, m) ? m.Value : " ");

            CardEffect kept = EarnedBy(card, text, open, found);
            CardEffect payoffs = EarnedBy(card, text, unpaid, found);
            CardEffect pumps = EarnedBy(card, text, unpumped, found);

            // The rule is Burn's, on damage, and Removal follows it: a -1/-1 on the same trigger stays
            // (Harald Unites the Elves).
            if (!found.HasFlag(CardEffect.Burn) || payoffs.HasFlag(CardEffect.Burn))
            {
                payoffs |= kept & CardEffect.Removal;
            }

            return found & ((kept & ~(TribalPayoffs | CardEffect.Buff)) | (payoffs & TribalPayoffs) | (pumps & CardEffect.Buff));
        }

        private static CardEffect EarnedBy(Card card, string text, string withoutTheTribe, CardEffect found) =>
            withoutTheTribe == text ? found : Classify(new OneAbility(card, withoutTheTribe));

        // The capital letter tells a type, so what follows is case-sensitive.
        private const string OneTribe =
            @"(?!(?:" + NotACreatureType + @")s?\b|(?:The|Modified|Face-down)\b)" + ACreatureType + @"(?: Spawn\b)?";

        // The list is read whole, hence the atomic group. It is no tribe when it goes on to a card type
        // (HYDRA Assault Robot), when it is a planeswalker's name (Liliana's Triumph), or when it is the
        // opponent's (Hansk, Slayer Zealot).
        private const string SomeTribes =
            @"(?<tribes>(?>" + OneTribe + @"(?:(?:,? or|,? and|,) (?:an? )?" + OneTribe + @")*))"
            + @"(?!,? (?:and/)?or (?:artifact|" + NotACreatureType + @")s?\b"
            + @"| planeswalker| an opponent controls)";

        private const string StartOfTheSentence = @"(?:""[^""\n]*""|[^.\n""])*\b";

        private const string RestOfTheSentence = @"(?:""[^""\n]*""|[^.\n""])*\.?";

        // Of any tag: a condition on the board (Arterial Flow) or on the creature itself (Avacyn's Collar), a
        // cost only several members pay (Catapult Master).
        private static readonly Regex NeedsATribe = new(
            StartOfTheSentence + @"(?:[Ii]f|[Aa]s long as) you (?:control|revealed) "
            + @"(?<other>another|an?) (?:nontoken )?" + SomeTribes + RestOfTheSentence
            + @"|" + StartOfTheSentence + @"(?:[Ii]f|[Aa]s long as) (?:it|(?:that|equipped) creature)(?: is| was|'s) an? "
            + SomeTribes + @"(?! card)" + RestOfTheSentence
            + @"|^[^:\n]*\b(?:[Tt]ap|[Ss]acrifice) (?<other>another|two|three|four|five|six|seven|eight|nine|ten|X) (?:untapped )?"
            + SomeTribes + @"[^:\n]*:[^\n]*",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // Damage, life or cards when a member does something (Mary Jane Watson) or is cast (Kiora, Sovereign
        // of the Deep), a member looked for among the first cards (Winota, Joiner of Forces), lifelink lent
        // to the tribe (Sokka's Charge).
        private static readonly Regex PaysForATribe = new(
            @"^(?:[^—\n]{1,40}— )?Whenever (?:(?<other>another|an?|one or more(?: other)?) (?:nontoken )?" + SomeTribes
            + @"|(?<card>you cast|(?:a player|an opponent) casts) an? " + SomeTribes + @" (?:creature )?spell)\b[^\n]*"
            + @"|^[^\n]*\b(?:[Rr]eveal|[Pp]ut) (?:an?|any number of) " + SomeTribes
            + @" (?:creature )?(?<card>cards?) from among [^\n]*"
            + @"|" + ClauseStart + SomeTribes + @"(?: creatures)? you control (?:and [\w ]+ )?have [^.\n]*\blifelink\b[^.\n]*",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        private const string GetsBigger =
            @" (?:gains? [\w ,]+ and )?(?:gets? \+|gains? double strike)[^.\n]*";

        // The pump only a tribe gets, in the words TribalPump does not read: two lords in a sentence (Death
        // Baron), the creature with its tribe, the tribe after the noun, one target, a counter, the member
        // that sets the trigger off.
        private static readonly Regex PumpsATribe = new(
            ClauseStart + @"(?:then |you may have )?(?:" + OneTribe + @" (?:creatures|you control) and )?(?:this creature and )?"
            + @"(?:[Aa]ll |[Ee]ach )?(?:[Oo]ther )?" + StateBeforeATribe
            + @"(?:creatures? (?:you control )?that(?:'s| are) (?:an? )?(?:Food or an? )?)?" + SomeTribes
            + @"(?: creatures?)?(?: you control)?" + GetsBigger
            + @"|\b[Tt]arget " + SomeTribes
            + @"(?: creature)?(?: you control)?(?:\. If it's a creature, it)?" + GetsBigger
            + @"|\bcounters? on (?:each of )?(?:up to \w+ )?(?:each |another )?(?:other )?(?:target )?(?:other )?" + SomeTribes + @"\b[^.\n]*"
            + @"|\bWhenever an? " + SomeTribes + @" [^,\n]*, (?:it|that [\w']+) gets \+[^.\n]*",
            RegexOptions.CultureInvariant | RegexOptions.Multiline);

        // The card makes the tribe, or is of it and does not ask for another (Locthwain Lancer). A card is
        // not on the battlefield, so there it is always another one.
        private static bool TurnsItselfOn(Card card, string text, Match tribal)
        {
            if (tribal.Groups["card"].Success)
            {
                return false;
            }

            bool isIt = !ForMoreThanItself.IsMatch(tribal.Groups["other"].Value)
                && Types(tribal).Any(type => Regex.IsMatch(card.TypeLine ?? string.Empty, @"\b" + OneOrMore(type) + @"\b"));

            return isIt || MakesIt(text, tribal);
        }

        private static bool MakesIt(string text, Match tribal)
        {
            // A type handed out for the tribe's own cost comes too late (Captivating Vampire).
            string makers = tribal.Value.Contains("becomes", StringComparison.Ordinal) ? Without(tribal, text) : text;
            bool nontoken = tribal.Value.Contains("nontoken", StringComparison.Ordinal);

            return !nontoken && Types(tribal).Any(type => MakesTheTribe(makers, type));
        }

        // The pump of a type the card itself becomes is its own (Mishra's Factory). The rest is the tribe's,
        // also when the card is of it or makes it (Krenko, Baron of Tin Street).
        private static bool BecomesOne(string text, Match tribal) =>
            Types(tribal).Any(type => Regex.IsMatch(Without(tribal, text), @"\bbecomes an? [^.\n]*\b" + OneOrMore(type) + @"\b"));

        private static string Without(Match tribal, string text) =>
            text.Replace(tribal.Value, " ", StringComparison.Ordinal);

        private static IEnumerable<string> Types(Match tribal) =>
            ACapitalisedWord.Matches(tribal.Groups["tribes"].Value).Select(word => word.Value);

        private static readonly Regex ACapitalisedWord = new(@"\b[A-Z][\w'-]+", RegexOptions.CultureInvariant);

        private static readonly Regex ForMoreThanItself = Rx(@"other|^(?:two|three|four|five|six|seven|eight|nine|ten|X)\b");
    }
}
