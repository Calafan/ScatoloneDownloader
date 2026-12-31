using System.Text.RegularExpressions;

using ScatoloneDownloader.Json.Cards;

namespace ScatoloneDownloader.Mtg
{
    /// <summary>
    /// A Scryfall card as data. Filtering, imaging, and download/output behavior
    /// live in their own components; this type only holds the card's fields and
    /// the small derived facts (<see cref="IsBasicLand"/>) read across the app.
    /// </summary>
    public abstract partial class Card
    {
        internal static readonly List<string> BasicLandTypes =
        [
            "Plains",
            "Island",
            "Swamp",
            "Mountain",
            "Forest",
            "Wastes",
            "Snow-Covered Plains",
            "Snow-Covered Island",
            "Snow-Covered Swamp",
            "Snow-Covered Mountain",
            "Snow-Covered Forest"
        ];

        internal string Name { get; init; }
        internal string Id { get; init; }

        /// <summary>Scryfall <c>oracle_id</c>: stable across printings, unlike
        /// <see cref="Id"/> (printing-specific). Used as the key for cube
        /// evaluation metadata so re-downloads that match a different printing
        /// still resolve to the same card.</summary>
        internal string OracleId { get; init; }
        internal string Language { get; init; }
        internal string Layout { get; init; }

        internal DateTime ReleasedAt { get; init; }

        internal string TypeLine { get; init; }

        /// <summary>Rules text. For a double-faced card the per-face texts are
        /// joined (top-level <c>oracle_text</c> is usually empty there). Input for
        /// <see cref="Cube.EffectClassifier"/>; empty when Scryfall omits it.</summary>
        internal string OracleText { get; init; }

        /// <summary>Scryfall keyword abilities (e.g. "Flash", "Hexproof",
        /// "Flying"). Cheap structured signal alongside <see cref="OracleText"/>
        /// for classification. Never null (empty when absent).</summary>
        internal List<string> Keywords { get; init; }

        /// <summary>Scryfall <c>power</c>, a string ("3", "*", "1+*", "-1", "X"): the
        /// top-level field, else the FRONT face's (never "the first face that has
        /// one"), else empty. Read it through <see cref="CreatureStats.ParseStat"/>.</summary>
        internal string Power { get; }

        /// <summary>Scryfall <c>toughness</c>; same rule as <see cref="Power"/>.</summary>
        internal string Toughness { get; }

        internal List<string> Games { get; init; }
        internal List<string> FrameEffects { get; init; }

        /// <summary>Scryfall <c>frame</c>: the edition of the card frame ("1997", "2015").
        /// The legendary crown is a <see cref="FrameEffects"/> entry, not another frame.</summary>
        internal string Frame { get; init; }

        /// <summary>True when the printing exists only in foil, whose scan comes out dull. A
        /// printing with no <c>finishes</c> listed does not count.</summary>
        internal bool IsFoilOnly { get; init; }

        /// <summary>True when Scryfall has no high-resolution scan of the printing (its
        /// <c>image_status</c> says otherwise). A printing with no status does not count.</summary>
        internal bool IsLowResolution { get; init; }

        internal bool Reprint { get; init; }
        internal bool Variation { get; init; }
        internal bool Textless { get; init; }
        internal bool IsBasicLand { get { return !string.IsNullOrEmpty(TypeLine) && TypeLine.Contains("Basic") && TypeLine.Contains("Land"); } }

        internal string Set { get; init; }
        internal string SetName { get; init; }
        internal string SetType { get; init; }

        internal string BorderColor { get; init; }

        internal double Cmc { get; init; }
        internal List<string> ColorIdentity { get; init; }
        internal string ManaCost { get; init; }

        internal List<string> PromoTypes { get; init; }

        /// <summary>Scryfall <c>collector_number</c> (may carry letters or a star, e.g. "12a", "★").</summary>
        internal string CollectorNumber { get; init; }

        /// <summary>Scryfall <c>illustration_id</c>: the same on every printing of one artwork.
        /// Empty when Scryfall lists none.</summary>
        internal string IllustrationId { get; init; }

        /// <summary><c>oracle_id</c> of the first card face; reversible cards carry the
        /// oracle id only on their faces, so <see cref="OracleId"/> is empty for them.
        /// Empty when there are no faces.</summary>
        internal string FirstFaceOracleId { get; init; }

        /// <summary>True when the printing is legal in no format: it has legalities and every
        /// one is "not_legal". Missing or empty legalities are not "never legal".</summary>
        internal bool NeverLegal { get; init; }

        /// <summary>True when the front type line (before " // " and before the " — " subtype
        /// dash) contains the word Dungeon.</summary>
        internal bool IsDungeon { get; init; }

        /// <summary>True when the front type line (before " // " and before the " — " subtype
        /// dash) starts with "Token".</summary>
        internal bool IsTokenType { get; init; }

