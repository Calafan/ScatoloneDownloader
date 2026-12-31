# ScatoloneDownloader

Command-line tool behind the **Scatolone**, our club's *Magic: The Gathering*
cube. It does two jobs:

- **Downloads card images** from [Scryfall](https://scryfall.com) into folders
  ready to print. A double-faced card is composed into a single image, both
  faces side by side.
- **Manages the cube**: a rating, a status and effect tags for every card, kept
  as JSON in the [ScatoloneQuintet](https://github.com/Calafan/ScatoloneQuintet)
  repository, with a web tagger to edit them, a classifier that proposes effect
  tags from the rules text, a live stats page to see the cube's balance, and
  the same statistics as files (Markdown and HTML) to share.

## Requirements

- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0): the runtime for
  the published executable, or the SDK to build from source.
- An internet connection. The tool keeps to Scryfall's rate limit (calls
  are spaced 500 ms apart, 2 a second) and retries on 429 and 5xx responses.

## Building

```powershell
# Run from source
dotnet run --project ScatoloneDownloader -- <command> [options]

# Run the tests
dotnet test

# Publish a single executable (framework-dependent, Windows x64)
dotnet publish -c Release -r win-x64
# -> ScatoloneDownloader/bin/Release/net10.0/win-x64/publish/ScatoloneDownloader.exe
```

The publish folder holds `ScatoloneDownloader.exe` (one file, with SkiaSharp's
native libraries inside) and `scatolone.json` beside it, the settings file with
the library root. It needs the .NET 10 runtime installed.

## Downloading images

```
ScatoloneDownloader <command> [arguments] [options]
```

| Command | What it downloads | Argument |
|---|---|---|
| `all` | Every card, one printing each (library rules), grouped by year and set | — |
| `set <SETS>` | Every valid printing of the given sets | one or more set codes (e.g. `neo dmu`) |
| `years <YEARS>` | Cards first released in the given years (1993–2050), library rules | one or more years |
| `files <FILES>` | Cards from hand-written lists. Copies from the library the images it already holds and downloads only the rest (`--root`) | one or more files |
| `lands` | **Every** basic land artwork, split by land type | — |
| `analyze <FILES>` | Writes the statistics of the lists **without** downloading images: `<list>_Analysis.md` and `<list>_Analysis.html` (the `/stats` page frozen, like `report`) in the current folder; `-o <FILE>` gives the base path of a single list. Every card of the list counts, whatever its rating or status in the cube, except the `Name -- tag` lines. Effects, ★ and Reviewed come from the cube's store (`-m` needs no library root; without it the metadata is `<root>\metadata`, `--root` as for `report`); a card the store does not know carries the classifier's proposed effects | one or more files |

### Common options

| Option | Effect |
|---|---|
| `-o, --output <DIR>` | Output root (default `./Output`) |
| `-c, --clear` | Empty the output folders before starting |
| `-r, --reprints` | Include reprints (left out by default; `all`, `set` and `years` only) |
| `-t, --tokens` | Include tokens (left out by default; `all`, `set` and `years` only) |
| `-l, --lands` | Include basic lands (left out by default) |
| `-p, --print-only` | Write the card list only, without downloading images |
| `--no-rules` | Ignore the library rules (`all` and `years` only) |
| `-h, --help` | Help, also per command (e.g. `years --help`) |

Library rules: `all` and `years` reproduce the hand-curated library by default.
They use the Default Cards bulk and download one printing per card, the earliest
plain one (non-promo set, no promo treatment). A card with no such printing
takes a plain-looking printing from any set, even one Scryfall flags a reprint
or a masters set (Commander Masters, Universes Within, The List), as long as it
is legal somewhere; a card that exists only as a variant takes its earliest
variant. When the printing chosen exists only in foil, whose scan is dull, a
sharp nonfoil printing with the same artwork and frame takes its place, from any
set (Kynaios and Tiro of Meletis from The List). Funny and Vanguard sets,
planes, Alchemy cards, and cards legal in no format are left out, except
dungeons and token-type cards. Without `--tokens` creature tokens stay out and
only a few tokens come in: the reminders listed in `LibrarySelector.KeptTokens`
(The Monarch, Day // Night, City's Blessing, The Ring, Start Your Engines!,
Radiation), every predefined token, recognised because it is named after its own
subtype (Treasure, Clue, Food; not Vehicle), dungeons, Role tokens and every
planeswalker token (Jace, Reality Fracture).
Cards of a set not yet released are left out until it is. The pick
is global, so a card first printed in 2010 and reprinted in 2024 appears in the
2010 download only. `--no-rules` restores the previous behaviour (every valid
printing). `all` and `years` always write under the output root; to bring the
library itself up to the rules use `sync`. `set` downloads every valid printing
of the set and, for a card with no valid printing there, its variant.

Command-specific options:

