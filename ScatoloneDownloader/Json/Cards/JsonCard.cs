using System.Text.Json.Serialization;

namespace ScatoloneDownloader.Json.Cards
{
    public class JsonCard
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("oracle_id")]
        public string? OracleId { get; set; }

        [JsonPropertyName("illustration_id")]
        public string? IllustrationId { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("lang")]
        public string? Language { get; set; }

        [JsonPropertyName("released_at")]
        public string? ReleasedAt { get; set; }

        [JsonPropertyName("layout")]
        public string? Layout { get; set; }

        [JsonPropertyName("image_uris")]
        public JsonImageUris? ImageUris { get; set; }

        [JsonPropertyName("image_status")]
        public string? ImageStatus { get; set; }

        [JsonPropertyName("card_faces")]
        public List<JsonCardFace>? CardFaces { get; set; }

        [JsonPropertyName("type_line")]
        public string? TypeLine { get; set; }

        [JsonPropertyName("oracle_text")]
        public string? OracleText { get; set; }

        [JsonPropertyName("power")]
        public string? Power { get; set; }

        [JsonPropertyName("toughness")]
        public string? Toughness { get; set; }

        [JsonPropertyName("keywords")]
        public List<string>? Keywords { get; set; }

        [JsonPropertyName("games")]
        public List<string>? Games { get; set; }

        [JsonPropertyName("finishes")]
        public List<string>? Finishes { get; set; }

        [JsonPropertyName("frame")]
        public string? Frame { get; set; }

        [JsonPropertyName("frame_effects")]
        public List<string>? FrameEffects { get; set; }

        [JsonPropertyName("reprint")]
        public bool Reprint { get; set; }

        [JsonPropertyName("variation")]
        public bool Variation { get; set; }

        [JsonPropertyName("textless")]
        public bool Textless { get; set; }

        [JsonPropertyName("set")]
        public string? Set { get; set; }

        [JsonPropertyName("set_name")]
        public string? SetName { get; set; }

        [JsonPropertyName("set_type")]
        public string? SetType { get; set; }

        [JsonPropertyName("border_color")]
        public string? BorderColor { get; set; }

        [JsonPropertyName("cmc")]
        public double Cmc { get; set; }

        [JsonPropertyName("color_identity")]
        public List<string>? ColorIdentity { get; set; }

        [JsonPropertyName("mana_cost")]
        public string? ManaCost { get; set; }

        [JsonPropertyName("promo_types")]
        public List<string>? PromoTypes { get; set; }

        [JsonPropertyName("legalities")]
        public Dictionary<string, string>? Legalities { get; set; }

        [JsonPropertyName("collector_number")]
        public string? CollectorNumber { get; set; }

        /// <summary>A copy of this printing that carries only <paramref name="face"/>, as if
        /// the face were a single-faced card.</summary>
        internal JsonCard ForFace(JsonCardFace face)
        {
            JsonCard copy = (JsonCard)MemberwiseClone();

            copy.Name = face.Name;
            copy.OracleId = face.OracleId ?? OracleId;
            copy.IllustrationId = face.IllustrationId ?? IllustrationId;
            copy.TypeLine = face.TypeLine;
            copy.OracleText = face.OracleText;
            copy.ImageUris = face.ImageUris;
            copy.CardFaces = null;

            return copy;
        }
    }

}
