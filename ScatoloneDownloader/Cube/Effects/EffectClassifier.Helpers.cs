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

                if (AnyUntapLock.IsMatch(TapsALandThatStaysTapped.Replace(line, " "))
                    && (UntapLockNamesAVictim.IsMatch(line) || !UntapLockNamesALand.IsMatch(line)))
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
            bool sorceryFace = (card.TypeLine ?? string.Empty).Contains("Sorcery", StringComparison.Ordinal);
            if (!BareTap.IsMatch(text) && !(sorceryFace && TapOrUntapTarget.IsMatch(text)))
            {
                return false;
            }

            // "You may cast this spell as though it had flash if you pay {2}
            // more" is instant speed too (Breaking Wave).
            bool flash = IsCastInResponse(card);
            bool sorcery = sorceryFace && !flash;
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

                if ((BareTap.IsMatch(line) || (sorceryFace && TapOrUntapTarget.IsMatch(line)))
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
        /// on your turn (OnlyOnYourTurn), a loyalty ability, or any line of a sorcery (Piercing
        /// Rays' forecast is activated in your upkeep alone, and it is the one
        /// sorcery whose tap is not the spell's own text).</summary>
        private static bool AtSorcerySpeed(string opener, bool sorcery, bool flash, string name)
        {
            if (sorcery || LandOrChapterTrigger.IsMatch(opener) || ActivatedOnlyOnItsOwnAttack.IsMatch(opener)
                || OnlyOnYourTurn.IsMatch(opener) || LoyaltyCost.IsMatch(opener))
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
