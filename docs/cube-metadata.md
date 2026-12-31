# Cube metadata: workflow, recovery, and schema

This is the reference for the `metadata/` directory — the git-tracked source
of truth for every card evaluation (rating, ban/token/jolly status, and
functional effect tags) for the **entire** card library, ~30k+ printings and
growing — and for the stats page and report files computed from it. This file
(with `docs/ontology/` for the effect rulings) is the current state. The design
record it grew from is
`docs/plans/2026-08-30-001-feat-card-effect-ontology-plan.md`, kept as history
(decisions `D1`-`D8`, `P1`-`P9`, `B1`-`B4`); where the two differ, this file wins.

## Guiding principle: recovery from git + Scryfall

The `metadata/` directory plus the code in this repository, plus a fresh
Scryfall bulk-data download, are **sufficient to reconstruct everything**:
every card's rating, status, and effect tags, and a full re-download of the
image folder. Local `.png` files are
**derived artifacts** — re-downloadable, never the place an evaluation lives:
nothing reads a rating, status or effect from an image. If you lose the images folder (or the whole machine),
`restore` rebuilds it from `metadata/` alone; nothing evaluative is lost.

Concretely: **a rating, status or effect only exists once it is in
`metadata/`.** Author it in the tagger, because that is the only copy that
survives a re-clone.

## Metadata directory layout (rating-tier partition)

`metadata/` is deliberately a **directory of four files**, not one
monolithic JSON blob, because it doubles as the disaster-recovery manifest
for the whole library — every printing Scryfall knows about is kept on
purpose, even ones nobody has looked at yet, so a single all-cards file would
be tens of thousands of entries and unwieldy to hand-edit or diff. Each card
lives in exactly one file, chosen by its **current rating**:

| File | Rating | Contents |
|---|---|---|
| `metadata/pool.json` | 3-5 | The active cube — small, the main hand-edit target, tiny diffs. |
| `metadata/bench.json` | 2 | The bench: cut, but only just. Rating 2 appears in the stats page's bench tables (see below). Its own file since 2026-11-12, at the user's request; before that rating 2 shared `fringe.json` with rating 1. |
| `metadata/fringe.json` | 1 | Evaluated and cut. Grows over time as more of the backlog gets rated and rejected. |
| `metadata/unrated.json` | 0 | The bulk library manifest (tens of thousands of entries). Written by `sync` (new cards, restamped `scryfallId`), by `classify` (proposals for unrated cards) and by `tag` when an unrated card is edited or rated out of it; day-to-day curation of the pool does not touch it. |

Beside the four tiers sits one file that is **not** a tier and holds no card
state:

| File | Contents |
|---|---|
| `metadata/review-log.jsonl` | Append-only history, one JSON object per save from the tagger: `at`, `oracleId`, `name`, `before`, `after`, `firstReview`, `changed`. A rating set from the compare view, which changes the rating and nothing else, writes a line with `kind: "rating"`, `ratingBefore` and `ratingAfter`; its `before` and `after` are the card's unchanged effects and `firstReview` is false. |

`before` is what the reviewer was SHOWN — on a first pass, the classifier's
proposal — and `after` is what they left. The tier files keep only the final
answer, which makes agreement between the rules and the human unmeasurable
after the fact: confirming a card without touching it records perfect
agreement by construction and is indistinguishable from a card that was
genuinely re-tagged. `changed` is exactly that distinction, and it is why the
per-sitting trend (73% on 4 Sep, 55% on 12 Sep) could not be read before this
file existed.

It is a side file rather than extra keys on each entry on purpose: adding
fields would rewrite tens of thousands of entries and churn every future diff,
while an append-only file only grows at the end, so a commit shows the sitting
and nothing else. It is also a HISTORY — a card reviewed twice leaves two
lines, which is what makes a trend readable at all. Writing it is never
load-bearing: an I/O failure logs a warning and the tag is still saved.