        /// <summary>True when the front type line is a token type and also says Creature
        /// ("Token Enchantment Creature — Spirit Sorcerer"). A back face does not count:
        /// the Incubator token turns into a creature only on its back.</summary>
        internal bool IsCreatureToken { get; init; }

        /// <summary>True when the front type line is a token type and also says Planeswalker
        /// ("Token Planeswalker — Jace").</summary>
        internal bool IsPlaneswalkerToken { get; init; }

        // --- Cube management fields ------------------------------------------
        // Rating/Status/Effects are the tagger-authored evaluation: loaded from
        // the git-tracked metadata directory's rating-tier files by
        // MetadataJsonSynchronizer (see property docs below), never from image
        // files. MacroType and ColorCategory are derived from Scryfall fields at
        // construction.
        // ManaPips is parsed from ManaCost.

        /// <summary>Cube rating (0 = unrated, 1-5 stars). Loaded from the
        /// metadata directory by <see cref="Cube.MetadataJsonSynchronizer"/>; authored
        /// in the web tagger. Also the field that decides which rating-tier
        /// file (<see cref="Metadata.CubeMetadataStore"/>) the card is stored in.</summary>
        internal int Rating { get; set; }

        /// <summary>Banned/Reference/Jolly/Heirloom pool status. Loaded from the metadata
        /// directory by <see cref="Cube.MetadataJsonSynchronizer"/>; defaults to
        /// <see cref="CardStatus.None"/> (normal pool card).</summary>
        internal CardStatus Status { get; set; } = CardStatus.None;

        /// <summary>Functional effect tags (multi-valued bitset). Loaded from
        /// the metadata directory by <see cref="Cube.MetadataJsonSynchronizer"/>;
        /// defaults to <see cref="CardEffect.None"/> when the card is untagged.</summary>
        internal CardEffect Effects { get; set; } = CardEffect.None;

        /// <summary>True when the metadata entry carries a <c>reviewedAt</c>, i.e. a
        /// human confirmed its tags; false when the effects are only the
        /// classifier's proposal or the card has no entry. Loaded by
        /// <see cref="Cube.MetadataJsonSynchronizer"/>.</summary>
        internal bool Reviewed { get; set; }

        internal MacroType MacroType { get; init; }
        internal string ColorCategory { get; init; }
        internal int ManaPips { get; init; }

        /// <summary>Download sub-folder assigned by the list file being processed
        /// (see <see cref="Cli.Cube.MakeListCommand"/>): the list line's tag, empty
        /// for an untagged line, "Basic Lands" for the basic lands
        /// <see cref="GetManager"/> adds to a list; null for cards that came from a
        /// plain year/set download. <c>analyze</c> leaves out every card whose tag is
        /// not empty.</summary>
        internal string? Tag { get; set; }

        // Scryfall may omit any of these JSON fields, so every one is coalesced:
        // the wire DTO (JsonCard) is nullable by nature, this domain type is not.
        // Text fields fall back to string.Empty and lists to [], matching how the
        // filters already read them (e.g. CardFilter.IsPaperGame counts Games).
        internal Card(JsonCard jsonCard)
        {
            Name = jsonCard.Name ?? string.Empty;
            Id = jsonCard.Id ?? string.Empty;
            OracleId = jsonCard.OracleId ?? string.Empty;
            IllustrationId = jsonCard.IllustrationId ?? string.Empty;
            Language = jsonCard.Language ?? string.Empty;
            Layout = jsonCard.Layout ?? string.Empty;

            // The one field with no sensible fallback: a card without a release
            // date cannot be foldered by year, so fail loudly and name the card.
            ReleasedAt = DateTime.Parse(jsonCard.ReleasedAt
                ?? throw new ArgumentException(
                    $"Card '{jsonCard.Name}' has no released_at.", nameof(jsonCard)));

            TypeLine = ResolveTypeLine(jsonCard);
            OracleText = ResolveOracleText(jsonCard);
            Keywords = jsonCard.Keywords ?? [];

            JsonCardFace? front = jsonCard.CardFaces is { Count: > 0 } cardFaces ? cardFaces[0] : null;
            Power = jsonCard.Power ?? front?.Power ?? string.Empty;
            Toughness = jsonCard.Toughness ?? front?.Toughness ?? string.Empty;

            Games = jsonCard.Games ?? [];

            Reprint = jsonCard.Reprint;
            Variation = jsonCard.Variation;
            Textless = jsonCard.Textless;

            Set = jsonCard.Set ?? string.Empty;
            SetName = jsonCard.SetName ?? string.Empty;
            SetType = jsonCard.SetType ?? string.Empty;

            BorderColor = jsonCard.BorderColor ?? string.Empty;
            FrameEffects = jsonCard.FrameEffects ?? [];
            Frame = jsonCard.Frame ?? string.Empty;
            IsFoilOnly = jsonCard.Finishes is { Count: > 0 } finishes && !finishes.Contains("nonfoil");
            IsLowResolution = jsonCard.ImageStatus is { } imageStatus && imageStatus != "highres_scan";

            Cmc = jsonCard.Cmc;
            ColorIdentity = jsonCard.ColorIdentity ?? [];
            ManaCost = ResolveManaCost(jsonCard);
            PromoTypes = jsonCard.PromoTypes ?? [];

            CollectorNumber = jsonCard.CollectorNumber ?? string.Empty;
            FirstFaceOracleId = jsonCard.CardFaces is { Count: > 0 } faces ? faces[0].OracleId ?? string.Empty : string.Empty;
            NeverLegal = jsonCard.Legalities is { Count: > 0 } legalities
                && legalities.Values.All(value => string.Equals(value, "not_legal", StringComparison.Ordinal));

            string frontType = FrontType(TypeLine);
            IsDungeon = DungeonWord().IsMatch(frontType);
            IsTokenType = frontType.StartsWith("Token", StringComparison.Ordinal);
            IsCreatureToken = IsTokenType && frontType.Contains("Creature", StringComparison.Ordinal);
            IsPlaneswalkerToken = IsTokenType && frontType.Contains("Planeswalker", StringComparison.Ordinal);

            // Derived cube-design fields.
            MacroType = MacroTypeResolver.Resolve(TypeLine);
            ColorCategory = ColorCategoryClassifier.Classify(ColorIdentity);
            ManaPips = ManaPipsParser.CountColoredPips(ManaCost);
        }

