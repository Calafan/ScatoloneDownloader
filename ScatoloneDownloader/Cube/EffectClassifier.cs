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

        // Read by Tutor and LandDestruction.
        private const string BasicLandType = @"\b(?:plains|islands?|swamps?|mountains?|forests?)\b";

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

            // Counter and Steal come before the ritual rider below, which asks for them.
            if (IsCounter(card, text))
            {
                result |= CardEffect.Counter;
            }

            if (IsWipe(text))
            {
                result |= CardEffect.Wipe;
            }

            if (IsRegrowth(card, text))
            {
                result |= CardEffect.Regrowth;
            }

            if (IsSteal(text))
            {
                result |= CardEffect.Steal;
            }

            if (IsRemoval(card, text))
            {
                result |= CardEffect.Removal;
            }

            if (IsBurn(card, text))
            {
                result |= CardEffect.Burn;
            }

            if (IsRamp(card, text, result))
            {
                result |= CardEffect.Ramp;
            }

            if (IsManaFixing(card, text))
            {
                result |= CardEffect.ManaFixing;
            }

            if (IsPacify(card, text))
            {
                result |= CardEffect.Pacify;
            }

            if (IsBounce(text))
            {
                result |= CardEffect.Bounce;
            }

            if (IsDiscard(text))
            {
                result |= CardEffect.Discard;
            }

            if (IsTokens(card, text))
            {
                result |= CardEffect.Tokens;
            }

            if (IsReanimate(card, text))
            {
                result |= CardEffect.Reanimate;
            }

            if (IsCheat(text))
            {
                result |= CardEffect.Cheat;
            }

            if (IsMill(text))
            {
                result |= CardEffect.Mill;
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

            if (IsSacrifice(text))
            {
                result |= CardEffect.Sacrifice;
            }

            if (IsProtection(card, text))
            {
                result |= CardEffect.Protection;
            }

            if (IsDisenchant(text))
            {
                result |= CardEffect.Disenchant;
            }

            if (IsLandDestruction(text))
            {
                result |= CardEffect.LandDestruction;
            }

            if (IsTutor(text))
            {
                result |= CardEffect.Tutor;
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

            CardEffect besideTheSelection = result & ~CardEffect.Filter & ~CardEffect.CardAdvantage;
            if (PumpsSomebodyElse(card, text))
            {
                besideTheSelection |= CardEffect.Buff;
            }

            // A scry or surveil made once, beside what the card is for, is noise.
            // Asked once every other tag is known, because a spell is judged by
            // whether it does anything else. See SelectsOnlyInPassing.
            if (result.HasFlag(CardEffect.Filter)
                && SelectsOnlyInPassing(card, text, besideTheSelection))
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

            if (IsBuff(card, text, result))
            {
                result |= CardEffect.Buff;
            }

            return result;
        }
    }
}
