using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Bounce"/>: a nonland permanent that can be
    /// somebody else's leaves the battlefield, and its owner has to play it again.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Bounce.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked twice: on the card as printed, and again without the returns that answer nobody, so
        // a card that also bounces keeps the tag.
        private static bool IsBounce(string text) =>
            BouncePatterns.Any(p => p.IsMatch(text))
            && BouncePatterns.Any(p => p.IsMatch(NotAnAnswerToHand.Replace(text, " ")));

        // An exile that gives suspend: the owner casts the card again for free (Suspend). Removal
        // reads it too, to leave it out.
        private static readonly Regex ExileWithTimeCounters = Rx(
            @"exile (?:up to one )?target (?:creature|nonland permanent) and put \w+ time counters on it");

        // Every rule names WHICH permanent goes back, because "return this creature to its owner's
        // hand" is a cost (Ovinomancer) or a drawback (Fleeting Effigy).
        private static readonly Regex[] BouncePatterns =
        [
            // A target, with any words before it ("up to one other"). A spell alone is Counter
            // (Reprieve); "target spell or nonland permanent" is read for its permanent.
            Rx(@"return (?:[\w' ]{0,30})?target(?! spells?(?: you don't control)? to )[\w ,'/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"),
            // All of a kind, or half of a player's (Split the Party). Not lands alone, which is
            // LandDestruction (Omen of Fire).
            Rx(@"return (?:each|all|every|half(?: of)?)(?! (?:lands|islands|plains|swamps|mountains|forests)\b)[\w ,'+/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"
                // The owner is the target (Hurkyl's Recall).
                + @"|return all [\w ]{0,30}target player owns to their hand"
                // The hand comes before the permanents (Engulf the Shore).
                + @"|return to (?:its owner's|their owners') hands? (?:each|all)(?: [\w-]+){0,2} (?:creature|permanent)s?\b"),
            // On the top or the bottom, as the owner chooses (Riverwalk Technique).
            Rx(@"owner (?:of (?:up to \w+ )?(?:other )?target [^.\n]{0,60})?puts it on their choice of the top or bottom of their library"
                // On top at a price the owner may pay (Clash of Elements), and several targets at once
                // (Rebuking Ceremony), again not lands alone.
                + @"|\bits owner may put it on top of their library"
                + @"|\bput \w+ target (?!lands\b)[\w ,]{1,40} on top of their owners' libraries"),
            // On top of the library, any nonland permanent (Time Ebb). The noun stands right before
            // "on top", which keeps out "target creature you control", a cost (Civic Guildmage).
            Rx(@"put (?:up to \w+ )?target (?:[\w,]+ ){0,5}?(?:creature|permanent|artifact|enchantment|planeswalker)"
                + @"(?: or land)?(?: an opponent controls)? on top of its owner's library"
                // Near the top. Of a target, because some cards put themselves there (the God-Eternals)
                // or a card from a hand (Lost Hours).
                + @"|\btarget [^.\n]{0,60}\binto (?:their|its owner's) library (?:(?:second|third|fourth) from the top|just beneath the top)"),
            // Named by a pronoun or picked by the victim, in the order of the lines below:
            // - those each opponent chose (Summon: Valefor);
            // - the one of two targets that was not sacrificed (Barrin's Spite);
            // - one for each player (Curfew);
            // - one the victim chooses, or a chosen player does (Multiple Choice);
            // - one its controller does not pay for (Decoy Gambit).
            // Where the victim picks, only a creature is read: a "permanent" can be a land, which is
            // the way out (Teferi, Temporal Pilgrim).
            Rx(@"return those (?:creatures|permanents) to their owners' hands"
                + @"|\bsacrifices one of them\. return the other to its owner's hand"
                + @"|\beach player returns a creature they control to its owner's hand"
                + @"|chooses an? [\w ]{0,20}creature they control and returns it to its owner's hand"
                + @"|choose a player\. they return an? [\w ]{0,20}creature they control to its owner's hand"
                + @"|return that (?:creature|permanent) to its owner's hand unless"),
            ExileWithTimeCounters,
            // Airbend where an opponent's permanent can be (Airbending Lesson). Your own is Protection
            // (Appa, Steadfast Guardian), "that creature" included (Monk Gyatso), and "to airbend" is
            // the reminder.
            Rx(@"(?<!\bto )\bairbend (?!that creature)(?:up to \w+ |any number of |all |another |each )?(?:other )?(?:target )?"
                + @"(?![^.\n]{0,50}\byou control)[^.\n]{0,40}?\b(?:creatures?|permanents?|spells?)\b"),
            // The creature an Aura is on, to the hand (Phantom Wings) or the library (Shattered Ego).
            Rx(@"return enchanted creature to its owner's hand"
                + @"|put enchanted creature (?:on top of|into) its owner's library(?: (?:second|third|fourth) from the top)?"),
            // Exiled until the card leaves, then back in the owner's hand (The Spot).
            Rx(@"exile (?:up to (?:\w+|x) )?(?:other )?target (?:nonland permanents?|creatures?)[\s\S]{0,250}"
                + @"return the exiled cards to their owners' hands"),
            // Exiled while its owner may play it, in either word order (Extraordinary Journey, Prowl).
            Rx(@"exile (?:up to (?:\w+|x) )?target [\w ]{0,30}creatures?\.[^.\n]{0,30}\bits owner may play it for as long as it remains exiled"
                + @"|exile (?:up to (?:\w+|x) )?(?:other )?target [\w ]{0,30}(?:creatures?(?: or vehicles?)?|permanents?)(?: and [^.\n]{0,40})?\. "
                + @"(?:for as long as that card remains exiled|for each of those cards), its owner may (?:play|cast) it"),
        ];

        // The returns that answer nobody. The first is a permanent you control or own: "you control"
        // stands between the verb and the hand, so "return target creature to its owner's hand, then
        // return a land you control" still bounces. A clause that also names one of theirs is left
        // alone (Aether Tradewinds), and so are the Auras you own on it (Word of Undoing).
        private static readonly Regex NotAnAnswerToHand = Rx(
            @"\breturn (?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?|auras? you (?:control|own))[^.\n]){0,60}"
            + @"\byou (?:control|own)\b"
            + @"(?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?)[^.\n]){0,60}to (?:its|their) owners?'?s? hands?"
            // A land (Active Volcano).
            + @"|\breturn target (?:island|swamp|mountain|forest|plains|land)\b[^.\n]*"
            // A card exiled with the card (Bag of Holding).
            + @"|\breturn (?:target|all|each other) cards? exiled with[^.\n]*"
            // A card in a graveyard, which is Regrowth (Pulse of Murasa). With the battlefield named
            // too, the board goes back (Soulquake).
            + @"|\breturn (?:(?!battlefield)[^.\n]){0,50}?\bcards? (?:from|in) [^.\n]{0,30}?graveyards?[^.\n]{0,20}?to (?:its|their) owners?'?s? hands?"
            // A spell, which is Counter (Subtlety).
            + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it[^.\n]*");
    }
}
