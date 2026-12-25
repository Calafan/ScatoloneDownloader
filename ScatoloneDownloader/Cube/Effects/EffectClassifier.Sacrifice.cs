using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Sacrifice"/>. The rulings are in
    /// docs/ontology/Sacrifice.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsSacrifice(string text) =>
            SacrificePatterns.Any(p => p.IsMatch(text))
            && !SomebodyElseSacrifices.IsMatch(OpponentSacrificesInReturn.Replace(text, " "))
            && IsSacrificeOutlet(text);

        // Sacrifice is a sacrifice OUTLET: somewhere to put your OWN permanents
        // on demand, which is what makes a stolen creature (see Steal) worth
        // taking. Ruled 2026-09-15. Two things fall out of that and are handled
        // by the guard in Classify: an edict is somebody else sacrificing, and an
        // additional cost to cast is a one-shot price rather than an outlet you
        // can point at anything. Precision 56.5% -> 88.1%, 84 wrong -> 44.
        //
        // The fuel can be a creature, an artifact, or a permanent named as such
        // ("Sacrifice a nontoken permanent:") — Atog, Dwarven Weaponsmith and
        // Infernal Tribute are all Ashnod's Altar with a different thing going
        // in. Artifacts were worth 12 recovered against 7 wrongly fired;
        // "permanent" a further 3 against 0.
        //
        // A LAND is deliberately not on the list, and does not need to be
        // excluded either: "sacrifice a land" is Harrow paying for a fetch and
        // never says "permanent", so it simply does not match.
        //
        // Only a REPEATABLE outlet counts, ruled 2026-09-25 (see
        // SacrificeOutlet for the shapes). The candidates below read every
        // way a card lets you feed your own creatures and artifacts ("any
        // number of" needs nothing: the unbounded "a" already takes the "a"
        // of "any" — measured; "one or more" and "X" do, or Radiant Lotus's
        // "Sacrifice one or more artifacts:" is never asked about), exploit
        // handed to others (Colonel Autumn), a
        // card cast again by sacrificing (Wickerfolk Indomitable), an equip
        // cost (Dissection Tools), and destroying or exiling your OWN
        // permanent at will, which the human ruled an outlet by another name
        // (Despotic Scepter, Rats of Rath, City of Shadows).
        //
        // NB fuel limited to a creature TYPE is not this tag, ruled
        // 2026-12-13 (Sacrifice.md, "Tribes"): a bare "Sacrifice a Goblin:"
        // is never read, and "a Goblin creature" (Airdrop Condor, Starlit
        // Sanctum, Blood-Chin Fanatic's "another Warrior creature") is
        // taken out by WhatAnOutletEats, which IsSacrificeOutlet asks of
        // every card this rule proposes; the gate below still reads it.
        private static readonly Regex[] SacrificePatterns =
        [
            // An Aura "ATTACHED TO this creature" is not a creature
            // sacrificed (Faunsbane Troll, 2026-10-15).
            // "UP TO three permanents" is a count like the others, read
            // 2026-11-06 from Baba Lysaga, Night Witch ("{T}, Sacrifice up
            // to three permanents:", Sacrifice by hand): the cost in front
            // of a colon is the repeatable outlet of 2026-09-25, whatever
            // the number. Counted broad ("sacrifices? up to"): 1 reviewed
            // card, tagged, and 1 unreviewed.
            // A hyphenated qualifier is one word (Dreadfeast Demon's "non-Demon
            // creature", 2026-11-12; see WhatAnOutletEats).
            Rx(@"sacrifices? (?:a|an|another|two|three|\d+|x\b|one or more\b|up to \w+\b)(?:(?!\battached to\b)[\w -])*(?:creature|artifact|permanent)"),
            Rx(SacrificeKeywordGranted + @"|\bsacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
                + @"|" + SacrificesOneOfThem),
            Rx(SacrificesYourOwnByAnotherVerb, RegexOptions.Multiline),
        ];

        // Diabolic Edict and Flare of Malice make the OTHER player sacrifice,
        // which empties their board rather than giving you a place to put yours.
        private static readonly Regex SomebodyElseSacrifices = Rx(OtherPlayer + @"[\w ,]{0,40}sacrifices?\b");

        // …but not the opponent's reply to YOUR sacrifice: Braids, Arisen
        // Nightmare's "at the beginning of your end step, you may sacrifice an
        // artifact, creature, enchantment, land, or planeswalker. If you do, each
        // opponent may sacrifice a permanent of their choice that shares a card
        // type with it" is an outlet for your own permanents with a punisher
        // riding on it, and empties nobody's board (Sacrifice by hand, 2026-10-23;
        // read 2026-11-06 under "NOT an edict, which empties somebody else's
        // board"). Blanked before SomebodyElseSacrifices is asked, so a card that
        // also makes an opponent sacrifice outright still is an edict. Counted
        // broad, "if you do, <an opponent> may sacrifice": 1 reviewed card,
        // tagged, none unreviewed; the 4 other reviewed cards where "each
        // opponent / target player may sacrifice" appears (Fandaniel, Osseous
        // Sticktwister, Rakdos, Braids's Frightful Return) do not say "if you do"
        // and are untagged, so they stay vetoed.
        private static readonly Regex OpponentSacrificesInReturn = Rx(
            @"\bif you do, " + OtherPlayer + @"[\w ,]{0,40}sacrifices?\b[^.\n]*");

        // Destroying or exiling your OWN permanent at will is an outlet by
        // another verb, ruled 2026-09-25: Despotic Scepter's "{T}: Destroy target
        // permanent you own", Rats of Rath's "… you control", City of Shadows'
        // "{T}, Exile a creature you control:" — all three hand-tagged, none read.
        // Not an Aura ATTACHED to your creature (Miracle Worker saves it), and not
        // the price of a HARNESS, which is paid once (The Soul Stone).
        private const string SacrificesYourOwnByAnotherVerb =
            @"^[^\n:]{0,40}:\s*destroy target (?![\w ]*attached)[\w ,]{0,40}(?:you control|you own)"
            + @"|^[^\n:]{0,40}exile (?:a|another) (?:creature|artifact)[\w ]{0,20}you control[^\n:]{0,20}:(?!\s*harness)";

        // One of YOUR creatures that has just dealt combat damage, every time
        // it happens (Descendants' Fury, Sacrifice by hand, read 2026-10-30;
        // the one card that says it).
        private const string SacrificesOneOfThem = @"\bcreatures you control [^.\n]{0,60}, you may sacrifice one of them\b";

        // Exploit, casualty, devour and bargain sacrifice ONCE, as the card is
        // cast or enters — and their reminder text is all the classifier sees
        // of them, which is blanked. HANDED ON, the same keyword comes round
        // again: Colonel Autumn gives exploit to every other legendary creature,
        // Anhelo gives casualty to the first spell of each turn. Dragon
        // Broodmother's upkeep token arrives "with flying and devour 2", which
        // this does not read (unreviewed, not proposed).
        private const string SacrificeKeywordGranted = @"\b(?:have|has|gains?|with) (?:exploit|casualty|devour|bargain)\b";

        // A hyphenated qualifier is one word, read 2026-11-12: Dreadfeast Demon's
        // end-step "sacrifice a non-Demon creature" (Sacrifice by hand, the
        // hyphen stopped the reading).
        //
        // Fuel LIMITED to a creature TYPE is out, ruled 2026-12-13 (Sacrifice.md,
        // "Tribes"): "Fuel LIMITED to a creature TYPE is out, by the tribal
        // rulings that hold across every tag: 'Sacrifice a Goblin:' is no place
        // for whatever you steal". The bare "Sacrifice a Goblin:" was never
        // read, since the pattern asks for "creature", "artifact" or
        // "permanent" after the qualifier; the lookahead makes the same fuel
        // out when the card writes "creature" after the type, which is the
        // same fuel in longer words: Airdrop Condor "a Goblin creature",
        // Starlit Sanctum "a Cleric creature", Blood-Chin Fanatic "another
        // Warrior creature", Atogatog "an Atog creature". A type is a
        // CAPITALISED word right before "creature" (oracle text writes types
        // so, and nothing else in that slot): "an artifact creature", "a
        // nontoken creature", colours, "a legendary creature", "an attacking
        // creature" and the hyphenated "a non-Demon creature" stay fuel.
        private const string WhatAnOutletEats =
            @"sacrifices? (?:a|an|another|two|three|\d+|x|any number of|one or more|up to \w+) "
            // Nor LANDS with the card itself thrown in, "two lands and this
            // artifact": the fuel is the lands, and the card pays once (Sandstone
            // Deadfall, read 2026-12-23).
            + @"(?!(?-i:[A-Z][a-z]+) creatures?\b)(?!lands? and this\b)[\w -]*(?:creature|artifact|permanent)";

        // Only a REPEATABLE outlet is this tag, ruled 2026-09-25: "sì, togliamo
        // Sacrifice alle carte una tantum". The human had tagged one-shots 36
        // times up to 2026-09-23 and none of the 50 they met on the 25th. So a
        // sacrifice counts only in one of these shapes, and the one-shots —
        // an additional cost to cast, kicker, "rather than pay", an entering
        // "you may sacrifice another creature", a sorcery's "sacrifice a
        // creature. If you do" — do not:
        //   - a COST in front of a colon, including one usable only in your
        //     upkeep (Ebon Praetor, Marjhan: "anche se c'è un sacrificio ad ogni
        //     mantenimento"). What it eats is a creature or an ARTIFACT
        //     ("Sacrifice = creature o artefatti": Orcish Mechanics, Ezrim), but
        //     not an artifact TOKEN, which is Sophia cashing in her own Clues —
        //     the resource tokens are never tagged (0 of 5);
        //   - a REPEATING trigger that sacrifices in its effect, optional or
        //     forced: Shadow's "whenever … you may sacrifice", Kylox's "whenever
        //     Kylox attacks, sacrifice any number", Lord of the Pit's upkeep.
        //     The trigger's own condition is not it — "whenever you sacrifice a
        //     creature, draw" is a payoff, so the sacrifice has to follow the
        //     comma;
        //   - a card that can be CAST AGAIN for it: buyback on an additional cost
        //     (Worthy Cause), "cast … by sacrificing" (Wickerfolk Indomitable,
        //     Into the Pit);
        //   - an EQUIP cost (Dissection Tools), exploit handed to other creatures
        //     (Colonel Autumn), and the other verbs above.
        // Asked of the text with reminder text blanked: exploit's and kicker's
        // reminders both say "you may sacrifice".
        private static readonly Regex SacrificeOutlet = Rx(
            @"^(?!\W*(?:when|whenever|at the|as an additional|kicker))[^\n:]{0,60}" + WhatAnOutletEats + @"(?! token)[^\n:]{0,60}:"
            // In a trigger the sacrifice must be YOURS: Grave Pact's "each other
            // player sacrifices" and Tomb Blade's "unless they sacrifice" are
            // edicts the card-wide guard does not reach. And the trigger must be
            // one you fire: losing life is the opponent's doing, so Oath of
            // Lim-Dûl's "whenever you lose life, … sacrifice a permanent" is a
            // price the card makes you pay, not an outlet — "è un effetto extra
            // non è a comando", ruled 2026-09-25. Lich's Tomb is the same card,
            // and damage is the same price (Phyrexian Negator, Lich, Phyrexian
            // Totem: "whenever … is dealt damage, sacrifice that many") — not
            // guarded here only because "that many" is not read at all yet.
            + @"|^(?:[^—\n]{1,40}— )?(?:whenever(?! you lose life\b)|at the beginning of)[^,\n]*,[^\n]*?"
            + @"(?<!\b(?:they|player|players|opponent|opponents|controller) )\b" + WhatAnOutletEats
            // A LOYALTY ability is used again every turn (Chandra, Spark Hunter),
            // and so is an activated ability whose EFFECT sacrifices (Joo Dee:
            // "{B}, {T}: … then sacrifice an artifact or creature").
            + @"|^\[?[+−-]?[\dx]+\]?:[^\n]*?\b" + WhatAnOutletEats
            + @"|^[^\n:]{0,40}\{[^\n:]{0,40}:[^\n]*?\bthen sacrifice (?:a|an|another) [\w ]*(?:creature|artifact)"
            + @"|\bequip\W{1,3}sacrifice (?:a|an) (?:creature|artifact)"
            + @"|" + SacrificeKeywordGranted + @"|\bcast [^\n.]{0,60}\bby [^\n.]{0,30}sacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
            + @"|" + SacrificesYourOwnByAnotherVerb
            + @"|" + SacrificesOneOfThem,
            RegexOptions.Multiline);

        private static readonly Regex SacrificeAsAdditionalCost = Rx(@"as an additional cost to cast this spell,[^\n]{0,40}sacrifice");

        // A cost in front of a colon is paid ONCE when its effect turns the card
        // into something else: Ecstatic Awakener's "{2}{B}, Sacrifice another
        // creature: Draw a card, then transform this creature" is gone after the
        // first time (untagged by hand 2026-11-06; read 2026-11-10 under the
        // 09-25 "una tantum"). Pious Evangel ("Sacrifice another permanent:
        // Transform this creature", unreviewed) is the other card. Not Hostile
        // Hostel's "Then if there are three or more soul counters on it, …
        // transform it": three sacrifices first, so it repeats (a guard for
        // "if" was tried and moved no card, so it is not here). Counted broad
        // 2026-11-10, a cost whose effect transforms, sacrifices, exiles or
        // returns the card itself: 0 reviewed tagged, 1 untagged (Ecstatic
        // Awakener); the sacrifice/exile/return shapes matched no such card.
        // The transform is TransformsItselfAway, the same reading CardAdvantage
        // asks of a draw (2026-09-22), asked here of each sacrifice-cost line.
        private static readonly Regex SacrificeCostLine = Rx(@"^[^\n:]*sacrifices? [^\n:]*:[^\n]*", RegexOptions.Multiline);

        /// <summary>Can you feed your own creatures or artifacts to this card
        /// again and again? See <see cref="SacrificeOutlet"/>.</summary>
        private static bool IsSacrificeOutlet(string text)
        {
            string own = SacrificeCostLine.Replace(
                Parenthetical.Replace(text, " "),
                line => TransformsItselfAway.IsMatch(line.Value) ? " " : line.Value);
            return SacrificeOutlet.IsMatch(own)
                || (BuybackSpell.IsMatch(own) && SacrificeAsAdditionalCost.IsMatch(own));
        }
    }
}
