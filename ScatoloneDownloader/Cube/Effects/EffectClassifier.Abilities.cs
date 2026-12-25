using System.Globalization;
using System.Text.RegularExpressions;

using ScatoloneDownloader.Json.Cards;
using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// How the text splits into abilities, and which of them come again. Several tags read these. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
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

        // Reminder text, and the three rulings of 2026-09-21 that read it. A
        // pump printed inside PARENTHESES is explaining a keyword, not doing
        // anything: rampage, melee and prowess all say "it gets +N/+N" in their
        // reminder and none of the four cards carrying one is tagged Buff
        // (Gabriel Angelfire, Depthshaker Titan, Aligned Heart, Otterball
        // Antics).
        private static readonly Regex Parenthetical = Rx(@"\([^)\n]*\)");

        // A +1/+1 COUNTER is Buff, ruled 2026-09-15: it is the second vocabulary
        // for raising power and toughness. What ONE counter is worth is the size
        // question of 2026-09-25 (see PumpCounts): a single counter as a one-shot
        // counts only on a spell that is only the pump (Honor), while one put
        // again and again on another creature is an engine (Galadriel).
        // See OnlyPumpsInsideQuotes.
        private static readonly Regex Quoted = Rx("\"[^\"\\n]*\"");

        // Repeatable, read loosely ON PURPOSE. The anchored version of this test
        // misses "Battalion — Whenever ...", "Start your engines!" and a trigger
        // written inside a modal bullet, which between them are three of the seven
        // one-card impulses in the reviewed set and all three are tagged. Asked of
        // an impulse that has already matched and of the cast stream
        // (CastsAStreamFromElsewhere), and, through AbilityRepeats, of the loots,
        // the top-few, Blood, Map, the Filter dig and BodyAbilityRepeats.
        private static readonly Regex RepeatableWording = Rx(
            @"\bwhenever\b|at the beginning of|^[^\n:]{1,70}:", RegexOptions.Multiline);

        // A trigger word that fires again; also the Treasure-for-each guard
        // of TreasureAlsoRamps.
        private static readonly Regex RecurringTrigger = Rx(@"\bwhenever\b|\bat the beginning of\b");

        // A Saga line with several chapter numerals ("I, II —"): asked per line
        // here, and on the whole ability by AbilityRepeats and
        // WithoutAFewMilledOnce, hence Multiline.
        private static readonly Regex SeveralChapters = Rx(@"^[ivx]+(?:, [ivx]+)+ —", RegexOptions.Multiline);

        // A DELAYED trigger fires once: Rukh Egg dies and makes its Bird "at the
        // beginning of THE NEXT end step", which the repeat rule would read as
        // an upkeep engine.
        private static readonly Regex DelayedOnce = Rx(@"at the beginning of (?:the|your) next [\w ]{0,20}");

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

        private static readonly Regex EntersTrigger = Rx(@"^when [^,\n]{1,60}\benters\b");

        private static readonly Regex LoyaltyCost = Rx(@"^\[?[+−-]?[\dx]+\]?:");

        // ENCORE and UNEARTH bring the creature back, and what it makes as it
        // enters is made again: the bodies of every entry are counted
        // together, and three or more is Tokens, ruled 2026-10-27 on Broodmate
        // Tyrant ("Sì, se le due entrate fanno 3+"). The cube is played 2vs2,
        // so encore makes a copy for EACH of two opponents ("encore vale
        // doppio"): the card enters three times, and dies three times, its
        // copies sacrificed at the end step — Exquisite Huntmaster's Elf on
        // death is "1 + 2 token", tagged by name. Unearth returns the card once
        // and exiles it, so only its entry counts: Royal Warden's two Necrons
        // are four. Warp casts it again once too, and no warp card makes two as
        // it enters (Knight Luminary makes one, untagged).
        // The copies ARE bodies, ruled 2026-11-10 ("Contano tutti": a temporary
        // body attacks and can be sacrificed), which overturns "le copie non
        // contano" of 2026-10-27. A card's own encore makes two, under three
        // alone, so no card of its own moves; ENCORE GRANTED to every card of a
        // kind in your graveyard repeats (GrantsEncore): Graywater's Fixer,
        // Wire Surgeons and Sliver Gravemother tagged by name.
        private static readonly Regex EncoreKeyword = Rx(@"^encore\b", RegexOptions.Multiline);

        private static readonly Regex UnearthKeyword = Rx(@"^unearth\b", RegexOptions.Multiline);

        // The same ruling for the other two tags, 2026-11-05 (Scrapwork Rager
        // against First-Sphere Gargantua, identical text and one tagged;
        // Simian Simulacrum, Kinsbaile Courier): UNEARTH and ENCORE SUM the
        // entries of the card for CardAdvantage and Buff as they do for
        // Tokens. The card enters once, +1 for unearth, +2 for encore (a copy
        // for each of two opponents, "encore vale doppio"); each copy is one
        // more entry of the card. Asked of the text WITHOUT its reminder, which
        // names both keywords again.
        private static int EntriesOf(string text)
        {
            string own = Parenthetical.Replace(text, " ");
            return 1 + (UnearthKeyword.IsMatch(own) ? 1 : 0) + (EncoreKeyword.IsMatch(own) ? 2 : 0);
        }
    }
}