- `all` — `-e, --exclude <FILE>` leaves out the cards listed in the file.
- `files` — `--root <DIR>` names the library root (default: `"root"` in
  `scatolone.json` beside the executable). A non-basic-land card whose image
  `<root>\Source` already holds is **copied** to `Output/Lists/<list>/<tag>/`
  (a re-run overwrites, it never numbers a duplicate); every other card is
  downloaded as before. The copy carries the library's printing, the image rated
  in the tagger, not the canonical-artwork printing the name index would pick.
  Cards that are missing from `Source` but that `sync` would bring are listed at
  the end. Without a usable root the command says so and downloads every card.
  `-p/--print-only` copies and downloads nothing.
- `lands` — takes only `-o/--output`, `-c/--clear` and `-p/--print-only`. The
  reprint, token and land filters do not apply: it downloads every basic land
  artwork printed on paper, one image each, in English when that printing
  exists and otherwise in another language (the Godzilla lands), except the playtest
  cards legal in no format (Barry's Land). A reversible basic land, with a
  different art on each side, is two images.

### Examples

```powershell
# Cards from 2026
ScatoloneDownloader years 2026

# Several years, onto an external disk
ScatoloneDownloader years 2024 2025 2026 --output D:\Scryfall

# Two sets, emptying the destination first
ScatoloneDownloader set neo dmu --clear

# Cards from 2026, basic lands included
ScatoloneDownloader years 2026 --lands

# From a hand-written list, basic lands included
ScatoloneDownloader files deck.txt --lands

# Every basic land ever printed, split by type
ScatoloneDownloader lands

# Statistics of a list only, no download: deck_Analysis.md and deck_Analysis.html
ScatoloneDownloader analyze deck.txt
```

### Output layout

Everything goes under the chosen root (`./Output` by default):

```
<root>/
├─ All/        <year>/<set>/<card>.png
├─ Sets/       <set>/<card>.png
├─ Years/      <year>/<set>/<card>.png
├─ Lists/      <list name>/<tag>/<card>.png
└─ BasicLands/ <type>/<card>.png        (lands command: Plains/, Island/, …)
```

### List files (`files` / `analyze`)

A text file, one card per line. The optional tag after `--` names the
sub-folder the image goes into:

```
Sol Ring -- artifacts
Lightning Bolt -- red
Counterspell
-- a comment (lines starting with -- are ignored)
```

- `Name -- tag` puts the image in `Lists/<list>/<tag>/`.
- A bare `Name` puts it straight in `Lists/<list>/`.
- A double-faced card, an adventure or a flip card can be written by its front
  alone (`Brazen Borrower`, the way CubeCobra exports it) or by its full Scryfall
  name (`Brazen Borrower // Petty Theft`).
- A card listed twice is taken once.
- The names not found are printed after the list is read
  (`list.txt: not found (1): Lightning Boltt`).
- Basic lands are handled apart and included only with `--lands`.

## Managing the cube

Every evaluation lives in a `metadata/` folder tracked by git, which is the
source of truth: git plus Scryfall is enough to rebuild everything, images
included. The folder is split by rating so the file edited day to day stays
small even with 30k+ cards:

| File | Rating | Contents |
|---|---|---|
| `pool.json` | 3–5 | the cube |
| `bench.json` | 2 | cut, but only just (the bench) |
| `fringe.json` | 1 | evaluated and cut |
| `unrated.json` | 0 | the rest of the library, not yet evaluated |

The rating scale, the statuses (Banned, Reference, Jolly, Heirloom), the entry schema and the
full effect ontology are described in the
[ScatoloneQuintet README](https://github.com/Calafan/ScatoloneQuintet#readme).
The technical reference — tier files, save behaviour, recovery, the stats page
and the report files — is [`docs/cube-metadata.md`](docs/cube-metadata.md).

| Command | What it does | Example |
|---|---|---|
| `tag` | Starts the local web tagger (keyboard-driven) to set rating, status and effects; every change is saved to `metadata/` at once. It opens on the review queue (untagged cards plus classifier proposals not yet confirmed), shuffled. Filters, picked in the left rail, combine by review state, rating (pool 3–5 / fringe 1–2 / unrated / exact stars), status, colour, type, effect, cost and folder (year, then set); `/` opens the card list with a name search. The effect filter is multi-select (all of the ticked effects, or any of them) and the scope is kept in the page address. `/stats` shows the pool's global distribution, its colour categories and mana-value tables, the cube's effects by colour, answers against targets, the bench and the creature profile (creatures by cost and by colour), computed live from the tagger's memory, and every count there opens the tagger on exactly those cards. Two links at the top of the page, `Download .html` and `Download .md`, hand over the same statistics as files to show other people (see `report`). Each effect button carries the tag's **definition** as a tooltip (and as a fixed line above the list on a phone). `-p, --port` sets the port (default 8765); `--host` adds a host name to answer to besides localhost, e.g. a Tailscale name | `ScatoloneDownloader tag` |
| `classify` | Proposes effect tags from each card's Scryfall rules text. Proposals only: it writes `effects` but never `reviewedAt`, and never touches a reviewed card. `--overwrite` re-proposes over unreviewed entries, `--dry-run` reports without writing. `classify.cmd` builds Release first and passes its arguments through | `ScatoloneDownloader classify --overwrite` |
| `audit` | Lists **reviewed** cards that say the same thing but were tagged differently — the slips repetitive tagging produces. Read-only. `--since` limits the report to recent sittings, `--limit` the number of groups | `ScatoloneDownloader audit --since 2026-09-12` |
| `report` | Writes the cube statistics as two files with the same sections and numbers, both rendered from one payload: `Cubo_Analysis.md` (the Markdown, section for section what `/stats` shows) and `Cubo_Analysis.html` (the `/stats` page frozen with its data, to open in any browser; counts are plain numbers, no tagger needed). They go in the current folder; `-o <FILE>` gives a base path whose extension is replaced by `.md` and `.html`. Same cards as the tagger; read-only toward `Source\` and `metadata/` | `ScatoloneDownloader report -o .\out\cube` |
| `sync` | Brings the library up to the library rules in one go: downloads the cards the rules select and `Source\` lacks (one Scryfall bulk download, reused by every step), registers them in `metadata/` as unrated entries and proposes their effects (never `reviewedAt`), and restamps the `scryfallId` of an existing entry whose card the rules now pick in another printing (nothing else of an existing entry). Files no rule selects and store entries with no image are only **listed** — it never deletes or moves a file or removes an entry. `--dry-run` shows the plan and downloads and writes nothing. Don't run it while `tag` is open | `ScatoloneDownloader sync --dry-run` |
| `make-list` | Writes, offline, a download list for `files` with the pool (rating 3–5), plus Jolly and Heirloom at any rating. Cards with a status go in `-- Banned` / `-- Reference` / `-- Jolly` / `-- Heirloom` sections, so `files` sorts them into sub-folders | `ScatoloneDownloader make-list -o pool.txt` |
| `restore --images <DIR>` | Recovery: rebuilds the library in the `<year>\<set>\<Name>.png` layout from every file in `metadata/` plus Scryfall's bulk data | `ScatoloneDownloader restore --images .\Source` |

All of them work against one **library root** holding `Source\` (the images,
`<year>\<set>\<Name>.png`) and `metadata\` (the store).
The root is `"root"` in [`scatolone.json`](ScatoloneDownloader/scatolone.json),
which is copied next to the executable, or `--root <DIR>` for one run; with
neither, the command stops and says where to set it. `tag`,
`report` and `sync` take no folder argument: their library is `<root>\Source`.
`-m, --metadata <DIR>` overrides only the metadata folder (default
`<root>\metadata`), and `classify`, `audit`, `make-list` and `restore` need no
root at all when it is given. `restore --images <DIR>` stays explicit, since it
writes images. Every command prints the paths it resolved at start-up.

### Starting the tagger: `tagger.cmd`

`tagger.cmd` builds the Release executable and then starts the tagger so that
both this PC and a phone on the same Tailscale network can reach it. The build
comes first on purpose: `classify` run from an old build writes that build's
rules over every unreviewed proposal. The library comes from `scatolone.json`; edit the host names at the top
of the file if the network changes; the tagger's start-up error
prints the `netsh http add urlacl` reservations a new host name needs.

### Running the classifier: `classify.cmd`

`classify.cmd` builds the Release executable and then runs `classify` with
every argument you give it (`classify.cmd --dry-run`, `classify.cmd --overwrite`).
Unlike `tagger.cmd` it refuses to run from a failed build or without `dotnet`:
it says so, prints the build log path and exits with an error, because a
`classify` from a stale build is exactly what rewrote every unreviewed proposal
on 2026-09-24. It does not pause; it is meant for a terminal.

### The effect classifier

`classify` reads the rules text and proposes tags from the 34-effect ontology in
[`Mtg/CardEffect.cs`](ScatoloneDownloader/Mtg/CardEffect.cs). The rulings are in
[`docs/ontology/`](docs/ontology), one file per member: every boundary as it
stands today, with the date of its latest decision.
The one-line definitions
shown as tooltips in the tagger are in
[`Mtg/EffectGlossary.cs`](ScatoloneDownloader/Mtg/EffectGlossary.cs), and the
rules themselves in [`Cube/Effects/`](ScatoloneDownloader/Cube/Effects).

It is rule-based and only proposes: a person confirms every card in the tagger,
and those reviewed cards are the ground truth each rule is measured against.
How a ruling is measured and applied is written up in the Claude Code skill
[`.claude/skills/ontology-pass`](.claude/skills/ontology-pass/SKILL.md).

## Notes

- Images come from Scryfall at print size; the faces of a double-faced card are
  placed side by side in one image.
- Downloads are sequential and paced to Scryfall's rate limit; each run ends by
  printing the throughput (total cards, ms per card, cards per second).
- Card data comes from Scryfall's API and bulk data. Please respect Scryfall's
  [terms of use](https://scryfall.com/docs/api). *Magic: The Gathering* is a
  trademark of Wizards of the Coast; this is an unofficial fan project.
