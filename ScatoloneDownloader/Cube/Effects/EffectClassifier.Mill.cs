using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Mill"/>: another player loses cards
    /// off their library to your card. What counts and what does not, with the cards that
    /// settled it, is in docs/ontology/Mill.md; the comments here say only how each rule
    /// reads the text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked twice: on the card as printed, and again without the mills that do not
        // earn the tag, so a card that also mills on another line keeps it.
        private static bool IsMill(string text)
        {
            string ownLastingMills = WithoutAFewMilledOnce(TokenMills.Replace(text, " "));

            return MillPatterns.Any(p => p.IsMatch(text)) && MillPatterns.Any(p => p.IsMatch(ownLastingMills));
        }

        // The player puts part of their own reveal onto their battlefield (Over the Top).
        // "Under your control" is excluded: that card is yours, so they lost it. A named card
        // that goes to their hand (Petra Sphinx) needs no branch, no rule below reaches it.
        private const string KeepsPartOfTheReveal =
            @"\b(?:may )?puts? (?:a|an|all|any number of) [\w ]{0,40}?(?:(?:from )?among them|revealed this way) onto the battlefield(?! under your control)";

        // The exiled cards nobody played go back, so they are not lost (Lieutenant Nyota Uhura).
        private const string TheRestBackInTheirLibrary =
            @"\bputs? the rest on the bottom of their library";

        private const string LooksAtTheirTopAndExilesSome =
            @"\blook at the top [\w ]{0,20}of (?:their|(?:target|each|that) (?:player|opponent)'s) library(?:, then|\.)"
            + @" exile (?:one|two) of (?:them|those cards)";

        private static readonly Regex[] MillPatterns =
        [
            // "Target player mills". The run in between may not say "you": "for each opponent,
            // you mill a card" fills your own graveyard (Sivriss, Nightmare Speaker).
            Rx(OtherPlayer + @"(?:(?!\byou\b)[\w ,]){0,40}mills?\b"),
            // The player just hit, called "they" (The Weaver King).
            Rx(@"\bcombat damage to a player, they mill\b"),
            // A trigger that reaches every player's permanents (Mesmeric Orb).
            Rx(@"\bwhenever a permanent becomes untapped, that permanent's controller mills a card"),
            // The wording older than "mills", top or bottom of the library (Cellar Door). Only
            // with the player before the verb: no card of the store has the verb first.
            Rx(OtherPlayer + @"[\w ,]{0,30}puts? the (?:top|bottom) [\w ]{0,30}library into"),
            // The top of their library exiled (Ulamog, the Defiler), "cards from the top until
            // they exile a land card" included (Umbris). Not when, on that line or the next:
            // - a card is played, cast or taken, which is CardAdvantage at most. "Cast this card"
            //   is let through, it is the reminder of megamorph (Raven Guild Master);
            // - the exile only feeds a comparison (Timesifter);
            // - the players keep part of it (Pyxis of Pandemonium).
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?(?:\b(?:(?:may|can) (?:cast|play)(?! this card\b)|(?:cast|play)s? (?:it|them|that card|those cards)|under your control)\b|"
                + @"\bthe player who exiled the card with the greatest mana value\b|"
                + KeepsPartOfTheReveal + @"))"
                + @"[^\n]*?\b(?:target (?:player|opponent)|each opponent|an opponent|that player|defending player|each player|its controller)"
                + @"[\w ,]{0,40}exiles? (?:the top [\w ]{0,30}|cards from the top )of their library",
                RegexOptions.Multiline),
            // …unless three cards or more are exiled and YOU may play some: the rest is lost all
            // the same (Dragon's Smile). "You" has to come after the exile, which keeps out the
            // players who play their own cards (Memory Vessel).
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?" + TheRestBackInTheirLibrary + @")"
                + @"[^\n]*?\bexiles? (?:the top (?:three|four|five|six|seven|eight|nine|ten|x) cards|that many cards from the top)"
                + @" of (?:their|that player's|target opponent's) library"
                + @"[^\n]*?(?:\n[^\n]*?)?\b(?:you may (?:look at and )?(?:play|cast)|under your control)\b",
                RegexOptions.Multiline),
            // The same count with the verb in front and nothing played (Grimoire Thief). With one
            // or two cards this wording is CardAdvantage (Ragavan).
            Rx(@"^(?![^\n]*(?:\n[^\n]*)?" + TheRestBackInTheirLibrary + @")"
                + @"[^\n]*?\bexile the top (?:three|four|five|six|seven|eight|nine|ten|x) cards of target (?:player|opponent)'s library",
                RegexOptions.Multiline),
            // The whole library but its last cards (Nicol Bolas, the Arisen).
            Rx(@"\bexiles? all but the bottom (?:\w+ )?cards? of (?:target (?:player|opponent)'s|each opponent's|their) library"),
            // The whole library (Jace, the Mind Sculptor).
            Rx(@"\bexiles? all (?:the )?cards from (?:target (?:player|opponent)'s|each opponent's) library"),
            // Three cards or more searched out of their library and exiled (Denying Wind).
            Rx(@"\bsearch target (?:player|opponent)'s library for (?:up to )?(?:three|four|five|six|seven|eight|nine|ten|x|\d+) cards"
                + @"[^.\n]*?(?:,|\band) exile (?:them|those cards)"),
            // Their top revealed or looked at, and cards from it put into THEIR graveyard:
            // - revealed until some card, that one taken by you or not (Mind Funeral);
            // - looked at, the cards for the graveyard chosen by you (Wand of Denial).
            // "Their" graveyard keeps out your own library (Hermit Druid).
            Rx(@"^(?![^\n]*" + KeepsPartOfTheReveal + @")[^\n]*?"
                + @"(?:\b(?:target player|target opponent|each opponent|an opponent|that player|defending player|each player|its controller)"
                + @"[^.\n]{0,20}\breveals?|\blook at) [\w ]{0,30}?\btop\b[\w ]{0,30}?\bof (?:their|(?:target|each|that) (?:player|opponent)'s) library"
                + @"[^\n]*?\binto (?:their|that player's|their owners'?) graveyards?",
                RegexOptions.Multiline),
            // Their top looked at and part of it exiled (Thoughtpicker Witch).
            Rx(LooksAtTheirTopAndExilesSome),
            // Rad counters mill the player who gets them, unless that is you.
            Rx(@"(?<!\byou (?:may )?)\bgets? [\w ]{0,25}\brad counters?|\bgive each (?:player|opponent) [\w ]{0,10}\brad counters?"),
        ];

        // One or two cards, milled, or put into the graveyard or exiled from a look at the top. "For each"
        // before the mill makes it an amount that is not fixed, which counts (Sanity Grinding).
        private static readonly Regex AFewMilledOnce = Rx(
            @"(?<!\bfor each\b[^.\n]*)" + OtherPlayer + @"(?:(?!\byou\b)[\w ,]){0,40}\bmills? (?:a|one|two) cards?\b"
            + @"|\blook at the top [\w ]{0,20}of (?:their|(?:target|each|that) (?:player|opponent)'s) library\.[^\n]*?"
            + @"\bput (?:that card|it|one of (?:them|those cards)) into (?:their|that player's) graveyard"
            + @"|\blook at the top (?:two|three) cards of (?:their|(?:target|each|that) (?:player|opponent)'s) library\.[^\n]*?"
            + @"\bput one back and the rest into (?:their|that player's) graveyard"
            + "|" + LooksAtTheirTopAndExilesSome);

        // The quoted ability of a token the card makes: what the token mills is the token's
        // (Ashiok, Nightmare Muse).
        private static readonly Regex TokenMills = Rx(@"\btokens? with (?:[\w ,]{0,40} and )?""[^""\n]*""");

        // An activation granted in quotes repeats, though its line does not start with the
        // cost (Stern Mentor).
        private static readonly Regex GrantedActivation = Rx(@"""[^""\n:]{1,40}:");

        // One or two cards milled once are a rider, so they are blanked; on a line that
        // repeats, one card is enough, and the line stays as it is.
        private static string WithoutAFewMilledOnce(string text) =>
            string.Join('\n', text.Split('\n').Select(line =>
                RepeatableWording.IsMatch(line) || SeveralChapters.IsMatch(line) || GrantedActivation.IsMatch(line)
                    ? line
                    : AFewMilledOnce.Replace(line, " ")));
    }
}
