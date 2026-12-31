namespace ScatoloneDownloader.Mtg
{
    internal class CardAnalyzer
    {
        /// <summary>The colour categories grouped as the category analysis shows them
        /// (the stats page's by-category tables and their Markdown twin), in
        /// display order. The one list both read.</summary>
        internal static readonly (string Label, string[] Categories)[] CategoryGroups =
        [
            ("Monocolor", ["W", "U", "B", "R", "G"]),
            ("Guilds (2-Color)", ["WU", "UB", "BR", "RG", "GW", "WB", "UR", "BG", "RW", "GU"]),
            ("Shards & Wedges (3-Color)", ["WUB", "UBR", "BRG", "RGW", "GWU", "WBG", "URW", "BUG", "RWB", "GUR"]),
            ("4-5 Colors & Colorless", ["4_5_Colors", "Colorless"]),
        ];

        // Every effect in declared order, without None. Read once: the counts below
        // walk it per card, and Enum.GetValues allocates a fresh array each call.
        private static readonly CardEffect[] AllEffects = Enum.GetValues<CardEffect>().Where(flag => flag != CardEffect.None).ToArray();

        /// <summary>
        /// Answers-vs-targets groups. Each target set is what the group's flags can
        /// actually hit, not what the card happens to be: creature answers
        /// (Removal, RemovePermanent, Wipe, and the soft ones Pacify, Bounce, Steal)
        /// aim at the non-land creatures. Disenchant's own definition sends artifact
        /// CREATURES to Removal, so the artifact/enchantment group aims only at the
        /// NON-creature artifacts and enchantments. Counterspells aim at spells
        /// cast, which no card count can stand for, hence no target. Land
        /// destruction aims at the analysed non-basic lands.
        /// </summary>
        private static readonly (string Label, CardEffect Effects, AnswerTargets Targets)[] AnswerGroupDefinitions =
        [
            ("Creature removal", CardEffect.Removal | CardEffect.RemovePermanent | CardEffect.Wipe, AnswerTargets.Creatures),
            ("Soft creature answers", CardEffect.Pacify | CardEffect.Bounce | CardEffect.Steal, AnswerTargets.Creatures),
            ("Artifact/enchantment removal", CardEffect.Disenchant | CardEffect.RemovePermanent, AnswerTargets.NonCreatureArtifactsAndEnchantments),
            ("Counterspells", CardEffect.Counter, AnswerTargets.None),
            ("Land destruction", CardEffect.LandDestruction, AnswerTargets.Lands),
        ];

        private enum AnswerTargets
        {
            None,
            Creatures,
            NonCreatureArtifactsAndEnchantments,
            Lands,
        }

        private readonly List<Card> analyzedCards;

        // Rating-2 cards, kept apart from the pool metrics — they are candidates,
        // not pool.
        private readonly List<Card> benchCards;

        internal CardAnalyzer(List<Card> cards)
            : this(cards, [])
        {
        }

        internal CardAnalyzer(List<Card> cards, List<Card> bench)
        {
            analyzedCards = cards ?? [];
            benchCards = bench ?? [];
        }

        /// <summary>Builds an analyzer over the active pool only — <see cref="RatingTier.Pool"/>
        /// and no Banned/Reference/Jolly/Heirloom status — so the cube analysis matches what the
        /// tagger's pool surfaces (and the <see cref="CardStatus"/> doc), plus the
        /// <see cref="RatingTier.Bench"/> cards for the availability appendix. The
        /// tier boundaries come from <see cref="RatingTierClassifier"/> rather than
        /// a literal, so the analysis can never disagree with the tagger or
        /// metadata storage about where a rating belongs. The plain constructor
        /// analyzes whatever it is given, which the <c>analyze</c> command relies on
        /// (a list's cards count whatever their rating or status).</summary>
        internal static CardAnalyzer ForPool(IEnumerable<Card> cards)
        {
            List<Card> normal = (cards ?? []).Where(c => c.Status == CardStatus.None).ToList();

            return new CardAnalyzer(
                normal.Where(c => RatingTierClassifier.Classify(c.Rating) == RatingTier.Pool).ToList(),
                normal.Where(c => RatingTierClassifier.Classify(c.Rating) == RatingTier.Bench).ToList());
        }

        /// <summary>Maps a <see cref="Card.ColorCategory"/> to its effect column:
        /// mono colours and Colorless map to themselves, every other bucket
        /// (guilds, shards, wedges, 4-5 colours) to "Multi".</summary>
        internal static string EffectColumn(string colorCategory)
        {
            return colorCategory switch
            {
                "W" or "U" or "B" or "R" or "G" or "Colorless" => colorCategory,
                _ => "Multi",
            };
        }

        /// <summary>The identity columns a card counts in: each of its W/U/B/R/G
        /// letters, or "Colorless" when it has none. Never "Multi".</summary>
        private static List<string> IdentityColumns(Card card)
        {
            List<string> colours = card.ColorIdentity
                .Where(c => c is "W" or "U" or "B" or "R" or "G")
                .Distinct()
                .ToList();

            return colours.Count > 0 ? colours : ["Colorless"];
        }

        /// <summary>The same analysis over the bench (rating-2) cards of this analyzer
        /// instead of the pool, so the stats page and its Markdown twin
        /// report the bench with exactly the same code.</summary>
        internal AnalysisReport AnalyzeBench()
        {
            return new CardAnalyzer(benchCards).Analyze();
        }

        internal AnalysisReport Analyze()
        {
            List<Card> cards = analyzedCards.Where(c => !c.IsBasicLand && string.IsNullOrEmpty(c.Tag)).ToList();
            List<Card> lands = cards.Where(c => c.MacroType == MacroType.Land).ToList();
            List<Card> nonLands = cards.Where(c => c.MacroType != MacroType.Land).ToList();
            List<Card> creatures = nonLands.Where(IsCreature).ToList();
            List<IGrouping<string, Card>> categories = nonLands.GroupBy(c => c.ColorCategory).ToList();

            return new AnalysisReport
            {
                TotalCards = nonLands.Count,
                LandCount = lands.Count,
                LandsByCategory = CountByCategory(lands),
                MacroTypeCounts = CountByMacroType(cards),
                ColorCategoryCounts = CountByCategory(nonLands),
                RatingTiers = nonLands.Where(c => c.Rating >= 3).CountBy(c => (c.ColorCategory, c.Rating)).ToDictionary(),
                CurveByMacroType = CurveByMacroType(nonLands),

                AverageCmc = Average(nonLands, c => c.Cmc),
                GlobalPipDensity = Average(nonLands, c => c.ManaPips),

                MacroTypeByCategory = categories.ToDictionary(g => g.Key, CountByMacroType),
                CmcByCategory = categories.ToDictionary(g => g.Key, CountByCmc),
                CreatureCmcByCategory = categories.ToDictionary(g => g.Key, g => CountByCmc(g.Where(IsCreature))),
                AverageCmcPerCategory = categories.ToDictionary(g => g.Key, g => Average(g, c => c.Cmc)),
                AverageCreatureCmcPerCategory = categories.ToDictionary(g => g.Key, g => Average(g.Where(IsCreature), c => c.Cmc)),
                PipDensityPerCategory = categories.ToDictionary(g => g.Key, g => Average(g, c => c.ManaPips)),

                EffectCounts = AllEffects.ToDictionary(flag => flag, flag => nonLands.Count(c => c.Effects.HasFlag(flag))),
                UntaggedEffectCount = nonLands.Count(IsUntagged),

                CardsByColumn = CountByColumn(nonLands, SingleColumn),
                ReviewedByColumn = CountByColumn(nonLands.Where(c => c.Reviewed), SingleColumn),
                UntaggedByColumn = CountByColumn(nonLands.Where(IsUntagged), SingleColumn),
                EffectCountsByColumn = CountByColumnAndKey(nonLands, SingleColumn, EffectsOf),

                CardsByIdentity = CountByColumn(nonLands, IdentityColumns),
                ReviewedByIdentity = CountByColumn(nonLands.Where(c => c.Reviewed), IdentityColumns),
                UntaggedByIdentity = CountByColumn(nonLands.Where(IsUntagged), IdentityColumns),
                EffectCountsByIdentity = CountByColumnAndKey(nonLands, IdentityColumns, EffectsOf),

                AnswerGroups = CountAnswerGroups(nonLands, lands.Count),

                CreatureCount = creatures.Count,
                CreatureByCost = CostBucket.All.ToDictionary(b => b, b => CreatureRow(creatures.Where(c => CostBucket.Of(c.Cmc) == b).ToList())),
                CreaturesMv2 = creatures.Count(c => c.Cmc <= 2),
                AggressiveTwoDrops = creatures.Count(c => c.Cmc <= 2 && ThresholdPower(c) >= 2),
                MvThreePowerThree = creatures.Count(c => c.Cmc <= 3 && ThresholdPower(c) >= 3),
                CreatureCurveByColumn = CountByColumnAndKey<string>(creatures, SingleColumn, c => [CostBucket.Of(c.Cmc)]),
                CreatureCurveByIdentity = CountByColumnAndKey<string>(creatures, IdentityColumns, c => [CostBucket.Of(c.Cmc)]),
            };
        }

        private static bool IsCreature(Card card) => card.MacroType == MacroType.Creature;

        private static bool IsUntagged(Card card) => card.Effects == CardEffect.None;

        private static IEnumerable<CardEffect> EffectsOf(Card card) => AllEffects.Where(flag => card.Effects.HasFlag(flag));

        /// <summary>The one column of <see cref="EffectColumn"/>, in the shape the column
        /// counts take, like <see cref="IdentityColumns"/>.</summary>
        private static List<string> SingleColumn(Card card) => [EffectColumn(card.ColorCategory)];

        /// <summary>The average over the cards, 0 when there are none.</summary>
        private static double Average(IEnumerable<Card> cards, Func<Card, double> value) => cards.Select(value).DefaultIfEmpty(0).Average();

        private static Dictionary<string, int> CountByCategory(IEnumerable<Card> cards) => cards.CountBy(c => c.ColorCategory).ToDictionary();

        private static Dictionary<double, int> CountByCmc(IEnumerable<Card> cards) => cards.CountBy(c => c.Cmc).ToDictionary();

        /// <summary>Every type is present, with 0 when no card has it.</summary>
        private static Dictionary<MacroType, int> CountByMacroType(IEnumerable<Card> cards)
        {
            Dictionary<MacroType, int> counts = Enum.GetValues<MacroType>().ToDictionary(type => type, _ => 0);
            foreach (Card card in cards)
            {
                counts[card.MacroType]++;
            }

            return counts;
        }

        /// <summary>Every type is present, with an empty curve when no card has it.</summary>
        private static Dictionary<MacroType, Dictionary<string, int>> CurveByMacroType(List<Card> cards) =>
            Enum.GetValues<MacroType>().ToDictionary(
                type => type,
                type => cards.Where(c => c.MacroType == type).CountBy(c => CostBucket.Of(c.Cmc)).ToDictionary());

        /// <summary>A card counts once in each of its columns.</summary>
        private static Dictionary<string, int> CountByColumn(IEnumerable<Card> cards, Func<Card, IEnumerable<string>> columnsOf) =>
            cards.SelectMany(columnsOf).CountBy(column => column).ToDictionary();

        /// <summary>[column][key] = cards. A card counts once for each of its keys, in each of
        /// its columns.</summary>
        private static Dictionary<string, Dictionary<TKey, int>> CountByColumnAndKey<TKey>(
            IEnumerable<Card> cards, Func<Card, IEnumerable<string>> columnsOf, Func<Card, IEnumerable<TKey>> keysOf)
            where TKey : notnull
        {
            Dictionary<string, Dictionary<TKey, int>> counts = [];
            foreach (Card card in cards)
            {
                foreach (string column in columnsOf(card))
                {
                    foreach (TKey key in keysOf(card))
                    {
                        AddOne(counts, column, key);
                    }
                }
            }

            return counts;
        }

        private static void AddOne<TKey>(Dictionary<string, Dictionary<TKey, int>> counts, string column, TKey key)
            where TKey : notnull
        {
            if (!counts.TryGetValue(column, out Dictionary<TKey, int>? byKey))
            {
                byKey = [];
                counts[column] = byKey;
            }

            byKey[key] = byKey.GetValueOrDefault(key, 0) + 1;
        }

        private static List<AnswerGroupCount> CountAnswerGroups(List<Card> nonLands, int landCount)
        {
            List<AnswerGroupCount> groups = [];
            foreach ((string label, CardEffect effects, AnswerTargets targets) in AnswerGroupDefinitions)
            {
                List<Card> answers = nonLands.Where(c => (c.Effects & effects) != CardEffect.None).ToList();

                groups.Add(new AnswerGroupCount
                {
                    Label = label,
                    Effects = effects,
                    Targets = CountTargets(targets, nonLands, landCount),
                    ByColumn = CountByColumn(answers, SingleColumn),
                    ByIdentity = CountByColumn(answers, IdentityColumns),
                    Total = answers.Count,
                });
            }

            return groups;
        }

        private static int? CountTargets(AnswerTargets targets, List<Card> nonLands, int landCount)
        {
            return targets switch
            {
                AnswerTargets.Creatures => nonLands.Count(IsCreature),
                AnswerTargets.NonCreatureArtifactsAndEnchantments => nonLands.Count(IsNonCreatureArtifactOrEnchantment),
                AnswerTargets.Lands => landCount,
                _ => null,
            };
        }

        private static bool IsNonCreatureArtifactOrEnchantment(Card card)
        {
            return !IsCreature(card)
                && (card.TypeLine.Contains("Artifact", StringComparison.Ordinal)
                    || card.TypeLine.Contains("Enchantment", StringComparison.Ordinal));
        }

        private static CreatureCostRow CreatureRow(List<Card> creatures)
        {
            List<int> powers = creatures.Select(c => CreatureStats.ParseStat(c.Power)).OfType<int>().ToList();
            List<int> toughnesses = creatures.Select(c => CreatureStats.ParseStat(c.Toughness)).OfType<int>().ToList();

            return new CreatureCostRow
            {
                Creatures = creatures.Count,
                PowerSum = powers.Sum(),
                PowerCount = powers.Count,
                ToughnessSum = toughnesses.Sum(),
                ToughnessCount = toughnesses.Count,
                Evasive = creatures.Count(CreatureStats.IsEvasive),
                Haste = creatures.Count(CreatureStats.IsHaste),
                Defender = creatures.Count(CreatureStats.IsDefender),
            };
        }

        /// <summary>A variable power counts as 0 in the thresholds.</summary>
        private static int ThresholdPower(Card card) => CreatureStats.ParseStat(card.Power) ?? 0;
    }
}
