using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;

using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Metadata;
using ScatoloneDownloader.Mtg;

using Spectre.Console;
using Spectre.Console.Cli;

namespace ScatoloneDownloader.Cli.Cube
{
    /// <summary>
    /// Local web tagger for card rating/status/effects. Serves a single-card,
    /// keyboard-driven page from an in-process <see cref="HttpListener"/> (no
    /// ASP.NET dependency), opens the browser, and autosaves each change to the
    /// git-tracked metadata directory's rating-tier files, keyed by
    /// <see cref="Card.OracleId"/> (see <see cref="CubeMetadataStore"/>). This
    /// tool is the authoring authority: rating/status/effects are loaded from
    /// there at startup. New cards reach the store through the <c>sync</c>
    /// command, which must not run while this tool is open.
    /// The page opens on the "to review" filter — see <see cref="Card.Reviewed"/>.
    /// </summary>
    internal sealed class TagCommand : AsyncCommand<TagCommand.Settings>
    {
        public sealed class Settings : MetadataSettings
        {
            internal override bool NeedsSource => true;

            [CommandOption("-p|--port")]
            [Description("Local port for the tagger web server. Default 8765.")]
            public int Port { get; set; } = 8765;

            [CommandOption("--host")]
            [Description(
                "Extra hostname the tagger also answers to, besides localhost — e.g. a Tailscale "
                + "MagicDNS name, so the page can be opened from a phone. Repeatable. Needs a "
                + "one-time `netsh http add urlacl` reservation, which the startup error prints.")]
            public string[] ExtraHosts { get; set; } = [];
        }

        // In-memory state shared between request handlers. Guarded by saveLock.
        private readonly object saveLock = new();
        private List<(Card Card, string Path)> matched = [];
        private string metadataDir = "metadata";
        private string masterDir = string.Empty;
        private string[] effectNames = [];

        private const string HtmlType = "text/html; charset=utf-8";
        private const string JsonType = "application/json; charset=utf-8";
        private const string ImagePath = "/img/";

        protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            if (!await LoadCardsAsync(settings))
            {
                return 0;
            }

            if (!EveryEffectHasAHotkey())
            {
                return 1;
            }

            PrintProgress();

            string[] prefixes;
            try
            {
                prefixes = BuildPrefixes(settings.Port, settings.ExtraHosts);
            }
            catch (ArgumentException ex)
            {
                AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                return 1;
            }

            using HttpListener listener = new();
            if (!TryStart(listener, prefixes))
            {
                return 1;
            }

            await ServeUntilEnterAsync(listener, prefixes, cancellationToken);
            return 0;
        }

        /// <summary>Fills the in-memory state from the library and the store. False when
        /// there is no card to tag.</summary>
        private async Task<bool> LoadCardsAsync(Settings settings)
        {
            masterDir = settings.ResolveSourceDirectory();
            metadataDir = settings.ResolveDirectory();

            List<(Card Card, string FilePath)>? scanned = await CardImageMatcher.ScanAndMatchAsync(masterDir);
            if (scanned is null)
            {
                return false;
            }

            matched = scanned;

            AnsiConsole.MarkupLine($"[green]Matched {matched.Count} cards.[/]");
            if (matched.Count == 0)
            {
                return false;
            }

            // Rating/status/effects are authored here and loaded straight from the
            // metadata directory's tier files, never from the image files.
            MetadataJsonSynchronizer.SyncFromJson(matched.Select(m => m.Card), CubeMetadataStore.Load(metadataDir));

            effectNames = EffectResolver.ToNames((CardEffect)~0).ToArray();
            return true;
        }

        /// <summary>
        /// Guards the effect-to-hotkey mapping: the page assigns EFFECT_KEYS[i] to
        /// effect i, so a new CardEffect beyond the available keys would get no hotkey
        /// and could only be toggled by mouse. Fails loudly at startup rather than
        /// shipping a silently un-keyable effect.
        /// </summary>
        private bool EveryEffectHasAHotkey()
        {
            if (effectNames.Length <= EffectHotkeys.Length)
            {
                return true;
            }

            AnsiConsole.MarkupLine(
                $"[red]Error: {effectNames.Length} effects but only {EffectHotkeys.Length} hotkeys in TagCommand.EffectHotkeys.[/]");
            AnsiConsole.MarkupLine(
                "[yellow]Add more keys to EffectHotkeys (avoid the page's own keys: 0-5, c, / and the characters already in EffectHotkeys).[/]");
            return false;
        }

