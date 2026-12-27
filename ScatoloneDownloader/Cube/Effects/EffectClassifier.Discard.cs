using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Discard"/>: an opponent loses cards from their
    /// hand because of your card.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Discard.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked twice: on the card as printed, and again without the wordings that attack no hand, so
        // a card that also attacks one keeps the tag.
        private static bool IsDiscard(string text) =>
            DiscardPatterns.Any(p => p.IsMatch(text))
            && DiscardPatterns.Any(p => p.IsMatch(NotAnAttackOnAHand.Replace(text, " ")));

        // Every rule names the victim: a bare "discard a card" is a cost of yours.
        private static readonly Regex[] DiscardPatterns =
        [
            Rx(OtherPlayer + @"[\w ,]{0,30}discards?\b"),
            // The player hit through a planeswalker (Rakdos's Return).
            Rx(@"\bthat planeswalker's controller discards\b"),
            // Every hand but yours (Syphon Mind).
            Rx(@"\beach other player[\w ,]{0,30}discards?\b"),
            // The opponents the sentence before has hit (Skull Rend).
            Rx(@"\bthose players each discard\b"),
            // Behind a long first clause (Pox).
            Rx(@"\beach player\b[^.\n]{0,120}, then discards?\b"),
            // Shown at random first (Rise // Fall).
            Rx(@"\b(?:target player|target opponent|each opponent) reveals [\w ]{0,20}at random from their hand, then discards?\b"),
            // A card you choose and exile, from the hand or from the graveyard or hand (Memory Leak).
            Rx(@"reveals? their hand[^\n]{0,60}choose [^\n]{0,60}"
                + @"(?:from it|from among|from (?:that player's|their) graveyard or hand)[^\n]{0,40}exile"),
            // A punisher (Perforating Artist), or the choice offered to the opponents outright
            // (Osseous Sticktwister). Offered to each player it is not an attack, see below.
            Rx(@"unless (?:that player|they|he or she)[^.\n]{0,80}\bdiscards? (?:a|two) cards?"
                + @"|(?:each|target) opponent may [^.\n]{0,80}\bor discard (?:a|two) cards?"),
            // The chosen card discarded by a pronoun (Leshrac's Sigil), and "they" once the player has
            // been named (Sonic Shrieker).
            Rx(@"choose (?:a|an|one|two|up to \w+)[^.\n]{0,60}from it[^\n]{0,60}\b(?:they|the player) discards?\b"
                + @"|\bthey discard (?:a|two|three|that|their)\b"),
            // In a list, past a long first item (Archon of Cruelty).
            Rx(@"(?:target opponent|each opponent|target player)[^.\n]{0,80}, discards? a card"),
            // A name searched through a hand (Lobotomy). Not the name of a card exiled from a
            // graveyard the sentence before (Kotose, the Silent Spider).
            Rx(@"(?<!graveyard[^.\n]{0,40}\.\s{0,2}(?:then )?)"
                + @"search (?:target (?:player|opponent)'s|that player's) [\w ,]{0,30}\bhand\b[^.\n]{0,100}\bexile"),
            // A card exiled from their hand by them (Unscrupulous Agent), unless its owner may still
            // play it (Lightstall Inquisitor).
            Rx(@"(?:target opponent|each opponent|target player|that player|\bthey) exiles? [^.\n]{0,100}?\bcards?(?: at random)? "
                + @"from their hand(?![^\n]{0,60}(?<!\byou )\bmay play)"
                // The same exile done by you (Elder Brain): that you may play the cards changes nothing.
                + @"|(?<!\bthey |\bplayer |\bopponent )\bexile (?:all |each |up to \w+ |a |an |one |two |three |x )?[^.\n]{0,50}?\bcards? "
                + @"from (?:that player's|target (?:player|opponent)'s|their|each opponent's|an opponent's|defending player's) hands?\b"),
            // A number of cards from every hand (Mind Swords). "All cards" is Memory Jar, which gives
            // them back.
            Rx(@"\beach player exiles (?:a|two|three|\d+) cards? from their hand(?![^\n]{0,60}\bmay play)"),
            // Taken at random, even if it may go back to the hand (Planeswalker's Mischief).
            Rx(@"target opponent reveals a card at random from their hand\. if it's an? [\w ]{0,30}card, exile it"),
            // A hand you looked at: a card put back on the library (Painful Memories), the whole hand
            // exiled (Apple of Eden, Isu Relic).
            Rx(@"look at target (?:player|opponent)'s hand and choose [^.\n]{0,40}\. put (?:them|it|that card) on (?:top|the bottom)"
                + @"|look at target (?:player|opponent)'s hand and exile"
                // The exile as a second sentence, even when its owner may still play the card, because you
                // chose it (Elite Spellbinder).
                + @"|look at target (?:player|opponent)'s hand\. you may exile [^.\n]{0,40}\bfrom it"
                // Its owner puts it into the library, third from the top (Lost Hours) or at the bottom
                // (Vendilion Clique).
                + @"|\bhand\b[^\n]{0,40}\. you (?:may )?choose an? [\w ]{0,20}card (?:from it|revealed this way)\."
                + @"[^.\n]{0,12}\bthat player (?:reveals the chosen card, )?puts (?:it|that card|the chosen card) "
                + @"(?:into|on (?:top|the bottom) of) their library"),
            // A hand shuffled away (Timetwister). "Each player may shuffle" is a choice (Step Between
            // Worlds).
            Rx(@"\b(?:each player|target player|target opponent|each opponent|that player) shuffles "
                + @"(?:their hand|the cards from their hand)[^.\n]{0,60}\binto their library"),
            // A card of their hand put back on their library (Chittering Rats). Not with "that player":
            // it answers something they did, and nobody chooses when (Widespread Panic).
            Rx(@"\b(?:target opponent|target player|each opponent|each player)\b[^.\n]{0,30}?\bputs? "
                + @"(?:a|one|two|the|all)? ?(?:\w+ )?cards? from their hand on (?:top|the bottom) of their library"),
        ];

        // The wordings that name a player beside "discard" and attack no hand. The first is a card
        // that profits from being discarded (Guerrilla Tactics).
        private static readonly Regex NotAnAttackOnAHand = Rx(
            @"[^.\n]*causes? you to discard this card[^.\n]*"
            // A loot handed to a player: one or two cards discarded, or as many as were drawn (Cephalid
            // Coliseum), with the sentence that watches that discard (Lumengrid Augur). More than drawn
            // (Wistful Thinking) or at random (Burning Inquiry) is an attack.
            + @"|(?:target player|defending player|each player|that player|its controller)[^.\n]{0,30}"
            + @"draws? (?:(?<drawn>\w+) cards?|[^.\n]{0,20}cards?),? then discards? (?:a|two|\k<drawn>) cards?\b(?! at random)"
            + @"(?:\. if that player discards [^.\n]*)?"
            // A loot that keeps more than it takes (Compulsive Research, Careful Consideration).
            + @"|target player draws \w+ cards\. then that player discards \w+ cards unless they discard [^.\n]*"
            + @"|target player draws four cards, then discards three cards"
            // Your own loot after a trigger that names a player (Looter il-Kor).
            + @"|, (?:you may )?draw (?:a|two|three) cards?, then discard (?:a|two) cards?"
            // A condition that only watches a discard (Megrim).
            + @"|whenever (?:an opponent|a player|one or more (?:of your )?opponents?) discards? [^,\n]*,"
            // An alternative cost (Dream Halls).
            + @"|its controller may discard[^.\n]*"
            // A choice every player makes, you included (Mind Bomb).
            + @"|each player (?:on your team )?may discard[^.\n]*"
            // The seven cards of Memory Jar, discarded as the exiled hand comes back.
            + @"|at the beginning of the next end step, each player discards their hand and returns to their hand each card they exiled this way"
            // "Any number", then as many drawn: a loot given away (Flux).
            + @"|(?:each player|target player|target opponent|each opponent|an opponent) discards any number of cards[^.\n]*"
            // A punisher for every player, you included (Tomb of Annihilation, Doom Foretold).
            + @"|each player [^.\n]{0,60}\bunless they discard (?:a|two) cards?"
            + @"|at the beginning of each player's upkeep, that player [^\n]{0,200}?\bthey discard (?:a|two) cards?"
            // The toll on their spell (Westgate Regent), spelled out too (Reality Smasher).
            + @"|\bward—discard [^\n]*"
            + @"|\bbecomes the target of [^,\n]{0,60}, counter [^.\n]{0,40} unless [^.\n]*\bdiscards?\b[^.\n]*");
    }
}
