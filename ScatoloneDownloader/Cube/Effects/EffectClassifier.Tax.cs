using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Tax"/>: a rule that stays on the table and makes what
    /// the others do cost more, or forbids it. What counts and what does not, with the cards that settled
    /// it, is in docs/ontology/Tax.md; the comments here say only how each rule reads the text. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsTax(string text)
        {
            string withoutReminders = Parenthetical.Replace(text, string.Empty);

            return TaxPatterns.Any(p => p.IsMatch(withoutReminders));
        }

        // Everybody, or the opponents alone. "Each opponent who attacked you" is one of them.
        private const string ThePlayersRestrained =
            @"(?<!\b(?:defending|target) )\b(?:your opponents|each opponent(?: who [^,.\n]{0,60}?)?|(?:each |other |each other )?players?(?: who [^,.\n]{0,60}?)?|enchanted player)";

        // A ban of one turn is a trick. "This turn" is also how a lasting one counts (Ethersworn Canonist).
        private const string NotForOneTurn =
            @"(?![^.\n]*\b(?:this turn(?! can't cast additional)|until|this way|next turn)\b)";

        private static readonly Regex[] TaxPatterns =
        [
            // Spells or abilities cost more (Sphere of Resistance, Suppression Field, Trinisphere). Not yours
            // (Derelor), nor the ones aimed at a permanent, which is a shield (Icefall Regent).
            Rx(@"(?<!\bthis )\b(?:spells?|abilities)(?! you\b)(?![^.\n]*\b(?:you cast\b|this spell|that targets?|target (?:this|a|an|you)|this land|enchanted creature|this way|of nontoken rebels|this turn cost)\b)"
                + @"[^.\n]{0,120}?\bcosts? (?:an additional\b|[^.\n]{0,20}?\bmore to (?:cast|activate)\b(?! for each target beyond))(?![^.\n]*\b(?:until|next turn)\b)"),
            Rx(@"\b(?:flashback|morph) costs(?: your opponents pay)? cost \{\d\} more\b"),
            Rx(@"\bactivated abilities of nontoken rebels cost an additional\b"),
            Rx(@"\beach spell that would cost less than\b"),
            // Spells that cannot be cast, or not then (Rule of Law, Meddling Mage, Grand Abolisher, Teferi).
            // From a graveyard alone it is GraveyardHate's (Ashes of the Abhorrent).
            Rx(@"(?<!the gift was promised, )(?<!until your next turn, )" + ThePlayersRestrained
                + @" can't cast\b(?! this| spells from graveyards)" + NotForOneTurn),
            Rx(@"^(?![^\n]*\bchoose\b[^\n]*until)[^\n]*\bspells?\b[^.\n]{0,60}\bcan't be cast\b", RegexOptions.Multiline),
            Rx(@"\bplayers can cast spells (?:only|and activate abilities only)\b|\beach opponent can cast spells only\b"),
            Rx(@"\bplayers can't cast spells that share a color\b|\bwhenever you cast a spell, your opponents can't cast\b"),
            Rx(@"\bplayers can't pay life or sacrifice\b"),
            Rx(@"(?<!turn, )\bif a nontoken creature would enter and it wasn't cast\b"),
            // Abilities of a kind or of a name switched off (Null Rod, Pithing Needle). One permanent's is
            // Pacify's (Arrest).
            Rx(@"\bactivated abilities of (?!enchanted|target|that|those|this|the chosen permanent)[^.\n]{1,60}\bcan't be activated\b" + NotForOneTurn),
            Rx(@"\bplayers can't (?:activate|cycle)\b"),
            Rx(@"\b(?:entering(?: the battlefield)?|dying) don't cause abilities[^.\n]* to trigger\b|\bcauses a triggered ability to trigger, counter that ability unless\b"),
            // Untapping rationed, or stopped for lands and permanents (Winter Orb, Stasis). For creatures alone
            // it is Pacify's (Meekstone).
            Rx(@"\b(?:players|your opponents) can't untap more than\b"),
            Rx(@"^(?:nonbasic |nonland |snow )?(?:lands|permanents|plains|islands|swamps|mountains|forests) don't untap during their controllers' untap steps?\b"
                + @"|^(?:each player skips|players skip) their untap steps?\b", RegexOptions.Multiline),
            // What they play arrives tapped (Kismet).
            Rx(@"^(?:[\w ]+ — )?(?:(?!\btarget\b|you control|this turn|until)[^.\n—]){0,80}\b(?:permanents|creatures|artifacts|lands)"
                + @"(?: (?:your opponents control|enchanted player controls|played by your opponents))? enter tapped\b(?! this turn)", RegexOptions.Multiline),
            // No searching, no extra cards, no lands (Leonin Arbiter, Narset, Territorial Dispute).
            Rx(ThePlayersRestrained + @" can't (?:search|draw|play (?:nonbasic )?lands?\b(?! cards from))" + NotForOneTurn),
            Rx(@"\bif an opponent would (?:search|draw)\b[^.\n]*\binstead\b|\bif a player would draw a card, that player skips\b"),
            Rx(@"\bcontrol your opponents while they're searching\b|\bopponents control can't cause their controller to search\b"),
            // Each spell countered, or paid for (Chalice of the Void, Nether Void, Spelltithe Enforcer).
            Rx(@"\bwhenever (?:a player|an opponent) casts (?:a|an|their first)(?:(?! during| from a graveyard)[^.\n]){0,40}? spell\b"
                + @"[^\n]*?(?:\bcounter (?:it|that spell)\b|\bsacrifices a permanent of their choice unless\b)"),
            // An upkeep on everybody's permanents (The Tabernacle at Pendrell Vale).
            Rx(@"\ball (?:creatures|artifacts) have ""at the beginning of your upkeep, (?:sacrifice|destroy) this \w+ unless you pay\b"),
        ];
    }
}
