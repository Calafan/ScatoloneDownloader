namespace ScatoloneDownloader.Mtg
{
    /// <summary>
    /// Reads the card types (comprehensive rules 300.1) off a Scryfall
    /// <c>type_line</c>, for the tagger's type filter. Unlike
    /// <see cref="MacroTypeResolver"/>, which folds a card into ONE analysis
    /// bucket, this keeps every type the card has, on every face: an artifact
    /// creature is both, and a modal double-faced "Sorcery // Land" is both.
    /// Supertypes (Legendary, Basic, Snow, ...) and subtypes are not card types
    /// and are left out, and so is the "Token" word of a token's type line.
    /// </summary>
    internal static class CardTypeResolver
    {
        /// <summary>Every card type, in the order the tagger lists them: the cube's
        /// own types the way a cube list is read, then the ones only the casual
        /// products print.</summary>
        internal static readonly IReadOnlyList<string> All =
        [
            "Creature", "Artifact", "Enchantment", "Planeswalker", "Battle", "Instant", "Sorcery", "Land", "Kindred",
            "Conspiracy", "Dungeon", "Phenomenon", "Plane", "Scheme", "Vanguard",
        ];

        /// <summary>The card types of <paramref name="typeLine"/>, in the order of
        /// <see cref="All"/>, each once. "Tribal" is the old name of Kindred and is
        /// read as Kindred.</summary>
        internal static List<string> Resolve(string typeLine)
        {
            HashSet<string> found = [];

            foreach (string face in typeLine.Split("//"))
            {
                int dash = face.IndexOf('—');
                string types = dash >= 0 ? face[..dash] : face;

                foreach (string word in types.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    found.Add(word == "Tribal" ? "Kindred" : word);
                }
            }

            return All.Where(found.Contains).ToList();
        }
    }
}
