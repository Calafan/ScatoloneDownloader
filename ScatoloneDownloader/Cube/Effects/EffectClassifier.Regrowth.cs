using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Regrowth"/>: another card of your
    /// graveyard comes back to you as a card to play again.
    /// What counts and what does not, with the cards that settled it, is in
    /// docs/ontology/Regrowth.md; the comments here say only how each rule reads the text.
    /// Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Asked twice: on the card as printed, and again without the returns that are not a rebuy, so a
        // card with another Regrowth on it keeps the tag.
        private static bool IsRegrowth(Card card, string text)
        {
            string yourOwnCards = OpponentsCardsBackToTheirHand.Replace(WithoutItsOwnRecursion(card, text), " ");
            return RegrowthPatterns.Any(p => p.IsMatch(text))
                && RegrowthPatterns.Any(p => p.IsMatch(WithoutTribalRegrowth(yourOwnCards)));
        }

        // Reanimate starts from here as well.
        private static string WithoutItsOwnRecursion(Card card, string text) =>
            WithoutSelfRecursion(card, LandOutOfTheGraveyard.Replace(text, " "));

        // CardAdvantage reads it too: the graveyard is the bigger hand (Harness Infinity). It stands
        // above RegrowthPatterns because the array is built from it.
        private static readonly Regex ExchangesHandAndGraveyard = Rx(@"\bexchange your hand and graveyard\b");

        private static readonly Regex[] RegrowthPatterns =
        [
            // The room before "from" is for the longest list of targets (Reconstruct History). "Unless you
            // return" is the price of keeping the card (Harvest Wurm).
            Rx(@"(?<!unless you )return[\w ,'\-/]{0,180}from[\w ,'\-/]{0,30}graveyards?(?: or [\w ]{0,40})? to[\w ',]{0,20}hand"),
            // One card from there and one creature from the battlefield (Rise // Fall).
            Rx(@"\breturn target [\w ]{0,30}card from a graveyard and target [\w ]{0,40} to their owners' hands"),
            // Every graveyard, beside the battlefield (Soulquake).
            Rx(@"\breturn all [\w ,'\-/]{0,60}\ball [\w ]{0,30}cards in graveyards to their owners' hands"),
            // The instant an Aura holds in a graveyard (Spellweaver Volute).
            Rx(@"\bcopy the enchanted instant card\. you may cast the copy\b"),
            // The hand named before the card (Desecrator Hag). A card put there this turn is a save, which
            // is Protection (No Rest for the Wicked).
            Rx(@"\breturn to your hand [\w ,'\-/]{0,80}cards? (?:in|from) your graveyard(?! that (?:was|were) put there\b[^.\n]{0,30}this turn)"),
            // Out of the exile the card moved it to: by name (The Aesir Escape Valhalla), one at random
            // (Gorex, the Tombshell), or the card a delve exiled (Ethereal Forager).
            Rx(@"cards? from (?:a |your |their )?graveyards?[\s\S]{0,250}return [^.\n]{0,40}\bexiled\b[^.\n]{0,30} to (?:its|their) owners?'?s?'? hands?"
                + @"|cards? from your graveyard[\s\S]{0,250}\bchoose a card at random exiled with [^.\n]{0,30} and put that card into its owner's hand"
                + @"|\bdelve\b[\s\S]{0,200}return [^.\n]{0,40}\bexiled with this [\w ]{1,20} to its owner's hand"),
            ExchangesHandAndGraveyard,
            // A card chosen in your graveyard first, and what happens to it said later, in the order of the
            // lines below:
            // - cast (Conduit of Worlds), or put into the hand when it does not enter (Cosmic Rebirth);
            // - returned by a row of a d20 (Aberrant Mind Sorcerer, Song of Inspiration);
            // - returned a sentence or two later (Deliver Unto Evil);
            // - picked by an opponent (Shrouded Lore);
            // - a permanent card played this turn (Kaldring, the Rimestaff);
            // - the top card, put on top of the library (Guiding Spirit).
            Rx(@"target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,80}\byou may cast that card"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\bput it into your hand"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard, then roll a d20\.[\s\S]{0,200}?\breturn that card to your hand"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\. roll a d20\b[\s\S]{0,200}?\breturn those cards to your hand"
                + @"|target [\w ,'\-/]{0,50}cards? in your graveyard\.[^\n]{0,200}\breturn (?:that card|those cards) to your hand"
                + @"|\bchooses (?:a|an) [\w ,'\-/]{0,40}card in your graveyard\.[^\n]{0,250}?\b(?:return that card to your hand|put the last chosen card into your hand)"
                + @"|\byou may play target [\w ]{0,30}permanent card from your graveyard this turn"
                + @"|the top card of [\w' ]{0,25}graveyard is [^,\n]{0,30}, put that card on top of"),
            // One of two cards (Phyrexian Grimoire), a pile (Split the Spoils), a card on top of the
            // library with no target (Halo-Charged Skaab), and every creature of yours that dies
            // (Mortuary). A card that puts only itself back is not read (Undying Beast).
            Rx(@"cards? of your graveyard\.[^.\n]{0,60}put the other (?:one )?into your hand"
                + @"|from your graveyard[^\n]{0,120}put that pile into your hand"
                + @"|put (?:a|an) [\w ,'\-/]{0,40}cards? from your graveyard on top of your library"
                + @"|\bwhenever an? (?:nontoken )?creature (?:you control )?(?:dies|is put into your graveyard from the battlefield), (?:you may )?put that card on top of your library"),
            // Exiled out of a graveyard and then cast or played, the card or its copy:
            // - out of yours (Kaervek, the Punisher). No colon between the exile and the card, or an exile
            //   paid as a cost would count through an Adventure's reminder (Altar of Bhaal);
            // - out of any graveyard, copied there and then, also in a sentence of its own (Mnemonic
            //   Deluge). A card IN a graveyard "put there this turn" is not read (Reenact the Crime);
            // - exiled as it reaches your graveyard (Mazzy, Truesword Paladin);
            // - cast from among the cards you own exiled with it (Dawnhand Dissident).
            Rx(@"exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from (?:your|each) graveyards?\b[\s\S]{0,200}?"
                + @"(?:you may (?:cast|play) (?!this card)|cast the cop(?:y|ies))"
                + @"|exile[^.\n]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b(?:[^.\n]{0,10}|\.[\s\S]{0,120}?)(?:and )?copy (?:it|them|that card)\b"
                + @"|is put into your graveyard from the battlefield, exile it\.[^\n]{0,60}you may cast that card"
                + @"|exile[^.\n:]{0,80}\bcards?\b[^.\n]{0,80}from a graveyard\b[\s\S]{0,200}?\bcast [^.\n]{0,60}\bfrom among cards you own exiled with\b"),
            // Out of the cards a collect-evidence or escape cost exiled (Kylox's Voltstrider).
            Rx(@"(?:collect evidence|escape)[\s\S]{0,300}cast [^.\n]{0,60}from among cards exiled with (?:it|this)"),
            // On top of a library, a hand one turn late. Not the bottom, which is graveyard hate (Barkform
            // Harvester), and not an opponent's graveyard (Misinformation).
            Rx(@"put (?:up to |any number of )?(?:\w+ )?target[\w ,'\-/]{0,40}cards? (?:from|in)"
                + @"[\w ,'\-/]{0,30}(?<!an opponent's )graveyard[\w ,'\-/]{0,20}on top of"),
            // Another card cast out of a graveyard. The guards keep out, in order: a trigger or a condition
            // that only watches a cast (Neerdiv, Laboratory Drudge); the card casting itself; a keyword's
            // reminder (Deeproot Historian); a cost reduced "for each" card there. "That player's" and
            // "their" graveyard are not read, being an opponent's (Tinybones, the Pickpocket).
            Rx(@"(?<!whenever you )(?<!you've )(?:may )?cast (?!this card\b|this spell\b|it\b)"
                + @"(?!cards with (?:retrace|flashback|escape|harmonize|jump-start|mayhem)\b)"
                + @"(?!(?:[\w ,'\-/]{0,40})?for each)[\w ,'\-/]{0,50}(?:spells?|cards?)\b[\w ,'\-/]{0,80}? "
                + @"from (?:among )?(?:cards in )?(?:your|a|any) graveyard"),
            // A second cast given to the cards there: to a target, to each of yours by keyword (Past in
            // Flames) or spelled out (Kethis, the Hidden Hand), and in every graveyard (Otaria).
            Rx(@"target[\w ,'\-/]{0,50}cards? in (?:your|a) graveyard gains? "
                + @"(?:flashback|escape|harmonize|jump-start)"),
            Rx(@"(?:each|all|any number of) [\w ,'\-/]{0,40}cards? in your graveyard (?:ha(?:s|ve)|gains?) "
                + @"(?:flashback|escape|harmonize|mayhem|""you may play this card from your graveyard)"
                + @"|\b(?:instant|sorcery|instant and sorcery) cards in graveyards (?:ha(?:s|ve)|gains?) flashback"),
        ];

        // A land back onto the battlefield rebuilds a mana base (Will of the Sultai); it can be Ramp.
        private static readonly Regex LandOutOfTheGraveyard = Rx(
            @"land cards? (?:from|in)[\w ,'\-/]{0,30}graveyard[\w ,'\-/]{0,20}(?:on)?to the battlefield[^\n.]{0,40}");

        // The card's ways of bringing ITSELF back, which are neither tag (Hammer of Bogardan, Helbrute).
        // SELFNAME stands for the card's own name.
        private static readonly Regex SelfRecursionWording = Rx(
            @"[^.\n]*returns? (?:this card|this creature|this permanent|this Aura|SELFNAME) from (?:your|its owner's) graveyard to "
            + @"(?:the battlefield|your hand|its owner's hand)[^.\n]*"
            // Through a token it leaves behind too (Deathpact Angel).
            + @"|[^.\n]*\breturns? (?:a |all |target )?cards? named SELFNAME from (?:your|their) graveyard to the battlefield[^.\n]*"
            + @"|^(?:unearth|escape|sarcophagus|embalm|eternalize)\b[^\n]*"
            + @"|[^.\n]*you may cast (?:this card|SELFNAME) from your graveyard[^.\n]*"
            + @"|[^.\n]*when (?:this creature|SELFNAME) dies[^.\n]{0,80}return it to the battlefield[^.\n]*",
            RegexOptions.Multiline);

        private static string WithoutSelfRecursion(Card card, string text)
        {
            string name = Regex.Escape(ShortName(card));
            string pattern = SelfRecursionWording.ToString().Replace("SELFNAME", name.Length > 0 ? name : "(?!)");
            return Regex.Replace(text, pattern, " ", SelfRecursionWording.Options);
        }

        // An Arcane card is no tribe: any deck can play one (Hana Kami).
        private static readonly Regex TribalCardForRegrowth = new(
            @"(?!Arcanes?\b)" + TribalCardWording, RegexOptions.CultureInvariant);

        // The types that open a tribal return to every deck: "an artifact or Human spell" (Arcade
        // Gannon), "legendary or Rat card" (Nashi, Moon's Legacy).
        private static readonly Regex APlainTypeBesidesTheTribe = new(
            @"\b(?:creature|land|planeswalker|artifact|legendary) (?:cards?\b|or\b)", RegexOptions.CultureInvariant);

        // The sentences the tribe is looked for in: a return to the hand, a cast out of a graveyard, or
        // one from among the exiled cards you own (Intrepid Paleontologist).
        private static readonly Regex IntoYourHandOrAGraveyard = new(
            @"\b(?:to|into) (?:your|its owner's|their owner's) hand\b|\bgraveyards?\b|\bcards you own exiled with\b", RegexOptions.CultureInvariant);

        // The text without the sentences only a creature type can use (Elderfang Ritualist). Regrowth
        // alone: a tribal return to the battlefield is WithoutTribalRecursion's.
        private static string WithoutTribalRegrowth(string text) =>
            OneSentence.Replace(text, sentence =>
                IntoYourHandOrAGraveyard.IsMatch(sentence.Value) && TribalCardForRegrowth.IsMatch(sentence.Value)
                    && !APlainTypeBesidesTheTribe.IsMatch(TribalCardForRegrowth.Replace(sentence.Value, " ")) ? " " : sentence.Value);

        // The opponent is handed their own card back (Shieldmage Advocate).
        private static readonly Regex OpponentsCardsBackToTheirHand = Rx(
            @"\breturn [\w ,'\-/]{0,60}from an opponent's graveyard to their hands?\b");
    }
}
