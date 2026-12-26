using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Fog"/>: the attack on you made harmless.
    /// What counts and what does not, with the cards that settled it, is in docs/ontology/Fog.md;
    /// the comments here say only how each rule reads the text. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static bool IsFog(Card card, string text) =>
            FogPatterns.Any(p => p.IsMatch(text)) || EndsTheTurnOnAnInstant(card, text);

        private static readonly Regex[] FogPatterns =
        [
            // The whole combat, or every creature but some (Fog, Moonmist). Not on the card's own attack
            // (Leery Fogbeast), nor what one creature or one source deals (Feint, Mourner's Shield).
            Rx(@"(?<!\bbecomes blocked, )\bprevent all (?:combat )?damage that would be dealt this turn\b"
                + @"(?! (?:to|by (?:target|that|an?|up to))\b)"),
            // The same with the turn named last (Ethereal Haze), or not at all (Encircling Fissure).
            Rx(@"\bprevent all (?:combat )?damage that would be dealt (?:this turn )?by (?!target|that)"
                + @"[\w-]* ?creatures\b(?: other than target creature| target opponent controls)?(?: this turn|\.)"),
            // Written from the source (Radiant Kavu, Prismatic Strands), to players alone too (Chameleon
            // Blur). Not one creature, a few targets or one source of your choice (Pay No Heed).
            Rx(@"\bprevent all (?:combat )?damage (?:that )?(?!target|this|an? |one |up to|x )"
                + @"[\w -]{0,40}\b(?:creatures|sources)(?: of the color of your choice)? would deal (?:to players )?this turn\b"),
            // To you alone, for a turn or again and again (Riot Control, Energy Field), one source too
            // (Deflecting Palm, Circle of Protection: Red).
            Rx(PreventsDamageToYouText + @"(?! and(?:/or)? (?:other )?(?:creatures|permanents)\b)"
                + @"|\bprevent all damage a source of your choice would deal to you\b"),
            // To you with your permanents, for the turn (Safe Passage), or to all players (Defend the
            // Hearth). Always on, the first is an area shield, Protection's (Blessed Sanctuary).
            Rx(@"\bprevent all (?:combat )?damage that would be dealt to (?:players|you and (?:creatures|permanents) you control) this turn\b"),
            // To you or yours, so much of it (Divine Deflection) or one source (Shadowbane).
            Rx(@"\bprevent the next [\dx]+ damage that (?:would be dealt|a source of your choice would deal) to you and/or (?:creatures|permanents) you control this turn\b"
                + @"|\bthe next time a source of your choice would deal damage to you and/or (?:creatures|permanents) you control this turn, prevent that damage\b"),
            // The turn's damage sent elsewhere (Gideon's Sacrifice, Heroic Sacrifice, Turn the Tables).
            Rx(@"\ball damage that would be dealt this turn to you(?: and permanents you control)? is dealt to\b"
                + @"|\buntil end of turn, all damage that would be dealt to you(?: and creatures you control)? is dealt to\b"
                + @"|\ball (?:combat )?damage that would be dealt to you this turn is dealt to\b"),
            // No combat at all: ended (Mandate of Peace), skipped (Moment of Silence), forbidden (Orim's
            // Chant, Peace Talks) or emptied (Illusionist's Gambit).
            Rx(@"\bend the combat phase\b"),
            Rx(@"\btarget (?:player|opponent) skips (?:all combat phases of their next turn|their next combat phase)\b"),
            Rx(@"\bcreatures can't attack this turn\b|\bthis turn and next turn, creatures can't attack\b"
                + @"|\buntil your next turn, creatures can't attack you\."),
            Rx(@"\bremove all attacking creatures from combat\b"),
            // You out of reach for the turn (Teferi's Protection, The One Ring). Not for good (Platinum
            // Emperion), nor again at every combat (Noble Heritage).
            Rx(@"\buntil (?:your next turn|end of turn), (?:your life total can't change|you (?:and planeswalkers you control )?gain protection from)\b"),
            Rx(@"\byou gain protection from (?:everything|the color of your choice) until\b"),
            Rx(@"\bcan't lose life this turn\b"),
        ];
    }
}
