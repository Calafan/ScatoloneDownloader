using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Mill"/>. The rulings are in
    /// docs/ontology/Mill.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // A mill made ONCE has to take three cards or more, ruled 2026-11-12;
        // repeated, one card is enough. Blanked line by line and asked again.
        // See AFewMilledOnce. What a token the card makes mills is the token's,
        // not the card's (TokenMills, 2026-12-13).
        private static bool IsMill(string text)
        {
            string ownLastingMills = WithoutAFewMilledOnce(TokenMills.Replace(text, " "));

            return MillPatterns.Any(p => p.IsMatch(text)) && MillPatterns.Any(p => p.IsMatch(ownLastingMills));
        }

        /// <summary>The player who reveals their top KEEPS part of it: the
        /// revealed permanents onto their own battlefield (Over the Top, Guild
        /// Feud, Pyxis of Pandemonium). Ruled 2026-11-10 "Fuori" for Mill. A
        /// card put "under your control" is yours, not theirs (Curse of
        /// Unbinding, Telemin Performance). The other half of that ruling, the named card
        /// into their hand (Petra Sphinx, Vexing Arcanix), needs no branch here:
        /// "Target player chooses a card name, then reveals" puts the player too
        /// far from the verb for the Mill rule to read it. Tried as a branch on
        /// 2026-11-10 and removed: no card in the store moved without it.</summary>
        private const string KeepsPartOfTheReveal =
            @"\b(?:may )?puts? (?:a|an|all|any number of) [\w ]{0,40}?(?:(?:from )?among them|revealed this way) onto the battlefield(?! under your control)";

        /// <summary>The exiled cards nobody played go back to their library
        /// (Lieutenant Nyota Uhura: "Then that player puts the rest on the bottom
        /// of their library"), so they are not lost. Read 2026-11-28;
        /// the one card the rule after it reaches that says so. The other
        /// wordings (Gríma's "the exiled cards that weren't cast", Wand of
        /// Wonder's "shuffles the rest into") are on reveals until a card, which
        /// that rule does not read.</summary>
        private const string TheRestBackInTheirLibrary =
            @"\bputs? the rest on the bottom of their library";

        private static readonly Regex[] MillPatterns =
        [
            // The run in between may not say "YOU": Sivriss, Nightmare Speaker's
            // "for each opponent, you mill a card, then return that card from your
            // graveyard" fills your own graveyard, which is not this tag
            // (Mill.md: "a bare 'mill three cards' fills your own graveyard"; hand
            // CardAdvantage, Burn, Sacrifice and Regrowth, no Mill). Counted broad,
            // "<a player>, ... you mill": 1 reviewed card, untagged, and no
            // unreviewed one; the 25 reviewed cards that say "you mill" at all carry
            // no Mill.
            Rx(OtherPlayer + @"(?:(?!\byou\b)[\w ,]){0,40}mills?\b"),
            // The player just hit, called "they", ruled 2026-12-23 (The Weaver
            // King, Rex, Cyber-Hound).
            Rx(@"\bcombat damage to a player, they mill\b"),
            // EVERY player's permanent untapping mills its controller, ruled by
            // hand 2026-12-10 (Mesmeric Orb, Mill, read 2026-12-12; 1 of 1
            // reviewed, the one card worded so): the trigger fires for the
            // opponents' permanents as for yours, and is repeated, so the
            // "once" blanking below leaves it alone.
            Rx(@"\bwhenever a permanent becomes untapped, that permanent's controller mills a card"),
            // The BOTTOM of their library is the same attack as the top, ruled
            // 2026-11-10 ("Cellar Door è in effetti macina": "Target player puts
            // the bottom card of their library into their graveyard", the one
            // card that says it, unreviewed; 0 reviewed).
            // Read with the victim in front of the verb, which is how Millstone
            // and most pre-2021 mill was written; 3 store cards still say it
            // (Cellar Door, Eye Collector, Aether Syphon). The verb-first form,
            // "put the top N cards of target player's library into", was removed
            // 2026-11-24: it matched 0 of 32580 store cards.
            Rx(OtherPlayer + @"[\w ,]{0,30}puts? the (?:top|bottom) [\w ]{0,30}library into"),
            // The top of their library EXILED is the same attack, read
            // 2026-10-15 from the three reviewed cards that say it and nothing
            // more (Ulamog, the Defiler; Ashiok, Wicked Manipulator's -7;
            // Malboro). Not when a card is PLAYED, cast or put under your
            // control anywhere on that line or the next — that is CardAdvantage
            // at most, and the twelve reviewed cards with this subject that say
            // so carry no Mill (Outrageous Robbery, Bloodsoaked Insight,
            // Crabomination, Gríma, Ian Malcolm; Ensnared by the Mara, whose
            // OTHER villainous branch casts; measured 2026-11-10) — unless it is
            // the card itself cast face down (Raven Guild Master's megamorph
            // reminder). Three cards or more that YOU may play are Mill again
            // since 2026-11-28, the rule after this one.
            // EACH PLAYER exiling counts as each player milling does, by the
            // definition of 2026-11-10 ("each player" 13 of 13 for "mills"): the
            // five reviewed cards that say it (Memory Vessel, Triple Triad,
            // Rocco, Etali, Plargg and Nassari) all play the cards, so the veto
            // keeps them out, as it did when "each player" was left off for them.
            // A TOKEN's quoted ability counted from 2026-11-10 ("Conta, come
            // Burn", Ashiok, Nightmare Muse, the one card). OVERTURNED 2026-12-13
            // (Mill.md, Tokens: what a token does is the token's, as for Burn and
            // Steal): the quote is blanked before MillPatterns is asked, see
            // TokenMills.
            // Nor when the players keep part of what they exiled, the rule below
            // (Pyxis of Pandemonium's permanents, unreviewed).
            // Nor when the exile only FEEDS another effect, ruled 2026-12-12 ("lasciare
            // senza Mill", overturning "each player exiles the top" as
            // Mill): Timesifter's "each player exiles the top card of their
            // library. The player who exiled the card with the greatest mana value
            // takes an extra turn" is a comparison, not an attack on a library
            // (untagged by hand, 0 of 1 reviewed; "each player exiles the top card"
            // 0 of 3 reviewed tagged, the other two play the cards).
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?(?:\b(?:(?:may|can) (?:cast|play)(?! this card\b)|(?:cast|play)s? (?:it|them|that card|those cards)|under your control)\b|"
                + @"\bthe player who exiled the card with the greatest mana value\b|"
                + KeepsPartOfTheReveal + @"))"
                + @"[^\n]*?\b(?:target (?:player|opponent)|each opponent|an opponent|that player|defending player|each player|its controller)"
                // "Exiles CARDS FROM the top of their library until they exile a
                // land card" is the same attack in the other order (Umbris, Fear
                // Manifest, Mill by hand, read 2026-11-06). Counted broad,
                // "<a player> ... exiles cards from the top of their library": 1
                // reviewed card tagged and 5 untagged, and all 5 carry the cast
                // above (Bismuth Mindrender, Gríma, Wand of Wonder, Strago and
                // Relm: Steal then, CardAdvantage since 2026-11-08; Transforming
                // Flourish: "they may cast"), so the
                // veto already keeps them out; 11 unreviewed, 1 of them proposed.
                + @"[\w ,]{0,40}exiles? (?:the top [\w ]{0,30}|cards from the top )of their library",
                RegexOptions.Multiline),
            // …unless THREE cards or more are exiled and YOU may play them, ruled
            // 2026-11-28 "Mill quando sono più carte" (Dragon's Smile, Mill by
            // hand) and "Da 3": the cards you do not play stay exiled, lost as the
            // rest of Thief of Sanity's top is. A count, not a card found: the top
            // three or more, X, "that many", "a number of". One card stays
            // CardAdvantage alone (The Madcap Jester), and so do two (Fallen
            // Shinobi; Sifa Grent and Maralen, unreviewed), and a reveal until a
            // nonland card, which plays the one card it finds (The Caretaker,
            // CardAdvantage alone). Read with it: lands only
            // (Cosima, Oblivion Sower) and one chosen out of several (Ensign Pavel
            // Chekov, You Find Some Prisoners, Lord of the Void), the rest lost all
            // the same; and the verb in front, "exile the top X cards of target
            // opponent's library" (Gix, Kotis, Korvold and the Noble Thief), which
            // the rule above has never read. "You" after the exile keeps out the
            // players who play their own (Memory Vessel's "players may play",
            // Expedited Inheritance, Knowledge Pool) and a villainous branch that
            // exiles four and plays none (Ensnared by the Mara, whose cast comes
            // first). Not when the rest go back to their library (Lieutenant Nyota
            // Uhura). The verb in front with NO play follows, the rule after this.
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?" + TheRestBackInTheirLibrary + @")"
                + @"[^\n]*?\bexiles? (?:the top (?:three|four|five|six|seven|eight|nine|ten|x) cards|that many cards from the top)"
                + @" of (?:their|that player's|target opponent's) library"
                + @"[^\n]*?(?:\n[^\n]*?)?\b(?:you may (?:look at and )?(?:play|cast)|under your control)\b",
                RegexOptions.Multiline),
            // …and THREE cards or more exiled with the verb in front and NOTHING
            // played, "exile the top three cards of target opponent's library"
            // (Grimoire Thief, Mindreaver, Jester's Scepter): Mill by the
            // definition, "exiled when the card plays none of them" (Mill.md, Exiled
            // tops), read 2026-12-14 with the rule above, which only reaches the
            // ones that play. Counted broad, "exile the top <3 or more> cards of
            // target player's/opponent's library": 4 reviewed cards, all Mill by
            // hand (Gix, Laughing Jasper Flint, You Find Some Prisoners, Korvold),
            // 0 untagged; 6 unreviewed, 3 of them already proposed through the
            // rule above (Ashiok, Nightmare Weaver, Inside Information, Lord of the
            // Void) and the other 3 gain the tag. Wider, "exile the top N cards of
            // target player's library" of any N is NOT here: the 24 reviewed cards
            // that say it with N below three carry no Mill (Ragavan, Mindleecher,
            // Predators' Hour: CardAdvantage), and the count is a ruling of its own.
            // Not when the rest go back.
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?" + TheRestBackInTheirLibrary + @")"
                + @"[^\n]*?\bexile the top (?:three|four|five|six|seven|eight|nine|ten|x) cards of target (?:player|opponent)'s library",
                RegexOptions.Multiline),
            // A library SEARCHED and the cards EXILED, three or more at a time:
            // "search target player's library for up to seven cards and exile them"
            // (Denying Wind, Mill by hand), ruled 2026-12-13 "Mill da 3 carte
            // cercate", reversing the Exiled tops line that the cards you do not play
            // are lost only when YOU may play some. Read with the count of the
            // rule above, and "X" as the definition counts an amount not fixed
            // (Neverending Torment, Nightmare Incursion, unreviewed). One card
            // stays out (Rootwater Thief; Extract, Bitter Ordeal, Praetor's Grasp,
            // Grinning Totem, Thada Adel), and so does a library searched into
            // the GRAVEYARD, not asked (Quiet Speculation, Life's Finale).
            // Counted broad, "search target player's/opponent's library for
            // <3 or more> cards ... exile them": 2 reviewed, Denying Wind tagged
            // and Jester's Cap not (3 cards, reviewed 09-05, handed back);
            // 3 unreviewed gain the tag (Supreme Inquisitor, Earwig Squad,
            // Sadistic Sacrament) and 2 more through X.
            Rx(@"\bsearch target (?:player|opponent)'s library for (?:up to )?(?:three|four|five|six|seven|eight|nine|ten|x|\d+) cards"
                + @"[^.\n]*?(?:,|\band) exile (?:them|those cards)"),
            // ANOTHER player's top REVEALED or LOOKED AT, and cards from it put
            // into THEIR graveyard: the definition of 2026-11-10 read on the
            // reveal and look-at wordings, which no rule above can read.
            // - Reveal until, the card taken by YOU and the rest into their
            //   graveyard: ruled 2026-11-06, "Sì, entrambe Mill" (Curse of
            //   Unbinding; Sméagol, Helpful Guide), the two reviewed cards.
            // - Reveal until, ALL the revealed cards into their graveyard (Mind
            //   Funeral, Mind Grind, Balustrade Spy, Mirko Vosk, Trepanation
            //   Blade, Destroy the Evidence's "its controller"), or all but the
            //   card you take (Telemin Performance's "all noncreature cards"):
            //   read 2026-11-10 with the definition, 0 reviewed cards say it.
            // - A top LOOKED AT or revealed and the cards for the graveyard
            //   CHOSEN by you: ruled 2026-11-10 "Mill" (Cruel Fate, Eye Spy,
            //   Wand of Denial named; Wu Spy, Dimir Charm, Thief of Sanity,
            //   Bamboozle, Balshan Beguiler follow, unreviewed). A card chosen out
            //   of their top is still a card they lose, as Ray of Erasure's blind
            //   one is.
            // Not when the player KEEPS part of the reveal, into their hand or
            // onto their battlefield: ruled 2026-11-10 "Fuori", 0 of 3
            // reviewed (Over the Top, Petra Sphinx, Vexing Arcanix; Guild Feud,
            // unreviewed, follows): the card hands them something, so it is no
            // attack on their library. The card taken "under your control" is
            // not theirs (Curse of Unbinding). And not your own library: Oath of
            // Druids' first player and Mirror-Mad Phantasm's "that library" are
            // not reached, nor Hermit Druid's "your graveyard".
            Rx(@"^(?![^\n]*" + KeepsPartOfTheReveal + @")[^\n]*?"
                + @"(?:\b(?:target player|target opponent|each opponent|an opponent|that player|defending player|each player|its controller)"
                + @"[^.\n]{0,20}\breveals?|\blook at) [\w ]{0,30}?\btop\b[\w ]{0,30}?\bof (?:their|(?:target|each|that) (?:player|opponent)'s) library"
                + @"[^\n]*?\binto (?:their|that player's|their owners'?) graveyards?",
                RegexOptions.Multiline),
            // RAD COUNTERS mill whoever gets them, one card each at the start of
            // their main phase — 13 of 13 reviewed cards that hand them to a
            // player carry this tag, "each player" included (Nuclear Fallout,
            // Vault 12), read 2026-10-15. Not the ones YOU get (Contaminated
            // Drink, Mariposa Military Base, Strong, Tato Farmer).
            Rx(@"(?<!\byou (?:may )?)\bgets? [\w ]{0,25}\brad counters?|\bgive each (?:player|opponent) [\w ]{0,10}\brad counters?"),
        ];

        // RULED 2026-11-12 ("Almeno 3 o ripetuto"): a mill made ONCE has to take
        // at least three cards; one or two once is a rider beside what the card
        // is for, as a single scry is for Filter. A REPEATED one counts from one
        // card (Millstone, Reef Pirates), and so does an amount that is not fixed
        // (X, "that many", "equal to", half their library), which this does not
        // blank. Repeated = the line reads as RepeatableWording (whenever, at the
        // beginning of, an activation or loyalty cost), a saga chapter that comes
        // more than once ("I, II —", Death in Heaven), or rad counters (their own
        // pattern, never blanked). Read one by one on the 121 reviewed Mill cards
        // that day: 15 take one or two cards once and lose the tag (Ray of
        // Erasure, Foreshadow, Eye Spy, Cruel Fate, Gnawing Vermin, Watcher of the
        // Wayside, Path of the Schemer…), 14 take three once and keep it
        // (Drownyard Amalgam, Reito Sentinel, Deal Gone Bad…). Not blanked: "for
        // each" before the mill, a count (Sanity Grinding's "for each blue mana
        // symbol…, target opponent mills a card"); and an activation the card
        // GRANTS in quotes, repeated though the line does not start with its cost
        // (Stern Mentor's soulbond "{T}: Target player mills two cards"). The
        // pre-2021 "puts the top two cards of their library into" was tried: on a
        // line that is not repeated it is on no card in the store (Millstone's is
        // an activation), so it is not here.
        private static readonly Regex AFewMilledOnce = Rx(
            @"(?<!\bfor each\b[^.\n]*)" + OtherPlayer + @"(?:(?!\byou\b)[\w ,]){0,40}\bmills? (?:a|one|two) cards?\b"
            + @"|\blook at the top [\w ]{0,20}of (?:their|(?:target|each|that) (?:player|opponent)'s) library\.[^\n]*?"
            + @"\bput (?:that card|it|one of (?:them|those cards)) into (?:their|that player's) graveyard"
            + @"|\blook at the top (?:two|three) cards of (?:their|(?:target|each|that) (?:player|opponent)'s) library\.[^\n]*?"
            + @"\bput one back and the rest into (?:their|that player's) graveyard");

        // What a TOKEN the card makes does afterwards is the token's, as for Burn
        // (DamageFromSomethingItMade) and Steal (TokenSteals); ruled 2026-12-13
        // (Mill.md, Tokens). The quote is blanked and the card asked again, so a
        // card that also mills on a line of its own keeps the tag. Counted broad,
        // "token with "<ability>"": the one card whose quote mills is Ashiok,
        // Nightmare Muse (Mill by hand, which the 2026-12-13 ruling takes off);
        // 0 other cards in the store move.
        private static readonly Regex TokenMills = Rx(@"\btokens? with (?:[\w ,]{0,40} and )?""[^""\n]*""");

        private static readonly Regex GrantedActivation = Rx(@"""[^""\n:]{1,40}:");

        // A chapter that names several numbers comes again (SeveralChapters).
        private static string WithoutAFewMilledOnce(string text) =>
            string.Join('\n', text.Split('\n').Select(line =>
                RepeatableWording.IsMatch(line) || SeveralChapters.IsMatch(line) || GrantedActivation.IsMatch(line)
                    ? line
                    : AFewMilledOnce.Replace(line, " ")));
    }
}
