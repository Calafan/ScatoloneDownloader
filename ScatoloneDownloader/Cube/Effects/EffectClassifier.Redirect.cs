using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Redirect"/>: a spell or ability already on
    /// the stack made over without being countered, by new targets, a new controller or a copy.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Redirect.md; the comments here say only how each rule reads the text. Part
    /// of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsRedirect(string text) => RedirectPatterns.Any(p => p.IsMatch(text));

        private static readonly Regex[] RedirectPatterns =
        [
            // New targets (Deflection). Not when only what targets the card itself can be changed,
            // which protects that card alone (Silver Wyvern).
            Rx(@"change the targets? of(?! target spell or ability that targets only this \w+)"),
            // The same, possessive (Meddle).
            Rx(@"change (?:that|target) spell's targets?"),
            // The spell or ability left unnamed (Psychic Battle).
            Rx(@"\bmay change the target or targets\b"),
            // A copy of a target spell or ability (Fork). "Target" is required: a token that enters
            // "as a copy of" something is Tokens.
            Rx(@"cop(?:y|ies) (?:any number of )?target[\w /]*(?:spell|ability)"),
            // New targets chosen outright (Boltbender), and a spell taken over (Invert Polarity) or
            // exchanged (Sudden Substitution): not Steal, since a spell is no permanent.
            Rx(@"choose new targets for (?:any number of )?(?:other |target )?spells?"
                + @"|gains? control of (?:target|that) spell"
                + @"|\bexchange control of target [\w ]{0,30}\bspell\b"),
            // A copy the card aims at what was chosen (Exterminator Magmarch). "The copy targets that
            // creature" is left out: it can only land on one of yours (Feather, Radiant Arbiter).
            Rx(@"\bcopy that spell(?: for each [^.\n]{0,80})?(?:\.|,)(?: and)? the copy targets the chosen\b"),
            // Chosen first and copied in the next sentence (Radiate).
            Rx(@"\bchoose target [\w ]{0,40}\bspell\b[^.\n]{0,100}\.[^\n]{0,200}?\bcop(?:y|ies) that spell\b"),
            // A spell of yours copied with new targets for the copy (Ether); a keyword given to your
            // spells says the same in its reminder (Crackling Spellslinger). Not a card copying itself
            // (Mentor's Guidance), an ability copied on every activation, which is a doubler (Rowan's
            // Talent), nor a spell that targets only the card (Reflective Golem).
            Rx(@"(?<!\bcast this spell\b[^.\n]{0,80})(?<!\bwhenever you activate [^.\n]{0,120})"
                + @"(?<!\bspell that targets only this creature\b[^\n]{0,80})"
                + @"\bcop(?:y|ies) (?:it|that spell(?: or ability)?|them)\b"
                + @"[^.\n]{0,60}?(?:\.|,| and) you may choose new targets for the cop(?:y|ies)"
                // The next spell you cast (Tzaangor Shaman) or ability you activate (Dynaheir).
                + @"|\bcopy the next [\w ]{0,40}spell you cast this turn when you cast it\. you may choose new targets for the copy"
                + @"|\bwhen you next activate [^.\n]{0,120}, copy that ability\. you may choose new targets for the copy"),
            // The trigger that copies what you cast and says nothing of targets (Taigam), artifact
            // spells included (Iron Man). Not a copied creature spell, which is Tokens; not the tribal
            // triggers, which "outlaw" and "permanent" keep out (Double Down, Archmage of Echoes); not
            // a copy counted by commander casts (Thunderclap Drake), nor demonstrate, which gives an
            // opponent the copy as well (The Twelfth Doctor).
            Rx(@"\b(?:whenever|when) you (?:next )?cast "
                + @"(?!this spell\b)(?![^.\n,]{0,60}\b(?:creature|outlaw|permanent) spell)"
                + @"[^.\n,]{0,60}\bspells?\b[^.\n,]{0,40}, "
                + @"(?:you may )?copy (?:it|that spell)\b(?! for each time you've cast your commander)"
                + @"(?!\. if you do, choose an opponent to also copy)"),
            // Casualty given to your spells: its reminder says "copy the spell", which no rule above
            // reads (Anhelo, the Painter).
            Rx(@"\bspells? you cast\b[^.\n]{0,40}\b(?:has|have) casualty\b"),
        ];
    }
}