**Loading** (`CubeMetadataStore.Load`) reads whichever of the four files are
present and merges them into one in-memory set, keyed by `oracle_id`. A
missing `metadata/` directory, a missing individual tier file, or a blank
(whitespace-only) tier file all just contribute nothing. But a tier file that
is **present and non-blank yet cannot be parsed** (a merge conflict, a
hand-edit that broke the JSON) now **throws** and aborts the command, instead
of being silently treated as empty — otherwise the next save would overwrite
and permanently destroy that tier of the recovery manifest. Fix or remove the
file and retry. (If the same `oracle_id` somehow appears in more than one file
— should never happen from normal use — the first one found in `pool.json` →
`bench.json` → `fringe.json` → `unrated.json` order wins. A store written before
2026-11-12 has no `bench.json` and keeps its rating-2 cards in `fringe.json`:
they load as usual and the next `Save` moves them to `bench.json`.)

**Saving** comes in two forms:

- **`CubeMetadataStore.SaveEntry`** — the hot path the tagger uses on every
  edit. It persists a *single* card, rewriting only the tier file of its rating,
  plus any other tier file that still holds the card. Each rewritten tier is
  **re-read from disk first**, so a concurrent external change (a `git pull`, a
  second editor, a hand-edit) to *other* entries survives instead of being
  clobbered by the tagger's in-memory snapshot. The new tier is written
  *before* the old one is pruned, so a crash between the two writes leaves the
  card momentarily in both tiers (resolved pool-first by `Load`) rather than
  missing from all of them. The tagger also reads the card itself from disk
  before saving it: a field you did not touch keeps the value on disk, so a
  script's change survives, and a card whose tags had changed on disk stays to
  review until you confirm the new ones.
- **`CubeMetadataStore.Save`** — the batch path (e.g. `sync`) that rewrites
  all four files from the full in-memory set, routing each entry by
  `TierFileName(rating)`. It stages all four temp files first, then moves them
  into place, so the window in which the tiers are mutually inconsistent is
  just the fast `File.Move` calls.

Either way a rating change "just works" — bump a card from 0 to 4 and it
disappears from `unrated.json` and appears in `pool.json`; there is no
separate "move" step. Within each tier file, entries stay sorted by
`(name, oracle_id)`, so an **untouched tier serializes byte-identically** to
what was already on disk and produces no git diff.

Known cost: an incremental save that touches the `unrated.json` tier (rating a
card *out* of the backlog, or editing a card that stays unrated) still
rewrites that whole ~26k-entry file once. But the common case — editing a card
already in the pool — now rewrites only the small `pool.json`, so working
through the pool no longer pays the backlog's cost on every keystroke.

