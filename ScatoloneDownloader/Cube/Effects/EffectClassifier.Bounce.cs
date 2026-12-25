using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Bounce"/>. The rulings are in
    /// docs/ontology/Bounce.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsBounce(string text) =>
            BouncePatterns.Any(p => p.IsMatch(text))
            && BouncePatterns.Any(p => p.IsMatch(NotAnAnswerToHand.Replace(text, " ")));

        // An exile with TIME COUNTERS, "exile target creature and put two time
        // counters on it. If it doesn't have suspend, it gains suspend", is
        // Bounce and not Removal, ruled 2026-11-24 (Suspend, Bounce by hand): the
        // owner casts it again for free when the last counter comes off. Sinister
        // Concierge's "exile UP TO ONE target creature and put three time counters
        // on it" goes with it, ruled the same day ("Concierge Bounce", Removal by
        // hand since 2026-10-11); the two are the only cards worded so.
        // Blanked and the card asked again, so a card that does more keeps the tag.
        private static readonly Regex ExileWithTimeCounters = Rx(
            @"exile (?:up to one )?target (?:creature|nonland permanent) and put \w+ time counters on it");

        // Bounce has to say WHICH permanent goes back, because the bare
        // sentence is just as often the price the card pays: Ovinomancer's
        // "{T}, Return this creature to its owner's hand:" is a cost and
        // Fleeting Effigy's end-step return is a drawback. Requiring
        // "target" (or a mass "return each/all") took the tag from 74 wrong
        // out of 114 fired down to 8 wrong out of 56.
        //
        // The filler before "target" is what admits "return UP TO ONE OTHER
        // target nonland permanent"; the possessive alternation is what
        // admits the plural "to their owners' hands".
        //
        // A SPELL returned and nothing else is Counter instead (Reprieve,
        // Spellscorn Coven, 2026-10-13); "target spell OR nonland
        // permanent" keeps this for its permanent.
        //
        // Defined 2026-11-08 from Unsummon (docs/ontology/Bounce.md): a
        // NONLAND permanent that can be somebody else's leaves the
        // battlefield but stays its owner's, who has to play it again —
        // in hand, on or near the top of the library, or in an exile its
        // owner may play it from. Tempo, not removal. Read the same day:
        // the list may say "and/or" and "non-Spirit" (Sea God's Scorn,
        // Baral's Expertise, Repulsor Bots, Roaming Ghostlight).
        private static readonly Regex[] BouncePatterns =
        [
            Rx(@"return (?:[\w' ]{0,30})?target(?! spells?(?: you don't control)? to )[\w ,'/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"),
            // …but not LANDS alone: returning every Island is a mana base
            // set back, which the human tags LandDestruction and Wipe and not
            // this (Omen of Fire, 2026-09-28).
            // A hyphen and "+1/+1" may stand in the list, 2026-10-14
            // (Jin-Gitaxias's "all non-Phyrexian creatures", Wave Goodbye).
            // HALF of a player's creatures is a mass return like all of them,
            // ruled 2026-11-24 (Split the Party, Bounce by hand).
            Rx(@"return (?:each|all|every|half(?: of)?)(?! (?:lands|islands|plains|swamps|mountains|forests)\b)[\w ,'+/-]*to (?:its|their) owner(?:'s|s'|s)? hands?"
                // Hurkyl's Recall names the owner as the TARGET instead.
                + @"|return all [\w ]{0,30}target player owns to their hand"
                // The hand may come first (Noetic Scales, Engulf the Shore,
                // Profaner of the Dead), read 2026-12-08 with Wipe's ruling of 2026-12-06.
                + @"|return to (?:its owner's|their owners') hands? (?:each|all)(?: [\w-]+){0,2} (?:creature|permanent)s?\b"),
            // The owner's choice of TOP OR BOTTOM of the library is the
            // same tempo answer as a return to hand: 9 of 9 reviewed
            // cards that say it are tagged Bounce (Trip Up, Ice Magic,
            // Jailbreak Scheme), and none was read before 2026-09-25.
            // Widened 2026-09-29 for "THE OWNER OF TARGET nonland permanent
            // puts it on their choice" (Riverwalk Technique, Sudden Setback).
            // Read 2026-11-08: a longer list, "target spell, nonland
            // permanent, or card in a graveyard" (Endless Detour, Bounce
            // by hand), and "of UP TO ONE OTHER target" (Plan for All
            // Outcomes).
            Rx(@"owner (?:of (?:up to \w+ )?(?:other )?target [^.\n]{0,60})?puts it on their choice of the top or bottom of their library"
                // The same choice at a price, and several targets put on
                // top at once, read 2026-12-23 (Clash of Elements,
                // Rebuking Ceremony). Not lands alone, as above for the hand.
                + @"|\bits owner may put it on top of their library"
                + @"|\bput \w+ target (?!lands\b)[\w ,]{1,40} on top of their owners' libraries"),
            // …and the other library placements the hand tags carry on every
            // reviewed card (8 of 8), read the same day: ON TOP of its
            // owner's library (Time Ebb, Ether Well — "creature" must meet
            // "on top" directly, which is what keeps Civic Guildmage's
            // "target creature YOU CONTROL on top", a cost, out; a guard for
            // it was written and turned nothing red), and SECOND or THIRD
            // FROM THE TOP (Deem Inferior, Lost Days, Wan Shi Tong, Riptide
            // Gearhulk) — of a TARGET, because the God-Eternals, Borborygmos
            // and Fblthp and Braided Net put THEMSELVES there, and Lost Hours
            // a card from a hand.
            // Read 2026-11-08 under the definition: ANY nonland permanent
            // put on top, not a creature alone — "target artifact or
            // enchantment" (Disempower, untagged by hand on 09-08 and
            // corrected by name), "nonland permanent" (Set Adrift,
            // Vanishment), "permanent an opponent controls" (Metamorphose),
            // "creature or land" (Temporal Eddy), "up to one target tapped
            // creature" (Dovin's Dismissal). A land alone stays out
            // (Uproot, Rootrunner: LandDestruction), and so does a card
            // from a graveyard (Noxious Revival).
            // A few cards BENEATH the top is the same near-top placement,
            // ruled 2026-11-24 (Underdark Rift, Bounce by hand: "into its
            // owner's library just beneath the top X cards"); Quarry Colossus
            // and Unexpectedly Absent, unreviewed, come with it.
            Rx(@"put (?:up to \w+ )?target (?:[\w,]+ ){0,5}?(?:creature|permanent|artifact|enchantment|planeswalker)"
                + @"(?: or land)?(?: an opponent controls)? on top of its owner's library"
                // FOURTH joined 2026-10-14 (Lost to Legend).
                + @"|\btarget [^.\n]{0,60}\binto (?:their|its owner's) library (?:(?:second|third|fourth) from the top|just beneath the top)"),
            // Creatures the OPPONENTS chose, returned (Summon: Valefor).
            // Read 2026-12-14 under the 2026-12-13 ruling: a PERMANENT the
            // victim picks, a land allowed, is not this, the land being
            // their way out as for a choice edict (Teferi, Temporal
            // Pilgrim's -12, "Target opponent chooses a permanent they
            // control and returns it to its owner's hand", Bounce by hand
            // and proposed until then, 1 of 1 reviewed, no unreviewed card
            // words it so). So the two "chooses ... returns" wordings
            // below name a CREATURE only; "choose a player. They return a
            // permanent" moved no card (0 in the store), narrowed with it
            // so the two do not contradict. A "nonland permanent" kept in
            // them is not written: counted, "chooses a nonland permanent"
            // is 3 cards (1 reviewed, Consuming Tide), and none of them
            // says "they control and returns it"; Tide returns "all ...
            // not chosen", read by its own line.
            // Ruled 2026-11-24: the creature of a CHOSEN player, "Choose a
            // player. They return a creature they control" (Multiple Choice,
            // Bounce by hand); and the creature a punisher gives back
            // UNLESS its controller pays the price, "return that creature to
            // its owner's hand unless its controller has you draw a card"
            // (Decoy Gambit, Bounce by hand). The edict-bounce on whoever's
            // upkeep it is stays out (Sunken Hope, Umbilicus, both untagged
            // by hand). On EVERY player it is Curfew's, read
            // 2026-12-12 now that the hand tags it (Bounce and Protection,
            // reviewed 2026-12-06, 1 of 1 in the store): "Each player returns
            // a creature they control to its owner's hand". A PERMANENT so is
            // not this, a land being the way out (Words of Wind; 2026-12-13).
            // Read 2026-12-12: the edict that spares the OTHER of two targets,
            // "Their controller chooses and sacrifices one of them. Return the
            // other to its owner's hand" (Barrin's Spite, Removal and Bounce by
            // hand, 1 of 1 reviewed, the one card worded so): the one that is
            // returned is a target of the card, and the owner plays it again.
            Rx(@"return those (?:creatures|permanents) to their owners' hands"
                + @"|\bsacrifices one of them\. return the other to its owner's hand"
                + @"|\beach player returns a creature they control to its owner's hand"
                + @"|chooses an? [\w ]{0,20}creature they control and returns it to its owner's hand"
                + @"|choose a player\. they return an? [\w ]{0,20}creature they control to its owner's hand"
                + @"|return that (?:creature|permanent) to its owner's hand unless"),
            // A creature exiled with TIME COUNTERS and given suspend comes
            // back to its owner within turns, ruled 2026-11-24 (Suspend,
            // Bounce by hand, not Removal): "exile target creature and put two
            // time counters on it", and Sinister Concierge's "exile UP TO ONE
            // target creature and put three time counters" with it, ruled the
            // same day ("Concierge Bounce", Removal by hand until then). See
            // ExileWithTimeCounters.
            ExileWithTimeCounters,
            // Ruled 2026-09-29. AIRBEND aimed where an opponent's permanent
            // can be is this tag ("airbend sull'opponent è bounce"):
            // Airbending Lesson, Glider Staff, Aang, the Last Airbender,
            // Avatar's Wrath's "all other creatures". Airbending YOUR OWN is
            // Protection instead (Airbender's Reversal, Appa, Steadfast
            // Guardian, Monk Gyatso's "that creature"), and "to airbend a
            // creature" is only the reminder.
            Rx(@"(?<!\bto )\bairbend (?!that creature)(?:up to \w+ |any number of |all |another |each )?(?:other )?(?:target )?"
                + @"(?![^.\n]{0,50}\byou control)[^.\n]{0,40}?\b(?:creatures?|permanents?|spells?)\b"),
            // An Aura's creature returned, however it is paid for (Phantom
            // Wings, Sun Clasp — "bounce entrambe", 2026-09-29).
            // Read 2026-11-08: or put into its owner's library third from
            // the top (Shattered Ego).
            Rx(@"return enchanted creature to its owner's hand"
                + @"|put enchanted creature (?:on top of|into) its owner's library(?: (?:second|third|fourth) from the top)?"),
            // A permanent exiled until the card leaves or dies and then
            // returned to its owner's HAND is bounced, if late (Aurelia's
            // Vindicator, The Spot — ruled Bounce and Regrowth, 2026-09-29).
            Rx(@"exile (?:up to (?:\w+|x) )?(?:other )?target (?:nonland permanents?|creatures?)[\s\S]{0,250}"
                + @"return the exiled cards to their owners' hands"),
            // …and one its OWNER MAY PLAY for as long as it stays exiled is
            // the same card back in hand (Extraordinary Journey, Bounce by
            // hand, 2026-10-09). Read 2026-10-14. The other word order,
            // "For as long as that card remains exiled, its owner may play
            // it", on "up to one other target tapped creature or Vehicle"
            // (Prowl, Stoic Strategist, Bounce by hand), read 2026-10-27.
            // A nonland PERMANENT so, which its owner may play or CAST,
            // ruled 2026-11-08 under the RemovePermanent definition: Soul
            // Partition (RemovePermanent by hand, corrected by name) and
            // Aerial Extortionist (Bounce by hand), like airbend.
            // Ruled 2026-11-08: one its owner may play only UNTIL THE
            // END OF THEIR NEXT TURN is this too, played again at once
            // (Suspend Aggression, proposed RemovePermanent before).
            Rx(@"exile (?:up to (?:\w+|x) )?target [\w ]{0,30}creatures?\.[^.\n]{0,30}\bits owner may play it for as long as it remains exiled"
                + @"|exile (?:up to (?:\w+|x) )?(?:other )?target [\w ]{0,30}(?:creatures?(?: or vehicles?)?|permanents?)(?: and [^.\n]{0,40})?\. "
                + @"(?:for as long as that card remains exiled|for each of those cards), its owner may (?:play|cast) it"),
        ];

        // Three returns to hand that answer nobody, found 2026-09-29, each
        // untagged on every reviewed card: a permanent YOU CONTROL or own (0 of
        // 7 — Exosuit Savior, Stickytongue Sentinel, Essence Reliquary, the
        // Auras on Scarab of the Unseen's own permanent; saving it in response is
        // Protection's, Sunpearl Kirin), a LAND (0 of 5 — Active Volcano and
        // Flash Flood's "return target Island", which the human tags
        // RemovePermanent alone, as Omen of Fire's every Island), and a card
        // EXILED WITH the card coming back (Nyla), which is no permanent at all.
        // The "you control" must sit between the verb and the hand, so "return
        // target creature to its owner's hand, then return a land you control"
        // still bounces the first; and the clause must not ALSO name one of
        // theirs ("target permanent you control and target permanent you DON'T
        // control" — Aether Tradewinds) nor be about the AURAS you own on it
        // (Word of Undoing). Measured over the broad reading: 3 of 31 reviewed
        // cards that return your own permanent are tagged, and those three are
        // taken to the human as probable slips. Blanked and the Bounce patterns
        // asked again.
        // Two more read 2026-11-08 under the definition (a PERMANENT goes back,
        // docs/ontology/Bounce.md): every card exiled with the card, "return ALL
        // cards exiled with" (Bag of Holding, untagged by hand; Asmodeus,
        // Northampton Farm), and a CARD from a graveyard (Disturbing Plot, Pulse
        // of Murasa, Saprazzan Bailiff: Regrowth, not this; 10 proposed, none
        // reviewed). "All creatures ON THE BATTLEFIELD and all creature cards in
        // graveyards" (Soulquake) still returns the board.
        private static readonly Regex NotAnAnswerToHand = Rx(
            @"\breturn (?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?|auras? you (?:control|own))[^.\n]){0,60}"
            + @"\byou (?:control|own)\b"
            + @"(?:(?!to (?:its|their) owners?'?s? hands?|don'?t control|opponents? controls?)[^.\n]){0,60}to (?:its|their) owners?'?s? hands?"
            + @"|\breturn target (?:island|swamp|mountain|forest|plains|land)\b[^.\n]*"
            + @"|\breturn (?:target|all|each other) cards? exiled with[^.\n]*"
            + @"|\breturn (?:(?!battlefield)[^.\n]){0,50}?\bcards? (?:from|in) [^.\n]{0,30}?graveyards?[^.\n]{0,20}?to (?:its|their) owners?'?s? hands?"
            // …and a SPELL the owner puts back in the library is a counter, ruled
            // 2026-11-24 (Subtlety, Counter by hand): "choose up to one target
            // creature spell or planeswalker spell. Its owner puts it on their
            // choice of the top or bottom". Aether Gust's "target spell or
            // PERMANENT that's red or green" can be a permanent and stays Bounce.
            + @"|\bchoose up to one target [\w ]{0,50}spell\.\s*its owner puts it[^.\n]*");
    }
}