        [GeneratedRegex(@"\bDungeon\b")]
        private static partial Regex DungeonWord();

        /// <summary>The type line cut before the first " // " (back face) and then before
        /// the first " — " (subtypes).</summary>
        private static string FrontType(string typeLine)
        {
            int slash = typeLine.IndexOf(" // ", StringComparison.Ordinal);
            string front = slash >= 0 ? typeLine[..slash] : typeLine;
            int dash = front.IndexOf(" — ", StringComparison.Ordinal);

            return dash >= 0 ? front[..dash] : front;
        }

        /// <summary>Rules text for classification: the top-level
        /// <c>oracle_text</c> when present, otherwise the per-face texts joined
        /// (double-faced cards carry their text on the faces, not the top level).</summary>
        private static string ResolveOracleText(JsonCard jsonCard)
        {
            if (!string.IsNullOrEmpty(jsonCard.OracleText))
            {
                return jsonCard.OracleText;
            }

            if (jsonCard.CardFaces == null)
            {
                return string.Empty;
            }

            List<string> faceTexts = [];
            foreach (JsonCardFace face in jsonCard.CardFaces)
            {
                if (!string.IsNullOrEmpty(face.OracleText))
                {
                    faceTexts.Add(face.OracleText);
                }
            }

            return string.Join("\n", faceTexts);
        }

        /// <summary>The top-level <c>type_line</c> when present, otherwise the per-face
        /// type lines joined with " // ", the way Scryfall writes it for the other
        /// multi-face layouts (reversible cards carry it only on the faces, so the
        /// Jurassic World double basics read as basic lands).</summary>
        private static string ResolveTypeLine(JsonCard jsonCard)
        {
            if (!string.IsNullOrEmpty(jsonCard.TypeLine))
            {
                return jsonCard.TypeLine;
            }

            if (jsonCard.CardFaces == null)
            {
                return string.Empty;
            }

            return string.Join(" // ", jsonCard.CardFaces
                .Select(face => face.TypeLine)
                .Where(typeLine => !string.IsNullOrEmpty(typeLine)));
        }

        /// <summary>The top-level <c>mana_cost</c> when present, otherwise the per-face
        /// costs joined with " // ", the way Scryfall writes a split card's. Transform
        /// and modal double-faced cards carry their cost only on the faces. A face with
        /// no cost (a transformed back, a land face) adds nothing: Delver of Secrets
        /// reads {U}.</summary>
        private static string ResolveManaCost(JsonCard jsonCard)
        {
            if (!string.IsNullOrEmpty(jsonCard.ManaCost))
            {
                return jsonCard.ManaCost;
            }

            if (jsonCard.CardFaces == null)
            {
                return string.Empty;
            }

            return string.Join(" // ", jsonCard.CardFaces
                .Select(face => face.ManaCost)
                .Where(manaCost => !string.IsNullOrEmpty(manaCost)));
        }

        /// <summary>The cards this one stands for when it is printed: itself, except a
        /// reversible basic land, which is two lands (see <see cref="DoubleFaceCard"/>).</summary>
        internal virtual IReadOnlyList<Card> SeparateCards => [this];

        internal static Card CreateCard(JsonCard jsonCard)
        {
            return jsonCard.ImageUris != null ? new SingleFaceCard(jsonCard) : new DoubleFaceCard(jsonCard);
        }
    }
}