Every command below works against one **library root** holding `Source\` (the
images) and `metadata\` (this directory). The root is
`"root"` in `scatolone.json`, copied beside the executable, or `--root <DIR>` for
one run; without either the command stops and says where to set it. `tag`,
`report` and `sync` read the images from `<root>\Source` and always need the
root, even with `-m`. `-m|--metadata
<DIR>` overrides only this directory (default `<root>\metadata`); with it,
`classify`, `audit`, `make-list`, `restore` and `analyze` need no root at all. Each command
prints the directory it resolved before touching it, so a mismatch shows up on
the first line instead of as a mysteriously empty store.

## Command lifecycle

```
        sync       (download what is missing + register + propose, in one go;
           |        new PNGs -> unrated entries, never touches existing ones)
           v
   metadata/{pool,bench,fringe,unrated}.json  <-------+
           |                                    |
           v                                    |
        classify  (propose effects)             |
           |                                    |
           v                                    |
          tag  ------------------------------- -+   (autosaves every keystroke)
           |
           v
        /stats  (live page of the tagger, from its memory)
           |
           v
        report  (the same page frozen + its Markdown twin, as files; also the page's downloads)

   restore  <-- metadata/ (union of all tiers) + Scryfall bulk   (disaster recovery)
```

1. **`sync [--root dir] [-m metadata] [--dry-run]`** — brings the library up
   to the library rules and registers what is new. It downloads the cards the
   rules select that `<root>\Source` lacks, then matches every PNG under
   `<root>\Source` to a Scryfall card by name — a printing from the set the
   file's folder is named after first, since the bulk lists tokens and front
   cards of the same name earlier — and for each `oracle_id` the store
   does not hold yet it adds an entry with the card's name and printing id,
   rating `0`, no status and no `reviewedAt`, with the effects `classify` would
   propose. It **never modifies an existing entry** except to restamp its
   `scryfallId` when the rules now pick another printing (not its name, rating,
   effects or anything else), and several files of one card add one entry.
   Cards with no `oracle_id` are skipped. Extra files and entries with no image
   are only listed. `--dry-run` reports without downloading or writing. Don't
   run it while the tagger is open, since the tagger does not see the new
   cards until it restarts, and a save would write back the printing it loaded;
   restart `tag` afterwards.
2. **`tag [--root dir] [-m metadata] [-p port] [--host name]`** — the authoring tool going
   forward. Launches a local web UI (keyboard-driven, one card at a time) to
   set rating (0-5), status (None/Banned/Reference/Jolly/Heirloom), and effect tags. Every
   change autosaves immediately (incrementally, via `SaveEntry` — only the
   affected tier file(s) are rewritten, see above) — there is no separate
   "save" step, so a closed tab never loses more than the field just changed.
   If a save fails (bad `--metadata` path, disk full, a corrupt tier file) the
   web UI shows a red banner and marks the card unsaved rather than silently
   dropping the edit.
   The page opens on the **to review** filter — every card with no
   `reviewedAt`, i.e. untagged cards *and* `classify` suggestions in one queue.
   That union is deliberate: `classify` writes `effects` only when it has
   something to propose, so a card it read and found nothing for stays
   untagged and would never surface in an auto-only view, while an
   untagged-only view hides every auto suggestion. The Review picker offers
   **to review / all cards / untagged only / auto / reviewed** (*reviewed* is the
   complement of the queue: with Rating on *unrated* it shows the cards confirmed by
   mistake); a card leaves the queue only once a
   human confirms it (any edit, or `c` to confirm with no change), which is
   what makes the backlog finite. The queue is re-cut when a picker changes and on reload,
   not on each save, so cards don't vanish under the cursor mid-pass.
   The queue is **shuffled by default**; the "shuffle the queue" checkbox
   switches to library order. The filters and the shuffle have no keys: every
   letter is worth more as an effect hotkey (cut around the effects' initials,
   `c` aside; a capital is the letter with Shift), and `0`-`5` set the rating. Cards arrive in `Directory.GetFiles` order, i.e. year
   folders ascending, so working the queue from the top reviews 1993, then
   1994, and so on — which is how the first 65 reviewed cards ended up being
   entirely Alpha and Arabian Nights, a sample far too era-skewed to tune the
   auto-classifier against.
   Two more axes narrow the queue, and they combine with the review filter
   rather than replacing it — the questions "what still needs a human?" and
   "which part of the library am I on?" are independent, so collapsing them
   into one list would force choosing between *pool* and *to review* instead
   of asking for both:
   - **Rating** (picker): any / any value (1-5: every rated card, the
     complement of unrated) / pool (3-5) / fringe (1-2, the UI filter spans bench.json and fringe.json) /
     unrated / each exact star. The first three mirror the store's own tier
     files, so "pool" here means what it means in `pool.json` — the ~2600
     cards that actually make the cube, against 30k in the library.
   - **Status** (picker): any, none, Banned, Reference, Jolly or Heirloom.
   - **Colour** (picker): the colour categories grouped Mono / Guilds /
     Shards & wedges, plus multicolour and "incl. multi" per colour.
   - **Type** (multi-select panel): tick any number of card types (every
     card type the library holds, read off every face, so a modal
     "Sorcery // Land" is both; supertypes and subtypes are not offered) and
     choose whether a card must carry all of them or any of them, "any" by
     default. The same panel offers the analysis groups — creatures, other
     permanents, spells, lands, all but lands — one at a time and instead of
     the types: they are the buckets the stats count in, and the stats page
     links into the tagger with them (`type=`), while the card types travel
     as `types=` and `typematch=`.
   - **Effect** (multi-select panel): tick any number of effects and choose
     whether a card must carry all of them or any of them; it also asks the two
     questions a name cannot ask — which cards carry nothing at all, and which
     carry anything at all.
   - **Cost** (picker): a mana-value bucket.
   - **Folder** (two pickers): year, then set. Taken from each file's path
     relative to `<root>\Source` (`TagCommand.RelativeFolder`), not from the
     card, because the folder describes how the library is laid out on disk.
     A layout deeper or shallower than `<year>/<set>` still groups by
     whatever levels it has.
   When a combination matches nothing the page shows every card and says so,
   rather than going blank.
   `/` opens the **card list** for the current queue — name, rating, status,
   effects, review badge — with a search box; clicking a row jumps to that
   card. It renders at most 300 rows (search narrows before the cap applies,
   so any name is reachable) because putting 30k rows in the DOM would freeze
   the page for no gain. Keys typed while a picker or the search box has
   focus go to the field, not to the tagger.
3. **The stats page** — `/stats` of the running tagger shows the analysis of
   the pool (see below), computed live from the tagger's in-memory cards, so
   it follows every change at once; nothing is written to disk. Every count the
   tagger can filter on is a link that opens it on exactly those cards. Two links
   in its header, `Download .html` and `Download .md`, build the two report
   files (see below) from the same live cards.
4. **`restore -m metadata --images <dir>`** — disaster recovery. Loads the
   **union of all four tier files** (the full library manifest, not just the
   pool), downloads the Scryfall bulk card list, resolves each entry to its
   exact printing (preferring `scryfallId`), and re-downloads + recomposes
   any `.png` missing from `<dir>\<year>\<set>\<Name>.png` (the library layout
   `sync` checks). Idempotent — already-present files are left untouched, so
   it's also the right command to top up a partial library. Rating/status/effects
   live only in the metadata, never in the images.
5. **`make-list -m metadata -o <file>`** — writes a download list (the exact
   format the pre-existing `files` command reads) of the **pool (rating 3-5)**
   from the metadata, offline (no Scryfall call), plus every Jolly and Heirloom
   at any rating, since they go in the box whatever their rating. The plain pool is one card
   name per line, alphabetical; cards with a status are pulled into their own
   `-- Banned` / `-- Reference` / `-- Jolly` / `-- Heirloom` sections and written as
   `Name -- Status`. Because the `files` reader takes the name before `--` and
   the tag after it (which becomes an output sub-folder), running
   `files <that file>` re-downloads the pool and drops Banned/Reference/Jolly/Heirloom cards
   into matching sub-folders automatically. Deterministic (no timestamp), so a
   committed list only diffs when the pool actually changes.
6. **`classify -m metadata [--overwrite] [--dry-run]`** — auto-proposes effect
   tags from Scryfall rules text (see `EffectClassifier`) into the metadata.
   Strictly *propose, never decide*: it writes `effects` but never stamps
   `reviewedAt`, and it never touches a human-reviewed entry. By default it
   only fills entries with no effects yet (`--overwrite` re-proposes over
   still-unreviewed ones; `--dry-run` reports without writing). Every
   suggestion then shows up in the tagger as **AUTO — pending review**, inside
   the default *to review* queue (pick *auto* in the Review filter to narrow to auto-only);
   note that a card `classify` had nothing to suggest for stays untagged and
   unreviewed, so it is in the same queue rather than lost; confirming it in the tagger
   is what promotes a suggestion to a human-verified tag (`reviewedAt` gets
   stamped). Rule-based and heuristic — a starting point, not an oracle.
7. **`audit -m metadata [--since yyyy-MM-dd] [--limit N]`** — reports reviewed
   cards that say the SAME THING and were tagged differently (see
   `TagConsistencyAuditor`). Tagging tens of thousands of cards by hand is
   repetitive work, and repetitive work slips: Red Mana Battery went untagged
   while its four siblings are Ramp. That is not a taxonomy problem, so no
   amount of arguing about definitions finds it — but grouping cards by what
   their rules text reduces to does, in one pass.

   Two cards share a signature when their oracle text matches once reminder
   text, the card's own name, mana symbols and the SIZE of every number are
   stripped. Three things are kept, each because dropping it reported correct
   cards as contradictions: the sign (`+3/+3` and `-3/-3` are opposite cards),
   the activation cost (`Sacrifice a creature:` and `{T}:` in front of the same
   effect are different cards), and **zero** (`-2/-0` only shrinks power while
   `-1/-1` can kill, which is a distinction the tagging already makes).

   Read-only on purpose. A group that disagrees is either a **slip** — one card
   against a clear majority, marked `>>` — or a **boundary** nobody has ruled
   on, which looks like a family split down the middle. Only a human can tell
   which, and the second kind is a decision to record in `CardEffect`'s doc
   rather than an entry to edit. Run it after a sitting with
   `--since <that day>` so only the fresh groups are printed; the comparison
   always runs against every reviewed card.

## Metadata entry schema

Each of the four tier files has the same shape:

```json
{
  "version": 1,
  "cards": {
    "<oracle_id>": { "...": "CardMetadataEntry, see below" }
  }
}
```

- **`version`** (`int`) — schema version, currently always `1`.
- **`cards`** (`object`, keyed by Scryfall `oracle_id`) — one entry per card
  currently in that tier. `oracle_id` is stable across reprints/printings
  (unlike the per-printing `id`), so re-matching a card to a *different*
  printing of the same card still resolves to the same entry. Within a file,
  entries are written in `(name, oracle_id)` order (see
  `CubeMetadataStore.Save`), so each file reads like an alphabetical card
  list and diffs stay small and reviewable — do not rely on dictionary/key
  order meaning anything else. Which *file* an entry lives in is determined
  solely by its `rating` (see the tier table above); the key itself carries
  no tier information.

### `CardMetadataEntry` fields

| Field | Type | Who writes it | Meaning / hand-edit rules |
|---|---|---|---|
| `name` | `string` | `sync`, `tag` | Card name. **Informational only, not a key** — safe to leave stale after a rename; the app always looks the entry up by `oracle_id`. |
| `scryfallId` | `string` (nullable, omitted when absent) | `tag`, `sync` | The Scryfall printing `id` (not `oracle_id`) of the art in the library: the printing the library rules pick, which `sync` restamps when a rule change moves the card to another printing. `restore` prefers this to re-download the *same* printing/art; if it's missing or the printing has vanished from the current bulk data, `restore` falls back to the first printing found for the `oracle_id`. Hand-editing this is fine if you know the correct printing UUID; leaving it blank just means `restore` uses the fallback. |
| `rating` | `int`, 0-5 | `sync` (always `0`), `tag` (authoritative) | Cube rating; `0` = unrated. **This is also the field that decides which tier file (`pool.json`/`bench.json`/`fringe.json`/`unrated.json`) the entry lives in** — the next `Save` moves it if you hand-edit this to cross a tier boundary. Rating `1` is deliberately left out of the analysis (see D7 below) — it still round-trips. Rating `2` appears only in the stats page's bench tables. |
| `status` | `string`, one of `Banned \| Reference \| Jolly \| Heirloom`, or omitted/null for a normal card | `tag` | Mutually-exclusive pool status. A tagged card (`Banned`/`Reference`/`Jolly`/`Heirloom`) is excluded from the stats page's pool at any rating. Hand-editable directly as one of the strings (case-insensitive on read); an unrecognized or blank value is treated as no status. |
| `effects` | `string[]`, canonical `CardEffect` member names | `tag`; `classify` and `sync` write proposals | Functional effect tags (a card can carry several). Stored as an array of names, not a packed bitmask, so git diffs show exactly which tag changed. Unknown/duplicate names are dropped on the next `Save` (round-tripped through the resolver). Hand-editable with any of the canonical names in `Mtg/CardEffect.cs` (aliases like `"board wipe"` are also accepted on read, but always re-written canonically). Empty/absent = untagged. |
| `reviewedAt` | ISO-8601 UTC timestamp (`DateTimeOffset?`), omitted when null | `tag` only | Stamped automatically the instant a human changes anything for a card in the tagger (rating, status, or an effect toggle) — it is the "someone actually looked at this" marker used by the tagger's progress counter and its default to-review filter. `null`/absent = never manually reviewed. The store preserves this verbatim on every `Save` — nothing else re-stamps or clears it, so do not hand-edit it unless you intend to reset the review flag for that card. |

A tier file written before the Adobe Bridge workflow was dropped may still carry
a `"label"` key on its entries. It is ignored on load and not written back, so
the key disappears from a tier the next time that tier is saved.

### Hand-editing checklist

- Edit whichever tier file currently holds the card (`pool.json` for your
  active cube is the common case). Don't rename the `oracle_id` keys.
- If you hand-edit `rating` to cross a tier boundary (e.g. bump a
  `bench.json` entry from 2 to 4), it stays in the "wrong" file until a
  command re-saves *that card*: editing it in `tag` moves it (the incremental
  save prunes the old tier), and `sync` (which, when it adds a card, does a
  full re-partitioning save) moves every mis-filed entry at once. Simplest: just fix the entry in the
  correct tier file directly (add it to `pool.json`, remove it from
  `bench.json`).
- `effects` must use member names from `Mtg/CardEffect.cs` (or a recognized
  alias); anything else is silently dropped on the next save by any command.
- `status` must be one of `Banned`, `Reference`, `Jolly`, `Heirloom`, or omitted — anything
  else is silently treated as "no status".
- Don't touch `reviewedAt` unless you specifically want to reset a card's
  reviewed flag back to "never reviewed" (delete the field) — leave it alone
  otherwise so the tagger's progress tracking stays accurate.
- Any save re-writes the tier(s) it touches in canonical, sorted form
  regardless of how they were hand-edited, so formatting drift self-heals;
  only the *values* need to be correct. `sync` re-canonicalizes all three
  files when it adds a card; the `tag` incremental save re-canonicalizes only the tier(s) of the
  card you edit. An untouched tier's bytes never change, so a stray edit to
  `pool.json` alone won't cause a spurious diff in `unrated.json`.
- **Never leave a tier file as invalid JSON** (e.g. an unresolved merge
  conflict). Commands now *refuse to load* a present-but-unparseable tier and
  abort, rather than silently dropping it — so fix the JSON (or delete the
  file if you truly mean it to be empty) before re-running anything.

## The stats page

The tagger's `/stats` page analyses the **pool**: normal cards (no status)
rated 3-5. It is built by `CardAnalyzer.ForPool` into one payload
(`StatsPayload`), the only source of every stats file. Two rules decide who is
counted:

- **Any status (Banned/Reference/Jolly/Heirloom) → left out of every distribution**, at any
  rating. A tagged card is not part of the pool being measured.
- **D7 — normal rating 0 and 1 are never counted.** The unrated backlog and the
  cards rejected outright cannot skew the distributions of the cube. Rating `2`
  is the exception carved out of the original D7: cut, but only just, and
  therefore worth being able to find again — it feeds the page's **bench**
  tables.

One payload, two renderers. `StatsPayload` holds every number of the page; the
page reads it (live from `/api/stats`, or frozen) and `StatsMarkdown` prints it
as Markdown, section for section under the page's titles, with the page's cells
(`n (p%)`, a dash for zero) and both column views (mono + Multi, colour incl.
multi) one after the other. The files come out three ways, always as that pair:
the page's two downloads (`/api/report.html`, `/api/report.md`, from the
tagger's memory), the `report` command (which scans `Source\` and loads the
store itself, read-only) and the `analyze` command. The HTML is the page frozen
with the payload embedded: it opens in any browser, shows plain numbers instead
of links to the tagger, keeps the mono/identity toggle and prints to a readable
PDF. `report` writes `Cubo_Analysis.md` and `.html` in the current folder (`-o
<FILE>` is a base path whose extension is replaced); the downloads are named
`Cubo_Analysis_yyyy-MM-dd`. Each file opens with a title, a "Generated ..." line
(date and what pool and bench mean, no paths) and a note (`StatsDocument`).

`analyze <FILES>` makes the same pair for a card list instead of the cube
(`<list>_Analysis.md` and `.html` in the current folder): `StatsPayload.BuildForList`
counts every card of the list, whatever its rating or status, as the pool under
the list's name, and has no bench. Each card takes its rating, status, effects
and Reviewed from the store when it has an entry (as in the tagger); a card
without one carries the classifier's proposed effects. A `Name -- tag` line is
not counted (the analysis skips a tagged card, so a `make-list` list leaves its
Banned/Reference/Jolly/Heirloom sections out). The subtitle says how many cards are counted,
how many of them are in the store and, when there are any, how many tagged lines
were left out.

The bench tables count the rating-`2` non-land cards by effect and color, and
their creatures by cost and color, so the page that shows a hole in the
pool (a top-heavy curve, a color short on removal) also shows what is on hand
to fill it. They count toward no metric of the pool tables and are empty when
nothing is rated `2`. To act on it, raise the card to 3 in the tagger; the page
counts it in the pool at once.

`{Color}` names throughout come from `ColorCategoryClassifier.ViewFolderName`
(e.g. `1 White`, `2 Azorius`, `3 Esper`, `4 4-5 Colors`, `5 Colorless`) — the
numeric prefix keeps a plain name-sort grouping mono > guild > shard/wedge >
4-5 > colorless. The macro type (`MacroType`) is `Creature`, `Land`,
`OtherPermanent`, or `Spell` — Scryfall's type line collapsed to the coarse
bucket the cube cares about (see `Mtg/MacroTypeResolver.cs`).
