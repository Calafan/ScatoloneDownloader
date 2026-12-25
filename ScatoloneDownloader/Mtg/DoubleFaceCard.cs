using ScatoloneDownloader.Json.Cards;

namespace ScatoloneDownloader.Mtg
{
    internal class DoubleFaceCard : Card
    {
        private const string ReversibleLayout = "reversible_card";

        private readonly IReadOnlyList<Card> landFaces = [];

        /// <summary>Face image URL, or null when Scryfall lists the face without
        /// its own <c>image_uris</c> block. <see cref="Download.CardDownloader"/>
        /// rejects such a card rather than composing half a picture.</summary>
        internal string? FrontImageUri { get; init; }
        internal string? RearImageUri { get; init; }

        /// <summary>A battle (Siege) front: its art is printed sideways, so the
        /// composer flips the whole master 180° and the tagger turns it the other
        /// way from an ordinary double. One definition for both.</summary>
        internal bool IsSiege => TypeLine.Contains("Siege");

        /// <summary>
        /// A reversible basic land (the Jurassic World ones) is the same land on both
        /// sides, each with its own art. Merged into one image like a transform card it
        /// would print as two small lands, so each side is a card of its own.
        /// </summary>
        internal override IReadOnlyList<Card> SeparateCards => landFaces.Count > 0 ? landFaces : base.SeparateCards;

        internal DoubleFaceCard(JsonCard jsonCard) : base(jsonCard)
        {
            // Reached only when the top-level image_uris is absent (see
            // Card.CreateCard), which for real Scryfall data means the card
            // carries its art on two faces. Anything else is malformed input.
            if (jsonCard.CardFaces is not { Count: >= 2 })
            {
                throw new ArgumentException(
                    $"Card '{jsonCard.Name}' has no top-level image_uris and fewer than two card_faces.",
                    nameof(jsonCard));
            }

            JsonCardFace front = jsonCard.CardFaces[0];
            JsonCardFace rear = jsonCard.CardFaces[1];

            FrontImageUri = front.ImageUris?.Png;
            RearImageUri = rear.ImageUris?.Png;

            if (IsBasicLand && Layout == ReversibleLayout)
            {
                landFaces = [new SingleFaceCard(jsonCard.ForFace(front)), new SingleFaceCard(jsonCard.ForFace(rear))];
            }
        }
    }
}
