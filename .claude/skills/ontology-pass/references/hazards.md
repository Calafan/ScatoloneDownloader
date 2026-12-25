# Hazards

Each of these has actually happened during a pass. They are listed by the symptom
that identifies them, because that is how they present.

## A regex that never matches, and looks correct on screen

**Symptom:** a rule plainly should fire and does not. `Why` shows the field exists,
is non-null, and reports `match=False` against text that obviously contains the
pattern.

**Cause:** the source file holds a literal **control character** where an escape
was meant. Writing C# through a bash heredoc running Python collapses a doubled
escape one level too far — `"\\b"` reaches Python as `"\b"`, and a non-raw string
renders it as **BACKSPACE (U+0008)** in the file. The terminal swallows the byte,
so the diff looks perfect.

This shipped twice in one afternoon: once in `SpendsItselfWithoutACostLine`, which
had never fired at all, and once in the ontology sentence *describing* that first
bug.

**Fix:** use the Edit/Write tools for anything containing a regex escape — never a
Python heredoc. `SourceHygieneTests.EverySourceFile_IsFreeOfControlCharacters`
fails the build if it happens again; when that test goes red, look for the escape
that was meant to be `\b`, `\w` or `\d`.

It is not only regex source. On 2026-09-25 a heredoc script meaning to count the
literal text `\r\n` (`b'\\r\\n'`) counted real CRLFs instead, and its "repair"
rewrote a whole file as LF. And not only Python: on 2026-09-29 a neutralisation
cases file written through a bash heredoc lost the doubled backslashes of its
JSON strings and `neutralise.py` died on `Invalid \escape`. Any Python, and any
JSON, that holds a backslash goes in a file written with Write and is run from
there.

## A pattern array built from nulls

**Symptom:** `NullReferenceException` from the classifier, or `Why` reporting
`!! NULL AT READ TIME` for a field, right after adding a shared pattern to an
array.

**Cause:** `EffectClassifier` is a partial class with a file or more per tag. Field
initialisers run in **textual order within a file**, and in **unspecified order
across the files** of a partial class. So an array that reads a field declared
lower in the same file is built before that field exists.

**Fix:** declare the shared pattern **above** the array that consumes it, with a
comment saying the placement is load-bearing — the next person will otherwise
tidy it back. A pattern that a field of another file needs while it is built is a
`const string` (`DrawThatManyHandedBack`), which has no order.

## The guard was asked of the whole card

**Symptom:** a card loses a tag it clearly earns, and `Why` shows the veto firing
on text from a completely different ability.

**Cause:** a guard asked of the whole card bills a cost to whichever line happens
to carry the words. Cryogen Relic draws when it enters and separately sacrifices
itself to stun a creature; the self-sacrifice veto read the stun line and took the
draw's tag with it.

**Fix:** ask repeatability and cost **per ability**, not per card. `Abilities(text)`
splits on newlines and stitches modal bullets back onto the trigger that introduced
them, which is needed because a bullet three lines down belongs to the trigger
above it.

## Reminder text answering for the card

**Symptom:** a tag fires on a card whose only matching words are inside brackets.

**Cause:** keyword reminder text restates an effect the card does not have — Primal
Clay explains defender with "(A creature with defender can't attack.)", and encore
spells its cost as "Exile this card from your graveyard:" which reads as a real
activated ability.

**Fix:** strip `Parenthetical` and re-ask the tag's own patterns, so a card that
really does the thing on another line keeps what it earned. Do not simply delete
the match.

## The score moved but the tag did not

**Symptom:** the per-tag line is unchanged while `exact tag-set match` moved.

**Cause:** the change landed on a different tag. The tags interact — Pacify and
Protection share prevention wording, Filter and CardAdvantage share every loot.

**Fix:** always diff the whole per-effect table, not just the tag being worked:

```powershell
diff <(sed -n '9,40p' acc-BEFORE.txt) <(sed -n '9,40p' acc-summary.txt)
```

## A test pinning an overturned ruling

**Symptom:** a test fails on a card the human has just re-ruled.

