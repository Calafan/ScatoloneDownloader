using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Pacify"/>. The rulings are in
    /// docs/ontology/Pacify.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // REMINDER TEXT does not lock anybody down. Primal Clay explains
        // defender with "(A creature with defender can't attack.)" and
        // Balduvian Shaman prints a worked EXAMPLE of text-changing that
        // quotes "black creatures can't attack" twice. Asked by stripping
        // the brackets and re-asking, the way the Filter and Burn guards
        // are, so a card that detains on one line keeps what it earned.
        // A Wall is not a Pacify effect. See SelfCantAttack (Combat.cs). Unless it
        // hands a lock to what it blocks (Mindbender Spores).
        // Nor a Fog for you, cast once. See PreventsDamageToYouOnce.
        // Nor a tap fired at sorcery speed. See TapOnAnEnchantmentEntering.
        // The same question one more time, for the three shapes that name a
        // victim and still point the wrong way. See TapsACreatureYouControl,
        // YourOwnCreaturesCantAttack and PhasesOutYourOwn (Combat.cs).
        // …and the four shapes where the card is paying its own way or
        // swinging for one turn. See OnlyACombatTrickOrItsOwnPrice.
        // …and a tap that clears a blocker on your own turn the same way.
        // See BareTap.
        // Prevention aimed at one of your own, asked the same way: blank the
        // prevention out and see whether anything else on the card locks
        // somebody down. See PreventionAimedAtYourOwn (Combat.cs).
        // A big one-shot shrink on an INSTANT stops an attacker. Granted
        // after the vetoes above, which read a one-turn trick. See
        // BigShrinkOnAnInstant.
        // …and a blink that puts the target back tapped, at instant speed.
        // See BlinkBackTapped.
        // …and a flicker of anybody's creature at instant speed. See
        // FlickerOfAnyCreature.
        // Pacify is the third reading of the same question, and it is asked
        // the same way: a mana rock that will not untap has taxed ITSELF, and
        // taxing yourself neutralises nobody. Kept separate from
        // AimsOnlyAtItself because the evidence runs the other way round —
        // there is no subject in front of "doesn't untap" to inspect, so the
        // test is whether the clause names the card as the thing held down.
        private static bool IsPacify(Card card, string text) =>
            (LocksSomebodyDown(card, text) || StopsAnAttacker(card, text)) && !OnlyLocksItself(text);

        private static bool LocksSomebodyDown(Card card, string text)
        {
            bool itsOwnWall = SelfCantAttack.IsMatch(text) && !OutwardCantAttack.IsMatch(text)
                && !GrantsAnUntapLock.IsMatch(text);
            bool preventionIsNoLock = PreventionAimedAtYourOwn.IsMatch(text) || TheyCanPayToIgnoreIt.IsMatch(text);
            bool castOnce = card.MacroType == MacroType.Spell && !BuybackSpell.IsMatch(text);

            return (Locks(text) || ExileEndsOnUntap.IsMatch(text))
                && !itsOwnWall
                && LocksWithout(Parenthetical, text)
                && (!castOnce || LocksWithout(PreventsDamageToYouOnce, text))
                && LocksWithout(TapOnAnEnchantmentEntering, text)
                && (!preventionIsNoLock || LocksWithout(PreventsWhatACreatureDeals, text))
                && !OnlyRestrainsYourOwn(text)
                && !OnlyACombatTrickOrItsOwnPrice(card)
                && !OnlyATapAtSorcerySpeed(card);
        }

        private static bool Locks(string text) => PacifyPatterns.Any(p => p.IsMatch(text));

        private static bool LocksWithout(Regex clause, string text) =>
            !clause.IsMatch(text) || Locks(clause.Replace(text, " "));

        private static bool StopsAnAttacker(Card card, string text) =>
            (IsCastInResponse(card)
                && ((card.MacroType == MacroType.Spell && BigShrinkOnAnInstant.IsMatch(text))
                    || VariableShrinkAtFlashSpeed.IsMatch(text) || SmallBaseForTheTurn.IsMatch(text)))
            || (IsInstantSpeed(card) && BlinkBackTapped.IsMatch(text))
            || FlickersSomebodyAtInstantSpeed(card);

        // An INSTANT's "-N/-0 until end of turn" on one target, N of 5 or more,
        // is Pacify, ruled 2026-11-12 (P1, "Instant e -5 o più", superseding
        // "Pacify solo se dura" of 2026-10-13 in part): Twisted Reflection's
        // -6, tagged by hand, and Shrink's -5, untagged before and handed back;
        // Disorient, Hydrosurge, Icy Reception and Protect // Serve follow
        // among the unreviewed. Under 5 stays a trick (Deceive the Messenger,
        // Desperate Parry, 12 reviewed instants untagged). A variable X on an
        // INSTANT stayed out with it until 2026-11-24 (see below). Silvergill
        // Douser's is an activation, read elsewhere.
        // Every creature of theirs at once is the same stop from -4/-0 up,
        // ruled 2026-12-20 (Hysterical Blindness): under that it is a trick
        // (Bewildering Blizzard, Turn the Tide), and Sea Hag's enters trigger
        // is no instant.
        // Asked of the card in EffectClassifier.Classify, which checks it is
        // an instant.
        private static readonly Regex BigShrinkOnAnInstant = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -(?:[5-9]|[1-9]\d)/-0 until end of turn"
            + @"|creatures (?:you don't control|your opponents control) get -(?:[4-9]|[1-9]\d)/-0 until end of turn");

        // A variable -X/-0 from a card with FLASH is Pacify, ruled 2026-11-24
        // ("Pacify, il flash vale istantaneo"), which overturns P1 of
        // 2026-11-12 for this shape: Threnody Singer's "target creature an
        // opponent controls gets -X/-0 until end of turn, where X is your
        // devotion to blue" (Pacify by hand, 1 of 1 reviewed). The flash is
        // what lets it be cast on their attack, so it is asked of any card that
        // can be cast in response, a creature included. Yuriko, Hope from the
        // Shadows is reached, unreviewed. Escaped Experiment, an attack trigger
        // with no flash, stays out.
        private static readonly Regex VariableShrinkAtFlashSpeed = Rx(
            @"target creature(?! you control)[^.\n]{0,40} gets? -X/-0 until end of turn");

        // A BASE 0-2 FOR THE TURN at instant speed stops an attacker like the
        // shrink above, ruled 2026-11-24 ("Base 0-2 istantanea = Pacify"):
        // Obscura Confluence's "Until end of turn, target creature loses all
        // abilities and has base power and toughness 1/1", named; Turn to Frog,
        // Snakeform and Diminish, unreviewed, follow. Asked of a card that can
        // be cast in response, so Storvald's enter-or-attack trigger and
        // Eccentric Apprentice's beginning of combat stay out, and Hostile
        // Takeover, a sorcery. The same base on the card's own attack trigger
        // is a trick: see ShrinksOnItsOwnAttack.
        private static readonly Regex SmallBaseForTheTurn = Rx(
            @"target creature(?! you control)[^.\n]{0,60}(?:has|becomes an? [^.\n]{0,40}with) base power and toughness [0-2]/[0-2][^.\n]{0,40}until end of turn"
            + @"|until end of turn, (?:up to one )?target creature(?! you control)[^.\n]{0,80}base power and toughness [0-2]/[0-2]");

        // A blink that puts the target back TAPPED is a tap, Pacify, ruled
        // 2026-11-12 (P2, "Torna tappato = Pacify"): Disorder in the Court and
        // Eldrazi Confluence, 2 of 2 reviewed, Pacify by hand. A flicker that
        // returns it untapped is FlickerOfAnyCreature below, and your own stays
        // out (Golden Argosy's crew, Gandalf's lands). Read as a tap,
        // with the tap's speed (BareTap, 2026-10-27): asked only of a card
        // deployed at instant speed (Morningtide's Light, a sorcery, and The
        // Mighty Thor, Jane Foster's attack trigger stay out, unreviewed). A
        // guard against "whenever ... attacks" was tried and moved no card on
        // 2026-11-13: the speed already keeps Thor out.
        private static readonly Regex BlinkBackTapped = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another )?target "
            + @"(?![^.\n]{0,40}\byou control\b)[^\n]{0,160}?\breturn (?:it|them|that card|those cards|the exiled cards?) to the battlefield tapped "
            // Back to its OWNER: Vindictive Triumph's "tapped under your
            // control" is a theft for the turn, Removal by hand.
            + @"under (?:its|their) owner(?:'s|s') control");

        // A FLICKER of any creature at instant speed takes it out of combat, and
        // it comes back only at the next end step: Pacify, ruled 2026-11-24
        // ("Come il phasing: Pacify+Protection"), which overturns the 2026-10-16
        // reading that kept the untapped flicker out (Parting Gust, Phelia).
        // Twining Twins' Swift Spiral named; Parting Gust, Getaway Glamer,
        // Astral Drift, Blizzard Strix and Touch the Spirit Realm, reviewed
        // without the tag, reached. Asked line by line with the line's speed:
        // see FlickersSomebodyAtInstantSpeed. A target "you control" or "you
        // own" is your own blink (Koya, Abuelo).
        private static readonly Regex FlickerOfAnyCreature = Rx(
            @"\bexile (?:x |up to (?:one|two|three|x) |any number of )?(?:another |other )?target "
            + @"(?![^.\n]{0,40}\b(?:you control|you own)\b)(?:[\w ,/-]{0,40})?\b(?:creatures?|permanents?)\b(?! cards?\b)[^.\n]{0,60}\."
            + @"(?: if [^,\n]{0,40},)? "
            + @"(?:at the beginning of the next end step, return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control"
            + @"|return (?:it|them|that card|those cards|the exiled cards?) to the battlefield under (?:its|their) owner(?:'s|s') control[^.\n]{0,40} at the beginning of the next end step)");

        // The opener of the card's own attack trigger: a flicker there clears a
        // blocker for the swing (Phelia, Galepowder Mage, Identity Thief), like
        // TapsOnItsOwnAttack. "Attacks YOU" is the other side's attack.
        // "Whenever this creature BECOMES TAPPED" is the same trigger, ruled
        // 2026-11-24 ("Fuori, come Phelia"): on its own the card taps only by
        // attacking (Mistmeadow Vanisher, reviewed untagged, the one card).
        private static readonly Regex OwnAttackTrigger = Rx(
            @"(?:whenever|when)[^,\n]{0,60}\battacks?\b(?! you\b)|(?:whenever|when) this creature becomes tapped\b");

        // An enchantment of yours entering is sorcery speed, as for the tap of
        // TapOnAnEnchantmentEntering (Rimefur Reindeer, 2026-10-13): Skybind's
        // constellation flicker, unreviewed, read 2026-11-24.
        private static readonly Regex AnEnchantmentOfYoursEnters = Rx(
            @"^(?:[\w ]+ — )?whenever (?:this enchantment or )?(?:an|another) enchantment you control enters\b");

        // An exile that ends when the card UNTAPS is a tapper's lock and
        // Pacify's, not Removal — read 2026-10-16 with the 10-14 reading that
        // "for as long as it remains tapped" is Pacify's (Tawnos's Coffin:
        // "When this artifact leaves the battlefield or becomes untapped,
        // return that exiled card to the battlefield"). An O-Ring that gives
        // the card back only when it LEAVES stays Removal.
        private static readonly Regex ExileEndsOnUntap = Rx(
            @"exile target [\w ,-]{0,30}creature[^\n]*?\bwhen [^.\n]*\bbecomes untapped\b[^.\n]*, return "
            + @"(?:it|that exiled card|that card)\b");

        private static readonly Regex ExileEndsWithTheSaga = Rx(
            @"exile (?:up to one )?(?:other )?target [^.\n]{0,40}creature[^.\n]{0,40}until this saga leaves the battlefield|"
            + ExileReturnedAtALaterChapter);

        // Pacify's own version of the self-versus-other question, and the largest
        // single source of noise on the board: "this creature can't attack" is
        // DEFENDER, printed on the card, and the reminder text spells it out —
        // which is why every Wall was being proposed as pseudo-removal. So is
        // "can't attack unless defending player controls an Island". A card that
        // only restrains ITSELF neutralises nobody. 115 wrong -> 54.
        private static readonly Regex SelfCantAttack = Rx(
            @"th(?:is|e) (?:creature|permanent)[\w ']{0,30}can'?t attack|\(this creature can'?t attack\.?\)");

        private static readonly Regex OutwardCantAttack = Rx(
            @"can'?t attack or block|tap target[\w ,]*creature|\bdetain\b|target creature can'?t attack"
            + @"|creatures? (?:your opponents control|they control)[\w ']{0,20}can'?t attack");

        // PHASING OUT is both tags at once, ruled 2026-09-22: "puoi usarlo sia
        // sull'opponent per prendere tempo che su di te per salvare qualcosa".
        // The permanent has to be a CREATURE — Vision Charm phases an artifact
        // and is Mill and Protection — and an O-RING phase-out that lasts until
        // the enchantment leaves is Removal instead (Oubliette; a nonland
        // permanent so, The Phasing of Zhalfir, is RemovePermanent since
        // 2026-11-08): a phasing that lasts as long as the card does, settled in
        // Removal.md and read in the Removal table; the "until" look-ahead
        // below keeps it out of this tag. (Until 2026-10-14 this read "no
        // ruling yet".)
        //
        // DECLARED HERE, above ProtectionPatterns, and that placement is load
        // bearing: field initialisers run in textual order within a file, so a
        // pattern array that reads this one further down the file is built from
        // a null. The same hazard the static constructor in the Rules file
        // exists to avoid, and it threw the moment it was written the other way
        // round.
        private static readonly Regex PhasesSomethingOut = Rx(
            @"target [\w ,]{0,35}creature[\w ,]{0,25} phases out(?![^\n]{0,20}until)"
            // …and target creatures in the PLURAL with no controller named,
            // ruled 2026-10-25 on March of Swirling Mist ("Up to X target
            // creatures phase out"), given Pacify by hand beside its
            // Protection: 1 of 1 reviewed, no unreviewed card. Not the plural
            // YOU CONTROL (Gallifrey Falls // No More, Guardian of Faith), a
            // save of your own that PhasesOthersOut reads for Protection alone.
            // …the same plural when creatures are one of several types, read
            // 2026-11-05: Spectral Adversary's "up to that many other target
            // artifacts, creatures, and/or enchantments phase out", Pacify and
            // Protection by hand (2 of 2 with March of Swirling Mist; the
            // others written with a plural list — Clever Concealment, Gallifrey
            // Falls, Vronos — name "you control" and are the save of your own).
            // It replaces the bare "target creatures phase out" alternative that
            // stood here, which it reads whole (a pattern that matches the old
            // one's every wording would only contradict it if kept beside it).
            + @"|\btarget (?:\w+s, )*creatures(?:,? (?:and/or|or|and) \w+)? phase out(?![^\n]{0,20}until)");

        // A target creature (or planeswalker) only an OPPONENT controls phased
        // out takes their time and saves nothing of yours, read 2026-11-12 on
        // Divine Smite ("Target creature or planeswalker an opponent controls
        // phases out", Removal and Pacify by hand, no Protection): the mirror
        // of the target YOU CONTROL, which is Protection alone. Pacify reads
        // it; the Protection block blanks it before asking PhasesSomethingOut
        // (Sapphire Charm's "target creature an opponent controls phases out",
        // Protection and Pacify by hand on 2026-09-08 before the 09-22 ruling,
        // loses Protection and is handed back).
        private static readonly Regex PhasesTheirsOut = Rx(
            @"target [\w ,]{0,35}creature(?: or planeswalker)? (?:an opponent controls|you don't control) phases out(?![^\n]{0,20}until)");

        // Pacify split in two so the guard below can tell the shapes apart. An
        // untap lock is the one Pacify wording a card routinely aims at ITSELF —
        // Basalt Monolith, Mana Vault and Time Vault all read "this artifact
        // doesn't untap during your untap step", which is a price they pay, not a
        // lock on anybody. Everything in PacifyOutward names a victim by
        // construction and needs no such check.
        // The PLURAL was missing, and with it the whole classic lock: "CreatureS
        // don't untap during their controllerS' untap steps" is how Meekstone,
        // Marble Titan, Mudslide, Dream Tides, Magnetic Mountain, Thelon's
        // Curse, An-Zerrin Ruins and Wrath of Marit Lage all write it, and the
        // rule only knew the singular "doesn't". Found 2026-09-22.
        // "Can't become untapped" is the same lock, read 2026-11-28 on Frozen
        // in Ice ("Enchanted creature loses all abilities and can't become
        // untapped", Pacify by hand; the Auras that keep a creature tapped are
        // 26 of 28 tagged).
        private static readonly Regex AnyUntapLock = Rx(@"do(?:es)?(n'?t| not) untap|can'?t become untapped");

        // …and the lock must not be on LANDS ALONE. Ruled 2026-09-22, "per le
        // terre niente Pacify": Choke and Curse of Marit Lage stop Islands
        // untapping and Winter's Night stops a snow land, and none of the three
        // is tagged — a mana lock denies a resource, it does not neutralise a
        // threat. Asked per LINE and phrased as "names a land and nothing
        // else", not as "fails to name a creature", because an Aura says
        // "enchanted PERMANENT doesn't untap" and names neither (Flood the
        // Engine, Tractor Beam, Stuck in Summoner's Sanctum). Exhaustion stops
        // "creatures and lands" and keeps the tag on the creatures.
        private static readonly Regex UntapLockNamesALand = Rx(
            @"\b(?:lands?|islands?|swamps?|mountains?|forests?|plains)\b");

        private static readonly Regex UntapLockNamesAVictim = Rx(@"\b(?:creature|permanent)s?\b");

        // The lock on ONE land the card taps, confirmed 2026-12-24 (Stensia Innkeeper, Chandra's
        // Revolution). Blanked before the line is asked for a victim, because the creature it
        // names there is the card itself or what another sentence hits.
        private static readonly Regex TapsALandThatStaysTapped = Rx(
            @"\btap target land\b[^.\n]*\. that land doesn't untap\b[^.\n]*");

        // NEUTRALISING WITHOUT KILLING is this tag's other half, ruled
        // 2026-09-22 ("inseriscila"): the creature stays on the board and stops
        // mattering. Four wordings, each measured. BASE POWER 0 is the oldest
        // (Island of Wak-Wak, Singing Tree, Sorceress Queen). Becoming a small
        // NAMED BODY is the modern one — Spider-Man No More turns it into a 1/1
        // Citizen with defender, Honest Work into a 1/1 Humble Merchant, Unable
        // to Scream into a 0/2 Toy; 2 fire and 2 are tagged, and the [0-2] is
        // what keeps Lizard, Connors's Curse (a 4/4) and Titania's Song out.
        // A shrink that also strips the abilities is Fresh Start. And
        // "ATTACKING CREATURES GET -1/-0" is Weakstone, the only card in the
        // reviewed set that taxes the swing itself.
        //
        // A bare "-5/-0" is NOT here and was measured and rejected at 2 tagged
        // out of 12 — Cryoshatter is the one card this costs. It came back
        // SPLIT on 2026-10-13, ruled "Pacify solo se dura": a shrink that LASTS
        // — an Aura (Cryoshatter, Morgul-Knife Wound, Disturbing Conversion,
        // 4 of 4 reviewed) or an ACTIVATED one you can aim every turn (Jace,
        // the Perfected Mind's +1, Pradesh Gypsies; not one that sacrifices
        // itself, Cabal Trainee, which is once) — while a one-shot until
        // end of turn is not (Desperate Parry, Deceive the Messenger, Sea Hag,
        // Unagi's Spray), and nor is one on a repeating TRIGGER (Spring
        // Splasher; 0 of 6 on 2026-10-13). An Aura on a creature that becomes
        // YOURS shrinks your own (Animate Dead, Duskmourn's Domination). The
        // one-shot came back in part: an instant's -5 or more on 2026-11-12
        // (Shrink, see BigShrinkOnAnInstant) and a variable -X with flash on
        // 2026-11-24 (VariableShrinkAtFlashSpeed). A shrink until YOUR NEXT
        // TURN lasts whatever fires it (Fear of Falling, 2026-10-27).
        //
        // Read 2026-10-16: a base 0 set on a creature YOU cast or control is
        // a trick of yours (Cycle of Life, untagged; 0 of 8 reviewed say it).
        // The plural is a filter on your own creatures, read 2026-12-20
        // (Primo, the Unbounded's "creatures you control with base power 0").
        // So is the card's own shape, read 2026-11-24 on Skinshifter ("this
        // creature becomes a Plant with base power and toughness 0/8",
        // unreviewed): only "this creature becomes", since "other than this
        // creature has" is somebody else's (Sorceress Queen).
        private static readonly Regex NeutralisesWithoutKilling = Rx(
            @"(?<!creatures? you (?:cast|control)[^.\n]{0,60})(?<!\bthis creature becomes [^.\n]{0,40})base power (?:and toughness )?0"
            // The name may be long: Witness Protection's "is a green and white
            // Citizen creature with base power and toughness 1/1" runs 33
            // characters before "with" (read 2026-11-05 under the 2026-09-22
            // small NAMED body: 8 of 8 reviewed cards written so are tagged,
            // the seven that fitted 25 characters and Witness Protection).
            + @"|is an? [\w ]{0,45}with base power and toughness [0-2]/"
            // Three more read 2026-10-16, one reviewed card each, tagged and
            // never proposed: an Aura's "OTHERWISE, it has base power and
            // toughness 1/1" (Burden of Proof, a pump only for your own
            // Detectives); a target of theirs that "loses all abilities UNTIL
            // YOUR NEXT TURN" (Azure Beastbinder, whose attack trigger outlasts
            // the swing); and an Aura turning the creature into a noncreature
            // artifact (Sugar Coat's Food, ruled the same day "Aura = +Pacify":
            // it comes back when the Aura goes — Vraska, Betrayal's Sting's
            // Treasure is for good and stays Removal alone).
            // An Aura for an "artifact or creature" says "AS LONG AS ENCHANTED
            // PERMANENT IS A CREATURE, it has base power and toughness 1/1"
            // (Awakened Awareness, Buff and Pacify by hand), read 2026-10-27.
            + @"|(?:otherwise|as long as enchanted permanent is a creature), it has base power and toughness [0-2]/"
            // An Aura that strips the abilities and HAS the small base rather
            // than IS a named body, read 2026-11-12 (Kasmina's Transmutation,
            // "Enchanted creature loses all abilities and has base power and
            // toughness 1/1", Pacify by hand: 8 of 10 reviewed Auras that take
            // the abilities and set a base are tagged, the other two being
            // Utter Insignificance's exile and Trickster's Elk's 3/3).
            // Utter Insignificance says the same sentence and can exile the
            // creature later ("{2}{C}: Exile enchanted creature"): Removal alone
            // by hand on 2026-09-23 and kept out by a lookahead until 2026-11-24,
            // ruled then "Removal + Pacify" — the Aura neutralises it until the
            // exile is paid for, and the exile is Removal besides.
            + @"|^enchanted creature loses all abilities and has base power and toughness [0-2]/"
            + @"|target (?![^.\n]{0,60}\byou control\b)[^.\n]{0,60}loses all abilities until your next turn"
            // The abilities may stay: Swift Reconfiguration's Vehicle "loses
            // all other card types" and is no creature until crewed (Pacify by
            // hand, read 2026-10-30, 2 of 2 with Sugar Coat), and the same Aura
            // turning it into an ENCHANTMENT, ruled 2026-11-24 (One with the
            // Stars, Pacify by hand: "Enchanted permanent is an enchantment and
            // loses all other card types"; no other Aura says it).
            // …and the Aura that makes it a Clue, a Food or a Treasure and
            // "loses all other ABILITIES", ruled 2026-11-24 ("Pacify a tutte":
            // an Aura that turns the creature into a noncreature artifact holds
            // it only while the Aura stays). In Too Deep's Clue keeps its
            // Removal besides, and Minimus Containment's Treasure, an Aura for
            // any nonland permanent, its RemovePermanent (no Removal).
            + @"|^enchanted (?:creature|permanent) is an? [^\n]{0,60}(?:artifact|enchantment)\b[^\n]{0,200}loses all other (?:card types|abilities)"
            // A target creature that BECOMES an enchantment is One with the
            // Stars from an activation, read 2026-12-06 (Soul Sculptor, "Target
            // creature becomes an enchantment and loses all abilities until a
            // player casts a creature spell", Pacify by hand, 1 of 1).
            + @"|target creature becomes an enchantment and loses all abilities"
            + @"|attacking creatures get -"
            + @"|(?<!(?:under your control|you control enchanted creature)[\s\S]*)"
            + @"(?:gets? -[\dX]+/-0 and loses all abilities|^enchanted creature gets -[\dX]+/-0)"
            // An activation's -X/+X is the same shrink with the toughness raised,
            // read 2026-12-20 (Belbe's Armor, "{X}, {T}: Target creature gets
            // -X/+X until end of turn").
            + @"|^(?![^\n:]*sacrifice this)[^\n:]{0,40}: [^\n]{0,40}target creature(?! you control)[^\n]{0,40}gets? -[\dX]+/(?:-0|\+[\dX]+)"
            // A shrink UNTIL YOUR NEXT TURN lasts into theirs whatever fires
            // it, ruled 2026-10-27 ("durano fino al prossimo turno quindi
            // funzionano sull'attacco avversario"), with no threshold on N:
            // All-Seeing Arbiter's discard trigger (tagged), Fear of Falling's
            // attack trigger and Wasp, Shrinking Savior's; Blue Dragon writes
            // "until your next turn" first. A shield written "until your next
            // turn, whenever a creature attacks you, it gets -1/-0 until end of
            // turn" names no target and is not this (Tamiyo, Inquisitive
            // Student; Tamiyo Meets the Story Circle, untagged).
            + @"|target creature(?! you control)[^.\n]{0,60}gets? -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|until your next turn, [^.\n]{0,40}target creature(?! you control)[^.\n]{0,40}gets? -[\dX]+/-0"
            // …and on every creature of theirs: Behold the Unspeakable's
            // "Creatures you don't control get -2/-0 until your next turn"
            // (tagged 2026-10-27), which reaches Mouth of the Storm's -3/-0,
            // reviewed untagged on 2026-09-11 before the ruling and handed back.
            // Until end of turn the same words are a trick, except -4/-0 or more
            // on an instant (see BigShrinkOnAnInstant).
            + @"|creatures (?:you don't control|your opponents control) get -[\dX]+/-0[^.\n]{0,40}until your next turn"
            + @"|loses all abilities and (?:doesn'?t untap|can'?t attack)"
            // A CURSED ROLE ("Enchanted creature is 1/1") put on an opponent's
            // creature is the same small body in token form: Diminisher Witch,
            // tagged by the human on 2026-09-29. On your own creature it is a
            // drawback (Cursed Courtier, untagged the same day), hence the owner.
            // Read 2026-10-13 without naming one (Gadwick's First Duel, "up to
            // one target creature") and on each of theirs (Asinine Antics,
            // "attached to that creature"): 3 of 3 reviewed.
            + @"|cursed role token attached to (?:that creature|(?:up to one )?target creature(?! you control))"
            // Four more read the same day, one reviewed card each, tagged and
            // never proposed: a creature that BECOMES a 1/1 and loses all
            // abilities (Hunted by The Family); one exiled until ITS
            // CONTROLLER's next end step, a whole turn of theirs (The Eternal
            // Wanderer's +1 — "the next end step" is a flicker, and Protection);
            // an Aura's untap that costs a counter (Bewitching Leechcraft); and
            // a permanent phased out for as long as the card stays tapped (The
            // Pandorica), the phasing twin of Amber Prison and Ice Floe — kept
            // out of PhasesSomethingOut, which Protection reads too.
            + @"|becomes an? [0-2]/[0-2] [^.\n]{0,40}creature[^.\n]{0,20}and loses all abilities"
            + @"|return (?:that card|it) to the battlefield under its owner's control at the beginning of that player's next end step"
            + @"|^enchanted creature has ""if this creature would untap during your untap step, remove"
            + @"|target [\w ]{0,30}permanent, then it phases out\. it can'?t phase in for as long as [^.\n]{0,40}remains tapped"
            // …and a permanent phased out for as long as you control a Saga,
            // ruled 2026-12-20 (The Phasing of Zhalfir, beside its
            // RemovePermanent): it phases back in when the Saga is sacrificed,
            // like the O-ring on a Saga.
            + @"|target [\w ]{0,30}permanent phases out\. it can'?t phase in for as long as you control this saga",
            RegexOptions.Multiline);

        // A TAP fired by an enchantment of yours entering happens at sorcery
        // speed, when it stops nobody: ruled 2026-10-13 on Rimefur Reindeer,
        // untagged ("gli incantesimi si giocano come sorcery"). Kept to the
        // enchantment — a creature's own ETB tap is Pacify 20 of 22 reviewed,
        // and so are landfall and cast triggers (Grappling Kraken, Lossarnach
        // Captain). A bare tap on a CAST trigger is instant speed, ruled
        // 2026-11-24 ("Istantaneo: Pacify") on Devoted Grafkeeper's "Whenever
        // you cast a spell from your graveyard, tap target creature you don't
        // control", untagged by hand on 2026-11-06 and named.
        private static readonly Regex TapOnAnEnchantmentEntering = Rx(
            @"^(?:[\w ]+ — )?whenever (?:an|another) enchantment you control enters, tap [^\n]*", RegexOptions.Multiline);

        // …but a prevention for "you AND CREATURES you control" is not a lock on
        // anybody, ruled 2026-11-24 (Blessed Sanctuary, Tokens alone by hand:
        // "Prevent all noncombat damage that would be dealt to you and creatures
        // you control"). Being static over your creatures it is the area of
        // Protection, ruled 2026-12-13 (with The Wanderer) and read as AreaShield.
        // So the Pacify table reads this narrower pattern; Protection keeps the
        // one above, which is what holds a Fog spell for you and yours out of
        // it (Eerie Interference, untagged). The Wanderer and Gideon's
        // Intervention, unreviewed, say it the same way and lose Pacify.
        // Rejected 2026-11-24: narrowing PreventsDamageToYouAlone itself, which
        // moved 5 cards onto Protection (Eerie Interference, reviewed untagged,
        // Safe Passage, Endure, Channel Harm, Divine Deflection).
        private static readonly Regex PreventsDamageToThePlayerAlone = Rx(
            PreventsDamageToYouText + @"(?! and(?:/or)? (?:other )?(?:creatures|permanents)\b)");

        // Nobody untaps at all, which is the mass version of the untap lock and
        // says neither "doesn't" nor "don't" (Stasis, Sands of Time).
        private static readonly Regex NobodyUntaps = Rx(
            @"(?:players|each player) skips? their untap step");

        // Preventing what a creature DEALS neutralises it without killing it,
        // which is this tag's whole job. The reading was ruled on 2026-09-05 and
        // written into Protection as an EXCLUSION — "not preventing the damage a
        // creature deals, that is Pacify" — but was never added on this side, so
        // Maze of Ith and Gaseous Form were only ever tagged by accident, through
        // the untap bug above. Fixing that bug is what exposed the hole.
        // The subject after "by" is the whole test, and it has to NAME somebody:
        // Mtenda Lion's "prevent all combat damage that would be dealt by THIS
        // CREATURE" blunts its own attack, which is a price and not a lock.
        //
        // A bare pronoun is deliberately not in the list, and that is a decision
        // rather than an oversight. "Dealt by IT" points back at the card itself
        // in Goblin Snowman and at a creature YOU untapped in Elvish Scout, and
        // both of those are out; nothing in the reviewed set uses the pronoun for
        // somebody else's creature. Adding it bought one card and cost another.
        // A target INSTANT OR SORCERY is a spell, not a creature, read 2026-12-06
        // (Hidden Retreat, Protection alone by hand; the one card written so).
        private static readonly Regex PreventsWhatACreatureDeals = Rx(
            @"damage that would be dealt (?:to and dealt )?by (?:target|enchanted|that|all|each)(?! (?:instant|sorcery)\b)");

        // And the creature has to be theirs. Ebony Horse and Foxfire say the same
        // sentence, but Ebony Horse unhorses one of YOURS — that is vigilance
        // bought at instant speed, and it neutralises nobody.
        private static readonly Regex PreventionAimedAtYourOwn = Rx(
            @"target [\w ]{0,20}creature you control");

        // A lock the OPPONENT can buy out of is a tax, not a lock: Heroism and
        // Winter's Chill let the attacker pay and come through anyway, so whether
        // anything is neutralised is their decision rather than yours. Ruled
        // 2026-09-16 — "non c'è certezza". The reason was restated 2026-11-24
        // ("Tassa che dura sì, una tantum no"): what keeps these two out is that
        // the tax is paid ONCE, for one combat. A tax that lasts is a lock
        // (Propaganda, Sivitri's +1 until your next turn), and so is Mangara's
        // Equity's lasting deterrent.
        private static readonly Regex TheyCanPayToIgnoreIt = Rx(
            @"unless (?:its|their) controller pays|unless that player pays"
            + @"|(?:may|doesn'?t|does) pay \{");

        // An untap lock GIVEN to the creature a Wall blocked, in the words of
        // the creature itself — "the creature gains 'This creature doesn't
        // untap during your untap step if it has a fungus counter on it'". The
        // quoted "this creature" made it read as the card taxing itself. Ruled
        // 2026-10-16, "entrambe Pacify": Mindbender Spores (tagged) and Glyph of
        // Delusion (untagged, handed back), the instant that does it once.
        // Declared before PacifyOutward, which holds it.
        private static readonly Regex GrantsAnUntapLock = Rx(
            @"(?:that|the) creature gains ""this creature does(?:n'?t| not) untap");

        // The word boundary in front of "tap" is load-bearing: UNTAP target
        // creature contains the letters of tap target creature, and without it
        // every untapper in the library — Fyndhorn Brownie, Jandor's Saddlebags,
        // Elder Druid, Quirion Ranger — was proposed as a tap-down. Found
        // 2026-09-15 by bucketing the over-tags; it was a quarter of them.
        private static readonly Regex[] PacifyOutward =
        [
            // "Can't attack or block ALONE" is a statline's price, printed on
            // the card or on its token (Toby's 4/4 Beast, Pipsqueak; Mogg
            // Flunkies and Wojek Bodyguard among the unreviewed), read
            // 2026-10-16: 0 of 2 reviewed.
            Rx(@"can'?t attack or block(?! alone)"),
            // "Creatures can't attack YOU unless their controller pays" is the
            // Propaganda tax, and the rule could not read it because it wanted
            // the punctuation immediately after the verb. Propaganda, Koskun
            // Falls and Elephant Grass all say it, and all three are tagged
            // (2026-09-22).
            // "OTHER creatures can't attack" is Oracle en-Vec forcing the
            // chosen ones in, untagged (2026-10-16).
            // "…attack you OR PLANESWALKERS YOU CONTROL unless" is the same tax,
            // read 2026-11-24 under the tax that lasts (Sivitri, Dragon
            // Master's +1, "until your next turn"; Nils, Discipline Enforcer).
            // Only with "unless": the same words with a full stop or a comma
            // were measured and rejected the same day, 0 of 5 reviewed (Vow of
            // Torment's Aura on your own creature, Combat Calligrapher's
            // Inklings, Eriette, Promise of Loyalty, Unstable Glyphbridge).
            Rx(@"(?<!other creatures )can'?t attack(?: you)?(\.|,| unless)|can'?t attack you or planeswalkers you control unless"),
            // An AURA that says it with no pump in front, at the start of the
            // line, ruled 2026-11-25 ("Solo Spectral Grasp"): the twin of Fealty
            // to the Realm's "can't attack you." (Pacify by hand). The Vows'
            // "gets +2/+2, has …, and can't attack you" stay Buff, and Sandwurm
            // Convergence's "Creatures with flying can't attack you or
            // planeswalkers you control." stays out by the same answer.
            Rx(@"^enchanted creature can'?t attack you or planeswalkers you control\.", RegexOptions.Multiline),
            // A target creature that "can't attack this turn" is a stop at
            // instant speed, read 2026-12-06 (Change of Heart, Pacify by hand,
            // 1 of 1 reviewed). The mass form stays out (Festival's "Creatures
            // can't attack this turn", untagged; Peace in Our Time's "they
            // can't attack this turn" is the drawing player's own choice), and so
            // does "can't BLOCK this turn", your own trick (1 of 59 tagged).
            Rx(@"target creature can'?t attack this turn"),
            // The opponent's creatures kept from attacking YOU by a permanent that
            // asks again every turn, read 2026-12-12 (Web of Inertia, "At the
            // beginning of combat on each opponent's turn, that player may exile a
            // card from their graveyard. If the player doesn't, creatures they
            // control can't attack you this turn", Pacify by hand; the one card in
            // the store written so). It is a lock that lasts like Propaganda's tax,
            // not Festival's one-shot "Creatures can't attack this turn".
            Rx(@"creatures they control can'?t attack you this turn"),
            // A TAP, in every shape the game prints it. Ruled 2026-09-22 after
            // the hand tags were found contradicting themselves on identical
            // wording — Twiddle against Twitch, Riptide against Blinding Light,
            // Word of Binding against Crashing Wave, Storm Elemental against
            // Sterling Keykeeper. The human resolved all six pairs the same
            // way and rejected both proposed lines: it does not matter how long
            // the lock lasts ("altrimenti saltano il punto e tutti i tappini"),
            // and it does not matter whether tapping is the card's main job.
            // What matters is only that it points at somebody else, which the
            // guards below already ask. 25 reviewed entries were realigned onto
            // the tag the same day.
            //
            // The shapes, in order: a counted or qualified target ("tap up to
            // three target creatures", "tap X target creatures", "tap another
            // target creature"), a bare target, a mass tap, and the tap-or-
            // untap twiddle. A PERMANENT or an ARTIFACT counts as much as a
            // creature — Ring of the Lucii taps a nonland permanent and Sunstar
            // Chaplain an artifact or creature, and both are tagged.
            // The tap has to be able to land on a CREATURE. "Tap target
            // artifact" alone is mana denial and neutralises nobody: Relic
            // Barrier, Touchstone and Phyrexian Gremlins all say it and none is
            // tagged, while Sunstar Chaplain says "artifact OR creature" and
            // Ring of the Lucii "nonland permanent", and both are.
            // "One or two" counts the same (Gaze in Wonder, read 2026-12-20).
            Rx(@"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) target[\w ,'-]{0,35}"
                + @"(?:creature|permanent)"),
            // A tap that makes the creature DEAL damage is the price of the
            // shot, not a lock: Deadshot's "Tap target creature. It deals
            // damage equal to its power to another target creature", Removal
            // alone by hand (2026-10-16).
            Rx(@"\btaps? target[\w ,'-]{0,35}(?:creature|permanent)(?!\. it deals damage)"),
            // The mass tap names CREATURES on purpose: "tap all Islands" is the
            // land lock of ruling 7, which is not this tag. All PERMANENTS take
            // the creatures with them, read 2026-12-06 (Turnabout's "Tap all
            // untapped permanents of the chosen type target player controls",
            // an instant, and Dovin, Architect of Law's −9: 2 of 2 reviewed).
            // Not in BareTap: tried there and no card moved, none taps all
            // permanents at sorcery speed.
            //
            // …but not the tap of the creatures that DIDN'T ATTACK, read
            // 2026-12-12 (veto: Angel's Trumpet's "At the beginning of each
            // player's end step, tap all untapped creatures that player controls
            // that didn't attack this turn", Burn alone by hand, Pacify removed on
            // 2026-12-09; the one card in the store written so). It taps at the
            // end step, which stops nobody, and charges a price for not attacking.
            Rx(@"\btaps? all [\w ,'-]{0,35}creatures(?![^.\n]{0,50}\bdidn'?t attack this turn)"
                + @"|\btaps? all (?:untapped )?permanents\b"),
            // The twiddle has to reach a creature too: Hyperion Blacksmith taps
            // or untaps an ARTIFACT an opponent controls and is untagged, while
            // Twiddle, Twitch, Jolt and Elder Druid all say "artifact,
            // creature, or land".
            Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent|land)"),
            Rx(@"detain"),
            // A creature taken OUT OF COMBAT stops mattering for that combat, ruled
            // 2026-11-24 (Labyrinth of Skophos, Pacify by hand, 1 of 1 reviewed:
            // "{4}, {T}: Remove target attacking or blocking creature from
            // combat"). Balduvian Warlord, unreviewed, is reached.
            Rx(@"remove target (?:attacking|blocking)(?: or blocking)? creature from combat"),
            // An Aura that sends its creature home after every attack, read
            // 2026-12-06 (Contempt, "When enchanted creature attacks, return it
            // and this Aura to their owners' hands at end of combat", Pacify by
            // hand; the one card in the store written so).
            Rx(@"when(?:ever)? enchanted creature attacks, return it and this aura to their owners'? hands"),
            NeutralisesWithoutKilling,
            PhasesSomethingOut,
            PhasesTheirsOut,
            // A target PERMANENT phased out reaches a creature of theirs as much
            // as a "target creature" does, ruled 2026-11-24 ("Pacify +
            // Protection", Unite the Coalition's "Target permanent phases
            // out"). Kept here, not in PhasesSomethingOut, which Protection
            // reads too; phased out for as long as you control the card is
            // RemovePermanent (Phasing of Zhalfir, ruled 2026-11-08).
            Rx(@"\btarget (?:nonland )?permanent phases out(?!\. it can'?t phase in)(?![^\n]{0,20}until)"),
            PreventsDamageToThePlayerAlone,
            NobodyUntaps,
            PreventsWhatACreatureDeals,
            // A STUN COUNTER is an untap lock that travels with the creature,
            // and it is how every card printed since 2021 writes one. 24
            // reviewed cards carry the word and 18 are tagged; of the six that
            // are not, three put the counter on THEMSELVES as a drawback
            // (Tonberry, Baloth Prime, Ambling Stormshell — see
            // StunsItselfAsADrawback), one was a stun bought on its own attack
            // (Vengeful Villagers, Pacify since 2026-11-24, see
            // TapsOnItsOwnAttack), and two hang it off a bigger effect as a
            // rider (Kitnap steals the creature it stuns, Magmatic Hellkite
            // stuns the land it just made an opponent fetch).
            Rx(@"stun counters? on (?!it\b|this )"),
            // "On it" is the victim too when the card named one first, read
            // 2026-10-13: Trap the Trespassers ("a creature you don't control …
            // put that many stun counters on it"), Shackle Slinger ("target
            // creature an opponent controls. If it's tapped, put a stun counter
            // on it"), both tagged.
            Rx(@"(?:target creature(?! you control)|creature you don'?t control)[^\n]{0,120}stun counters? on it\b"),
            GrantsAnUntapLock,
            ExileEndsWithTheSaga,
            // Three more read 2026-10-16, one reviewed card each, tagged and
            // never proposed: an attacker made BLOCKED (Dazzling Beauty), an
            // Aura that taps its creature and REMOVES IT FROM COMBAT whenever it
            // attacks or blocks (Imprison), and damage dealt to you sent back to
            // the creature that dealt it (Mangara's Equity — Backfire's Aura
            // sends it to the CONTROLLER, which is Burn).
            Rx(@"target unblocked attacking creature becomes blocked"
                + @"|whenever enchanted creature attacks or blocks[^\n]{0,60}tap the creature, remove it from combat"
                + @"|deals damage to you\b[^.\n]{0,60}, this enchantment deals that much damage to that creature"),
        ];

        // …and the drawback version, which is the same counter aimed inward:
        // the card enters already stunned, or stuns itself to pay for
        // something. Nothing is neutralised but the card itself.
        private static readonly Regex StunsItselfAsADrawback = Rx(
            @"enters tapped with [\w ]{0,12}stun counter"
            + @"|attacks, put [\w ]{0,10}stun counters? on it\b");

        // PREVENTING DAMAGE TO YOU ONCE, from a SPELL, is a Fog and not this
        // tag, ruled 2026-10-13 ("Ultimate Magic: Holy errore"): Eerie
        // Interference, Take the Bait and Ultimate Magic: Holy untagged, Deep
        // Wood realigned and handed back. The permanent that does it again
        // and again stays (Al-abara's Carpet, Conservator, Scarecrow).
        private static readonly Regex PreventsDamageToYouOnce = Rx(
            @"[^.\n]*" + PreventsDamageToYouText + @"[^.\n]*");

        // Tapping a creature as an ATTACK TRIGGER is a combat trick, not a
        // lock: it pushes one blocker out of the way for the swing that is
        // already happening, and by the defender's next untap step it is gone.
        // Six reviewed cards do exactly this — Seasoned Marshal, Sidar
        // Jabari, Conformer Shuriken, Thunder Lasso, Web-Shooters, Vengeful
        // Villagers — and none is tagged for the tap (Vengeful Villagers is
        // Pacify by its stun, below). (Wayspeaker Bodyguard was
        // listed here as a seventh; its tap is a Flurry CAST trigger, which is
        // Pacify like Grappling Kraken's landfall, and it was handed back
        // +Pacify on 2026-10-16.)
        //
        // "At the beginning of combat on your turn" is the same trigger written
        // from the other side (Kimahri), and a card may name the victim first
        // and tap it in the next sentence (Vengeful Villagers: "choose target
        // creature an opponent controls. Tap it").
        //
        // …unless the same tap also STUNS, ruled 2026-10-13: Mjölnir taps and
        // puts a stun counter every time it attacks, which outlasts the swing
        // (Pacify). Vengeful Villagers stuns only behind a sacrifice, and that
        // price kept it out from 2026-10-13 ("Mjölnir lo fa sempre, i Villagers
        // solo dietro un costo") until 2026-11-24, ruled then "Pacify, il costo
        // è tuo": a price YOU pay does not undo the lock. Its tap is blanked
        // here and its "stun counter on the chosen creature" keeps the tag.
        // "Attacks ALONE" is the same trigger (Imperial Subduer, untagged; read
        // 2026-10-27). So is a tap of UP TO TWO, read 2026-12-06 (Cho-Arrim
        // Bruiser's "you may tap up to two target creatures", untagged; the one
        // card in the store written so).
        private static readonly Regex TapsOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?(?: alone)?,[^\n]{0,40}tap (?:up to \w+ )?target[\w ,'-]{0,40}creature"
            + @"(?![^.\n]{0,40}\band put a stun counter on it)"
            + @"|at the beginning of combat on your turn,[^\n]{0,90}tap target[\w ,'-]{0,40}creature"
            // "Whenever you attack a player" is the same trigger said of the
            // whole attack, read 2026-11-12 on Karazikar, the Eye Tyrant ("tap
            // target creature that player controls and goad it", untagged by
            // hand on 2026-11-06; the one reviewed card written so).
            + @"|(?:whenever|when) you attack(?: a player| an opponent)?,[^\n]{0,40}tap (?:up to one )?target[\w ,'-]{0,40}creature"
            + @"|(?:whenever|when)[^\n]{0,60}attacks?, choose target[\w ,'-]{0,40}creature"
            + @"[^\n]{0,20}tap it\b"
            // The twiddle of any permanent, whoever swings at the cursed player (Curse of Inertia).
            + @"|\battacks?(?: enchanted player[^,\n]{0,40})?,[^\n]{0,40}\btap or untap target permanent");

        // A small base for the turn on the card's own attack trigger is the same
        // trick as the tap above, read 2026-11-24 under the base 0-2 ruling
        // (Warkite Marauder, "Whenever this creature attacks, target creature
        // defending player controls loses all abilities and has base power and
        // toughness 0/1 until end of turn", unreviewed, loses Pacify).
        private static readonly Regex ShrinksOnItsOwnAttack = Rx(
            @"(?:whenever|when)[^\n]{0,60}attacks?,[^\n]{0,80}base power and toughness [0-2]/[0-2] until end of turn");

        // A BARE TAP AT SORCERY SPEED is not this tag either, ruled 2026-10-27
        // on Harrier Strix: "Se tappa e basta è un Pacify ma deve essere
        // instant. Se è sorcery o sull'attacco (senza mettere uno stun counter)
        // non è Pacify". A tap on your own turn only clears a blocker, like the
        // attack trigger above; one at instant speed stops an attacker. The hand
        // tags already said so on the creatures' own single-target ETB taps:
        // the three bare ones on a card without flash (Harrier Strix, untagged
        // twice, the second time after a hand-back; Network Disruptor; Oceanus
        // Dragon) are untagged, and each of the 25 tagged has flash (Chrome
        // Prowler, Eddymurk Crab) or a lock on the line (Referee Squad's stun).
        // Sorcery speed here is the card's own ETB without flash, a sorcery, a
        // Saga chapter, and a land of yours entering (Tiller Engine, untagged).
        // A LOCK on the same line keeps the tag at any speed (Summon: Shiva's
        // stun, Abominable Treefolk's untap, Croaking Curse's Cursed Role). The
        // nine tagged before the ruling were shown to the human, who untagged
        // them by name: the sorceries Blinding Light, Falling Star, Tidal Surge,
        // Winter Blast and Word of Binding, the mass ETB taps of Assassin
        // Gauntlet, Thundermare and Ultimecia, Temporal Threat, and Crystal
        // Fragments' chapter III. See OnlyATapAtSorcerySpeed.
        private static readonly Regex BareTap = Rx(
            @"\btaps? (?:(?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ or \w+|\w+) )?target[\w ,'-]{0,35}(?:creature|permanent)"
            + @"|\btaps? all [\w ,'-]{0,35}creatures");

        // "Can't attack or block", "can't be activated", "loses all abilities",
        // "phases out" and "remains tapped" were tried here too and removed: no
        // card has one on the line of a bare tap at sorcery speed (2026-10-27).
        // A twiddle on a SORCERY is the same stop at sorcery speed: the sorcery
        // half of a prepared card, read 2026-12-12 (Elite Interceptor //
        // Rejoinder, "You may tap or untap target creature"), and a plain
        // sorcery, ruled 2026-12-20 (Hidden Strings, whose cipher casts it again
        // only on the encoded creature's own attack).
        private static readonly Regex TapOrUntapTarget = Rx(@"\btap or untap target[\w ,'-]{0,35}(?:creature|permanent)");

        private static readonly Regex TapWithALock = Rx(
            @"stun counters?|do(?:es)?(?:n'?t| not) untap|cursed role");

        private static readonly Regex LandOrChapterTrigger = Rx(
            @"^(?:[\w' ]+ — )?whenever (?:a|another|one or more) (?:[\w ]{1,20} )?lands? (?:you control )?enters?"
            + @"|^[ivx]+(?:, [ivx]+)* —");

        // An ability that can be activated only while the card is ATTACKING is
        // the attack trigger's sibling, read 2026-11-05 under Pacify.md's ruling
        // that tapping on your own attack trigger is a combat trick and not a
        // lock: a BOAST ("activate only if this creature attacked this turn",
        // Goldmaw Champion's "Tap target creature", untagged by hand, the one
        // boast tap in the store) and "Activate only if <this creature / its
        // name> is attacking" (Gerrard Capashen's "{3}{W}: Tap target creature",
        // unreviewed, so its stored Pacify is an old proposal and not a hand tag).
        private static readonly Regex ActivatedOnlyOnItsOwnAttack = Rx(
            @"^boast — |\bactivate (?:this ability )?only if [^.\n]{0,40}\bis attacking\b");

        // A tap that in practice comes only on YOUR turn is the same trick,
        // ruled 2026-11-28 on Zhalfirin Decoy ("Le creature entrano per la
        // maggior parte dei casi a velocità sorcery quindi non funzionano come
        // Pacify"): "{T}: Tap target creature. Activate only if you had a
        // creature enter the battlefield under your control this turn",
        // untagged by hand, the one reviewed card written so. Read the same
        // day, unreviewed: a creature of yours entering as the trigger (Court
        // Street Denizen's white creature, Binding Mummy's Zombie), and your
        // own upkeep (Harrier Griffin), which is Piercing Rays' forecast of
        // 2026-10-27. An ARTIFACT of yours entering was ruled the same day
        // ("Fuori, come gli altri": Lumengrid Sentinel, unreviewed). A land or
        // an enchantment of yours entering was already out (Makindi Ox,
        // Rimefur Reindeer); "activate only as a sorcery" has no bare tap in
        // the store, each of the three stuns.
        // A CREATURE SPELL you cast is the same, ruled 2026-12-06 ("Nessun
        // Pacify", Onslaught's "Whenever you cast a creature spell, tap target
        // creature", untagged by hand): the exception to the cast trigger of
        // 2026-11-24 (Devoted Grafkeeper), because a creature is cast at
        // sorcery speed. The other cast triggers keep the tag, and so does a
        // creature cast "during an opponent's turn" (Breath of the Sleepless,
        // Pacify by hand), hence the comma.
        private static readonly Regex OnlyOnYourTurn = Rx(
            @"\bactivate (?:this ability )?only if [^.\n]{0,40}\bcreatures? enter(?:ed)?\b[^.\n]{0,40}\bthis turn\b"
            + @"|^(?:[\w' ]+ — )?whenever you cast a creature spell,"
            + @"|^(?:[\w' ]+ — )?at the beginning of your upkeep\b"
            + @"|^(?:[\w' ]+ — )?whenever (?:an?|another|one or more) (?:[\w-]+ ){0,2}"
            + @"(?:creatures?|artifacts?|(?-i:[A-Z][a-z]+)) you control enters?\b");

        private static readonly Regex OwnEntering = Rx(@"^(?:[\w' ]+ — )?when(?:ever)? (?<subject>[^,\n]{1,40}?) enters\b");

        // "This creature can't attack or block UNLESS <condition>" is a price
        // the card pays for its own statline, which is the same reading
        // SelfCantAttack already gives a Wall — it just could not see this
        // wording, because the sentence names the card and then goes on for
        // another forty characters before the verb. Six reviewed cards say it
        // (Hazoret Godseeker, Ketramose, Sab-Sunen, Patchwork Beastie,
        // Tiger-Dillo, The Lion-Turtle) and none is tagged.
        // "Can't ATTACK unless" alone is the same price, read 2026-11-24: Gadrak,
        // the Crown-Scourge's "can't attack unless you control four or more
        // artifacts" (ManaFixing alone by hand, ruled a self restriction).
        // "…IF <condition>" is the same price, read 2026-12-06 (Wirecat's "This
        // creature can't attack or block if an enchantment is on the
        // battlefield"; 0 of 5 reviewed cards written so are tagged).
        private static readonly Regex CantAttackOrBlockUnless = Rx(@"can'?t attack(?: or block)? (?:unless|if)\b");

        // …but the quoted "this creature" is the VICTIM's when the card hands it to
        // a target, read 2026-12-12 (Whipgrass Entangler's "target creature gains
        // 'This creature can't attack or block unless its controller pays {1} for
        // each Cleric on the battlefield'", Pacify by hand; the one card in the
        // store that grants the restriction — Cowed by Wisdom and Oppressive Rays
        // are Auras and say "enchanted creature"). CantAttackIsItsOwnPrice reads
        // the line up to the restriction.
        private static readonly Regex GrantsTheRestrictionToATarget = Rx(@"target creature gains ""[^""\n]*$");

        // Tapping a creature YOU control is a cost — Energy Tap and Arena buy
        // something with it. Same question as everywhere else: whose creature?
        private static readonly Regex TapsACreatureYouControl = Rx(
            @"\btaps? (?:up to [\w ]{0,12}|another|each|[\dXx]+|\w+ )?target[\w ,'-]{0,30}"
            + @"(?:creature|permanent|artifact)s? you control"
            // All of a tribe of yours at once (Master of the Wild Hunt's Wolves).
            + @"|\btaps? all [\w '-]{0,35}creatures you control");

        // And "creatures you control can't attack" (Akron Legionnaire, Evil Eye of
        // Orms-by-Gore) is a drawback the card charges you, not a lock on them.
        // So is the creature the card has just reanimated for you, read
        // 2026-10-13 (Extraction Specialist: "That creature can't attack or
        // block for as long as you control this creature", Reanimate alone).
        // A TRIBE of yours held back is the same drawback (Doomed Artisan's
        // "Sculptures you control can't attack or block", Tokens alone by hand;
        // read 2026-10-27).
        private static readonly Regex YourOwnCreaturesCantAttack = Rx(
            @"\b[\w-]+s you control can'?t attack"
            + @"|from your graveyard to the battlefield\. that creature can'?t attack");

        // And a creature of YOURS phased out is a save, Protection alone: the
        // plural was ruled on 2026-10-25 (Gallifrey Falls // No More, Guardian
        // of Faith), and Haystack's singular, Protection alone by hand, is read
        // the same way (2026-10-27). PhasesSomethingOut, which Protection reads
        // too, is left as it is.
        private static readonly Regex PhasesOutYourOwn = Rx(@"target creatures? you control phases? out");

        private static readonly Regex[] PacifyPatterns = [AnyUntapLock, .. PacifyOutward];

        // The untap lock written about the card itself. "Target creature doesn't
        // untap during its controller's next untap step" (Frozen Solid) does NOT
        // match, so a real lock keeps the tag.
        // "During YOUR untap step" is the tell that settles the rest: a real lock
        // reads "during ITS CONTROLLER'S next untap step" (Frozen Solid), so it
        // still keeps the tag. The pronoun form — Apes of Rath's "whenever this
        // creature attacks, IT doesn't untap" — and the card naming itself —
        // Merieke Ri Berit — are the same self-tax written two other ways.
        // Read 2026-10-16: an EQUIPMENT's lock holds down the creature it is
        // equipped to, which is yours (T-45 Power Armor, untagged; Cement Shoes,
        // Vulshok Gauntlets and Heavy Arbalest among the unreviewed), and so
        // does an Aura's once the creature is put under your control (Dance of
        // the Dead). Shield of the Righteous locks the creature equipped one
        // BLOCKS and is not this. Nor is the pronoun when the sentence names the
        // ENCHANTED or the COPIED creature first (Stunning Strike's "as long as
        // enchanted creature isn't legendary, it doesn't untap", Wall of Stolen
        // Identity's "tap the copied creature and it doesn't untap"), both
        // tagged; read 2026-10-27.
        // Nor is the pronoun the sentence after "Tap THAT CREATURE.", read
        // 2026-11-05 on Scion of Stygia's d20 table row ("10—20 | Tap that
        // creature. It doesn't untap during its controller's next untap
        // step", Pacify by hand): the victim was named by the card's own
        // earlier choice, as "Tap target creature. It doesn't untap" names it
        // (Chill of the Grave, whose bare tap in front of the pronoun already
        // kept the tag). The one reviewed card written so. The combat-damage
        // trigger "tap that creature AND it doesn't untap" (Kashi-Tribe
        // Warriors, unreviewed; Frostwalk Bastion, Tokens alone by hand) is
        // NOT read here.
        // …unless "that creature" is a TARGET the card named before, read
        // 2026-11-12 on Code of Constraint ("Target creature gets -4/-0 until
        // end of turn. … Addendum — … tap that creature and it doesn't untap
        // during its controller's next untap step", Pacify by hand; the one
        // reviewed card written so). Still not when the tap follows the card's
        // own COMBAT damage (Matsu-Tribe Decoy's lure names a target creature
        // first, and its lock is Kashi-Tribe Warriors' trigger).
        private static readonly Regex SelfUntapClause = Rx(
            @"th(?:is|e) (?:artifact|creature|permanent|enchantment|land|vehicle)[\w ]{0,25}does(?:n'?t| not) untap"
            + @"|(?<!(?:enchanted|copied) creature[^.\n]{0,40})(?<!\btap that creature\. )"
            + @"(?<!\btarget creature\b[\s\S]{0,200}(?<!combat damage to a creature, )\btap that creature and )\bit does(?:n'?t| not) untap"
            + @"|does(?:n'?t| not) untap during your (?:next )?untap step"
            + @"|(?m:^)equipped creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap"
            + @"|under your control[\s\S]*\nenchanted creature (?:gets [+-][\dX]+/[+-][\dX]+ and )?does(?:n'?t| not) untap");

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
    }
}
