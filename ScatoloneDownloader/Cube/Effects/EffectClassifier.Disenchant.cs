using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Disenchant"/>: an artifact or an enchantment
    /// that can be somebody else's leaves the battlefield for good.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Disenchant.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked one line at a time, so a modal card is judged mode by mode. A Saga that gives the
        // exiled card back at a later chapter is Pacify.
        private static bool IsDisenchant(string text) =>
            SagaGivesTheExiledBack.Replace(text, " ").Split('\n').Any(AnswersAnArtifactOrEnchantment);

        private static bool AnswersAnArtifactOrEnchantment(string line) =>
            DisenchantPatterns.Any(p => p.IsMatch(TargetCardInAGraveyard.Replace(line, " ")))
            && !SweepsCreaturesToo.IsMatch(line)
            && !ExileThatComesBack.IsMatch(line)
            && !DisenchantsYourOwn.IsMatch(line);

        // The words before the noun are few, so as not to cross a sentence, and never "non". An
        // artifact CREATURE is a creature. An Aura attached to "a" or "target" thing is the answer
        // (Miracle Worker); attached to "it", "them" or a name, it leaves with that permanent
        // (Silence the Believers). No other subtype is read: an Equipment or a Vehicle is one kind
        // of permanent, not "an artifact".
        private const string DisenchantNoun =
            @"[\w '\-]{0,14}(?<!non)(?<!non-)(?:artifact|enchantment|aura)s?\b(?! creature)(?! attached to (?!(?:a|an|target) ))";

        private static readonly Regex[] DisenchantPatterns =
        [
            // A permanent destroyed when it turns out to be an artifact (Topple the Statue).
            Rx(@"\btarget permanent\. if it's an? (?:artifact|enchantment)(?: or (?:artifact|enchantment))?, destroy it\b"),
            // "Destroy target artifact", any count, the noun up to third in a list (Get Lost).
            Rx(@"(?:destroy|exile) (?:up to \w+ (?:other )?|another |any number of |x |two |three |four |\d+ )?target (?:[\w '\-]{1,24}, ){0,2}" + DisenchantNoun),
            // A colour stands between the list and the noun (Radiant Purge).
            Rx(@"(?:destroy|exile) target [\w ]{1,30} or multicolored enchantment\b"),
            // The source of the ability it counters, when the card names its type (Green Slime).
            Rx(@"\bability from an artifact(?: or enchantment)? source\b[^\n]*\bdestroy that (?:artifact|permanent)\b"),
            // The mass form (Shatterstorm); SweepsCreaturesToo keeps out the ones that are Wipe.
            Rx(@"(?:destroy|exile) (?:all|each) " + DisenchantNoun),
            // An edict (Pick Your Poison). Not a trigger on their sacrifice (Vengeful Tracker), nor a
            // choice with a land in it, which everybody has to give (Braids, Cabal Minion); "an
            // artifact and a land" forces both (Structural Collapse).
            Rx(OtherPlayer + @"(?<!\bwhenever [\w ]{1,20}) sacrifices?(?![\w ,]{0,40}(?:\bor (?:an? )?land\b|\bland,? or\b))[\w ]{0,20}" + DisenchantNoun),
            Rx(@"\beach other player sacrifices an? " + DisenchantNoun),
            // The edict that exiles (Debt to the Kami).
            Rx(OtherPlayer + @" exiles? an? " + DisenchantNoun),
            // Chosen without a target, by you (Ultimate Magic: Meteor) or by every player (Druid of
            // Purification).
            Rx(@"choose an? [\w ,'\-]{0,30}\bartifacts?\b[^\n]{0,40}destroy (?:the chosen|each permanent chosen)"),
            // A second target after "and" (Sword of Sinew and Steel).
            Rx(@"(?:destroy|exile) [^.\n]{0,60}? and up to \w+ (?:other )?target (?:[\w '\-]{1,14}, )?" + DisenchantNoun),
            // The edict repeated for another noun (Invoke Despair).
            Rx(@"\brepeat this process for an? (?:artifact|enchantment)\b"),
            // The type chosen (Season of Gathering).
            Rx(@"choose (?:artifact|enchantment)[\w ,]{0,25}\. (?:destroy|exile) all permanents of the chosen type"),
            // Shuffled into the library (Cathartic Parting).
            Rx(@"target " + DisenchantNoun + @"[^.\n]{0,40}shuffles? it into"),
            // Put on the bottom of the library (Mystic Repeal). The noun has to be named: any
            // permanent on the bottom is another tag (Eternal Isolation).
            Rx(@"\bput (?:up to \w+ )?target (?:[\w '\-]{1,24}, ){0,2}" + DisenchantNoun + @"[^.\n]{0,20}\bon the bottom of its owner's library"),
        ];

        // A card in a graveyard is no permanent, one (Grave Robbers) or all of a kind (Saprazzan
        // Bailiff). "From" may not stand before "cards": a sweep of the battlefield and the
        // graveyards in one line is read for its battlefield (Decree of Annihilation).
        private static readonly Regex TargetCardInAGraveyard = Rx(
            @"target [^.\n]{0,60}?\bcards?\b[^.\n]{0,60}?from (?:a|an opponent's|your|that player's|their|target player's) graveyard"
            + @"|\b(?:destroy|exile) (?:all|each) (?:(?!\bfrom\b)[\w ,'\-]){0,60}?\bcards?\b[^.\n]{0,20}?from (?:all|each|a|an opponent's|your|that player's|their) graveyards?");

        // Creatures taken in the same breath make it Wipe (Nevinyrral's Disk). The creature an
        // Aura is attached to is not taken (Strip Bare).
        private static readonly Regex SweepsCreaturesToo = Rx(
            @"(?:destroy|exile) (?:all|each)[\w ,'\-]{0,40}(?<!attached to (?:a|an|target) )creatures?\b");

        // A blink (Ghostly Flicker). "Until this leaves the battlefield" is not one: that artifact
        // is gone for good (Mystical Tether).
        private static readonly Regex ExileThatComesBack = Rx(
            @"return (?:it|them|the exiled cards?|that card|those cards)[\w ,'\-]{0,40}to the battlefield");

        // Your own is never an answer (Rats of Rath). After "attached to", "you control" speaks of
        // the creature, not of the Aura (Miracle Worker).
        private static readonly Regex DisenchantsYourOwn = Rx(
            @"(?:destroy|exile) (?:up to \w+ |another |x |\d+ )?target(?:(?!attached to\b)[\w ,'\-]){0,40}you control");

        // The later-chapter form alone is not Disenchant either, ruled 2026-11-25
        // ("Solo Pacify") on The Measure of a Man, which exiles "target nontoken
        // artifact or creature" and gives it back at III. "Until this Saga
        // leaves" stays Disenchant: Vault 13: Dweller's Journey, Disenchant by
        // hand on 2026-10-16, returns two of the exiled and puts the rest on the
        // bottom of their libraries, which is for good (measured: the whole
        // ExileEndsWithTheSaga took Disenchant from it).
        private static readonly Regex SagaGivesTheExiledBack = Rx(ExileReturnedAtALaterChapter);
    }
}
