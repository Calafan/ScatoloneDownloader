using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Cheat"/>: the mana cost of a card the
    /// player chose is skipped, out of the hand, out of a library by a search, or by a free cast.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Cheat.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked again without the line that gives the creature back to the hand: it is borrowed, not
        // cheated in (Anzrag's Rampage). Cauldron Dance keeps the tag through its other line.
        private static bool IsCheat(string text) =>
            CheatPatterns.Any(p => p.IsMatch(text))
            && !OnlyCheatsATribe(text)
            && CheatPatterns.Any(p => p.IsMatch(PutThenReturnedToHand.Replace(text, " ")));

        // The only cards it cheats in are of one creature type, or only that type pays the cost.
        private static bool OnlyCheatsATribe(string text) =>
            (TribalCard.IsMatch(NoncreatureOrATribe.Replace(text, " ")) || TribalCost.IsMatch(text))
            && !CheatPatterns.Any(p => p.IsMatch(WithoutTribalRecursion(text)));

        private static readonly Regex[] CheatPatterns =
        [
            // Out of the hand (Show and Tell). The guards keep out, in order:
            // - a card an opponent puts from their own hand (Wumpus Aberration, Divine Gambit, Hunted Wumpus,
            //   Fold into Aether);
            // - a Spacecraft card, a tribe that TribalCard leaves out for the other tags (Unification);
            // - a card under any cap, whatever sets it (Aether Vial, Meek Attack);
            // - a land card, which is Ramp (Gaea's Touch), but not a list that ends in one (Court of Bounty).
            Rx(@"(?<!opponent may |\. that player may |\beach other player may |\bits controller may )put (?:an?|any number of|up to \w+|one or more) "
                + @"(?!spacecraft cards?\b)"
                + @"(?![^.\n]{0,80}\b(?:lesser\b|less than\b|total power and toughness\b|mana value (?:equal to\b|x\b|\w+ or less\b)))"
                + @"(?![\w ]{0,25}(?<!(?:creature|artifact|enchantment|planeswalker|permanent),? or )(?:land|forest|island|swamp|mountain|plains) cards? from)"
                + @"[\w ,/-]{0,60}cards?[\w ,/'-]{0,80} from (?:your|their) hand(?: or graveyard)? onto the battlefield"),
            // Searched out of any library (Natural Order, Bribery). Not under a cap, which is Tutor alone
            // (Green Sun's Zenith), and not a copy of a creature in play (March of Burgeoning Life).
            Rx(@"search (?:your|target opponent's|an opponent's|that player's) library for (?:an?|any number of|up to \w+) "
                + @"(?![^.\n]{0,60}?\b(?:mana value (?:\d+|x) or less\b|lesser mana value\b))"
                + @"[\w ]{0,30}creature cards?(?! with the same name)"
                + @"[\w ,']{0,40}put (?:it|that card|them|those cards) onto the battlefield"),
            // The same for an artifact (Tinker). At the start of the line, because after a cost or a
            // condition the same words are Tutor alone (Vexing Puzzlebox).
            Rx(@"^search your library for an artifact card, put that card onto the battlefield", RegexOptions.Multiline),
            // A standing permission (Omniscience). It covers a class of spells, so it is plural, "their mana
            // costs", where the rider on one exiled card is singular. The words refused before it all point
            // back at a pile the card exiled (Arcane Bombardment). A fixed cap keeps it out (Aluren).
            Rx(@"(?:you|any player|each player|players) may cast "
                + @"(?!this card\b|this spell\b)"
                + @"(?![^.\n]{0,60}?\bmana value \d+ or less\b)"
                + @"(?:(?!\bamong\b|those cards|exiled|from exile|\bthem\b|copies)[\w ,'-]){0,60}"
                + @"without paying their mana costs"),
            // One spell out of the hand, under no fixed cap (Great Intelligence's Plan).
            Rx(@"cast (?:a|an|up to \w+|any number of) (?![^.\n]{0,60}?\bmana value \d+ or less\b)[^.\n]{0,40}spells? from your hand"
                + @"[^.\n]{0,40}without paying (?:its|their) mana costs?"),
            // The next spell, named by colour or type or not at all (World War Hulk).
            Rx(@"the next [\w ]{0,30}spell you cast [^.\n]{0,40}can be cast without paying its mana cost"),
            // Another spell paid for otherwise: with a card, with life or at a fixed price (Dream Halls,
            // Anrakyr the Traveller, Leyline of Mutation). One word may name the type, because two are a
            // tribe's (Rooftop Storm). Not a spell cast from exile (Charred Foyer), nor under an X cap (As
            // Foretold).
            Rx(@"rather than pay the mana cost for a spell(?! you cast from exile| you cast with mana value x\b)"
                + @"|rather than pay the mana cost for (?:[\w-]+ )?spells you cast"
                + @"|rather than pay the mana cost for (?:a|an) [\w-]+ spell you cast from your hand"
                + @"|rather than pay the mana cost of the next spell you cast"
                + @"|cast (?:a|an) (?:[\w-]+ )?spell(?: from your hand(?: or graveyard)?)? by paying [^.\n]{0,40} rather than paying its mana cost"),
            // Suspend given to a card in the hand (The Eleventh Doctor). A "spell from your hand" is one
            // already cast and paid for (Gandalf of the Secret Fire).
            Rx(@"(?<!\bspells? )from your hand[^\n]{0,250}gains suspend"),
            // The same suspend with no keyword (Alaundo the Seer).
            Rx(@"from your hand and put [^.\n]{0,60}time counters? on it[^\n]{0,200}"
                + @"when the last time counter is removed[^\n]{0,80}you may cast it without paying its mana cost"),
            // Chosen in the hand first (The Seventh Doctor), or just discarded (Malcolm, Alluring Scoundrel).
            Rx(@"choose a card in your hand\.[^\n]{0,200}you may cast it without paying its mana cost"),
            Rx(@"you may cast the discarded card without paying its mana cost"),
        ];

        // "A noncreature or Robot spell" is open to every deck (Vision, Spectral Synthezoid).
        private static readonly Regex NoncreatureOrATribe = new(
            @"\bnoncreature or [A-Z][\w'-]+ (?:creature )?spells?\b", RegexOptions.CultureInvariant);

        // The whole line, because the return is the sentence after the one that puts. What returns is the
        // creature that was put, "it" or "those creatures", never the card's own "this creature"
        // (Dermoplasm), except in the quoted ability given to the creature (Aethermage's Touch).
        private static readonly Regex PutThenReturnedToHand = Rx(
            @"^(?=[^\n]*\b(?:next end step|end of combat|the end step)\b)[^\n]*"
            + @"\breturns? (?:it|that creature|those creatures|them|that card|those cards|the creature|each of them) "
            + @"to (?:your|its owner's|their owner's|their owners'|its owners'|the owner's) hand[^\n]*$"
            + @"|^[^\n]*\bonto the battlefield\b[^\n]*\bgains? ""at the beginning of (?:your|the next) end step, "
            + @"return this creature to (?:its owner's|your) hand\.?""[^\n]*$",
            RegexOptions.Multiline);
    }
}
