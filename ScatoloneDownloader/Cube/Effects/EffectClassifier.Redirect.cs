using System.Text.RegularExpressions;

using ScatoloneDownloader.Mtg;

namespace ScatoloneDownloader.Cube
{
    /// <summary>
    /// Everything that decides <see cref="CardEffect.Redirect"/>. The rulings are in
    /// docs/ontology/Redirect.md. Part of <see cref="EffectClassifier"/>.
    /// </summary>
    internal static partial class EffectClassifier
    {
        // Defined 2026-11-09 from Redirect ("You may choose new targets for
        // target spell"; docs/ontology/Redirect.md): a spell or ability
        // ALREADY ON THE STACK, anybody's, made over without being
        // countered — new targets, a new controller, or a copy (aimed, the
        // next one, or each one of a kind you cast). Out: a card copying
        // only itself, a copy of a CREATURE spell (Tokens; a copied
        // artifact spell IS this, ruled 2026-12-13 — see the "ARTIFACT
        // spell" comment below), a trigger that "triggers an additional time",
        // an ability copied on every activation, a copy handed to an
        // opponent as well (demonstrate), and a copy that can only
        // target the card itself.
        //
        // The other way to answer something on the stack. "copy target" is
        // required rather than the bare word "copy": a token that enters "as a
        // copy OF target creature" is Tokens, not stack interaction.
        // Widened 2026-09-19 for the possessive: Meddle says "change THAT
        // SPELL'S TARGET to another creature" where Deflection says "change
        // the target of", and no rule reading the second could see the first.
        //
        // The aimed copy, "copy TARGET instant or sorcery spell", is Fork,
        // Reverberate and Twincast. The DELAYED COPY of a spell of your own,
        // ruled out the same day, is this tag since 2026-09-28 (below).
        // Not when only what targets the CARD ITSELF can be changed, ruled
        // 2026-12-06 ("solo la carta stessa", Silver Wyvern: "Change the
        // target of target spell or ability that targets only this creature.
        // The new target must be a creature", untagged by hand, a veto: 0 of
        // 1 reviewed with this wording): the card protects itself, which is
        // the self rule of Redirect.md ("Where the copy lands"). The one
        // card worded so; coded 2026-12-12.
        private static readonly Regex[] RedirectPatterns =
        [
            Rx(@"change the targets? of(?! target spell or ability that targets only this \w+)"),
            Rx(@"change (?:that|target) spell's targets?"),
            // The spell or ability left unnamed, read 2026-12-23 (Psychic
            // Battle's "may change the target or targets").
            Rx(@"\bmay change the target or targets\b"),
            // "Copy ANY NUMBER OF target instant AND/OR sorcery spells"
            // (Display of Power), read 2026-10-15. An ABILITY of your own
            // copied on every activation is not this, "whenever you
            // activate …, you may copy that ability" (Ertha Jo, Rowan's
            // Talent, Verrak, Firebender Ascension, Ashnod; see below); the
            // NEXT ability you activate is (Dynaheir, Pit Automaton).
            Rx(@"cop(?:y|ies) (?:any number of )?target[\w /]*(?:spell|ability)"),
            // Two more ways to act on a spell already on the stack, both
            // tagged and neither read before 2026-09-28: choosing NEW
            // TARGETS for other spells outright (Boltbender), and taking
            // CONTROL of the spell (Invert Polarity), which is not Steal —
            // a spell is not a permanent.
            // An EXCHANGE of control takes the spell too, read 2026-11-09:
            // Sudden Substitution's "exchange control of target noncreature
            // spell and target creature" (Steal and Redirect by hand, 1 of
            // 1; the creature is Steal's).
            Rx(@"choose new targets for (?:any number of )?(?:other |target )?spells?"
                + @"|gains? control of (?:target|that) spell"
                + @"|\bexchange control of target [\w ]{0,30}\bspell\b"),
            // Read 2026-11-09 under the definition. A copy AIMED by the
            // card: "Copy that spell. The copy targets the chosen permanent"
            // (Exterminator Magmarch, Zevlor, 2 of 2 by hand), where the
            // chosen one is an opponent's. A copy that can only target the
            // card itself is the self rule ("Fuori, regola di sé": Ivy,
            // Gleeful Spellthief's "The copy targets Ivy", untagged).
            // RULED 2026-11-10 evening, overturning the reading of
            // 11-09 that handed them back with +Redirect: a copy of your
            // spell on your own creature, aimed at "THAT creature / token"
            // the trigger picked, is not this — the copy can only land on
            // one of yours (Feather, Radiant Arbiter and Frontline Heroism,
            // named, -Redirect). A copy with new targets free (Leyline of
            // Resonance) stays. Counted: "the copy targets that" 0 of 2
            // reviewed, "the copy targets the chosen" 2 of 2.
            Rx(@"\bcopy that spell(?: for each [^.\n]{0,80})?(?:\.|,)(?: and)? the copy targets the chosen\b"),
            // A target spell chosen first and copied in the next sentence:
            // Tempt with Mayhem's "Choose target instant or sorcery spell.
            // … You copy that spell once plus an additional time" (1 of 1
            // by hand), and Radiate's "Copy that spell for each other
            // permanent or player".
            Rx(@"\bchoose target [\w ]{0,40}\bspell\b[^.\n]{0,100}\.[^\n]{0,200}?\bcop(?:y|ies) that spell\b"),
            // NOT every spell of yours copied at once, RULED 2026-11-10
            // evening ("Sia 1 che 2"), overturning the reading of 11-09:
            // Ulalek, Fused Atrocity's "Whenever you cast an Eldrazi spell,
            // … copy all spells you control, then copy all other activated
            // and triggered abilities you control" is -Redirect for both
            // reasons — a TRIBAL trigger is never this tag, and copying all
            // you control is a doubler, like an ability copied on every
            // activation. The rule "copy all spells you control" read
            // Ulalek alone and is removed. Chancellor of Tales, Gorion and
            // Jeong Jeong name Adventure and Lesson, not a tribe. The other
            // tribal cast triggers, Double Down's "outlaw spell" and Archmage
            // of Echoes's "Faerie or Wizard permanent spell" (both untagged by
            // hand), are kept out by the "outlaw|permanent" guard of the last
            // rule below.
            // Copying a spell of YOUR OWN is this tag too, ruled 2026-09-28,
            // which OVERTURNS the 2026-09-19 ruling that took it off: every
            // such card reviewed since 09-23 had been tagged (Sword of Wealth
            // and Power, Cursed Recording, Breeches, Jace Reawakened, Leyline
            // of Resonance, Sunken Palace), and Ether reads word for word like
            // Sword. Read two ways — the copy that gets NEW TARGETS, and the
            // trigger that copies "your second spell" without saying so
            // (Taigam). A spell that copies ITSELF is not this: a keyword's
            // own reminder says "when you cast THIS SPELL, copy it" (Storm on
            // Tempest Technique) and so do Mentor's Guidance, Show of
            // Confidence and Banish into Fable. A keyword GIVEN to your other
            // spells is the same copy and is read through its reminder, which
            // says "that spell" or "it" instead — storm (Crackling
            // Spellslinger), replicate (Djinn Illuminatus), conspire (Wort).
            // A bracket guard and a dedicated storm rule were both tried and
            // removed: the first kept those grants out, the second never fired
            // once the reminder was read. A copy counted by COMMANDER casts is
            // none at all in the cube (Thunderclap Drake). A copy of a
            // CREATURE spell is a token and is Tokens, not this — see
            // CopiesYourCreatureSpell.
            // An ability copied on EVERY activation stays out, ruled
            // 2026-11-09 ("Fuori"): doubling your own abilities each
            // time is a doubler like Panharmonicon's "triggers an
            // additional time", not a play on the stack. 11 of 12 reviewed
            // were untagged (Rowan's Talent, Leori, Ertha Jo, Ashnod,
            // Verrak, Chandra's Regulator, …); The Enigma Jewel's Locus
            // ("Whenever you activate an ability that isn't a mana
            // ability, copy it") was the twelfth and was ruled -Redirect.
            // Nor a spell of yours that "targets only this creature",
            // read 2026-11-12 on Reflective Golem (untagged by hand, the
            // one reviewed card written so): your own trick doubled.
            Rx(@"(?<!\bcast this spell\b[^.\n]{0,80})(?<!\bwhenever you activate [^.\n]{0,120})"
                + @"(?<!\bspell that targets only this creature\b[^\n]{0,80})"
                + @"\bcop(?:y|ies) (?:it|that spell(?: or ability)?|them)\b"
                + @"[^.\n]{0,60}?(?:\.|,| and) you may choose new targets for the cop(?:y|ies)"
                // Two more delayed copies, read 2026-10-30: "copy THE NEXT
                // instant or sorcery spell you cast this turn when you cast
                // it" (Tzaangor Shaman, tagged; Flamehold Grappler, untagged
                // on 2026-09-11 before the ruling of 09-28, handed back), and
                // the next ABILITY named "that ability" (Dynaheir, Invoker
                // Adept, as Pit Automaton's "copy it" — 2 of 2). A TRIGGER on
                // every activation, "whenever you activate …, copy that
                // ability", stays out (0 of 10, Leori, Sparktouched Hunter).
                + @"|\bcopy the next [\w ]{0,40}spell you cast this turn when you cast it\. you may choose new targets for the copy"
                + @"|\bwhen you next activate [^.\n]{0,120}, copy that ability\. you may choose new targets for the copy"),
            // "…, YOU MAY copy it" is the same copy, read 2026-11-09:
            // Spider-Verse (untagged on 09-10 before the ruling of 09-28,
            // handed back) and three reviewed cards already tagged. Not
            // when an opponent copies it as well: demonstrate's reminder
            // "When you cast that spell, you may copy it. If you do,
            // choose an opponent to also copy it" ("Fuori": The
            // Twelfth Doctor, untagged). Historic and colorless spells are
            // not always permanents (The Sixth Doctor, Echoes of Eternity,
            // Redirect by hand).
            // A copied ARTIFACT spell is this tag like any copy of your
            // spell, ruled 2026-12-13 (Redirect.md, "Your own spells": "A
            // copy of an ARTIFACT or PERMANENT spell is a copy of your
            // spell like any other, though it becomes a token"; Myojin of
            // Cryptic Dreams and Drafna, Redirect by hand, read by the
            // "copy target" rule above). Read here for the trigger and the
            // keyword reminder: Iron Man, Bleeding Edge's "whenever you cast
            // an artifact spell, you may copy it" and Hugh, First of Many's
            // replicate reminder, "whenever you cast an artifact spell, copy
            // it for each time you paid its replicate cost". The guard
            // against "artifact spell" is gone: it moves exactly those two
            // cards (Hugh, Iron Man) and no other. "permanent" stays in the
            // guard, MEASURED 2026-12-14: no card prints an untribed
            // "permanent spell" cast trigger, and dropping the word moves
            // Archmage of Echoes (0 of 1 reviewed tagged) in, its tribal
            // "Faerie or Wizard permanent spell" (a tribal cast trigger is
            // never this tag, Redirect.md "Tribes"). Only the CREATURE spell
            // is Tokens instead.
            Rx(@"\b(?:whenever|when) you (?:next )?cast "
                + @"(?!this spell\b)(?![^.\n,]{0,60}\b(?:creature|outlaw|permanent) spell)"
                + @"[^.\n,]{0,60}\bspells?\b[^.\n,]{0,40}, "
                + @"(?:you may )?copy (?:it|that spell)\b(?! for each time you've cast your commander)"
                + @"(?!\. if you do, choose an opponent to also copy)"),
            // CASUALTY given to your spells is the same copy as storm and
            // replicate, ruled 2026-12-13 for artifact spells (Ashad, the
            // Lone Cyberman: "The first nonlegendary artifact spell you cast
            // each turn has casualty 2") and 2026-12-15 for instants and
            // sorceries (Anhelo, the Painter, reviewed without the tag;
            // Silverquill, the Disputant). Its reminder says "copy the
            // spell", which no wording above reads. The family is these
            // three cards; the casualty a card has on itself ("Casualty 2",
            // Cut Your Losses) is not granted and stays out.
            Rx(@"\bspells? you cast\b[^.\n]{0,40}\b(?:has|have) casualty\b"),
        ];
    }
}
