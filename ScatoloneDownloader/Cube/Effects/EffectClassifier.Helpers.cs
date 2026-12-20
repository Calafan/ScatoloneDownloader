using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// The questions that a regex cannot ask on its own: who an effect lands on,
    /// whether a loot comes out ahead, whether every pump is a tribe's. Part of
    /// <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        /// <summary>Whether every destroy-or-exile clause on the card points at
        /// something that answers nobody. Returns false when the card has no such
        /// clause at all, because then the tag came from damage, a fight, a shrink
        /// or an edict and this question does not apply to it.</summary>
        private static bool OnlyAnswersNobody(string text)
        {
            bool sawOne = false;

            foreach (Match match in AimedAtACreature.Matches(text))
            {
                sawOne = true;
                // A target that may be a creature on the battlefield OR a card in a
                // graveyard (Savior of Ollenbock) can still be theirs: only the
                // graveyard half answers nobody, so it is cut off before asking.
                if (!AnswersNobody.IsMatch(BattlefieldOrGraveyard.Replace(match.Value, "creature from the battlefield")))
                {
                    return false;
                }
            }

            return sawOne;
        }

        /// <summary>Whether some ONE line of the card searches for something other
        /// than a land. See <see cref="SearchesOnlyForALand"/> and
        /// <see cref="SearchesForSomethingElseToo"/> for what the veto costs and
        /// what keeps a mixed search in.</summary>
        private static bool FetchesSomethingWorthFetching(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                if (!TutorPatterns.Any(p => p.IsMatch(line)))
                {
                    continue;
                }

                if (SearchesOnlyForALand.IsMatch(line) && !SearchesForSomethingElseToo.IsMatch(line)
                    && !SearchesForANonbasicLand.IsMatch(line))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        /// <summary>Whether some ONE line of the card really takes a land off the
        /// battlefield. Read line by line for the same reason Disenchant is. See
        /// <see cref="LandAlreadyInAGraveyard"/>, <see cref="AuraOnALand"/> and
        /// <see cref="DestroysYourOwnLand"/> for the card behind each veto.</summary>
        private static bool AnswersALand(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                if (!LandDestructionPatterns.Any(p => p.IsMatch(line)))
                {
                    continue;
                }

                if (LandAlreadyInAGraveyard.IsMatch(line) || AuraOnALand.IsMatch(line)
                    || DestroysYourOwnLand.IsMatch(line))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        /// <summary>Whether some ONE line of the card is a real answer to an
        /// artifact or an enchantment. Read line by line rather than whole, so a
        /// modal card is judged mode by mode: Pyramids offers "destroy target Aura
        /// attached to a land" next to a damage-prevention mode, and neither
        /// should be able to excuse or condemn the other. See
        /// <see cref="TargetCardInAGraveyard"/>, blanked before the patterns are
        /// asked, and <see cref="SweepsCreaturesToo"/>,
        /// <see cref="ExileThatComesBack"/> and <see cref="DisenchantsYourOwn"/>
        /// for what each veto costs and buys. The exile of a Saga that gives the
        /// card back at a later chapter (<see cref="SagaGivesTheExiledBack"/>) is
        /// blanked first: it is Pacify, not Disenchant, as it is not Removal.</summary>
        private static bool AnswersAnArtifactOrEnchantment(string text)
        {
            text = SagaGivesTheExiledBack.Replace(text, " ");
            foreach (string line in text.Split('\n'))
            {
                if (!DisenchantPatterns.Any(p => p.IsMatch(TargetCardInAGraveyard.Replace(line, " "))))
                {
                    continue;
                }

                if (SweepsCreaturesToo.IsMatch(line) || ExileThatComesBack.IsMatch(line)
                    || DisenchantsYourOwn.IsMatch(line))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        /// <summary>Whether the card prevents damage aimed at something other than
        /// itself — the prevention half of Protection. See the patterns above for
        /// why a fog, a self-shield and "damage dealt BY a creature" are all out.</summary>
        private static bool PreventsDamageForSomebodyElse(Card card, string text)
        {
            if (!PreventDamageTo.IsMatch(text) && !PreventFromChosenSource.IsMatch(text))
            {
                return false;
            }

            // A prevention aimed at the PLAYER ALONE is Pacify and not this,
            // ruled 2026-09-22. Nothing of yours is being saved — the attack
            // simply stops mattering, which is what a Propaganda does. Asked by
            // blanking it and seeing whether the card still shields anything:
            // Ultimate Magic: Holy hands your permanents indestructible on the
            // same line and keeps both tags, while Deep Wood, Shield of the
            // Ages and Thought Lash do nothing else and were realigned.
            if (PreventsDamageToYouAlone.IsMatch(text))
            {
                string rest = PreventsDamageToYouAlone.Replace(text, " ");

                if (!PreventDamageTo.IsMatch(rest) && !PreventFromChosenSource.IsMatch(rest)
                    && !ProtectionPatterns.Any(p => p.IsMatch(rest)))
                {
                    return false;
                }
            }

            return !PreventForItself.IsMatch(text)
                && !PreventDealtBy.IsMatch(text)
                && !PreventsItsOwnDamage.IsMatch(text)
                && !PreventsForItselfByName(card);
        }

        /// <summary>"Prevent all combat damage that would be dealt to Diamond
        /// Weapon": an older card names itself where a modern one writes "this
        /// creature".</summary>
        private static bool PreventsForItselfByName(Card card)
        {
            string name = ShortName(card);
            if (name.Length == 0)
            {
                return false;
            }

            // A long name is also abbreviated to its first word in its own rules
            // text: Rasputin Dreamweaver writes "damage that would be dealt to
            // Rasputin". Checking the first word alone is safe because it is
            // matched immediately after "dealt to".
            int space = name.IndexOf(' ');
            string shortest = space > 0 ? name[..space] : name;

            string text = card.OracleText ?? string.Empty;
            int at = text.IndexOf("dealt to ", StringComparison.OrdinalIgnoreCase);
            return at >= 0 && text.AsSpan(at + 9).StartsWith(shortest, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>True when the only thing that read as Pacify is an untap lock
        /// the card puts on itself. Any outward-aimed Pacify wording elsewhere on
        /// the card keeps the tag, so Time Vault's self-tax is dropped while a card
        /// that both taxes itself and taps an opponent's creature is not.</summary>
        private static bool OnlyLocksItself(string text)
        {
            foreach (Regex outward in PacifyOutward)
            {
                if (outward.IsMatch(text))
                {
                    return false;
                }
            }

            return SelfUntapClause.IsMatch(text) || OnlyLocksLands(text);
        }

        /// <summary>True when every untap lock on the card holds down a LAND and
        /// no line locks a creature. See <see cref="UntapLockNamesALand"/>
        /// for the ruling; asked per line so a card that stops both keeps the
        /// tag on the creatures.</summary>
        private static bool OnlyLocksLands(string text)
        {
            bool sawLock = false;

            foreach (string line in text.Split('\n'))
            {
                if (!AnyUntapLock.IsMatch(line))
                {
                    continue;
                }

                if (UntapLockNamesAVictim.IsMatch(line) || !UntapLockNamesALand.IsMatch(line))
                {
                    return false;
                }

                sawLock = true;
            }

            return sawLock;
        }

        /// <summary>True when every "can't attack or block unless" on the card
        /// names the CARD ITSELF as the thing being held back. That is a price
        /// paid for a statline, the same reading <see cref="SelfCantAttack"/>
        /// gives a Wall — it just could not see this wording, because
        /// <c>OutwardCantAttack</c> matches "can't attack or block" first and
        /// vouches for the sentence before anyone asks whose creature it is.
        /// The subject is read per line, and older cards write their own name
        /// where a modern one says "this creature".</summary>
        private static bool CantAttackIsItsOwnPrice(Card card)
        {
            string text = card.OracleText ?? string.Empty;
            if (!CantAttackOrBlockUnless.IsMatch(text))
            {
                return false;
            }

            string name = ShortName(card);

            foreach (Match match in CantAttackOrBlockUnless.Matches(text))
            {
                int lineStart = text.LastIndexOf('\n', Math.Max(match.Index - 1, 0)) + 1;
                string before = text[lineStart..match.Index];

                if (GrantsTheRestrictionToATarget.IsMatch(before))
                {
                    return false;
                }

                if (!SelfReference.IsMatch(before)
                    && (name.Length == 0 || !before.Contains(name, StringComparison.OrdinalIgnoreCase)))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>True when everything that read as Pacify is the card paying
        /// its own way or swinging for one turn: a stun counter it puts on
        /// itself, a tap or a small base on its own attack trigger, or a "can't
        /// attack or block unless" about itself. Written by blanking those
        /// shapes and asking the Pacify patterns again, so a card that taps on
        /// attack AND locks somebody down elsewhere keeps the tag.</summary>
        private static bool OnlyACombatTrickOrItsOwnPrice(Card card)
        {
            string text = card.OracleText ?? string.Empty;
            bool ownPrice = CantAttackIsItsOwnPrice(card);

            if (!ownPrice && !TapsOnItsOwnAttack.IsMatch(text) && !StunsItselfAsADrawback.IsMatch(text)
                && !ShrinksOnItsOwnAttack.IsMatch(text))
            {
                return false;
            }

            string rest = ShrinksOnItsOwnAttack.Replace(
                StunsItselfAsADrawback.Replace(TapsOnItsOwnAttack.Replace(text, " "), " "), " ");
            if (ownPrice)
            {
                rest = CantAttackOrBlockUnless.Replace(rest, " ");
            }

            return !PacifyPatterns.Any(p => p.IsMatch(rest));
        }

        /// <summary>True when the only thing that read as Pacify restrains the
        /// player's OWN board — tapping a creature you control as a cost, or a
        /// card that stops your own creatures attacking. Written by blanking those
        /// phrases and asking the outward patterns again, so a card that taps one
        /// of yours AND one of theirs (Arena taps both, but only names the second
        /// obliquely) is judged on what is left rather than on which clause came
        /// first.</summary>
        private static bool OnlyRestrainsYourOwn(string text)
        {
            if (!TapsACreatureYouControl.IsMatch(text) && !YourOwnCreaturesCantAttack.IsMatch(text)
                && !PhasesOutYourOwn.IsMatch(text))
            {
                return false;
            }

            string rest = PhasesOutYourOwn.Replace(
                YourOwnCreaturesCantAttack.Replace(TapsACreatureYouControl.Replace(text, " "), " "), " ");
            return !PacifyOutward.Any(p => p.IsMatch(rest)) && !AnyUntapLock.IsMatch(rest);
        }

        /// <summary>True when everything that read as Pacify is a bare tap at
        /// sorcery speed. See <see cref="BareTap"/> for the ruling. Read per
        /// line, with the reminder text out, and a modal bullet takes the timing
        /// of the line that opens it (Tiller Engine's "Whenever a land you
        /// control enters tapped, choose one —"). What is left is asked the
        /// Pacify patterns again, so a card that also locks somebody down on
        /// another line keeps the tag (Wrath of Marit Lage's "Red creatures don't
        /// untap"). Blanking the attack-trigger taps from what is left too was
        /// tried and moved no card (2026-10-27).</summary>
        private static bool OnlyATapAtSorcerySpeed(Card card)
        {
            string original = card.OracleText ?? string.Empty;
            string text = Parenthetical.Replace(original, " ");
            bool preparedSorcery = (card.TypeLine ?? string.Empty).Contains("// Sorcery", StringComparison.Ordinal)
                && PreparedCard.IsMatch(original);
            if (!BareTap.IsMatch(text) && !(preparedSorcery && TapOrUntapTarget.IsMatch(text)))
            {
                return false;
            }

            // "You may cast this spell as though it had flash if you pay {2}
            // more" is instant speed too (Breaking Wave).
            bool flash = IsCastInResponse(card);
            bool sorcery = (card.TypeLine ?? string.Empty).Contains("Sorcery", StringComparison.Ordinal) && !flash;
            string name = ShortName(card);

            List<string> kept = [];
            string opener = string.Empty;
            bool blanked = false;

            foreach (string line in text.Split('\n'))
            {
                if (!line.StartsWith('•'))
                {
                    opener = line.Trim();
                }

                if ((BareTap.IsMatch(line) || (preparedSorcery && TapOrUntapTarget.IsMatch(line)))
                    && !TapWithALock.IsMatch(line)
                    && AtSorcerySpeed(opener, sorcery, flash, name))
                {
                    blanked = true;
                    continue;
                }

                kept.Add(line);
            }

            string rest = string.Join('\n', kept);
            return blanked && !PacifyPatterns.Any(p => p.IsMatch(rest));
        }

        /// <summary>True when a line flickers somebody's creature at instant
        /// speed. See <see cref="FlickerOfAnyCreature"/> for the ruling. Read per
        /// line like <see cref="OnlyATapAtSorcerySpeed"/>, a modal bullet taking
        /// the timing of the line that opens it: a line at sorcery speed (a
        /// sorcery, the card's own ETB without flash, a land, a chapter or an
        /// enchantment of yours entering) or on the card's own attack trigger
        /// does not count.</summary>
        private static bool FlickersSomebodyAtInstantSpeed(Card card)
        {
            string text = Parenthetical.Replace(card.OracleText ?? string.Empty, " ");
            if (!FlickerOfAnyCreature.IsMatch(text))
            {
                return false;
            }

            bool flash = IsCastInResponse(card);
            bool sorcery = (card.TypeLine ?? string.Empty).Contains("Sorcery", StringComparison.Ordinal) && !flash;
            string name = ShortName(card);
            string opener = string.Empty;

            foreach (string line in text.Split('\n'))
            {
                if (!line.StartsWith('•'))
                {
                    opener = line.Trim();
                }

                if (FlickerOfAnyCreature.IsMatch(line) && !AtSorcerySpeed(opener, sorcery, flash, name)
                    && !OwnAttackTrigger.IsMatch(opener) && !AnEnchantmentOfYoursEnters.IsMatch(opener))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether the ability a line opens happens only on your own
        /// turn: the card's own ETB without flash, a land of yours entering, a
        /// Saga chapter, an ability limited to the card's own attack (a boast,
        /// ActivatedOnlyOnItsOwnAttack), an ability that in practice comes only
        /// on your turn (OnlyOnYourTurn), or any line of a sorcery (Piercing
        /// Rays' forecast is activated in your upkeep alone, and it is the one
        /// sorcery whose tap is not the spell's own text).</summary>
        private static bool AtSorcerySpeed(string opener, bool sorcery, bool flash, string name)
        {
            if (sorcery || LandOrChapterTrigger.IsMatch(opener) || ActivatedOnlyOnItsOwnAttack.IsMatch(opener)
                || OnlyOnYourTurn.IsMatch(opener))
            {
                return true;
            }

            Match entering = OwnEntering.Match(opener);
            if (entering.Success && !flash)
            {
                string subject = entering.Groups["subject"].Value;
                if (subject.StartsWith("this ", StringComparison.OrdinalIgnoreCase)
                    || (name.Length > 0 && subject.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The number a card-count word stands for, or 0 when it is not
        /// a number at all ("draws cards equal to", "discards their hand").</summary>
        private static int CardCount(string word) => word.ToLowerInvariant() switch
        {
            "a" or "an" or "one" => 1,
            "two" => 2,
            "three" => 3,
            "four" => 4,
            "five" => 5,
            "six" => 6,
            "seven" => 7,
            _ => int.TryParse(word, out int parsed) ? parsed : 0,
        };

        /// <summary>True when the card PROVABLY draws more cards than it hands
        /// back. Both counts have to parse, so an unreadable one stays parity.
        /// </summary>
        private static bool LootDrawsMoreThanItPays(string text)
        {
            // Counted LINE BY LINE, because repeatability and cost belong to
            // the ability that loots and not to the card as a whole. Uthros
            // Scanship draws two and discards one on an ENTERS trigger and
            // carries Station further down; reading the colon in "Station (Tap
            // another creature you control:" as this loot's activation cost
            // made a one-shot look repeatable and handed it a card it never got.
            foreach (string line in text.Split('\n'))
            {
                int net = int.MinValue;

                foreach (Match m in DrawsThenDiscards.Matches(line))
                {
                    int drew = CardCount(m.Groups[1].Value), paid = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                foreach (Match m in DiscardsThenDraws.Matches(line))
                {
                    int paid = CardCount(m.Groups[1].Value), drew = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                // The cards handed back from your hand ON TOP of the library are
                // counted the same, read 2026-10-16: Brainsurge draws four and
                // puts two back, -1 +4 -2 = +1, and is CardAdvantage by hand;
                // Brainstorm (-1 +3 -2), Hidetsugu and Kairi and Dream Cache
                // net nothing and stay Filter alone.
                foreach (Match m in DrawsThenPutsBack.Matches(line))
                {
                    int drew = CardCount(m.Groups[1].Value), paid = CardCount(m.Groups[2].Value);
                    if (drew > 0 && paid > 0) { net = Math.Max(net, drew - paid); }
                }

                if (net == int.MinValue)
                {
                    continue;
                }

                // Everything else this line spends. See TheLootRepeats and
                // AdditionalCostDiscard for the ruling behind each subtraction.
                if (!TheLootRepeats(line) && !CastsItselfASecondTime.IsMatch(text)) { net -= 1; }

                if (AdditionalCostDiscard.IsMatch(text) || ActivationCostDiscard.IsMatch(line)) { net -= 1; }

                // A PERMANENT paid is not a card, ruled 2026-11-07 ("No, conta la
                // mano"): one on the battlefield is a card already played, so the
                // lands Soldevi Sage sacrifices cost nothing in the count, which
                // overturns the 2026-09-19 subtraction (-1 +3 -1 = +1, on a tap).
                if (net > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when every pump on the card is written INSIDE QUOTES —
        /// an ability the card hands to a token it creates (Chocobo Racetrack's
        /// Bird, Gysahl Greens') or to somebody else's creature (Armor Sliver's
        /// Slivers). What the card does is make the token or grant the ability;
        /// the pump belongs to whatever received it.
        /// <para>
        /// A quoted ability that pumps a TARGET used to be the exception and keep
        /// the tag. That exception was REMOVED on 2026-09-21, by the same ruling
        /// Burn got the day before: what a token does is the token's, whoever it
        /// points at. Seven reviewed cards hand a Mercenary or an Equipment a
        /// "{T}: Target creature you control gets +1/+0" and not one of them is
        /// tagged Buff — Mabel, At Knifepoint, Rakish Crew, Nezumi Linkbreaker,
        /// Wanted Griffin and two more.
        /// </para>
        /// <para>
        /// "Every pump" means every Buff wording, not only a +N/+N: Blacksmith's
        /// Talent hands its Sword token "+1/+1" in quotes and grants double
        /// strike outside them, and the double strike is the Buff (2026-09-25).
        /// </para></summary>
        private static bool OnlyPumpsInsideQuotes(string text) =>
            PumpInsideQuotes.IsMatch(text) && !PumpNumbers.IsMatch(Quoted.Replace(text, " "))
            && !BuffPatterns.Any(p => p.IsMatch(Quoted.Replace(text, " ")))
            && !GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "));

        /// <summary>True when the card hands somebody else a pump in a wording
        /// the subject gate cannot read: a counter names its beneficiary AFTER
        /// the numbers, a Role has no numbers at all, and a quoted pump handed
        /// to the equipped creature calls it "this creature". Asked wherever the
        /// classifier blanks a shape and checks whether a pump is left.</summary>
        private static bool HandsSomebodyElseAPump(string text) =>
            (CounterOnSomebodyElse.IsMatch(text) && !CounterForAnOpponent.IsMatch(text))
            || GivesARole.IsMatch(Quoted.Replace(text, " "))
            || GrantsAQuotedPump.IsMatch(Parenthetical.Replace(text, " "))
            || DoubleStrikeForAnother.IsMatch(text)
            || PlusMinusOnYours.IsMatch(text)
            || PlusMinusEitherWayOnTheEnchanted.IsMatch(text)
            || CounterMakesABigBase.IsMatch(text);

        /// <summary>True when the card's only pump goes to the creatures that
        /// share ITS NAME — its own copies, which is the card pumping itself.
        /// Ruled 2026-09-29 when the human took Buff off Gruff Triplets ("put
        /// +1/+1 counters equal to its power on each creature you control named
        /// Gruff Triplets", the two tokens it made of itself). Blanked and asked
        /// again, like the tribe, so a card that also pumps somebody else keeps
        /// the tag.</summary>
        private static bool OnlyPumpsItsOwnCopies(Card card, string text)
        {
            Regex itsCopies = new(@"[^.\n]*\beach (?:other )?creatures? you control named "
                + Regex.Escape(ShortName(card)) + @"\b[^.\n]*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            string rest = itsCopies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        /// <summary>True when the card's only pump is an Aura's said together
        /// with "can't attack": the pump is how the Aura pacifies, ruled
        /// 2026-12-20 on Cagemail's "+2/+2 and can't attack" (Pacify alone), as
        /// Stasis Field's base with defender is. "Can't attack you", "can't
        /// attack alone" and "can't block" leave the creature attacking and keep
        /// Buff (Vow of Lightning, Sightless Brawler, Maniacal Rage).</summary>
        private static bool OnlyPumpsWhatItPacifies(string text)
        {
            string rest = AuraPumpThatPacifies.Replace(text, " ");
            return rest != text
                && !BuffPatterns.Any(p => p.IsMatch(rest))
                && !HandsSomebodyElseAPump(rest);
        }

        /// <summary>A big base in one MODE of a spell is a big pump, Buff beside
        /// the other modes' tags, ruled 2026-12-20: Quandrix Charm's 5/5 beside
        /// its counter and its Disenchant, Perfected Theory's 4/5 beside its 1/1.
        /// A mode of a Protection spell stays the shield's (Secret Identity,
        /// 2026-10-27).</summary>
        private static bool BigBaseInAMode(string text, CardEffect otherTags) =>
            !otherTags.HasFlag(CardEffect.Protection) && BigBaseSaidInAMode.IsMatch(text);

        private static readonly Regex AuraPumpThatPacifies = Rx(
            @"enchanted creature gets \+\d+/\+\d+ and can't attack\.");

        // A creature that changes hands at every upkeep pumps for whoever holds
        // it that turn, often an opponent: Karona, False God's +3/+3 on its
        // attack is no Buff, ruled 2026-12-20 (Steal alone).
        private static readonly Regex ControlPassesEveryUpkeep = Rx(
            @"each player's upkeep, that player [^.\n]*gains control of");

        /// <summary>True when every Buff wording on the card sits inside a pump
        /// restricted to one creature type. Blank the tribal phrases out and ask
        /// again, so a lord that also pumps something unrestricted keeps the tag.
        /// </summary>
        private static bool OnlyPumpsATribe(string text)
        {
            if (!TribalPump.IsMatch(text) || PumpsATribeItMakes(text))
            {
                return false;
            }

            // Asked with PumpNumbers rather than BuffPatterns on purpose: the tribal
            // phrase stops at the verb, so the numbers it was about ("+2/+0 until
            // end of turn") survive the blanking and the bare "+N/+N until end of
            // turn" pattern would see them and vouch for a pump that is not there.
            string rest = TribalPump.Replace(text, " ");
            return !PumpNumbers.IsMatch(rest)
                && !CreaturesYouControlGet.IsMatch(rest)
                && !(CounterOnSomebodyElse.IsMatch(rest) && !CounterForAnOpponent.IsMatch(rest));
        }

        /// <summary>A lord whose tribe the card itself hands to any creature, again
        /// and again, is no tribe: ruled 2026-11-29 ("Buff: la tribù se la fa",
        /// 1 of 1 reviewed) for Beorn the Fierce, whose "Other Bears you control
        /// get +2/+2" pumps whatever creature its combat trigger made "a Bear in
        /// addition to its other types". The grant must repeat (a trigger or an
        /// activated ability, Chainer's reanimated Nightmares follow, unreviewed)
        /// and must not need the tribe first: Captivating Vampire steals by
        /// tapping five Vampires, so its Vampires stay a tribe.</summary>
        private static bool PumpsATribeItMakes(string text)
        {
            foreach (Match grant in RepeatedGrantOfAType.Matches(text))
            {
                string tribe = grant.Groups["tribe"].Value;
                string beforeTheType = grant.Value[..(grant.Groups["tribe"].Index - grant.Index)];
                Regex namesTheTribe = new(@"\b" + Regex.Escape(tribe) + @"s?\b", RegexOptions.CultureInvariant);
                if (namesTheTribe.IsMatch(beforeTheType))
                {
                    continue;
                }

                if (TribalPump.Matches(text).Any(pump => namesTheTribe.IsMatch(pump.Value)))
                {
                    return true;
                }
            }

            return false;
        }

        // Case-SENSITIVE like TribalPump: the type is the capitalised word.
        private static readonly Regex RepeatedGrantOfAType = new(
            @"^(?:(?i:at the beginning of|whenever)|[^\n:]{1,80}:)[^\n]*?\b(?:becomes|is) an? (?<tribe>[A-Z][\w']+) in addition to its other (?:creature )?types",
            RegexOptions.Multiline | RegexOptions.CultureInvariant);

        /// <summary>True when what the card makes is a CREATURE — said outright,
        /// said in a named token's reminder text, or made as a copy of one.
        /// </summary>
        private static bool MakesACreatureBody(string text) =>
            CreatureTokenWording.IsMatch(text)
            || NamedTokenIsACreature.IsMatch(text)
            || TokenCopiesACreature(text)
            || AmassesAnArmy.IsMatch(text);

        /// <summary>A token copy is a body unless the thing being copied is a
        /// noncreature permanent, ruled 2026-09-19: Esoteric Duplicator copies
        /// an artifact and Firion an Equipment, and neither puts anything on the
        /// board to attack with. Asked of the LINE that makes the copy, because
        /// the type word that answers it sits in the trigger beside the verb.
        /// </summary>
        // …and the copy of a permanent ATTACHED to a creature is an Aura or an
        // Equipment, whatever creature the line names to attach it to (Arna
        // Kennerüd, Three Dog: both untagged), 2026-10-15.
        private static readonly Regex CopiesWhatIsAttached = Rx(
            @"token that's a copy of (?:that|the|each) (?:\w+ )?(?:permanent|aura|equipment) attached\b");

        /// <summary>A token that is a copy of the card ITSELF, by its name, on a card
        /// whose front face is no creature: Jace, Mirror Mage's kicker makes "a
        /// token that's a copy of Jace", a planeswalker, and puts no body on the
        /// board. Ruled 2026-11-24 ("copia di planeswalker, non un corpo creatura"),
        /// the same reading as the copy of an artifact or a land
        /// (<see cref="NoncreatureBeingCopied"/>), for which the line names a
        /// type; here it names the card. The clause is blanked so a body made on
        /// another line still counts.</summary>
        private static string WithoutASelfCopyOfANoncreature(Card card, string text)
        {
            if (FrontFaceIsACreature(card))
            {
                return text;
            }

            string shortName = ShortName(card);
            if (shortName.Length < 3)
            {
                return text;
            }

            return Rx(@"tokens? that's a copy of " + Regex.Escape(shortName) + @"\b[^.\n]*").Replace(text, " ");
        }

        private static bool TokenCopiesACreature(string text)
        {
            foreach (string line in text.Split('\n'))
            {
                if (!AnyTokenCopy.IsMatch(line) || CopiesWhatIsAttached.IsMatch(line))
                {
                    continue;
                }

                if (line.Contains("creature", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                // No type word at all means a copy of something unspecified,
                // which is read as a creature; a noncreature type named on the
                // line rules this line out and the next one is tried.
                if (!NoncreatureBeingCopied.IsMatch(line))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when the card's Treasures are extra mana rather than a
        /// rider: several at once, or made by an ACTIVATED ability you can use
        /// again and again (Fountainport, Treasure Dredger, Warren Soultrader).
        /// ONE Treasure per TRIGGER is never Ramp, ruled 2026-09-29 — "un
        /// Treasure per trigger mai" — which overturns the "over and over" half
        /// of the 2026-09-18 ruling: on 09-23 the human had taken Ramp off
        /// Jolene, Orochi Soul-Reaver, Sword of Wealth and Power and Edward
        /// Kenway, whose triggers each make one. "A Treasure for each" on a
        /// trigger is still one per trigger (Edward Kenway). The reminder text
        /// is blanked first, because it carries a colon and would read as an
        /// activation. An Eldrazi Spawn or Scion is read as a Treasure since
        /// 2026-11-09, see SpawnOrScionToken.</summary>
        private static bool TreasureAlsoRamps(string text)
        {
            text = SpawnOrScionToken.Replace(text, "treasure $1");
            text = TreasuresForExcessDamage.Replace(
                TreasureReminderText.Replace(
                    TreasureForSomebodyElse.Replace(TreasureATokenMakes.Replace(text, " "), " "), " "), " ");

            return MakesATreasure.IsMatch(text)
                && (SeveralTreasures.IsMatch(text) || ActivatedTreasureMaker.IsMatch(text)
                    || text.Split('\n').Any(line => TreasureForEach.IsMatch(line) && !RecurringTrigger.IsMatch(line)));
        }

        /// <summary>True when EVERY line that adds mana charges mana for it and
        /// hands back no more than it took, so the card converts colour without
        /// adding any. Per line for the same reason as
        /// <see cref="AllManaIsRestricted"/>: one free ability is enough to make
        /// the card ramp, however many paid ones sit beside it.</summary>
        private static bool EveryManaAbilityIsPaidAndPoor(string text)
        {
            bool addsAny = false;
            foreach (string line in text.Split('\n'))
            {
                if (!line.Contains(": Add ", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                addsAny = true;
                if (!PaidManaAbility.IsMatch(line) || PaidManaGivesBackMore.IsMatch(line) || SymbolRunBeatsTheCost(line))
                {
                    return false;
                }
            }

            return addsAny;
        }

        /// <summary>True when the line adds a run of mana symbols and the mana it
        /// costs is not at least as large. A cost symbol that is not a number or a
        /// plain colour ({X}, a hybrid) counts as "more", as the run did before.</summary>
        private static bool SymbolRunBeatsTheCost(string line)
        {
            Match m = PaidManaSymbolRun.Match(line);
            if (!m.Success)
            {
                return false;
            }

            int paid = 0;
            foreach (Match s in Regex.Matches(m.Groups[1].Value, @"\{([^}]+)\}"))
            {
                string symbol = s.Groups[1].Value;
                if (int.TryParse(symbol, out int generic))
                {
                    paid += generic;
                }
                else if (symbol.Length == 1 && "wubrgWUBRG".Contains(symbol[0]))
                {
                    paid++;
                }
                else if (!symbol.Equals("T", StringComparison.OrdinalIgnoreCase) && !symbol.Equals("Q", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return Regex.Matches(m.Groups[2].Value, @"\{").Count > paid;
        }

        /// <summary>True when EVERY line that fixes colour is a mana SOURCE — a
        /// bare tap, since 2026-10-13 a trigger that charges no mana (Nissa,
        /// Resurgent Animist), or since 2026-09-29 any activation whose cost holds no mana
        /// ("solo il mana converte": a life, energy, a sacrifice, the tap of
        /// other permanents, a mill leave it a source). Per line for the same
        /// reason as <see cref="AllManaIsRestricted"/>: one ability paid in
        /// mana is enough to make the card fix, however many free ones sit next
        /// to it (Mana Prism taps for {C} and pays {1} for the colour).
        /// <para>
        /// Typecycling backs out first: it vouches for the tag on its own, from a
        /// line that mentions no mana at all, and the loop below would not see it.
        /// So does a TREASURE, which fixes however it is paid for (2026-09-18) —
        /// its own reminder is an activation with no mana in the cost.
        /// </para>
        /// </summary>
        private static bool EveryFixerIsASource(string text)
        {
            if (TypeCycling.IsMatch(text) || MakesATreasure.IsMatch(TreasureATokenMakes.Replace(text, " ")))
            {
                return false;
            }

            bool sawFixer = false;
            foreach (string line in text.Split('\n'))
            {
                if (!FixesColourOnThisLine.IsMatch(line))
                {
                    continue;
                }

                sawFixer = true;
                bool source = BareTapAdds.IsMatch(line)
                    || (ActivatedAdd.IsMatch(line) && !PaidManaAbility.IsMatch(line))
                    || FreeTriggeredAdd.IsMatch(line);
                if (!source || ManaGrantedToLands.IsMatch(line) || SpendsATokenBoughtWithMana(text, line))
                {
                    return false;
                }
            }

            return sawFixer;
        }

        /// <summary>True when the card is TYPED Treasure. See TreasureItself.</summary>
        private static bool IsATreasure(Card card) =>
            (card.TypeLine ?? string.Empty).Contains("Treasure", StringComparison.OrdinalIgnoreCase);

        /// <summary>The card's text without the LAND FACE of a double-faced
        /// card whose back is a land and whose front is not — modal, or since
        /// 2026-10-15 transformed. See LandFaceStarts.</summary>
        private static string WithoutALandFace(Card card, string text)
        {
            string[] faces = (card.TypeLine ?? string.Empty).Split(" // ");
            if (faces.Length < 2 || !faces[1].Contains("Land", StringComparison.Ordinal)
                || faces[0].Contains("Land", StringComparison.Ordinal))
            {
                return text;
            }

            // A land face that taps for MORE than one stays: The Core, Ramp and
            // ManaFixing by the 2026-10-13 ruling, and Gold-Forge Garrison.
            Match land = LandFaceStarts.Match(text);
            if (!land.Success)
            {
                return text;
            }

            string face = text[land.Index..];
            return LandTapsForMoreThanOne.IsMatch(face) || LandFaceTapsForSeveral.IsMatch(face) ? text : text[..land.Index];
        }

        /// <summary>True when the line sacrifices a TOKEN for its mana and the
        /// card makes that token with an ability paid in mana — Diamond
        /// Kaleidoscope pays {3} for the Prism it later cracks for any colour,
        /// so the mana is paid, one line up.</summary>
        private static bool SpendsATokenBoughtWithMana(string text, string line)
        {
            Match spent = SacrificesATokenForMana.Match(line);
            return spent.Success
                && Rx(@"^[^\n:]*\{[\dwubrg]\}[^\n:]*: create [^\n]*\b" + Regex.Escape(spent.Groups["token"].Value) + @"\b",
                    RegexOptions.Multiline).IsMatch(text);
        }

        /// <summary>True when EVERY line that adds mana restricts what it may be
        /// spent on. A card with one restricted ability and one free one still
        /// fixes, which is why this is per line rather than a match anywhere.
        /// </summary>
        private static bool AllManaIsRestricted(string text)
        {
            bool addsAny = false;
            foreach (string line in text.Split('\n'))
            {
                if (!line.Contains("add ", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                addsAny = true;
                if (!RestrictedMana.IsMatch(line))
                {
                    return false;
                }
            }

            return addsAny;
        }

        /// <summary>Whether the card shields an AREA statically, with no condition
        /// in the sentence that does it. See AreaShield for the ruling.</summary>
        private static bool ShieldsAnAreaStatically(string text)
        {
            string plain = ProtectionFromAType.Replace(Parenthetical.Replace(text, " "), " ");

            foreach (Match match in AreaShield.Matches(plain))
            {
                int start = plain.LastIndexOf(". ", match.Index, StringComparison.Ordinal);
                int lineStart = plain.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                start = Math.Max(start < 0 ? 0 : start + 2, lineStart);
                int end = plain.IndexOfAny(['.', '\n'], match.Index + match.Length);
                string sentence = plain[start..(end < 0 ? plain.Length : end)];

                // The monarch the card makes you as it enters is no condition
                // (Dawnglade Regent, see ShieldCondition).
                if (CrownsYouOnEntering.IsMatch(plain))
                {
                    sentence = TheCardsOwnCondition.Replace(sentence, " ");
                }

                if (!ShieldCondition.IsMatch(sentence) && !TribeInFrontOfTheArea.IsMatch(sentence))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly Regex ItOpensTheSentence = Rx(@"^\s*it\b");

        // The RECIPIENT of the damage the subject deals is not who the grant
        // after "and" goes to: in "Ellie deals 2 damage to target player and
        // gains indestructible until end of turn" Ellie gains it, and "target
        // player" vouched for a shield on somebody else (Ellie, Vengeful Hunter,
        // Burn and Sacrifice by hand; read 2026-11-10, the one Protection FP).
        private static readonly Regex DamageRecipientBeforeAGrant =
            Rx(@"\bdamage to (?:up to \w+ )?(?:target|any|each|another)\b[^.:;\n]*?(?=\band (?:gains?|gets?)\b)");

        private static readonly Regex HeOrSheOpensTheSentence = Rx(@"^\s*(?:he|she)\b");

        /// <summary>Whether every match of <paramref name="patterns"/> lands on the
        /// card itself, judged by the subject written in front of it. The window is
        /// the current LINE only (oracle text puts one ability per line), so a
        /// "target" in an unrelated ability cannot vouch for a self-buff two lines
        /// down. One match aimed elsewhere is enough to keep the tag.</summary>
        private static bool AimsOnlyAtItself(string text, Regex[] patterns, Card card, bool bareIsSelf)
        {
            string ownName = ShortName(card);
            bool sawSelf = false;

            foreach (Regex pattern in patterns)
            {
                foreach (Match match in pattern.Matches(text))
                {
                    int lineStart = text.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                    // The window was 80 characters and that truncated the trigger
                    // word itself on the longer abilities, which turned the strip
                    // below into a no-op exactly where it was needed: Angelic
                    // Protector's second pattern matched at "+0/+3" and looked
                    // back on "…ever this creature becomes the TARGET of a spell
                    // or ability, this creature gets". The clause cut and the
                    // trigger strip are the real bounds; 240 only stops a window
                    // running off into a neighbouring sentence that has neither.
                    int from = Math.Max(lineStart, match.Index - 240);
                    string before = text.Substring(from, match.Index - from);

                    // The subject of an effect is in its OWN clause, so cut the
                    // window back to the last colon or sentence end. Without this
                    // the ACTIVATION COST supplies a false beneficiary: "Tap an
                    // untapped creature you control: THIS CREATURE gets +1/+1"
                    // pumps nobody but itself, and so do Karplusan Giant, Vodalian
                    // War Machine and Comet Crawler's "sacrifice ANOTHER creature.
                    // If you do, this creature gets +2/+2". Added 2026-09-17.
                    int clause = Math.Max(before.LastIndexOf(':'), before.LastIndexOf(". ", StringComparison.Ordinal));
                    string previous = clause >= 0 ? before[..clause] : string.Empty;
                    if (clause >= 0)
                    {
                        before = before[(clause + 1)..];
                    }

                    // "IT" opening the sentence is whatever the sentence before it
                    // was about: Pristine Skywise's "untap THIS CREATURE. IT gains
                    // protection" shields itself, while Lightfoot Technique's "put
                    // a counter on TARGET CREATURE. IT gains indestructible"
                    // shields the target. Added 2026-09-29.
                    // The sentence before is cut at its COLON too, for the reason
                    // the clause above is: an activation cost is not what the
                    // sentence is about. Trench Behemoth's "Return a land YOU
                    // CONTROL to its owner's hand: Untap this creature. It gains
                    // hexproof" let the cost's "land you control" pass for a
                    // beneficiary and kept a self-shield tagged. A reading of the
                    // 2026-09-29 ruling ("IT opening a sentence after 'this
                    // creature' was read as the card itself"), 2026-10-24.
                    // The sentence before may name the card by its NAME instead,
                    // read 2026-11-29 under the same ruling: Silvar's "Sacrifice a
                    // Human: Put a +1/+1 counter on Silvar. It gains indestructible
                    // until end of turn" shields Silvar (a sacrifice-fed self-shield
                    // is untagged on 10 of 10 reviewed cards).
                    string sentenceBefore = previous[(Math.Max(previous.LastIndexOf(". ", StringComparison.Ordinal),
                        previous.LastIndexOf(':')) + 1)..];
                    bool sentenceBeforeIsAboutItself = SelfReference.IsMatch(sentenceBefore)
                        || (ownName.Length > 0 && sentenceBefore.Contains(ownName, StringComparison.OrdinalIgnoreCase));

                    if (ItOpensTheSentence.IsMatch(before)
                        && sentenceBeforeIsAboutItself
                        && !Beneficiary.IsMatch(sentenceBefore))
                    {
                        sawSelf = true;
                        continue;
                    }

                    // "HE" or "SHE" is always the card: only a legendary
                    // character is written that way, and only about itself —
                    // Miles Morales's back face "put a counter on Ultimate
                    // Spider-Man. HE gains hexproof". Added 2026-09-29.
                    if (HeOrSheOpensTheSentence.IsMatch(before))
                    {
                        sawSelf = true;
                        continue;
                    }

                    // The TRIGGER supplies a false beneficiary the same way the
                    // cost does, and that was the single biggest source of wrong
                    // Buff tags (found 2026-09-21): "Landfall — Whenever A LAND
                    // YOU CONTROL enters, Ambrosia Whiteheart gets +1/+0" pumps
                    // nobody but Ambrosia, and a dozen more trigger off "ANOTHER
                    // creature you control" or off something happening "EACH
                    // turn".
                    //
                    // It is stripped for the BENEFICIARY question only, not for
                    // the SELF question, and that asymmetry is the whole point:
                    // "Whenever THIS CREATURE attacks, IT gets +1/+1" keeps its
                    // self-reference in the trigger and nowhere else, so cutting
                    // the window for both questions reads it as a gift to
                    // somebody. Measured both ways — cutting for both is 22
                    // false positives worse than doing nothing.
                    string effectOnly = DamageRecipientBeforeAGrant.Replace(TriggerClause.Replace(before, " "), " ");

                    if (Beneficiary.IsMatch(effectOnly)
                        || Beneficiary.IsMatch(AfterCounterClause(text, match)))
                    {
                        return false;
                    }

                    if (SelfReference.IsMatch(before)
                        || (ownName.Length > 0 && before.Contains(ownName, StringComparison.OrdinalIgnoreCase)))
                    {
                        sawSelf = true;
                        continue;
                    }

                    if (GrantVerb.IsMatch(effectOnly) || !bareIsSelf)
                    {
                        return false;
                    }

                    sawSelf = true;
                }
            }

            return sawSelf;
        }

        /// <summary>The one wording that names its beneficiary AFTER the ability:
        /// "put an indestructible counter on target creature". Deliberately gated
        /// on the word "counter" rather than reading ahead in general — a general
        /// look-ahead reads "gets +1/+1 for each other creature you control" as a
        /// gift to those creatures, when it is a self-buff that merely counts
        /// them. Empty for every other shape, and stops at "." and "(" so
        /// reminder text ("Ward {2} (Whenever this creature becomes the target
        /// ...)") cannot vouch for itself.</summary>
        private static string AfterCounterClause(string text, Match match)
        {
            int start = match.Index + match.Length;
            int end = Math.Min(text.Length, start + 50);

            if (!text.AsSpan(start, end - start).StartsWith(" counter", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            for (int i = start; i < end; i++)
            {
                if (text[i] is '\n' or '(' or '.')
                {
                    return text.Substring(start, i - start);
                }
            }

            return text.Substring(start, end - start);
        }

        /// <summary>The name a card uses to refer to itself in its own rules text:
        /// the front face, cut at the comma ("Multani, Yavimaya's Avatar" writes
        /// "Multani gets +1/+1").</summary>
        private static string ShortName(Card card)
        {
            string name = card.Name ?? string.Empty;

            int slash = name.IndexOf(" //", StringComparison.Ordinal);
            if (slash > 0)
            {
                name = name.Substring(0, slash);
            }

            int comma = name.IndexOf(',');
            if (comma > 0)
            {
                name = name.Substring(0, comma);
            }

            return name.Trim();
        }

        /// <summary>Whether the card's effect can be deployed in response: an
        /// instant, a card with flash, or anything with an activated ability (a
        /// cost, then a colon — Mother of Runes' <c>{T}:</c>, a Circle of
        /// Protection's <c>{1}:</c>). Sorceries, static abilities and
        /// enter-the-battlefield triggers do not qualify.</summary>
        private static bool IsInstantSpeed(Card card)
        {
            if (IsCastInResponse(card))
            {
                return true;
            }

            string text = card.OracleText ?? string.Empty;

            foreach (Regex pattern in ActivatedAbility)
            {
                if (pattern.IsMatch(text))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether the CARD itself is cast in response: an instant, a
        /// card with flash, or one that "may cast this spell as though it had
        /// flash" — the old Auras' way of saying it (Mystic Veil, Relic Ward,
        /// Ward of Lights, all tagged Protection and none read before
        /// 2026-09-28).</summary>
        private static bool IsCastInResponse(Card card)
        {
            if ((card.TypeLine ?? string.Empty).Contains("Instant", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (string keyword in card.Keywords ?? [])
            {
                if (string.Equals(keyword, "Flash", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            string text = card.OracleText ?? string.Empty;

            return FlashLine.IsMatch(text) || CastAsThoughItHadFlash.IsMatch(text) || AttachedAsItTurnsFaceUp.IsMatch(text);
        }

        // A MORPH Aura goes on the creature as it is turned face up, a special
        // action taken any time, so it lands at instant speed like a flash Aura:
        // Gift of Doom's "As this Aura is turned face up, you may attach it to a
        // creature" (1 of 1 reviewed, tagged). A reading of two 2026-09-28/29
        // lines in docs/ontology/Protection.md: a card "turned FACE UP (Essence
        // of Antiquity) ... counts as held up", and "A FLASH Aura still answers".
        private static readonly Regex AttachedAsItTurnsFaceUp = Rx(@"\bas this aura is turned face up, you may attach it\b");

        // The keyword as printed, for a card whose keyword list is missing.
        private static readonly Regex FlashLine = Rx(@"^flash\b", RegexOptions.Multiline);

        // …unless only for a COMMANDER, which a cube never has (Timely Ward).
        private static readonly Regex CastAsThoughItHadFlash = Rx(@"cast this spell as though it had flash(?! if it targets a commander)");

        /// <summary>Whether a Protection effect can be HELD UP: the card is cast
        /// in response, or the LINE carrying one of the pattern's matches is an
        /// activated ability or a reactive trigger (see ReactiveTrigger). Asked
        /// per line since 2026-09-28 — asked of the whole card, any unrelated
        /// activation vouched for a static shield: Flickering Ward's "{W}:
        /// return this Aura" for its protection from a colour, Paladin's Arms'
        /// equip cost for its ward. Reminder text is blanked first, because
        /// ward's own reminder says "whenever it becomes the target".
        /// <para>
        /// An activation limited to SORCERY SPEED does not hold anything up
        /// (see OnlyAsASorcery).
        /// </para></summary>
        private static bool HeldUp(Card card, string text, Regex pattern)
        {
            if (IsCastInResponse(card))
            {
                return pattern.IsMatch(text);
            }

            foreach (Match match in pattern.Matches(text))
            {
                int start = text.LastIndexOf('\n', Math.Max(0, match.Index - 1)) + 1;
                int end = text.IndexOf('\n', match.Index);

                // A modal BULLET belongs to the trigger or activation that
                // introduces it (Kykar's "whenever you cast a noncreature spell,
                // choose one — • exile another target creature you control"), so
                // the lines above it are read with it. Added 2026-09-29.
                while (start > 0 && text.AsSpan(start).TrimStart().StartsWith("•"))
                {
                    start = text.LastIndexOf('\n', Math.Max(0, start - 2)) + 1;
                }

                string line = Parenthetical.Replace(text[start..(end < 0 ? text.Length : end)], " ");

                if ((ActivatedAbility.Any(a => a.IsMatch(line)) && !OnlyAsASorcery.IsMatch(line))
                    || ReactiveTrigger.IsMatch(line))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The card's text with every shield an AURA or an EQUIPMENT
        /// gives the creature it is ON blanked out, unless the card itself comes
        /// in at instant speed. Ruled 2026-09-29 on the regeneration Auras —
        /// "quello non è protection: non è instant e non è ad area": Carapace,
        /// Thrull Retainer, The Brute and Regeneration say "Regenerate enchanted
        /// creature" behind a cost you can pay in response, but the Aura was put
        /// there at sorcery speed, which is the 2026-09-28 line ("niente auree o
        /// equip, salvo si possano usare a velocità istantanea") read to the
        /// end. A flash Aura still answers (Fae Flight, Shardmage's Rescue), and
        /// an ability the Aura hands its creature IN QUOTES shields somebody else
        /// and stays (Samite Blessing, Healer's Headdress).</summary>
        private static string WithoutAWornShield(Card card, string text)
        {
            string type = card.TypeLine ?? string.Empty;

            bool worn = type.Contains("Aura", StringComparison.Ordinal)
                || type.Contains("Equipment", StringComparison.Ordinal)
                || BecomesAnAura.IsMatch(text);

            return worn && !IsCastInResponse(card) ? ItsOwnCreature.Replace(text, " ") : text;
        }

        // A clause about the creature the card is on, stopped at a quote so that
        // an ability granted in quotes is left standing.
        private static readonly Regex ItsOwnCreature = Rx(@"[^.\n""]*\b(?:enchanted|equipped) creature\b[^.\n""]*");

        // A Licid is a creature until it becomes the Aura (Nurturing Licid), and
        // a creature that dies and comes back "as an Aura enchantment with
        // enchant creature you control" shields the creature it lands on, which
        // is the host and not a stranger: ruled 2026-11-24 on Bronzehide Lion,
        // Protection withheld ("{G}{W}: Enchanted creature gains indestructible"
        // is its host's, like any Aura's; 1 of 1 reviewed, untagged).
        private static readonly Regex BecomesAnAura = Rx(@"\bbecomes an aura\b|\bit's an aura enchantment with enchant\b");

        // A shield on a creature the same line DESTROYS at the next end step
        // saves nothing, ruled 2026-09-29 on Glyph of Destruction ("il muro viene
        // distrutto alla fine, non è una protezione"): its "prevent all damage
        // that would be dealt to it" buys one combat and the Wall is gone. The
        // whole line is blanked from what Protection reads. "Destroy or sacrifice
        // it at the beginning of the next end step" is on 15 reviewed cards and
        // none is Protection; Glyph was the one proposal it moves.
        private static readonly Regex ShieldForTheDoomed =
            Rx(@"^[^\n]*\b(?:destroy|sacrifice) (?:it|that creature) at the beginning of the next end step\b[^\n]*",
                RegexOptions.Multiline);

        // A shield whose recipient is chosen at SORCERY SPEED answers nothing.
        // First ruled for the BLINK on 2026-09-29: Lilysplash Mentor exiles
        // your own creature for {1}{G}{U} "Activate only as a sorcery", which is
        // a second enters trigger, and the human took its Protection off. Asked
        // of the blink alone until 2026-11-10, because a shield that lasts the
        // turn was held to cover it at sorcery speed (Endurance Bobblehead's
        // indestructible "until end of turn", ruled by name on 2026-09-25).
        // RULED 2026-11-10 under the definition (Protection.md, Held up): Bobblehead
        // loses the tag like Last Night Together, a sorcery whose indestructible
        // until end of turn is Buff alone, and so does every shield on such a
        // line (Burdened Stoneback, Daring Fiendbonder's indestructible counter).
        private static readonly Regex OnlyAsASorcery =
            Rx(@"activate (?:this ability )?only (?:as a sorcery|any time you could cast a sorcery)");

        // The two shapes an activated ability's cost takes before its colon. Both
        // are bounded to a single line so an unrelated symbol cannot pair with a
        // later colon.
        //
        // Loyalty abilities ("+1:", "-2:") are deliberately NOT here: a
        // planeswalker activates at sorcery speed, so it fails the gate the same
        // way a sorcery does. That is also why this cannot simply look for "any
        // short prefix then a colon".
        private static readonly Regex[] ActivatedAbility =
        [
            // 60, not 40, since 2026-10-14: Arwen, Mortal Queen's "{1}, Remove
            // an indestructible counter from Arwen:" is 45 characters past the
            // brace.
            Rx(@"\{[^}\n]+\}[^:\n]{0,60}:"),
            // "put" joined 2026-12-08: Hidden
            // Retreat's and Penance's "Put a card from your hand on top of your
            // library:" is held up like any cost (Protection by hand, 2 of 2).
            // Every line of the store that opens with it before a colon is a
            // cost: the five others put a -1/-1 counter (Wall of Roots, Devoted
            // Druid) or the card on top (Leashling).
            Rx(@"^(?:sacrifice|discard|pay|exile|tap|untap|remove|return|reveal|put)\b[^:\n]{0,50}:",
                RegexOptions.Multiline),
        ];
    }
}
