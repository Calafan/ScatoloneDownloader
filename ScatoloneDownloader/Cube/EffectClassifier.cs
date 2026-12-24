using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// First-pass, rule-based auto-classifier: reads a card's rules text (plus its
    /// keyword abilities) and PROPOSES a set of <see cref="CardEffect"/> flags. It
    /// is deliberately heuristic and precision-leaning — a card can match several
    /// rules (the flags are OR-combined), and a miss is fine because a human
    /// confirms every suggestion in the tagger (the classifier never stamps
    /// <c>reviewedAt</c>). The rule table is a plain list of
    /// <c>(effect, regex...)</c> so it is easy to extend as gaps surface; each
    /// pattern is matched against the oracle text as printed; most patterns are built
    /// with <c>Rx</c> (which adds IgnoreCase), a few with <c>new Regex</c> are case-sensitive on purpose.
    /// Not an oracle of truth — a starting point that turns "tag 30k from scratch"
    /// into "review suggestions".
    /// </summary>
    internal static partial class EffectClassifier
    {
        private static Regex Rx(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static Regex Rx(string pattern, RegexOptions extra) =>
            new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | extra);

        // Mill has to name SOMEBODY ELSE'S library. A bare "mill three cards" is
        // you filling your own graveyard, which is fuel for whatever the card
        // does next (Ooze Patrol's counters, Fell Gravship's recursion) rather
        // than an attack on anybody — the reading settled on 2026-09-15, and the
        // one that makes the tag mean "this is how the deck mills somebody out".
        // Measured against 5035 reviewed cards it is decisive: the old bare-verb
        // rule fired on 79 cards and was wrong on 51 of them; this one fires on
        // 28 and is wrong on none.
        //
        // The run between the player and the verb is what admits "an opponent
        // WOULD mill", "each player MAY mill" and "any number of target players
        // EACH mill". "Mill" only became keyword wording in 2021 and Oracle
        // text has been rewritten with it since: the spelled-out form survives
        // only with the victim in front of the verb (Cellar Door, Eye Collector,
        // Aether Syphon), which keeps its own pattern in MillPatterns; the
        // verb-first one was removed on 2026-11-24, at 0 of 32580 store cards.
        //
        // Naming the victim also SUBSUMES the old cost guard, which existed to
        // drop Deep Spawn's "unless you mill two cards" and Millikin's
        // "{T}, Mill a card:". Both are things a card does to itself, so neither
        // matches any more and the guard is gone.
        private const string OtherPlayer =
            @"(?:target player|target opponent|each opponent|an opponent|that player|each player"
            + @"|defending player|its controller|opponents?)";

        /// <summary>Every way the game names a FACE as the thing damage lands
        /// on. "Any target" is in it because a card that may point at a player
        /// is Burn as well as Removal, which is the ruling Burn has carried
        /// since 2026-09-15.</summary>
        private const string BurnTarget =
            @"(?:any (?:other )?target|target player|target opponent|each player|each opponent"
            + @"|each other (?:player|opponent)|that player|defending player|the player|them"
            + @"|each of (?:up to )?(?:[\dX]+|\w+) targets|the controller of|its controller"
            // 2026-10-14: Chandra, Hope's Beacon's "each of UP TO TWO targets"
            // and Invasion of Regatha's "another target BATTLE OR opponent".
            + @"|(?:another )?target battle or opponent"
            // 2026-10-16: Aurelia, the Law Above's "to each of your opponents".
            + @"|each of your opponents"
            // 2026-10-23: Coalborn Entity's "target creature token, player, or
            // planeswalker".
            + @"|target creature token, player"
            // 2026-11-05: a player in an "EACH OF UP TO" list of separate targets,
            // "it deals 1 damage to each of up to one target creature, up to one
            // target player, and/or up to one target planeswalker" (Volatile
            // Arsonist, Burn by hand, reviewed 11-05), read under the Coalborn
            // Entity / Soulfire Eruption rulings above. Family of one by wording.
            + @"|each of up to \w+ target [\w ]{1,20}, up to \w+ target player"
            // 2026-11-05: the player a card CHOSE earlier, "choose another target
            // player. The Lord of Pain deals damage equal to that spell's mana value
            // to the chosen player" (Burn by hand, reviewed 10-26). Family: 3 cards
            // deal damage to "the chosen player" (Saskia the Unyielding and Stuffy
            // Doll, unreviewed, gain Burn); Sawhorn Nemesis (reviewed, untagged)
            // only DOUBLES damage dealt to the chosen player and never matches.
            + @"|the chosen player"
            // 2026-11-10, two faces the list did not name, each tagged Burn by hand
            // on 11-06 and a family of one: "UP TO ONE target player" on a loyalty
            // ability that comes again (Chandra, Dressed to Kill's +1), and "an
            // opponent CHOSEN AT RANDOM" (Zaffai, Thunder Conductor's 10 damage).
            + @"|up to one target (?:player|opponent)|an opponent chosen at random"
            // 2026-12-08: Oath of Mages' "The first
            // player may have this enchantment deal 1 damage to THE SECOND
            // PLAYER", every upkeep, Burn by hand on 12-06 (a point that comes
            // again). Family of one: Cruel Entertainment names "the second
            // player" and deals no damage.
            + @"|the second player)";

        /// <summary>The players a life-loss clause can name, with room for the
        /// relative clause the modern templating puts between the subject and
        /// the verb — "each opponent WHO DOESN'T loses 2 life" (Fandaniel),
        /// "each opponent sacrifices a creature of their choice AND loses 3
        /// life" (Summon: Anima), "each player WHO OWNS A SPELL YOU CAST THIS
        /// WAY loses life equal to its mana value" (Kefka). A clause opened by
        /// "who" or "dealt" may run longer (Gollum, Obsessed Stalker's "each
        /// opponent DEALT COMBAT DAMAGE THIS GAME BY A CREATURE NAMED …", 2026-10-14);
        /// widening every subject to 90 instead reached Scarring Memories'
        /// "sacrifices …, discards a card, and loses 3 life", then untagged and
        /// ruled Burn on 2026-10-23 — that list has a rule of its own in the
        /// Burn table, so the subjects stay at 45. "Its
        /// OWNER" joined the same day, for a spell cast from an opponent's
        /// library (The Ruinous Powers). "Half their life" is read apart, with a
        /// narrower subject list — see the Burn table.</summary>
        private const string LosesLifeSubject =
            @"(?:each opponent|target opponent|target player|that player|that opponent|each player"
            + @"|its controller|its owner|they|defending player|the chosen player|that spell's controller"
            // 2026-11-29 (A, "Burn, come ogni punitore", asked on Revenge of
            // Ravens): the controller of the creature that attacks you, blocks or
            // dies is a face. Revoked that afternoon on Baneblade Scoundrel and
            // ruled again the same session, narrower: "se è grande o ripetuto e
            // non su attacco o blocco specifico" — never on the card's OWN combat,
            // see OwnCombatPunisher.
            + @"|that creature's controller)"
            + @"(?: (?:who|dealt)\b[\w ,'-]{0,90}|[\w ,'-]{0,45})\b";

        // The subjects that make an effect land on something OTHER than the card
        // writing it. Looked for in the text preceding a Buff/Protection match on
        // the same line — see Beneficiary and AimsOnlyAtItself.
        //
        // "<noun> you control" has to stay open-ended: the beneficiary is any
        // type line the card cares to name (Wizards, Merfolk, creature tokens,
        // permanents). The stop-word list is what keeps that from swallowing the
        // subordinate clause in "As long as you control an artifact, this
        // creature gets +2/+0", where the card is still only pumping itself.
        // The card talking about itself. Modern oracle text says "this creature";
        // older printings repeat the card's name, which is handled separately
        // because it is per-card data rather than a pattern.
        private static readonly Regex SelfReference = Rx(
            @"\bthis (?:creature|permanent|card|artifact|enchantment|land|token|spell|planeswalker|vehicle|equipment)\b");

        // "X gains hexproof", "creatures with power 2 or less have shroud": a
        // grant verb means SOMETHING is being given the ability, which is enough
        // to keep the tag even when the subject is not vocabulary we recognise.
        private static readonly Regex GrantVerb = Rx(@"\b(?:gains?|have|has|becomes?)\b");

        // A triggered ability's condition, up to the comma that ends it. What
        // the trigger WATCHES is never what the effect lands on, however much
        // it reads like a beneficiary. See AimsOnlyAtItself for why this is
        // stripped for one of that method's two questions and not the other.
        //
        // "AS LONG AS" is such a condition too (read 2026-11-05, Hungry
        // Ridgewolf: "As long as you control ANOTHER Wolf or Werewolf, this
        // creature gets +1/+0" was read as a pump for somebody else, and the
        // reviewed card is untagged by the self-pump ruling of 2026-09-18, "a
        // creature that pumps only itself has a stat line, not an effect").
        // The condition is stripped for the BENEFICIARY question only, so
        // "as long as enchanted creature is red, it gets" has no self-reference
        // in front of it and keeps its tag.
        private static readonly Regex TriggerClause = Rx(
            @"(?:whenever|when|at the beginning of|as long as)\b[^,\n]{0,160},");

        // "Loses ALL ABILITIES" names nobody: Monument to Perfection "becomes a
        // 9/9 … loses all abilities, and gains indestructible" shields itself
        // (2026-10-16).
        // A type "of your choice" is the chosen type said the other way, no
        // tribe since 2026-10-30: Tribal Forcemage's "When this creature is
        // turned face up, creatures of the creature type of your choice get
        // +2/+2" pumps them, not itself (read 2026-12-20).
        private static readonly Regex Beneficiary = Rx(
            @"\b(?:target|another|other|each|all(?! abilities\b)|enchanted|equipped|chosen|type of your choice|"
            // "that creature" is the beneficiary a second sentence refers back to:
            // "Gain control of target creature ... that creature gets +2/+0".
            // …and the TYPE the card just named, which the four nouns above do
            // not cover: Reckless Velocitaur pumps "that Mount or Vehicle", and
            // its own trigger says "this creature", so without this the trigger
            // vouches for an effect that lands somewhere else. Added 2026-09-21.
            + @"that (?:creature|permanent|player|token|card|mount|vehicle|equipment|aura|land"
            + @"|artifact|enchantment|planeswalker|\w+ or \w+)|"
            // "attacking" has to MODIFY the beneficiary ("attacking red creatures
            // get +2/+0") — bare, it is just as often the card's own state, as in
            // "As long as this creature is attacking, it gets +2/+0".
            + @"(?:attacking|blocking) (?:[\w-]+ ){0,3}(?:creatures?|permanents?|tokens?)|"
            + @"(?!(?:as|if|unless|while|when|whenever|though|although|because|that|and|or|but|long)\b)\w+ you control)\b");

        /// <summary>Keyword abilities that map directly to an effect regardless of
        /// oracle wording (e.g. an "Indestructible" creature with no rules text).</summary>
        private static readonly Dictionary<string, CardEffect> KeywordEffects = new(StringComparer.OrdinalIgnoreCase)
        {
            ["hexproof"] = CardEffect.Protection,
            ["shroud"] = CardEffect.Protection,
            ["indestructible"] = CardEffect.Protection,
            ["ward"] = CardEffect.Protection,
            ["protection"] = CardEffect.Protection,
            ["detain"] = CardEffect.Pacify,
        };

        /// <summary>The line every ante card opens with. See the veto at the top
        /// of <see cref="Classify"/> for why it answers for the whole card.</summary>
        private static readonly Regex PlayedForAnte = Rx(@"if you're not playing for ante");

        /// <summary>A Lieutenant line, ability word to end of line. See the
        /// veto at the top of <see cref="Classify"/>.</summary>
        private static readonly Regex LieutenantAbility = Rx(@"^lieutenant — [^\n]*", RegexOptions.Multiline);

        /// <summary>A CLEAVE card, by its keyword line, and the words in square
        /// brackets that paying the cleave cost removes, with the space before
        /// them. See the reading at the top of <see cref="Classify"/>.</summary>
        private static readonly Regex CleaveKeyword = Rx(@"^cleave\b", RegexOptions.Multiline);

        private static readonly Regex CleaveWords = Rx(@" ?\[[^\]\n]*\]");

        private static readonly Regex CleaveBracket = Rx(@"[\[\]]");

        /// <summary>The OVERLOAD line with its reminder, and the word it
        /// changes. See <see cref="WithTheOverloadCast"/>.</summary>
        private static readonly Regex OverloadLine = Rx(@"^overload \{[^\n]*change ""target"" in its text to ""each\.""\)", RegexOptions.Multiline);

        private static readonly Regex TargetWord = Rx(@"\btarget\b");

        /// <summary>The text with the spell cast for its OVERLOAD cost added
        /// after it, "target" read as "each" in every line above the overload
        /// line; the text itself when it has none. Asked of the Wipe patterns
        /// only, ruled 2026-11-29 ("Sì, Wipe"): Damn was Removal and Wipe by
        /// hand, Winds of Abandon Removal alone, the same day.</summary>
        private static string WithTheOverloadCast(string text)
        {
            Match overload = OverloadLine.Match(text);
            if (!overload.Success)
            {
                return text;
            }

            return text + "\n" + TargetWord.Replace(text[..overload.Index], "each");
        }

        /// <summary>The front type line of a card nobody casts: a token, a
        /// dungeon, an emblem or a designation ("Card"). See the veto at the
        /// top of <see cref="Classify"/>.</summary>
        private static readonly Regex ReferenceCard = Rx(@"^(?:token|dungeon|emblem|card)\b");

        /// <summary>Proposes the effect flags for a card from its
        /// <see cref="Card.OracleText"/> and <see cref="Card.Keywords"/>. Returns
        /// <see cref="CardEffect.None"/> when nothing matches (leave it untagged).</summary>
        internal static CardEffect Classify(Card card)
        {
            CardEffect result = CardEffect.None;

            string text = card.OracleText ?? string.Empty;

            // An ANTE card carries no tags at all. This is not a reading of what
            // the card does — Contract from Below really does draw seven — but of
            // what the cube is: the first line of every one of them says to take
            // it out of the deck before playing, so none of them is ever cast and
            // none of their effects ever happens. Measured 2026-09-21 and it is
            // unanimous: nine of them are reviewed, and all nine are untagged.
            if (PlayedForAnte.IsMatch(text))
            {
                return CardEffect.None;
            }

            // A printed ROLE token is the same: the reference card for a token
            // another card makes, never cast. Its +1/+1 is the Buff of the card
            // that makes it (GivesARole). Five reviewed, all five untagged
            // (Monster // Sorcerer, Wicked // Cursed, …; 2026-10-14).
            // So is every other reference card the library keeps, measured
            // 2026-10-23: the tokens (Treasure, Blood, Map), the dungeons, the
            // emblem of The Ring and the designations (The Monarch, City's
            // Blessing). 29 reviewed, all 29 untagged, and 16 of them had
            // proposals — Treasure's Ramp is the Ramp of the card that makes it.
            // The CardAdvantage rule for a printed Token card that draws as it
            // enters (2026-10-16) went with this veto: it read the token
            // printing of Sicarian Infiltrator, which the store held until the
            // set-aware re-key of 2026-10-20 put the card itself in its place.
            if (ReferenceCard.IsMatch(card.TypeLine ?? string.Empty))
            {
                return CardEffect.None;
            }

            // A LIEUTENANT ability works only while you control your commander,
            // and a cube game has none, so for this cube the line is not on the
            // card at all. Ruled 2026-10-15 for every tag ("mai conta, per nessun
            // tag"), after Ironwill Forger was found tagged Tokens by hand for
            // its Lieutenant myriad and Siege-Gang Lieutenant untagged for its
            // Lieutenant Goblins. The card is asked again without the line.
            if (LieutenantAbility.IsMatch(text))
            {
                return Classify(new OneAbility(card, LieutenantAbility.Replace(text, " ")));
            }

            // A CLEAVE card is read both ways, ruled 2026-11-08 for every tag
            // ("cleave pagato, ogni tag"): with the words in square brackets, as
            // printed, and without them, as cast for the cleave cost; it keeps
            // what either reading earns. Alchemist's Retrieval's "Return target
            // nonland permanent [you control]" is an Unsummon cleaved, and Wash
            // Away, the one reviewed cleave card with a tag, was already Counter
            // by hand for "Counter target spell" whoever cast it. Neither reading
            // has a bracket left, so neither comes back here.
            if (CleaveKeyword.IsMatch(text) && CleaveWords.IsMatch(text))
            {
                return Classify(new OneAbility(card, CleaveBracket.Replace(text, string.Empty)))
                    | Classify(new OneAbility(card, CleaveWords.Replace(text, string.Empty)));
            }

            // A creature dealt at least its toughness dies of it, so the
            // trigger fires once: read as "When" (DiesOfTheDamageItTriggersOn,
            // Innocent Bystander, 2026-11-10).
            if (DiesOfTheDamageItTriggersOn(card, text))
            {
                return Classify(new OneAbility(card, DealtItsToughnessOrMore.Replace(text, "When $1")));
            }

            if (text.Length > 0)
            {
                foreach ((CardEffect effect, Regex[] patterns) in Rules)
                {
                    foreach (Regex pattern in patterns)
                    {
                        if (pattern.IsMatch(text))
                        {
                            result |= effect;
                            break;
                        }
                    }
                }
            }

            // An OVERLOAD spell is a sweeper when cast for the overload cost:
            // "destroy target creature" becomes "destroy each creature" (Damn),
            // ruled 2026-11-29 ("Sì, Wipe"). Removal stays, from the printed
            // text. Only Wipe is asked; the vetoes below read the same text.
            string sweptText = WithTheOverloadCast(text);
            if (sweptText != text && WipePatterns.Any(p => p.IsMatch(sweptText)))
            {
                result |= CardEffect.Wipe;
            }

            if (card.Keywords != null)
            {
                foreach (string keyword in card.Keywords)
                {
                    if (keyword != null && KeywordEffects.TryGetValue(keyword, out CardEffect kwEffect))
                    {
                        result |= kwEffect;
                    }
                }
            }

            // An INSTANT that ends the turn takes their spell off the stack. See
            // EndsTheTurn. Before the ritual rider below, which asks for Counter.
            if (EndsTheTurn.IsMatch(text)
                && (card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase))
            {
                result |= CardEffect.Counter;
            }

            // A land tapping for its own mana is not Ramp (it is just a land —
            // structural, tracked by MacroType). Its ManaFixing, if any, still stands.
            if (card.MacroType == MacroType.Land)
            {
                result &= ~CardEffect.Ramp;

                // …unless it makes more mana than it costs, every turn. See
                // LandTapsForMoreThanOne (Combat.cs) for why the self-sacrificing
                // ones stay out.
                // Entering tapped is deliberately NOT asked here, though it is
                // asked of the sacrifice-for-mana rule below. Tried on
                // 2026-09-18 to catch Teferi's Isle and reverted: it took the
                // five Karoo lands with it, then still Ramp. Teferi's Isle is
                // caught since 2026-09-29 by its PHASING instead, and the
                // Karoos since 2026-10-13 by the land they hand back — see
                // LandThatDoesNotGainEveryTurn.
                // …or counts the board for it, or saves it up (LandCountsTheBoard,
                // StorageLand, 2026-12-08).
                if ((LandTapsForMoreThanOne.IsMatch(text) || LandCountsTheBoard.IsMatch(text) || StorageLand.IsMatch(text))
                    && !LandThatDoesNotGainEveryTurn.IsMatch(text))
                {
                    result |= CardEffect.Ramp;
                }

                // …or sacrifices itself for two lands. See LandFetchesTwoLands.
                if (LandFetchesTwoLands.IsMatch(text))
                {
                    result |= CardEffect.Ramp;
                }
            }

            // …and so is the LAND FACE of a modal double-faced card. See
            // WithoutALandFace. The table's tap rule is asked again without it.
            string nonLandText = WithoutALandFace(card, text);
            if (nonLandText != text && result.HasFlag(CardEffect.Ramp) && !TapAddsMana.IsMatch(nonLandText))
            {
                result &= ~CardEffect.Ramp;
            }

            // Added AFTER the land strip, because Crystal Vein is a land and is
            // exactly the card this rule is for. See SacrificesForMana (Combat.cs).
            // A spell's mana counts when it is the spell's point, not when it
            // rides on an answer. See SpellAddsMana, AnswersARitualRidesOn and
            // ManaAfterADestroy.
            // A land sacrificing something else for one mana is not asked. See
            // LandSacrificesAnotherForOne.
            bool spell = card.MacroType == MacroType.Spell;
            // Nor is the reminder of a Gold token, whose mana is the token's; the activated abilities
            // below are asked without it too (The First Iroan Games).
            string sacrificedFor = TreasureReminderText.Replace(
                card.MacroType == MacroType.Land ? LandSacrificesAnotherForOne.Replace(text, " ") : text, " ");
            if ((SacrificesForMana.IsMatch(sacrificedFor) || RitualAddsMana.IsMatch(SagaChapterLine.Replace(text, " "))
                    || (spell && SpellAddsMana.IsMatch(Quoted.Replace(Parenthetical.Replace(text, " "), " "))))
                && !LandEntersTapped.IsMatch(text)
                && !(spell && ((result & AnswersARitualRidesOn) != CardEffect.None || ManaAfterADestroy.IsMatch(text))))
            {
                result |= CardEffect.Ramp;
            }

            // The eight families ruled 2026-09-18, all after the land strip for
            // the same reason. Each is documented on its own pattern in Combat.cs.
            // A trigger or a grant the card cannot fire itself is asked
            // without it (OnSomebodyElsesExplore, GrantedToTokens).
            // The table's tap rule is asked again without the grant, as it is
            // without a land face above. One mana granted to lands is blanked
            // the same way (OneManaGrantedToLands).
            string ownMana = OneManaNotASource.Replace(OneManaGrantedToLands.Replace(
                MakesTokens.IsMatch(nonLandText) ? nonLandText : GrantedToTokens.Replace(nonLandText, " "), " "), " ");
            if (ownMana != nonLandText && result.HasFlag(CardEffect.Ramp) && !TapAddsMana.IsMatch(ownMana))
            {
                result &= ~CardEffect.Ramp;
            }

            string ownLandDrops = OnSomebodyElsesExplore.Replace(text, " ");

            if (CostsLessToCast.IsMatch(TribalCostReduction.Replace(CostsLessForItself.Replace(text, " "), " "))
                || (card.MacroType != MacroType.Land && ActivatedManaAbility.IsMatch(TreasureReminderText.Replace(ownMana, " ")))
                || (card.MacroType != MacroType.Land && NonlandTapsAsALand.IsMatch(text))
                || ExtraLandDrop.IsMatch(text)
                || (ManaMultiplier.IsMatch(text) && !ManaOnlyForUpkeep.IsMatch(text))
                || (card.MacroType == MacroType.Land && LandPutsItselfFromHand.IsMatch(text))
                || (card.MacroType != MacroType.Spell
                    && Quoted.Replace(text, " ").Split('\n').Any(line => TriggeredMana.IsMatch(line) && (!OnAnAttack.IsMatch(line) || AttackManaKeptTheTurn.IsMatch(line))))
                || (card.MacroType != MacroType.Spell && ModeAddsManaOnATrigger.IsMatch(text))
                || LandFromHandToPlay.IsMatch(ownLandDrops)
                || UntapsLands.IsMatch(text)
                || TheirLandsTappedForYou.IsMatch(text)
                || (card.MacroType != MacroType.Land
                    && LandOntoTheBattlefield.IsMatch(ownLandDrops)
                    && !LandForSomebodyElse.IsMatch(text) && !PaysALandForTheLand.IsMatch(text)
                    && !SwapsLandsForLands.IsMatch(text) && !LandOutOfTheirHand.IsMatch(text))
                || LandsBackAfterFillingTheGraveyard.IsMatch(text)
                || (MakesAPowerstone.IsMatch(text) && !PowerstoneForSomebodyElse.IsMatch(text))
                || TreasureAlsoRamps(text)
                || ActivatedManaTokenMaker.IsMatch(text)
                || ManaRichToken.IsMatch(text)
                || ManaKeptForGood.IsMatch(text))
            {
                result |= CardEffect.Ramp;
            }

            // …and mana that costs mana adds nothing. Late, so it can withdraw
            // the tag whichever rule above granted it, and asked of the whole
            // card so that one free ability elsewhere keeps it.
            // The one mana GRANTED to lands is not a line of the card's own mana
            // (Mystic Skull's paid tap beside "Lands you control have '{T}: Add
            // one mana of any color'", ruled 2026-11-24, see EveryManaAbilityIsPaidAndPoor).
            if (result.HasFlag(CardEffect.Ramp) && EveryManaAbilityIsPaidAndPoor(OneManaGrantedToLands.Replace(text, " ")))
            {
                result &= ~CardEffect.Ramp;
            }

            // …nor a card typed Treasure cracking itself. See TreasureItself;
            // the card is asked again without that line.
            if (result.HasFlag(CardEffect.Ramp) && IsATreasure(card) && TreasureItself.IsMatch(text)
                && !Classify(new OneAbility(card, TreasureItself.Replace(text, " "))).HasFlag(CardEffect.Ramp))
            {
                result &= ~CardEffect.Ramp;
            }

            // …nor a land of yours traded for one land token. See LandTokenForYourLand.
            if (LandTokenForYourLand.IsMatch(text))
            {
                result &= ~CardEffect.Ramp;
            }

            // Protection is an INTERACTION you hold up, not a property a card
            // happens to have. A creature printed with hexproof protects only
            // itself, passively, and answers nothing; Mother of Runes protects
            // whatever needs it, in response, on the turn it matters. Only the
            // second is what the tag is for, so the vocabulary above has to clear
            // a timing gate before it counts.
            // Asked of the LINE the shield sits on since 2026-09-28; see HeldUp.
            // An Aura's or an Equipment's shield for its own creature is not
            // asked at all, see WithoutAWornShield, and nor is one on a creature
            // the card destroys at the next end step (ShieldForTheDoomed); every
            // Protection reading below reads the same text.
            string protectable = ShieldForTheDoomed.Replace(WithoutAWornShield(card, text), " ");

            if (result.HasFlag(CardEffect.Protection) && !ProtectionPatterns.Any(p => HeldUp(card, protectable, p)))
            {
                result &= ~CardEffect.Protection;
            }

            // …and not a shield for one TRIBE, nor one being TAKEN AWAY. Blanked
            // and asked again, so a card that shields a tribe on one line and
            // anybody on another keeps the tag. See the two patterns.
            if (result.HasFlag(CardEffect.Protection))
            {
                string shields = ShieldForThePlayerAlone.Replace(
                    TakesAShieldAway.Replace(ShieldForATribe.Replace(protectable, " "), " "), " ");

                if (shields != protectable && !ProtectionPatterns.Any(p => HeldUp(card, shields, p)))
                {
                    result &= ~CardEffect.Protection;
                }
            }

            // Tokens is the third reading of the same question the Mill rule
            // asks — what does this card do, and for whom. A Clue or a Treasure
            // is a resource handed over in passing, and a Spirit handed to the
            // creature's OWNER (Afterlife) is a body for the other side, so
            // neither earns the tag that means "this deck goes wide". Written as
            // a guard rather than as more regexes because the evidence sits
            // anywhere on the card, not next to the verb.
            // A body on a tribe's trigger the card cannot set off by itself is
            // somebody else's doing too (2026-10-27, BlankTribalBodyTriggers).
            // A token copy of the card ITSELF, when the card is no creature, is no
            // body either (WithoutASelfCopyOfANoncreature, 2026-11-24).
            string ownBodies = WithoutASelfCopyOfANoncreature(
                card, EveryPlayersOwnCreation.Replace(BlankTribalBodyTriggers(card, text), "each player"));
            if (result.HasFlag(CardEffect.Tokens)
                && !MakesACreatureBody(WhatSomebodyElseCreates.Replace(ownBodies, " ")))
            {
                result &= ~CardEffect.Tokens;
            }

            // Added after the guard, not inside TokenPatterns, because these
            // wordings never say "token" at all and so have nothing for the
            // creature-token check to read. Earthbend and the animated land are
            // here by the 2026-09-15 ruling, reaffirmed 2026-09-19 after the
            // hand tags were found split 21 to 14 on the identical wording —
            // none of the tagged ones makes a real token, so the split was an
            // inconsistency rather than a distinction, and the ruling settles it.
            if (Earthbend.IsMatch(text) || LandsBecomeCreatures.IsMatch(text)
                || MakesABodyByKeyword.IsMatch(text) || AnimatesANoncreature.IsMatch(text)
                || SelfAnimates.IsMatch(text) || FaceDownBodiesFromALibrary.IsMatch(text)
                || AnimatesAnArtifact.IsMatch(text)
                || AmassesAnArmy.IsMatch(Parenthetical.Replace(text, " "))
                || FaceDownFromYourSide.IsMatch(Parenthetical.Replace(text, " "))
                || CopiesYourCreatureSpell.IsMatch(Parenthetical.Replace(ownBodies, " "))
                || (FrontFaceIsACreature(card) && StormCopiesBecomeTokens.IsMatch(text))
                || (!FrontFaceIsACreature(card) && NoncreatureCastFaceDown.IsMatch(Parenthetical.Replace(text, " ")))
                || Incubates.IsMatch(text))
            {
                result |= CardEffect.Tokens;
            }

            // …and taken back off a CREATURE that makes one or two bodies,
            // once. Ruled 2026-09-24; see OnlyAFewBodiesOnce. Last among the
            // Tokens rules so it can withdraw whichever of them granted the tag.
            // The FRONT face is asked, not MacroType: MacroType reads the whole
            // type line, so a Saga or a Sidequest that transforms into a
            // creature ("Enchantment // Creature — Bird") would count as one,
            // and the card you cast is the enchantment.
            // Nor when the bodies come from an instant or sorcery face (an
            // Adventure, an Omen, a modal back), which counts on its own
            // (SpellFaceMakesABody).
            if (result.HasFlag(CardEffect.Tokens) && FrontFaceIsACreature(card) && OnlyAFewBodiesOnce(ownBodies)
                && !SpellFaceMakesABody(card, ownBodies))
            {
                result &= ~CardEffect.Tokens;
            }

            // Removal's two blind spots, added after the table because both need
            // to look at the whole card rather than one sentence.
            // A target that is a creature on the battlefield OR a card in a
            // graveyard (Savior of Ollenbock) is only half a graveyard target:
            // see BattlefieldOrGraveyard.
            if (KillsAcrossCommas.IsMatch(HauntingACreature.Replace(text, " ")) && !ReturnsItToPlay.IsMatch(text)
                && !TargetsAGraveyard.IsMatch(BattlefieldOrGraveyard.Replace(text, "creature from the battlefield")))
            {
                result |= CardEffect.Removal;
            }

            if (DamageEqualTo.IsMatch(text))
            {
                result |= CardEffect.Removal;
            }

            // A shrink that takes toughness off one named creature. See the two
            // patterns in Combat.cs (ShrinksOneCreature, ShrinkCounters) for why the zero
            // and the single target both matter.
            if (ShrinksOneCreature.IsMatch(text) || ShrinkCounters.IsMatch(text))
            {
                result |= CardEffect.Removal;
            }

            // Late, so it can take the tag back off whatever granted it: a card
            // that can only answer what is already blocking it. See
            // OnlyWhatIsInCombatWithIt in Combat.cs; nothing else on these cards points outward.
            if (result.HasFlag(CardEffect.Removal) && OnlyWhatIsInCombatWithIt.IsMatch(text))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor damage to the creature that attacks you. See
            // DamageToWhatAttacksYou; the card is asked again without it.
            if (result.HasFlag(CardEffect.Removal) && DamageToWhatAttacksYou.IsMatch(text)
                && !Classify(new OneAbility(card, DamageToWhatAttacksYou.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …and the same question asked of whose creature it is. Every aimed
            // clause on the card is read, and the tag only comes off when ALL of
            // them point at your own creature or at a graveyard — a card that
            // kills one of theirs and blinks one of yours keeps it. And the card
            // is asked again without those clauses, so a tag earned by DAMAGE
            // somewhere else stays: Immersturm blinks any creature and also
            // turns every creature that enters into a bite (2026-10-14).
            if (result.HasFlag(CardEffect.Removal) && OnlyAnswersNobody(text)
                && !Classify(new OneAbility(card, AimedAtACreature.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor a SPELL whose damage waits on the next spells you cast. See
            // SpellDamageOnYourNextCasts; the card is asked again without it.
            if (result.HasFlag(CardEffect.Removal) && card.MacroType == MacroType.Spell
                && SpellDamageOnYourNextCasts.IsMatch(text)
                && !Classify(new OneAbility(card, SpellDamageOnYourNextCasts.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor the one-point ping of a token it makes. See TokenPing.
            if (result.HasFlag(CardEffect.Removal) && TokenPing.IsMatch(text)
                && !Classify(new OneAbility(card, TokenPing.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor a creature that is only the SUBJECT of "and this creature
            // assigns no combat damage". See AndThisCreatureAssigns.
            if (result.HasFlag(CardEffect.Removal) && AndThisCreatureAssigns.IsMatch(text)
                && !Classify(new OneAbility(card, AndThisCreatureAssigns.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor a target limited to a creature TYPE. See
            // TargetLimitedToACreatureType; the card is asked again without it.
            if (result.HasFlag(CardEffect.Removal) && TargetLimitedToACreatureType.IsMatch(text)
                && !Classify(new OneAbility(card, TargetLimitedToACreatureType.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor damage that only another member of a TRIBE, or a spell of it,
            // turns on: it needs a tribal deck, for this tag as for Burn (ruled
            // 2026-12-20). See BurnOnATribe and BurnOnATribeCard.
            if (result.HasFlag(CardEffect.Removal) && BurnsOnATribeItDoesNotMake(card, text)
                && !Classify(new OneAbility(card, BurnOnATribe.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            if (result.HasFlag(CardEffect.Removal) && BurnOnATribeCard.IsMatch(text)
                && !Classify(new OneAbility(card, BurnOnATribeCard.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor an exile that ends when the card UNTAPS: that is a tapper's
            // lock, Pacify's. See ExileEndsOnUntap.
            if (result.HasFlag(CardEffect.Removal) && ExileEndsOnUntap.IsMatch(text)
                && !Classify(new OneAbility(card, ExileEndsOnUntap.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
                result |= CardEffect.Pacify;
            }

            // …nor one that ends with the SAGA that made it, which is Pacify's
            // (it reads as Pacify through PacifyOutward). See ExileEndsWithTheSaga.
            if (result.HasFlag(CardEffect.Removal) && ExileEndsWithTheSaga.IsMatch(text)
                && !Classify(new OneAbility(card, ExileEndsWithTheSaga.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // …nor an exile that comes back by SUSPEND, which is Bounce's. See
            // ExileWithTimeCounters.
            if (result.HasFlag(CardEffect.Removal) && ExileWithTimeCounters.IsMatch(text)
                && !Classify(new OneAbility(card, ExileWithTimeCounters.Replace(text, " "))).HasFlag(CardEffect.Removal))
            {
                result &= ~CardEffect.Removal;
            }

            // REMINDER TEXT does not lock anybody down. Primal Clay explains
            // defender with "(A creature with defender can't attack.)" and
            // Balduvian Shaman prints a worked EXAMPLE of text-changing that
            // quotes "black creatures can't attack" twice. Asked by stripping
            // the brackets and re-asking, the way the Filter and Burn guards
            // are, so a card that detains on one line keeps what it earned.
            if (result.HasFlag(CardEffect.Pacify))
            {
                string plain = Parenthetical.Replace(text, " ");

                if (plain != text && !PacifyPatterns.Any(p => p.IsMatch(plain)))
                {
                    result &= ~CardEffect.Pacify;
                }
            }

            // A Wall is not a Pacify effect. See SelfCantAttack (Combat.cs). Unless it
            // hands a lock to what it blocks (Mindbender Spores).
            if (result.HasFlag(CardEffect.Pacify) && SelfCantAttack.IsMatch(text) && !OutwardCantAttack.IsMatch(text)
                && !GrantsAnUntapLock.IsMatch(text))
            {
                result &= ~CardEffect.Pacify;
            }

            // Nor a Fog for you, cast once. See PreventsDamageToYouOnce.
            if (result.HasFlag(CardEffect.Pacify) && card.MacroType == MacroType.Spell
                && PreventsDamageToYouOnce.IsMatch(text) && !BuybackSpell.IsMatch(text)
                && !PacifyPatterns.Any(p => p.IsMatch(PreventsDamageToYouOnce.Replace(text, " "))))
            {
                result &= ~CardEffect.Pacify;
            }

            // Nor a tap fired at sorcery speed. See TapOnAnEnchantmentEntering.
            if (result.HasFlag(CardEffect.Pacify) && TapOnAnEnchantmentEntering.IsMatch(text)
                && !PacifyPatterns.Any(p => p.IsMatch(TapOnAnEnchantmentEntering.Replace(text, " "))))
            {
                result &= ~CardEffect.Pacify;
            }

            // The same question one more time, for the three shapes that name a
            // victim and still point the wrong way. See TapsACreatureYouControl,
            // YourOwnCreaturesCantAttack and PhasesOutYourOwn (Combat.cs).
            if (result.HasFlag(CardEffect.Pacify) && OnlyRestrainsYourOwn(text))
            {
                result &= ~CardEffect.Pacify;
            }

            // …and the four shapes where the card is paying its own way or
            // swinging for one turn. See OnlyACombatTrickOrItsOwnPrice.
            if (result.HasFlag(CardEffect.Pacify) && OnlyACombatTrickOrItsOwnPrice(card))
            {
                result &= ~CardEffect.Pacify;
            }

            // …and a tap that clears a blocker on your own turn the same way.
            // See BareTap.
            if (result.HasFlag(CardEffect.Pacify) && OnlyATapAtSorcerySpeed(card))
            {
                result &= ~CardEffect.Pacify;
            }

            // Prevention aimed at one of your own, asked the same way: blank the
            // prevention out and see whether anything else on the card locks
            // somebody down. See PreventionAimedAtYourOwn (Combat.cs).
            if (result.HasFlag(CardEffect.Pacify)
                && PreventsWhatACreatureDeals.IsMatch(text)
                && (PreventionAimedAtYourOwn.IsMatch(text) || TheyCanPayToIgnoreIt.IsMatch(text))
                && !PacifyOutward.Where(p => p != PreventsWhatACreatureDeals)
                                 .Any(p => p.IsMatch(PreventsWhatACreatureDeals.Replace(text, " ")))
                && !AnyUntapLock.IsMatch(text))
            {
                result &= ~CardEffect.Pacify;
            }

            // A big one-shot shrink on an INSTANT stops an attacker. Granted
            // after the vetoes above, which read a one-turn trick. See
            // BigShrinkOnAnInstant.
            if (IsCastInResponse(card)
                && ((card.MacroType == MacroType.Spell && BigShrinkOnAnInstant.IsMatch(text))
                    || VariableShrinkAtFlashSpeed.IsMatch(text) || SmallBaseForTheTurn.IsMatch(text)))
            {
                result |= CardEffect.Pacify;
            }

            // …and a blink that puts the target back tapped, at instant speed.
            // See BlinkBackTapped.
            if (IsInstantSpeed(card) && BlinkBackTapped.IsMatch(text))
            {
                result |= CardEffect.Pacify;
            }

            // …and a flicker of anybody's creature at instant speed. See
            // FlickerOfAnyCreature.
            if (FlickersSomebodyAtInstantSpeed(card))
            {
                result |= CardEffect.Pacify;
            }

            // "Destroy all creatures blocking or blocked by this creature" reads
            // like a sweeper and only ever touches what is already in combat with
            // it — Abu Ja'far, Kjeldoran Frostbeast, the Glyph cycle. It is a
            // combat trick, and it was every false positive the widened Wipe
            // patterns (Rules.cs) introduced.
            if (result.HasFlag(CardEffect.Wipe) && OnlyWhatIsInCombatWithIt.IsMatch(text))
            {
                result &= ~CardEffect.Wipe;
            }

            // …and the sentences that sweep only what attacked or blocked, or
            // only one creature type, plus the dexterity cards. See
            // SweepsOnlyWhatIsInCombat, SweepsOneCreatureType and
            // FlippedOntoTheTable (Combat.cs).
            if (result.HasFlag(CardEffect.Wipe)
                && (FlippedOntoTheTable.IsMatch(text)
                    || !WipePatterns.Any(p => p.IsMatch(
                        SweepsOneCreatureType.Replace(SweepsOnlyWhatIsInCombat.Replace(sweptText, " "), " ")))))
            {
                result &= ~CardEffect.Wipe;
            }

            // …and a board exiled for a turn, back at the next end step. See
            // ExilesTheBoardForATurn.
            if (result.HasFlag(CardEffect.Wipe) && ExilesTheBoardForATurn.IsMatch(sweptText)
                && !WipePatterns.Any(p => p.IsMatch(ExilesTheBoardForATurn.Replace(sweptText, " "))))
            {
                result &= ~CardEffect.Wipe;
            }

            // Returns to hand that answer nobody. See NotAnAnswerToHand.
            if (result.HasFlag(CardEffect.Bounce))
            {
                string answers = NotAnAnswerToHand.Replace(text, " ");

                if (answers != text && !BouncePatterns.Any(p => p.IsMatch(answers)))
                {
                    result &= ~CardEffect.Bounce;
                }
            }

            // Shapes that name a player beside "discard" and attack nobody's
            // hand. See NotAnAttackOnAHand.
            if (result.HasFlag(CardEffect.Discard))
            {
                string hand = NotAnAttackOnAHand.Replace(text, " ");

                if (hand != text && !DiscardPatterns.Any(p => p.IsMatch(hand)))
                {
                    result &= ~CardEffect.Discard;
                }
            }

            // Mana you may only spend on one thing is not fixing — it buys the one
            // card the designer had in mind. The test is per LINE, because a card
            // with one restricted ability and one free one (Hermitic Herbalist)
            // still fixes. A LAND is exempt, ruled 2026-10-13: Great Hall of the
            // Citadel, Secluded Courtyard, White Lotus Hideout and the other
            // restricted lands are ManaFixing by hand (8 of 8), where every
            // restricted non-land is not (0 of 8) — a land's colour is all it
            // gives you, whatever it may be spent on.
            if (result.HasFlag(CardEffect.ManaFixing) && card.MacroType != MacroType.Land && AllManaIsRestricted(text))
            {
                result &= ~CardEffect.ManaFixing;
            }

            // …and neither is mana you get for nothing but a tap, or for any
            // price that is not mana. See BareTapAdds and EveryFixerIsASource.
            if (result.HasFlag(CardEffect.ManaFixing)
                && card.MacroType != MacroType.Land
                && EveryFixerIsASource(nonLandText))
            {
                result &= ~CardEffect.ManaFixing;
            }

            // …nor a permission to spend mana as though it were any type,
            // beside what the card does. See SpendAsThoughAny.
            if (result.HasFlag(CardEffect.ManaFixing) && SpendAsThoughAny.IsMatch(text)
                && !SpendAsThoughIsTheAbility.IsMatch(text)
                && !ManaFixingPatterns.Any(p => p.IsMatch(SpendAsThoughAny.Replace(text, " "))))
            {
                result &= ~CardEffect.ManaFixing;
            }

            // …nor a Treasure a token the card creates will make: that is the
            // token's. Blanked and asked again, so a card that also fixes on a
            // line of its own keeps the tag. See TreasureATokenMakes, and
            // TreasureForSomebodyElse for one handed to another player.
            if (result.HasFlag(CardEffect.ManaFixing)
                && (TreasureATokenMakes.IsMatch(text) || TreasureForSomebodyElse.IsMatch(text) || TreasureForATurn.IsMatch(text)))
            {
                string own = TreasureForATurn.Replace(TreasureForSomebodyElse.Replace(TreasureATokenMakes.Replace(text, " "), " "), " ");

                if (!ManaFixingPatterns.Any(p => p.IsMatch(own)))
                {
                    result &= ~CardEffect.ManaFixing;
                }
            }

            // …nor mana of the very colour the ability is paid in, nor one mana
            // of any colour tacked on as a rider. See NoColourFixed.
            if (result.HasFlag(CardEffect.ManaFixing) && NoColourFixed.IsMatch(text)
                && !ManaFixingPatterns.Any(p => p.IsMatch(NoColourFixed.Replace(text, " "))))
            {
                result &= ~CardEffect.ManaFixing;
            }

            // A land out of the graveyard rebuilds a mana base; it reanimates
            // nothing. Done by BLANKING the phrase and asking whether the rule
            // still matches, so a card that returns a creature AND a land keeps
            // its tag. See LandOutOfTheGraveyard. The card's ways of bringing
            // ITSELF back are blanked for both tags (SelfRecursionWording,
            // ruled 2026-10-13), and a creature put back for somebody else for
            // Reanimate (ReanimatedForSomebodyElse), and one only a creature TYPE
            // can use (WithoutTribalRecursion), and for Regrowth a card of a
            // creature type returned TO HAND (2026-11-06) or cast out of a
            // graveyard (2026-11-08): WithoutTribalRegrowth.
            if (result.HasFlag(CardEffect.Reanimate) || result.HasFlag(CardEffect.Regrowth))
            {
                string aimed = LandOutOfTheGraveyard.Replace(text, " ");

                string ownRecursion = WithoutSelfRecursion(card, aimed);

                // …and, for Reanimate, what died this turn returned by a card held
                // up, which is Protection alone (WithoutHeldUpUndo, 2026-11-12).
                if (!ReanimatePatterns.Any(p => p.IsMatch(WithoutTribalRecursion(ReanimatedForSomebodyElse.Replace(WithoutHeldUpUndo(ownRecursion), " "))))) { result &= ~CardEffect.Reanimate; }

                // …and, for Regrowth, an opponent's card handed back to THEM
                // (OpponentsCardsBackToTheirHand, 2026-12-12).
                string yourOwnCards = OpponentsCardsBackToTheirHand.Replace(ownRecursion, " ");

                if (!RegrowthPatterns.Any(p => p.IsMatch(WithoutTribalRegrowth(yourOwnCards)))) { result &= ~CardEffect.Regrowth; }
            }

            // A mill made ONCE has to take three cards or more, ruled 2026-11-12;
            // repeated, one card is enough. Blanked line by line and asked again.
            // See AFewMilledOnce. What a token the card makes mills is the token's,
            // not the card's (TokenMills, 2026-12-13).
            if (result.HasFlag(CardEffect.Mill) && !MillPatterns.Any(p => p.IsMatch(WithoutAFewMilledOnce(TokenMills.Replace(text, " ")))))
            {
                result &= ~CardEffect.Mill;
            }

            // The same tribal guard for Cheat, ruled the same day: a type card
            // or a cost only that type pays (TribalCard, TribalCost).
            if (result.HasFlag(CardEffect.Cheat)
                && (TribalCard.IsMatch(NoncreatureOrATribe.Replace(text, " ")) || TribalCost.IsMatch(text))
                && !CheatPatterns.Any(p => p.IsMatch(WithoutTribalRecursion(text))))
            {
                result &= ~CardEffect.Cheat;
            }

            // A creature that GOES BACK TO THE HAND is not cheated in, ruled
            // 2026-11-03 ("toglierei Cheat ad entrambe perché la carta torna in
            // mano", Anzrag's Rampage and Random Encounter), wherever it came
            // from. Asked by blanking the line that returns it and re-asking the
            // table, so Cauldron Dance keeps the tag through its OTHER line (a
            // creature from the hand, sacrificed at the end step). See
            // PutThenReturnedToHand for the cards.
            if (result.HasFlag(CardEffect.Cheat) && PutThenReturnedToHand.IsMatch(text)
                && !CheatPatterns.Any(p => p.IsMatch(PutThenReturnedToHand.Replace(text, " "))))
            {
                result &= ~CardEffect.Cheat;
            }

            // The two Cheat lines on a card off the TOP of a library that stood
            // here, the 2026-11-03 "Mai Cheat" veto on one cast once and the Caves
            // and Gríma rule adding one cast again and again, went the same day
            // with the redefinition ("1. CA"): nothing off the top is Cheat, so
            // neither question is asked any more.

            // Added after that guard, and asked as a pair. See
            // ExiledCardOntoTheBattlefield for why it cannot live in the table:
            // Reanimate when the card exiled the dead, Steal when it exiled a
            // permanent somebody else controlled and puts it under yours.
            if (ExiledCardOntoTheBattlefield.IsMatch(text))
            {
                if (ExiledFromTheDead.IsMatch(text)) { result |= CardEffect.Reanimate; }
                else if (ExiledThenPutUnderYourControl.IsMatch(text) && !ExilesYourOwn.IsMatch(text)) { result |= CardEffect.Steal; }
            }

            // Burn, both ways round. The old punishers name a face as "that
            // permanent's controller", and a card that killed the permanent
            // first is charging for the kill rather than burning. See the two
            // patterns for the ruling and the seven cards it turns on. A shield on
            // the card itself is none: see ShieldAgainstTargetingTheCard.
            if (DamageToTheirController.IsMatch(ShieldAgainstTargetingTheCard.Replace(text, " "))
                && !ChargesForAKillItJustMade.IsMatch(text))
            {
                result |= CardEffect.Burn;
            }

            // The creature that is really a burn spell. See GoneAtEndOfTheTurn.
            if (card.MacroType == MacroType.Creature)
            {
                string itsOwnText = Quoted.Replace(text, " ");

                if ((GoneAtEndOfTheTurn.IsMatch(itsOwnText) && Hasty.IsMatch(itsOwnText))
                    || card.Keywords?.Any(HastyAndGoneKeywords.Contains) == true)
                {
                    result |= CardEffect.Burn;
                }
            }

            // …and what a TOKEN does is the token's. Asked by stripping and
            // re-asking, so a card that makes a pinging token AND burns on a
            // line of its own keeps the tag it earned on the second.
            if (result.HasFlag(CardEffect.Burn) && DamageFromSomethingItMade.IsMatch(text))
            {
                string itsOwnDamage = DamageFromSomethingItMade.Replace(text, " ");

                if (!BurnPatterns.Any(p => p.IsMatch(itsOwnDamage))
                    && !(DamageToTheirController.IsMatch(itsOwnDamage)
                        && !ChargesForAKillItJustMade.IsMatch(itsOwnDamage)))
                {
                    result &= ~CardEffect.Burn;
                }
            }

            // …nor damage or a drain that waits on another member of a TRIBE.
            // See BurnOnATribe.
            if (result.HasFlag(CardEffect.Burn) && BurnsOnATribeItDoesNotMake(card, text)
                && !BurnPatterns.Any(p => p.IsMatch(BurnOnATribe.Replace(text, " "))))
            {
                result &= ~CardEffect.Burn;
            }

            // …nor the EXCESS of a kill handed to the controller. See
            // ExcessDamageToTheController; the card is asked again without it.
            if (result.HasFlag(CardEffect.Burn) && ExcessDamageToTheController.IsMatch(text)
                && !Classify(new OneAbility(card, ExcessDamageToTheController.Replace(text, " "))).HasFlag(CardEffect.Burn))
            {
                result &= ~CardEffect.Burn;
            }

            // …nor the charge on a player beside a kill. See ChargeBesideAKill.
            if (result.HasFlag(CardEffect.Burn) && ChargeBesideAKill.IsMatch(text)
                && !Classify(new OneAbility(card, WithoutTheChargeBesideAKill(text))).HasFlag(CardEffect.Burn))
            {
                result &= ~CardEffect.Burn;
            }

            // …nor a punisher on the card's own combat. See OwnCombatPunisher.
            if (result.HasFlag(CardEffect.Burn) && OwnCombatPunisher.IsMatch(text)
                && !Classify(new OneAbility(card, OwnCombatPunisher.Replace(text, " "))).HasFlag(CardEffect.Burn))
            {
                result &= ~CardEffect.Burn;
            }

            // …nor one behind a card of a tribe revealed or cast. See BurnOnATribeCard.
            if (result.HasFlag(CardEffect.Burn) && BurnOnATribeCard.IsMatch(text)
                && !BurnPatterns.Any(p => p.IsMatch(BurnOnATribeCard.Replace(text, " "))))
            {
                result &= ~CardEffect.Burn;
            }

            // …nor a player paid in cards for the life. See DrawsForTheLife.
            // A punisher on an opponent's own SACRIFICE was vetoed here from
            // 2026-10-16 ("0 of 3", but two of the three drained nobody) until
            // 2026-11-06, when it was ruled Burn like every other punisher
            // ("Burn, veto tolto": Vengeful Tracker against Nazgûl Battle-Mace).
            if (result.HasFlag(CardEffect.Burn) && DrawsForTheLife.IsMatch(text)
                && !BurnPatterns.Any(p => p.IsMatch(DrawsForTheLife.Replace(text, " "))))
            {
                result &= ~CardEffect.Burn;
            }

            // Shapes that look like selection and are not. Asked by STRIPPING and
            // re-asking, the same way the draw guard is, so that a card which
            // cloaks on one line and surveils on another keeps the tag it earned
            // on the second. See WithoutFalseSelection for the patterns, the
            // rulings and the cards each was read from.
            if (result.HasFlag(CardEffect.Filter))
            {
                string selecting = WithoutFalseSelection(text);

                if (selecting != text && !FilterPatterns.Any(p => p.IsMatch(selecting)))
                {
                    result &= ~CardEffect.Filter;
                }
            }

            // Card parity dressed as card advantage. See the patterns named below
            // for which ruling each one follows from.
            //
            // The LOOT is asked of the card with somebody else's discard blanked
            // out, because parity means ONE player trading: "each opponent
            // discards a card AND YOU DRAW a card" reads as a loot to a pattern
            // that does not check whose cards these are, and it is the same bug
            // that had Jecht, Reluctant Guardian tagged Filter. Ruled 2026-09-20.
            // The cycling reminder is a loot to that pattern too, and is asked by
            // Cycling instead (see DrawsBesidesItsCycling, 2026-11-28).
            string oneSidedLoot = TheirDiscardYourDraw.Replace(CyclingReminder.Replace(text, " "), " ");

            if (result.HasFlag(CardEffect.CardAdvantage)
                && (Loot.IsMatch(oneSidedLoot) || (Cycling.IsMatch(text) && !DrawsBesidesItsCycling(card, text))
                    || ReplacesTheDraw.IsMatch(text)
                    || ADrawYouCannotCount.IsMatch(text) || EachPlayerMayLoot.IsMatch(text)
                    || (DrawBySacrificingItself.IsMatch(text)
                        && !DrawGrantedToOtherPermanents.IsMatch(text)
                        && !SacrificeRefundedByACopy.IsMatch(text)
                        && !AnotherAbilityDrawsAgain(text))
                    || SpendsItselfOutOfTheGraveyard(text)
                    || SpendsItselfWithoutAColon.IsMatch(text) || DrawByExilingItself.IsMatch(text)
                    || AdditionalCostDiscard.IsMatch(text) || PaysACardPerActivation(text)
                    || DrawPaidForWithACard.IsMatch(text)
                    || DrawsOnceBySacrificingItsName(card, text)
                    || DrawsOnlyForATribesSpell(card, text)
                    || DrawOnceOnly.IsMatch(text) || DrawsOnceThenTransforms.IsMatch(text)
                    || (BloodReminder.IsMatch(text) && !YouDraw.IsMatch(BloodReminder.Replace(text, " ")))))
            {
                result &= ~CardEffect.CardAdvantage;
            }

            // A draw that is never YOURS, and a trigger that only watches one
            // happen. See TheirDraw and TriggersOffDrawing for the numbers, and
            // note that both are asked only once the card has no draw of its own.
            bool somebodyElsesDraw = TheirDraw.IsMatch(text) || TriggersOffDrawing.IsMatch(text);

            // …and a single enters draw left over is a cantrip, read 2026-11-07:
            // Tataru Taru's "you draw a card and target opponent may draw a card"
            // as it enters, beside a "whenever an opponent draws" Treasure
            // trigger (EverybodyDrawsTheSame had kept it out until the symmetric
            // draw was ruled a card). Counting what is left with Classify was
            // tried and rejected the same day: the blank takes the trigger word
            // with it, and The Council of Four and Wiretapping lost the tag.
            string yourDraws = OneDrawOnce.Replace(TriggersOffDrawing.Replace(TheirDraw.Replace(text, " "), " "), " ");
            if (result.HasFlag(CardEffect.CardAdvantage) && somebodyElsesDraw
                && !YouDraw.IsMatch(yourDraws))
            {
                result &= ~CardEffect.CardAdvantage;
            }

            // …unless the loot can be counted and comes out ahead. See
            // DrawsThenDiscards (Cards.cs) for why this is added back rather than
            // written into the guard.
            if (LootDrawsMoreThanItPays(text))
            {
                result |= CardEffect.CardAdvantage;
            }

            // …or the loot is one ability and a draw on its own another. See
            // AnotherAbilityDrawsOnItsOwn. Not a cycling reminder's "Discard this card: Draw
            // a card" (Boon of the Wish-Giver), nor a draw that spends the card
            // (Seasoned Cryomancer's out of the graveyard): both moved without
            // these two and no reviewed card did.
            if (Loot.IsMatch(Parenthetical.Replace(oneSidedLoot, " ")) && AnotherAbilityDrawsOnItsOwn(card, text))
            {
                result |= CardEffect.CardAdvantage;
            }

            // And the other half of the same ruling, 2026-09-19: a loot that
            // comes out ahead has stopped filtering. Filter is selection at no
            // net gain, so the moment the count is provably positive the card
            // belongs to CardAdvantage alone — Casting of Bones and Emmessi Tome
            // were carrying both.
            // OVERTURNED 2026-09-27: the two tags are EXCLUSIVE once the count is
            // provably positive, see the withdrawal further down. Until then
            // nothing withdrew Filter and the tags were NOT exclusive, ruled
            // 2026-09-19: a card that selects AND comes out ahead carries both,
            // because it really did both. Casting of Bones draws three and
            // keeps two, which is a card gained and a choice made. An earlier
            // cut of the net ruling read it as either/or and stripped Filter
            // from every profitable loot; that was wrong and is recorded here
            // so it is not re-derived.

            // The top few of your library, one of them into your hand, over and
            // over. See TopFewIntoYourHand for the ruling and the measurement,
            // and note that this rule does not itself withdraw Filter (the
            // 2026-09-27 exclusivity further down may, once CardAdvantage is set).
            // Explore's reminder is not asked (see Explores).
            if (Abilities(ExploreReminder.Replace(text, " ")).Any(a =>
                    (TopFewIntoYourHand.IsMatch(a) || SearchesSeveralIntoYourHand.IsMatch(a))
                    && !TargetedByYourOwnSecondCard.IsMatch(a)
                    && (AbilityRepeatsAtNoCostToItself(a) || EntersTwiceWithOffspring(text, a))))
            {
                result |= CardEffect.CardAdvantage;
            }

            // A look with one card cast free, again and again: see LooksAndCastsOneFree.
            if (Abilities(text).Any(a => LooksAndCastsOneFree.IsMatch(a) && AbilityRepeatsAtNoCostToItself(a)))
            {
                result |= CardEffect.CardAdvantage;
            }

            // A stream of cards out of the graveyard or exile, and only when you
            // can go back to it. Added here rather than in the table so a loot
            // elsewhere on the card cannot withdraw it — the cards are coming
            // from a different zone and nothing is being paid out of hand.
            string notSpentByName = WithoutSelfSacrificeByName(card, text);
            // …and not a stream only a creature TYPE can use, ruled 2026-10-16
            // (WithoutTribalRecursion): Zul Ashur casts "target Zombie creature
            // card from your graveyard".
            // A type joined to a card type — "an artifact or Human spell" (Arcade
            // Gannon, tagged) — is not only the tribe's.
            if (CastsAStreamFromElsewhere.IsMatch(
                    TribeOrACardType.IsMatch(notSpentByName) ? notSpentByName : WithoutTribalRecursion(notSpentByName))
                && !ExilesYourOwnAndPlaysItBack.IsMatch(notSpentByName)
                && !PaysAClueForTheCast.IsMatch(notSpentByName)
                && (RepeatableWording.IsMatch(notSpentByName) || StandingPermission.IsMatch(notSpentByName)))
            {
                result |= CardEffect.CardAdvantage;
            }

            // Added AFTER the parity guard, because neither is a draw and neither
            // should be withdrawn by a loot or a cycling cost elsewhere on the card.
            bool impulseIsACard = ImpulseDraw.IsMatch(text)
                && (ImpulseOfSeveralCards.IsMatch(text)
                    // …and not when only a creature TYPE may be cast: Rundvelt
                    // Hordemaster's "if it's a Goblin creature card" (untagged,
                    // read 2026-10-23, the tribal ruling of 2026-10-16).
                    || Abilities(text).Any(a => ImpulseDraw.IsMatch(a) && !ImpulseOnlyForATribe.IsMatch(a)
                        && AbilityRepeats(card.MacroType == MacroType.Spell ? ForOneTurnOnly.Replace(a, "") : a)));

            // Exiling several and playing only one is a count of zero. Asked of
            // the whole card rather than of the ability, because it has to
            // withdraw the several-cards claim that ImpulseOfSeveralCards and
            // ExileSeveralAndPlayThem both make on those same words; no reviewed
            // card carries this shape and a real multi-card impulse as well.
            // Read 2026-10-16: unless the ability that says it comes round again
            // (Fireglass Mentor, every second main phase) — one of two, every
            // turn, is a card each time. A "whenever" trigger too, modal or not,
            // read 2026-11-28: Tectonic Giant's attack trigger, CardAdvantage
            // alone by hand (+CardAdvantage -Filter); 3 of 3 reviewed that repeat
            // are tagged (Fireglass Mentor, Tectonic Giant, and Jaya, Fiery
            // Negotiator, whose +1 keeps its Filter here and gets its card
            // elsewhere), 5 of 5 that run once are not (Heroes' Hangout, Riverwheel
            // Sweep, Strongbox Raider, and the two that sacrifice themselves).
            // Until then only an upkeep trigger with no bullet counted. Asking
            // only RepeatsWithoutPayingACard was MEASURED AND REJECTED: it read
            // "Solved — Sacrifice this Case:" (Case of the Burning Masks) and
            // the "whenever" granted by Feral Encounter as a repeat, and took
            // Jaya's Filter.
            bool onlyOneOfThem = Abilities(text).Any(a => ExileSeveralAndChooseOne.IsMatch(a)
                && !((a.StartsWith("At the beginning of", StringComparison.OrdinalIgnoreCase)
                        || a.StartsWith("Whenever", StringComparison.OrdinalIgnoreCase))
                    && !a.Contains("discard", StringComparison.OrdinalIgnoreCase)
                    && RepeatsWithoutPayingACard(a)));

            if (onlyOneOfThem)
            {
                result &= ~CardEffect.CardAdvantage;
                result |= CardEffect.Filter;
            }

            if ((!onlyOneOfThem
                    && (impulseIsACard || ExileSeveralAndPlayThem.IsMatch(text)))
                // "Draw that many cards" is added back after the guards, so it
                // has to ask the guard that reads WHOSE misfortune it counts
                // (Mister Negative's swapped life), and it is not a card when
                // it only replaces as many as were discarded (Fable). Kain,
                // who hands himself over for a card per point, is one since
                // 2026-10-14.
                || (DrawThatMany.IsMatch(text) && !ADrawYouCannotCount.IsMatch(text) && !RummagesThatMany.IsMatch(text))
                || (ExileAndPlayFromThere.IsMatch(Parenthetical.Replace(text, " ")) && !ThePileIsTheirsAlready.IsMatch(text)
                    && !TutoredIntoExile.IsMatch(text) && !onlyOneOfThem
                    && !(card.MacroType == MacroType.Spell && RevealsANonlandAndCastsItOnce.IsMatch(text)))
                || Abilities(text).Any(a => Discovers.IsMatch(a) && AbilityRepeatsAtNoCostToItself(a))
                || ((OneDrawButTwoCasts.IsMatch(text) || OneRegrowthButTwoCasts.IsMatch(text))
                    && CastsItselfASecondTime.IsMatch(text) && !PaysACardForTheSecondCast.IsMatch(text))
                || SelfSacrificeBuysSeveral.IsMatch(text) || GainsLifeAndDrawsBySacrificingItself.IsMatch(text)
                || DiscardYourHandThenDrawSeveral.IsMatch(text)
                || EntersSacrificeThenDraws.IsMatch(text)
                || MillsAndTakesTwoBack.IsMatch(text)
                || AttackRevealsUntilIntoHand.IsMatch(text)
                || AttackInvestigatesWhenNotCast.IsMatch(text)
                // Cascade twice, or cascade and a second cast; one cascade is a
                // discover (ruled 2026-10-23, see CascadeMoreThanOnce).
                || CascadeMoreThanOnce.IsMatch(text)
                || (OwnCascade.IsMatch(text) && CastsItselfASecondTime.IsMatch(Parenthetical.Replace(text, " ")))
                || GravestormAndAClue.IsMatch(text)
                || ControllerExilesThatManyAndPlays.IsMatch(text)
                || GrantedTriggeredDraw.IsMatch(text)
                || BecomesTheMonarch.IsMatch(text)
                || SeveralTokensThatDraw.IsMatch(BloodReminder.Replace(text, " "))
                || SacrificesAPileForCards.IsMatch(text)
                || DrawModeEveryTurn.IsMatch(text) || DrawModeOnARepeatingTrigger.IsMatch(text)
                || SacrificeBuysSeveralModes.IsMatch(text)
                || DrawAndInvestigate.IsMatch(Parenthetical.Replace(text, " "))
                || LooksAndKeepsTheRest.IsMatch(text)
                || WarpPaysOnTheWayOutTwice.IsMatch(text)
                || CopiesYourOwnSpell.IsMatch(text)
                || (ClueWording.IsMatch(text) && (RepeatableClue.IsMatch(text) || SeveralClues.IsMatch(text)))
                // The readings of 2026-10-14 — see PileFromTheTopIntoYourHand.
                || PileFromTheTopIntoYourHand.IsMatch(text) || SeveralKeptFromALook.IsMatch(text)
                || ChaptersRepeatACard.IsMatch(text) || JunkAgainOrSeveral.IsMatch(text)
                || DrawModeChosenAgain.IsMatch(text) || GrantsRebound.IsMatch(text)
                // A card off the top of an OPPONENT's library, or out of their
                // graveyard, that you may play: a stream when the ability
                // comes back, and a draw-two when it takes more than one.
                // Ruled 2026-10-16 (C1, C2) — see TheirTopForYou. The ability
                // may be one the card hands to the creature it equips (Blue
                // Mage's Cane), and a pile cast at random is the same stream
                // (River Song's Diary), read 2026-11-10.
                || Abilities(text).Concat(GrantedAbilities(text)).Any(a =>
                    (TheirTopForYou.IsMatch(a) || TheirGraveyardCardForYou.IsMatch(a) || OneOfThePileAtRandom.IsMatch(a))
                    && RepeatsWithoutPayingACard(a))
                // …or a spell cast again by its cipher (Arcane Heist, 2026-11-10).
                || (TheirGraveyardCardForYou.IsMatch(text) && CastsItselfASecondTime.IsMatch(text))
                || TheirDigCastByAnotherTrigger.IsMatch(text)
                || SeveralOffTheirTop.IsMatch(text) || TheirCardsFromExile.IsMatch(text)
                || TheirHandCardForYou.IsMatch(text)
                || SeveralOfTheirCardsOnce.IsMatch(text)
                // The readings of 2026-10-23 — see EntersOrLeavesImpulse.
                || EntersOrLeavesImpulse.IsMatch(text)
                || Abilities(text).Any(a => RevealsAnyNumberIntoHand.IsMatch(a) && !TribalCard.IsMatch(a))
                // A look that exiles one card to play, on an ability that repeats
                // (Florian, Voldaren Scion, read 2026-11-13) — see LooksExilesOneAndPlaysIt.
                || Abilities(text).Any(a => LooksExilesOneAndPlaysIt.IsMatch(a) && RepeatsWithoutPayingACard(a))
                || GraveyardCardOnEveryHit.IsMatch(text) || DrawThenRepeat.IsMatch(text)
                || UpkeepExilesSeveralIntoPlay.IsMatch(text) || EachPlayerDrawsEveryTurn.IsMatch(text)
                || SquadCopiesDraw.IsMatch(text) || MillHandedBack.IsMatch(text)
                || ExilesOnePerTargetAndPlays.IsMatch(text) || TokenThatTapsToDraw.IsMatch(text)
                || DeathDrawRepeatedByEncore.IsMatch(text) || LoyaltyRevealsUntilIntoHand.IsMatch(text)
                // A dig that comes back at no cost, and the exchange of hand and
                // graveyard (2026-11-24) — see RepeatedRevealUntilIntoHand.
                || ExchangesHandAndGraveyard.IsMatch(text)
                || Abilities(text).Any(a => RepeatedRevealUntilIntoHand.IsMatch(a) && RevealsUntilATypeIntoHand.IsMatch(a)
                    && !TribalCard.IsMatch(a) && !SwapsYourOwn.IsMatch(a) && RepeatsWithoutPayingACard(a))
                // …and a land dug up to the hand by one that pays no card (2026-12-06)
                // — see LandDugUpIntoHand.
                || Abilities(text).Any(a => LandDugUpIntoHand.IsMatch(a) && RepeatsWithoutPayingACard(a))
                // Unearth and encore sum the entries (ruled 2026-11-05) — see EntriesOf.
                || OneDrawOnceIsSeveral(text)
                || LifePaidForADraw.IsMatch(text) || SplicedCantrip.IsMatch(text)
                // The readings of 2026-10-27 — see DrawClosingAMoveThisWay.
                || DrawClosingAMoveThisWay.IsMatch(text) || SpellExiledToCastAgain.IsMatch(text)
                || D20DrawOnARepeatingTrigger.IsMatch(text) || EachDrawsHalfThatMany.IsMatch(text)
                // The rulings and readings of 2026-11-07 — see
                // GraveyardWindowForOneTurn and ExiledPileIntoTheHandEachTurn.
                || GraveyardWindowForOneTurn.IsMatch(text)
                || (ImpulseDraw.IsMatch(text) && StormKeyword.IsMatch(text))
                || ExiledPileIntoTheHandEachTurn.IsMatch(text)
                || (MilledCreaturesBackToHand.IsMatch(text) && !SacrificedAtTheEndStep.IsMatch(text))
                || FaceDownCardDiesAndIsCast.IsMatch(text)
                || DrawBeforeEachConnive.IsMatch(text)
                // The readings of 2026-12-12 — see MatchesTheDecember12Readings.
                || MatchesTheDecember12Readings(text)
                || MatchesTheDecember20Readings(card, text))
            {
                result |= CardEffect.CardAdvantage;
            }

            // What comes off the top of a library and stopped being Cheat on
            // 2026-11-03 is a card, or a choice when only one is chosen out of a
            // mill or a reveal. See OffTheTopIsACard and OneChosenFromAMillOrReveal.
            if (OffTheTopIsACard(text))
            {
                result |= CardEffect.CardAdvantage;
            }

            if (OneChosenFromAMillOrReveal.IsMatch(text))
            {
                result |= CardEffect.Filter;
            }

            // A loot the card spreads over TWO TRIGGERS is still one card for
            // one card. Asked last, after everything that could add the draw
            // back, because the two halves are on different lines and every
            // rule that reads them reads only one.
            if (PhasingLoot.IsMatch(text) || DrawsForWhatItDiscarded.IsMatch(text))
            {
                result &= ~CardEffect.CardAdvantage;
                result |= CardEffect.Filter;
            }
            // Sacrifice, asked the same way: whose creature, and can you do it
            // again? A card that only lets an OPPONENT sacrifice is an edict, and
            // one that sacrifices once — to cast, as it enters, as a spell —
            // pays and is gone. Neither is an outlet.
            if (result.HasFlag(CardEffect.Sacrifice)
                && (SomebodyElseSacrifices.IsMatch(OpponentSacrificesInReturn.Replace(text, " ")) || !IsSacrificeOutlet(text)))
            {
                result &= ~CardEffect.Sacrifice;
            }

            // Buff and Protection need a beneficiary that is not the card itself.
            // A creature that pumps or shields ONLY itself has a stat line, not an
            // effect: it answers nothing for the rest of the board and changes no
            // deck's plan, whereas Giant Growth and Mother of Runes are cards you
            // hold up for whatever needs them. Same reading as the Mill guard —
            // ask what the text does for someone else.
            // The two differ in what SILENCE means, which is a fact about how the
            // two are written rather than a hedge. A P/T change always names who
            // gets it, so an unrecognised subject ("Nonartifact creatures get
            // +2/+2") is somebody else and the tag stands. Protection words are
            // keyword abilities a card can simply HAVE: a line reading "Ward {2}"
            // or "Protection from red" has no subject precisely because the
            // subject is the card itself.
            if (result.HasFlag(CardEffect.Buff) && AimsOnlyAtItself(text, BuffPatterns, card, bareIsSelf: false))
            {
                result &= ~CardEffect.Buff;
            }

            // Added AFTER that gate, not folded into BuffPatterns: the gate reads
            // the text BEFORE a match for its subject, and a counter names its
            // beneficiary after ("put a +1/+1 counter ON target creature"), so it
            // would be stripped every time. See CounterOnSomebodyElse (Combat.cs).
            // A Role and a quoted pump handed to an equipped creature join them
            // for the same reason. See HandsSomebodyElseAPump.
            if (HandsSomebodyElseAPump(text))
            {
                result |= CardEffect.Buff;
            }

            // Late, so it can take the tag back off whichever rule granted it:
            // a card whose ONLY pump is restricted to one creature type. See
            // TribalPump (Combat.cs); the "only" is why the tribal phrases are blanked and
            // the question asked again rather than tested in place.
            if (result.HasFlag(CardEffect.Buff)
                && (OnlyPumpsATribe(text) || OnlyPumpsInsideQuotes(text) || OnlyPumpsItsOwnCopies(card, text)
                    || OnlyPumpsWhatItPacifies(text) || ControlPassesEveryUpkeep.IsMatch(text)))
            {
                result &= ~CardEffect.Buff;
            }

            // The counters that size what the card animated (2026-11-12, see
            // CountersOnWhatItAnimated): asked again without them.
            if (result.HasFlag(CardEffect.Buff) && CountersOnWhatItAnimated.IsMatch(text))
            {
                string withoutTheBody = CountersOnWhatItAnimated.Replace(text, " ");
                if (!BuffPatterns.Any(p => p.IsMatch(withoutTheBody)) && !HandsSomebodyElseAPump(withoutTheBody))
                {
                    result &= ~CardEffect.Buff;
                }
            }

            // Three more ways a pump belongs to something other than this tag,
            // all ruled 2026-09-21. Each is asked by BLANKING the shape and
            // seeing whether any pump is left standing, so a card that explains
            // rampage on one line and pumps on another keeps the tag.
            if (result.HasFlag(CardEffect.Buff))
            {
                string realPump = Parenthetical.Replace(text, " ");

                if (TookThatCreature.IsMatch(text))
                {
                    realPump = PumpsWhatItTook.Replace(realPump, " ");
                }

                // …except a line whose pump is PERMANENT: Caduceus's +5/+5 on
                // the equipped creature comes with a damage shield, and the
                // pump is the card (2026-10-16).
                realPump = string.Join('\n', realPump.Split('\n')
                    .Select(line => AnswerOrShieldOnTheSameLine.IsMatch(ModeLabel.Replace(line, " ")) && !PumpIsPermanent.IsMatch(line) ? " " : line));

                if (realPump != text && !BuffPatterns.Any(p => p.IsMatch(realPump))
                    && !HandsSomebodyElseAPump(realPump))
                {
                    result &= ~CardEffect.Buff;
                }
            }

            if (result.HasFlag(CardEffect.Protection) && AimsOnlyAtItself(protectable, ProtectionPatterns, card, bareIsSelf: true))
            {
                result &= ~CardEffect.Protection;
            }

            // Prevention is added AFTER the two gates above rather than joining
            // ProtectionPatterns, because it answers the self-versus-other
            // question with its own vocabulary — there is no subject in front of
            // "prevent" to inspect. It still clears the same timing gate: a
            // static "prevent all damage that would be dealt to creatures"
            // (Bubble Matrix) sits on the board rather than being held up, and
            // requiring an instant, flash or an activated ability withdrew five
            // false positives at no cost in recall.
            // A tribe's prevention is blanked first, like a tribe's keyword
            // shield above (PreventsForATribe).
            if (PreventsDamageForSomebodyElse(card, PreventsForATribe.Replace(protectable, " ")) && IsInstantSpeed(card))
            {
                result |= CardEffect.Protection;
            }

            // PHASING OUT earns BOTH tags, ruled 2026-09-22 — "puoi usarlo sia
            // sull'opponent per prendere tempo che su di te per salvare
            // qualcosa". This block adds Protection (the Pacify half comes from
            // PhasesSomethingOut in the Pacify table). Added here for the same
            // reason prevention is: the clause names its victim INSIDE the match
            // ("TARGET creature phases out"), so there is nothing in front of it
            // for the self-versus-other gate to inspect and that gate was
            // stripping it.
            // Not a creature only an opponent controls (PhasesTheirsOut, read
            // 2026-11-12): that one saves nothing of yours.
            if (PhasesSomethingOut.IsMatch(PhasesTheirsOut.Replace(text, " ")) || PhasesAnArtifactOut.IsMatch(text) || PhasesOthersOut.IsMatch(text))
            {
                result |= CardEffect.Protection;
            }

            // The families ruled 2026-09-28 — regeneration, a blink that saves,
            // a shield counter — and the shapes read the same day or after
            // (SavesFromDeathOrDamage, UmbraArmor, PhasesYourPermanentsOut,
            // BackupGrantsAShield, ReturnsWhatDiedThisTurn, ShieldsAnAreaStatically).
            // Each names its beneficiary inside the match, so, like prevention,
            // they are added here after the self gate; each must be held up.
            if (HeldUp(card, RegeneratesATribe.Replace(protectable, " "), RegeneratesSomebody)
                || HeldUp(card, protectable, BlinksToSave)
                || HeldUp(card, protectable, ShieldCounterOnSomebody)
                || HeldUp(card, protectable, SavesFromDeathOrDamage)
                || HeldUp(card, protectable, UmbraArmor)
                || HeldUp(card, protectable, PhasesYourPermanentsOut)
                || HeldUp(card, protectable, BackupGrantsAShield)
                || HeldUp(card, protectable, ChosenShieldForYourCreatures)
                || HeldUp(card, protectable, EnchantedCreatureComesBack)
                || HeldUp(card, protectable, ReturnsWhatDiedThisTurn)
                || ShieldsAnAreaStatically(protectable)
                || AreaReturnsFromDeath.IsMatch(protectable)
                || AreaDamageReduced.IsMatch(protectable))
            {
                result |= CardEffect.Protection;
            }

            // Pacify is the third reading of the same question, and it is asked
            // the same way: a mana rock that will not untap has taxed ITSELF, and
            // taxing yourself neutralises nobody. Kept separate from
            // AimsOnlyAtItself because the evidence runs the other way round —
            // there is no subject in front of "doesn't untap" to inspect, so the
            // test is whether the clause names the card as the thing held down.
            if (result.HasFlag(CardEffect.Pacify) && OnlyLocksItself(text))
            {
                result &= ~CardEffect.Pacify;
            }

            if (result.HasFlag(CardEffect.Disenchant) && !AnswersAnArtifactOrEnchantment(text))
            {
                result &= ~CardEffect.Disenchant;
            }

            if (result.HasFlag(CardEffect.LandDestruction) && !AnswersALand(text))
            {
                result &= ~CardEffect.LandDestruction;
            }

            if (result.HasFlag(CardEffect.Tutor) && !FetchesSomethingWorthFetching(text))
            {
                result &= ~CardEffect.Tutor;
            }

            // Stripping the donation and re-asking, rather than a lookbehind: the
            // subject and the verb are not adjacent ("that player MAY gain control
            // of this artifact"), which is the same trap TheirDraw fell into.
            if (result.HasFlag(CardEffect.Steal) && GivesControlAway.IsMatch(GrantedToEnchantedCreature.Replace(text, " "))
                && !StealPatterns.Any(p => p.IsMatch(GivesControlAway.Replace(text, " "))))
            {
                result &= ~CardEffect.Steal;
            }

            // No re-ask after the strip, unlike the donation above: no card both
            // makes a thieving token and steals in its own words.
            if (result.HasFlag(CardEffect.Steal) && TokenSteals.IsMatch(text))
            {
                result &= ~CardEffect.Steal;
            }

            // Blood made again and again is a stream of rummages. See MakesBlood.
            if (MakesBloodAgainAndAgain(text) || MakesMapsAgainAndAgain(text))
            {
                result |= CardEffect.Filter;
            }

            // Explore is selection. See Explores.
            if (Explores.IsMatch(Parenthetical.Replace(text, " ")))
            {
                result |= CardEffect.Filter;
            }

            // A land kept out of the few you looked at fixes the mana base. Added
            // here, after the bare-tap guard, because nothing on the card taps.
            if (LandFromAmongThemToHand.IsMatch(text))
            {
                result |= CardEffect.ManaFixing;
            }

            // The permission to spend mana as any type IS the fixing when it is
            // the whole activation (North Star). See SpendAsThoughAny.
            if (SpendAsThoughIsTheAbility.IsMatch(text))
            {
                result |= CardEffect.ManaFixing;
            }

            // A land that fetches a land fixes, and so does one of a chosen
            // colour, and one tapping for two colours at once. See
            // LandFetchesALand, LandOfAChosenColour and LandTapsForTwoColours.
            if (card.MacroType == MacroType.Land
                && (LandFetchesALand.IsMatch(text) || LandOfAChosenColour.IsMatch(text) || LandTapsForTwoColours.IsMatch(text)))
            {
                result |= CardEffect.ManaFixing;
            }

            // Lands made every type, one land swapped for one, and a card
            // typed Treasure fix too. See LandsOfEveryType,
            // PaysALandForTheLand and TreasureItself.
            if (LandsOfEveryType.IsMatch(text) || LandsGainABasicType.IsMatch(text) || PaysALandForTheLand.IsMatch(text)
                || (IsATreasure(card) && TreasureItself.IsMatch(text)))
            {
                result |= CardEffect.ManaFixing;
            }

            // A scry or surveil made once, beside what the card is for, is noise.
            // Asked once every other tag is known, because a spell is judged by
            // whether it does anything else. See SelectsOnlyInPassing.
            if (result.HasFlag(CardEffect.Filter)
                && SelectsOnlyInPassing(card, text, result & ~CardEffect.Filter & ~CardEffect.CardAdvantage))
            {
                result &= ~CardEffect.Filter;
            }

            // A dig until a card type turns up, made once, is a card for a card.
            // Added after the in-passing gate, which only blanks a scry or a
            // loot, so it is not asked again. See RevealsUntilATypeIntoHand.
            // The exile form and the mutate trigger: see ExilesUntilATypeAndTakesIt.
            if (Abilities(text).Any(a => (RevealsUntilATypeIntoHand.IsMatch(a) || ExilesUntilATypeAndTakesIt.IsMatch(a))
                    && !AbilityRepeats(MutateTrigger.Replace(Quoted.Replace(Parenthetical.Replace(a, " "), " "), " "))))
            {
                result |= CardEffect.Filter;
            }

            // A clash that comes again, after the in-passing gate: see ClashesWith.
            if (Abilities(text).Any(a => ClashesWith.IsMatch(a) && AbilityRepeats(Parenthetical.Replace(a, " "))))
            {
                result |= CardEffect.Filter;
            }

            // The two tags are EXCLUSIVE, ruled 2026-09-27 — "se ha CardAdvantage
            // non ha Filter" — overturning 2026-09-19, which had a card that
            // selects AND comes out ahead carry both. The hand tags had split on
            // it: every such card was tagged both up to 09-22, and on 09-23 the
            // human moved eight of them to CardAdvantage alone (Meat Locker,
            // Overlord of the Floodpits, Polygraph Orb, Star Charter …) while
            // Focus the Mind still carried both on the same words. Asked last,
            // after every rule that adds the draw. Asked PER ABILITY since
            // 2026-09-29, see SelectsAndGainsOnDifferentAbilities.
            if (result.HasFlag(CardEffect.CardAdvantage) && result.HasFlag(CardEffect.Filter)
                && !SelectsAndGainsOnDifferentAbilities(card, text)
                && !SelectsAndGainsOnDifferentModes(card, text)
                && !Hideaway.IsMatch(text))
            {
                result &= ~CardEffect.Filter;
            }

            // A CONDITIONAL GAIN is both tags, ruled 2026-11-06: the selection
            // every time, the card only sometimes. See DrawThenDiscardUnless.
            // The second shape is asked only of a card the count rules already
            // call CardAdvantage, so it adds Filter and never decides the card:
            // without that guard no card moved on 2026-11-06, and it stays to keep
            // a one-shot enters look (Wall of Omens' count) out of CardAdvantage.
            // A permanent or a card for the draw is the same shape, ruled
            // 2026-11-07: see PaysAPermanentOrACardForTheDraw.
            if (DrawThenDiscardUnlessGainsWhenMet(card, text) || LootInsteadDrawsMore.IsMatch(text)
                || (result.HasFlag(CardEffect.CardAdvantage) && SelectsEveryTimeGainsSometimes(text))
                || SurveilsEveryTimeKeepsWhatFits(text)
                || PaysAPermanentOrACardForTheDraw(card, text)
                || OneOfEachKeywordFromTheTop.IsMatch(text))
            {
                result |= CardEffect.CardAdvantage | CardEffect.Filter;
            }

            // Late, because B2 asks whether the card does anything else:
            // a small pump at instant speed is Buff only when it IS the card.
            // Ruled 2026-09-25; see EveryPumpIsBesideThePoint.
            // B2 holds for a cantrip that comes back to the hand too, ruled
            // 2026-12-13 ("perde Buff, B2 vale"): Killian's Confidence's
            // +1/+1 is a rider of its CardAdvantage, and the exemption of
            // 2026-12-12 that kept its Buff is gone.
            CardEffect besideThePump = result & ~CardEffect.Buff;
            if (result.HasFlag(CardEffect.Buff) && EveryPumpIsBesideThePoint(card, besideThePump))
            {
                result &= ~CardEffect.Buff;
            }

            // A new BASE for one creature of yours is a pump when it is the whole
            // card, the same B2 asked the other way round: Scale Up's 6/4 Wurm
            // (tagged 2026-10-20) is the card, Secret Identity's 3/4 Hero is one
            // mode of a Protection spell (untagged). Read 2026-10-27, and for ANY
            // target creature when the base power is three or more, 2026-11-05.
            // A FUSED card is two cards in one, so Double Jump's pump keeps the Buff
            // beside the bite of its other half, read 2026-12-12; see
            // BaseItHasForOneOfYours. A big base in a MODE needs no whole card
            // (BigBaseInAMode), and the counters a creature refills and
            // moves are asked here too (MovesCountersItRefills), both 2026-12-20.
            if (!result.HasFlag(CardEffect.Buff)
                && (((BaseForOneOfYours.IsMatch(text) || BigBaseForAnyCreature.IsMatch(text))
                        && (result & ~CardEffect.Filter) == CardEffect.None
                        && !(card.MacroType == MacroType.Creature && BaseHandedByActivation.IsMatch(text)))
                    || (BaseItHasForOneOfYours.IsMatch(text) && FusedCard.IsMatch(text))
                    || BigBaseInAMode(text, result)
                    || MovesCountersItRefills.IsMatch(text)))
            {
                result |= CardEffect.Buff;
            }

            return result;
        }
    }
}