        private void PrintProgress()
        {
            int tagged = matched.Count(m => m.Card.Effects != CardEffect.None);
            // The review queue is every card no human has confirmed: untagged AND
            // auto-tagged together, because classify writes effects only when it has
            // a suggestion, so a card it read and found nothing for stays effect-less.
            // The page's default filter inverts the same Reviewed flag.
            int pending = matched.Count(m => !m.Card.Reviewed);
            AnsiConsole.MarkupLine($"[cyan]Already tagged:[/] {tagged} / {matched.Count}");
            AnsiConsole.MarkupLine(
                $"[cyan]To review:[/] {pending} / {matched.Count} [grey](untagged + auto-tagged — the tagger's default filter)[/]");
        }

        private static bool TryStart(HttpListener listener, string[] prefixes)
        {
            foreach (string prefix in prefixes)
            {
                listener.Prefixes.Add(prefix);
            }

            try
            {
                listener.Start();
                return true;
            }
            catch (HttpListenerException ex)
            {
                AnsiConsole.MarkupLine($"[red]Could not start web server on {prefixes[0]}: {ex.Message}[/]");
                PrintStartAdvice(prefixes);
                return false;
            }
        }

        private static void PrintStartAdvice(string[] prefixes)
        {
            if (prefixes.Length == 1)
            {
                AnsiConsole.MarkupLine("[yellow]Try a different port with -p, e.g. `tag -p 8790`.[/]");
                return;
            }

            // A named host needs a one-time reservation — and so does localhost
            // once the port has one, because reserving any URL on a port revokes
            // the implicit grant that lets any user register
            // http://localhost:<port>/ there. Reserving only the named hosts
            // therefore BREAKS the prefix that already worked, which is why the
            // whole set is printed rather than just the new ones.
            AnsiConsole.MarkupLine(
                "[yellow]These prefixes need a one-time reservation. In an ADMIN terminal, ALL of them:[/]");
            foreach (string prefix in prefixes)
            {
                AnsiConsole.MarkupLine(
                    $"[grey]  netsh http add urlacl url={prefix} user={Environment.UserDomainName}\\{Environment.UserName}[/]");
            }
        }

        private async Task ServeUntilEnterAsync(HttpListener listener, string[] prefixes, CancellationToken cancellationToken)
        {
            Task serverLoop = Task.Run(() => ServeAsync(listener), cancellationToken);

            TryOpenBrowser(prefixes[0]);

            AnsiConsole.MarkupLine($"[green]Tagger running at[/] [underline]{prefixes[0]}[/]");
            foreach (string prefix in prefixes.Skip(1))
            {
                AnsiConsole.MarkupLine($"[green]Also answering to[/] [underline]{prefix}[/]");
            }

            AnsiConsole.MarkupLine($"[grey]Autosaving to {metadataDir}. Press ENTER here to stop.[/]");

            await Task.Run(() => Console.ReadLine());

            listener.Stop();
            await serverLoop;

            AnsiConsole.MarkupLine("[green]Tagger stopped.[/]");
        }

        private async Task ServeAsync(HttpListener listener)
        {
            while (listener.IsListening)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await listener.GetContextAsync();
                }
                catch
                {
                    break; // listener stopped
                }