**Cause:** the tests pin rulings, and a ruling can be overturned. That is normal.

**Fix:** move the test to the theory of the new ruling; its comment states the rule
as it stands, not that it was overturned or when (the history is in git).
Never weaken an assertion to make a test pass.

## Case-sensitive patterns written lower-case

**Symptom:** a tribal or named-card pattern matches nothing.

**Cause:** most patterns run case-insensitively, but a few are deliberately
case-sensitive. A lower-case alternative added to one of those silently never
matches.

**Fix:** spell both cases (`[Cc]reatures`) and check with `Why` that it fires.

## The human reviewed against proposals days old

**Symptom:** the human reports an "ontology error" the classifier already fixed —
"all the Dread cards had Filter" when the rule taking it off shipped days earlier —
or `split_unreviewed.py` moves thousands of proposals when the code barely changed.

**Cause:** the proposals in the WORKING TREE are not HEAD's. Only `classify`
rewrites them wholesale, so something ran `classify` with an OLD BUILD: the
tagger launcher (`tagger.cmd`) starts `bin\Release`. Both `.cmd` scripts at the
repo root now build Release before they run (`classify.cmd` refuses to run if
the build fails; `tagger.cmd` only warns and starts the previous build), but a
`classify` run straight from `bin\Release`, or from a `tagger.cmd` whose build
failed, still rewrites every unreviewed proposal with the rules of the day it
was compiled. The reviewed entries survive, so nothing looks wrong. On
2026-09-24 the tree held the proposals of 2026-09-19 on 24,091 of 24,092
unreviewed cards, and all 1,017 first reviews of the three days before had been
shown them.

**Fix:** `review-log.jsonl` records what the reviewer was shown (`before`), so the
check is exact: compare `before` on first reviews with HEAD's proposals. Then
rebuild (`dotnet build -c Release`) and re-run `classify --overwrite` through the
normal two-commit split, which puts HEAD's proposals back in the tree. The
`NOT reviewed: 0` check at the end of every split is what proves it.

## Python rewrote a CRLF file as LF

**Symptom:** git warns "LF will be replaced by CRLF" on a file you edited.

**Cause:** `open(p).read()` translates CRLF to LF, and writing it back with
`newline=""` keeps the LF. Git normalises the blob, so nothing reaches a commit,
but the working tree is left inconsistent.

**Fix:** edit with the Edit tool; or read and write bytes. To repair:
`b.replace(b"\r\n", b"\n").replace(b"\n", b"\r\n")`.

## Neutralisation that proves nothing

**Symptom:** every fix, neutralised in turn, reports that no test went red.

**Cause:** the harness is not reading the failures. `dotnet test -v q` prints each
one as `[xUnit.net …] …Tests.Method(name: "Card", …) [FAIL]` and ends with
`Non superato! - Non superati: N`; a parser looking for anything else, or reading
stdout without stderr, sees a clean run every time. A neutralisation that
breaks the BUILD reports the same silence.

**Fix:** capture stdout and stderr together, match `[FAIL]` lines, and treat a run
with no `Superati:` summary as a failed build. Take the test name as the LAST
dotted segment after whitespace: a looser pattern returns `xUnit.net` or the
namespace `Mtg` for every failure. `scripts/neutralise.py` does all of this.
Then neutralise ONE fix by hand first and check the harness reports it red
before trusting the rest.

## Numbers that drift out of a report

**Symptom:** a commit message or an answer quotes a figure that no longer holds.

**Cause:** the reviewed set grows continuously — the human tags cards between
passes — so every figure is relative to a run. A number carried over from an
earlier message is stale the moment they tag another card.

**Fix:** re-run `Score` before writing any number into a commit or a reply. This is
AGENTS.md, «Misura e verifica»: a number that ends in a commit or a report is
measured, never estimated. The same holds for the CARDS a message names:
`store_moves.py --commit SHA --names` lists what the commit really moved.

## A neutralisation that proves the code is dead

