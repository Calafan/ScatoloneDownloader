using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.RemovePermanent"/>. The rulings are in
    /// docs/ontology/RemovePermanent.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // "Nonland permanent" is how the whole modern O-ring family is worded
        // (Stormplain Detainment, Web Up, Emergency Eject), and reading only
        // the bare "target permanent" left 22 of 31 hand-tagged cards
        // untouched. Ruled 2026-09-15: an answer that can point at ANY
        // permanent is RemovePermanent, not Removal, even when the card that
        // exiles it happens to be aimed at a creature in practice.
        // Recall 29.0% -> 83.9%, 24 wrong -> 12.
        // Read 2026-10-15: a permanent YOU OWN or control is no answer
        // (Despotic Scepter, Staff of Compleation, Telim'Tor's Edict, and
        // the blinks — Felidar Guardian, Displacer Kitten); "destroy up to
        // three OTHER target nonland permanents" is (Soul of Emancipation);
        // and so is the edict whose victim must share the card type of a
        // permanent you chose (Fatal Grudge) — the plain edict of "a
        // permanent of their choice" stays out, 3 reviewed against it
        // (Kefka, Throne of the Grim Captain, annihilator).
        //
        // Read later the same day: the permanent may be narrowed by more
        // than "nonland" — "target LEGENDARY permanent" (Commander Sofia
        // Daguerre), "NONCREATURE permanent" (Extinguisher Battleship),
        // "noncreature, nonland permanent" (Thief of Existence; Molten
        // Collapse, 3:1, handed back). (A bare TOKEN was read here too,
        // Kraul Whipcracker, until 2026-12-13: see the rule below.)
        // A permanent CARD is in a graveyard (Savvy Trader,
        // Split the Spoils). A blink is no answer when the return follows
        // straight on, ", then return it" or ". Return that card"
        // (Eldrazi Confluence, Mistmeadow Vanisher) — a return further
        // off is somebody else's (Unyielding Gatekeeper returns only your
        // own; Dion destroys before it exiles). And The Spot hands its
        // exile back to the owners' hands, which the human tags Bounce.
        //
        // Defined 2026-11-08 from Vindicate (docs/ontology/RemovePermanent.md):
        // somebody else's permanent of ANY type — the card says
        // "permanent", narrowed or not — that YOU choose, taken off the
        // battlefield for good: destroyed, exiled, shuffled away or turned
        // into a Treasure. An edict, where THEY choose, stays out (Shard of
        // the Void Dragon, Lord Xander and Braids corrected by name). An
        // exile its OWNER MAY PLAY for as long as it stays exiled is a
        // bounce with a tax, like airbend (Soul Partition corrected by
        // name to Bounce, Aerial Extortionist was Bounce by hand already).
        private static readonly Regex[] RemovePermanentPatterns =
        [
            // A COLOUR COUNT may qualify it like "legendary", read
            // 2026-11-12 on Vanishing Verse's "exile target monocolored
            // permanent" (RemovePermanent by hand, the one reviewed card
            // written so).
            Rx(@"(?:destroy|exile) (?:[\w ]{0,15})?target (?:(?:non[\w-]+|legendary|monocolou?red),? )*permanent"
                + @"(?!s? you (?:own|control)\b)(?!s? cards?\b)"
                + @"(?![\w ,]{0,30}(?:,? then return it|\. return (?:it|that card)) to the battlefield)"
                // " and the top card of your library" may stand before the
                // period (Suspend Aggression, Bounce, 2026-11-08).
                + @"(?!s?(?: and [^.\n]{0,40})?\.[^.\n]{0,60}\bits owner may (?:play|cast) it\b)"
                + @"(?![\s\S]*\breturn the exiled cards? to (?:their|its) owners?'? hands?)"
                + @"|destroy up to \w+ other target nonland permanents"
                // …and the O-ring on "UP TO ONE OTHER target nonland
                // permanent", whose filler is one character past the limit
                // above, read 2026-12-19 under the O-ring ruling of 2026-11-29
                // (Removal.md, "For good or given back"): Constable of the
                // Realm, Removal by hand 11-10, and Aang's Iceberg, Filter
                // alone by hand 09-10, both reviewed before the O-ring rules
                // and handed back. Only the O-ring: "exile up to one other
                // target nonland permanent" is also a blink of your own
                // (Phelia, The Mind Stone).
                + @"|exile up to one other target nonland permanent until this (?:creature|enchantment) leaves the battlefield"),
            // An Aura for ANY permanent that makes it pay its mana cost every
            // upkeep, ruled 2026-12-19 (Essence Leak, Removal by hand 12-15:
            // "RemovePermanent", the 2026-11-24 rule on Auras for any
            // permanent). The one card written so (1 of 1 reviewed).
            Rx(@"enchanted permanent [\w ]{0,30}, it has ""at the beginning of your upkeep, sacrifice this permanent unless you pay its mana cost\."""),
            // NB a bare "destroy target token" is NOT here since 2026-12-13
            // ("Togliamo RemovePermanent a 'target token'",
            // reversing 2026-10-15): the family measured 2 cards
            // of 2 (Kraul Whipcracker, RemovePermanent since 2026-09-25;
            // The Ruinous Wrecking Crew, Removal and Burn by hand, no
            // RemovePermanent), no unreviewed one. "Target creature token"
            // (Dogged Hunter) and "target artifact token" (Pinecone
            // Strike) never matched it and are Removal by hand.
            //
            // A permanent SHUFFLED into its owner's library, as a creature
            // is for Removal (2026-10-14): "the owner of target
            // nonenchantment permanent shuffles it into their library"
            // (Audacious Swap, Removal by hand) ruled RemovePermanent alone
            // on 2026-10-27 ("Solo RemovePermanent"); Chaos Warp and
            // Oblation follow.
            Rx(@"owner of target (?:(?:non[\w-]+|legendary),? )*permanent[\w ,-]{0,40} shuffles it into"),
            // …and one per player, the owners named after the targets
            // (Guff Rewrites History's "choose target nonenchantment,
            // nonland permanent that player controls. Those permanents'
            // owners shuffle them into their libraries", RemovePermanent
            // by hand, read 2026-10-30).
            Rx(@"target (?:(?:non[\w-]+|legendary),? )*permanent[\w ]{0,30}\. those permanents' owners shuffle them into"),
            Rx(@"\bchooses an? permanent they control that shares a card type\b[^.\n]{0,60}\bsacrifices it\b"),
            // YOU choose it among theirs, and a die picks (read 2026-11-05):
            // Chaos Defiler's "for each opponent, choose a nonland
            // permanent that player controls. Destroy one of them chosen at
            // random" (RemovePermanent by hand, 1 of 1 reviewed). Not the
            // plain edict of 2026-10-15, where THEY choose.
            Rx(@"for each opponent, choose an? nonland permanent that player controls\. destroy one of them chosen at random"),
            // The same pool named in one go, read 2026-12-23: Haphazard
            // Bombardment's four permanents marked with a counter, Wild
            // Swing's three targets.
            Rx(@"\bpermanents\b[^\n]{0,120}\bdestroy one of (?:them|those permanents) at random"),
            // A VOTE is your choice when your vote always ends at least
            // tied for most, ruled 2026-12-13: Council's Judgment's "each
            // player votes for a nonland permanent you don't control.
            // Exile each permanent with the most votes or tied for most
            // votes" (unreviewed; the only card worded so, 1 of 1 in the
            // store). The "or tied for most votes" is the guarantee; a
            // vote with no tie clause is not asked.
            Rx(@"each player votes for an? nonland permanent you don't control\. (?:exile|destroy) each permanent with the most votes or tied for most votes"),
            // An Aura that turns ANY nonland permanent into a Treasure is
            // the breadth of Vindicate: Minimus Containment ("Enchant
            // nonland permanent … Enchanted permanent is a Treasure
            // artifact", RULED 2026-11-05, corrected 2026-11-06: this tag,
            // no Removal, and Pacify since 2026-11-24; see the Removal
            // pattern for the Auras that turn a permanent into a Treasure,
            // a Clue or a Food). The
            // Auras that enchant a creature, a planeswalker or a Clue
            // (In Too Deep, Removal) or a creature or Food (Sugar Coat,
            // Removal and Pacify) stay without this tag.
            Rx(@"^enchant nonland permanent\n[^\n]*\benchanted permanent is an? (?:colorless )?(?:Treasure|Clue|Food)\b", RegexOptions.Multiline),
            // The victim named by its mana value, then destroyed on the
            // reflexive trigger (Behemoth of Vault 0), and the permanents
            // each player chooses among yours (The Legend of Yangchen).
            Rx(@"target nonland permanent's [\w ]{0,20}\. when you do, destroy that permanent"
                + @"|chooses up to one permanent [^.\n]{0,60}\bpermanents your opponents control\. exile those permanents"),
            // A COLOUR-restricted permanent kill belongs here rather than to
            // Removal, ruled 2026-09-20. It was tried as Removal the day
            // before, on the reading that "destroy target red permanent" is
            // aimed at a creature in practice — but the BREADTH is what this
            // tag is for, and it is the same reading that keeps Vindicate
            // here even though you usually point it at a creature. Active
            // Volcano, Flash Flood and both Paladins.
            //
            // NB the colours are listed one by one on purpose. A "non\w+"
            // alternation written to catch "nonblack permanent" also catches
            // "NONLAND permanent", which the first rule above already reads —
            // 26 false positives in one measurement while it sat on Removal.
            Rx(@"(?:destroy|exile) target (?:white|blue|black|red|green|colorless|multicolored"
                + @"|nonwhite|nonblue|nonblack|nonred|nongreen)[\w ]{0,15}permanent"),
            // A permanent PHASED OUT for as long as the card that did it
            // stays is an O-ring on any permanent (The Phasing of
            // Zhalfir, Removal by hand, ruled RemovePermanent 2026-11-08);
            // the creature form stays Removal's (Oubliette).
            Rx(@"target [\w ,-]{0,30}permanent phases out"
                + @"(?: until [\w' ]{0,40}leaves the battlefield|\. it can't phase in for as long as you control)"),
        ];
    }
}