                try
                {
                    Route(ctx);
                }
                catch (Exception ex)
                {
                    WriteText(ctx, 500, "text/plain", ex.Message);
                }
            }
        }

        private void Route(HttpListenerContext ctx)
        {
            string path = ctx.Request.Url?.AbsolutePath ?? "/";
            bool isPost = ctx.Request.HttpMethod == "POST";

            switch (path)
            {
                case "/":
                    WriteText(ctx, 200, HtmlType, GetPageHtml());
                    break;
                case "/stats":
                    WriteText(ctx, 200, HtmlType, GetStatsPageHtml());
                    break;
                case "/api/stats":
                    SendStats(ctx);
                    break;
                case "/api/report.html":
                    SendHtmlReport(ctx);
                    break;
                case "/api/report.md":
                    SendMarkdownReport(ctx);
                    break;
                case "/api/cards":
                    SendCards(ctx);
                    break;
                case "/api/save" when isPost:
                    WriteJson(ctx, ApplySave(ReadBody<SaveRequest>(ctx)));
                    break;
                case "/api/rate" when isPost:
                    WriteJson(ctx, ApplyRate(ReadBody<RateRequest>(ctx)));
                    break;
                case string when path.StartsWith(ImagePath, StringComparison.Ordinal):
                    SendImage(ctx, path[ImagePath.Length..]);
                    break;
                default:
                    WriteNotFound(ctx);
                    break;
            }
        }

        // Recomputed per request from the live cards: requests are served one
        // at a time, so no save can land halfway through the tally.
        private StatsPayload BuildStats() => StatsPayload.Build(matched.Select(m => m.Card));

        private void SendStats(HttpListenerContext ctx)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(BuildStats(), StatsPayload.JsonOptions);
            TryWrite(ctx, 200, JsonType, bytes);
        }

        /// <summary>The stats page frozen with its data, as a download. Its Markdown twin
        /// is <see cref="SendMarkdownReport"/>. In both, one clock reading names and dates
        /// the file.</summary>
        private void SendHtmlReport(HttpListenerContext ctx)
        {
            DateTime now = DateTime.Now;
            string body = StatsReport.RenderHtml(BuildStats(), StatsDocument.ForCube(now), now);

            AddDownloadName(ctx, StatsReport.FileStem(now) + ".html");
            WriteText(ctx, 200, HtmlType, body);
        }

        private void SendMarkdownReport(HttpListenerContext ctx)
        {
            DateTime now = DateTime.Now;
            string body = StatsMarkdown.Render(BuildStats(), StatsDocument.ForCube(now));

            AddDownloadName(ctx, StatsReport.FileStem(now) + ".md");
            WriteText(ctx, 200, "text/markdown; charset=utf-8", body);
        }

        private static void AddDownloadName(HttpListenerContext ctx, string fileName)
        {
            ctx.Response.AddHeader("Content-Disposition", $"attachment; filename=\"{fileName}\"");
        }

        private void SendCards(HttpListenerContext ctx)
        {
            // The glossary rides alongside the names, same order, so the
            // page can index it without knowing anything about the enum.
            WriteJson(ctx, new
            {
                effects = effectNames,
                glossary = EffectGlossary.DescribeAll(effectNames),
                // The card types in the order the type filter lists them.
                cardTypes = CardTypeResolver.All,
                cards = matched.Select((m, i) => PageCard(i, m.Card, m.Path)),
            });
        }

        /// <summary>One card as the page reads it.</summary>
        private object PageCard(int index, Card card, string filePath)
        {
            return new
            {
                index,
                name = card.Name,
                rating = card.Rating,
                status = card.Status.ToString(),
                effects = EffectResolver.ToNames(card.Effects),
                // The coarse type, for the page's type filter. Sent as the
                // enum NAME rather than its int so the page reads as the
                // ontology does and a reordered enum cannot silently
                // re-point the filter at a different bucket.
                macro = card.MacroType.ToString(),
                // Every card type on every face, for the finer type filter.
                types = CardTypeResolver.Resolve(card.TypeLine),
                // Colour and cost are sent as display names ("2 Azorius",
                // and the cost bucket), which the page filters on directly.
                color = ColorCategoryClassifier.NumberedName(card.ColorCategory),
                // The stats page's two colour views: the one-column split the
                // analyzer uses ("Multi" for every gold card) and the raw identity
                // letters ("BG", "" for colourless) for "any card with this colour".
                column = CardAnalyzer.EffectColumn(card.ColorCategory),
                identity = string.Concat(card.ColorIdentity),
                cost = CostBucket.Of(card.Cmc),
                // What the compare view prints next to the image. The oracle
                // text of a multi-face card is its faces' texts, one per line.
                cmc = card.Cmc,
                manaCost = card.ManaCost,
                typeLine = card.TypeLine,
                oracle = card.OracleText,
                turns = ReadingTurns(card),
                reviewed = card.Reviewed,
                folder = RelativeFolder(masterDir, filePath),
            };
        }

        private void SendImage(HttpListenerContext ctx, string index)
        {
            bool known = int.TryParse(index, out int i) && i >= 0 && i < matched.Count && File.Exists(matched[i].Path);
            if (!known)
            {
                WriteNotFound(ctx);
                return;
            }

            TryWrite(ctx, 200, "image/png", File.ReadAllBytes(matched[i].Path));
        }

        private static T? ReadBody<T>(HttpListenerContext ctx)
        {
            using StreamReader reader = new(ctx.Request.InputStream, ctx.Request.ContentEncoding);
            return JsonSerializer.Deserialize<T>(reader.ReadToEnd(), JsonOpts);
        }

        // Anything that would make a --host value something other than a bare name.
        // A scheme, port or path in there builds a prefix that parses but silently
        // never matches, which is the worst failure to debug: the tagger starts
        // clean and the phone still gets a 400.
        private static readonly SearchValues<char> InvalidHostChars = SearchValues.Create(['/', ':', '?', '#', '@', '\\', ' ', '\t']);

        /// <summary>
        /// The listener prefixes for this run: always localhost, plus one per
        /// <c>--host</c>. http.sys routes on the request's HOST HEADER, not on the
        /// socket the request arrived through, so a reverse proxy that forwards to
        /// localhost while preserving the original Host — which is exactly what
        /// <c>tailscale serve</c> does — is answered "400 Invalid Hostname" by the
        /// kernel, before the request ever reaches this code. Naming that host here
        /// is what lets it through.
        ///
        /// Only the NAME is matched: http.sys ignores the port inside the Host
        /// header and keys off the port the connection actually arrived on, so a
        /// proxy published on a DIFFERENT tailnet port still lands here and needs no
        /// prefix of its own. Both behaviours measured against http.sys, not assumed.
        ///
        /// localhost stays first and unconditional. Windows normally lets any user
        /// register it with no reservation, but that grant is PER PORT and is revoked
        /// the moment the port carries any explicit reservation — so reserving a
        /// --host silently breaks localhost on the same port unless it is reserved
        /// too. The startup error prints the whole set for exactly that reason.
        /// </summary>
        /// <exception cref="ArgumentException">A host carries a scheme, port, path or
        /// whitespace.</exception>
        internal static string[] BuildPrefixes(int port, IEnumerable<string>? extraHosts)
        {
            List<string> prefixes = [$"http://localhost:{port}/"];
            HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase) { "localhost" };

            foreach (string raw in extraHosts ?? [])
            {
                string host = raw.Trim();

                if (host.Length == 0)
                {
                    continue;
                }

                if (host.AsSpan().IndexOfAny(InvalidHostChars) >= 0)
                {
                    throw new ArgumentException(
                        $"--host '{raw}' must be a bare hostname — no scheme, port, path or spaces "
                        + "(e.g. --host cala.tail6de9de.ts.net).");
                }

                // A repeated --host, or one that just re-states localhost, is a
                // duplicate prefix, and HttpListener throws on those.
                if (seen.Add(host))
                {
                    prefixes.Add($"http://{host}:{port}/");
                }
            }

            return [.. prefixes];
        }

        /// <summary>The card's folder relative to the master library, with forward
        /// slashes ("2000/Invasion"), or "" for a file sitting in the root. This is
        /// what the page's folder filter groups on — the library's own
        /// folder layout on disk. Derived from the path rather than from the card,
        /// because the folder is a property of how the library is laid out on disk,
        /// not of the printing Scryfall matched.</summary>
        internal static string RelativeFolder(string masterDir, string filePath)
        {
            string? dir = Path.GetDirectoryName(filePath);

            if (string.IsNullOrEmpty(dir) || string.IsNullOrEmpty(masterDir))
            {
                return string.Empty;
            }

            string relative = Path.GetRelativePath(masterDir, dir);

            return relative == "." ? string.Empty : relative.Replace(Path.DirectorySeparatorChar, '/');
        }

        /// <summary>
        /// The orientations the page shows this card in, as clockwise turns in
        /// degrees: the first is how it opens, and clicking the card cycles
        /// through the rest. Only cards whose master is drawn sideways get more
        /// than one.
        /// <list type="bullet">
        /// <item><description>A double-faced master holds both faces turned 90°
        /// anticlockwise and stacked (<see cref="Imaging.CardImageComposer"/>),
        /// so a quarter turn clockwise stands them both up, front on the left.
        /// </description></item>
        /// <item><description>A Siege is the exception: the composer flips the
        /// whole master, so the battle face — itself printed sideways — already
        /// reads straight, and the back face needs the turn the other way.
        /// </description></item>
        /// <item><description>A split card's Scryfall image has both halves
        /// sideways the same way a double's faces are. Aftermath is left alone:
        /// its top half reads straight, and that is the half cast first.
        /// </description></item>
        /// </list>
        /// </summary>
        internal static int[] ReadingTurns(Card card)
        {
            if (card is DoubleFaceCard doubleFace)
            {
                return doubleFace.IsSiege ? [0, 270] : [90, 0];
            }

            if (card.Layout == "split" && !card.Keywords.Contains("Aftermath"))
            {
                return [90, 0];
            }

            return [0];
        }

        /// <summary>
        /// Handles one <c>POST /api/save</c>: persists rating, status and effects of one
        /// card at once (every keystroke autosaves — there is no separate "commit" action
        /// in the UI, so a browser crash never loses more than the single field just
        /// changed). Answers <c>ok: false</c> without writing when the request is
        /// malformed or the card has no <see cref="Card.OracleId"/> to key the entry by.
        /// </summary>
        private object ApplySave(SaveRequest? req)
        {
            if (req == null || req.Index < 0 || req.Index >= matched.Count)
            {
                return NotSaved;
            }

            Card card = matched[req.Index].Card;
            int rating = Math.Clamp(req.Rating, 0, 5);

            lock (saveLock)
            {
                bool saved = ApplyReview(card, metadataDir, rating, StatusResolver.Parse(req.Status), EffectResolver.Parse(req.Effects ?? []));
                return saved ? SavedState(card) : NotSaved;
            }
        }

        /// <summary>
        /// Saves a review of <paramref name="card"/>. A field the reviewer left as the
        /// tagger knew it takes the value on disk, which a script may have changed since;
        /// a field the reviewer changed wins. The card in memory follows only once the
        /// file is written, so a failed save can be tried again. The caller holds the
        /// save lock.
        /// </summary>
        internal static bool ApplyReview(Card card, string metadataDir, int rating, CardStatus status, CardEffect effects)
        {
            if (string.IsNullOrEmpty(card.OracleId))
            {
                return false;
            }

            CardMetadataEntry? onDisk = CubeMetadataStore.FindEntry(metadataDir, card.OracleId);
            CardMetadataEntry updated = EntryOf(card);
            updated.Rating = onDisk != null && rating == card.Rating ? onDisk.Rating : rating;
            updated.Status = onDisk != null && status == card.Status ? onDisk.Status : StatusResolver.ToName(status);
            updated.Effects = onDisk != null && effects == card.Effects ? onDisk.Effects : EffectResolver.ToNames(effects);
            // Saved means a human looked at it, unless the tags on disk are not the ones
            // the page was showing: those still have to be looked at.
            updated.ReviewedAt = updated.EffectFlags == effects ? DateTimeOffset.UtcNow : onDisk?.ReviewedAt;

            CubeMetadataStore.SaveEntry(metadataDir, card.OracleId, updated);
            Adopt(card, updated);
            LogReview(metadataDir, card.OracleId, onDisk, updated);
            return true;
        }

        private static void Adopt(Card card, CardMetadataEntry entry)
        {
            card.Rating = entry.Rating;
            card.Status = entry.StatusValue;
            card.Effects = entry.EffectFlags;
            card.Reviewed = entry.ReviewedAt != null;
        }

        private static readonly object NotSaved = new { ok = false };

        // The state that was saved, for the page to follow: it differs from what the page
        // sent when the file had changed under the tagger.
        private static object SavedState(Card card) => new
        {
            ok = true,
            rating = card.Rating,
            status = card.Status.ToString(),
            effects = EffectResolver.ToNames(card.Effects),
            reviewed = card.Reviewed,
        };

        // Records what the reviewer was shown against what they left. On a first
        // pass "before" is the classifier's proposal, and the entry just replaced
        // is the last place it could be read from. See ReviewLog for why this is a
        // side file.
        private static void LogReview(string metadataDir, string oracleId, CardMetadataEntry? existing, CardMetadataEntry updated)
        {
            List<string> before = existing?.Effects ?? [];

            ReviewLog.Append(metadataDir, new ReviewLog.Entry
            {
                At = updated.ReviewedAt ?? DateTimeOffset.UtcNow,
                OracleId = oracleId,
                Name = updated.Name,
                Before = before,
                After = updated.Effects,
                FirstReview = existing?.ReviewedAt == null,
                Changed = !before.OrderBy(e => e, StringComparer.Ordinal)
                    .SequenceEqual(updated.Effects.OrderBy(e => e, StringComparer.Ordinal), StringComparer.Ordinal),
            });
        }

        /// <summary>Wire shape of a <c>POST /api/save</c> body: the full evaluation
        /// state for one card (index into <see cref="matched"/>, rating, status
        /// name, effect names). The client always sends the complete state, never
        /// a delta, so <see cref="ApplySave"/> can just overwrite the entry.</summary>
        private sealed class SaveRequest
        {
            public int Index { get; set; }
            public int Rating { get; set; }
            public string? Status { get; set; }
            public string[]? Effects { get; set; }
        }

        /// <summary>
        /// Handles one <c>POST /api/rate</c> from the compare view: the rating and
        /// nothing else. Answers <c>ok: false</c> without writing when the request is
        /// malformed, the rating is missing or outside 0-5, or the card is unknown.
        /// </summary>
        private object ApplyRate(RateRequest? req)
        {
            if (req == null || req.Rating is not int rating || req.Index < 0 || req.Index >= matched.Count)
            {
                return NotSaved;
            }

            Card card = matched[req.Index].Card;

            lock (saveLock)
            {
                return ApplyRating(card, metadataDir, rating) ? SavedState(card) : NotSaved;
            }
        }

        /// <summary>
        /// Changes only the rating of <paramref name="card"/> and persists it through
        /// <see cref="CubeMetadataStore.SaveEntry"/>, which moves the entry to the tier
        /// file the new rating belongs in. Effects, status and <c>reviewedAt</c> stay as
        /// they are on disk: rating a card from the compare view is not a review. The
        /// caller holds the save lock.
        /// </summary>
        internal static bool ApplyRating(Card card, string metadataDir, int rating)
        {
            if (rating < 0 || rating > 5 || string.IsNullOrEmpty(card.OracleId))
            {
                return false;
            }

            CardMetadataEntry entry = CubeMetadataStore.FindEntry(metadataDir, card.OracleId) ?? EntryOf(card);
            int ratingBefore = entry.Rating;
            entry.Rating = rating;

            CubeMetadataStore.SaveEntry(metadataDir, card.OracleId, entry);
            Adopt(card, entry);
            LogRating(metadataDir, card.OracleId, entry, ratingBefore);
            return true;
        }

        private static CardMetadataEntry EntryOf(Card card)
        {
            return new CardMetadataEntry
            {
                Name = card.Name,
                Rating = card.Rating,
                ScryfallId = card.Id,
                Status = StatusResolver.ToName(card.Status),
                Effects = EffectResolver.ToNames(card.Effects),
            };
        }

        // A rating line is told apart by its kind. Its before/after hold the
        // unchanged effects, so a reader that only looks at tags sees no move.
        private static void LogRating(string metadataDir, string oracleId, CardMetadataEntry entry, int ratingBefore)
        {
            ReviewLog.Append(metadataDir, new ReviewLog.Entry
            {
                At = DateTimeOffset.UtcNow,
                OracleId = oracleId,
                Name = entry.Name,
                Before = entry.Effects,
                After = entry.Effects,
                Kind = ReviewLog.RatingKind,
                RatingBefore = ratingBefore,
                RatingAfter = entry.Rating,
            });
        }

        /// <summary>Wire shape of a <c>POST /api/rate</c> body: the card's index into
        /// <see cref="matched"/> (as in <see cref="SaveRequest"/>) and the new rating.
        /// The rating is nullable so a body without one is rejected, not read as 0.</summary>
        private sealed class RateRequest
        {
            public int Index { get; set; }
            public int? Rating { get; set; }
        }

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
        };

        private static void WriteJson(HttpListenerContext ctx, object payload)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOpts);

            // /api/cards carries every card's oracle text for the compare view, which
            // more than doubled it, and the phone reaches the tagger over Tailscale:
            // compress whenever the client accepts it.
            if (AcceptsGzip(ctx.Request.Headers["Accept-Encoding"]))
            {
                bytes = Gzip(bytes);
                ctx.Response.AddHeader("Content-Encoding", "gzip");
            }

            TryWrite(ctx, 200, JsonType, bytes);
        }

        /// <summary>Whether a request's <c>Accept-Encoding</c> lists gzip. Every
        /// browser sends it; a client that does not (curl without
        /// <c>--compressed</c>) gets plain JSON.</summary>
        internal static bool AcceptsGzip(string? acceptEncoding)
        {
            return acceptEncoding != null && acceptEncoding.Contains("gzip", StringComparison.OrdinalIgnoreCase);
        }

        private static byte[] Gzip(byte[] bytes)
        {
            using MemoryStream output = new();
            using (GZipStream gzip = new(output, CompressionLevel.Optimal))
            {
                gzip.Write(bytes);
            }

            return output.ToArray();
        }

        private static void WriteNotFound(HttpListenerContext ctx) => WriteText(ctx, 404, "text/plain", "not found");

        private static void WriteText(HttpListenerContext ctx, int status, string contentType, string text) =>
            TryWrite(ctx, status, contentType, Encoding.UTF8.GetBytes(text));

        private static void TryWrite(HttpListenerContext ctx, int status, string contentType, byte[] body)
        {
            try
            {
                ctx.Response.StatusCode = status;
                ctx.Response.ContentType = contentType;
                ctx.Response.ContentLength64 = body.Length;
                ctx.Response.OutputStream.Write(body, 0, body.Length);
            }
            catch
            {
                // client went away; nothing to do
            }
            finally
            {
                try { ctx.Response.OutputStream.Close(); } catch { }
            }
        }

        private static void TryOpenBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch
            {
                // headless / no default browser: user opens the URL manually
            }
        }

        // Effect hotkey string injected into the tagger page (TaggerPage.html's
        // "__EFFECT_KEYS__" placeholder). Kept here as the SINGLE source of truth
        // so the startup check above can guarantee there are at least as many keys
        // as effects — a new CardEffect with no key would otherwise silently get no
        // hotkey. Indexed by ENUM POSITION: the Nth character is the Nth member of
        // CardEffect, which is why adding a member in the middle would shift every
        // key after it. Append, don't insert.
        //
        // Keys are chosen initial-first, most common effect first, measured against
        // the real library: Discard, Filter, ManaFixing, Sacrifice, Ramp, Pacify,
        // Wipe and LandDestruction all get theirs. Eight is the CEILING, not a
        // compromise — the 34 effects share only 11 distinct initials, and c is
        // reserved for confirm. The status has no keys: it is set by a click. A
        // capital is the same letter with Shift, for the effect that goes with it.
        //
        // Where the initial is taken, the key is another letter from the name when
        // one is free (bUff, tOkens, cArdAdvantage, remoVal, protectIon, burn E,
        // regrowtH); the rest take leftover keys that spell nothing. The page's
        // filters and shuffle have no keys, so no letter is spent on them.
        // Cheat gets "7": every letter in its name is gone —
        // h, e and a are spent, c is reserved and t came free later — so it takes
        // a leftover, which is exactly what the paragraph above predicted would
        // happen to the next effect added. Draft gets "b", for the booster.
        internal const string EffectHotkeys = "ovy9wgrxdafkuiesz8mplqh-76.,jJStnb";

        // The tagger's single-page UI lives in the embedded resource
        // Cli/TaggerPage.html (so editors/linters see the HTML/JS). It is loaded and
        // key-substituted once, on the first "/" request.
        private static string? pageHtml;

        internal static string GetPageHtml()
        {
            if (pageHtml == null)
            {
                const string resourceName = "ScatoloneDownloader.Cli.TaggerPage.html";
                using Stream stream = typeof(TagCommand).Assembly.GetManifestResourceStream(resourceName)
                    ?? throw new InvalidOperationException($"Embedded tagger page '{resourceName}' not found.");
                using StreamReader reader = new(stream);
                pageHtml = reader.ReadToEnd().Replace("__EFFECT_KEYS__", EffectHotkeys);
            }

            return pageHtml;
        }

        // The live /stats page (Cli/StatsPage.html), loaded and cached like the tagger page.
        private static string? statsPageHtml;

        internal static string GetStatsPageHtml()
        {
            if (statsPageHtml == null)
            {
                const string resourceName = "ScatoloneDownloader.Cli.StatsPage.html";
                using Stream stream = typeof(TagCommand).Assembly.GetManifestResourceStream(resourceName)
                    ?? throw new InvalidOperationException($"Embedded stats page '{resourceName}' not found.");
                using StreamReader reader = new(stream);
                statsPageHtml = reader.ReadToEnd();
            }

            return statsPageHtml;
        }
    }
}
