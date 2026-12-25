using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Discard"/>. The rulings are in
    /// docs/ontology/Discard.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsDiscard(string text) =>
            DiscardPatterns.Any(p => p.IsMatch(text))
            && DiscardPatterns.Any(p => p.IsMatch(NotAnAttackOnAHand.Replace(text, " ")));

        // Same reading as Mill, and the same result. A bare "discard a card"
        // is overwhelmingly a COST — madness, blitz, cycling reminder text,
        // the second half of looting — rather than an attack on a hand.
        // Naming the victim took Discard from 129 wrong out of 188 fired to
        // 16 wrong out of 69, the largest precision gain on the board.
        // And the hand attack that EXILES rather than discards: "target
        // opponent reveals their hand. You choose a nonland card from it
        // and exile that card" — 4 of 5 reviewed cards tagged (Aggressive
        // Negotiations, Severance Priest, Soul Search, Cruelclaw's Heist;
        // Intimidation Tactics is not). Added 2026-09-25.
        //
        // Widened 2026-09-28 for five wordings, each tagged on every
        // reviewed card that uses it and none read: the PUNISHER, "loses 3
        // life unless that player sacrifices a nonland permanent or
        // DISCARDS A CARD" (Perforating Artist, Starseer Mentor, Forbidden
        // Ritual — 6 of 6); the chosen card discarded by a PRONOUN, "you
        // choose a nonland card from it … THEY discard that card" (Binding
        // Negotiation, Leshrac's Sigil, Thought-Stalker Warlock — 11 of 11);
        // "they discard" after a player was named (Sonic Shrieker, 4 of 4);
        // a LIST, "target opponent sacrifices a creature, DISCARDS A CARD,
        // and loses 3 life" (Scarring Memories); and the name SEARCH through
        // a hand, "search target opponent's graveyard, HAND, and library …
        // exile them" (Lobotomy, Ancient Vendetta, The Rise of Sozin).
        // Four shapes match the words and are not this tag; they are
        // blanked and the question asked again in Classify.
        private static readonly Regex[] DiscardPatterns =
        [
            Rx(OtherPlayer + @"[\w ,]{0,30}discards?\b"),
            // "Each OTHER player discards a card" attacks every hand but
            // yours (Syphon Mind, read 2026-12-20).
            Rx(@"\beach other player[\w ,]{0,30}discards?\b"),
            // "Those players" are the opponents the sentence before has hit (Skull Rend).
            Rx(@"\bthose players each discard\b"),
            // The mandatory "each player discards" past a long first clause,
            // "each player reveals their hand, chooses one card of each color
            // from it, then discards all other nonland cards" (Noxious
            // Vapors) and Pox's "loses a third of their life, then discards a
            // third of the cards in their hand" (2026-12-20).
            Rx(@"\beach player\b[^.\n]{0,120}, then discards?\b"),
            // …and the card chosen from their GRAVEYARD OR HAND, read
            // 2026-11-29: Memory Leak and Covetous
            // Urge, "you choose a nonland card from that player's graveyard
            // or hand and exile it", Discard by hand, 2 of 2 reviewed.
            Rx(@"reveals? their hand[^\n]{0,60}choose [^\n]{0,60}"
                + @"(?:from it|from among|from (?:that player's|their) graveyard or hand)[^\n]{0,40}exile"),
            // …and the punisher that offers the OPPONENTS the choice outright,
            // "each opponent MAY sacrifice a nonland permanent or discard a
            // card", then punishes who did neither (Osseous Sticktwister).
            // Confirmed 2026-09-29 against "each player may discard", which
            // is not this: there everybody chooses, you included.
            Rx(@"unless (?:that player|they|he or she)[^.\n]{0,80}\bdiscards? (?:a|two) cards?"
                + @"|(?:each|target) opponent may [^.\n]{0,80}\bor discard (?:a|two) cards?"),
            Rx(@"choose (?:a|an|one|two|up to \w+)[^.\n]{0,60}from it[^\n]{0,60}\b(?:they|the player) discards?\b"
                + @"|\bthey discard (?:a|two|three|that|their)\b"),
            // The list reaches past a long first item, "target opponent
            // sacrifices a creature or planeswalker of their choice, discards
            // a card" (Archon of Cruelty, 2026-12-20).
            Rx(@"(?:target opponent|each opponent|target player)[^.\n]{0,80}, discards? a card"),
            // Not when the name comes from a card in a GRAVEYARD, read
            // 2026-11-10: Kotose, the Silent Spider's
            // "exile target card … from an opponent's graveyard. Search
            // that player's graveyard, hand, and library for any number of
            // cards with the same name" is untagged by hand, as Deadly
            // Cover-Up's "its owner's" search after a graveyard card (Wipe
            // alone). Counted: 0 of 1 reviewed with "that player's".
            Rx(@"(?<!graveyard[^.\n]{0,40}\.\s{0,2}(?:then )?)"
                + @"search (?:target (?:player|opponent)'s|that player's) [\w ,]{0,30}\bhand\b[^.\n]{0,100}\bexile"),
            // Three hand attacks ruled 2026-09-28, each settling a split in
            // the hand tags: a card EXILED from their hand, however many and
            // however chosen (Ruthless Negotiation against Unscrupulous Agent,
            // same sentence; Crabomination's card at random), but not one
            // they may still PLAY (Lightstall Inquisitor, Elkin Lair); a card
            // chosen from their hand and put back ON THEIR LIBRARY (Agonizing
            // Memories against Painful Memories); and the whole hand looked at
            // and EXILED (Apple of Eden, "come Wheel of Fortune e sorelle").
            // "They" once the player is named (Isildur's Fateful Strike,
            // 2026-10-15).
            Rx(@"(?:target opponent|each opponent|target player|that player|\bthey) exiles? [^.\n]{0,100}?\bcards?(?: at random)? "
                + @"from their hand(?![^\n]{0,60}(?<!\byou )\bmay play)"
                // …and the same exile written as YOURS, read 2026-11-10:
                // Elder Brain's "exile all cards from
                // that player's hand, then they draw that many cards" and
                // Thought Distortion's "Exile all noncreature, nonland
                // cards from that player's hand and graveyard", Discard by
                // hand, as Isildur's Fateful Strike — 3 of 3 reviewed.
                // YOU may play them afterwards (Elder Brain): the owner's
                // "may play" above is the one that stays out.
                + @"|(?<!\bthey |\bplayer |\bopponent )\bexile (?:all |each |up to \w+ |a |an |one |two |three |x )?[^.\n]{0,50}?\bcards? "
                + @"from (?:that player's|target (?:player|opponent)'s|their|each opponent's|an opponent's|defending player's) hands?\b"),
            // Read 2026-12-12 under "also every player at once (Wheel of
            // Fortune)" and "a card EXILED from their hand IS": "Each player
            // exiles two cards from their hand" (Mind Swords, Discard by hand,
            // 1 of 1 reviewed; "each player exiles N cards from their hand" 1
            // of 1). Not "exiles ALL cards from their hand face down", Memory
            // Jar's own hand drawn back (CardAdvantage alone by hand).
            Rx(@"\beach player exiles (?:a|two|three|\d+) cards? from their hand(?![^\n]{0,60}\bmay play)"),
            // …and a card revealed AT RANDOM from their hand and exiled when it
            // is an instant or sorcery, which YOU may cast and which goes
            // back to its owner's hand if you do not (Planeswalker's
            // Mischief, Discard and CardAdvantage by hand 2026-12-10): a card
            // taken at random is Crabomination's, and one that goes back or
            // that you play is Painful Memories' and Elder Brain's. Counted: 1
            // of 1 reviewed with this wording.
            Rx(@"target opponent reveals a card at random from their hand\. if it's an? [\w ]{0,30}card, exile it"),
            Rx(@"look at target (?:player|opponent)'s hand and choose [^.\n]{0,40}\. put (?:them|it|that card) on (?:top|the bottom)"
                + @"|look at target (?:player|opponent)'s hand and exile"
                // The same exile as a second sentence, "look at target
                // opponent's hand. You may exile a nonland card from it"
                // (Deep-Cavern Bat, tagged by the human on 2026-09-29),
                // even when its owner may still play it: the card YOU
                // chose from a hand you looked at, ruled 2026-10-15
                // (Invasion of Gobakhan, Elite Spellbinder). The card
                // THEY choose or lose at random and may play stays out
                // above (Lightstall Inquisitor, Elkin Lair).
                + @"|look at target (?:player|opponent)'s hand\. you may exile [^.\n]{0,40}\bfrom it"),
            // A hand SHUFFLED into its library is this tag when the card
            // makes everybody (or a player it names) do it, ruled
            // 2026-11-10 ("anche Timetwister o Wheel of Fortune lo sono
            // perché scegli tu quando farlo"): Timetwister named, Echo of
            // Eons, Diminishing Returns and Winds of Change reached (0 of 4
            // tagged before). Your own hand (Weftwalking, Midnight Clock)
            // and "each player MAY shuffle" (Step Between Worlds) are not
            // written this way; Teferi's Puzzle Box, every draw step by
            // itself, puts the cards "in" a hand on the bottom and is not
            // read here — not chosen when, so no tag (same day).
            Rx(@"\b(?:each player|target player|target opponent|each opponent|that player) shuffles "
                + @"(?:their hand|the cards from their hand)[^.\n]{0,60}\binto their library"),
            // …and a card of their hand PUT BACK on their library because
            // the card says so, ruled the same day: Jester's Mask named
            // ("target opponent puts the cards from their hand on top of
            // their library", then YOU pick their new hand), and Chittering
            // Rats, where they pick the card and lose the draw ("perde una
            // pescata"), with no reviewed card. Widespread Panic's "that
            // player puts" on THEIR shuffle is a table rule, as Puzzle Box.
            Rx(@"\b(?:target opponent|target player|each opponent|each player)\b[^.\n]{0,30}?\bputs? "
                + @"(?:a|one|two|the|all)? ?(?:\w+ )?cards? from their hand on (?:top|the bottom) of their library"),
        ];

        // Shapes that name a player beside "discard" and attack nobody's
        // hand, found 2026-09-28, each untagged on every reviewed card:
        //   the MADNESS-style punishment — "when a spell or ability an opponent
        //     controls CAUSES YOU TO DISCARD THIS CARD" (Guerrilla Tactics, Psychic
        //     Purge, Mangara's Blessing, Sand Golem — 0 of 4);
        //   a LOOT handed to a player — "target player draws two cards, then
        //     discards a card" (Depth Defiler, Whirlwind Technique, Cait, Anvil of
        //     Bogardan — 0 of 4), which is Filter;
        //   a CONDITION — "whenever an opponent discards a card, …" (Lo and Li)
        //     watches a discard and causes none; Tinybones and Entropic
        //     Battlecruiser keep the tag through the discard they DO cause;
        //   an ALTERNATIVE COST — "its controller may discard a card that shares
        //     a color" (Dream Halls);
        //   and, ruled 2026-09-28, a SYMMETRIC CHOICE — "each player MAY discard"
        //     (Mind Bomb, Snort, Mog, Will of the Jeskai, and The Death of Gwen
        //     Stacy, whose hand tag the ruling corrected): everybody picks, you
        //     included, and nobody's hand is attacked. The mandatory "each player
        //     discards" of Wheel of Fortune stays Discard. Confirmed 2026-09-29
        //     for the SYMMETRIC PUNISHER too — "each player loses 2 life unless
        //     they discard a card" (Tomb of Annihilation, Possessed Portal) and
        //     Doom Foretold's "each player's upkeep … if that player can't, they
        //     discard" — while the one aimed at opponents only is Discard.
        // Blanked and the Discard patterns asked again, so a card that also
        // attacks a hand elsewhere keeps the tag.
        private static readonly Regex NotAnAttackOnAHand = Rx(
            @"[^.\n]*causes? you to discard this card[^.\n]*"
            // …with the sentence that WATCHES the loot's discard, "If that player
            // discards an artifact card this way, untap this creature" (Lumengrid
            // Augur, Filter alone by hand 2026-12-10, a veto: the loot and its
            // rider are one ability; Reckless Scholar, the loot alone, was already
            // blank). Counted: "loot, then if that player discards" 0 of 1 reviewed
            // tagged Discard; the same words after a discard that attacks (Tainted
            // Specter) keep the tag through that discard, which is not blanked.
            // The loot discards one or two cards, or as many as it drew, "draws
            // three cards, then discards three cards" (Cephalid Coliseum), connive's
            // "its controller draws a card, then discards a card" included
            // (2026-12-20). One that discards MORE (Wistful Thinking, Urza's Guilt)
            // or AT RANDOM (Burning Inquiry, Balor) attacks the hand and stays.
            + @"|(?:target player|defending player|each player|that player|its controller)[^.\n]{0,30}"
            + @"draws? (?:(?<drawn>\w+) cards?|[^.\n]{0,20}cards?),? then discards? (?:a|two|\k<drawn>) cards?\b(?! at random)"
            + @"(?:\. if that player discards [^.\n]*)?"
            // A loot that keeps more than it takes, by a land discarded (Compulsive Research) or
            // by the numbers (Careful Consideration, ruled 2026-12-24).
            + @"|target player draws \w+ cards\. then that player discards \w+ cards unless they discard [^.\n]*"
            + @"|target player draws four cards, then discards three cards"
            // Your OWN loot after a trigger that names a player, "deals damage to
            // an opponent, draw a card, then discard a card" (Looter il-Kor; 0 of
            // 8 reviewed so worded are tagged, 2026-12-20).
            + @"|, (?:you may )?draw (?:a|two|three) cards?, then discard (?:a|two) cards?"
            + @"|whenever (?:an opponent|a player|one or more (?:of your )?opponents?) discards? [^,\n]*,"
            + @"|its controller may discard[^.\n]*"
            + @"|each player (?:on your team )?may discard[^.\n]*"
            // The hand each player EXILED to draw seven comes back at the end
            // step and the seven are discarded, Memory Jar's whole cost: CardAdvantage
            // alone by hand, 2026-12-10 (1 of 1; the Discard it drew was the
            // wheel of Wheel of Fortune read onto a card that attacks no hand).
            + @"|at the beginning of the next end step, each player discards their hand and returns to their hand each card they exiled this way"
            // "Each player discards ANY NUMBER of cards, then draws that many" is
            // the same choice, ruled 2026-11-10 (Flux -Discard by name; Steal the
            // Show, Fervent Mastery the same words): a loot given away, Filter.
            + @"|(?:each player|target player|target opponent|each opponent|an opponent) discards any number of cards[^.\n]*"
            + @"|each player [^.\n]{0,60}\bunless they discard (?:a|two) cards?"
            + @"|at the beginning of each player's upkeep, that player [^\n]{0,200}?\bthey discard (?:a|two) cards?"
            // WARD paid in a discard, with its reminder ("counter it unless that
            // player discards a card"), is the toll on THEIR spell, like the ward
            // paid in life (Protection, not Burn): Westgate Regent, ruled
            // 2026-11-24 (V). 9 of the 10 other reviewed ward-discard cards are
            // untagged (Maha, Sunset Saboteur, Scavenger Regent, Saruman of Many
            // Colors, Arna Kennerud, Timothar …); the tenth, Spectral Snatcher of
            // 09-12, is reached and handed back.
            + @"|\bward—discard [^\n]*");
    }
}
