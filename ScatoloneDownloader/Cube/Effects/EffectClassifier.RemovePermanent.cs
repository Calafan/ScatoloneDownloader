using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.RemovePermanent"/>: somebody else's permanent
    /// of any type, chosen by you, leaves the battlefield for good.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/RemovePermanent.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsRemovePermanent(string text) => RemovePermanentPatterns.Any(p => p.IsMatch(text));

        private static readonly Regex[] RemovePermanentPatterns =
        [
            // "Permanent", as it is or narrowed by what it is not, as legendary or by a colour count
            // (Vanishing Verse). The lookaheads keep out, in order:
            // - a permanent you own or control (Despotic Scepter), and a CARD, which is in a graveyard;
            // - a blink, when the return follows straight on (Eldrazi Confluence). A return further off
            //   is about another permanent (Unyielding Gatekeeper);
            // - an exile its owner may play, which is Bounce, with "and the top card of your library"
            //   allowed before the full stop (Suspend Aggression);
            // - an exile handed back to the owners' hands, also Bounce (The Spot).
            Rx(@"(?:destroy|exile) (?:[\w ]{0,15})?target (?:(?:non[\w-]+|legendary|monocolou?red),? )*permanent"
                + @"(?!s? you (?:own|control)\b)(?!s? cards?\b)"
                + @"(?![\w ,]{0,30}(?:,? then return it|\. return (?:it|that card)) to the battlefield)"
                + @"(?!s?(?: and [^.\n]{0,40})?\.[^.\n]{0,60}\bits owner may (?:play|cast) it\b)"
                + @"(?![\s\S]*\breturn the exiled cards? to (?:their|its) owners?'? hands?)"
                + @"|destroy up to \w+ other target nonland permanents"
                // "Up to one other" does not fit the filler above, and is read only for the O-ring
                // (Constable of the Realm): the same words are also a blink of your own (Phelia).
                + @"|exile up to one other target nonland permanent until this (?:creature|enchantment) leaves the battlefield"),
            // An Aura that makes any permanent pay its mana cost every upkeep (Essence Leak).
            Rx(@"enchanted permanent [\w ]{0,30}, it has ""at the beginning of your upkeep, sacrifice this permanent unless you pay its mana cost\."""),
            // Shuffled into its owner's library (Chaos Warp).
            Rx(@"owner of target (?:(?:non[\w-]+|legendary),? )*permanent[\w ,-]{0,40} shuffles it into"),
            // The same, one per player, the owners named after the targets (Guff Rewrites History).
            Rx(@"target (?:(?:non[\w-]+|legendary),? )*permanent[\w ]{0,30}\. those permanents' owners shuffle them into"),
            // They choose, but the card type is the one you set (Fatal Grudge).
            Rx(@"\bchooses an? permanent they control that shares a card type\b[^.\n]{0,60}\bsacrifices it\b"),
            // You choose one for each opponent and chance picks among them (Chaos Defiler).
            Rx(@"for each opponent, choose an? nonland permanent that player controls\. destroy one of them chosen at random"),
            // The same with the pool named in one go (Wild Swing).
            Rx(@"\bpermanents\b[^\n]{0,120}\bdestroy one of (?:them|those permanents) at random"),
            // A vote where yours always ends at least tied for most (Council's Judgment). Without the
            // tie clause you could lose it.
            Rx(@"each player votes for an? nonland permanent you don't control\. (?:exile|destroy) each permanent with the most votes or tied for most votes"),
            // An Aura that turns any nonland permanent into a Treasure (Minimus Containment).
            Rx(@"^enchant nonland permanent\n[^\n]*\benchanted permanent is an? (?:colorless )?(?:Treasure|Clue|Food)\b", RegexOptions.Multiline),
            // Named by its mana value and destroyed by the reflexive trigger (Behemoth of Vault 0), or
            // chosen among those of your opponents (The Legend of Yangchen).
            Rx(@"target nonland permanent's [\w ]{0,20}\. when you do, destroy that permanent"
                + @"|chooses up to one permanent [^.\n]{0,60}\bpermanents your opponents control\. exile those permanents"),
            // Limited to a colour (Active Volcano). The colours are listed because "non" and any word
            // would also be "nonland".
            Rx(@"(?:destroy|exile) target (?:white|blue|black|red|green|colorless|multicolored"
                + @"|nonwhite|nonblue|nonblack|nonred|nongreen)[\w ]{0,15}permanent"),
            // Phased out for as long as the card stays (The Phasing of Zhalfir).
            Rx(@"target [\w ,-]{0,30}permanent phases out"
                + @"(?: until [\w' ]{0,40}leaves the battlefield|\. it can't phase in for as long as you control)"),
        ];
    }
}
