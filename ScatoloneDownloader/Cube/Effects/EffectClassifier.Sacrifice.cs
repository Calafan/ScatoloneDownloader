using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Sacrifice"/>: a place where you put your own
    /// creatures or artifacts again and again.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Sacrifice.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Three questions: is anything fed to the card, is it yours, and can you do it again. An edict is
        // blanked, not a veto: it may stand beside a cost of yours (Priest of Forgotten Gods).
        private static bool IsSacrifice(string text) =>
            SacrificePatterns.Any(p => p.IsMatch(text))
            && IsSacrificeOutlet(SomebodyElseSacrifices.Replace(text, " "));

        // Every way to feed a creature, an artifact or a permanent, once or many times. "Sacrifice a
        // land" says none of the three words, and so stays out.
        private static readonly Regex[] SacrificePatterns =
        [
            // An Aura "attached to this creature" is not a creature sacrificed (Faunsbane Troll).
            Rx(@"sacrifices? (?:a|an|another|two|three|\d+|x\b|one or more\b|up to \w+\b)(?:(?!\battached to\b)[\w -])*(?:creature|artifact|permanent)"),
            Rx(SacrificeKeywordGranted + @"|\bsacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
                + @"|" + SacrificesOneOfThem),
            Rx(SacrificesYourOwnByAnotherVerb + @"|" + UpgradesOneOfYours, RegexOptions.Multiline),
        ];

        // A loyalty ability aimed at one of yours, for a better body (Sarkhan the Mad). Cast once it is no
        // outlet (Mercy Killing).
        private const string UpgradesOneOfYours =
            @"^\[?[+−-]?[\dx]+\]?: target creature's controller sacrifices it, then that player creates\b";

        // An edict empties somebody else's board (Diabolic Edict).
        private static readonly Regex SomebodyElseSacrifices = Rx(OtherPlayer + @"[\w ',]{0,40}sacrifices?\b");

        // Destroying (Despotic Scepter) or exiling (City of Shadows) your own at will. Not an Aura
        // attached to your creature (Miracle Worker), nor the price of a harness, paid once (The
        // Soul Stone).
        private const string SacrificesYourOwnByAnotherVerb =
            @"^[^\n:]{0,40}:\s*destroy target (?![\w ]*attached)[\w ,]{0,40}(?:you control|you own)"
            + @"|^[^\n:]{0,40}exile (?:a|another) (?:creature|artifact)[\w ]{0,20}you control[^\n:]{0,20}:(?!\s*harness)";

        // One of your creatures that has just dealt combat damage (Descendants' Fury).
        private const string SacrificesOneOfThem = @"\bcreatures you control [^.\n]{0,60}, you may sacrifice one of them\b";

        // These keywords sacrifice once, but handed on they come round again (Colonel Autumn). The
        // devour of a token the card makes is not read (Dragon Broodmother).
        private const string SacrificeKeywordGranted = @"\b(?:have|has|gains?|with) (?:exploit|casualty|devour|bargain)\b";

        // The first lookahead is fuel limited to a creature type, a capitalised word right before
        // "creature" (Airdrop Condor); a hyphen makes it "non-Demon", which is fuel. The second is
        // lands with the card itself thrown in (Sandstone Deadfall).
        private const string WhatAnOutletEats =
            @"sacrifices? (?:a|an|another|two|three|\d+|x|any number of|one or more|up to \w+) "
            + @"(?!(?-i:[A-Z][a-z]+) creatures?\b)(?!lands? and this\b)[\w -]*(?:creature|artifact|permanent)";

        // The shapes that repeat. The first is a cost in front of a colon (Ashnod's Altar), not of a
        // token, which is a resource the card made (Sophia, Dogged Detective).
        private static readonly Regex SacrificeOutlet = Rx(
            @"^(?!\W*(?:when|whenever|at the|as an additional|kicker))[^\n:]{0,60}" + WhatAnOutletEats + @"(?! token)[^\n:]{0,60}:"
            // A trigger that sacrifices in its effect, after the comma: "whenever you sacrifice a
            // creature" is a payoff. The sacrifice is yours (Grave Pact's is not) and so is the trigger:
            // losing life is the opponent's doing (Oath of Lim-Dûl). Damage is the same price and needs
            // no guard, because "sacrifice that many" is not read (Phyrexian Negator).
            + @"|^(?:[^—\n]{1,40}— )?(?:whenever(?! you lose life\b)|at the beginning of)[^,\n]*,[^\n]*?"
            + @"(?<!\b(?:they|player|players|opponent|opponents|controller) )\b" + WhatAnOutletEats
            // A loyalty ability (Chandra, Spark Hunter).
            + @"|^\[?[+−-]?[\dx]+\]?:[^\n]*?\b" + WhatAnOutletEats
            // An activated ability that sacrifices in its effect (Joo Dee, One of Many).
            + @"|^[^\n:]{0,40}\{[^\n:]{0,40}:[^\n]*?\bthen sacrifice (?:a|an|another) [\w ]*(?:creature|artifact)"
            // An equip cost (Dissection Tools).
            + @"|\bequip\W{1,3}sacrifice (?:a|an) (?:creature|artifact)"
            // A keyword handed on, and a card cast again by sacrificing (Wickerfolk Indomitable).
            + @"|" + SacrificeKeywordGranted + @"|\bcast [^\n.]{0,60}\bby [^\n.]{0,30}sacrificing (?:a|an|another)[\w ]*(?:creature|artifact|permanent)"
            + @"|" + SacrificesYourOwnByAnotherVerb
            + @"|" + UpgradesOneOfYours
            + @"|" + SacrificesOneOfThem,
            RegexOptions.Multiline);

        // Paid once, unless buyback brings the spell back (Worthy Cause).
        private static readonly Regex SacrificeAsAdditionalCost = Rx(@"as an additional cost to cast this spell,[^\n]{0,40}sacrifice");

        // A cost whose effect transforms the card is paid once, the ability gone after it (Ecstatic
        // Awakener).
        private static readonly Regex SacrificeCostLine = Rx(@"^[^\n:]*sacrifices? [^\n:]*:[^\n]*", RegexOptions.Multiline);

        // Reminder text is blanked: those of exploit and kicker say "you may sacrifice".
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
