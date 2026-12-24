using System.Globalization;
using System.Text.RegularExpressions;

using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Patterns for the tags about CARDS moving: CardAdvantage, Filter, Reanimate
    /// and Regrowth. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Shapes that LOOK like repeatable or multi-card draw and are not. The
        // first three (loot, cycling, replacement) are no new ruling — each
        // follows from one already made, and together they took CardAdvantage from 135 wrong out of 355 fired to 39
        // out of 263 (precision 62.0% -> 85.2%).
        //
        //   A loot draws and discards in the same breath. "Draw then discard is
        //   Filter alone" was ruled on 2026-09-04 and never applied on this side,
        //   so Bazaar of Baghdad and every "draw a card, then discard a card"
        //   vehicle counted as advantage.
        private static readonly Regex Loot = Rx(
            @"draws? [\w]+ (?:additional )?cards?, then discards?"
            + @"|discards? [\w]+ cards?[^\n.]{0,20}(?:if you do, )?draws? [\w]+ cards?"
            + @"|you may discard a card\. if you do, draw"
            // The same loot with the halves in a sentence each, which the two
            // patterns above cannot cross because neither lets a full stop
            // through. Confirmed as parity on 2026-09-20 by the ruling that put
            // Brainstorm back in Filter: Rook Turret and Oblivious Bookworm say
            // "you may draw a card. If you do, discard a card" and neither is
            // tagged, and Reckless Detective charges the card with a "sacrifice
            // an artifact or" in front of it.
            + @"|draws? \w+ cards?\. if you do, discards?"
            + @"|discards? \w+ cards?\. if you do, draws?"
            // …and the halves joined by THEN across a full stop, which is the
            // same sentence pair with the condition left out. Ill-Timed
            // Explosion draws two and hands two back, and was reading as
            // advantage on top of the Filter it already had.
            + @"|draws? \w+ cards?\. then you may discards? \w+ cards?"
            // Two more named Filter by the human on 2026-09-27: a LAND may stand
            // in for the card (Highway Robbery), and N for N is still level
            // (Horrid Shadowspinner draws its power and discards as many).
            + @"|discards? a card or sacrifice (?:a|an) \w+\. if you do, draws?"
            + "|" + DrawThatManyHandedBack);

        // N for N, in Loot above and in the Filter table (Rules.cs), the wheel
        // of a hand into as many cards included (Laquatus's Creativity).
        private const string DrawThatManyHandedBack =
            @"(?:draw cards equal to [^.\n]{1,40}\. if you do, discard that many cards"
            + @"|draws? cards equal to [^.\n]{1,60}, then discards? that many cards)";

        //   Cycling pays a card to replace itself: exactly parity. It fired only
        //   because its REMINDER text spells out an activated ability that draws.
        private static readonly Regex Cycling = Rx(@"discard this card: draw a card");

        //   …and only the draw OF THE CYCLING, read 2026-11-28: a card that draws
        //   on its own as well keeps that draw — Boon of the Wish-Giver's "Draw
        //   four cards", Reconnaissance Mission's draw on every hit, both
        //   +CardAdvantage by hand on 2026-11-27 (2 of 2 reviewed with a draw of
        //   their own; Ominous Seas and Unpredictable Cyclone, untagged, only
        //   replace a draw). The card is asked again with the reminder blanked.
        private static readonly Regex CyclingReminder = Rx(@"\([^)\n]*discard this card: draw a card[^)\n]*\)");

        private static bool DrawsBesidesItsCycling(Card card, string text) =>
            Classify(new OneAbility(card, CyclingReminder.Replace(text, " "))).HasFlag(CardEffect.CardAdvantage);

        //   And a REPLACEMENT draw adds nothing at all — it spends the draw you
        //   were going to have anyway on something else. Ruled 2026-09-21: all
        //   three reviewed cards written this way are untagged, and each is
        //   tagged for what it swaps the draw FOR instead (Aladdin's Lamp
        //   Filter, Mangara's Tome and Ring of Ma'rûf Tutor).
        private static readonly Regex ReplacesTheDraw = Rx(
            @"the next time you would draw a card");

        //   A DRAW THE CARD CANNOT MAKE HAPPEN BY ITSELF is not in the count,
        //   ruled 2026-11-07 as part of the definition ("Dentro il conto"): a
        //   card that never arrives is not a card. It was "la difficoltà di
        //   trigger" from 2026-09-21, read one card at a time; the shapes below
        //   are now the principle's three ways and not exceptions. CHANCE —
        //   a coin flip (Goblin Artisans), a card name to guess (The Clone
        //   Saga, Diviner's Lockbox), a life swap that has to leave you worse
        //   off (Mister Negative). A SECOND CARD OF YOURS aimed at it — an
        //   Aura spell or an activated ability targeting it (Fugitive Druid,
        //   Professor Hojo). THE OPPONENT'S CHOICE — aiming at the card itself
        //   (Altanak), paying to free their creature (Hold for Ransom),
        //   handing your creature back, or attacking their own teammate, which
        //   in the cube's 2vs2 never happens (Karazikar, the Eye Tyrant).
        //
        //   Surrak, Elusive Hunter was the line this did not cross until
        //   2026-11-12 (C1): an opponent's spell touching your creatures is
        //   their choice too, and it is in the list below. Not a draw the
        //   card feeds itself: Avatar Aang's "whenever you ... firebend, draw a
        //   card" was a difficulty from 2026-09-22 and is CardAdvantage since
        //   2026-11-07, because its own firebending 2 fires on every attack.
        //   Nor a common event that other cards bring about (Lich and Marina
        //   Vendrell's Grimoire draw on any life gained, both CardAdvantage).
        private static readonly Regex ADrawYouCannotCount = Rx(
            @"flip a coin[^\n]{0,80}draws? (?:a|one) card"
            // Mister Negative draws only when the life he swapped left him
            // WORSE OFF, which is the same "you cannot ask for this" the coin
            // flip is; he was hand-tagged Steal alone, and is Burn alone since
            // the swap went to Burn on 2026-11-08.
            + @"|exchange life totals[^\n]{0,80}draws? that many cards"
            + @"|becomes? the target of an (?:aura spell|activated ability)[^\n]{0,80}draws? (?:a|one) card"
            + @"|become the target of an activated ability, draws? (?:a|one) card"
            // A creature dealing combat damage to its OWNER needs a creature
            // that was handed to somebody else, a trigger the card cannot count
            // on (the trigger-difficulty family, one card at a time): The Beast,
            // Deathless Prince, the one reviewed card that says it, is Steal
            // alone by hand (read 2026-10-16).
            + @"|combat damage to its owner,[^\n]{0,40}draws? (?:a|one) card"
            // Anything of yours becoming the target of an opponent's spell or
            // ability waits on THEIR choice, ruled 2026-11-12 (C1, under the
            // definition of 2026-11-07): the card itself (Altanak,
            // Cactarantula, read 2026-10-16) and the board alike — Battle
            // Mammoth's "a permanent you control" and Fey Steed's "a creature
            // or planeswalker", untagged by hand; Surrak, Elusive Hunter and
            // Elrond, Master of Healing, tagged under the 10-16 reading that
            // the board "happens by itself", handed back. 0 of 6 reviewed now.
            // Two cards wait on the same choice: Warden of the Woods' "you may
            // draw two cards", untagged by hand (read 2026-11-28, 1 of 1).
            + @"|\bbecomes? the target of a spell or ability an opponent controls, (?:you may )?draws? (?:(?:a|one) card|(?:two|three) cards)"
            // …and the card becoming the target of a spell YOU control, which
            // needs a second card of yours aimed at it (Nadu's reading, below):
            // Stormchaser Drake, untagged by hand, the one reviewed card that
            // says it (read 2026-11-12).
            + @"|\bbecomes? the target of a spell you control, (?:you may )?draws? (?:a|one) card"
            // A hit only a creature TOKEN can bring, on a card that makes none:
            // Curiosity Crafter, untagged by hand, the one reviewed card that
            // says it (read 2026-11-12).
            + @"|\bwhenever a creature token you control deals combat damage to a player, (?:you may )?draws? (?:a|one) card"
            // Handing a permanent of yours to another player for the card left
            // this list on 2026-10-14 ("Tutti e due CA"): Discerning Financier
            // gives away a Treasure and Stiltzkin, Moogle Merchant any permanent,
            // and both draw. Yes Man, Personal Securitron, tagged, gives ITSELF.
            // A CHOSEN CARD NAME asks you to name a card and then meet it
            // (2026-09-22): The Clone Saga draws only if a creature with the
            // name you picked connects, that same turn. Diviner's Lockbox
            // guesses the top card by name for three ("No CA, è difficoltà",
            // 2026-10-23), OVERTURNED 2026-12-12 ("Mettiamo CA ad entrambe"):
            // it is read by DivinersLockboxGuess, and this alternative never
            // matched it ("choose a card name," has a comma, no full stop;
            // measured: it keeps only The Clone Saga out). BENDING
            // left this list on 2026-11-07, see above.
            + @"|choose a card name\.[^\n]{0,120}with the chosen name"
            // An opponent attacking ANOTHER opponent, which the cube's 2vs2
            // never produces: the two are a team (Karazikar, the Eye Tyrant,
            // untagged by hand 2026-11-06, read 2026-11-07, "In 2vs2 non scatta").
            + @"|whenever an opponent attacks another one of your opponents"
            // A draw an OPPONENT buys for you: Hold for Ransom hands the
            // creature it holds "{7}: Hold for Ransom's controller sacrifices
            // it and draws a card", the price of letting it go (Pacify alone
            // by hand, read 2026-10-23).
            + @"|'s controller sacrifices it and draws (?:a|one) card");

        //   A LOOT EVERY PLAYER MAY TAKE is parity for each of them, yours
        //   included: Mog, Moogle Warrior's "each player may discard a card.
        //   Each player who discarded a card this way draws a card".
        //
        //   This was EverybodyDrawsTheSame until 2026-11-07, which also read a
        //   draw the OTHER SIDE gets in the same breath as parity across the
        //   table (Tataru Taru, The Legend of Yangchen). OVERTURNED by the
        //   definition of 2026-11-07, which counts YOUR cards only ("Conto
        //   netto", against "Carta che l'avversario non ha"): Yangchen's "You
        //   may have target opponent draw three cards. If you do, draw three
        //   cards" is +2 for you whatever they draw, like Howling Mine, and
        //   Tataru Taru's enters draw is a cantrip either way.
        private static readonly Regex EachPlayerMayLoot = Rx(
            @"each player[\w ,'-]{0,30}discards?[^\n]{0,60}"
            + @"each player who discarded[^\n]{0,40}draws?");

        // EXILE AND PLAY IT FROM THERE, in the five wordings the tag could not
        // read. Ruled 2026-09-21: the human confirmed the whole family is
        // CardAdvantage, and it was the single biggest hole left — twenty
        // reviewed cards, every one tagged, every one missed, because each
        // writes the same idea differently.
        //
        //   1. Dig until a nonland card turns up and play it (Solstice
        //      Revelations, Breaching Dragonstorm). DISCOVER spells the same
        //      thing out in its reminder text, and joined this pattern until
        //      2026-09-29 — see Discovers for why it is asked apart now, and
        //      why this pattern is asked with reminder text blanked.
        //   2. A standing permission over a growing pile: "you may play cards
        //      exiled with this creature" (Evendo Brushrazer, Urianger, Wheel of
        //      Potential, Triple Triad).
        //   3. The pile going to your HAND instead (Necropotence, Duplicity,
        //      Knowledge Vault).
        //   4. Casting from among the exiled cards for free (Kefka, Portent of
        //      Calamity, Etrata).
        //   5. The top of SOMEBODY ELSE'S library, which the several-cards rule
        //      already read for a count but not for one card (Vaan).
        private static readonly Regex ExileAndPlayFromThere = Rx(
            // Not a card exiled only to count its mana value as damage (Undying Flames).
            @"exiles? cards? from the top of your library until you exile a nonland card"
            + @"(?!\. [^.\n]{0,40}\bdeals damage [^.\n]*\bequal to that card's mana value)"
            + @"|(?:play|cast) (?:any number of |all |the )?(?:cards?|spells?|them)"
            + @"[\w ,'-]{0,30}exiled (?:with|this way|by)"
            // …and the same permission naming the pile in the singular, which
            // is how a card that exiles ONE card writes it: "you may cast the
            // exiled card without paying its mana cost" (Etrata).
            + @"|you may cast the exiled cards?"
            + @"|exiles? the top card of your library face down[^\n]{0,90}(?:put )?that card into your hand"
            // "Into their OWNERS' HANDS", the plural, and "exiled with IT":
            // Connecting the Dots and Expert-Level Safe, CardAdvantage by
            // hand, were missed on those two words (read 2026-10-16, 2 of 2).
            // Only "ALL cards exiled with it": Toluz, Clever Conductor returns
            // what its discards left behind when it dies, and is a Filter.
            + @"|cards?[\w ]{0,12}exiled with this [\w]+ into (?:your|their owners?'?s?'?) hands?"
            + @"|all cards exiled with it into (?:your|their owners?'?s?'?) hands?"
            + @"|(?:cast|play) (?:a |any number of )?(?:spells?|cards?)[\w ,'-]{0,40}"
            + @"from among (?:the |cards )?exiled"
            // …and the pile NAMED BY ITS COUNTER, a standing permission to play
            // lands and cast spells from elsewhere (Kagha, Shadow Archdruid,
            // read 2026-10-30, 9 of 10), read 2026-11-13: Grolnok, the Omnivore's
            // "from among cards you own in exile with croak counters on them"
            // and Draugr Necromancer's "from among cards in exile your opponents
            // own with ice counters on them" (an opponent's creature, played by
            // you on every hit, the reading of 2026-11-10), both CardAdvantage by
            // hand. Counted: 2 reviewed cards say it as a line of its own, 2
            // tagged, no unreviewed card; Gix, Intellect Devourer and Elder Brain,
            // tagged, say "exiled this way / with this creature" and were read
            // already. ONLY as a line of its own: the same permission behind a
            // trigger is a cast per event, not a standing one — The Dragon-Kami
            // Reborn's "Whenever this creature or a Dragon you control dies, you
            // may cast a creature spell from among cards you own in exile with
            // hatching counters" is Filter alone by hand (read without the
            // anchor: 5 reviewed right, 1 wrong, and Goliath Daydreamer's attack
            // trigger, unreviewed, moved with it).
            + @"|(?<=\n|^)you may (?:play lands and )?cast spells from among cards (?:you own |your opponents own )?in exile "
            + @"(?:you own |your opponents own )?with \w+ counters on them"
            // The count is optional here too: Vaan exiles THE TOP CARD of the
            // player he hit and says "You may cast it", one card at a time and
            // every combat. "Their library" joins "that player's" because
            // Outrageous Robbery writes the same sentence that way, and the
            // permission is allowed a few words of its own ("You may look at
            // and play those cards").
            // The window is 40 and not 80, and the permission may not be for
            // ONE OF the cards. Both were measured: at 80 the pattern reaches
            // past a price into a permission on the far side of it (Reno and
            // Rude charges a creature or artifact for the card it exiled and is
            // Steal), and "you may play ONE of those cards" is the several-for-
            // one count that ExileSeveralAndChooseOne already rules is a Filter
            // (Fire Lord Ozai).
            + @"|exiles? the top (?:\w+ )?cards? of (?:that|target|each|their) ?(?:player|opponent)?'?s? ?library"
            + @"[^\n]{0,40}(?:you )?may [\w ]{0,25}(?:cast|play)(?! one of those)");

        // A one-card draw on a spell that can be CAST TWICE is two cards for
        // one, which is the same count Welcome the Dead's flashback makes.
        // Unending Whisper is "Draw a card." plus harmonize and nothing else.
        // A SELECTION BEFORE THE ONE CARD is the same count, ruled 2026-11-10
        // ("Solo CA", asked on Scour All Possibilities against Unending
        // Whisper): "Scry 2, then draw a card" or one of the top few into the
        // hand, cast twice, is a certain gain and so this tag alone, Filter
        // going by the 2026-09-27 rule. Scour All Possibilities, Dreams of
        // Laguna and Resentful Revelation named (Filter alone by hand, 0 of 3).
        private static readonly Regex OneDrawButTwoCasts = Rx(
            @"^(?:(?:scry|surveil) \d+, then )?draw a card\."
            + @"|^look at the top (?:two|three|four|five|x|\d+) cards of your library\. "
            + @"put one of them into your hand and the (?:rest|other)\b"
            // …and one card of a TYPE revealed from among them, read 2026-11-12:
            // Tapping at the Window's "You may reveal a creature card from among
            // them and put it into your hand" with flashback (CardAdvantage and
            // Filter by hand, the one reviewed card; Arcane Infusion, unreviewed,
            // says the same for an instant or sorcery).
            + @"|^look at the top (?:two|three|four|five|six|seven|x|\d+) cards of your library\. "
            + @"you may reveal an? [\w ]{1,30} card from among them and put it into your hand\b"
            // …and a draw that is CONDITIONAL, read 2026-11-24: Cling to
            // Dust's "If it was a creature card, you gain 3 life. Otherwise, you
            // draw a card" with escape is one card for one on the first cast
            // and a card again on the second, "a one-card draw on a spell that
            // can be cast twice is two cards for one" (above), CardAdvantage
            // alone by hand, 1 of 1: no other spell draws only when the card it
            // exiled is not a creature.
            + @"|^exile target card from a graveyard\. if it was a creature card, you gain 3 life\. otherwise, you draw a card\.",
            RegexOptions.Multiline);

        // JUMP-START pays a card from the hand for its second cast, so one card
        // cast twice is parity under the net count of 2026-11-07: minus one,
        // plus one, then minus one, plus one. Start the TARDIS is Filter alone
        // by hand; Radical Idea ("Draw a card." and jump-start, unreviewed)
        // lost the tag OneDrawButTwoCasts had given it.
        private static readonly Regex PaysACardForTheSecondCast = Rx(@"^jump-start\b", RegexOptions.Multiline);

        // The same count for ONE CARD FETCHED BACK to the hand, ruled 2026-11-10
        // ("CA ok"): Inspiration from Beyond, Regrowth alone by hand on 09-23,
        // returns an instant or sorcery and does it again with its flashback,
        // minus one, plus one, plus one. It overturns the reading of the cipher
        // ruling the same day, which had kept Midnight Recovery out on that card
        // and Charred Graverobber (0 of 2). The noun is a card TYPE or none: a
        // creature type is the tribal ruling of 2026-10-16, and Charred
        // Graverobber's "outlaw card" (Assassins, Mercenaries, Pirates, Rogues
        // and Warlocks) stays Regrowth alone, as the hand left it on 09-25.
        private static readonly Regex OneRegrowthButTwoCasts = Rx(
            @"\breturn (?:target|an?|up to one target) "
            + @"(?:(?:instant or sorcery|creature|artifact|enchantment|land|permanent|nonland) )?"
            + @"card from your graveyard to your hand\b");

        // A trigger on DAMAGE AT LEAST THE CARD'S TOUGHNESS fires once, because
        // the creature dies of it. Ruled 2026-11-10 ("La tua analisi è corretta,
        // correggi"): Innocent Bystander, a 2/1 that investigates when it is
        // dealt 3 or more, makes one Clue, a rider, untagged by hand on 09-23.
        // Classify reads it as "When". A bare "is dealt damage" (Ripjaw Raptor,
        // Body of Knowledge) and a threshold under the toughness stay as they
        // are, and so does a toughness that is not a number.
        private static readonly Regex DealtItsToughnessOrMore = Rx(
            @"\bwhenever (this creature is dealt (?<n>\d+) or more damage\b)");

        private static bool DiesOfTheDamageItTriggersOn(Card card, string text)
        {
            Match m = DealtItsToughnessOrMore.Match(text);
            return m.Success
                && int.TryParse(card.Toughness, NumberStyles.Integer, CultureInfo.InvariantCulture, out int toughness)
                && int.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) >= toughness;
        }

        // …unless the pile is THEIRS. The second wording above reads "you may
        // cast cards exiled with Azula", and Azula exiles a creature an
        // opponent controls and a card from their graveyard — Removal alone by
        // hand, no CardAdvantage (it was Steal too until 2026-11-08, when a card
        // of theirs played stopped being a theft). Crabomination is the
        // same card with three zones. What separates them from Vaan and
        // Outrageous Robbery, which ARE tagged CardAdvantage, is that those two
        // take the top of an opponent's LIBRARY: cards nobody had yet.
        private static readonly Regex ThePileIsTheirsAlready = Rx(
            @"exiles? an? [\w ]{0,20}(?:creature|permanent) they control"
            // Crabomination reaches three zones in one sentence and puts the
            // library first, so the graveyard half sits 32 characters in where
            // 25 were allowed; the hand is the same robbery in a third place.
            + @"|exiles? [\w ,]{0,60}card at random from their (?:graveyard|hand)"
            // Their GRAVEYARD said the long way round, which is the commonest
            // wording of all: "exile up to one card from that player's
            // graveyard" and then a permission to cast it (Hama, the
            // Bloodbender). Six reviewed cards reach into a named opponent's
            // graveyard and not one of them was CardAdvantage when read — they
            // were Reanimate and Steal, because the card was already somebody's;
            // the Steal went on 2026-11-08 (Steal.md: a card of theirs played).
            + @"|cards? from (?:that|target|an) (?:player|opponent)'?s graveyard"
            // …and their HAND, one card chosen from it: Null Summoner exiles
            // it as it enters and may cast it later, Discard alone by hand
            // (read 2026-11-28, Hama's one card once; 0 of 4 reviewed that
            // choose and exile a card from a revealed hand are tagged).
            + @"|reveals their hand\. you choose an? [\w ]{0,20}card from it\. exile that card"
            // …and their SPELL, exiled off the stack and cast for free:
            // Smirking Spelljacker, the one reviewed card written this way,
            // is Counter by hand and not CardAdvantage (read 2026-10-16, 0 of 1
            // tagged). Any target spell too: Gale's Redirection, Counter by hand
            // (read 2026-10-23). Both were Steal as well until 2026-11-08.
            + @"|exile target spell\b");

        //   An ability that sacrifices the permanent runs once, so it is not the
        //   repeatable draw the 2026-09-11 ruling asked for — the same reading
        //   that keeps a one-shot sacrifice out of the Sacrifice tag.
        //
        //   The sacrificing line has to be the line that DRAWS, added
        //   2026-09-21. Asked of the whole card it billed a draw to whatever
        //   ability happened to eat the permanent, which is a different ability:
        //   Cryogen Relic draws when it enters and again when it leaves, and
        //   separately sacrifices itself to stun a creature, and was losing the
        //   tag to the stun. Same correction RepeatableWording needed on
        //   2026-09-20, and for the same reason.
        private static readonly Regex DrawBySacrificingItself = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}:[^\n]{0,90}draw", RegexOptions.Multiline);

        //   …except when the ability is printed INSIDE QUOTES and handed to a
        //   whole class of permanents, where "this permanent" is a different
        //   body every time and the card spends none of itself. Mnemonic Sliver
        //   gives every Sliver "{2}, Sacrifice this permanent: Draw a card" and
        //   is the only reviewed card written that way; the Clue token's
        //   identical reminder text is read by the Clue rules instead, which
        //   already ask whether the card makes one Clue or many. Same reading
        //   as OnlyPumpsInsideQuotes gives Buff. Added 2026-09-20.
        private static readonly Regex DrawGrantedToOtherPermanents = Rx(
            @"(?:(?:all|each) [\w' -]{0,20}|[\w' -]{0,20} you control) ha(?:s|ve) "
            + @"""[^""]{0,40}sacrifice this [\w]+[^""\n:]{0,20}: ?draw");

        //   …and when the card BUYS ITSELF BACK. Esoteric Duplicator's draw
        //   sacrifices the artifact, and the trigger above it turns that
        //   sacrifice into a token copy of the same artifact, so the ability is
        //   on the table again and the card was never spent. Ruled 2026-09-20
        //   after it was put to the human as the one card standing against the
        //   self-sacrifice rule; it is the only reviewed card written this way.
        private static readonly Regex SacrificeRefundedByACopy = Rx(
            @"whenever you sacrifice this [\w]+[^\n]{0,120}create a token that's a copy of that");

        //   And five more ways the same card is handed back, which the loot
        //   pattern above does not cover because none of them says "discard"
        //   in the loot's order: putting cards from your hand on top (Dream
        //   Cache), shuffling one in (Lat-Nam's Legacy), paying back the card
        //   you just drew (Jandor's Ring), a discard unless something else is
        //   paid ("then discard N cards unless"), and a discard split across two
        //   sentences (Green Goblin, Alpharael). Added 2026-09-16.
        //   Not the card put on top as the COST of an activation, read
        //   2026-12-08: Hidden Retreat's and
        //   Penance's "Put a card from your hand on top of your library:" pay
        //   for a prevention and select nothing (Protection alone by hand, 2 of
        //   2; Leashling, unreviewed, loses the Filter it had from it).
        //   The bottom of the library is the same price as the top after a draw
        //   (Sawtooth Loon); put there first, before the draw, it is a rider of
        //   the removal spell and not Filter (Fire Prophecy, Volcanic Spite).
        private static readonly Regex DrawPaidForWithACard = Rx(
            // Nor the one card put back after drawing the WHOLE library (Enter
            // the Infinite, read 2026-12-23): the gain is all the others.
            @"(?<!\bnumber of cards in your library, then )put \w+ cards? from your hand[^\n]{0,30}on top(?! of your library:)"
            + @"|draws? \w+ cards?, then put \w+ cards? from your hand on the bottom of your library"
            + @"|shuffle (?:a|\w+) cards? from your hand into your library\. if you do, draw"
            + @"|discard the last card you drew"
            + @"|then discard \w+ cards? unless"
            + @"|discards? a card\. then draws? a card");

        // Casting out of a graveyard or out of exile is only advantage when you
        // can go back to it, ruled 2026-09-16 — one flashback card is one card.
        // The negative lookahead is what keeps warp and flashback REMINDER text
        // out: those say "you may cast THIS CARD", and from your hand at that.
        private static readonly Regex CastsAStreamFromElsewhere = Rx(
            // "From AMONG CARDS IN your graveyard" is the same permission with
            // three more words in it, and the Regrowth patterns already read it
            // that way. Banon, the Returners' Leader casts one creature out of
            // the graveyard on each of your turns and was missing the tag for
            // no better reason than the wording (2026-09-20).
            // The card may be DESCRIBED between its noun and the zone: Seifer
            // Almasy casts "target instant or sorcery card WITH MANA VALUE 3 OR
            // LESS from your graveyard" on every hit, and the window stopped at
            // the noun.
            // A land may come first: Kagha, Shadow Archdruid's "Once during
            // each of your turns, you may play a land or cast a permanent
            // spell from among cards in your graveyard …" (read 2026-10-30).
            // The land may be described and given its own zone: Serra
            // Paragon's "play a land from your graveyard or cast", The Eighth
            // Doctor's "play a historic land or cast", both CardAdvantage since
            // 2026-11-07 ("Tutti CA": a card every turn).
            @"you may (?:play a (?:\w+ )?land(?: from your graveyard)? or )?cast (?!this card|it\b)[\w ,'-]{0,40}(?:spells?|cards?)[\w ,'-]{0,40} "
            + @"from (?:among )?(?:cards in )?your graveyard"
            // Granting FLASHBACK to a graveyard wholesale is the same standing
            // permission written as a keyword — Iroh, Grand Lotus gives it to
            // every instant and sorcery you own during your turn.
            + @"|cards? in your graveyard ha(?:s|ve) flashback"
            + @"|you may (?:cast|play) (?!this card|it\b)[\w ,'-]{0,40}(?:spells?|cards?) from exile"
            + @"|(?:spells?|cards?)[\w ,'-]{0,20}(?:can be cast|may be cast) from your graveyard"
            // The same stream written as an impulse out of the graveyard rather
            // than a permission to cast from it: Tersa Lightshatter exiles a
            // card at random from your graveyard on every attack and lets you
            // play it. Ruled 2026-09-20 with Tersa's own reason — the loot half
            // of that card nets nothing and it is this attack trigger that
            // earns the tag. One reviewed card is written this way and it is
            // tagged; the shape is kept narrow on purpose, because "exile cards
            // from your graveyard" is also how escape and delve charge a cost.
            + @"|exiles? [\w ,'-]{0,30}cards? [\w ,'-]{0,20}from your graveyard"
            + @"[^\n]{0,60}you may play (?:that card|it)\b"
            // …and a trigger ON A DISCARD that exiles ONE OF THEM and casts it
            // (Inti, Seneschal of the Sun and Monument to Endurance, ruled
            // 2026-10-13: a trigger on a discard that draws or impulses is this
            // tag), read 2026-11-13: Conspiracy Theorist's "Whenever you discard
            // one or more nonland cards, you may exile one of them from your
            // graveyard. If you do, you may cast it this turn" is Containment
            // Construct's "that card … play" with other nouns (CardAdvantage and
            // Filter by hand, the Filter being its attack loot). Counted: 1
            // reviewed card says "exile one of them", tagged. Widening the
            // existing alternative from "play" to "cast" was measured and
            // rejected: it reaches Tlincalli Hunter and Radiant Scrollwielder,
            // Regrowth alone by hand (0 of 2 tagged), and two unreviewed.
            + @"|exiles? one of them from your graveyard[^\n]{0,60}you may (?:cast|play) (?:that card|it)\b"
            // The card CHOSEN in your graveyard first and cast after: Conduit
            // of Worlds, on every tap (tagged, 2026-10-14).
            + @"|choose target [\w ]{0,30}card in your graveyard[^\n]{0,80}you may cast that card"
            // Out of ANY graveyard, every turn (Coram, the Undertaker, tagged,
            // read 2026-10-27, 1 of 1: their graveyard on a repeat is this tag
            // by the ruling of 2026-10-16, Saruman of Many Colors).
            + @"|you may (?:play|cast) [\w ,'-]{0,40}(?:spells?|cards?) from among cards in graveyards");

        // "Once during each of your turns" and "During your turn, you may" are
        // permissions that keep standing, so they are repeatable with no trigger
        // word for RepeatableWording to find.
        private static readonly Regex StandingPermission = Rx(
            @"once during each of your turns|during your turn,|each of your turns");

        // A WINDOW OF ONE TURN on the graveyard, opened once, plays as many cards
        // as the turn allows and is CardAdvantage beside Regrowth, ruled
        // 2026-11-07 ("CA come la finestra", the draw window of 2026-11-03):
        // Gaea's Will and Yawgmoth's Will, The Great Work's chapter III, Past in
        // Flames' flashback for a turn, Mizzix's Mastery overloaded. It
        // overturns "Una volta = no CA" of 2026-10-16 for the window only; ONE
        // card cast from the graveyard this turn stays Regrowth alone, which is
        // why "spells" is plural and "target card" is not read.
        private static readonly Regex GraveyardWindowForOneTurn = Rx(
            // …and the window on THEIR graveyards, read 2026-12-12: Shaman's
            // Trance's "You may play lands and cast spells from other players'
            // graveyards this turn" (1 of 1, tagged by hand).
            @"you may play lands and cast spells from other players' graveyards this turn"
            + @"|until end of turn, you may (?:play lands and )?cast (?:[\w ]{0,40} )?spells from (?:your|any) graveyards?"
            + @"|\beach [\w ]{0,40}cards? in your graveyard gains? flashback until end of turn"
            + @"|exile target card [^\n]{0,40}from your graveyard\. for each card exiled this way, copy it, "
            + @"and you may cast the copy[^\n]*\noverload\b");

        // The readings of 2026-11-07, each a card reviewed on 2026-11-06 or a
        // known disagreement that the net count reads, no ruling asked:
        //   STORM COPIES AN IMPULSE, one card off the top per copy (Galvanic
        //   Relay, +CardAdvantage by hand) — StormKeyword beside ImpulseDraw in
        //   Classify. Read from the text, not card.Keywords: the keyword line is
        //   printed, and a card built without its keyword list stays readable.
        //   A PILE EXILED BY THE CARD comes into the hand on a repeating
        //   trigger (Wall of Mourning's coven end step, two cards in 2vs2).
        //   THE TOP OF THEIR LIBRARY playable on every upkeep (Xanathar, Guild
        //   Kingpin) — see TheirTopForYou.
        //   SEVERAL CREATURE CARDS milled onto the battlefield and RETURNED to
        //   the hand at the end step, not sacrificed (Random Encounter).
        //   ONE CARD, THEN TRANSFORM THIS: the ability runs once (Ecstatic
        //   Awakener, untagged by hand on 2026-11-06), the TransformsItselfAway
        //   reading of 2026-09-22 asked of the draw.
        //   A FACE-DOWN CARD THAT DIES and is cast as itself, every time (Cryptic
        //   Pursuit): the manifest is a body (Tokens, 1 of 11 tagged), the cast
        //   that follows is the card.
        private static readonly Regex StormKeyword = Rx(@"^storm(?: \(|$)", RegexOptions.Multiline);

        // …and the same pile taken into the hand by an ACTIVATED ability, the
        // pile named by its counter, read 2026-11-13: Kianne, Dean of Substance's
        // "{X}{U}{U}, {T}: Exile the top X cards … and put a study counter on each
        // of them. Then you may put a card you own in exile with a study counter
        // on it into your hand", on top of its {T} that stocks the same pile
        // (Tokens, CardAdvantage and Filter by hand; the Filter is the {T}, a
        // separate ability, C4 of 2026-11-12 and Qiqirn Merchant 2026-09-29).
        // Counted: 2 reviewed cards put a card exiled with a counter or "with
        // this" into the hand (Kianne, Wall of Mourning), both tagged, and only
        // Kianne says it as an activated cost.
        private static readonly Regex ExiledPileIntoTheHandEachTurn = Rx(
            @"^(?:[\w ]+ — )?at the beginning of [^\n]{0,120}\bput a card exiled with this \w+ into (?:your|its owner's) hand"
            + @"|^[^\n:]{1,70}:[^\n]{0,160}\bput a card you own in exile with an? \w+ counter on it into your hand",
            RegexOptions.Multiline);

        private static readonly Regex MilledCreaturesBackToHand = Rx(
            @"\bput each (?:creature|nonland|permanent) card milled this way onto the battlefield\b"
            + @"[^\n]{0,120}\breturn (?:those|the) creatures to their owner's hand");

        private static readonly Regex DrawsOnceThenTransforms = Rx(
            @"^[^\n:]{0,80}:[^\n]{0,20}\bdraws? (?:a|one) card, then transforms? this ", RegexOptions.Multiline);

        //   A SELF-SACRIFICE withdraws only the card it pays for: Investigator's
        //   Journal's "{2}, Sacrifice this artifact: Draw a card" sits under
        //   "{2}, {T}, Remove a suspect counter from this artifact: Draw a card",
        //   which comes round once per counter (+CardAdvantage by hand
        //   2026-11-06). Reminder and quoted text are not the card's own.
        private static bool AnotherAbilityDrawsAgain(string text) =>
            Abilities(text).Any(a =>
            {
                string own = Quoted.Replace(Parenthetical.Replace(a, " "), " ");
                return !DrawBySacrificingItself.IsMatch(own) && YouDraw.IsMatch(own)
                    && AbilityRepeatsAtNoCostToItself(own);
            });

        private static readonly Regex FaceDownCardDiesAndIsCast = Rx(
            @"\bwhenever a face-down creature you control dies, [^.\n]{0,60}\. you may cast that card");

        //   The counting exception. A loot that draws THREE and discards one is
        //   not parity, it is a Careful Study with a bonus — the guard was written
        //   for the 1-for-1 case and was swallowing Emmessi Tome and Casting of
        //   Bones with it. Only a PROVABLE gain rescues the tag: both counts have
        //   to parse and the draw has to be the bigger one, so anything unreadable
        //   stays parity.
        //   Ruled again 2026-09-19, and this time from BOTH sides: the net is
        //   the whole answer. Any net gain is CardAdvantage and stops being
        //   Filter; a net of zero — discard two draw two — is Filter and never
        //   CardAdvantage. Measured over the reviewed set before the ruling: of
        //   the 41 cards that net nothing, 38 are Filter and 3 are advantage,
        //   and of the 4 that net two, 3 are advantage and 1 is Filter.
        //
        //   The counts have to be read more loosely than they were. "Draw three
        //   cards, then discard ONE OF THEM" never parsed because it does not
        //   repeat the word "card" (Casting of Bones, Soldevi Sage), and a full
        //   stop between the two halves stopped the match dead (Waterbending
        //   Lesson, Alpharael). Both now parse; an unreadable count still stays
        //   parity, which is what keeps "any number of cards" out.
        //   "If you do," is a third way of joining the two halves, and it comes
        //   after a full stop, so both counters have to be told about it (added
        //   2026-09-20 alongside the Loot patterns that read the same shape).
        private static readonly Regex DrawsThenDiscards = Rx(
            @"draws? (\w+) cards?[.,]? (?:then |and |if you do, )?(?:you may )?discards? (\w+)(?: of them| cards?)");

        private static readonly Regex DrawsThenPutsBack = Rx(
            @"draws? (\w+) cards?, then put (\w+) cards? from your hand on (?:top|the bottom) of your library");

        private static readonly Regex DiscardsThenDraws = Rx(
            @"discards? (\w+) cards?[.,]?(?: if you do,)?[^\n.]{0,30}draws? (\w+) cards?");

        // The NONLAND PERMANENT card of the definition of 2026-11-06 (Reanimate.md,
        // "un ALTRO permanente non-terra"), by any of the type names a card writes
        // it with: the hand had 30 of 35 artifact, enchantment and Vehicle
        // returns tagged, and the 5 left were rulings or readings that day
        // (Danitha's "Aura or Equipment card", Grasping Tentacles' "artifact
        // card", Push the Limit's Mounts). A land is LandOutOfTheGraveyard's.
        private const string APermanentCardType =
            @"(?:creature|permanent|artifact|enchantment|planeswalker|battle|aura|equipment|vehicle|saga)";

        // Hoisted for the same reason as MillPatterns: the guard below re-runs
        // them against the card with the un-aimable recursion blanked out.
        private static readonly Regex[] ReanimatePatterns =
        [
            // 90, not 70, as Regrowth's: Carmen, Cruel Skymarcher's "return up to
            // one target permanent card WITH MANA VALUE LESS THAN OR EQUAL TO
            // CARMEN'S POWER from your graveyard" runs to 86, and the human
            // tagged it Reanimate on 2026-09-29.
            // 130 and "OF your graveyard" read 2026-10-13, with every card
            // tagged by hand: Relive the Past lists three targets before its
            // "from" (Fiendish Panda describes one at length), Shallow Grave and
            // Corpse Dance take "the top creature card OF your graveyard", and
            // Bringer of the Last Gift's cards "that weren't put there this way"
            // stand between the graveyard and the battlefield.
            Rx(@"return[\w ,'\-/]{0,130}(?:from|of)[\w ,'\-/]{0,30}graveyards?(?: that [\w ']{0,40})? to the battlefield"),
            // The targets chosen first and "put them" two sentences on, read
            // 2026-11-12 on Command the Dreadhorde ("Choose any number of target
            // creature and/or planeswalker cards in graveyards. … Put them onto
            // the battlefield under your control", Reanimate by hand, 1 of 1).
            Rx(@"target [\w ,'\-/]{0,60}cards? in (?:a |your |their )?graveyards?\.[^\n]{0,160}\bput them onto the battlefield under your control"),
            // The same effect written PUT instead of RETURN, with the graveyard
            // named any of the ways the game names it — "from a graveyard", "in
            // that player's graveyard", "from an opponent's graveyard". All six
            // reviewed cards written this way are tagged.
            // Read 2026-10-13: the card DESCRIBED before its zone (Coalstoke
            // Gearhulk's "with mana value 4 or less", Staff of Eden's "not
            // named …"), "creature or Vehicle card" (Fire Nation Salvagers), a
            // PERMANENT card (Nezumi Freewheeler, Staff of Eden) and "the top
            // creature card OF defending player's graveyard" (Bone Dancer) —
            // 6 of 6 reviewed, all tagged. Whole words, or the IN of
            // "defending" would stand in for the OF.
            // Every nonland permanent card since 2026-11-06 (APermanentCardType):
            // Danitha, Benalia's Hope's "Aura or Equipment card from your hand or
            // graveyard", Vault 101: Birthday Party and Liberated Livestock the
            // same, RULED that day ("+Reanimate a tutte e 3"); Grasping Tentacles'
            // "artifact card from that player's graveyard" read under it.
            Rx(@"put[\w ,'\-/]{0,60}\b" + APermanentCardType + @"\b[\w ,'\-/]{0,40}?\bcards?\b[\w ,'\-/]{0,50}?\b(?:from|in|of)\b"
                + @"[\w ,'\-/]{0,40}graveyards?[\w ,'\-/]{0,40}onto the battlefield"),
            // The card picked AT RANDOM there, whoever's graveyard it is (Tariel, Reckoner of Souls).
            Rx(@"\bcreature card at random from (?:target|an) opponent's graveyard\. put that card onto the battlefield"),
            // A token COPY of a creature card in a graveyard. Not the card
            // itself, but what lands on the table is the same. Ruled
            // 2026-09-19; 4 reviewed cards, 3 already tagged.
            // Widened 2026-10-13 the same way, and for a PERMANENT card copied
            // (Sin, Spira's Punishment, Lazotep Quarry) and the creature card
            // "exiled this way" out of a graveyard (Espers to Magicite).
            //
            // …of THE CARD, not of something else: Uchuulon's "exile up to one
            // target creature card from an opponent's graveyard. If you do,
            // create a token that's a copy of THIS CREATURE" and Selesnya
            // Eulogist's populate reminder, "a copy of a creature token YOU
            // CONTROL", bring nobody back (Tokens alone by hand, 11-03 and
            // 09-12; read 2026-11-06, under the premise above: what lands on the
            // table is the same thing). Counted broad, a creature card in a
            // graveyard and a token that is a copy of "this ..." or of a token
            // you control: 2 reviewed cards, both untagged, no unreviewed.
            //
            // A copy of ANY nonland permanent card since 2026-11-06: Anikthea,
            // Hand of Erebos's "non-Aura enchantment card", RULED that day
            // ("Reanimate al posto di Regrowth", against Tamiyo, Compleated Sage's
            // "nonland permanent card", tagged), and read under it Nahiri, the
            // Unforgiving's "creature or Equipment card with mana value less than
            // Nahiri's loyalty" (60, not 40, for that) and Leonardo da Vinci's
            // discarded "artifact card, exile it from your graveyard".
            Rx(@"\b" + APermanentCardType + @" cards?\b[\w ,'\-/]{0,60}?(?:from|in)[\w ,'\-/]{0,40}graveyard"
                + @"[\s\S]{0,140}(?:token that's a copy(?! of (?:this \w+|a creature token you control))|token cop|tokens that are copies)"
                + @"|graveyards?\b[\s\S]{0,80}creature cards? exiled this way[\s\S]{0,60}token that's a copy"),
            // The other wordings of 10-06..10-11 and the older
            // ones they brought up, each tagged by hand on every reviewed card
            // that says it (2026-10-13): the Aura that brings back the card it
            // enchants (Animate Dead, Dance of the Dead); the verb first,
            // "return to the battlefield target … card in your graveyard"
            // (Squirming Emergence, Moira) and "put onto the battlefield … all
            // creature cards in all graveyards" (Myojin of Grim Betrayal); a
            // card returned to hand that may go to the battlefield instead
            // (Zuko's Conviction, Back for Seconds, Cosmic Rebirth); the mass
            // swap (Living Death); cards chosen in a graveyard and then put
            // (Afterlife from the Loam, Rejoin the Fight, Coin of Fate); a
            // library-and/or-graveyard search (Invasion of Ikoria); and every
            // creature of yours that dies (Valkyrie's Call).
            Rx(@"(?:return|put) enchanted creature card (?:on)?to the battlefield"),
            //
            // Read 2026-11-06, each tagged by hand on the one reviewed card that
            // says it: ALL the cards of a kind, verb first (Gerrard, Weatherlight
            // Hero's "return to the battlefield all artifact and creature cards in
            // your graveyard that were put there from the battlefield this turn",
            // counted broad as "return to the battlefield all ... cards in your
            // graveyard": 1 reviewed tagged, 1 unreviewed, Faith's Reward, the same
            // mass return, which loses the tag on 2026-11-12 because it is held up
            // — WithoutHeldUpUndo); several cards chosen first and returned "each of them"
            // or "two of them at random" (Sinister Waltz, The War in Heaven: 2
            // reviewed, both tagged, none unreviewed; Bortuk Bonerattle, whose
            // return goes to the hand otherwise, is Regrowth and not matched);
            // and a PERMANENT card put from among the cards the card exiled from
            // your graveyard (Winter, Cynical Opportunist's delirium, 1 of 1 tagged:
            // Yggdrasil's put of a card exiled with it, ruled 2026-09-19).
            Rx(@"return to the battlefield (?:up to \w+ )?(?:another )?target[\w ,'\-/]{0,60}cards? (?:in|from)[\w ' ]{0,25}graveyard"
                + @"|return to the battlefield all [\w ,'\-/]{0,60}cards? in your graveyard"
                + @"|choose [^.\n]{0,80}creature cards?[^.\n]{0,60}graveyard\. return (?:each of them|\w+ of them(?: at random)?) to the battlefield"
                + @"|exile [^.\n]{0,60}cards? from your graveyard[^.\n]*\. if you do, put (?:a|an|one) [^.\n]{0,30}(?:card|permanent)[^.\n]{0,20}from among them onto the battlefield"
                // Not cards that come back as Food artifacts, ruled 2026-12-23:
                // no creature returns (Supper for Spiders).
                + @"|put onto the battlefield[\w ,'\-/]{0,40}creature cards? (?:in|from)[\w ,'\-/]{0,20}graveyards?(?![^\n]*\bthey are food artifacts\b)"),
            Rx(@"(?:target|up to \w+ target) [\w ,'\-/]{0,40}cards? (?:from|in) your graveyard\b[^\n]{0,160}?"
                + @"\bput (?:it|that card|one of those cards)\b[^.\n]{0,60}onto the battlefield"),
            Rx(@"exiles? all creature cards from their graveyards?[^.\n]{0,100}puts? all cards they exiled this way onto the battlefield"),
            // Any permanent card chosen there, read 2026-11-08 with the ruling
            // that the graveyard's owner does not matter ("Solo Reanimate,
            // anche i 4"): Breach the Multiverse's "creature or planeswalker
            // card in that player's graveyard" and Captain N'ghathrod's
            // "artifact or creature card in an opponent's graveyard THAT WAS PUT
            // THERE from their library this turn", both named. Counted broad: 3
            // reviewed, Afterlife from the Loam already tagged; 4 unreviewed.
            // NOT a card MILLED and then put onto the battlefield, at once or
            // later in the turn: ruled 2026-12-13 ("Not a card MILLED and put onto
            // the battlefield, at once or later in the turn: it comes off the
            // library and never died, whoever was milled and however the sentence
            // is written", Reanimate.md, From the dead). Captain N'ghathrod's "card
            // in an opponent's graveyard THAT WAS PUT THERE FROM THEIR LIBRARY this
            // turn" is that card, so the graveyard may not be followed by it
            // ("from your/their library" only). Counted: 3 reviewed cards say it,
            // Captain N'ghathrod the only one this pattern read (Reanimate by hand,
            // to be untagged by the ruling). Both guards together move exactly
            // these three cards and no unreviewed one. Breach the Multiverse keeps
            // the tag: nothing says the card was milled.
            // RETURNED instead of put, read 2026-11-29 on Drana, the Last
            // Bloodchief ("defending player chooses a nonlegendary creature card
            // in your graveyard. You return that card to the battlefield",
            // Reanimate by hand, 11-27). Counted broad, 1 reviewed tagged and 3
            // untagged: Bortuk Bonerattle's return "if its mana value is …
            // Otherwise, put it into your hand" is Regrowth (the "if" stops it),
            // and Brought Back and Othelm, Sigardian Outcast bring back what died
            // this turn, Protection alone (11-12, WithoutHeldUpUndo).
            Rx(@"\b" + APermanentCardType + @"\b[\w ,']{0,30}?cards? in [\w ']{0,30}graveyard(?! that was put there from (?:their|your|that player's) library)(?: that [\w ']{0,60})?\. "
                + @"(?:put (?:those cards|that card|them|it) onto the battlefield|(?:you )?return (?:those cards|that card|them|it) to the battlefield(?! if\b))"
                // …"the chosen cards" read 2026-12-12 on Victimize ("Choose two
                // target creature cards in your graveyard. Sacrifice a creature.
                // If you do, return the chosen cards to the battlefield tapped",
                // Reanimate by hand 12-06, 1 of 1; counted broad, "return
                // the chosen cards to the battlefield": the same one card).
                + @"|creature cards? (?:in|from) your graveyard[^\n]{0,160}\breturn (?:each card chosen this way|the other|the chosen cards) to the battlefield"),
            // A creature card PUT INTO a graveyard and then put onto the
            // battlefield, the same ruling: Lorcan, Warlock Collector takes each
            // that reaches an opponent's graveyard "from anywhere", named.
            // NOT a card MILLED and put onto the battlefield ("it comes off the
            // library and never died, whoever was milled and however the sentence
            // is written", ruled 2026-12-13, Reanimate.md, From the dead, as
            // Gyruda's "from among the milled cards"). Read as the graveyard
            // followed by "this way", which is the mill that put the cards there
            // (Helm of Obedience's "put into that graveyard this way"), or by
            // "from your/their library" (Colossal Grave-Reaver). Lorcan, whose
            // card reaches the graveyard "from anywhere", keeps the tag: dying is
            // among the ways (Reanimate.md, same section, 2026-11-08).
            Rx(@"creature cards? (?:is|are|were) put into [\w ']{0,30}graveyard(?! this way\b| from (?:your|their|that player's) library\b)"
                + @"[^\n]{0,120}?\bput (?:it|one of them|that card) onto the battlefield"),
            Rx(@"search your library and/or graveyard for[^.\n]{0,60}creature card[^.\n]{0,80}put it onto the battlefield"),
            Rx(@"whenever (?:a|another) [^.\n]{0,40}creature you control dies, return that card to the battlefield"),
            // …and the one creature an Aura is on, "when enchanted creature dies,
            // return that card to the battlefield under your control" (Necrogen
            // Communion, False Demise), or any creature of yours, the enchantment
            // sacrificed for it (Angelic Renewal). Read 2026-10-16. Under YOUR
            // control: Abduction hands the stolen creature back to its owner.
            // "return IT" read 2026-12-12 ("Reanimate a tutta la famiglia"):
            // Changing Loyalty (flash, replicate: "When enchanted creature dies,
            // return it to the battlefield under your control", Reanimate and
            // Protection by hand) was the one Aura of the family the pattern did
            // not read; Shade's Form ("return that card") was already proposed.
            // The family counted broad, "when enchanted creature dies, return
            // that card or it to the battlefield": 7 reviewed tagged Reanimate
            // (False Demise, Minion's Return, Necrogen Communion, Unhallowed
            // Pact, Unholy Indenture, Shade's Form, Changing Loyalty) and 2
            // untagged that stay out through "under your control" (Abduction,
            // Fungal Fortitude: back to its owner).
            Rx(@"when(?:ever)? enchanted creature dies, return (?:that card|it) to the battlefield under your control"
                + @"|whenever a creature is put into your graveyard from the battlefield[^\n]{0,80}return that card to the battlefield"),
            // A FREE cast out of your graveyard of a card that may be a creature
            // or another permanent — Counterpoint's "creature, instant, sorcery,
            // or planeswalker spell", Shiko's "nonland card" and its copy — puts
            // a permanent on the battlefield for nothing, read 2026-10-16. The
            // instant-and-sorcery casts stay Regrowth alone (Daring Waverider,
            // Wishing Well, Seifer Almasy, Sword of Once and Future: 0 of 6).
            //
            // The definition of 2026-11-06 counts a real ALTERNATIVE cost as a
            // cost skipped, as Cheat does (Leyline of Mutation): Anrakyr the
            // Traveller's "cast an artifact spell from your hand or graveyard by
            // paying life equal to its mana value rather than paying its mana
            // cost", Reanimate and Cheat by hand. Counted narrow, a graveyard cast
            // "rather than paying" its mana cost: 3 reviewed, Anrakyr tagged, and
            // Squee, Dubious Monarch and Raffine's Guidance cast THEMSELVES
            // (SelfRecursionWording). Noctis pays "in addition to" and stays
            // Regrowth. Never "cast THIS creature": Scourge of Nel Toth's "by
            // paying {B}{B} and sacrificing two creatures rather than paying its
            // mana cost" is the card casting itself (unreviewed, moved by the
            // alternative cost).
            // NOT a spell cast free from among the cards an opponent exiled
            // from three zones at once, read 2026-11-10:
            // Crabomination's "the top card of their library, a card at random
            // from their graveyard, and a card at random from their hand. You may
            // cast a spell from among cards exiled this way without paying its
            // mana cost" is Discard alone by hand, which overturns the reading of
            // 11-06 (Reanimate, 1 of 1) and removes its alternative: no other
            // card says it.
            Rx(@"cast (?!this\b)(?:a |an |target )?[\w ,'\-/]{0,40}\b(?:creature|permanent|nonland|artifact|enchantment|planeswalker)\b[\w ,'\-/]{0,60}"
                + @"from your (?:hand or )?graveyard[^.\n]{0,80}(?:without paying|rather than paying (?:its|their) mana costs?)"
                + @"|\b(?:creature|permanent|nonland) card[\w ,'\-/]{0,40}from your graveyard\. copy it, then you may cast the copy without paying"),
            // The zone AFTER the battlefield, with the hand as the other choice:
            // Nissa of Shadowed Boughs' "put a creature card with mana value less
            // than or equal to the number of lands you control onto the battlefield
            // from your hand or graveyard", Reanimate by hand (11-14). Ruled
            // 2026-11-24 ("dal cimitero in campo, il tetto MV non conta"): a return
            // from the graveyard counts under any cap (62 of 62 capped returns, the
            // definition above), and the hand beside it takes nothing away.
            // Counted broad, "onto the battlefield from your hand or graveyard": 1
            // reviewed, tagged, no unreviewed.
            Rx(@"\bput (?:a |an |up to \w+ )?(?:creature|permanent) cards?[\w ,'\-/]{0,80}onto the battlefield from your hand or (?:your )?graveyard"),
        ];

        // "Exchange your hand and graveyard" is a card from the graveyard for
        // every card of the hand, and the card is played when the graveyard is
        // the bigger one: CardAdvantage and Regrowth by hand (ruled
        // 2026-11-24, "CA + Regrowth", 1 of 1: no other card exchanges the two).
        // Declared above RegrowthPatterns, which reads it (static init order).
        private static readonly Regex ExchangesHandAndGraveyard = Rx(@"\bexchange your hand and graveyard\b");

        private static readonly Regex[] RegrowthPatterns =
        [
            // 90, not 70: Krile Baldesion's "return target creature card WITH MANA
            // VALUE EQUAL TO THAT SPELL'S MANA VALUE from your graveyard" runs to
            // 72 (2026-09-29).
            // 150 since 2026-10-13 for Rise from the Wreck's four targets, and
            // "graveyard OR exiled card with flashback you own" before the hand
            // (Sorceress's Schemes). A return that is the PRICE of keeping the
            // card is not this: Harvest Wurm is sacrificed "unless you return a
            // basic land card", untagged.
            // 180 since 2026-11-12 for Reconstruct History's five targets
            // ("up to one target artifact card, … and up to one target
            // planeswalker card from your graveyard to your hand", Regrowth by
            // hand; Rise from the Wreck's four were the longest before).
            // "graveyards" plural since 2026-12-12 (Saprazzan Bailiff's
            // "return all artifact and enchantment cards from all graveyards to
            // their owners' hands", Regrowth by hand, confirmed: any graveyard
            // counts, yours being among them). Counted broad: 1 reviewed
            // tagged, none unreviewed. Infernal Caretaker's "all Zombie cards"
            // stays out through the tribal guard (WithoutTribalRegrowth).
            Rx(@"(?<!unless you )return[\w ,'\-/]{0,180}from[\w ,'\-/]{0,30}graveyards?(?: or [\w ]{0,40})? to[\w ',]{0,20}hand"),
            // The instant an Aura holds in a graveyard, copied and cast again and
            // again, read 2026-12-23 (Spellweaver Volute).
            Rx(@"\bcopy the enchanted instant card\. you may cast the copy\b"),
            // The hand named BEFORE the card, read 2026-12-20: Desecrator Hag's
            // "return to your hand the creature card in your graveyard with the
            // greatest power", Storrev, Devkarin Lich's card "that wasn't put
            // there this combat". Not a card put there THIS TURN: bringing back
            // what just died is a save (No Rest for the Wicked, Protection).
            Rx(@"\breturn to your hand [\w ,'\-/]{0,80}cards? (?:in|from) your graveyard(?! that (?:was|were) put there\b[^.\n]{0,30}this turn)"),
            // Cards exiled out of a GRAVEYARD and later returned to their owners'
            // HANDS (Aurelia's Vindicator, The Spot — ruled Regrowth and Bounce
            // on 2026-09-29). Read 2026-10-13 for one card returned: "the
            // exiled card" (The Aesir Escape Valhalla), "target card exiled
            // with Nyla" (Nyla, Shirshu Sleuth).
            // One of them AT RANDOM put back, read 2026-11-12 on Gorex, the
            // Tombshell ("exile any number of creature cards from your
            // graveyard … choose a card at random exiled with Gorex and put that
            // card into its owner's hand", Regrowth by hand, 1 of 1).
            Rx(@"cards? from (?:a |your |their )?graveyards?[\s\S]{0,250}return [^.\n]{0,40}\bexiled\b[^.\n]{0,30} to (?:its|their) owners?'?s?'? hands?"
                + @"|cards? from your graveyard[\s\S]{0,250}\bchoose a card at random exiled with [^.\n]{0,30} and put that card into its owner's hand"
                // …and the card a DELVE exiled out of your graveyard, returned
                // later, read 2026-11-24 (the definition of 2026-11-08:
                // "also out of the exile the card moved it to"): Ethereal
                // Forager's "Whenever this creature attacks, you may return an
                // instant or sorcery card exiled with this creature to its
                // owner's hand", the delve cost having exiled it from the yard
                // (Regrowth by hand, 1 of 1: the only card that delves and
                // returns what it exiled).
                + @"|\bdelve\b[\s\S]{0,200}return [^.\n]{0,40}\bexiled with this [\w ]{1,20} to its owner's hand"),
            // The hand and the graveyard EXCHANGED, read 2026-11-24:
            // Harness Infinity's "Exchange your hand and graveyard" puts every card
            // of your graveyard into your hand, the definition of 2026-11-08 (a
            // card of your graveyard back to the hand), Regrowth and CardAdvantage
            // by hand (1 of 1: no other card exchanges the two zones).
            ExchangesHandAndGraveyard,
            // Removed 2026-11-24: "put … card from … graveyard into … hand"
            // matched 0 of 32580 store cards.
            // The rest of the wordings of 10-06..10-11, each tagged by hand on
            // every reviewed card that says it (2026-10-13): one of the top two
            // cards of your graveyard to hand (Phyrexian Grimoire); a pile of
            // them (Split the Spoils); a card on top of your library without a
            // target (Halo-Charged Skaab).
            // Read 2026-10-16, each the one reviewed card that says it and
            // tagged: a card CHOSEN in your graveyard and then cast (Conduit of
            // Worlds) or put into your hand when it does not go to the
            // battlefield (Cosmic Rebirth); the top card of a graveyard put on
            // top of the library (Guiding Spirit).
            //
            // The card may be chosen first and the d20 rolled after it, the
            // table's row doing the return: Aberrant Mind Sorcerer's "choose
            // target instant or sorcery card in your graveyard, then roll a d20.
            // / 1—9 | You may put that card on top of your library. / 10—20 |
            // Return that card to your hand" (Regrowth by hand, read 2026-11-06,
            // the same hand-or-top-of-library return as the line above and the
            // top-of-library ruling of 2026-09-19). Counted broad, a card in a
            // graveyard followed by "roll a d20": 1 reviewed card, tagged, none
            // unreviewed.
            Rx(@"target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,80}\byou may cast that card"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\bput it into your hand"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard, then roll a d20\.[\s\S]{0,200}?\breturn that card to your hand"
                // …and two cards chosen, the roll its own sentence, read
                // 2026-11-12 on Song of Inspiration ("Choose up to two target
                // permanent cards in your graveyard. Roll a d20 … Return those
                // cards to your hand" on every row, Regrowth by hand, 1 of 1).
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\. roll a d20\b[\s\S]{0,200}?\breturn those cards to your hand"
                // …and with no roll, the return a sentence or two later, read
                // 2026-11-29 on Deliver Unto Evil ("Choose up to four target
                // cards in your graveyard. If you control a Bolas planeswalker,
                // return those cards to your hand", Regrowth by hand) and ruled
                // the same day on Wake to Slaughter ("… An opponent chooses one
                // of them. Return that card to your hand. Return the other to
                // the battlefield", Reanimate by hand, "+Regrowth": the
                // definition of 2026-11-08, and 7 of the 8 reviewed Reanimate
                // cards that also put a graveyard card into the hand carry it).
                // Counted broad, "it" and "them" too: the same 2 reviewed cards,
                // none unreviewed.
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\breturn (?:that card|those cards) to your hand"
                // …and the card an OPPONENT chooses in your graveyard, returned
                // a sentence or more later, read 2026-12-20 as Wake to Slaughter:
                // Shrouded Lore's "Then put the last chosen card into your hand",
                // O-Kagachi Made Manifest's "defending player chooses a nonland
                // card in your graveyard. Return that card to your hand".
                + @"|\bchooses (?:a|an) [\w ,'\-/]{0,40}card in your graveyard\.[^\n]{0,250}?\b(?:return that card to your hand|put the last chosen card into your hand)"
                // A permanent card PLAYED from your graveyard this turn, read
                // 2026-11-12 on Kaldring, the Rimestaff ("{T}: You may play
                // target snow permanent card from your graveyard this turn",
                // Regrowth by hand; the casts from your graveyard say it, 6 of 7
                // reviewed tagged, Zul Ashur's tribe the seventh).
                + @"|\byou may play target [\w ]{0,30}permanent card from your graveyard this turn"
                + @"|the top card of [\w' ]{0,25}graveyard is [^,\n]{0,30}, put that card on top of"),
            Rx(@"cards? of your graveyard\.[^.\n]{0,60}put the other (?:one )?into your hand"
                + @"|from your graveyard[^\n]{0,120}put that pile into your hand"
                + @"|put (?:a|an) [\w ,'\-/]{0,40}cards? from your graveyard on top of your library"
                // Every creature of yours that dies goes back on top, read
                // 2026-12-08 on Mortuary ("Whenever a creature is put into your
                // graveyard from the battlefield, put that card on top of your
                // library", Regrowth by hand 12-06, 1 of 1). The card that puts
                // only ITSELF back ("When this creature dies, put it on top of
                // its owner's library": Undying Beast, untagged 09-08; Dark
                // Revenant) is a second life for itself and stays out.
                + @"|\bwhenever an? (?:nontoken )?creature (?:you control )?(?:dies|is put into your graveyard from the battlefield), (?:you may )?put that card on top of your library"),
            // A card EXILED out of your graveyard and then cast or played — the
            // card or its copy. Ruled 2026-10-13 ("Sì", 17 tagged: Kaervek,
            // Arcane Bombardment, Capricious Hellraiser, Scholar of Combustion,
            // Tersa, Quintorius Loremaster, The Tale of Tamiyo …); Nashi, Jacob
            // Frye, Storm of Memories and Containment Construct reached. Shiko,
            // Paragon of the Way, named as the exception that day (its copy is a
            // Reanimate), is Regrowth AND Reanimate since 2026-11-08 ("+Regrowth,
            // come Counterpoint"): its copy of a nonland card is a cast out of
            // the graveyard whatever lands. Out of "A graveyard" when the card is
            // copied there and then (Narset, Enlightened Exile, Psionic Ritual),
            // or cast later from among the cards YOU OWN exiled with it, which
            // are your own cards back (Dawnhand Dissident, read 2026-12-20).
            // Intrepid Paleontologist and Boiling Rock Rioter cast that way only
            // a tribe (Dinosaur, Ally) and stay out (WithoutTribalRegrowth).
            //
            // The exile has to be OF the graveyard card: no colon between it and
            // the card, because "Exile a creature you control: Return target
            // creature card from your graveyard to the battlefield" (Altar of
            // Bhaal // Bone Offering, Reanimate by hand, 2026-11-03) pays the
            // exile as a COST and let the Adventure's reminder "You may cast the
            // artifact later from exile" stand for the cast. Counted broad, an
            // exile cost followed by "card from your graveyard to the
            // battlefield": 3 reviewed cards, none tagged Regrowth (Altar of
            // Bhaal, Onakke Oathkeeper and Tomb Fortress, the last two
            // Reanimate and already not proposed Regrowth), and 5 unreviewed.
            // MEASURED AND REJECTED: leaving the reminder text out instead of
            // barring the colon ("(?<!\([^)\n]*)you may cast") fixes Altar of
            // Bhaal as well, but loses the cast of Desdemona, Freedom's Edge
            // (Regrowth by hand) and of Doom's Time Platform (unreviewed): 1
            // reviewed card wrong.
            //
            // The copy may come in a SENTENCE of its own, and the any-graveyard
            // exile is read as the line above reads it (Mnemonic Deluge's "Exile
            // target instant or sorcery card from a graveyard. Copy that card
            // three times. You may cast the copies", Wizard's Spellbook's d20
            // rows "Copy that card. You may cast the copy"; Regrowth by hand,
            // read 2026-11-06, under CASTING ANOTHER CARD out of a graveyard
            // and the any-graveyard ruling of 2026-10-16). Counted broad,
            // "exile ... card from a graveyard. [...] copy it / that card":
            // 2 reviewed cards, both tagged, none unreviewed. Reenact the
            // Crime ("target nonland card IN a graveyard that was put there
            // from anywhere this turn", untagged 09-23) stays out, ruled
            // 2026-12-13: a copy of what was put there this turn is an answer
            // of the moment, not a card bought back. Its "in" keeps it unread.
            Rx(@"exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from (?:your|each) graveyards?\b[\s\S]{0,200}?"
                + @"(?:you may (?:cast|play) (?!this card)|cast the cop(?:y|ies))"
                + @"|exile[^.\n]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b(?:[^.\n]{0,10}|\.[\s\S]{0,120}?)(?:and )?copy (?:it|them|that card)\b"
                // …and the card exiled as it reaches your graveyard: Mazzy,
                // Truesword Paladin's Auras (read 2026-10-30, 1 of 1).
                + @"|is put into your graveyard from the battlefield, exile it\.[^\n]{0,60}you may cast that card"
                + @"|exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b[\s\S]{0,200}?\bcast [^.\n]{0,60}\bfrom among cards you own exiled with\b"),
            // A token COPY of a NONCREATURE card exiled out of your graveyard,
            // ruled 2026-10-30 on Anikthea, Hand of Erebos's "non-Aura
            // enchantment card" (Regrowth kept by name), OVERTURNED for every
            // permanent card on 2026-11-06 ("Reanimate al posto di Regrowth"):
            // what enters is a nonland permanent back from the graveyard, which
            // is Reanimate's definition (APermanentCardType). The regex went with
            // it: narrowed to "noncreature|instant|sorcery card", it matched none
            // of the 32053 cards of the store.
            // …and cast from among the cards a collect-evidence or escape cost
            // exiled from it (Kylox's Voltstrider, Skyway Robber).
            Rx(@"(?:collect evidence|escape)[\s\S]{0,300}cast [^.\n]{0,60}from among cards exiled with (?:it|this)"),
            // The TOP OF A LIBRARY is a hand you have to wait one turn for, so
            // a card lifted out of a graveyard and put there is recursion.
            // Ruled 2026-09-19; all 5 reviewed cards written this way are
            // tagged. The BOTTOM is not in it — putting a card on the bottom of
            // a library is graveyard hate, which is why Barkform Harvester and
            // Chrome Companion stay out. Nor is an OPPONENT'S graveyard, which
            // is Misinformation shuffling their answers back in, not recursion
            // for you.
            Rx(@"put (?:up to |any number of )?(?:\w+ )?target[\w ,'\-/]{0,40}cards? (?:from|in)"
                + @"[\w ,'\-/]{0,30}(?<!an opponent's )graveyard[\w ,'\-/]{0,20}on top of"),
            // CASTING ANOTHER CARD out of a graveyard, ruled 2026-09-19. It is
            // reanimation for spells: the card never reaches your hand, but it
            // is bought back from the same place and for the same reason.
            //
            // The card that gives ITSELF a second cast is NOT this, which is
            // what splits a family that first measured at 10% and looked like
            // noise. Flashback, escape, harmonize, unearth and the rest are
            // printed ON the card they apply to: 54 reviewed cards carry one
            // and exactly one is tagged Regrowth — Sorceress's Schemes, which
            // earns it on a different line by returning a card to hand. Read
            // apart from that, the aimed family is 12 cards and 5 were tagged.
            //
            // Three shapes wrecked earlier drafts and each is excluded here.
            // "Costs {1} less to cast FOR EACH creature card IN your graveyard"
            // is cost reduction, so the cast must say FROM. "As an additional
            // cost to cast THIS SPELL, exile X cards from your graveyard" is a
            // price, so the pronoun list refuses "this spell" too. And
            // "WHENEVER YOU CAST a spell from your graveyard" only watches one
            // happen, the shape that keeps "whenever you draw a card" out of
            // CardAdvantage.
            //
            // The card may be DESCRIBED between its noun and "from", ruled
            // 2026-10-13 ("Regrowth sempre", once or every turn): Halo
            // Forager's "card with mana value X from a graveyard", Daring
            // Waverider, Wishing Well, Invoke Calamity; Seifer Almasy, Sword of
            // Once and Future and Gale, Waterdeep Prodigy, CardAdvantage alone
            // by hand, reached. A keyword's reminder is not a cast ("You may
            // cast cards with retrace from your graveyard": Deeproot
            // Historian, untagged).
            // "IF YOU'VE cast a spell from a graveyard" only watches one happen,
            // as "whenever you cast" does (Laboratory Drudge's "draw a card if
            // you've cast a spell from a graveyard or activated an ability of a
            // card in a graveyard this turn", CardAdvantage alone by hand, read
            // 2026-11-06). Counted broad, "you've / you have cast ... from a
            // graveyard": 1 reviewed card, untagged, no unreviewed. The wider
            // lookbehind "(whenever|when|if|after|each time) you('ve| have)?" was
            // MEASURED AND NOT SHIPPED: a full Dump with it moves no card
            // against this one, and "you have" alone says nothing in the store,
            // so the extra words would be dead alternatives.
            Rx(@"(?<!whenever you )(?<!you've )(?:may )?cast (?!this card\b|this spell\b|it\b)"
                + @"(?!cards with (?:retrace|flashback|escape|harmonize|jump-start|mayhem)\b)"
                + @"(?!(?:[\w ,'\-/]{0,40})?for each)[\w ,'\-/]{0,50}(?:spells?|cards?)\b[\w ,'\-/]{0,80}? "
                + @"from (?:among )?(?:cards in )?(?:your|a|any) graveyard"),
            // A card cast out of an OPPONENT'S graveyard — "that player's", "their"
            // — is never Regrowth, ruled 2026-10-16 ("solo Steal"): Tinybones, the
            // Pickpocket by hand, Deluxe Dragster changed by name. The two
            // possessives were in the list above until then. No Steal either
            // since 2026-11-08: a card of theirs played is CardAdvantage at most.
            //
            // A free cast of a card that can be a PERMANENT is Reanimate as well,
            // read 2026-10-16 from Counterpoint and Shiko, Paragon of the Way:
            // what lands may be a creature. See ReanimatePatterns.
            // "From ANY graveyard" is the same cast, ruled 2026-10-16: Urabrask //
            // The Great Work's chapter III ("Until end of turn, you may cast
            // instant and sorcery spells from any graveyard") is Regrowth like
            // Forgotten Cellar's one-turn "you may cast spells from your
            // graveyard this turn", and it is not CardAdvantage.
            //
            // MEASURED AND DROPPED 2026-10-13: the card described between
            // "graveyard" and "gains" (Desdemona, Freedom's Edge) and the keyword
            // given in quotes (The Grim Captain's Locker's "Escape—") reached no
            // card the cast patterns above do not already reach through the
            // escape cost and its reminder.
            Rx(@"target[\w ,'\-/]{0,50}cards? in (?:your|a) graveyard gains? "
                + @"(?:flashback|escape|harmonize|jump-start)"),
            // GAINS as well as HAS since 2026-10-13: Past in Flames, Will of the
            // Jeskai ("each instant and sorcery card in your graveyard gains
            // flashback"), reached.
            //
            // The permission can be spelled out instead of named: Kethis, the
            // Hidden Hand's "each legendary card in your graveyard gains 'You may
            // play this card from your graveyard'" (Regrowth by hand, 2026-10-20;
            // read 2026-11-06 as the flashback Otaria grants). Counted broad, a
            // graveyard card "gains" the permission: 1 reviewed card, tagged, none
            // unreviewed.
            Rx(@"(?:each|all|any number of) [\w ,'\-/]{0,40}cards? in your graveyard (?:ha(?:s|ve)|gains?) "
                + @"(?:flashback|escape|harmonize|mayhem|""you may play this card from your graveyard)"
                // …and in EVERY graveyard, yours among them (Otaria), which the
                // cast above read through the reminder's "their graveyard" until
                // that left its list on 2026-10-16.
                + @"|\b(?:instant|sorcery|instant and sorcery) cards in graveyards (?:ha(?:s|ve)|gains?) flashback"),
            // Removed 2026-11-24: "spells or cards … can be cast / may be cast
            // from your graveyard" matched 0 of 32580 store cards.
        ];

        // MEASURED AND REJECTED 2026-09-19, OVERTURNED 2026-10-13: the veto is
        // SelfRecursionWording below. Kept for the numbers.
        // A card that claws ITSELF back out of the graveyard — unearth, "{B}:
        // Return this card from your graveyard to the battlefield", the
        // discard-me-and-I-come-back cycle — looks like the self-pump that Buff
        // refuses and the self-shield that Protection refuses, and 16 of the 21
        // reviewed cards written that way carry no recursion tag. Vetoing them
        // anyway makes things WORSE: it buys 9 false positives for 5 true ones
        // but costs 7 points of recall across the two tags, and the exact
        // tag-set match falls. Hammer of Bogardan is tagged Regrowth and the
        // veto would have taken it. The split was a ruling nobody had made then;
        // the human made it on 2026-10-13 (SelfRecursionWording).

        // A card THIS CARD exiled, put onto the battlefield under your control.
        // Ruled 2026-09-19: the graveyard is not the only place a creature
        // comes back from, and Purgatory, The Darkness Crystal and Ghost Vacuum
        // all take one that died or was already dead.
        //
        // Kept OUT of ReanimatePatterns and asked separately, because the two
        // halves live on different lines and the strip-and-re-ask guard blanks
        // the wrong one: what matches is the RETURN, and what qualifies it is
        // the EXILE a line earlier (ExiledFromTheDead).
        private static readonly Regex ExiledCardOntoTheBattlefield = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield"
            + @"|put the exiled cards onto the battlefield");

        // …and the exile has to be OF THE DEAD, which is the definition of
        // 2026-11-06 ("dal cimitero, o dall'esilio in cui la carta l'ha messo
        // uscendo da lì"): a card exiled from a graveyard, or a creature exiled
        // as it dies or instead of dying (The Darkness Crystal, Gisa). That one
        // test takes the place of four guards, each a card that exiled nothing
        // dead: blinking your own creature (Cold Storage, Safe Haven, ruled
        // 09-19), a permanent handed back to its owner (Mysterious Limousine,
        // Vault 13, Mechtitan Core, 10-13 and 11-06), the top of a library
        // (Journey to the Lost City, ruled 11-06), and the graveyard half that
        // kept Savior of Ollenbock (read 11-05) — which now simply passes.
        // Counted on every card the route reaches: 19 reviewed, the 12 tagged
        // all pass but Sothera (ruled below) and the 7 untagged all fail; of the
        // 14 unreviewed, Synod Sanctum and Northampton Farm (your own permanent)
        // and Profane Procession and Sisters of Stone Death (a creature off the
        // battlefield) lose the proposal, as the definition says.
        private static readonly Regex ExiledFromTheDead = Rx(
            @"\bexiles? [^.\n]{0,100}\bfrom\b[^.\n]{0,40}\bgraveyards?\b"
            + @"|\bexiles? (?:target player's|their|your|each opponent's|each player's|its controller's|that player's|all) graveyards?"
            // (A third graveyard form, "exile … cards IN a graveyard", was tried
            // and matched none of the 31 cards the route reaches: removed.)
            + @"|(?:\bdies|is put into (?:a|your|an opponent's|its owner's) graveyard(?: from the battlefield)?"
            + @"|you sacrifice (?:another|a) (?:nontoken )?creature)[^.\n]{0,40}\bexile (?:it|that card|that creature|them)\b"
            + @"|\bwould die, (?:instead )?exile it");

        // A creature exiled off an opponent's BATTLEFIELD and then put onto the
        // battlefield under your control is a theft, RULED 2026-11-06 on Sothera,
        // the Supervoid ("-Reanimate, +Steal": "each opponent chooses a creature
        // they control and exiles it … put a creature card exiled with it onto
        // the battlefield under your control"), as Steal.md has Abstruse
        // Appropriation's permanent of theirs exiled and then cast. Not your own
        // permanent exiled (Cold Storage, Synod Sanctum, Northampton Farm).
        private static readonly Regex ExiledThenPutUnderYourControl = Rx(
            @"(?:put|return)[\w ,'\-/]{0,50}exiled with[\w ,'\-/]{0,40}(?:on)?to the battlefield[^.\n]{0,40}\bunder your control");

        private static readonly Regex ExilesYourOwn = Rx(@"\bexiles? target (?:creature|permanent) you (?:control|own)\b");

        // A land out of the graveyard was Ramp, ruled 2026-09-18 and read here
        // 2026-09-19; since 2026-10-13 only if the card filled that graveyard
        // itself (Ramp.md, LandsBackAfterFillingTheGraveyard). 7 reviewed cards
        // put one back and only 1 is tagged Reanimate. Summon: Titan and Will of
        // the Sultai rebuild a mana base; they do not reanimate anything.
        private static readonly Regex LandOutOfTheGraveyard = Rx(
            @"land cards? (?:from|in)[\w ,'\-/]{0,30}graveyard[\w ,'\-/]{0,20}(?:on)?to the battlefield[^\n.]{0,40}");

        // A card that brings ITSELF back from the graveyard reanimates nothing,
        // ruled 2026-10-13 ("mai Reanimate"): unearth, escape, sarcophagus,
        // "return this card from your graveyard to the battlefield", a death
        // trigger that returns it (Helbrute, Wave of Rats, Lunar Hatchling
        // named; 23 more reviewed cards realigned). It overturns the 09-19
        // measurement that rejected this veto. A card returning itself to
        // HAND is not Regrowth either, ruled 2026-10-13 ("Mai Regrowth (come
        // Reanimate)"): 16 reviewed cards tagged so (Hammer of Bogardan,
        // Furious Forebear, Ringwraiths …) reached and handed back, against the
        // 6 the hand had left untagged (Abzan Devotee, Whiteout, Curious
        // Cadaver …).
        private static readonly Regex SelfRecursionWording = Rx(
            // "returns this Aura from its owner's graveyard" since 2026-12-12
            // (Traveling Plague, Removal alone by hand 12-10: "that creature's
            // controller returns this Aura from its owner's graveyard to the
            // battlefield"), the card bringing itself back.
            @"[^.\n]*returns? (?:this card|this creature|this permanent|this Aura|SELFNAME) from (?:your|its owner's) graveyard to "
            + @"(?:the battlefield|your hand|its owner's hand)[^.\n]*"
            + @"|^(?:unearth|escape|sarcophagus|embalm|eternalize)\b[^\n]*"
            + @"|[^.\n]*you may cast (?:this card|SELFNAME) from your graveyard[^.\n]*"
            + @"|[^.\n]*when (?:this creature|SELFNAME) dies[^.\n]{0,80}return it to the battlefield[^.\n]*",
            RegexOptions.Multiline);

        // A creature put back for SOMEBODY ELSE reanimates nothing for you:
        // Immortal Obligation returns one "from an opponent's graveyard to the
        // battlefield under their control", Reincarnation "from its owner's
        // graveyard … under the control of that creature's owner", both
        // untagged (read 2026-10-13). Blanked with the self-recursion.
        // The other players' own creatures too, read 2026-12-12 on Enslaved
        // Horror ("When this creature enters, each other player may return a
        // creature card from their graveyard to the battlefield", untagged by
        // hand 12-06): the creature goes to THEM. "Each other player"
        // only: "each player" puts one back for you as well (Exhume, All
        // Hallow's Eve, tagged), counted broad 1 untagged of 1 reviewed.
        // Aether Rift's random discard, returned "unless any player pays 5
        // life", is Burn alone by hand: any player can buy the creature off.
        private static readonly Regex ReanimatedForSomebodyElse = Rx(
            @"[^.\n]*(?:an opponent's|its owner's|that player's) graveyard to the battlefield under "
            + @"(?:their|its owner's|the control of)[^.\n]*"
            + @"|[^.\n]*\beach other player (?:may )?returns?[^.\n]{0,60}graveyard to the battlefield[^.\n]*"
            + @"|[^.\n]*\breturn it from your graveyard to the battlefield unless any player pays[^.\n]*");

        /// <summary>The text without the card's ways of bringing ITSELF back,
        /// its old wording naming itself (ShortName: Akuta, Born of Ash writes
        /// "return Akuta", read 2026-11-01). See SelfRecursionWording.</summary>
        private static string WithoutSelfRecursion(Card card, string text)
        {
            string name = Regex.Escape(ShortName(card));
            string pattern = SelfRecursionWording.ToString().Replace("SELFNAME", name.Length > 0 ? name : "(?!)");
            return Regex.Replace(text, pattern, " ", SelfRecursionWording.Options);
        }

        // A reanimation or a cheat only a creature TYPE can use is neither tag,
        // ruled 2026-10-15 ("Reanimate e Cheat non dovrebbero contare" for the
        // tribal ones): a Pirate card back from the graveyard (Admiral Brass),
        // a Goblin card out of the hand (Goblin Wizard), Dragon spells cast free
        // (Dracogenesis), one that shares a creature type (Call to the
        // Kindred), and — asked with Kiora — one behind a tribal trigger: its
        // trigger and its look at the top are one sentence. Before it the hand
        // had tagged 7 such Reanimates and 6 such Cheats, all handed back. An
        // EXCLUSION is no tribe — Junji's "non-Dragon creature card" keeps
        // Reanimate. Nor, from 2026-10-30, is a type CHOSEN as the card enters
        // or resolves ("Se scegli tu il tipo quando gioco la carta è diverso da
        // un tribale fisso", in every tag): From the Rubble is Reanimate and
        // Belbe's Portal a Cheat again.
        // NB case-SENSITIVE: the type is what is capitalised, as for the tribal
        // pump and shield (NotATribe, NotACardType). The subtypes of the other
        // card types that these cards name are refused as well: an Aura
        // (Academy Researchers), an Equipment (Stoneforge Mystic), a Vehicle
        // (Fire Nation Salvagers), a Spacecraft — "creature or Spacecraft card"
        // is any creature (Scrounge for Eternity) — and a Cave (Glimpse the
        // Core). A "Saga card" was read as a type like a tribe, which is what the
        // hand had on Rydia, Summoner of Mist, until it was RULED 2026-11-06
        // ("Saga non è tribale"): the tribe is a creature type, the one a tribal
        // deck is built around, and a Saga is an enchantment as a Vehicle is an
        // artifact. Rydia's "return target Saga card … from your graveyard to the
        // battlefield" is Reanimate.
        private const string NotAnotherKindOfSubtype =
            @"(?!(?:Aura|Equipment|Vehicle|Spacecraft|Cave|Saga)s?\b)";

        // Nor the VERB that opens a sentence: Sarevok's Tome's "{3}, {T}: Exile
        // cards from the top of your library until you exile a nonland card"
        // read as a tribe called Exile and lost its Cheat (2026-10-16).
        private const string NotAVerb =
            @"(?!(?:Exile|Reveal|Return|Discard|Cast|Play|Put|Mill)\b)";

        private const string ACreatureType = @"(?<![Nn]on-)\b" + NotATribe + NotACardType + NotAnotherKindOfSubtype + NotAVerb + @"[A-Z][\w'-]+";

        // An impulse whose card may be cast only when it is of the tribe —
        // "If it's a Goblin creature card, you may cast that card" (Rundvelt
        // Hordemaster, untagged, read 2026-10-23). Not TribalCard on the whole
        // ability: Harnesser of Storms triggers on an "Otter spell" and
        // Daredevil pumps on a "Hero card", and both play any card (tagged).
        private static readonly Regex ImpulseOnlyForATribe = new(
            @"\b[Ii]f it's an? " + ACreatureType + @" (?:creature )?card, you may (?:cast|play)\b",
            RegexOptions.CultureInvariant);

        // Case-sensitive inside a case-blind Rx, for SecondHandOnTop.
        private const string NotOnlyATribesSpells =
            @"(?! (?-i:" + ACreatureType + @") (?:creature )?spells from the top)";

        // A LIST of types is a tribe as well, read 2026-11-03: Dr. Eggman's "a
        // Construct, Robot, or Vehicle card from your hand", untagged by hand on
        // 10-26 (the opponent chooses, too).
        private static readonly Regex TribalCard = new(
            ACreatureType + @"(?:(?:,(?: or| and)?| or| and) [A-Z][\w'-]+)*" + @" (?:creature |permanent )?(?:cards?|spells?)\b"
            + @"|\bcreature cards? that shares? a creature type\b",
            RegexOptions.CultureInvariant);

        // "A noncreature OR Robot spell" names a tribe beside every noncreature
        // spell there is, which no tribal deck is needed to use: Vision, Spectral
        // Synthezoid's "you may cast a noncreature or Robot spell from your hand
        // without paying its mana cost" is Cheat by hand (2026-12-09, 1 of 1
        // reviewed with the Cheat wording; Firespitter Whelp and Harnesser of
        // Storms say it without a cast from the hand and carry other tags). The
        // tribal guard for Cheat is asked without it.
        private static readonly Regex NoncreatureOrATribe = new(
            @"\bnoncreature or [A-Z][\w'-]+ (?:creature )?spells?\b", RegexOptions.CultureInvariant);

        // A DRAW ON CASTING A TRIBE's SPELL is not CardAdvantage, ruled
        // 2026-11-12 (C3, "Tribale mai CA"): Tyvar Kell's emblem "Whenever you
        // cast an Elf spell, … you draw two cards", untagged by hand, and
        // Leaf-Crowned Visionary (Elf) and Rose Noble (Doctor), tagged before
        // and handed back — 2 of 3 reviewed were CardAdvantage. The type is a
        // creature type, case-sensitive as in TribalCard; the subtypes of a
        // spell are no tribe (Storyteller Pixie's Adventure, Pearl-Ear's Aura,
        // CardAdvantage by hand). Blanked, not vetoed: the card keeps a draw it
        // has elsewhere (DrawsOnlyForATribesSpell).
        private static readonly Regex DrawForATribesSpell = new(
            @"[Ww]henever you cast (?:an? |your first )?(?!(?:Adventure|Lesson|Arcane|Trap|Omen)s?\b)"
            + ACreatureType + @"(?:(?:,(?: or| and)?| or| and) [A-Z][\w'-]+)* (?:creature )?spells?\b[^\n]*?\bdraws?\b[^\n]*",
            RegexOptions.CultureInvariant);

        // …unless the same sentence names a card ANY creature could be: Thwart
        // the Grave returns "target creature card and up to one target Cleric,
        // Rogue, Warrior, or Wizard creature card", and the first is a
        // reanimation.
        private static readonly Regex UnrestrictedCard = Rx(@"\bcreature cards?\b");

        private static readonly Regex OneSentence = new(@"[^.\n]+", RegexOptions.CultureInvariant);

        // The same for an ability only OTHER members of a type pay for, ruled
        // with Kiora ("Vale per ogni Cheat o Reanimate dietro un trigger
        // tribale"): tap five untapped Zombies (Gravespawn Sovereign), sacrifice
        // another Cleric (Shadow-Rite Priest), tap another untapped Merfolk
        // (Meanders Guide). The whole ability line goes, its effect being the
        // next sentence. One creature of the type is no tribe — Slimefoot's
        // "Sacrifice a Saproling" — nor is a type the card makes tokens of
        // itself (Rat King, Verminister's "Sacrifice three Rats").
        private static readonly Regex TribalCost = new(
            @"\b(?:[Tt]ap|Sacrifice) (?:another|two|three|four|five|six|seven|eight|nine|ten|X) (?:untapped )?"
            + @"(?<type>" + ACreatureType + @")[^\n]*",
            RegexOptions.CultureInvariant);

        private static bool MakesTokensOf(string text, string type) =>
            Regex.IsMatch(text, @"\bcreate\b[^.\n]*\b" + Regex.Escape(type.TrimEnd('s')) + @" creature tokens?\b");

        /// <summary>The text without the sentences that reanimate or cheat only
        /// a creature type, and the abilities only that type pays for. See
        /// TribalCard and TribalCost.</summary>
        private static string WithoutTribalRecursion(string text) =>
            OneSentence.Replace(
                TribalCost.Replace(text, cost => MakesTokensOf(text, cost.Groups["type"].Value) ? cost.Value : " "),
                sentence => TribalCard.IsMatch(sentence.Value)
                    && !UnrestrictedCard.IsMatch(TribalCard.Replace(sentence.Value, " ")) ? " " : sentence.Value);

        // A return TO HAND limited to a creature TYPE is not Regrowth, ruled
        // 2026-11-06 ("Tribale non è Regrowth", asked on Ashcoat of the Shadow
        // Swarm against the 8 tagged tribal returns: Elderfang Ritualist,
        // Gallifrey Stands, Kami of Restless Shadows, Mirkwood Elk, Mtenda
        // Griffin, Mudflat Village, Spawnbed Protector, Tombstone). Scope:
        // Regrowth only — a tribal return to the BATTLEFIELD stays Reanimate
        // (WithoutTribalRecursion above). It is the same TribalCard, applied to
        // the sentences that put a card INTO YOUR HAND, and it blanks the
        // sentence so a card with another Regrowth on it keeps the tag.
        // A CAST of a tribal card out of the graveyard, left out on 2026-11-06,
        // is not Regrowth either, RULED 2026-11-08 ("tribale mai Regrowth"):
        // Zul Ashur's "cast target Zombie creature card from your graveyard",
        // Rivaz of the Claw's Dragon creature spell, Zask's Insect spells and
        // Jacob Frye's exiled and copied "Assassin card or card with
        // freerunning" lose the tag by name, as Deeproot Historian's Merfolk
        // and Druid cards with retrace were already untagged. So every sentence
        // that names a graveyard is asked, not only the ones into the hand.
        // Counted 2026-11-08: 6 reviewed casts of a tribal card from a
        // graveyard, all tagged; the 4 tribe-only ones lose it, Arcade Gannon
        // ("an artifact or Human spell") and Nashi, Moon's Legacy ("legendary
        // or Rat card") keep it, being open to any artifact or legend.
        // Not a tribe, besides what TribalCard refuses
        // (Aura, Equipment, Vehicle, Spacecraft, Cave, Saga since 2026-11-06, the
        // card types; the Saga was here first: Satsuki, hand Regrowth) and an
        // Arcane card (Hana Kami, The Unspeakable, unreviewed) — the ruling's "card types and supertypes
        // and the like". "Lesson" was in the count and moves no card (none
        // returns one from a graveyard), so it is not written. A sentence that
        // names a plain type besides the tribe keeps the tag, as UnrestrictedCard
        // does for Reanimate but wider: Rise from the Wreck's "creature card, ...
        // Mount card" is Regrowth by hand, and "a land card or Elf card" (Roots
        // of Wisdom), "creature or Food card" (Ragamuffin Raptor), "Dragon
        // creature card or Ugin planeswalker card" (Haven of the Spirit Dragon)
        // are left to the human as questions. Counted broad, every reviewed card
        // that puts a tribal card from a graveyard into the hand: 8 tagged and
        // reached (7 lose the tag, Kami of Restless Shadows keeps it on its
        // other mode), 1 untagged (Ashcoat), plus 44 unreviewed.
        private static readonly Regex TribalCardForRegrowth = new(
            @"(?!Arcanes?\b)" + TribalCard.ToString(), RegexOptions.CultureInvariant);

        // creature, land and planeswalker are the plain types that stand beside
        // a tribe in a return to the hand; the casts add artifact (Arcade
        // Gannon's "artifact or Human spell") and legendary (Nashi, Moon's
        // Legacy's "legendary or Rat card"), 2026-11-08. ("artifact spell" was
        // tried beside "card" and moved no card of the store: removed.)
        private static readonly Regex APlainTypeBesidesTheTribe = new(
            @"\b(?:creature|land|planeswalker|artifact|legendary) (?:cards?\b|or\b)", RegexOptions.CultureInvariant);

        // …and the cast from among the cards you own exiled out of a graveyard
        // (Intrepid Paleontologist's Dinosaur spells), 2026-12-20.
        private static readonly Regex IntoYourHandOrAGraveyard = new(
            @"\b(?:to|into) (?:your|its owner's|their owner's) hand\b|\bgraveyards?\b|\bcards you own exiled with\b", RegexOptions.CultureInvariant);

        /// <summary>The text without the sentences that return a tribal card
        /// to the hand or cast one out of a graveyard. See TribalCardForRegrowth.</summary>
        private static string WithoutTribalRegrowth(string text) =>
            OneSentence.Replace(text, sentence =>
                IntoYourHandOrAGraveyard.IsMatch(sentence.Value) && TribalCardForRegrowth.IsMatch(sentence.Value)
                    && !APlainTypeBesidesTheTribe.IsMatch(TribalCardForRegrowth.Replace(sentence.Value, " ")) ? " " : sentence.Value);

        // A card taken out of an OPPONENT'S graveyard and put into THEIR hand is
        // not Regrowth: nothing is bought back, the opponent is handed their
        // answers again (Regrowth.md, "an opponent's graveyard alone" is out,
        // and "any graveyard counts" only when yours is among them). Read
        // 2026-12-12 on the three Advocates of 12-10 (Shieldmage
        // Advocate "Togliere Regrowth"): Forcemage Advocate (Buff),
        // Pulsemage Advocate (Reanimate through its other sentence, which
        // keeps it) and Shieldmage Advocate (Protection) were proposed
        // Regrowth, 0 of 3 reviewed tagged. Blanked, and the patterns asked
        // again, so a card with another Regrowth on it keeps the tag. Counted
        // broad ("from an opponent's graveyard to their hand"): the same 3
        // reviewed, and 2 unreviewed that lose the proposal with them (Nullmage
        // Advocate, Spurnmage Advocate).
        private static readonly Regex OpponentsCardsBackToTheirHand = Rx(
            @"\breturn [\w ,'\-/]{0,60}from an opponent's graveyard to their hands?\b");

        // The LINE that puts a creature onto the battlefield and gives it back
        // to the hand at the next end step or at end of combat, ruled
        // 2026-11-03 for Cheat ("toglierei Cheat ad entrambe perché la carta
        // torna in mano", on Anzrag's Rampage and Random Encounter): the card
        // is borrowed, not cheated in. Reached, and handed back for review:
        // Arthur, Marigold Knight (a look at the top six, back "at end of
        // combat"), Nahiri, the Harbinger's −8 and Swift Warkite (which keeps
        // Reanimate through its graveyard half). Cauldron Dance keeps the tag
        // through ANOTHER line, a creature from the hand sacrificed at the end
        // step, and so does any "sacrifice it" / "exile it" card: nothing here
        // says "to hand". Read on the line and not the sentence because the
        // return is the sentence after the one that puts. The returned object
        // is the creature that was put (it, that creature, those creatures),
        // never the card's own "this creature": Metathran Aerostat and
        // Dermoplasm bounce themselves and this rule leaves them alone
        // (Metathran Aerostat's "mana value X" is a cap since 2026-12-13, and
        // Cheat's own patterns leave it out). From the HAND too, asked
        // the same day ("Sì, da qualunque zona"): Ilharg, the Raze-Boar and
        // Surprise Deployment. And the return GRANTED to the creature put, a
        // quoted "At the beginning of your end step, return this creature to
        // its owner's hand" on the line that puts it (Aethermage's Touch; the
        // "this creature" inside the quote is the creature put, not the card).
        private static readonly Regex PutThenReturnedToHand = Rx(
            @"^(?=[^\n]*\b(?:next end step|end of combat|the end step)\b)[^\n]*"
            + @"\breturns? (?:it|that creature|those creatures|them|that card|those cards|the creature|each of them) "
            + @"to (?:your|its owner's|their owner's|their owners'|its owners'|the owner's) hand[^\n]*$"
            + @"|^[^\n]*\bonto the battlefield\b[^\n]*\bgains? ""at the beginning of (?:your|the next) end step, "
            + @"return this creature to (?:its owner's|your) hand\.?""[^\n]*$",
            RegexOptions.Multiline);

        // THE CARD ITSELF IS A CARD. Ruled 2026-09-19 and it completes the
        // count: Ponder is -1 for the Ponder and +1 for the draw, which is
        // zero, and Grab the Prize is -1 for the spell, -1 for the discard it
        // charges and +2 for the draw, which is also zero. A one-shot therefore
        // has to draw TWO more than it pays before it has gained anything,
        // while a REPEATABLE ability paid for the card once and never again and
        // needs only one. That is the whole difference between Emmessi Tome
        // ("{5}, {T}: Draw two cards, then discard a card", a card every
        // activation) and Racers' Scoreboard, which prints the same words on an
        // enters trigger and nets nothing.
        //
        // Repeatable means an activated ability you can use again — so an
        // ability that SACRIFICES the permanent does not count, which is why
        // Starting Column is read as the one-shot it is.
        private static bool TheLootRepeats(string text) =>
            (AnyAbilityWithACost.IsMatch(text) && !DrawBySacrificingItself.IsMatch(text))
            || RecurringTrigger.IsMatch(text);

        // …and a card that gives ITSELF a second cast is not one card either.
        // Ruled 2026-09-21, and it is the count again rather than a new idea:
        // Welcome the Dead draws two and discards one, which is nothing once
        // the spell is paid for, but with flashback it is cast twice for one
        // card and the sum is -3 +4. Winternight Stories does the same behind
        // harmonize, Whispers of the Muse behind buyback.
        //
        // This is the OPPOSITE of the Regrowth ruling on the same keywords,
        // deliberately: there, a card that rebuys itself is not recursion
        // because nothing was fetched; here, it really is a second helping of
        // the same draw, so it stops the "the card itself is a card"
        // subtraction from being charged twice.
        //
        // An OMEN is not a second cast, ruled 2026-09-29: its "(Then shuffle
        // this card into its owner's library.)" sends the card away, it does
        // not hand it back, so Flush Out's "discard a card. If you do, draw two
        // cards" nets zero like Abandon Attachments and is Filter alone. The
        // alternative that read that reminder as a rebuy matched nothing in
        // the store but the five Omens, and was removed.
        //
        // CIPHER is a second cast too, and a third, ruled 2026-11-10 ("Sì,
        // cipher ripete"): the card is encoded on a creature and cast again on
        // every hit, as an Equipment's trigger comes back (Arcane Heist named,
        // against Deluxe Dragster's same cast on combat damage; Last Thoughts
        // unreviewed). A card fetched back to the hand counts the same, since
        // 2026-11-10: see OneRegrowthButTwoCasts.
        private static readonly Regex CastsItselfASecondTime = Rx(
            @"\b(?:flashback|harmonize|escape|jump-start|aftermath|buyback|rebound|retrace|encore|cipher)\b");

        private static readonly Regex AnyAbilityWithACost = Rx(@"^[^\n:]{1,70}:", RegexOptions.Multiline);

        // A trigger word that fires again; also the Treasure-for-each guard
        // of TreasureAlsoRamps.
        private static readonly Regex RecurringTrigger = Rx(@"\bwhenever\b|\bat the beginning of\b");

        // Cards paid that the paired draw/discard patterns cannot see, because
        // they are spent in a different sentence or by a different verb. A
        // discard charged AS A COST is still a card (ruled 2026-09-19, the
        // ruling that corrected Krovikan Sorcerer), and so are the lands
        // Soldevi Sage feeds itself.
        private static readonly Regex AdditionalCostDiscard = Rx(
            @"as an additional cost to cast this spell,[^\n.]{0,60}discard");

        // The same thing charged by an ACTIVATION cost rather than a casting
        // one — "{T}, Discard a black card: Draw two cards, then discard one of
        // them" pays two cards for two and gains nothing (Krovikan Sorcerer).
        // Asked of the line, so a discard ability elsewhere on the card cannot
        // be billed to this loot; the lookahead keeps cycling reminder text out.
        // The line has to DRAW, too, since 2026-10-14: Chivalric Alliance pays
        // a card for a Knight and Psychic Frog for a counter, and both lost the
        // draw on their combat triggers to it (tagged by hand).
        // Not a LAND card, read 2026-10-23: Soul of Windgrace pays one for its
        // draw and puts lands back from a graveyard every time it attacks
        // (tagged; the one other card in the store saying it is unreviewed).
        private static readonly Regex ActivationCostDiscard = Rx(
            @"^[^\n:]{0,50}discard (?!this card|a land card\b)(?:a|one|two|three|\w+) (?:\w+ )?cards?[^\n:]{0,30}:(?=[^\n]{0,100}\bdraw)",
            RegexOptions.Multiline);

        // …but ONE card for TWO, again and again, nets a card each time and is
        // CardAdvantage, ruled 2026-11-03 on Niambi, Esteemed Speaker ("CA"):
        // "{1}{W}{U}, {T}, Discard a legendary card: Draw two cards" is "a draw
        // you can go back to", and Key to the Side-Door, the same ability with a
        // longer noun, was CardAdvantage already. The cost is mana, a tap and
        // that one discard and nothing else, and the draw is two and no more:
        // Krovikan Sorcerer draws two and discards one, Pumpkin Bombs discards
        // two for three and then hands itself to an opponent, so it runs once
        // for you and nets zero ("Non è CA perché poi lo passi ad un avversario
        // e ne perdi il controllo", 2026-11-07; a 2-for-3 that stays yours would
        // net one each time, like Ormos's 3-for-5, proposed CardAdvantage; the
        // family is Pumpkin Bombs alone, so no rule reads the handover). Counted
        // before it was written: Niambi is the only card
        // in the store whose line has this shape, so the ruling fixes the shape
        // and not a family.
        // A PERMANENT sacrificed beside the discard costs nothing, ruled
        // 2026-11-07 ("No, conta la mano"): Falkenrath Pit Fighter's "Discard a
        // card, Sacrifice a Vampire: Draw two cards" nets a card each time.
        private static readonly Regex OneCardForTwoEachTime = Rx(
            @"^(?:\{[^{}]+\},? ?)*discard (?:a|one) (?:\w+ )?cards?"
            + @"(?:, sacrifice (?:a|an|another) (?!this\b)[\w ]{1,30}?)?(?: ?,? ?\{[^{}]+\})*: draw two cards(?!, then)",
            RegexOptions.Multiline);

        private static bool PaysACardPerActivation(string text) =>
            ActivationCostDiscard.IsMatch(OneCardForTwoEachTime.Replace(text, " "));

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

        // Whose draw is it? A card that only ever draws for somebody ELSE gives
        // nothing away for free — Sibilant Spirit and Harbor Guardian pay the
        // defending player for the privilege of attacking, and Lord of
        // Tresserhorn hands two cards across the table. "TARGET player" and
        // "EACH player" are deliberately NOT in this list: you point Ancestral
        // Recall and Braingeyser at yourself, and 12 of the 21 cards written that
        // way are tagged. Ruled 2026-09-19 over 10 cards, 8 of them untagged.
        // The subject sits IMMEDIATELY in front of the verb, with nothing between
        // but an optional "may". Twenty characters of filler let the rule read
        // "a creature you control becomes the target of a spell AN OPPONENT
        // CONTROLS, DRAW a card" (Surrak) as somebody else's draw, when "an
        // opponent" there is a possessive clause and the drawing is yours —
        // the same trap GivesControlAway fell into on 2026-09-19.
        // NB "that player" keeps its "may". Without it the rule reads Howling
        // Mine's "that player draws an additional card" as somebody else's draw,
        // when the whole point of the card is that it draws for YOU too.
        // …and "that player MAY draw" after "each player's step" is Howling Mine
        // too, the drawback the drawer accepts included: ruled 2026-11-29 ("CA
        // a entrambe"), Peace in Our Time's "at the beginning of combat on
        // each player's turn, that player may draw a card. If they do, they
        // can't attack" and Academy Loremaster's "spells they cast this turn
        // cost {2} more" (named, +CardAdvantage). Soldevi Sentry's "choose
        // target opponent … that player may draw" stays theirs.
        private static readonly Regex TheirDraw = Rx(
            @"(?:(?:defending player|its controller|an opponent|each opponent|target opponent"
            + @"|another player)(?: may)?|(?<!\beach player'?s [\w ]{0,20}, )that player may) draws? "
            + @"(?:a|one|two|three|four|five|x|\d+|that many|cards)"
            // "At the beginning of each OPPONENT'S draw step, that player
            // draws an additional card" is Malignant Growth handing the
            // cards to them. Howling Mine prints the same clause behind
            // "each PLAYER's draw step" and deals you in, which is why the
            // step's owner is what this reads rather than the pronoun.
            + @"|at the beginning of each opponent'?s [\w ]{0,20}step, that player draws"
            // The player whose permanent was exiled shuffles and draws for what
            // it lost (The End, Deadly Cover-Up), untagged by hand 2026-10-14.
            + @"|that player shuffles, then draws"
            // …and the owner of the permanent shuffled away (Oblation).
            + @"|\bowner of target [^.\n]{0,60} shuffles it into their library, then draws"
            // "THAT PLAYER" is an opponent when the sentence before has just
            // named one: Red Death, Shipwrecker goads a creature "an opponent
            // controls. That player draws a card", and you add the mana. Read
            // 2026-10-16 on the one reviewed card written this way (untagged for
            // it, hand: Ramp). Howling Mine's "that player draws an additional
            // card" follows "each player's draw step" and is not this.
            + @"|an opponent controls\. that player draws (?:a|one) card"
            // …and "THEY" after the opponent who just discarded: Skullknocker
            // Ogre's "that player discards a card at random. If the player does,
            // they draw a card", Discard alone by hand (read 2026-11-28, the
            // Red Death reading; 1 of 1 reviewed written so). Only after a
            // DISCARD: "whenever a player casts a spell, that player may pay {2}.
            // If the player does, they draw a card" (Unifying Theory, Horn of
            // Plenty, unreviewed) deals you in, Howling Mine's reading; the bare
            // "if the player does, they draw" took both, MEASURED AND REJECTED.
            + @"|\bdiscards? [^.\n]{0,30}\. if the player does, they draw (?:a|one) card"
            // …and the player the card just hit, wheeling THEIR hand: Miss
            // Highwater's "deals combat damage to a player …, they may discard
            // their hand. If they do, they draw seven cards" (Tokens alone by
            // hand, read 2026-11-29 on Red Death's reading; 1 of 1). Gix,
            // Yawgmoth Praetor's "its controller may pay 1 life. If they do,
            // they draw a card" is your creatures' draw and keeps the tag.
            + @"|\bthey may discard their hand\. if they do, they draw");

        // Asked by STRIPPING, not by a lookbehind. "Defending player may draw a
        // card" puts "may " between the subject and the verb, so a lookbehind
        // sees only "may " and lets the whole phrase through — which is how
        // Sibilant Spirit and Harbor Guardian survived the first cut of this
        // rule. Blank out every draw that belongs to somebody else first, then
        // ask whether any draw is left standing.
        private static readonly Regex YouDraw = Rx(
            @"\bdraws? (?:a|one|two|three|four|five|six|seven|x|\d+|that many|cards)");

        // Triggering OFF a draw is not drawing. Underworld Dreams and Clinquant
        // Skymage wait for a card to be drawn and then do something else; 9 of
        // the 10 cards written this way carry no tag.
        // "Whenever ENCHANTED PLAYER draws" is a Curse watching an opponent
        // (Curse of Fool's Wisdom, Burn alone by hand, read 2026-10-23).
        private static readonly Regex TriggersOffDrawing = Rx(
            @"whenever (?:you|an opponent|a player|another player|one or more players|enchanted player) draws?");

        // "Activate only once." closes an ability that runs once a GAME, so the
        // activated draw is a one-shot, not the repeatable draw of the
        // 2026-09-11 ruling: Thought Shucker ("Activate only if there are seven
        // or more cards in your graveyard and only once."), the one reviewed
        // card whose draw says it, untagged (read 2026-10-16). Asked of the
        // line that DRAWS: Duggan, Private Detective prints the same words on
        // its damage ability and keeps the tag from its investigate. "Only
        // once EACH TURN" does not end the line, so it is not this.
        private static readonly Regex DrawOnceOnly = Rx(
            @"^[^\n:]{1,70}:[^\n]*\bdraws? (?:a|one) card[^\n]*\bonly once\.?$", RegexOptions.Multiline);

        // A trigger that waits for a spell or ability to TARGET a creature, with
        // no opponent named, needs a second card of your own to pull it (the
        // reading ADrawYouCannotCount gives the Aura and the activated ability):
        // Nadu, Winged Wisdom hands "whenever this creature becomes the target
        // of a spell or ability, reveal the top card … put it into your hand" to
        // every creature and was tagged by the rule that reads a repeated
        // look-and-take. Read 2026-10-16; Fugitive Druid (untagged) is the
        // same difficulty said for an Aura, and Nadu is the one reviewed card
        // written without the opponent (hand: Ramp alone).
        private static readonly Regex TargetedByYourOwnSecondCard = Rx(
            @"\bbecomes? the target of a spell or ability,");

        // The sibling of DrawBySacrificingItself, and the same reading: a card
        // that exiles ITSELF out of your graveyard to draw runs exactly once.
        // The five identical Surveyors ("Max speed — {3}, Exile this card from
        // your graveyard: Draw a card") were four of the fifty over-fires.
        // 27 cards, 25 of them untagged.
        // Asked of the card with its REMINDER TEXT taken out, because encore
        // and flashback both spell their cost as "Exile this card from your
        // graveyard:" inside the brackets, and that is the keyword explaining
        // itself rather than an ability that draws. Eumidian Wastewaker draws a
        // card per land its attack buries and was losing the tag to its own
        // encore reminder (2026-09-21).
        private static bool SpendsItselfOutOfTheGraveyard(string text) =>
            DrawByExilingItselfFromGraveyard.IsMatch(Parenthetical.Replace(text, " "));

        private static readonly Regex DrawByExilingItselfFromGraveyard = Rx(
            @"exile this card from your graveyard[^\n:]{0,30}:");

        // The top of your library as a second hand, ruled 2026-09-16 — the rule
        // was written then and the window was too short for the very cards the
        // ruling named. Glarb says "play lands AND CAST SPELLS WITH MANA VALUE 4
        // OR GREATER from the top of your library", 44 characters where 40 were
        // allowed, and Fblthp plots rather than plays. Widened 2026-09-19:
        // 15 cards fire, 14 of them tagged.
        // Not CASCADE's reminder, "When you cast this spell, exile cards from
        // the top of your library until …", which this read as a second hand
        // and so tagged every cascade card: one cascade is one card, once, like
        // a discover, ruled 2026-10-23 (see CascadeMoreThanOnce). Only "this
        // spell": the same exile-until on EVERY legendary spell (Jodah, the
        // Unifier, tagged) or on every activation (Codie) is a stream.
        // The cast trigger may REVEAL instead of exile, read 2026-11-13: Old
        // Stickfingers' "When you cast this spell, reveal cards from the top
        // of your library until you reveal X creature cards" puts them into
        // the graveyard and the rest on the bottom, so no card reaches a hand,
        // the battlefield or a cast (a false positive, untagged by hand).
        // Counted: it is the only card in the store that says "cast this
        // spell, reveal cards … until".
        // Not when only a creature TYPE may be cast from the top: Hakoda, Selfless
        // Commander's "cast Ally spells from the top of your library" (untagged,
        // read 2026-10-27, the tribal ruling of 2026-10-16 as for Rundvelt
        // Hordemaster's impulse). A land beside the type is no tribe (Traveling
        // Chocobo, "play lands and cast Bird spells", tagged), nor a supertype
        // (Isu the Abominable's snow spells, tagged).
        private static readonly Regex SecondHandOnTop = Rx(
            @"(?:play|cast|plot)(?! this spell, (?:exile|reveal) cards from the top of your library until)" + NotOnlyATribesSpells
            + @"[\w ,'\d]{0,60}from the top of your library"
            // The bare LOOK ("you may look at the top card of your library any
            // time") is no second hand without a permission to play or cast
            // from it: Vesuvan Drifter, untagged (read 2026-10-16). The look
            // here stays only where the same card also plays from the top, or
            // explores (Glowcap Lantern, tagged: it looks and then keeps what
            // it finds); 23 of the 24 reviewed cards written this way have
            // the permission, and Glowcap Lantern is the 24th.
            + @"|look at the top card of your library any time(?=[\s\S]*(?:\b(?:play|cast)\b" + NotOnlyATribesSpells
            + @"[^\n]{0,60}\b(?:top card|from the top)\b|\bexplores\b))"
            // Not into a reminder: Tablet of Discovery's "mill a card. You may
            // play that card this turn. (To mill a card, put the top card of
            // your library …)" is a one-card impulse once, Ramp alone by hand
            // (read 2026-11-28).
            + @"|you may (?:play|cast)[^\n(]{0,60}top card of your library"
            // The same permission with the LOOK first and the cast after, which
            // is how a card that turns the top over as a trigger writes it:
            // Planetarium of Wan Shi Tong looks whenever you scry or surveil
            // and casts what it finds for free.
            //
            // The verb has to be LOOK or REVEAL, and that is the whole rule.
            // "Exile the top card of your library, you may play it" is a
            // one-card impulse, which the 2026-09-15 ruling calls a rider and
            // not a card, and a looser version of this pattern read three of
            // them as a second hand: Equilibrium Adept, Haste Magic and
            // Summon: Brynhildr, none of them tagged. Measured on the look:
            // one reviewed card is written this way and it is tagged.
            + @"|(?:looks? at|reveals?) the top card of your library"
            + @"[^\n]{0,60}you may (?:cast|play) (?:that card|it)\b");

        // Several cards off the top, or off THEIR top, that you may then play.
        // The one-card version is the impulse rider and stays out; this is the
        // draw-two wearing the same coat, which ImpulseOfSeveralCards already
        // says, plus the version aimed at an opponent's library (Outrageous
        // Robbery, Laughing Jasper Flint, Kotis). 15 cards, 14 tagged.
        // The window was 80 characters and Three Wishes puts 108 between the two
        // halves ("face down. You may look at those cards for as long as they
        // remain exiled. Until your next turn, you may play those cards").
        // Widened to 160 on 2026-09-20 and measured: 18 reviewed cards are
        // written this way, 17 of them tagged, and the one that is not is
        // Riverwheel Sweep, which ExileSeveralAndChooseOne takes out below.
        private static readonly Regex ExileSeveralAndPlayThem = Rx(
            @"exiles? the top (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards?"
            + @"[^\n]{0,160}(?:you may (?:play|cast)|may play|may cast)"
            + @"|exiles? the top \w+ cards? of (?:target |that )?(?:opponent|player)"
            // THAT MANY off the top, the count carried in from the trigger
            // (Virtue of Courage, tagged, 2026-10-14).
            + @"|exiles? that many cards from the top of your library[^\n]{0,60}you may play"
            // …and A NUMBER of them, counted from the board (Neriv, Crackling
            // Vanguard, on every attack, tagged, read 2026-10-27, 1 of 1), all of
            // them: End-Blaze Epiphany chooses one, the count of a Filter.
            + @"|exiles? a number of cards from the top of your library[^\n]{0,160}you may play those cards");

        // …and the shape that takes several off the top and lets you play only
        // ONE of them. Ruled 2026-09-20: you looked at two and played one, which
        // is the count of a Filter and not of a card gained — the same answer
        // the repeatable put-into-hand rule gives for a one-shot. All three
        // reviewed cards say it the same way: Riverwheel Sweep, Heroes' Hangout
        // and Case of the Burning Masks, the last of which prints it behind
        // "Sacrifice this Case" and so cannot repeat either.
        // The same count LOOKED at first and one of them exiled to be cast,
        // once: Feral Encounter (Filter by hand, 2026-10-14). Anchored to the
        // line, so the attack trigger of Djeru and Hazoret, which looks again
        // every combat and is tagged, stays out. The one exiled may be written
        // "Exile one of them face down" (Discover the Impossible, Filter by
        // hand, read 2026-10-30); Ashiok, Wicked Manipulator's "Exile one of
        // them and put the other into your hand" casts nothing and stays out.
        private static readonly Regex ExileSeveralAndChooseOne = Rx(
            @"exiles? the top \w+ cards? of your library[^\n]{0,60}choose one of them"
            + @"|^look at the top \w+ cards? of your library\. (?:you may exile [^.\n]{0,40}\bcard from among them|exile one of them)"
            + @"[^\n]{0,160}you may cast the exiled card",
            RegexOptions.Multiline);

        // The same look-and-exile-one-to-play, said "exile one of THOSE CARDS and
        // put the rest on the bottom … You may PLAY the exiled card this turn",
        // on an ability that REPEATS: an impulse that repeats earns the tag (the
        // Clue and impulse paragraph at the head of CardAdvantage.md), and one
        // ability that looks and keeps is this tag alone (2026-09-27, restated
        // as C4 on 2026-11-12). Read 2026-11-13: Florian, Voldaren Scion, on each
        // of your postcombat main phases, CardAdvantage alone by hand (it carried
        // Filter off the look). Counted: 3 reviewed cards say "look at the top …
        // exile one … you may play/cast" at all; the two that are not Florian
        // (Nahiri's Warcrafting, Discover the Impossible, Filter by hand) are
        // one-shots and the repeat gate keeps them out. Not "cast the exiled
        // card", which ExileAndPlayFromThere read already (Djeru and Hazoret,
        // Keldon Flamesage); widening ExileAndPlayFromThere to "play the exiled
        // card" without the gate was measured and rejected: 6 reviewed tagged, 7
        // untagged (Fight Rigging, Collector's Cage, Clive's Hideaway …).
        private static readonly Regex LooksExilesOneAndPlaysIt = Rx(
            @"\blook at the top [\w ]{1,20} cards of your library[^\n]{0,120}\bexile one of those cards"
            + @" and put the rest on the bottom of your library[^\n]{0,60}\byou may play the exiled card\b");

        // A Clue and an impulse draw are both "a card the opponent does not get",
        // and neither is a draw, so both are asked the same question: is it one
        // card, once? A single Clue has to be CASHED for {2} and a single impulse
        // replaces the card that made it, so each is a rider rather than a card.
        // They earn the tag when the card makes them REPEATEDLY, and an impulse
        // earns it outright when it exiles more than one card — that is a draw
        // two wearing a different coat. Ruled 2026-09-15.
        private static readonly Regex ClueWording = Rx(@"\binvestigates?\b|\bclue token");

        // Read UNANCHORED, and measured that way 2026-09-19: the trigger word
        // sits mid-line on half these cards (Obsessive Pursuit says "When this
        // enchantment enters AND at the beginning of your upkeep"), and
        // Sharp-Eyed Rookie puts 180 characters of condition between "Whenever"
        // and "investigate". Loose costs one card — Sophia — and buys five.
        // 15 fire, 14 tagged; the anchored version found 9.
        private static readonly Regex RepeatableClue = Rx(
            @"^[^\n:]{1,70}:[^\n]{0,120}(?:investigate|clue token)"
            + @"|(?:whenever|at the beginning of)[^\n]{0,200}(?:investigate|clue token)",
            RegexOptions.Multiline);

        // Several Clues in one breath, the same reading the Treasure got on
        // 2026-09-18: one has to be cashed for {2} and is a rider, but X of them
        // is a draw X wearing a different coat. Nyla and Tamiyo Meets the Story
        // Circle, both tagged.
        private static readonly Regex SeveralClues = Rx(
            @"create (?:two|three|four|five|x|\d+) clue tokens"
            // "Four times" and up are the same count as three: Carnage
            // Interpreter ("discard your hand, then investigate four times",
            // CardAdvantage by hand) was missed because only twice, three and
            // X were listed (read 2026-10-16; the family is 8 of 8 tagged).
            + @"|investigates? (?:twice|(?:three|four|five|six|seven|eight|nine|ten|x|\d+) times)"
            + @"|clue tokens?,? where x|investigate for each|clue token for each");

        // A draw AND a Clue in one spell is two cards for one: Deduce, "Draw a
        // card. Investigate.", is CardAdvantage by hand (read 2026-10-16, 1 of 1
        // reviewed card written this way). The Clue is the second card, which
        // is why the single Clue alone stays a rider.
        private static readonly Regex DrawAndInvestigate = Rx(@"\bdraw a card\. investigate\b");

        // "Draw that many cards" is a draw-for-each written the other way round,
        // and the count is never one: Niv-Mizzet, Starwinder, Voracious
        // Bibliophile. Restricted to YOUR draw — "each player draws that many"
        // is a wheel (Teferi's Puzzle Box, Winds of Change) and pays everybody.
        // 12 fire, 9 tagged; without the restriction 20 fire and 11 tagged.
        private static readonly Regex DrawThatMany = Rx(
            @"you (?:may )?draw that many cards|, draw that many cards");

        // "You may LOOK AT AND play that card" is the same permission (Headliner
        // Scarlett, every upkeep, tagged, read 2026-10-27; the four reviewed
        // cards that say it are all tagged).
        private static readonly Regex ImpulseDraw = Rx(
            @"exiles? the top [\w ]{0,20}(?:card|cards) of your library"
            + @"[^\n]{0,90}(?:you may (?:look at and )?(?:play|cast)|may play (?:it|them|that card))");

        // More than one card off the top is a draw two, whatever it costs to cast.
        // DISCOVER is ONE card off the top, cast for free or kept — the one-card
        // impulse, which is a card only when the ability comes back. Ruled
        // 2026-09-29 when the human took CardAdvantage off Geological Appraiser
        // (discover 3 as it enters) and Hidden Volcano (the land sacrificed for
        // discover 4), against Long-Range Sensor's charge counters and
        // Caparocti Sunborn's attack, which repeat and are tagged. Asked of the
        // ABILITY with the self-consuming costs subtracted, the same gate the
        // top-few-into-your-hand family uses. "Discover X" is the same keyword
        // (Monstrous Vortex, Pantlaza).
        private static readonly Regex Discovers = Rx(@"\bdiscover (?:\d+|x)\b");

        private static readonly Regex ImpulseOfSeveralCards = Rx(
            @"exiles? the top (?:two|three|four|five|six|seven|eight|nine|ten|x|\d+) cards? of your library");

        // Repeatable, read loosely ON PURPOSE. The anchored version of this test
        // misses "Battalion — Whenever ...", "Start your engines!" and a trigger
        // written inside a modal bullet, which between them are three of the seven
        // one-card impulses in the reviewed set and all three are tagged. Asked of
        // an impulse that has already matched and of the cast stream
        // (CastsAStreamFromElsewhere), and, through AbilityRepeats, of the loots,
        // the top-few, Blood, Map, the Filter dig and BodyAbilityRepeats.
        private static readonly Regex RepeatableWording = Rx(
            @"\bwhenever\b|at the beginning of|^[^\n:]{1,70}:", RegexOptions.Multiline);

        // …and the cost of that looseness.
        // Asked of the WHOLE CARD it reads repeatability off whichever ability
        // happens to carry a trigger word, and that is a different ability:
        // Equilibrium Adept exiles one card off an ENTERS trigger and has a
        // "Flurry — Whenever you cast your second spell" line underneath that
        // has nothing to do with it. Guru Pathik does the same thing to the
        // put-into-hand rule below. So the question is asked of ONE ABILITY.
        //
        // An ability is a line, except that a modal bullet belongs to the
        // trigger that introduced it — Parapet Thrasher puts "Whenever one or
        // more Dragons you control deal combat damage" on one line and the
        // impulse three lines down as "• Exile the top card of your library".
        // Splitting on newlines alone would read that as a one-shot, which is
        // the very failure the comment above warns about, so the bullets are
        // stitched back on.
        // A die's table rows ("1—14 | Create …") belong to the roll the same
        // way, read 2026-11-12: Delina, Wild Mage's attack trigger rolls on one
        // line and copies the creature on the next, so its token copy read as
        // a body made once (Tokens by hand, 1 of 42 reviewed cards with a die
        // table that disagreed).
        private static readonly Regex DieRollRow = Rx(@"^\s*\d+(?:—\d+)? \|");

        private static IEnumerable<string> Abilities(string text)
        {
            List<string> abilities = [];
            foreach (string line in text.Split('\n'))
            {
                if ((line.TrimStart().StartsWith('•') || DieRollRow.IsMatch(line)) && abilities.Count > 0)
                {
                    abilities[^1] += "\n" + line;
                }
                else
                {
                    abilities.Add(line);
                }
            }

            return abilities;
        }

        private static readonly Regex DiscardsItselfToPay = Rx(@"^[^\n:]{0,60}\bdiscard this card\b[^\n:]{0,20}:", RegexOptions.Multiline);

        // A Saga chapter that names more than one number fires more than once:
        // Rediscover the Way's "I, II — Look at the top three cards of your
        // library" looks at six cards over two turns and keeps two of them
        // (SeveralChapters).
        // A DELAYED trigger fires once: Charming Prince's "return it to the
        // battlefield … at the beginning of the next end step", one mode of its
        // enters trigger, read as a repeat and kept its Scry 2 out of the rider
        // (untagged by hand, 2026-11-28; a reading of the 09-27 rider ruling).
        // The same subtraction BodyAbilityRepeats has made since 2026-10-15.
        private static bool AbilityRepeats(string ability)
        {
            string asked = DelayedOnce.Replace(ability, " ");

            return RepeatableWording.IsMatch(asked) || SeveralChapters.IsMatch(asked);
        }

        // The same question with the self-consuming costs subtracted: Lupinflower
        // Village sacrifices itself. The impulse family deliberately does NOT
        // ask this, because there the cost is often paid by something else:
        // Junktown makes three Junk tokens and each token sacrifices ITSELF for
        // a card, which is three cards.
        //
        // The card DISCARDED to pay is the same cost, read 2026-11-24 (a
        // reading of the Filter ruling of 2026-11-06, "Pagata con la carta = Filter", and
        // of the net count of 2026-11-07, "the card itself is a card"): Waker of
        // Waves' "{1}{U}, Discard this card: Look at the top two cards of your
        // library. Put one of them into your hand and the other into your
        // graveyard" is the one card spent for the one card taken, -1 +1, and
        // runs once (Filter by hand, 1 of 1: no other card discards itself to
        // look at the top).
        private static bool AbilityRepeatsAtNoCostToItself(string ability) =>
            AbilityRepeats(ability)
            && !DiscardsItselfToPay.IsMatch(ability)
            && !DrawBySacrificingItself.IsMatch(ability)
            && !SacrificesItself.IsMatch(ability)
            && !TransformsItselfAway.IsMatch(ability)
            && !SpendsItselfOutOfTheGraveyard(ability);

        // Another way an ability runs exactly once: it TRANSFORMS the permanent
        // the moment it succeeds, and the other face does something else
        // entirely. This is the whole difference between Sidequest: Catch a
        // Fish and Traveling Botanist, which print the same sentence word for
        // word — the Botanist looks at the top every time it taps, while the
        // Sidequest turns into a land the first time it finds something. The
        // human ruled the pair Filter on 2026-09-22, which is what the
        // Sidequest is already tagged and what the repeat gate has to say for
        // itself. Six reviewed cards transform themselves this way and five are
        // untagged.
        private static readonly Regex TransformsItselfAway = Rx(
            @"transforms? this (?:enchantment|artifact|creature|permanent|land)");

        // A scry or a surveil made ONCE, beside what the card is really for, is
        // not selection — ruled 2026-09-27, overturning the "unconditionally" of
        // 2026-09-19: "Scry o Surveil come effetto secondario non li voglio come
        // Filter, generano troppo rumore". The hand tags had followed the old
        // ruling to the letter — every one of the 39 reviewed cards whose Filter
        // came from nothing but a one-shot scry or surveil carried it — which is
        // exactly the noise the human meant.
        //
        // ONCE is asked per ability, the way the repeatable draw is: Veteran
        // Guardmouse's valiant trigger and Clandestine Meddler's attack trigger
        // scry again and again and keep the tag (both named as slips the same
        // day). SECONDARY means a creature, artifact or enchantment — the body or
        // the Saga is what the card is for — or a spell that earns another tag;
        // Opt selects and does nothing else, and keeps it (Dreams of Laguna did
        // too, until its flashback made it CardAdvantage alone on 2026-11-10).
        // A LAND keeps it too, ruled the same day after the first cut had taken
        // it off the 20 surveil lands: "Surveil e scry land, teniamole. Mi serve
        // come filtro sulle terre doppie" — the tag is how the dual lands that
        // select are told apart from the ones that do not.
        // The reminder text goes with the keyword, because "(To scry 2, look at
        // the top two cards of your library …)" is itself a look at the top.
        private const string OneScryOrSurveil =
            @"\b(?:scry|scries|surveil|surveils) (?:\d+|x)\b\.?(?: ?\((?:to (?:scry|surveil) \w+, )?look at the top[^()]*\))?"
            // …and an EXPLORE, the same selection, since 2026-09-29 (see
            // Explores), with its reminder.
            // Not one explored X TIMES, which is a look at X (Jadelight
            // Spelunker, Filter by hand, 2026-10-14).
            + @"|(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b(?! x times)(?:, then it explores again)?\.?(?: ?\((?:to have it explore, )?reveal the top card[^()]*\))?"
            // …and LEARN, the same selection, since 2026-11-24 ("Learn è
            // Filter ma con le stesse regole"): made once beside what the card is
            // for it is noise, with its reminder. See LearnBesideAnotherEffect
            // for the spell that does nothing else (Pop Quiz).
            + @"|" + OneLearn;

        // The word as the Filter table reads it (Rules.cs): at the start of a
        // sentence, a clause or an ability's cost. "Learn Their Secrets", the
        // name of a mode, is not the keyword.
        private const string OneLearn =
            @"(?<=^|[.,:] )learn\b(?! their)\.?(?: ?\(you may reveal a lesson[^()]*\))?";

        private static readonly Regex LearnWord = Rx(OneLearn, RegexOptions.Multiline);

        private static readonly Regex JustACantrip = Rx(@"^draw a card\.?\s*$", RegexOptions.Multiline);

        // LEARN follows the rules of every selection with no card in it, ruled
        // 2026-11-24 (overturning 2026-11-12, "Learn = Filter"): "se
        // assieme ad altro no, se è su un permanente solo se ripetuto. Pop Quiz
        // fa solo quello, direi Filter". A spell is judged by the TAGS it earns
        // beside it everywhere else (SelectsOnlyInPassing), but learn sits
        // beside an effect no tag names — Cram Session's four life, Academic
        // Dispute's "blocks this turn", Arcane Subtraction's -4/-0 — and all of
        // those lost the tag. So for learn "something else" is any text left
        // once the keyword, its reminder and a bare "Draw a card." are gone:
        // Pop Quiz's cantrip is part of what a rummage is.
        private static bool LearnBesideAnotherEffect(string text)
        {
            if (!LearnWord.IsMatch(text))
            {
                return false;
            }

            string rest = JustACantrip.Replace(LearnWord.Replace(Parenthetical.Replace(text, " "), " "), " ");

            return rest.Any(char.IsLetterOrDigit);
        }

        // A LOOT tacked onto a SPELL that does something else is the same rider,
        // ruled 2026-09-27 on Refute — "non ha Filter, solo counter" — which is
        // Deny Entry, Broadside Barrage and Transpose written the same way.
        private const string OneLoot =
            @"draw (?:a|one) card,? then discard a card\.?|discard a card, then draw a card\.?";

        // …and a loot, a rummage or a CONNIVE made once by a PERMANENT, ruled
        // 2026-10-24 — "No Filter, come lo scry singolo" — on Revel Ruiner and
        // Echo Inspector, untagged on 10-23 the day Raffine's Informant kept
        // the tag on the same words. The body (or the artifact, the Saga) is
        // what the card is for, the scry ruling of 2026-09-27. Counted before
        // it was ruled: 6 of 10 reviewed connives on entering were tagged, 16
        // of 18 loots, 6 of 6 rummages, all from before the question was put.
        // A loot that COMES AGAIN keeps the tag (Dreadwing Scavenger's "enters
        // or attacks", Prowler's connive on every Villain). Any count, since
        // the scry ruling read any number: Kiora, the Rising Tide's "draw two
        // cards, then discard two cards". A connive selects only through its
        // reminder, which is a loot the first alternative blanks wherever it
        // sits on the line; blanking the keyword too was tried and moved
        // nothing.
        // Only on a TRIGGER that fires once (OnceTrigger): a bare loot line on
        // a creature card is its Adventure or Omen spell (Tempest Hart's Scan
        // the Clouds, tagged), an activated loot repeats (Oracle of Dust), and
        // a connive in quotes is one the card hands over to come again
        // (Copycrook, Security Bypass, both tagged). Nor a trigger on TWO
        // events, which loots twice: Oracle of Tragedy's "when this creature
        // enters or dies" (tagged 2026-09-29).
        private static readonly Regex OnceTrigger = Rx(
            @"^\s*(?:when\b(?![^,\n]* or (?:dies|leaves|attacks|is put into)\b)|[ivx]+ —)");

        // Also printed with a full stop, read 2026-11-06 ("Conta +
        // rumore"): Steamcore Scholar's and Alpharael's "draw two cards. Then
        // discard two cards unless you discard an artifact card" on entering
        // is no card met or not — "draw two, then discard a card" once is
        // untagged on Racers' Scoreboard, Roiling Dragonstorm and Uthros
        // Scanship (10-26) — so it is the loot made once, and both are named
        // -Filter. The condition after it need not be matched: an optional
        // "( at random)?( unless …)?" was tried and moved no card.
        private const string OneLootOnAPermanent =
            @"\bdraws? (?:a|one|two|three|x|\d+) cards?[.,]? then discards? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\bdiscards? (?:a|one|two|x|\d+) cards?, then draws? (?:a|one|two|three|x|\d+) cards?\.?"
            + @"|\byou may discard a card\. if you do, draw a card\.?";

        // Whatever sits in QUOTES belongs to something else — Transpose's Wizard
        // token carries its own "Whenever you cast …" — so it neither makes the
        // line repeatable nor gets blanked: the quoted alternative is matched
        // first and handed back untouched.
        private static readonly Regex QuotedOrOneScry = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil);

        private static readonly Regex QuotedOrOneScryOrPermanentLoot = Rx(
            "\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLootOnAPermanent);

        private static readonly Regex QuotedOrOneScryOrLoot = Rx("\"[^\"\n]*\"|" + OneScryOrSurveil + "|" + OneLoot);

        private static string BlankOutsideQuotes(Regex quotedOrPhrase, string text) =>
            quotedOrPhrase.Replace(text, m => m.Value.StartsWith('"') ? m.Value : " ");

        // A SPELL whose own sentence is the connive: "Each of X target creatures you
        // control connive" (Change of Plans, Filter and Protection by hand, read
        // 2026-11-05). The connive is what the spell does, not a rider tacked on
        // like Lethal Scheme's "each creature that convoked this spell connives"
        // (Removal alone by hand). Written for the X-target form only: "up to one
        // target creature you control connives" is a rider again (Trickster's
        // Stratagem, a Bounce sorcery, whose second sentence it is; the broader
        // "target creatures? you control connives?" gave it Filter, unreviewed).
        // 1 card. Read under the 09-27 rider ruling, not against it: X targets
        // each connive is X loots, not a selection made once in passing.
        private static readonly Regex ConniveAimedAtTargets = Rx(
            @"\beach of x target creatures you control connive\b");

        // The SPELL face of an Adventure or an Omen is cast on its own ("l'avventura
        // conta a sé", 2026-10-30, see SpellFaceMakesABody), so a face that only
        // selects is a spell that does nothing else, Opt: Bilbo Baggins, Burglar's
        // Take a Glance, "Scry 2." (Filter by hand, 2026-11-28), read like Tempest
        // Hart's Scan the Clouds (10-24). Its creature's enters trigger is another
        // card's business. Asked of the face alone, classified as the spell it is.
        private static string? SelectingSpellFace(Card card, string text)
        {
            string? faceTypeLine = SpellFaceTypeLine(card);
            if (card.MacroType == MacroType.Spell || faceTypeLine is null)
            {
                return null;
            }

            string face = text[(text.LastIndexOf('\n') + 1)..];
            CardEffect alone = Classify(new OneAbility(card, face, faceTypeLine));

            return alone.HasFlag(CardEffect.Filter) && (alone & ~CardEffect.Filter & ~CardEffect.CardAdvantage) == CardEffect.None
                ? face
                : null;
        }

        // EVOKE makes the creature a spell, ruled 2026-11-28 ("Filter: evoke =
        // spell"): cast for its evoke cost it is sacrificed as it enters, so what
        // its enters triggers do is what the card is for, like an Adventure's
        // spell. Wistfulness's "draw two cards, then discard a card" when {U}{U}
        // was spent keeps the tag beside its Disenchant; without evoke the same
        // loot on entering is the rider ruled 2026-11-06 (Steamcore Scholar). 1 of 1
        // reviewed evoke creature selects as it enters, no unreviewed one.
        private static readonly Regex EvokeKeyword = Rx(@"^evoke\b", RegexOptions.Multiline);

        private static bool SelectsOnlyInPassing(Card card, string text, CardEffect others)
        {
            bool spell = card.MacroType == MacroType.Spell;

            if (card.MacroType == MacroType.Land || (spell && others == CardEffect.None && !LearnBesideAnotherEffect(text))
                || (spell && ConniveAimedAtTargets.IsMatch(text)))
            {
                return false;
            }

            // A SPELL's MODE is an effect of its own and not a rider on the
            // others, ruled 2026-09-27 on Kozilek's Command — "è una spell,
            // quindi conta l'effetto secco (come Ponder)": its "scries X, then
            // draws a card" is a Ponder you can choose, so a bullet line of a
            // spell is left alone.
            // An ability PAID WITH THE CARD ITSELF is what the card is for, ruled
            // 2026-11-06 ("Pagata con la carta = Filter"): a scry it sacrifices
            // itself for (Grim Bauble, Found Footage, Cryptex, Surtland
            // Frostpyre, 4 of 4 by hand) and one it exiles itself out of the
            // GRAVEYARD for (Survivor of Korlis, named), which from 2026-10-14
            // had run once and been noise (the exile out of the graveyard was
            // subtracted from AbilityRepeats here; that helper is gone).
            string? selectingFace = SelectingSpellFace(card, text);
            bool evoke = EvokeKeyword.IsMatch(text);

            bool IsWhatTheCardIsFor(string a) =>
                AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " "))
                || a == selectingFace
                || (evoke && EntersTrigger.IsMatch(a));

            string repeating = string.Join('\n', Abilities(text).Select(a =>
                IsWhatTheCardIsFor(a) ? a
                : spell ? string.Join('\n', a.Split('\n').Select(line =>
                    line.TrimStart().StartsWith('•') ? line : BlankOutsideQuotes(QuotedOrOneScryOrLoot, line)))
                : BlankOutsideQuotes(OnceTrigger.IsMatch(a) ? QuotedOrOneScryOrPermanentLoot : QuotedOrOneScry, a)));

            if (repeating == text)
            {
                return false;
            }

            // Re-asked through the same vetoes the tag already passed.
            string selecting = WithoutFalseSelection(repeating);

            return !FilterPatterns.Any(p => p.IsMatch(selecting))
                && !ExileSeveralAndChooseOne.IsMatch(selecting)
                && !PhasingLoot.IsMatch(selecting)
                && !Explores.IsMatch(Parenthetical.Replace(selecting, " "));
        }

        // CardAdvantage and Filter on DIFFERENT ABILITIES, ruled 2026-09-29 on
        // Qiqirn Merchant and Dimir Strandcatcher — "sono due abilità diverse.
        // Es. looter che se si sacrifica peschi 3": the loot selects and the
        // sacrifice draws, one ability each, so the card does both. That limits
        // the 2026-09-27 exclusivity to a card whose selecting and gaining are
        // the SAME ability (Overlord of the Floodpits draws two and discards
        // one in one breath). Each ability is classified ALONE, the one reading
        // that already knows every rule of both tags. And the ability that
        // selects has to REPEAT, like the looter the ruling names: a selection
        // made once beside what the card is for is the noise ruled out on
        // 2026-09-27 (Case of the Crimson Pulse's enters rummage, Kaho's
        // search, a hideaway), which the exclusivity had been hiding. That is
        // also what keeps a SPELL whole, since its lines neither trigger nor
        // cost: a separate "never split a spell" was measured and moved only
        // Quicksilver Sea, a Plane whose two abilities are really two.
        // A CONDITIONAL GAIN is both tags, ruled 2026-11-06 — "Guadagno
        // condizionato = CA+Filter" ("Filter c'è sempre, ogni tanto c'è CA"):
        // the selection happens every time and the extra card only when the
        // condition holds, so the exclusivity above does not take Filter away.
        // A gain that is CERTAIN stays CardAdvantage alone (Mirror of
        // Galadriel's "Scry 1, then draw a card", Serum Sovereign: 33 of 33
        // reviewed). Two shapes.
        //
        // "DRAW, THEN DISCARD UNLESS" ("Ovunque, come …"): a loot when the
        // condition fails, and a card when it holds. Asked of the ability with
        // the condition MET and with it FAILED, through every rule of both
        // tags: a card only when met is the conditional gain. It was a
        // PLANESWALKER's exception from 2026-10-13 (Kaito Shizuki, Teferi Akosa
        // of Zhalfir, Tezzeret, Betrayer of Flesh), and it now holds for any
        // card: Shoreline Looter, Wonderscape Sage, Chakra Meditation and
        // Arm-Mounted Anchor's loots that come again and Tainted Indulgence's
        // spell (named +CardAdvantage), Winternight Stories and Rush of
        // Inspiration (named +Filter). An enters loot is no card met or not —
        // Steamcore Scholar's and Alpharael's draw two, discard one is parity
        // on a creature, Splitskin Doll's draw one is Wall of Omens — and is
        // the loot made once (see OneLootOnAPermanent). Waterbending
        // Lesson's draw three, discard one is a card either way: CardAdvantage
        // alone.
        private static readonly Regex DrawThenDiscardUnless = Rx(
            @"\b(draws? (?:a|one|two|three|four|x) cards?)[.,] then (discards? (?:a|one|two|three|x) cards?)"
            + @"(?: at random)? unless ([^.\n]*)\.?");

        // The same conditional gain said with INSTEAD, read 2026-11-28
        // ("Ovunque, come …"): a loot when the condition fails and a card when
        // it holds. Rix Maadi Reveler's enters loot, "If this creature's
        // spectacle cost was paid, instead discard your hand, then draw three
        // cards" (CardAdvantage and Filter by hand, 2026-11-28), and The Destined
        // Thief's combat loot, "If you have a full party, instead draw three
        // cards" (Filter alone by hand on 10-26, before 2026-11-06, REACHED +CardAdvantage).
        // 2 of 2 reviewed cards carry Filter. On entering the loot met is no rider:
        // the price paid makes it a card (unlike the rider ruled 2026-11-06, met at parity).
        private static readonly Regex LootInsteadDrawsMore = Rx(
            @"(?:draw a card, then discard a card|discard a card, then draw a card)\. if [^.\n]{1,80}, instead "
            + @"(?:discard your hand, then )?draw (?:two|three|four|x|\d+) cards"
            // The same gain on a loot that spends the spell: level as printed, a card ahead when
            // the condition is met (Compulsive Research; Careful Consideration, ruled 2026-12-24).
            + @"|\bdraws three cards\. then that player discards two cards unless they discard a land card"
            + @"|\bdraws four cards, then discards three cards\. if [^.\n]{1,60}, instead that player draws four cards, then discards two cards");

        private static bool DrawThenDiscardUnlessGainsWhenMet(Card card, string text) =>
            Abilities(text).Any(a =>
            {
                Match m = DrawThenDiscardUnless.Match(a);
                if (!m.Success)
                {
                    return false;
                }

                // "Unless you discard an artifact card" discards that one card
                // instead of the two; any other condition discards nothing.
                // Rewritten as the loot is printed, with a comma: "draw a card.
                // Then discard a card." reads as a draw to the loot rules.
                string met = m.Groups[3].Value.StartsWith("you discard ", StringComparison.OrdinalIgnoreCase)
                    ? m.Groups[1].Value + ", then discard a card."
                    : m.Groups[1].Value + ".";
                string failed = m.Groups[1].Value + ", then " + m.Groups[2].Value + ".";

                return Classify(new OneAbility(card, a.Remove(m.Index, m.Length).Insert(m.Index, met)))
                           .HasFlag(CardEffect.CardAdvantage)
                    && !Classify(new OneAbility(card, a.Remove(m.Index, m.Length).Insert(m.Index, failed)))
                           .HasFlag(CardEffect.CardAdvantage);
            });

        // A PERMANENT OR A CARD for the draw, ruled 2026-11-07 with "a permanent
        // paid is not a card" ("No, conta la mano"): "sacrifice an artifact or
        // discard a card. If you do, draw" gains when the permanent is paid and
        // breaks even when the card is, the conditional gain of 2026-11-06, so
        // both tags. Chandra, Spark Hunter's +2 and Reckless Detective's attack
        // repeat and draw one; Highway Robbery and Demand Answers are spells and
        // draw two. Asked as DrawThenDiscardUnless is, by classifying the card
        // twice, once with each payment.
        private static readonly Regex PermanentOrACard = Rx(
            @"\bsacrifice (?<permanent>an? (?!card\b)[\w ]{1,25}?) or discard (?:a|one) card\b"
            + @"|\bdiscard (?:a|one) card or sacrifice (?<permanent>an? [\w ]{1,25}?)\b");

        // ONE CARD OF EACH KEYWORD out of the top seven, read 2026-11-24 (a
        // reading of the Filter ruling of 2026-11-06, "guadagno condizionato = CA+Filter"):
        // Selective Adaptation puts one chosen card onto the battlefield and the
        // others into your hand, so what it gains depends on how many of the
        // twelve keywords the seven revealed cards happen to carry — a selection
        // every time, the cards only sometimes. CardAdvantage and Filter by hand
        // (1 of 1: no other card chooses a card per keyword).
        private static readonly Regex OneOfEachKeywordFromTheTop = Rx(
            @"reveal the top seven cards of your library\. choose from among them a card with flying, a card with first strike, and so on for\b");

        private static bool PaysAPermanentOrACardForTheDraw(Card card, string text)
        {
            Match m = PermanentOrACard.Match(text);
            if (!m.Success)
            {
                return false;
            }

            string permanent = text.Remove(m.Index, m.Length).Insert(m.Index, "sacrifice " + m.Groups["permanent"].Value);
            string aCard = text.Remove(m.Index, m.Length).Insert(m.Index, "discard a card");

            return Classify(new OneAbility(card, permanent)).HasFlag(CardEffect.CardAdvantage)
                && !Classify(new OneAbility(card, aCard)).HasFlag(CardEffect.CardAdvantage);
        }

        // A SELECTION EVERY TIME AND A CARD SOMETIMES, the other shape, asked
        // only of a card already CardAdvantage. Measured before it was ruled:
        // 12 reviewed cards, 3 with both tags (Kellan, Daring Traveler, Rumor
        // Gatherer, Sword of Once and Future, kept by NAME since 2026-10-13)
        // and 9 CardAdvantage alone; the ruling put Filter on all twelve. The
        // top card into your hand only if it is a kind, and binned or bottomed
        // if not: Kellan, Territory Culler, Traveling Botanist, Cabaretti
        // Ascendancy, Sarinth Steelseeker, Ajani, Sleeper Agent, Bison Whistle,
        // Bucolic Ranch. A "may" is the choice — Bloodline Shaman's and Garruk,
        // Savage Herald's top card goes where it must.
        private static readonly Regex TopCardKeptOnlyIfAKind = Rx(
            @"\b(?:look at|reveal) the top card of your library\.[^\n]*?\binto your hand\. "
            + @"(?:otherwise|if you don't put [^.\n,]{0,20} into your hand), (?:you may )?put "
            + @"(?:it|that card|the card) (?:into your graveyard|on the bottom of your library)");

        // And a scry or surveil every time with the card on a condition: Rumor
        // Gatherer's "draw a card instead" the second time, Weatherlight
        // Compleated's draw at seven counters or its scry, Saheeli, Filigree
        // Master's draw if you tap an artifact, Sword of Once and Future's
        // "then you may cast" from the graveyard, and Palantír of Orthanc's
        // draw the opponent may grant.
        private static readonly Regex SelectionWithACardOnACondition = Rx(
            @"\b(?:scry|surveil) (?:\d+|x)\.[^\n]*?\b(?:draw a card instead|if you do, draw|may have you draw"
            + @"|then you may cast [^.\n]* from your graveyard)"
            + @"|\bdraw a card if [^.\n]*\. if (?:it|you) (?:doesn't|don't), (?:scry|surveil) (?:\d+|x)\b");
        // NOT a look whose one card has to be of a TYPE ("You may reveal a
        // creature card from among them and put it into your hand"): tried
        // 2026-11-12 for Tapping at the Window (CardAdvantage and Filter by
        // hand) and rejected, 17 reviewed cards that repeat the same look are
        // CardAdvantage alone (Duskwatch Recruiter's kin, Vivien's Talent,
        // Search for Dagger…).

        private static bool SelectsEveryTimeGainsSometimes(string text) =>
            Abilities(Parenthetical.Replace(text, " ")).Any(a =>
                TopCardKeptOnlyIfAKind.Match(a) is { Success: true } m && m.Value.Contains(" may ", StringComparison.OrdinalIgnoreCase)
                || SelectionWithACardOnACondition.IsMatch(a));

        // The surveil that hands back the card it binned when it fits, on a
        // trigger that comes back, decides the card by itself: no other rule
        // calls it a card (Enlightened Confidant's end step).
        private static readonly Regex SurveilKeepsWhatFits = Rx(
            @"\bsurveil (?:\d+|x)\. if you put [^.\n]{0,120} into your graveyard this way, (?:you may )?put (?:that card|it) into your hand");

        private static bool SurveilsEveryTimeKeepsWhatFits(string text) =>
            Abilities(text).Any(a => SurveilKeepsWhatFits.IsMatch(a) && RepeatsWithoutPayingACard(a));

        // The same two abilities when the parity guard has already taken the
        // draw away: a loot on one ability and a draw that is a card on its own
        // on ANOTHER, which repeats. First written for a draw of two or more
        // (a YouDrawSeveral regex: The Royal Scions' "+1: Draw a card, then
        // discard a card" beside its "−8: Draw four cards", read 2026-10-30;
        // 2 of 2 reviewed written so are tagged, Qiqirn Merchant the other),
        // widened 2026-11-13 to ANY draw of the kind, which subsumes it: with the
        // regex removed no card moved (measured, exact match 12770 both ways).
        // The ruling is a repeatable loot beside a separate draw being both,
        // Qiqirn Merchant 2026-09-29; C4 of 2026-11-12. Suspicious Stowaway's
        // day face loots on combat damage and its night
        // face "draws a card" on the same hit (CardAdvantage and Filter by hand).
        // Asked of each other ability ALONE, the one reading that knows every
        // rule of the tag, as SelectsAndGainsOnDifferentAbilities does; an
        // ability that discards, or is itself a loot, is not asked, which also
        // keeps the question from calling itself. Counted: the only reviewed
        // card with a loot beside a separate repeating draw of one is Stowaway;
        // three unreviewed cards of the same shape move with it (Enclave
        // Cryptologist, Raving Visionary, Conqueror's Galleon).
        private static bool AnotherAbilityDrawsOnItsOwn(Card card, string text)
        {
            List<string> abilities = [.. Abilities(text).Where(a => a.Trim().Length > 0)];

            return abilities.Count >= 2
                && abilities.Any(a => !Loot.IsMatch(Parenthetical.Replace(a, " "))
                    && !a.Contains("discard", StringComparison.OrdinalIgnoreCase) && AbilityRepeatsAtNoCostToItself(a)
                    && Classify(new OneAbility(card, a)).HasFlag(CardEffect.CardAdvantage));
        }

        // A selection written as its own verb inside the ability that gains
        // (a scry, a surveil) was measured the same day as both tags, as asked
        // of Rumor Gatherer and Sword of Once and Future: it reached 18
        // reviewed cards, 2 right and 16 against the hand (Mirror of
        // Galadriel's "Scry 1, then draw a card", Serum Sovereign, Saheeli,
        // Sludge Titan — CardAdvantage alone) and went back as a question:
        // ruled "solo CA", with Rumor Gatherer, Sword of Once and Future and
        // Kellan, Daring Traveler keeping Filter as NAMED cards, no rule.

        private static bool SelectsAndGainsOnDifferentAbilities(Card card, string text)
        {
            List<string> abilities = [.. Abilities(text).Where(a => a.Trim().Length > 0)];

            if (abilities.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. abilities.Select(a => Classify(new OneAbility(card, a)))];

            return abilities.Where((a, i) => each[i].HasFlag(CardEffect.Filter) && !each[i].HasFlag(CardEffect.CardAdvantage))
                       .Any(a => AbilityRepeats(Quoted.Replace(Parenthetical.Replace(a, " "), " ")))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        // A spell's MODE is an effect of its own, so a mode that selects beside a
        // mode that gains is both tags (Borrowed Knowledge's wheel beside its
        // draw, 2026-12-20). Abilities() keeps the bullets on their "Choose one"
        // line, so the modes are read here one by one.
        private static bool SelectsAndGainsOnDifferentModes(Card card, string text)
        {
            if (card.MacroType != MacroType.Spell)
            {
                return false;
            }

            // Two modes at least, which also keeps a mode read alone from asking itself.
            List<string> modes = [.. text.Split('\n').Where(line => line.TrimStart().StartsWith('•'))];
            if (modes.Count < 2)
            {
                return false;
            }

            CardEffect[] each = [.. modes.Select(mode => Classify(new OneAbility(card, mode)))];

            return each.Any(e => e.HasFlag(CardEffect.Filter) && !e.HasFlag(CardEffect.CardAdvantage))
                && each.Any(e => e.HasFlag(CardEffect.CardAdvantage));
        }

        /// <summary>The card with the text of ONE of its abilities, for
        /// <see cref="SelectsAndGainsOnDifferentAbilities"/>, or of its spell face
        /// with that face's type line, for <see cref="SelectingSpellFace"/>.</summary>
        private sealed class OneAbility(Card card, string ability, string? typeLine = null) : Card(new JsonCard
        {
            Name = card.Name,
            Layout = card.Layout,
            ReleasedAt = card.ReleasedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            TypeLine = typeLine ?? card.TypeLine,
            OracleText = ability,
            Keywords = card.Keywords,
            ManaCost = card.ManaCost,
        });

        // BLOOD, ruled 2026-09-27 under the scry ruling: "Blood Token rientra
        // nel punto …, se ripetuti sì se singoli no". The token is a rummage —
        // discard a card, draw a card — so one is a rider and a stream of them
        // is selection. Both reviewed cards that make Blood again and again carry
        // the tag (Ivora, Moonstone Eulogist). And being a rummage it is never a
        // CARD: the reminder's "Draw a card" had been read as a repeatable draw,
        // which is what handed Moonstone Eulogist CardAdvantage.
        // "Create THAT MANY Blood tokens" too, read 2026-11-06: Jaws, Relentless
        // Predator and Olivia's Attendants make them on every hit (both Filter
        // by hand, 10-26 and 11-05).
        private static readonly Regex MakesBlood = Rx(@"\bcreate (?:a|one|two|three|x|that many|\d+) blood tokens?");

        // Singular or plural: two made at once say "They're artifacts with",
        // and Falkenrath Celebrants was still reading as two cards.
        private static readonly Regex BloodReminder = Rx(
            @"\((?:it's an artifact|they're artifacts) with ""\{1\}, \{t\}, discard a card, sacrifice this token: draw a card\.""\)");

        // EXPLORE is selection, not a card, ruled 2026-09-29 ("explore =
        // Filter") on Subterranean Schooner, which the human moved from
        // CardAdvantage: a land off the top into your hand, or a counter and the
        // choice to bin the card — the look-and-keep-one of the top card. Its
        // reminder text says "Put that card into your hand", which the
        // repeated look-and-keep rule read as a card on every attack, so the
        // reminder is blanked before that rule is asked. Read outside brackets
        // (a Map token's explore is the token's), never in a PAYOFF's trigger
        // ("whenever a creature you control explores" — Wildgrowth Walker,
        // Lurking Chupacabra), and like scry and surveil subject to the one-shot
        // guard: an explore made once beside what the card does is noise. A
        // check in that guard for a REPEATED explore beside a one-shot scry was
        // written, turned nothing red and moved no card, and was removed.
        private static readonly Regex Explores = Rx(@"(?<!\bwhenever [^,.\n]{0,60})\bexplores?\b");

        // The reminder may open "To have this creature explore," (Deepfathom
        // Echo, Filter by hand, 2026-10-14).
        private static readonly Regex ExploreReminder = Rx(
            @"\((?:to have [^,)]{0,40}explore, )?reveal the top card of your library\. put that card into your hand if it's a land\.[^)]*\)");

        private static bool MakesBloodAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesBlood.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // A MAP token is an explore in a bottle, so the Blood reading holds for
        // it: one is a rider, a stream of them is selection — Sentinel of the
        // Nameless City and Restless Anchorage make one on every attack (both
        // Filter by hand, 2026-10-14). The Explores rule does not see them,
        // because the explore sits in the token's reminder.
        private static readonly Regex MakesMap = Rx(@"\bcreate (?:a|one) map token");

        private static bool MakesMapsAgainAndAgain(string text) =>
            Abilities(text).Any(a => MakesMap.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " ")));

        // Nothing off the top of a library is Cheat (2026-11-03, "1. CA"): a card
        // off the top is a CARD ("2. CA", "3. Filter per le singole, CA per le
        // multiple", "4. CA se si ripetono"), and these are the shapes the
        // CardAdvantage table reads for it.
        //
        // A PILE off the top cast free, 7 of 10 reviewed CardAdvantage; the three
        // untagged are the ruling's named cards (Dance with Calamity, Plargg and
        // Nassari, Wand of Wonder, Cheat alone or with Steal). Collected
        // Conjuring and Forger's Foundry, already CardAdvantage, say it too. Not
        // cards from OUTSIDE THE GAME, a wish and no top (Spawnsire of Ulamog's
        // Eldrazi, moved by the first cut).
        private static readonly Regex FreePileOffTheTop = Rx(
            @"\bcast (?:any number of |up to \w+ )?(?:[\w/-]+ ){0,4}?spells (?:with mana value [^.\n]{0,20} )?from among "
            + @"(?![^.\n]{0,60}outside the game)[^.\n]{0,80}without paying their mana costs\b");

        // An exile or a reveal UNTIL a nonland card, cast free: 3 of 4 reviewed
        // (Breaching Dragonstorm, Sarevok's Tome, Solstice Revelations), the
        // fourth Neera, Wild Mage, named. Off an opponent's library too (Nicol
        // Bolas, God-Pharaoh's +2, named).
        private static readonly Regex FreeCastUntilANonland = Rx(
            @"\b(?:reveal|exile)s? cards from the top of [^.\n]* until (?:you|they) (?:reveal|exile) a nonland card\. "
            + @"(?:until end of turn, )?you may cast (?:that card|it) without paying its mana cost\b");

        // The card may be qualified, read 2026-11-13, but only on an ability that
        // REPEATS: Plargg, Dean of Chaos' "{4}{R}, {T}: Reveal cards … until you
        // reveal a NONLEGENDARY, nonland card WITH MANA VALUE 3 OR LESS. You may
        // cast that card without paying its mana cost", named in the ruling of
        // 2026-11-03 (CardAdvantage, and Filter for the loot by C4 of
        // 2026-11-12). Said once, it is a discover once and not this tag: "one
        // cascade is a discover" (ruled 2026-10-23, RevealsANonlandAndCastsItOnce)
        // and "a discover made ONCE is not CardAdvantage" (2026-09-29): Treasure
        // Keeper's death trigger, unreviewed, stays out. Counted: the four
        // reviewed cards of FreeCastUntilANonland all repeat or are flashed back
        // (Breaching Dragonstorm, Sarevok's Tome, Solstice Revelations, Neera) and
        // Plargg is the one qualified; the qualifier on a one-shot moved only
        // Treasure Keeper.
        private static readonly Regex FreeCastUntilAQualifiedNonland = Rx(
            @"\b(?:reveal|exile)s? cards from the top of [^.\n]* until (?:you|they) (?:reveal|exile) a (?:nonlegendary, )?nonland card with mana value [^.\n]{0,20}\. "
            + @"(?:until end of turn, )?you may cast (?:that card|it) without paying its mana cost\b");

        // A card off the top SUSPENDED for you: The Tenth Doctor by hand, and
        // the two named, Sibylline Soothsayer and The Parting of the Ways.
        private static readonly Regex SuspendsACardOffTheTop = Rx(
            @"\b(?:reveal|exile)[^\n]{0,120}\btop\b[^\n]{0,200}gains suspend\b");

        // ONE card off the top cast or played free, by an ability that REPEATS
        // (Temporal Aperture, named; Urza, Lord High Artificer), after "shuffle
        // your library, then reveal / exile the top card", the one wording the
        // impulse rules do not read. A one-shot is not asked (Unexpected
        // Results, a sorcery). The plain "look at / reveal / exile the top card
        // of your library" was read here too, with a guard for a card only a
        // creature TYPE may cast (Descendants' Path, Leaf-Crowned Elder), and
        // moved no card: every one it reached (Caves of Chaos Adventurer,
        // Planetarium of Wan Shi Tong, Galvanoth) is CardAdvantage through the
        // impulse rules already (checked by Dump, 2026-11-03).
        private static readonly Regex FreeCardOffTheTop = Rx(
            @"\bshuffle your library, then (?:reveal|exile) the top card\b");

        private static readonly Regex CastsItFree = Rx(
            @"\b(?:cast|play) (?:it|that card)(?: this turn)? without paying its mana cost\b");

        // MORE THAN ONE nonland card off the top put onto the battlefield ("CA
        // per le multiple"): Majestic Genesis, Over the Top, Hew the Entwood,
        // Vorinclex's milled pair and Tezzeret, Master of the Bridge's −8, named;
        // Gilgamesh, Master-at-Arms' Equipment reached. Not LANDS, which are Ramp
        // (Expand the Sphere, Famished Worldsire, Rampant Frogantua, all three Ramp
        // by hand), nor a CAP, Filter by the 2026-10-13 "qualunque tetto"
        // (Knickknack Ouphe's "artifact cards with total mana value"): the noun
        // list has no land and the noun must be followed by "from among", so a
        // guard for both was written, moved no card and went (2026-11-03). Nor a
        // MASS SWAP of your own permanents for as many
        // off the top, a card for a card (Mass Polymorph, Synthetic Destiny,
        // Glimpse of Tomorrow, moved by the first cut).
        private static readonly Regex MassSwap = Rx(
            @"\bexile all creatures you control\b|\bshuffle all permanents you own into your library\b");

        private static readonly Regex SeveralPutFromAmongThem = Rx(
            @"\bputs? (?:any number of|up to (?:two|three|four|five|x)|all) "
            + @"[^.\n]{0,40}\b(?:creature|permanent|artifact|enchantment|nonland|equipment|planeswalker|aura)s? cards? "
            + @"(?:from among (?:them|those cards|the (?:milled|revealed|exiled) cards)|(?:they |you )?(?:revealed|chosen) this way)"
            + @"[^.\n]{0,20} onto the battlefield");

        // ONE chosen from a MILL or an opponent's REVEAL put onto the battlefield
        // is selection ("Filter per le singole"): Vastlands Scavenger and Guild
        // Feud, unreviewed; Mole Module's, on every hit, is CardAdvantage since the
        // later answer the same day (OneChosenOffTheTop). The look is Filter by the older rules already
        // (Owlbear Cub, Web of Life and Destiny, Armored Skyhunter); a random
        // card is no choice (Getaway Barrel's "a random creature card").
        // The top X EXILED and one of them put in, read 2026-11-06
        // (one card taken out of several, even once): Anzrag's Rampage's "you
        // may put a creature card exiled this way onto the battlefield" (Filter
        // by hand, 2026-10-27).
        // An OPPONENT's reveal is theirs to choose (2026-11-06), but a
        // "(?<!opponent )" here was tried and moved no card: Guild Feud, the
        // only one printed, is CardAdvantage on its own half ("you do the
        // same", OneChosenOffTheTop), which keeps Filter off it anyway.
        private static readonly Regex OneChosenFromAMillOrReveal = Rx(
            @"\b(?:mill|reveals?) (?:the top )?\w+ cards[^.\n]{0,40}[.,] (?:then |you may |may )*put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker)[\w ]{0,20} card from among (?:them|those cards|the milled cards)"
            + @"[^.\n]{0,40}onto the battlefield"
            + @"|\bexile the top (?:x|\w+) cards of your library[^.\n]{0,120}\. you may put (?:a|an) "
            + @"(?:creature|permanent|artifact|enchantment|nonland|planeswalker) card exiled this way onto the battlefield");

        // A creature or another permanent off the top put onto the battlefield
        // by an ability that REPEATS ("CA se si ripetono"): Call of the Wild and
        // Atla Palani, Nest Tender named, Hans Eriksson by hand. Not once (Aspiring
        // Champion's "sacrifice it", Gamekeeper, Madcap Experiment), and not a
        // SWAP of one of your own for it, which is a card for a card (Identity
        // Echo, Fireflux Squad, Audacious Reshapers, Dreamshaper Shaman, Jace,
        // Multiverse Architect's −3; Shifting Shadow's "destroy this creature" is
        // quoted and not read, and the alternative written for it moved no card).
        // A land is Ramp (Nadu, Galadriel of Lothlórien). Doors of Durin says
        // "if a creature card is revealed this way", on every attack (reached,
        // the only reviewed card with that wording).
        // The card may be qualified AFTER its noun, read 2026-11-13: Bag of
        // Tricks' "until you reveal a creature card WITH MANA VALUE EQUAL TO THE
        // RESULT. Put that card onto the battlefield" on "{4}{G}, {T}:" is the
        // creature off the top by an ability that repeats, the ruling of
        // 2026-11-03 (CardAdvantage by hand). Counted: 4 reviewed cards say
        // "until you reveal … card [with …]. Put", 3 tagged (Atla Palani, Esika,
        // Bag of Tricks) and Aspiring Champion's once, which the repeat gate
        // keeps out; "with" alone reaches Bag of Tricks and no other reviewed
        // card.
        private static readonly Regex RevealedOntoTheBattlefield = Rx(
            @"\breveal the top card of your library\. if (?:it's a (?:creature|permanent|artifact) card|(?:a|an) (?:creature|permanent|artifact) card is revealed this way), put it onto the battlefield"
            + @"|\buntil you reveal an? (?:creature|permanent|nonland|artifact|planeswalker)[^.\n]{0,40}card(?: with [^.\n]{0,40})?\. put (?:that card|it) onto the battlefield"
            // …and an EQUIPMENT attached to the creature that exerted, read
            // 2026-11-24 ("twin of Songbirds' Blessing, CA by hand like Atla
            // Palani and Esika: a non-land onto the battlefield on a repeated
            // free trigger is CA 3/3"): Rohirrim Chargers, REACHED, 1 of 1.
            + @"|\buntil you reveal an equipment card\. put that card onto the battlefield attached to that creature"
            // …and the creature put in by the player whose upkeep it is, ruled
            // 2026-12-06 ("CardAdvantage"): Oath of Druids' "The first
            // player may reveal cards … until they reveal a creature card. If
            // the first player does, that player puts that card onto the
            // battlefield" every upkeep, named (Filter by hand before; in an
            // Oath deck the condition almost always holds). 1 of 1: no other
            // card says it.
            + @"|\buntil they reveal a creature card\. if the first player does, that player puts that card onto the battlefield");

        private static readonly Regex SwapsYourOwn = Rx(
            @"\bsacrifice (?:a|an|another) |\bexile (?:another )?target [\w ]{0,40}you control\b");

        // ONE card CHOSEN off the top and put onto the battlefield by an ability
        // that REPEATS is CardAdvantage too, ruled 2026-11-03 ("Si ripete = CA",
        // asked with Arthur, Marigold Knight, whose creature also comes back to
        // the hand): Web of Life and Destiny, Owlbear Cub and Armored Skyhunter,
        // Filter by hand and named; Ureni of the Unwritten reached. Once, it stays
        // Filter (OneChosenFromAMillOrReveal, the looks). A land is Ramp
        // (Freestrider Lookout, Shigeki), a swap is a card for a card (Industrial
        // Advancement sacrifices a creature first). Guild Feud's "target
        // opponent reveals" is the opponent's choice (Filter, 2026-11-06:
        // only your own cards), and its "You do the same with the top three
        // cards of your library" every upkeep is the one chosen again, read the
        // same day (unreviewed; it had been Filter off the opponent's half).
        private static readonly Regex OneChosenOffTheTop = Rx(
            @"\b(?:look at|reveal|mill) (?:the top )?(?:\w+ )?cards?\b[^\n]{0,120}?\bput (?:a|an|one) "
            + @"(?![\w ]{0,20}\bland cards?\b)[\w ,-]{0,40}?cards? from among (?:them|those cards|the milled cards|the revealed cards)"
            + @"[^.\n]{0,60}onto the battlefield"
            + @"|\bput (?:a|an) [\w ]{0,20}card from among them onto the battlefield[^\n]*\byou do the same with the top \w+ cards of your library");

        // SEVERAL under a CAP, on an ability that REPEATS, read 2026-11-06: Ayesha
        // Tanaka, Armorer's "any number of artifact cards with mana value less
        // than or equal to Ayesha Tanaka's power from among them" on every
        // attack (CardAdvantage alone by hand, 11-03). Only repeating: once,
        // a cap is Filter by the 2026-10-13 "qualunque tetto" (Ao, the Dawn Sky,
        // Kayla's Reconstruction, Knickknack Ouphe, Storm the Festival, United
        // Battlefront, all reached by the first cut, which read it everywhere).
        private static readonly Regex SeveralCappedFromAmongThem = Rx(
            @"\bputs? (?:any number of|up to (?:two|three|four|five|x)) [^.\n]{0,40}\bcards? with [^.\n]{0,60}?"
            + @"from among (?:them|those cards)[^.\n]{0,20} onto the battlefield");

        // A creature put for a turn and SACRIFICED at the end step leaves no card
        // behind, ruled 2026-11-03 on Killer Instinct ("Solo Burn"; unreviewed).
        private static readonly Regex SacrificedAtTheEndStep = Rx(
            @"\bsacrifice (?:it|that creature|them|those creatures) at the beginning of the next end step");

        private static bool OffTheTopIsACard(string text) =>
            FreePileOffTheTop.IsMatch(text) || FreeCastUntilANonland.IsMatch(text)
            || SuspendsACardOffTheTop.IsMatch(text) || (SeveralPutFromAmongThem.IsMatch(text) && !MassSwap.IsMatch(text))
            || Abilities(text).Any(a =>
            {
                string ability = Parenthetical.Replace(a, " ");
                return (FreeCastUntilAQualifiedNonland.IsMatch(ability) && RepeatsWithoutPayingACard(ability))
                    || (FreeCardOffTheTop.IsMatch(ability) && CastsItFree.IsMatch(ability) && AbilityRepeats(ability))
                    || ((RevealedOntoTheBattlefield.IsMatch(ability) || OneChosenOffTheTop.IsMatch(ability)
                            // Not an ultimate, which is once: Ajani, Outland
                            // Chaperone's −8 (unreviewed) stays a capped Filter.
                            || (SeveralCappedFromAmongThem.IsMatch(ability) && !ability.TrimStart().StartsWith('−')))
                        && RepeatsWithoutPayingACard(ability)
                        && !SwapsYourOwn.IsMatch(ability) && !SacrificedAtTheEndStep.IsMatch(ability));
            });

        // HIDEAWAY is Filter on every reviewed card that has it, 5 of 5, and
        // that includes Wiretapping, which also draws a card every turn: the
        // card it hides is the one it means to play, so the look is not a
        // rider beside the draw. It is kept through the CardAdvantage
        // exclusivity (2026-10-14).
        private static readonly Regex Hideaway = Rx(@"^hideaway \d", RegexOptions.Multiline);

        // Three draws named CardAdvantage by the human on 2026-09-27, each
        // against a reading that had them as selection or as nothing:
        //   SACRIFICING a pile of permanents for as many cards turns board into
        //   hand (Pitiless Carnage) — the "sacrificing another permanent to draw
        //   is advantage" of 2026-09-22, counted;
        //   a DRAW MODE that comes back EVERY TURN, which overturns the "too
        //   card-specific to encode" of 2026-09-22: Monument to Endurance and
        //   Teval's Judgment both say "hasn't been chosen THIS TURN", Zuko,
        //   Conflicted has no reset and stays out;
        //   and looking at a few and KEEPING THEM ALL (Make Your Own Luck plots
        //   one and puts the rest into your hand), which chose nothing.
        // OFFSPRING makes a token copy that enters too, so an enters trigger
        // fires twice — the "one trigger, two events" of Cryogen Relic. Thundertrap
        // Trainer looks at four and keeps one each time, and the human ruled it
        // CardAdvantage alone on 2026-09-27.
        private static readonly Regex Offspring = Rx(@"^offspring\b", RegexOptions.Multiline);

        private static bool EntersTwiceWithOffspring(string text, string ability) =>
            Offspring.IsMatch(text) && EntersTrigger.IsMatch(ability);

        private static readonly Regex SacrificesAPileForCards = Rx(
            @"sacrifice (?:any number of|x) [^.\n]{1,40}, then draw that many cards");

        private static readonly Regex DrawModeEveryTurn = Rx(
            @"hasn't been chosen this turn[\s\S]{0,200}^\W*draw (?:a|one|two) cards?", RegexOptions.Multiline);

        // A DRAW MODE under any trigger that repeats is a card each time,
        // ruled 2026-10-13: Glissa Sunslayer, Hylda of the Icy Crown, Black
        // Market Connections (7 of 9 reviewed; Kastral, the Windcrested
        // realigned and handed back). Not when the mode is bought with a
        // permanent (Gorbag of Minas Morgul sacrifices the Orc), nor when each
        // mode runs once a GAME — "hasn't been chosen" without "this turn"
        // (Zuko, Conflicted, Silent Hallcreeper).
        private static readonly Regex DrawModeOnARepeatingTrigger = Rx(
            @"^(?:[\w ]+ — )?(?:whenever|at the beginning)(?![^\n]*sacrifice)(?![^\n]*hasn't been chosen(?! this turn))"
            + @"[^\n]*choose one(?: or more)?[^\n]*—(?:\n•[^\n]*)*?\n•\s*(?:[\w ]+ — )?(?:you )?(?:scry \d+, then )?"
            + @"draw (?:a|one|two) cards?"
            // A LOOT bullet is no draw mode: Pip-Boy 3000's "Sort Inventory — Draw
            // a card, then discard a card" on every attack (Filter by hand, read
            // 2026-10-27; Oracle of Tragedy's loot bullet is untagged too, 0 of 2).
            + @"(?!, then discard)",
            RegexOptions.Multiline);

        // …and a sacrifice that buys MORE THAN ONE mode, one of them the draw,
        // ruled 2026-10-16: Caesar, Legion's Emperor ("you may sacrifice another
        // creature. When you do, choose TWO —", a draw among the bullets) is
        // CardAdvantage where Gorbag of Minas Morgul's "choose ONE" is the
        // sacrifice for a card and stays out. The measure found no other card
        // written this way.
        private static readonly Regex SacrificeBuysSeveralModes = Rx(
            @"^(?:[\w ]+ — )?whenever[^\n]*you may sacrifice[^\n.]*\. when you do, choose (?:two|three)[^\n]*—"
            + @"(?:\n•[^\n]*)*?\n•\s*(?:you )?draws? (?:a|one|two) cards?",
            RegexOptions.Multiline);

        // …and the pile REVEALED, with an opponent taking one out of it, read
        // 2026-11-24: Allure of the Unknown's "Reveal the top six cards
        // of your library. An opponent exiles a nonland card from among them,
        // then you put the rest into your hand" is -1 +5 for the spell,
        // CardAdvantage alone by hand (1 of 1: no other card puts "the rest" of a
        // reveal into your hand), the count of 2026-11-07 and the same "put the
        // rest into your hand" the look above already reads.
        private static readonly Regex LooksAndKeepsTheRest = Rx(
            @"look at the top \w+ cards? of your library[^\n]{0,200}put the rest into your hand"
            + @"|reveal the top \w+ cards of your library\. an opponent exiles [^\n.]{0,40}from among them, then you put the rest into your hand");

        // The card SACRIFICES ITSELF, so the ability runs once, whatever it
        // fetches and whether the sacrifice is a cost or an effect. Added
        // 2026-09-21 for the effect, which has no colon for
        // DrawBySacrificingItself to find: Preferred Selection looks at two
        // cards every upkeep but only keeps one by saying "You may sacrifice
        // this enchantment and pay {2}{G}{G}". Measured 2026-11-01: without it
        // 16 cards turn CardAdvantage (10 reviewed, none tagged), and 15 of
        // them sacrifice themselves in a COST line that DrawBySacrificingItself
        // does not read, with no draw within 90 characters of the colon
        // ("{1}{W}, {T}, Sacrifice this land: Look at the top six cards",
        // Lupinflower Village; the Hidden Caves' discover).
        private static readonly Regex SacrificesItself = Rx(
            @"sacrifice this (?:creature|permanent|artifact|enchantment|land|token|card)\b");

        // "Look at the top few cards of your library and put one INTO YOUR
        // HAND." Ruled 2026-09-20, and the ruling is the repeatable one again:
        // the one-shot version pays a card to move a card and nets nothing, so
        // it is Filter, while the ability you can use every turn bought the
        // card once and hands you one more each time. The four cards asked
        // about split exactly on that line — Browse and Beastrider Vanguard and
        // Water Tribe Rallier all have a cost and a colon, and Morbius the
        // Living Vampire prints the same words behind "Exile this card from
        // your graveyard", which is once.
        //
        // This was measured and REJECTED a day earlier, on 8 tagged against 9
        // untagged, and the ruling is what changed: asked of one ability rather
        // than of the whole card, the split stops being 8/9 and becomes 9 cards
        // that repeat — 5 of them already tagged — against 11 one-shots, 10 of
        // them untagged. The only card the rule still misses is Memories
        // Returning, which is a one-shot that puts THREE cards in your hand and
        // is therefore advantage by the count, not by repetition.
        // "THAT MANY CARDS FROM THE TOP of your library" is the same look with
        // the count carried in from the trigger, and the rule could not read it:
        // Symbiote Spider-Man, Choco and Stargaze all say it. Added 2026-09-21.
        // The COUNT is optional, added 2026-09-21. "Look at the top CARD of
        // your library and put it into your hand" every upkeep is the same
        // second hand the plural version is, and four of the tag's misses said
        // it that way: Darkstar Augur, Traveling Botanist, Bison Whistle and
        // Phyrexian Portal, the last of which digs ten and says "looks at"
        // because it makes an OPPONENT do the looking. Measured asked of one
        // ability and gated the same way: 13 reviewed cards are written this
        // way and 11 are tagged. The two that are not are Morbius, which the
        // exile-from-graveyard guard already takes out, and Sidequest: Catch a
        // Fish, which is Traveling Botanist word for word and is the human's
        // own one card of drift.
        // MILLING the few instead of looking at them is the same second hand,
        // added 2026-09-27 once milling and keeping one was ruled selection:
        // Ballad of the Black Flag's three chapters and Sludge Titan's attacks
        // mill and keep one again and again, and all three reviewed cards that
        // say it that way (Six too) are hand-tagged CardAdvantage.
        private static readonly Regex TopFewIntoYourHand = Rx(
            @"(?:(?:looks? at|reveals?) (?:the top (?:\w+ )?cards?|that many cards|twice \w+ cards) "
            // Read 2026-10-16: "mill A card" (Leyline Dowser, Sparring Dummy),
            // "mill THAT MANY cards" (Nashi, Searcher in the Dark) and the
            // keep said as "from among THOSE CARDS" (Ripples of Undeath) or
            // "a card milled this way" (Leyline Dowser), all repeating.
            + @"(?:of|from the top of) your library|\bmills? (?:(?:\w+|x|that many) cards?|a card))"
            // 200, not 160: Radagast the Brown qualifies the card at length ("a
            // creature card that doesn't share a creature type with a creature
            // you control from among those cards"), tagged by the human on
            // 2026-09-29.
            + @"[^\n]{0,200}put (?:one of them|it|that card|[\w /,'-]{0,80}from among (?:them|those cards|the cards milled this way)|[\w /,'-]{0,60} milled this way"
            // "Exile one of them and put THE OTHER into your hand" (Ashiok,
            // Wicked Manipulator's +1, tagged, 2026-10-14).
            + @"|\w+ of those cards|the other(?: one)?) into your hand");

        // The same second hand reached with a SEARCH rather than a look, and
        // only when the ability repeats. Land Tax puts three basic lands in
        // your hand every upkeep and was the tag's oldest miss; Gift of Estates
        // says the identical words on a one-shot sorcery and is Ramp alone,
        // which is what the repeat gate is for. 1 fires, 1 tagged.
        private static readonly Regex SearchesSeveralIntoYourHand = Rx(
            @"search your library for (?:up to )?(?:two|three|four|five|six|seven|x|\d+) "
            + @"[\w -]{0,30}cards?[^\n]{0,60}put them into your hand");

        // A card sacrificed for MORE THAN ONE card is a trade the card wins.
        // The self-sacrifice guard was written for the one-card case and reads
        // it correctly — Preferred Selection spends the enchantment to move one
        // card and gains nothing — but it was also taking out Blitzball,
        // Qiqirn Merchant and Reverberating Summons, which pay the same
        // permanent for two or three.
        //
        // Two exclusions, both measured rather than assumed. The count must be
        // READABLE: All-Fates Scroll draws "X cards, where X is the number of
        // differently named lands you control" and is Ramp alone, which is the
        // same answer LootDrawsMoreThanItPays gives an unreadable count. And
        // the line must not hand a card back: Conch Horn draws two and puts one
        // from your hand on top, which with the artifact itself is level, and
        // is Filter. With both, 3 fire and 3 are tagged.
        // The first exclusion is gone, 2026-10-23: the human tagged All-Fates
        // Scroll CardAdvantage on 2026-10-16, and Infernal Idol's "You draw two
        // cards" with it — 8 of the 10 reviewed cards that sacrifice
        // themselves for X or more are tagged, and the two that are not hand a
        // card back (Conch Horn puts one on top, Starting Column discards one).
        // A scry or a surveil may come first: Cryptex's "Sacrifice this
        // artifact: Surveil 3, then draw three cards" is -1 +3, ruled
        // 2026-11-07 ("CA, via Filter": Ramp and CardAdvantage, the 09-27
        // exclusivity taking the surveil's Filter off the same ability).
        private static readonly Regex SelfSacrificeBuysSeveral = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}: ?(?:(?:scry|surveil) \d+, then )?"
            + @"(?:you )?draws? (?:two|three|four|five|six|seven|x|\d+) cards"
            + @"(?![^\n]{0,80}(?:discard|put (?:a|one|\w+) cards? from your hand))",
            RegexOptions.Multiline);

        // Life gained in the same breath is no loss, read 2026-11-24 (the
        // net count of 2026-11-07): Gates of Istfell's "{2}{W}{U}{U}, {T},
        // Sacrifice this land: You gain 2 life and draw two cards" is -1 +2 for
        // the land, CardAdvantage by hand. Only when the line says nothing more:
        // Path to the World Tree's "You gain 2 life and draw two cards. Target
        // opponent loses 2 life. …" is Tokens, Removal, Burn and ManaFixing, no
        // CardAdvantage (a draw beside a six-mana finisher), and the one-card
        // "gain 1 life and draw a card" of Candy Trail and Bagel and Schmear is
        // level and untagged. Counted: 1 reviewed card tagged, 1 untagged.
        private static readonly Regex GainsLifeAndDrawsBySacrificingItself = Rx(
            @"^[^\n:]{0,60}sacrifice this [\w]+[^\n:]{0,30}: you gain \d+ life and draws? (?:two|three|four|\d+) cards\.?$",
            RegexOptions.Multiline);

        // Emptying your hand and drawing a fixed number back is not a loot,
        // because the hand you paid can be empty — Case of the Crimson Pulse
        // solves itself on "You have no cards in hand" and then draws two for
        // nothing every upkeep. 3 reviewed cards say it, all 3 tagged.
        // …and the count read off the board, "draw cards equal to the number
        // of stash counters", even behind a self-sacrifice (Hoarder's Overflow,
        // read 2026-10-16; 9 of 9 cards in the family tagged).
        private static readonly Regex DiscardYourHandThenDrawSeveral = Rx(
            @"discard your hand, then draws? (?:two|three|four|five|six|seven|x|\d+) cards"
            // Not the cards discarded counted back, which is a wheel (Filter).
            + @"|discard your hand, then draws? cards equal to(?! the number of cards discarded this way)"
            // The wheel of SEVEN stays ahead even when the ability spends its own card (Magus of
            // the Wheel, Runehorn Hellkite).
            + @"|\beach player discards their hand, then draws seven cards");

        // A card EXILED FROM THEIR HAND that YOU may play is a card of yours, as one off their
        // library is (Kheru Mind-Eater). The permission may be a line of its own.
        private static readonly Regex TheirHandCardForYou = Rx(
            @"\bexiles a card from their hand(?: face down)?\.(?:[^\n]*\n)?[^\n]{0,60}"
            + @"\byou may play (?:that card|lands and cast spells from among those cards)");

        // A look at the top with ONE card CAST FREE from among them, asked of an
        // ability that repeats: a card each time, CardAdvantage alone, as the
        // exiled card played again and again (2026-12-20: Velomachus Lorehold,
        // Svella, Perception Bobblehead).
        private static readonly Regex LooksAndCastsOneFree = Rx(
            @"look at the top [^.\n]{0,60}cards? of your library[^.\n]{0,60}\. you may cast [^.\n]{0,120}from among them without paying");

        // A CLASH is a scry 1 of your own top card; on an ability that repeats it
        // is this tag, once it is the rider (2026-12-20: Sentry Oak, Springjack
        // Knight, Marvo).
        private static readonly Regex ClashesWith = Rx(@"\bclash with\b");

        // Read 2026-10-16, five shapes the human tagged CardAdvantage by hand
        // and that no rule read:
        //  - a reveal-until into the hand under an attack trigger the card
        //    fires itself: Songbirds' Blessing. Spinner of Souls (a creature
        //    dying) and House Cartographer (a condition) do not say "attacks";
        //    they are CardAdvantage since 2026-11-24 by
        //    RepeatedRevealUntilIntoHand. Nissa (a second resolution)
        //    stays out for its Elf or Elves.
        //  - "If you don't cast a spell this way, investigate" on an attack
        //    trigger: The Seventh Doctor.
        //  - an Aura that hands the enchanted permanent "{T}: Target player
        //    adds … The next spell they cast this turn has cascade": Bigger on
        //    the Inside, read since 2026-10-23 by CascadeMoreThanOnce.
        //  - gravestorm and a Clue on one spell: Follow the Bodies.
        //  - the controller of a damaged creature exiling that many off the top
        //    and playing them: Expedited Inheritance.
        private static readonly Regex AttackRevealsUntilIntoHand = Rx(
            @"^whenever [\w ]{0,30}\battacks, reveal cards from the top of your library until you reveal [^.\n]{0,80}\.[^\n]{0,80}\bput (?:that card|it) into your hand",
            RegexOptions.Multiline);

        private static readonly Regex AttackInvestigatesWhenNotCast = Rx(
            @"^whenever [\w ,]{0,40}\battacks,[^\n]*if you don't cast a spell this way, investigate",
            RegexOptions.Multiline);

        // CASCADE is one card, once — the discover of 2026-09-29 by another
        // name — so a card that cascades once is not this tag, ruled 2026-10-23
        // ("No CA, come discover"): the human had untagged 11 of the 14
        // reviewed cards that cascade once (Natural Reclamation, Volcanic
        // Torrent, Boarding Party …) and the three left (Forceful Denial,
        // Sakashima's Protege, Heralds of Tzeentch) were corrected by name.
        // It had been tagged by accident, by SecondHandOnTop reading the
        // reminder. Cascade that comes round again still is: printed more than
        // once (Apex Devastator), beside a second cast of the card (Into the
        // Time Vortex's rebound), or handed to your spells (Abaddon, Flamekin
        // Herald, Dark Apostle, Bigger on the Inside) — 11 reviewed, all 11
        // tagged. Not "THIS SPELL has cascade as long as" (Bloodbraid
        // Marauder, once), and not the Vehicles' attack (Smoldering
        // Stagecoach, TARDIS: untagged, 2026-10-16).
        private static readonly Regex CascadeMoreThanOnce = Rx(
            @"^cascade, cascade\b"
            + @"|^(?!whenever this vehicle attacks\b)[^\n]*?(?<!\bthis spell )\b(?:has|have|gains?) cascade\b",
            RegexOptions.Multiline);

        private static readonly Regex OwnCascade = Rx(@"^cascade\b", RegexOptions.Multiline);

        private static readonly Regex GravestormAndAClue = Rx(
            @"\bgravestorm\b[\s\S]{0,300}\binvestigate\b");

        private static readonly Regex ControllerExilesThatManyAndPlays = Rx(
            @"its controller may exile that many cards from the top of their library\. they may play those cards");

        // Mill a few and take TWO back, once: Greenhouse // Rickety Gazebo
        // ("return up to two permanent cards from among them"), tagged by hand.
        // Read 2026-10-16. A one-shot that keeps ONE (Cache Grab, Town Greeter,
        // Tomakul Scrapsmith) is selection and stays out.
        private static readonly Regex MillsAndTakesTwoBack = Rx(
            @"\bmills? \w+ cards?, then return up to (?:two|three|four|five) [\w -]{0,30}cards? from among them to your hand");

        // An enters trigger that lets you sacrifice something and, when you do,
        // pays a card on top of its other reward: Selfcraft Mechan (tagged by
        // hand, read 2026-10-16). Unscrupulous Contractor draws two and already
        // had the tag.
        private static readonly Regex EntersSacrificeThenDraws = Rx(
            @"\bwhen this [\w]+ enters, you may sacrifice an? [\w ]{1,20}\. when you do,[^\n]{0,100}\bdraw (?:a|one) card");

        // A triggered draw printed INSIDE QUOTES has been handed to a body that
        // keeps it — Thief's Knife writes it onto the Hero it makes, Herd
        // Heirloom lends it to a creature for the turn. Neither line carries a
        // trigger word of its own where the anchored rules look for one. Same
        // reading DrawGrantedToOtherPermanents gives the self-sacrifice guard;
        // 5 reviewed cards, 4 tagged.
        // The lookahead is the loot again: Ninja's Blades hands out "draw a
        // card, then discard a card", which is parity wherever it is printed.
        // The monarchy is a card at the end of every turn until somebody takes
        // it off you, which is the repeatable draw of the 2026-09-11 ruling
        // with no draw written down anywhere. Asked AFTER the guards, because
        // the crown outlives the permanent that granted it: Coin of Fate
        // sacrifices itself to hand it over, and the self-sacrifice guard was
        // reading that as an ability spent once. One reviewed card grants it
        // and it is tagged. "TARGET PLAYER becomes the monarch" is you as
        // often as not (Denethor, Stone Seer, Éomer, King of Rohan, both
        // tagged, 2026-10-14).
        private static readonly Regex BecomesTheMonarch = Rx(@"\b(?:you|target player) becomes? the monarch");

        // SEVERAL TOKENS THAT EACH DRAW, which is the Clue count in a costume
        // the Clue rules cannot read: Niko makes two Shards and each one cashes
        // for a card, so the card spent is one and the cards bought are two.
        // The human put the arithmetic exactly that way on 2026-09-22, "-1 +2 =
        // +1". Two reviewed cards are written this way and both are tagged.
        private static readonly Regex SeveralTokensThatDraw = Rx(
            "create (?:two|three|four|five|x|\\d+) [\\w ]{0,25}tokens[^\n]{0,80}"
            + "\"[^\"\n]{0,90}draws? (?:a|one) card");

        // WARP is a second cast, so a card that pays you on its way OUT pays you
        // twice: Anticausal Vestige draws when it leaves, and warp exiles it at
        // the end of the turn only to let you cast it again later. Ruled
        // 2026-09-22 with the human's own reason, "utilizzabile due volte, warp
        // prima e poi cast". Deliberately NOT folded into
        // CastsItselfASecondTime, which would hand the same reprieve to the 32
        // reviewed warp cards of which only 5 are tagged; this asks for the
        // leaves-trigger as well, and one card matches.
        private static readonly Regex WarpPaysOnTheWayOutTwice = Rx(
            @"leaves the battlefield, draws?[\s\S]{0,300}\bwarp \{");

        // COPYING YOUR OWN SPELL is a second copy of a card you only paid for
        // once — "è CA perché raddoppia la spell" (2026-09-22). Written to
        // require the copy IMMEDIATELY after the trigger, which is what
        // separates Taigam, whose second spell each turn is copied outright,
        // from Mendicant Core, Guidelight, where the copy is behind Max speed
        // and a further {1} and the card carries no tag. Max speed is NOT a
        // blanket difficulty: 34 reviewed cards print it and 4 are tagged.
        // A copied PERMANENT spell is a token, not a second card (Archmage of
        // Echoes, no tag since the tribal copy ruling of 2026-11-10).
        // So is a HISTORIC or COLORLESS spell, which is a permanent nearly every
        // time: ruled 2026-10-14 ("Dipende dal tipo copiato"), The Sixth Doctor
        // and Echoes of Eternity Redirect alone, while Storm of Saruman copies
        // any second spell, as Taigam does, and is CardAdvantage. An ADVENTURE
        // spell is narrow like a tribe, ruled 2026-11-12 (C2, an exception to
        // "Dipende dal tipo copiato"): Lucky Clover copies only Adventure
        // instants and sorceries and is Redirect alone by hand.
        private static readonly Regex CopiesYourOwnSpell = Rx(
            @"whenever you cast (?:your |a |an )?(?![\w' ]{0,40}\b(?:(?:permanent|historic|colorless) spell|adventure\b))[\w' ]{0,40}, copy it");

        // A LOOT SPLIT ACROSS TWO TRIGGERS is still a loot, ruled 2026-09-22:
        // Teferi's Imp discards when it phases out and draws when it phases
        // back in, which is one card for one card on a timer. Filter, and not
        // CardAdvantage. One reviewed card is written this way.
        private static readonly Regex PhasingLoot = Rx(
            @"phases (?:out|in), discards? a card[\s\S]{0,120}phases (?:in|out), draws? a card");

        // MEASURED AND REJECTED, 2026-09-21, and the human explained the split
        // on 2026-09-22; the "too card-specific" verdict below was OVERTURNED on
        // 2026-09-27 (DrawModeEveryTurn, DrawModeOnARepeatingTrigger).
        // Recorded as it stood. A trigger whose draw is printed as a MODAL BULLET
        // further down reads as a bare draw to the anchored rules, because the
        // bullet is a line of its own with no trigger word on it — Teval's
        // Judgment says "Whenever one or more cards leave your graveyard,
        // choose one … • Draw a card". Asked of the stitched ability (which is
        // what Abilities() rejoins bullets for) it buys that one card and
        // costs two.
        //
        // The three cards do not disagree, and none of them turns on the
        // bullet. Each falls to a rule this tag ALREADY has:
        //
        //   Teval's Judgment  — "hasn't been chosen THIS TURN", so the choice
        //                       comes back every turn and the second iteration
        //                       is a card. Tagged; a known miss until 09-27.
        //   Monument to End.  — the trigger IS a discard, so the draw is paid
        //                       for with a card. Parity, and it is Filter.
        //   Zuko, Conflicted  — "hasn't been chosen", full stop: the mode runs
        //                       once in the game and then you must pick
        //                       another. Not repeatable, and untagged.
        //
        // So the distinction is readable — "this turn" is right there in the
        // words — but the human ruled the family too card-specific to encode
        // ("sono super specifiche"), and no rule is written. Recorded with its
        // reasons rather than as a bare count, so the option is not re-derived
        // from scratch and is not mistaken for an inconsistency.

        private static readonly Regex GrantedTriggeredDraw = Rx(
            "\"[^\"\n]{0,80}(?:whenever|at the beginning of)[^\"\n]{0,140}"
            + "draws? (?:a|one) card(?![^\"\n]{0,30}discard)");

        // A draw the card spends ITSELF on, written without a colon so
        // DrawBySacrificingItself cannot see the cost line. Lim-Dûl's Paladin
        // sacrifices itself to draw one on an upkeep it will only reach once,
        // and Preferred Selection sacrifices itself to move one card into your
        // hand. Two reviewed cards say it; neither is tagged.
        //
        // …and "sacrifice this Aura. If you do, draw a card": the optional
        // sacrifice of Curse of Silence (untagged by hand, 2026-11-05) and
        // Dreamcatcher (unreviewed), 2 of 2 in the store, the same one-shot
        // as "Sacrifice this artifact: Draw a card" ("an ability that
        // sacrifices its own permanent runs once", ruling of 2026-09-11). The
        // broader "sacrifice X. If you do, draw" splits 6 tagged to 6 untagged
        // (the tagged ones sacrifice OTHER permanents: Benthic Criminologists,
        // Vampire Gourmand, Sephiroth), so it is "this <permanent>" only.
        private static readonly Regex SpendsItselfWithoutAColon = Rx(
            @"sacrifice this \w+ and (?:pay|draw)|sacrifice this \w+\. if you do, (?:you )?draws? (?:a|one) card\b");

        // A draw bought by EXILING THE PERMANENT ITSELF is the same one-shot,
        // read 2026-11-05 on Lantern of the Lost ("{1}, {T}, Exile this
        // artifact: Exile all cards from all graveyards, then draw a card",
        // untagged by hand): the graveyard-hate cantrips Relic of Progenitus
        // and Cranial Archive (unreviewed) say it in the same words, 3 of 3
        // in the store. One card only: Lost Isle Calling's "Draw a card FOR
        // EACH verse counter" is tagged by hand and stays.
        private static readonly Regex DrawByExilingItself = Rx(
            @"^[^\n:]{0,60}exile this (?:artifact|creature|permanent|enchantment|land|vehicle|equipment)\b[^\n:]{0,30}:"
            + @"[^\n]{0,120}\bdraws? (?:a|one) card\b(?! for each)",
            RegexOptions.Multiline);

        // One card drawn ONCE: when the card enters, or when it sacrifices
        // itself. Never alone a card ("An ETB fires once and is a cantrip",
        // "an ability that sacrifices its own permanent runs once"), but
        // UNEARTH and ENCORE SUM the entries, ruled 2026-11-05 as for Tokens
        // (EntriesOf): Scrapwork Rager (CardAdvantage by hand) against
        // First-Sphere Gargantua, the same text, and Combat Courier's
        // "{2}, Sacrifice this creature: Draw a card" twice. A loot is not
        // here, a discard on the ability keeps it parity (Scrapwork Mutt).
        private static readonly Regex OneDrawOnce = Rx(
            @"^(?:[^—\n]{1,40}— )?(?:when [^,\n]{1,60}\benters, (?:you )?draw (?:a|one) card\b"
            + @"|[^\n:]{0,60}sacrifice this \w+[^\n:]{0,30}: ?(?:you )?draw (?:a|one) card\b)(?! for each)(?!, then)",
            RegexOptions.Multiline);

        // TWO such draws on two abilities sum the same way, read 2026-11-28:
        // Spare Supplies draws as it enters and again as it sacrifices itself,
        // CardAdvantage by hand on 2026-11-27 (1 of 1 reviewed).
        private static bool OneDrawOnceIsSeveral(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            int oneShotDraws = Abilities(own).Count(a => OneDrawOnce.IsMatch(a)
                && !a.Contains("discard", StringComparison.OrdinalIgnoreCase));
            return oneShotDraws >= 2 || (oneShotDraws == 1 && EntriesOf(text) >= 2);
        }

        // The CardAdvantage readings of 10-06..10-11, each tagged by
        // hand on every reviewed card that says it (2026-10-14):
        //   a PILE off the top of your library, one pile into your hand (Curator
        //     of Destinies, Intrude on the Mind, Sauron's Ransom). Not a pile of
        //     graveyard cards (Split the Spoils), which is Regrowth;
        //   SEVERAL kept out of a look — "put two of those cards", "up to two
        //     … put them into your hand", a card of each type (Atraxa, Grand
        //     Unifier, Reality Heist, Sinuous Benthisaur, Hurkyl, Master Wizard).
        //     "Look at N, take 2" is CardAdvantage alone, ruled 2026-10-13. Not
        //     the second card a kicker buys "instead" (Consult the Star Charts);
        //     "three" is the same reading a fortiori (Skyclave Plunder). The
        //     other numbers, "of them", "of the revealed cards" and "either
        //     pile" were written first and MEASURED AND DROPPED: no card in the
        //     dump says them (2026-10-14).
        private static readonly Regex PileFromTheTopIntoYourHand = Rx(
            @"(?:top|library)[^\n]{0,200}put (?:that|one) pile into your hand");

        // "Put UP TO TWO of them into your hand" too, read 2026-11-06: Shadow
        // Prophecy's look at the top X (CardAdvantage alone by hand, 11-03).
        // One CHOSEN BY YOU for each pair, read 2026-11-13: Niv-Mizzet Reborn's
        // "reveal the top ten cards … For each color pair, choose a card that's
        // exactly those colors from among them. Put the chosen cards into your
        // hand" (CardAdvantage by hand), the several chosen cards of a look into
        // the hand of Search for Blex and For the Ancestors. Counted: it is the
        // only card that says "for each …, choose a card … from among them". Not
        // the bare "put the chosen cards into your hand", which was measured and
        // rejected: it reaches Guided Passage and Manifold Insights, where an
        // OPPONENT chooses (0 reviewed, so unread), and Turtles Forever's
        // tutor.
        private static readonly Regex SeveralKeptFromALook = Rx(
            @"put (?:two|three) of those cards into your hand(?![^.\n]{0,20}instead)"
            + @"|put up to (?:two|three) of them into your hand"
            // …and a look at three that takes one into the hand AND one to play,
            // read 2026-11-24 ("Look at N, take 2 is CardAdvantage alone",
            // 2026-10-13): Expressive Iteration's "put one of them into your hand,
            // put one of them on the bottom of your library, and exile one of
            // them. You may play the exiled card this turn" is -1 for the spell
            // and +2, CardAdvantage alone by hand (1 of 1: no other card puts one
            // in the hand and exiles one to play from a look).
            + @"|look at the top three cards of your library\. put one of them into your hand, put one of them on the bottom of your library, "
            + @"and exile one of them\. you may play the exiled card this turn"
            + @"|reveal up to two [\w ]{0,30}cards from among them and put them into your hand"
            + @"|for each card type[^,\n]{0,60}, (?:you may )?put a card of that type from among [^.\n]{0,40}into your hand"
            + @"|for each [\w ]{1,20}, choose a card [^.\n]{0,60}from among them\. put the chosen cards into your hand");

        //   a SAGA CHAPTER that fires more than once and hands you a card each
        //     time, or a loot that gains one each time (The Bath Song, An
        //     Unearthly Child, The Day of the Doctor);
        private static readonly Regex ChaptersRepeatACard = Rx(
            @"^[ivx]+(?:, [ivx]+)+ — [^\n]*(?:put that card into your hand|you may play that card|draw two cards, then discard a card)",
            RegexOptions.Multiline);

        //   JUNK tokens made again and again or several at once, the Clue count
        //     again (Rose, Cutthroat Raider at every end of combat, Mister
        //     Gutsy's X). One Junk made once is a rider (Break Down, Junk Jet).
        //     "Three Junk tokens" (Junktown), "where X" and "a Junk token for
        //     each" were MEASURED AND DROPPED: every card saying them is reached
        //     by another reading already;
        private static readonly Regex JunkAgainOrSeveral = Rx(
            @"create x junk tokens"
            + @"|(?:whenever|at the beginning of|at end of combat)[^\n]{0,200}junk token");

        //   a DRAW MODE you may choose more than once (Riveteers Confluence,
        //     Season of Weaving);
        //     "Target player draws a card" is the same mode, pointed at you
        //     (Unite the Coalition, read 2026-10-23).
        private static readonly Regex DrawModeChosenAgain = Rx(
            @"you may choose the same mode more than once[\s\S]{0,200}(?:—|•)\s*(?:you |target player )?draws? a card");

        //   and REBOUND handed to your spells, each cast twice (Ojer Pakpatiq).
        //     "Have rebound" (Cast Through Time) is reached already by the
        //     rebound reminder; MEASURED AND DROPPED.
        private static readonly Regex GrantsRebound = Rx(@"\bgains? rebound");

        // RUMMAGING for as many as you threw away is selection at no gain:
        // Fable of the Mirror-Breaker's chapter II, "discard up to two cards.
        // If you do, draw that many cards" (Filter by hand, 2026-10-14). The
        // DrawThatMany count is not asked of it. Fable is the only card in the
        // dump that says it, so it is read as Fable says it.
        // RULED 2026-11-28 ("-CA, Filter e Ramp",
        // and a rule by the shape, not by the name): "discard ANY NUMBER of
        // cards. If you do, draw that many" is the same parity, on a trigger
        // that comes back too. Neheb, Dreadhorde Champion named; 5 of 7
        // reviewed rummages of any number were untagged already, and Brass's
        // Tunnel-Grinder's "that many cards PLUS ONE" stays a card.
        // The WHOLE hand is the same parity, read 2026-12-23 (Forgotten
        // Creation), on a trigger that comes back too.
        private static readonly Regex RummagesThatMany = Rx(
            @"discard (?:(?:up to \w+|any number of) cards|all the cards in your hand)\. if you do, draw that many(?! cards plus)");

        // A card that sacrifices ITSELF BY NAME to draw one card runs once,
        // the same as "Sacrifice this artifact: Draw a card" — Stone of Erech
        // and Five Hundred Year Diary, untagged by hand (2026-10-14). Only a
        // bare "Draw a card." closing the line: Hylda's Crown of Winter draws
        // one for each tapped creature and ED-E, Lonesome Eyebot one per
        // counter more, and both are tagged.
        /// <summary>The card's CardAdvantage comes only from a draw on casting a
        /// tribe's spell (DrawForATribesSpell): asked again with that sentence
        /// blanked.</summary>
        private static bool DrawsOnlyForATribesSpell(Card card, string text) =>
            DrawForATribesSpell.IsMatch(text)
            && !Classify(new OneAbility(card, DrawForATribesSpell.Replace(text, " "))).HasFlag(CardEffect.CardAdvantage);

        private static bool DrawsOnceBySacrificingItsName(Card card, string text) =>
            CostSacrificingItsName(card) is string cost
            && Regex.IsMatch(text, cost + @"[^\n:]{0,30}:[^\n]{0,60}\bdraw a card\.?$", ByNameOptions);

        /// <summary>The start of a cost line that sacrifices the card BY ITS
        /// NAME (ShortName), or null for a card without one. Shared by
        /// DrawsOnceBySacrificingItsName and WithoutSelfSacrificeByName, each
        /// adding its own end, with <see cref="ByNameOptions"/>.</summary>
        private static string? CostSacrificingItsName(Card card)
        {
            string name = ShortName(card);
            return name.Length == 0 ? null : @"^[^\n:]{0,60}sacrifice " + Regex.Escape(name);
        }

        private const RegexOptions ByNameOptions =
            RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant;

        // "Until end of turn, WHENEVER …" on an instant or a sorcery is a window
        // of one turn, not an ability that comes back: Waltz of Rage exiles a
        // card for each creature of yours that dies this turn and lets you play
        // it, and it is a rider on a Wipe (hand: Wipe alone, read 2026-10-16).
        // The word is blanked for a SPELL before the repeat gate is asked. A
        // Saga's chapter II, III does repeat (Summon: Leviathan keeps the tag
        // by its own chapters), and so does a permanent's.
        private static readonly Regex ForOneTurnOnly = Rx(@"(?<=until end of turn, )whenever ");

        // A card type JOINED to a creature type — "an artifact or Human spell"
        // (Arcade Gannon, tagged) — is open to more than the tribe, so the
        // tribal strip is not asked of it. Ruled 2026-10-16 with the tribal
        // graveyard cast (C6); case-sensitive on the type, as TribalCard is.
        private static readonly Regex TribeOrACardType = new(
            @"\b(?:artifact|enchantment|instant|sorcery|planeswalker|land|permanent) (?:or|and/or) [A-Z]",
            RegexOptions.CultureInvariant);

        // Exiling a creature YOU CONTROL and playing that card back is the same
        // card returning, not a card gained: Norin, Swift Survivalist exiles
        // the creature that was blocked and lets you play it from exile this
        // turn (untagged, read 2026-10-16, 0 of 1).
        private static readonly Regex ExilesYourOwnAndPlaysItBack = Rx(
            @"\byou control\b[^.\n]{0,60}, you may exile it\. you may (?:play|cast) that card from exile");

        // A flashback (or a cast) bought by SACRIFICING A CLUE trades a card for
        // a card: The Fugitive Doctor, hand Regrowth alone (read 2026-10-16,
        // 0 of 1). Written for that wording only — "you may sacrifice a Clue.
        // When you do, … gains flashback" — and measured not to move Lazav,
        // Piper Wright, Alquist Proft, Lonis or Unshakable Tail.
        private static readonly Regex PaysAClueForTheCast = Rx(
            @"you may sacrifice a clue\. when you do,[^\n]{0,120}\b(?:flashback|cast)\b");

        // A cast out of a graveyard that CHARGES OTHER CARDS FROM THAT GRAVEYARD
        // (forage, escape) was vetoed here from 2026-10-16 to 2026-11-07, 0 of
        // 11 reviewed (The Grim Captain's Locker, Osteomancer Adept). WITHDRAWN
        // 2026-11-07 ("Tutti CA"): the count is the hand, so graveyard cards
        // paid cost nothing, as a permanent paid does, and a stream that comes
        // round every turn is a card each time however it is paid.

        // An ability paid by sacrificing the card BY ITS SHORT NAME runs once,
        // like "Sacrifice this artifact:" does — and the self-sacrifice veto
        // (DrawBySacrificingItself) reads only the words "this artifact",
        // so Vohar, Vodalian Desecrator's "{2}, Sacrifice Vohar: You may cast
        // target instant or sorcery card from your graveyard this turn" was
        // taken for a stream of casts. Hand: Filter, Burn, Regrowth, no
        // CardAdvantage (read 2026-10-16, 0 of 1 tagged). The line is blanked
        // and the cast stream asked again, so a card that casts on another
        // line keeps the tag.
        private static string WithoutSelfSacrificeByName(Card card, string text) =>
            CostSacrificingItsName(card) is string cost
                ? Regex.Replace(text, cost + @"\b[^\n:]{0,30}:[^\n]*$", " ", ByNameOptions)
                : text;

        // A card off the top of an OPPONENT's library that you may play or cast,
        // under an ability that REPEATS, is CardAdvantage next to Steal. Ruled
        // 2026-10-16 (C1): the trigger ("whenever", "at the beginning of") or the
        // activated cost can be paid again, so the pile keeps growing for you,
        // and the same ruling covers the two wordings the older impulse rules
        // could not read — "look at the top card of that player's library, then
        // exile it face down. You may play that card" (Rev, Tithe Extractor,
        // Blightwing Bandit, Edward Kenway, Dream-Thief's Bandana) and "that
        // player exiles cards from the top of their library until they exile …
        // You may cast that card" (Bismuth Mindrender, Gríma, Strago and Relm) —
        // plus the exile with a price or a count in between (Reno and Rude,
        // Fire Lord Ozai, Rakdos, the Muscle's mana value in cards).
        //
        // Out, by the gate rather than the wording: a one-shot single card
        // (Crabomination, whose pile is theirs by the graveyard half), a repeat
        // that spends the card itself (Grinning Totem sacrifices itself), and a
        // repeat PAID WITH A CARD (Synthesis Pod: "Exile a spell you control" is
        // a card for a card, parity). A one-shot that takes ONE card from EACH
        // opponent is two in the 2vs2 cube and is in, by SeveralOfTheirCardsOnce
        // (Ensnared by the Mara, 2026-11-10).
        //
        // Read 2026-11-10 (every card
        // tagged by hand): the look written "LOOKS at ... and EXILES it face
        // down. THEY may play" by a trigger that hands the card to the creature's
        // controller (Gonti, Night Minister), and a permanent off their top put
        // onto the battlefield on every hit (Fishing Gear), 1 of 1 each.
        //
        // Ruled 2026-11-10 ("Thief of Sanity è CA"): ONE of the several looked
        // at, exiled for you to cast, on every hit — "look at the top three
        // cards of that player's library, exile one of them face down, then put
        // the rest into their graveyard. You may cast that card". Counted broad,
        // "look at their top ... exile <n> of them": 1 reviewed card (Black Cat,
        // two of nine, CardAdvantage by SeveralOffTheirTop), and of the 4
        // unreviewed only Thief of Sanity repeats; Gonti, Lord of Luxury and
        // Siphon Insight run once, Thoughtpicker Witch casts nothing.
        private static readonly Regex TheirTopForYou = Rx(
            // The LOOK first, then the exile face down (the sentence about the
            // play may follow the exile by a sentence of its own).
            @"look at the top (?:\w+ )?cards? of (?:that|target|each|their) ?(?:player|opponent)?'?s? ?library"
            + @"[^\n]{0,60}\bexile (?:it|those cards|them|one of them)\b[^\n]{0,120}\byou may (?:play|cast)"
            // The EXILE of the top card, with a sentence or a price before the
            // permission: Reno and Rude's "Then you may sacrifice another
            // creature or artifact. If you do, you may play the exiled card",
            // Fire Lord Ozai's "Until end of turn, you may play one of those
            // cards".
            // The BOTTOM card, face down, is the same card (Arvinox, the Mind
            // Flail, every end step, tagged, read 2026-10-27, 1 of 1).
            // "Of THEIR library" too (Robber of the Rich, "if defending player
            // has more cards in hand than you, exile the top card of their
            // library. During any turn you attacked with a Rogue, you may cast
            // that card", CardAdvantage by hand, read 2026-11-12).
            + @"|\bexile the (?:top|bottom) card of (?:(?:that|target|each) (?:player|opponent)'?s|their) library(?: face down)?\.[^\n]{0,160}\byou may (?:play|cast)"
            // The attacker's controller plays it: Curse of Hospitality, "that
            // player exiles the top card of their library. Until end of turn,
            // that creature's controller may play that card" — you, or your
            // teammate in the 2vs2 cube (CardAdvantage by hand, read 2026-11-12).
            + @"|\bexiles the top card of their library\. until end of turn, that creature's controller may play that card"
            // …as many as the mana value of what was sacrificed (Rakdos, the Muscle).
            + @"|\bexile cards equal to [^.\n]{0,40} from the top of (?:that|target|each) (?:player|opponent)'?s library\."
            + @"[^\n]{0,80}\byou may (?:play|cast) those cards"
            // THEY dig until they find the card, and you cast it. A sentence
            // of its own for the cast, not the villainous choice's ", then you
            // may cast" (Ensnared by the Mara, a one-shot read by
            // SeveralOfTheirCardsOnce).
            + @"|\bexiles? cards from the top of their library until (?:they|that player) exile [^.\n]{0,80}\. "
            + @"you may (?:cast|play) (?:that card|it)\b"
            // The top of EACH of the opponents a trigger names (Breeches, Brazen
            // Plunderer, read 2026-10-23).
            + @"|\bexile the top card of each of (?:those|your) opponents'? libraries\.[^\n]{0,40}\byou may play those cards"
            // …and the one that digs until they exile a nonland card and gives
            // you the choice of a counter or the cast, on every hit: Black Widow,
            // Super Spy's "You may put a +1/+1 counter on Black Widow. If you
            // don't, you may cast the exiled nonland card", read 2026-12-12 (the
            // "If you don't" in the middle put the cast past the 80 above; 1 of 1
            // reviewed, tagged; the family of 8 reviewed that exile until a card
            // and may cast it is all tagged).
            + @"|\bexiles cards from the top of their library until they exile a nonland card\. "
            + @"you may put a \+1/\+1 counter on [^.\n]{0,30}\. if you don't, you may cast the exiled nonland card"
            // The top card PLAYED where it lies, for a turn (Xanathar, Guild
            // Kingpin's upkeep, +CardAdvantage by hand 2026-11-06).
            + @"|\byou may play the top card of (?:their|that player's) library"
            // Gonti, Night Minister (read 2026-11-10, above).
            + @"|\blooks? at the top card of (?:that|target|each) (?:player|opponent)'?s library and exiles? it face down\. "
            + @"(?:you|they) may play that card"
            // Fishing Gear (read 2026-11-10, above).
            + @"|\bexile the top card of (?:that|target|each|defending) (?:player|opponent)'?s library\. "
            + @"if it'?s an? [\w ]{0,30}card, you may put it onto the battlefield under your control"
            // THEY exile as many as the damage and you play them, on every hit
            // (Dragon's Smile), and a standing trigger that lets you play
            // whatever your spells and abilities exile from their library (The
            // Madcap Jester, whose attack exiles their top card): both
            // +CardAdvantage by hand on 2026-11-28, read the same day (1 of 1
            // each, the reading of 2026-10-16).
            + @"|\bexiles? that many cards from the top of their library\. you may play those cards"
            + @"|\bcauses? one or more cards to be exiled from an opponent'?s library, you may play those cards");

        // …and the same dig cast by a SECOND trigger: Krang & Shredder's "Whenever
        // Krang & Shredder enter or attack, each opponent exiles cards from the
        // top of their library until they exile a nonland card" beside its
        // end-step "you may cast a card exiled with Krang & Shredder", a pile
        // that grows on every attack. Asked of the whole text, since
        // TheirTopForYou reads one ability at a time. The broad "cast a card
        // exiled with" is not read: it reaches Lobelia, Defender of Bag End,
        // whose one-shot pile is played through a mode bought with an artifact
        // and is not this tag. Read 2026-12-20.
        private static readonly Regex TheirDigCastByAnotherTrigger = Rx(
            @"^whenever [^\n]{0,80}\bexiles cards from the top of their library until they exile a nonland card\.\n"
            + @"[^\n]*\bat the beginning of [^\n]{0,120}\byou may cast a card exiled with\b",
            RegexOptions.Multiline);

        // Their top several, taken in one go: a draw-two wearing a different coat
        // (the "take more than one" reading, as Petty Larceny's two cards and
        // Black Cat, Cunning Thief's two of nine). Needs no repeat.
        private static readonly Regex SeveralOffTheirTop = Rx(
            @"look at the top (?:\w+ )?cards of (?:that|target|each) (?:player|opponent)'?s library"
            + @"[^\n]{0,60}\bexile (?:those cards|them|(?:two|three|four|five|x|\d+) of them)\b"
            + @"[^\n]{0,200}\byou may (?:play|cast) (?:those|them|the exiled) cards"
            // Read 2026-12-12, each tagged by hand (1 of 1): Extract Power's "Look
            // at the top card of EACH player's library, then exile those cards
            // face down. You may play them" (Lidless Gaze and Mezzio Mugger, the
            // same top of every library, are tagged: 3 of 3), and Vulcan Mind-Meld
            // ("CA invece di Filter": you look at the top two of THEIR
            // library and exile them, and each may be played; the family of an
            // opponent's top exiled and playable is 8 reviewed, 8 tagged).
            + @"|look at the top card of each player's library, then exile those cards face down\. you may play them"
            + @"|\byou look at the top (?:two|three|four|five|x|\d+) cards of their library, then exile them face down\."
            + @"[^\n]{0,160}\bmay play it for as long as it remains exiled");

        // A card out of an opponent's GRAVEYARD that you may then cast, under an
        // ability that repeats, ruled 2026-10-16 (C2). Saruman of Many Colors
        // copies a spell from their graveyard on every second spell; a
        // one-shot of ONE card is parity and no tag (Hama, the Bloodbender;
        // Kotose; no Steal since 2026-11-08), while a one-shot of several is in
        // by SeveralOfTheirCardsOnce (Shadow of the Enemy). The cards that put
        // theirs onto the battlefield are Reanimate (Ashen Powder, Fire Nation
        // Salvagers), even on every turn: Nautiloid Ship -CardAdvantage named
        // 2026-11-10 ("Solo Reanimate", Virtue of Persistence, Portal to
        // Phyrexia, Chorale of the Void: 0 of 8 repeated reanimations tagged).
        //
        // Read 2026-11-10 (every card
        // tagged by hand): "you may cast TARGET … card from that player's
        // graveyard" on every hit (Tinybones, the Pickpocket; Deluxe Dragster;
        // Memory Vampire behind its collect evidence; 3 of 3 on a trigger,
        // Wrexial unreviewed — the one-shots Chancellor of the Spires and
        // Memory Plunder stay out by the gate, Arcane Heist is in by its
        // cipher), the copy written "If you do, copy it." or "Copy it." from
        // DEFENDING player's or THEIR graveyard (Blue Mage's Cane, Soundwave),
        // and a spell cast from among the cards EACH PLAYER milled (Locke,
        // Treasure Hunter).
        // Read 2026-11-28, +CardAdvantage by hand on 1 of 1 each: the copy
        // written "Copy that card." (Wildfire Devils, every upkeep, from the
        // graveyard of a player chosen at random), and a SPELL of a type cast
        // from their graveyard on every hit (Whispersteel Dagger; Sorcerous
        // Squall, Mill alone by hand, says it once and the gate keeps it out).
        private static readonly Regex TheirGraveyardCardForYou = Rx(
            @"from (?:(?:an|that|target|each|defending) (?:opponent|player)'?s|their) graveyard\."
            + @"(?: (?:if you do, )?copy (?:the exiled card|that card|it)\.)? "
            + @"you may (?:cast|play) (?:the copy|that card|it|the exiled card)\b"
            + @"|\byou may cast target [^.\n]{0,60}\bcards? from (?:an|that|target|defending) (?:opponent|player)'?s graveyard"
            + @"|\byou may cast an? [\w ]{0,30}spell from (?:an|that|target|defending) (?:opponent|player)'?s graveyard"
            + @"|\beach player mills (?:a|one|two|three|\d+) cards?\.[^\n]{0,120}\byou may cast a spell from among (?:those|the milled) cards");

        // A one-shot that takes SEVERAL of their cards nets more than the card
        // it costs (the count of 2026-11-07), read 2026-11-10,
        // 1 of 1 each: every creature card of a graveyard
        // (Shadow of the Enemy), a spell from EACH opponent's graveyard
        // (Flotsam // Jetsam), and a villainous choice put to EACH opponent
        // whose one half gives you the card they dig to (Ensnared by the Mara,
        // like the villainous draws 5 of 5). Each opponent is two in the 2vs2
        // cube, as Xander's Pact's "each opponent exiles the top card" was.
        private static readonly Regex SeveralOfTheirCardsOnce = Rx(
            @"\bexile all [\w ]{0,30}cards from (?:target|that|an|each) (?:player|opponent)'?s graveyard\. "
            + @"you may cast spells from among (?:those|them|the exiled) cards"
            + @"|\byou may cast (?:a|an|one) [\w ]{0,30}spell from each opponent'?s graveyard"
            + @"|\beach opponent faces a villainous choice — [^\n]{0,120}\byou may (?:cast|play) (?:that card|it)\b");

        // A pile of anyone's spells, one of them cast at random every turn
        // (River Song's Diary's upkeep, read 2026-11-10, 1 of 1): random, but
        // a card each time the ability comes back.
        private static readonly Regex OneOfThePileAtRandom = Rx(
            @"\bcards? exiled with this \w+, choose one of them at random\. you may cast it\b");

        // An ability printed INSIDE QUOTES and handed to the creature the card
        // equips: the creature keeps it and triggers it again, the same reading
        // GrantedTriggeredDraw gives a draw (Blue Mage's Cane, 2026-11-10).
        private static IEnumerable<string> GrantedAbilities(string text) =>
            Quoted.Matches(text).Select(m => m.Value.Trim('"'));

        // Cards you do not own, exiled out of an opponent's graveyard and played
        // from exile on every one of your turns: Tinybones, Bauble Burglar's
        // stash counters. A standing permission, so it needs no repeat gate.
        private static readonly Regex TheirCardsFromExile = Rx(
            @"you may play cards you don't own with [\w ]{1,20} counters on them from exile");

        // A repeat that does not pay a CARD for the card: the ability repeats at
        // no cost to the permanent itself, and its cost does not exile a spell
        // or card or discard one (Synthesis Pod).
        private static readonly Regex PaysACardToRepeat = Rx(
            @"^[^\n:]{0,80}\b(?:exile an? (?:[\w ]{0,20} )?(?:spell|card)|discard (?:a|an|\w+) cards?)\b[^\n:]{0,40}:",
            RegexOptions.Multiline);

        // Reminder text and quoted abilities are not the card's own cost: Rev,
        // Tithe Extractor's Treasure reminder sacrifices "this token", and
        // Strago and Relm's creature is sacrificed at the end step.
        private static bool RepeatsWithoutPayingACard(string ability)
        {
            string own = Quoted.Replace(Parenthetical.Replace(ability, " "), " ");
            return AbilityRepeatsAtNoCostToItself(own) && !PaysACardToRepeat.IsMatch(own);
        }

        // A card searched out and EXILED to be cast is the tutor's one card,
        // not one more: Beseech the Mirror (Tutor alone by hand, 2026-10-14).
        // "Exile that card, then shuffle. You may cast the exiled card" in a
        // sentence of its own (Evolving Door, Sacrifice and Tutor by hand, read
        // 2026-10-23).
        private static readonly Regex TutoredIntoExile = Rx(
            @"search your library for [^.\n]{0,40}exile it"
            + @"|search your library for [^.\n]{0,120}\. exile that card, then shuffle\. you may cast the exiled card");

        // A SPELL that reveals until a nonland card and casts it free is a
        // discover, once: the spell for the card it finds, a count of zero
        // (one cascade is a discover, ruled 2026-10-23). Creative Technique,
        // untagged by hand, read 2026-11-12, the one spell in the store that
        // says it; Neera, Wild Mage does it on every spell and stays.
        private static readonly Regex RevealsANonlandAndCastsItOnce = Rx(
            @"reveal cards from the top of (?:it|your library) until you reveal a nonland card\. exile that card"
            + @"[^\n]{0,80}\. you may cast the exiled card without paying");

        // Read 2026-10-23: shapes the human
        // tagged CardAdvantage on the one or two reviewed cards that say them,
        // each a rule this tag already has in words no rule read.
        //  - the same impulse on entering AND on leaving, two cards (Cryogen
        //    Relic's reading): Experimental Synthesizer;
        //  - several revealed and kept, when a card TYPE is named rather than a
        //    creature type (Forging the Anchor, against Karumonix's Rats, Filter
        //    alone, the tribal reading of 2026-10-16);
        //  - a card back from a graveyard on every hit: Ghost of Ramirez
        //    DePietro;
        //  - a draw repeated by the spell itself: Invoke Despair;
        //  - the top four exiled every upkeep with a card played from them
        //    (Fireglass Mentor's reading): Journey to the Lost City;
        //  - the draw each player takes on a repeating trigger, Howling Mine's
        //    reading past the 160 window: Master of Ceremonies (Tenuous Truce
        //    was read already; Sergeant John Benton's "that many", untagged,
        //    is not reached);
        //  - squad copies that each draw as they enter (Niko and Nyla's
        //    reading): Sicarian Infiltrator;
        //  - a mill handed back to your hand on an activated ability: Sivriss,
        //    Nightmare Speaker;
        //  - one card off the top per target, all playable: Soulfire Eruption;
        //  - a token that taps to draw: Tamiyo's Notebook;
        //  - a death draw the encore copies repeat: Trove Tracker;
        //  - a planeswalker's reveal-until into the hand, the attack reading of
        //    Songbirds' Blessing: Vivien, Nature's Avenger;
        //  - a land's draw behind a life cost longer than the window: War Room;
        //  - a cantrip that splices, cast again on every spell: Everdream.
        // MEASURED AND REJECTED: a repeated MANIFEST of the top card as this
        // tag, 1 tagged of 9 (Cryptic Pursuit against Abhorrent Oculus,
        // Hauntwoods Shrieker and six more), left as a known disagreement.
        private static readonly Regex EntersOrLeavesImpulse = Rx(
            @"enters or leaves the battlefield, exile the top card of your library\. until end of turn, you may play that card");

        // The cards may be of a type CHOSEN first (For the Ancestors, kept
        // CardAdvantage on 2026-10-30: a chosen type is no tribe), where a
        // printed one is TribalCard's Filter (Karumonix's Rats).
        // …and "any number of them" put into your hand off a LOOK, read
        // 2026-11-12: Search for Blex's "Look at the top five cards of your
        // library. You may put any number of them into your hand", 3 life each
        // (CardAdvantage alone by hand, the one card in the store that says it).
        private static readonly Regex RevealsAnyNumberIntoHand = Rx(
            @"reveal any number of [\w ,/-]{0,40}cards (?:of the chosen (?:creature )?type )?from among them and put (?:them|the revealed cards) into your hand"
            + @"|\blook at the top \w+ cards of your library\. you may put any number of them into your hand\b");

        private static readonly Regex GraveyardCardOnEveryHit = Rx(
            @"^whenever [^\n]{0,60}deals combat damage to a player, choose up to one target card in a graveyard\b"
            + @"[^\n]{0,80}\. put that card into its owner's hand",
            RegexOptions.Multiline);

        // …and "draw a card AND repeat this process", read 2026-11-24:
        // Cultivator Colossus' "you may put a land card from your hand onto the
        // battlefield tapped. If you do, draw a card and repeat this process" is
        // a card for every land put down, CardAdvantage and Ramp by hand (1 of 1:
        // no other card draws and repeats in the same sentence).
        private static readonly Regex DrawThenRepeat = Rx(
            @"\byou draw (?:a|one) card\. then repeat this process\b"
            + @"|\bif you do, draw a card and repeat this process\b");

        private static readonly Regex UpkeepExilesSeveralIntoPlay = Rx(
            @"^at the beginning of your upkeep, exile the top (?:two|three|four|five|\d+) cards of your library\b"
            + @"[\s\S]{0,120}from among those cards onto the battlefield",
            RegexOptions.Multiline);

        private static readonly Regex EachPlayerDrawsEveryTurn = Rx(
            @"^(?:whenever|at the beginning of)[^\n]*\byou and (?:that|each) player each draw (?:a|one) card",
            RegexOptions.Multiline);

        private static readonly Regex SquadCopiesDraw = Rx(
            @"\bsquad\b[\s\S]*\bwhen [^,\n]{1,60}\benters\b[^,\n]{0,20}, draw (?:a|one) card");

        private static readonly Regex MillHandedBack = Rx(
            @"^[^\n:]{1,70}:[^\n]{0,60}\byou mill (?:a|one) card, then return that card from your graveyard to your hand",
            RegexOptions.Multiline);

        private static readonly Regex ExilesOnePerTargetAndPlays = Rx(
            @"\bfor each of them, exile the top card of your library\b[^\n]{0,200}\byou may play the exiled cards");

        private static readonly Regex TokenThatTapsToDraw = Rx(@"\btoken with [^\n]{0,100}""\{t\}: draw (?:a|one) card");

        private static readonly Regex DeathDrawRepeatedByEncore = Rx(
            @"\bwhen this creature dies, draw (?:a|one) card\b[\s\S]*\bencore\b");

        // A dig until a card TYPE turns up, made ONCE, the one card into your
        // hand and the rest to the bottom: a card for a card, so Filter by the
        // count (Yuna's Whistle, a spell, and Artificer Class's level 2, tagged
        // 2026-09-10 and 2026-10-23 — 2 of 2 reviewed). The same dig AGAIN is a
        // card each time (Vivien, Nature's Avenger's −3 is CardAdvantage; see
        // LoyaltyRevealsUntilIntoHand), so the caller asks the ability whether
        // it repeats. That gate is also what keeps out the LAND dug for (House
        // Cartographer, ManaFixing) and the TRIBE's (Nissa, Resurgent Animist):
        // both repeat, and vetoes for a land and a chosen type were tried and
        // moved no card.
        // Ruled 2026-11-06: ONE card taken out of several, a look at
        // N or a dig until a type, is this tag even once, and the dig that MAY
        // put its card onto the battlefield is the same choice (Hei Bai, Forest
        // Guardian's Shrine, Filter by hand and kept by name until then). Only
        // with the "may": Aspiring Champion's creature that must go in is a
        // card for the card it sacrificed (Burn alone by hand) — SUPERSEDED
        // on 2026-11-24 ("Filter a entrambe"): that one is Filter too, through the sacrifice.
        // Read 2026-11-24 ("la definizione 1 è corretta": reveal or exile from
        // the top until a hit, the rest to the bottom, at zero net balance is
        // Filter): the kind may be CHOSEN first, Abundant Harvest's "Choose land
        // or nonland. Reveal cards … until you reveal a card of the chosen kind",
        // Filter by hand (1 of 1, a spell, once).
        // Read 2026-12-08: the rest may be "ALL
        // OTHER CARDS REVEALED THIS WAY" put on the bottom, Abundance's draw
        // replaced by the dig (Filter by hand, 1 of 1; Pavel Chekov, First
        // Posting, unreviewed, says the same).
        private static readonly Regex RevealsUntilATypeIntoHand = Rx(
            @"reveal cards from the top of your library until you reveal "
            + @"(?:an? [\w ]{0,30}card|a card of the chosen kind)\. (?:put (?:that|the revealed) card into your hand and "
            + @"(?:the rest|put all other cards revealed this way) on the bottom of your library"
            + @"|you may put that card onto the battlefield)");

        // …and the same dig said with EXILE, its one card onto the battlefield or
        // into your hand: Illuna, Apex of Wishes's "exile cards from the top of
        // your library until you exile a nonland permanent card. Put that card
        // onto the battlefield or into your hand" (Filter by hand, 2026-11-28, the
        // dig of 2026-11-06). Its trigger, "whenever this creature mutates",
        // comes again only when another creature card is cast onto it, one card
        // in for each card out, the zero balance of 2026-11-24: MutateTrigger
        // is subtracted before the repeat gate. The mutate dig that puts ALL of X
        // cards in chooses nothing (Auspicious Starrix, untagged); a dig that
        // casts its card is Cheat's (Nico Minoru, Kang Prime, CardAdvantage).
        private static readonly Regex ExilesUntilATypeAndTakesIt = Rx(
            @"exile cards from the top of your library until you exile an? [\w ]{0,30}card\. "
            + @"put that card (?:onto the battlefield or )?into your hand");

        private static readonly Regex MutateTrigger = Rx(@"^whenever this creature mutates\b");

        // The same dig to the HAND on a trigger that comes back and costs
        // nothing, ruled 2026-11-24 ("proposta accettata"): a card every time,
        // CardAdvantage. Spinner of Souls ("Whenever another nontoken creature
        // you control dies, you may reveal … a creature card") and House
        // Cartographer ("At the beginning of your second main phase, if this
        // creature is tapped, reveal … a land card", which keeps its ManaFixing)
        // are REACHED (untagged by hand). Only "whenever" and "at the beginning
        // of": an activation pays something (Sacred Guide sacrifices itself,
        // Filter on 2026-11-24) and a one-off enters or level-up is the Filter of the
        // definition (Yuna's Whistle, Artificer Class). Not a TRIBE's card (Nissa,
        // Resurgent Animist's "an Elf or Elemental card", Ramp by hand: the tribal
        // ruling of 2026-10-16, "Tribale = niente CA").
        private static readonly Regex RepeatedRevealUntilIntoHand = Rx(
            @"^(?:[\w ]{1,20} — )?(?:whenever|at the beginning of)\b",
            RegexOptions.Multiline);

        // A LAND dug up to the hand, ruled 2026-12-06 ("CA + ManaFixing"):
        // Hermit Druid's "{G}, {T}: Reveal … until you reveal a basic land card.
        // Put that card into your hand and all other cards revealed this way
        // into your graveyard", named, is House Cartographer's dig (11-27) on an
        // activation that pays mana and a tap, no card: CardAdvantage when the
        // ability repeats without paying a card, and ManaFixing always (the
        // rule of 2026-10-16, which reads this field). Counted: 2 reviewed cards
        // dig a land into the hand, both CardAdvantage and ManaFixing.
        private static readonly Regex LandDugUpIntoHand = Rx(
            @"until you reveal an? (?:basic )?land card\. put that card into your hand");

        private static readonly Regex LoyaltyRevealsUntilIntoHand = Rx(
            @"^[+−-]?\d+: reveal cards from the top of your library until you reveal [^.\n]{0,80}\.[^\n]{0,80}\bput (?:that card|it) into your hand",
            RegexOptions.Multiline);

        private static readonly Regex LifePaidForADraw = Rx(
            @"^[^\n:]{0,40}pay life equal to [^\n:]{0,80}: draw (?:a|one) card",
            RegexOptions.Multiline);

        private static readonly Regex SplicedCantrip = Rx(@"^draw (?:a|one) card\.\s*splice onto\b", RegexOptions.Multiline);

        // Read 2026-10-27: shapes the human
        // tagged on the one reviewed card that says them, each a rule this tag
        // already has in words no rule read (the others — Hakoda, Pip-Boy 3000,
        // Headliner Scarlett, Neriv, Arvinox, Coram, Aradesh — sit beside the
        // pattern they widen).
        //  - an activated draw closing a long line, "If one or more +1/+1
        //    counters are moved this way, you gain that much life and draw a
        //    card" (Black Panther, Wakandan King). Every activated draw past
        //    the 100 window was MEASURED AND REJECTED: 5 tagged, 4 not (Kogla
        //    and Yidaro, Aladdin's Lamp, Jeweled Bird, Vikya);
        //  - your spell exiled as it resolves to be cast again, every time
        //    (rebound's reading): Lilah, Undefeated Slickshot plots it; Forger's
        //    Foundry, tagged, is the other card written this way;
        //  - a d20 result that draws, on a trigger that repeats: Mathise, Surge
        //    Channeler;
        //  - "each draw half that many cards", granted on a tap (Master of
        //    Ceremonies' reading, each player drawing again): Sokrates,
        //    Athenian Teacher.
        private static readonly Regex DrawClosingAMoveThisWay = Rx(
            @"^[^\n:]{1,70}:[^\n]*\. if one or more [^.\n]{0,80} this way, [^.\n]{0,40}\band draw (?:a|one) card\.$",
            RegexOptions.Multiline);

        private static readonly Regex SpellExiledToCastAgain = Rx(
            @"^whenever you cast [^\n]{0,80}, exile that spell instead of putting it into your graveyard as it resolves",
            RegexOptions.Multiline);

        private static readonly Regex D20DrawOnARepeatingTrigger = Rx(
            @"^(?:whenever|at the beginning of)[^\n]*\broll a d20\.(?:\n[^\n]*)*?\n\d+(?:[–-]\d+)? \| (?:you )?draw (?:a|one) card",
            RegexOptions.Multiline);

        private static readonly Regex EachDrawsHalfThatMany = Rx(@"\beach draw half that many cards");

        // A draw counted by what the card made you DISCARD as it entered is the
        // rummage of Fable (RummagesThatMany): Indominus Rex, Alpha discards any
        // number of creature cards and draws one per keyword counter they gave
        // it (Filter by hand, read 2026-10-27, 1 of 1).
        // …and the wheel of your own hand written with an X: Balin, Loremaster's
        // "you may discard your hand. Draw X cards, where X is the number of
        // cards discarded this way" is Change of Fortune's (2026-11-06), on a
        // trigger that comes back (Filter by hand, read 2026-11-29; 2 of 2 with
        // Change of Fortune). A count tied to anything else stays a card:
        // Narset, Smellerbee, Jackdaw (9 of 9 reviewed tagged).
        private static readonly Regex DrawsForWhatItDiscarded = Rx(
            @"discard any number of [^.\n]{0,40}cards\b[\s\S]{0,400}\bdraw a card for each counter on it"
            + @"|\bdiscard your hand\. draw x cards, where x is the number of cards discarded this way"
            // The hand turned into counters as the card enters and back into
            // as many cards as it leaves (Thought Gorger).
            + @"|\bput a \+1/\+1 counter on it for each card in your hand\. if you do, discard your hand\."
            + @"[\s\S]{0,200}\bdraw a card for each \+1/\+1 counter on it");

        // A card IN ADDITION to every connive, when the card connives every turn:
        // Leader, Super-Genius's "if a creature you control would connive,
        // instead you draw a card, then that creature connives" beside its
        // connive at each combat (CardAdvantage and Filter by hand, read
        // 2026-11-29 on the ADDITIONAL card of CardAdvantage.md; 1 of 1). The
        // connive's loot reminder had withdrawn the draw.
        private static readonly Regex DrawBeforeEachConnive = Rx(
            @"\bwould connive, instead you draw a card, then that creature connives");

        // The readings of 2026-12-12: the CardAdvantage cards tagged by hand on
        // 2026-12-09/10 (and Keeper of the Mind)
        // that no rule read, and the answers of 2026-12-12. Each
        // is the wording of the one reviewed card that says it (1 of 1, no
        // reviewed card untagged), under a ruling this record already holds, so
        // each is a narrow wording and none is a broad rule. The ones that can
        // come back are asked of the ABILITY with RepeatsWithoutPayingACard.
        //
        // Read on an ability that REPEATS ("a draw you can go back to"):
        //  - Keeper of the Mind's "{U}, {T}: Choose target opponent who has at
        //    least two more cards in hand than you do as you activate this
        //    ability. Draw a card." The draw sat past the 100 window;
        //  - Scrying Glass ("CA a entrambe": a guessed draw IS this tag):
        //    "Choose a number greater than 0 and a color. Target opponent reveals
        //    their hand. If that opponent reveals exactly the chosen number of
        //    cards of the chosen color, you draw a card." Past the 100 window too;
        //  - Jhoira, Weatherlight Corsair's "target opponent reveals cards …
        //    until they reveal a historic permanent card. You put that card onto
        //    the battlefield under your control" on enters and attacks, a
        //    permanent off their top by an ability that repeats (2026-11-03);
        //  - Deep Space 9 ("exile the top four cards … Put all permanent cards
        //    exiled this way onto the battlefield" every upkeep) and Gate to the
        //    Aether ("Ramp + CardAdvantage, like Deep Space 9": each player's
        //    top card onto the battlefield when it is a permanent, every upkeep);
        //  - Eye of Yawgmoth's "Reveal a number of cards … equal to the
        //    sacrificed creature's power. Put one into your hand and exile the
        //    rest" (the sacrificed creature is ANOTHER permanent, 10 of 10 tagged);
        //  - Itazura, Lingering Wick's upkeep exile of the top three, one of them
        //    cast by the opponent and one "that wasn't cast this way" put into
        //    your hand;
        //  - Planeswalker's Mischief's card at random from their hand cast free,
        //    for {3}{U} every time (the ruling of 2026-10-16: theirs, cast, on an
        //    ability that repeats);
        //  - the land searched out and put into your hand again: Weathered
        //    Wayfarer's tap ability and Hunting Cheetah's damage to an opponent,
        //    the Land Tax reading of 2026-09-21 for ONE card. Not the land
        //    searched out by a sacrifice (World Map, Braidwood Sextant, Keys to
        //    the House, Ominous Parcel: the gate keeps them out), and not Tempest
        //    Hawk, which fetches a card of its own name (Tutor alone, 09-10).
        //    The ATTACK is the same trigger as the damage, ruled 2026-12-13
        //    ("Lynx +CA"): Gloryheath Lynx's "Whenever this creature attacks while
        //    saddled, search your library for a basic Plains card … into your
        //    hand" (ManaFixing alone 09-11, CardAdvantage by the answer). The
        //    triggered form is then 2 of 2 reviewed (Cheetah, Lynx); Trail of
        //    Mystery's face-down creature ENTERING (unreviewed) is not read;
        //  - the dig that puts a creature in your hand or onto the battlefield
        //    when a creature of yours dies ("CA a entrambe": Foster, Part in
        //    Friendship), the family of Spinner of Souls and Atla Palani, 4 of 4
        //    reviewed CardAdvantage.
        private static readonly Regex DrawBehindAHandCount = Rx(
            @"choose target opponent who has at least \w+ more cards in hand than you do as you activate this ability\. "
            + @"draw (?:a|one) card\b");

        private static readonly Regex GuessedDrawOfTheOpponentsHand = Rx(
            @"choose a number greater than 0 and a color\. target opponent reveals their hand\. "
            + @"if that opponent reveals exactly the chosen number of cards of the chosen color, you draw (?:a|one) card");

        private static readonly Regex OpponentsTopUntilAHistoricOne = Rx(
            @"\btarget opponent reveals cards from the top of their library until they reveal an? [\w ]{0,30}card\. "
            + @"you put that card onto the battlefield under your control");

        private static readonly Regex PermanentsOffTheTopEveryUpkeep = Rx(
            @"\bexile the top \w+ cards of your library\. put all permanent cards exiled this way onto the battlefield"
            + @"|^at the beginning of each player's upkeep, that player reveals the top card of their library\. "
            + @"if it's an artifact, creature, enchantment, or land card, the player may put it onto the battlefield",
            RegexOptions.Multiline);

        private static readonly Regex RevealsAsManyAsThePowerForOne = Rx(
            @"\breveal a number of cards from the top of your library equal to [^.\n]{0,60}\. put one into your hand and exile the rest");

        private static readonly Regex UpkeepExileThreeAndKeepOne = Rx(
            @"^at the beginning of your upkeep, exile the top \w+ cards of your library\.[^\n]{0,300}"
            + @"\byou put a card from among them that wasn't cast this way into your hand",
            RegexOptions.Multiline);

        private static readonly Regex TheirCardAtRandomCastFree = Rx(
            @"\btarget opponent reveals a card at random from their hand\. if it's an? [\w ]{0,40}card, exile it\. "
            + @"you may cast it without paying its mana cost");

        private static readonly Regex LandSearchedIntoTheHandAgain = Rx(
            @"^whenever [^\n,]{1,40} (?:deals (?:combat )?damage to (?:a player|an opponent)|attacks(?: while saddled)?), "
            + @"(?:you may )?search your library for "
            + @"an? (?:basic )?(?:land|forest|plains|island|swamp|mountain) card, reveal (?:it|that card), put it into your hand"
            + @"|^[^\n:]{1,70}:\s*search your library for a land card, reveal it, put it into your hand",
            RegexOptions.Multiline);

        private static readonly Regex DigWhenYourCreatureDies = Rx(
            @"^whenever (?:another |a )?(?:nontoken )?creature you control dies, (?:you may pay \{1\}\. if you do, )?"
            + @"reveal cards from the top of your library until you reveal a creature card\. "
            + @"(?:put that card into your hand and the rest into your graveyard"
            + @"|if its mana value is less than or equal to the number of lands you control, put it onto the battlefield\. "
            + @"otherwise, put it into your hand)",
            RegexOptions.Multiline);

        // Read 2026-12-12, once (a spell, a cost or a standing line), or on a
        // trigger the card cannot lose:
        //  - Diviner's Lockbox ("CA a entrambe", OVERTURNING "No CA, è
        //    difficoltà" of 2026-10-23): "Choose a card name, then reveal the top
        //    card … If that card has the chosen name, sacrifice this artifact and
        //    draw three cards" is a draw that counts, minus the card itself. The
        //    broad "choose a card name" is NOT this tag: 2 tagged to 14 untagged
        //    among the reviewed (The Clone Saga's creature that has to connect
        //    stays out through ADrawYouCannotCount), so only the Lockbox's wording
        //    is read;
        //  - Mathemagics' "Target player draws 2ˣ cards": the superscript X was
        //    not a number the draw patterns knew (1 of 1);
        //  - Memory Jar's "each player exiles all cards from their hand face down
        //    and draws seven cards" (1 of 1), its end-step discard being the
        //    hand it takes back (see NotAnAttackOnAHand: no Discard);
        //  - Guided Passage's "Reveal the cards in your library. An opponent
        //    chooses from among them a creature card, a land card, and a
        //    noncreature, nonland card. You put the chosen cards into your hand"
        //    (three cards for one; the bare "put the chosen cards into your hand"
        //    stays unread, rejected 2026-11-13);
        //  - Trade Secrets' "Target opponent draws two cards, then you draw up to
        //    four cards": only YOUR part counts (2026-11-07), and "up to four"
        //    is not a number YouDraw reads;
        //  - Synapse Sliver's "Whenever a Sliver deals combat damage to a player,
        //    its controller may draw a card": the Sliver's controller is you,
        //    not the opponent TheirDraw takes "its controller" for;
        //  - Sprouting Vines' basic land searched out with storm, one for every
        //    spell cast before it (the storm of Galvanic Relay, 2026-11-07);
        //  - Yawgmoth's Agenda's static "You may play lands and cast spells from
        //    your graveyard" (the stream out of the graveyard of 2026-11-07), where
        //    Wrenn and Realmbreaker's emblem and Walk-In Closet's lands only say
        //    "permanent spells" and "lands": the line is anchored to its start;
        //  - Killian's Confidence: a spell that draws and comes back to the hand
        //    from the graveyard by itself, a cantrip every time. The wider
        //    "return this card from your graveyard to your hand" is NOT a rule: 4
        //    of 50 reviewed cards that say it are tagged. Its pump is B2's rider
        //    (ruled 2026-12-13): CardAdvantage alone.
        private static readonly Regex DivinersLockboxGuess = Rx(
            @"choose a card name, then reveal the top card of your library\. "
            + @"if that card has the chosen name, sacrifice this artifact and draw three cards");

        private static readonly Regex DrawsTwoToTheX = Rx(@"\bdraws 2ˣ cards");

        private static readonly Regex ExilesTheHandAndDrawsSeven = Rx(
            @"\bexiles all cards from their hand face down and draws seven cards");

        private static readonly Regex RevealsTheLibraryAnOpponentChooses = Rx(
            @"\breveal the cards in your library\. an opponent chooses from among them a creature card, a land card, "
            + @"and a noncreature, nonland card\. you put the chosen cards into your hand");

        private static readonly Regex TheyDrawTwoYouDrawUpToFour = Rx(
            @"\btarget opponent draws two cards, then you draw up to four cards");

        private static readonly Regex SliverDamageDraw = Rx(
            @"^whenever a sliver deals combat damage to a player, its controller may draw a card",
            RegexOptions.Multiline);

        private static readonly Regex StormSearchesALandIntoTheHand = Rx(
            @"\bsearch your library for a basic land card, reveal (?:it|that card), put it into your hand, then shuffle\.\nstorm\b");

        private static readonly Regex PlayLandsAndCastSpellsFromTheGraveyard = Rx(
            @"^you may play lands and cast spells from your graveyard\.", RegexOptions.Multiline);

        private static readonly Regex CantripThatReturnsToTheHand = Rx(
            @"\. draw (?:a|one) card\.\n[^\n]*return this card from your graveyard to your hand");

        private static bool MatchesTheDecember12Readings(string text) =>
            Abilities(text).Any(a =>
                (DrawBehindAHandCount.IsMatch(a) || GuessedDrawOfTheOpponentsHand.IsMatch(a)
                    || OpponentsTopUntilAHistoricOne.IsMatch(a) || PermanentsOffTheTopEveryUpkeep.IsMatch(a)
                    || RevealsAsManyAsThePowerForOne.IsMatch(a) || UpkeepExileThreeAndKeepOne.IsMatch(a)
                    || TheirCardAtRandomCastFree.IsMatch(a) || LandSearchedIntoTheHandAgain.IsMatch(a)
                    || DigWhenYourCreatureDies.IsMatch(a))
                && RepeatsWithoutPayingACard(a))
            || DivinersLockboxGuess.IsMatch(text) || DrawsTwoToTheX.IsMatch(text)
            || ExilesTheHandAndDrawsSeven.IsMatch(text) || RevealsTheLibraryAnOpponentChooses.IsMatch(text)
            || TheyDrawTwoYouDrawUpToFour.IsMatch(text) || SliverDamageDraw.IsMatch(text)
            || StormSearchesALandIntoTheHand.IsMatch(text) || PlayLandsAndCastSpellsFromTheGraveyard.IsMatch(text)
            || CantripThatReturnsToTheHand.IsMatch(text);

        // Readings of rules already written in CardAdvantage.md that no
        // wording reached:
        //  - the impulse on an ability that repeats (Ark of Hunger's "{T}: Mill
        //    a card. You may play that card this turn"); Tablet of Discovery
        //    says it once, as it enters, and stays out;
        private static readonly Regex MillsOneToPlay = Rx(@"\bmill a card\. you may play that card this turn");

        //  - a copy of an exiled card cast again and again (Isochron Scepter,
        //    Zethi, Arcane Blademaster's attack), the impulse cast free; a
        //    spell's window of one turn is not asked (Surge to Victory);
        private static readonly Regex CastsACopyOfTheExiledCard = Rx(
            @"\bcopy (?:the|each) exiled card[^.\n]{0,40}\. (?:if you do, )?you may cast the cop(?:y|ies)");

        //  - the guessed draw in Liar's Pendulum's words (2026-12-12);
        private static readonly Regex OpponentGuessesWhatIsInYourHand = Rx(
            @"\btarget opponent guesses whether a card with that name is in your hand\.[^\n]{0,80}\bdraw a card");

        //  - a draw of two or more out of the graveyard: the card spent itself
        //    already and costs nothing more there (Seasoned Cryomancer); a draw
        //    of one is the card back and no gain;
        private static readonly Regex DrawsSeveralExilingItselfFromTheGraveyard = Rx(
            @"^[^\n:]{0,40}exile this card from your graveyard: draw (?:two|three|four) cards\.?$", RegexOptions.Multiline);

        //  - every card of a card type kept out of a mill (Glamdring, Foe-hammer's
        //    Adventure), the reveal of 2026-11-28; a tribe and lands stay out;
        private static readonly Regex KeepsEveryCardOfATypeFromAMill = Rx(
            @"\bmill \w+ cards, then put all (?!land cards)([\w ,]{0,40}) cards from among them into your hand");

        //  - a creature card milled and put onto the battlefield by the card
        //    that mills, on a trigger that comes back: the permanents off the
        //    top (Colossal Grave-Reaver), the opponent's top included, ruled
        //    2026-12-20 (Captain N'ghathrod, The Weaver King). Taking what other
        //    cards milled stays Reanimate (The Master, Transcendent's "milled
        //    this turn", which these words do not say).
        private static readonly Regex MilledCardOntoTheBattlefield = Rx(
            @"\bcreature cards? (?:are put into your graveyard from your library, put one of them onto the battlefield"
            + @"|(?:in an opponent's|from that player's) graveyard that was put there from their library this turn"
            + @"(?:\. put it)? onto the battlefield)");

        private static bool MatchesTheDecember20Readings(Card card, string text)
        {
            bool aSpell = card.MacroType == MacroType.Spell;

            return Abilities(text).Any(a => MillsOneToPlay.IsMatch(a) && RepeatsWithoutPayingACard(a))
                || (!aSpell && Abilities(text).Concat(GrantedAbilities(text))
                    .Any(a => CastsACopyOfTheExiledCard.IsMatch(a) && RepeatsWithoutPayingACard(a)))
                || Abilities(text).Any(a => OpponentGuessesWhatIsInYourHand.IsMatch(a) && RepeatsWithoutPayingACard(a))
                || DrawsSeveralExilingItselfFromTheGraveyard.IsMatch(text)
                || (KeepsEveryCardOfATypeFromAMill.Match(text) is { Success: true } kept
                    && !TribalCard.IsMatch(kept.Value))
                || MilledCardOntoTheBattlefield.IsMatch(text);
        }
    }
}
