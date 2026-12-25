using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The mana wordings that <see cref="CardEffect.Ramp"/> and <see cref="CardEffect.ManaFixing"/> both
    /// read. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // More than it costs every turn (Ancient Tomb), behind an ability word (Muraganda Raceway), on a
        // station (Evendo) or counted (Three Tree City, Baldur's Gate). Not a land that spends itself for it
        // (Dwarven Ruins).
        private static readonly Regex LandTapsForMoreThanOne = Rx(
            @"^(?:[\w' ]+ — )?\{t\}: add \{[wubrgc]\}\{"
            + @"|^\d+\+ \| [^\n:]*: add \{[wubrgc]\} for each"
            + @"|^[^\n:]*\{t\}: (?:choose a colou?r\. )?add an amount of mana"
            + @"|^[^\n:]*\{t\}: add x mana of any one colou?r",
            RegexOptions.Multiline);

        // Asked of a transformed land only (Gold-Forge Garrison): a real one pays for it with other lands
        // (Lotus Vale).
        private static readonly Regex LandFaceTapsForSeveral = Rx(
            @"^[^\n:]*\{t\}: add (?:two|three) mana of any one colou?r", RegexOptions.Multiline);

        // A card typed Treasure cracks once, for a colour (Buried Treasure, Goldhound).
        private static readonly Regex TreasureItself = Rx(
            @"^\{t\}, sacrifice this (?:artifact|creature): add one mana of any colou?r\.?$", RegexOptions.Multiline);

        // The faces are joined with no marker, so the land is read from its first line down: the modal ones
        // (Boggart Bog) or the transformed ones (the Ojer gods).
        private static readonly Regex LandFaceStarts = Rx(
            @"^(?:as this land enters|this land enters tapped|\(transforms from)", RegexOptions.Multiline);

        private const string LandsGranted =
            @"(?:\blands? you control have|\ball lands have|\benchanted land has|\btarget land gains)";

        private const string OneManaOfAChoice =
            @"(?:one mana of any colou?r|\{[wubrg]\}(?:, \{[wubrg]\})*,? or \{[wubrg]\})";

        // The token's Treasures are the token's (There and Back Again).
        private static readonly Regex TreasureATokenMakes = Rx(
            @"\btokens? with [^""\n]{0,60}""[^""]*\btreasure\b[^""]*""");

        // Their mana, not yours (An Offer You Can't Refuse, Vazi, Keen Negotiator). "They create" counts only
        // as a sentence of its own (Vraska, the Cutting Glare): after a comma it is whoever cast the spell
        // (Pain Distributor).
        private static readonly Regex TreasureForSomebodyElse = Rx(
            @"(?:\bits controller|\beach opponent [^.,\n]{0,50}?) creates? [^.\n]{0,20}\btreasure tokens?\.(?: \([^)\n]*\))?"
            + @"|\b(?:target|an) opponent creates [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?"
            + @"|\bgift an? treasure\b(?: \([^)\n]*\))?"
            + @"|(?<=\. )they create [^.\n]{0,20}\btreasure tokens?\b[^.\n]*\.(?: \([^)\n]*\))?");

        // Any mana symbol in the cost, coloured (Fire Sprites) or {X} (Wizard's Rockets).
        private static readonly Regex PaidManaAbility = Rx(
            @"^[^\n:]*\{[\dwubrgx]\}[^\n:]*: add ", RegexOptions.Multiline);

        // One land for one land moves the colour, not the mana (Renewal, Elvish Reclaimer, Gaea's Balance).
        // Harrow gives two, and is Ramp.
        private static readonly Regex PaysALandForTheLand = Rx(
            @"as an additional cost to cast this spell, sacrifice a land"
            + @"[\s\S]{0,140}search your library for an? (?:basic )?land card"
            + @"|\bsacrifice an? land: search your library for an? (?:basic )?land card, put it onto the battlefield"
            + @"|\bsacrifice five lands\.\s*search your library for a land card of each basic land type");

        private static bool IsATreasure(Card card) =>
            (card.TypeLine ?? string.Empty).Contains("Treasure", StringComparison.OrdinalIgnoreCase);

        // The mana of a land on the back is only a land's, unless it taps for more than one (The Core).
        private static string WithoutALandFace(Card card, string text)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            if (faces.Length < 2 || !faces[1].Contains("Land", StringComparison.Ordinal)
                || faces[0].Contains("Land", StringComparison.Ordinal))
            {
                return text;
            }

            Match land = LandFaceStarts.Match(text);
            if (!land.Success)
            {
                return text;
            }

            string face = text[land.Index..];
            return LandTapsForMoreThanOne.IsMatch(face) || LandFaceTapsForSeveral.IsMatch(face) ? text : text[..land.Index];
        }
    }
}