**Symptom:** one case of an otherwise red neutralisation reports NOTHING WENT RED,
and the fix it undoes looks right.

**Cause:** another part of the rule already covers the cards, so the fix is dead
code: the damage rule read the singular "each creature" only, which made the
"each of those creatures" veto unreachable; a card copying itself was already
excluded by the self-copy guard; "creature on top" had to meet directly, so the
"you control" guard could never fire. Four times on 2026-09-27/29.

**Fix:** check with `measure.py` that no card in the store moves without it,
then delete it; a comment, if any, says why the rule does not need it, not
that it was tried. A fix that DOES move cards but turns nothing red is
untested: add the test.

## A handed-back card reviewed against a ruling it never saw

**Symptom:** the human confirms a handed-back card without a tag the classifier
now proposes, and `review-log.jsonl` shows the tag was not in `before` (Niko,
Light of Hope without its blink's Protection; Ral, Crackling Wit and Summon:
G.F. Cerberus without Redirect — all on 2026-09-29).

**Cause:** `restore_handed_back.py` freezes every handed-back entry at its
pre-classify state, which is what keeps the human's correction from being
overwritten — and also what keeps every LATER ruling from reaching the card
until the human reviews it. They then review the old proposal.

**Fix:** when a `classify` reports handed-back entries it had rewritten, read
them: a later ruling that moves one is a correction to add to that pass's
rulings file (tree mode), not noise. After a control run, `scripts/stale_handbacks.py`
lists every reviewed hand-back whose `before` lacks a tag the classifier now
gives; ask about each.

## The session scratchpad forgets

**Symptom:** a new session has no `unreview-*.json`, no dumps, and no idea which
cards were handed back.

**Cause:** the scratchpad is per session. Until 2026-09-29 the handed-back list
lived there, and the next session's `classify --overwrite` would have rewritten
156 of the human's ruled cards with the classifier's proposals.

**Fix:** durable state lives in `state/` (gitignored): `handed-back.json` and
`work/`. `handed_back.py` rebuilds the list from the store's git and compares it
with the file; run it at the start of a session that will classify. Its
`--write` only adds (2026-11-25): git sees only the hand-backs still waiting
that had been reviewed before, so replacing the file with git's list would drop
the cards reviewed since and those handed back without a prior review.

## A "dry run" that rewrote the human's tree

**Symptom:** `git diff --stat` in the store shows a handful of lines where there
were hundreds; `verify_tree.py` reports far fewer uncommitted reviewed entries
than the review log saved.

**Cause:** `apply_ruling.py --mode head` is not a preview. It writes the three
tier files as HEAD + rulings, and only `store_pass.py` puts the human's tree back
afterwards. Run by hand "to check" on 2026-09-29, it wiped a 180-card sitting.
It was rebuilt from HEAD plus the Dump taken ten minutes earlier (effects and
reviewedAt, 180 of 180 matching the review log); a rating or status changed in
that sitting could not be, because nothing else records it.

**Fix:** `--mode head` now refuses unless `--backed-up-to` names a byte-identical
copy of the tree, which only `store_pass.py` passes, and `store_pass` restores the
tree in a `finally`. To preview a ruling, read the ruling file. Take a `Dump`
right after the human's sitting: it is the only other record of their tags.

## A second commit took the human's tree

**Symptom:** a "classify" commit in the store moves a card that is not one of the
classifier's proposals — a handed-back card, or one of the human's reviewed entries.

**Cause:** `store_pass.py commit` stages the whole tree. After it commits the split
it puts the human's tree back, so a SECOND run commits that tree. On 2026-11-03 the
first run's output was cut short, the command was run again, and it committed
Morophon's handed-back +Ramp (9bea3e5, undone with a reset on the human's word).

**Fix:** `commit` now refuses unless the tree is a split (`not_a_split`): every entry
differing from HEAD unreviewed, not handed back, in the same tier file, with only
`effects` moved, and at least one of them. The tree is left as it is on a refusal,
because on a second run it is the human's. Send long outputs to a file and read the
file, rather than re-running a step whose output was cut.
