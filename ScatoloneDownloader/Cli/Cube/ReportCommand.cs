using System.ComponentModel;

using ScatoloneDownloader.Cube;
using ScatoloneDownloader.Metadata;
using ScatoloneDownloader.Mtg;

using Spectre.Console;
using Spectre.Console.Cli;

namespace ScatoloneDownloader.Cli.Cube
{
    /// <summary>
    /// Writes the cube statistics as two files with the same numbers, both read from
    /// one <see cref="StatsPayload"/>: the Markdown (<c>Cubo_Analysis.md</c>,
    /// <see cref="StatsMarkdown"/>) and a self-contained HTML
    /// (<c>Cubo_Analysis.html</c>), the tagger's <c>/stats</c> page frozen with its
    /// data (<see cref="StatsReport"/>). The
    /// cards are the ones the tagger shows: the master folder scanned and matched,
    /// then the store's rating/status/effects applied (see
    /// <see cref="Metadata.CubeMetadataStore"/>). Read-only toward the library and
    /// the store: it writes the two report files and deletes nothing.
    /// </summary>
    internal sealed class ReportCommand : AsyncCommand<ReportCommand.Settings>
    {
        public sealed class Settings : MetadataSettings
        {
            internal override bool NeedsSource => true;

            [CommandOption("-o|--output <FILE>")]
            [Description("Base path of the two files; the extension is replaced by .md and .html. Defaults to Cubo_Analysis in the current folder.")]
            public string? OutputFile { get; set; }
        }

        /// <summary>
        /// The two paths to write. A blank <paramref name="output"/> is
        /// <paramref name="defaultStem"/> (<c>Cubo_Analysis</c> unless the caller, like
        /// <c>analyze</c>, passes its own) in <paramref name="currentDirectory"/>; otherwise it is
        /// the full path with any extension replaced, so <c>x\stats</c>,
        /// <c>x\stats.md</c> and <c>x\stats.html</c> all give <c>x\stats.md</c> and
        /// <c>x\stats.html</c>.
        /// </summary>
        internal static (string Markdown, string Html) ResolveOutputs(
            string? output, string currentDirectory, string defaultStem = "Cubo_Analysis")
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                // Appended, not ChangeExtension: a list called "cube.v2" keeps its dot.
                return (Path.Combine(currentDirectory, defaultStem + ".md"), Path.Combine(currentDirectory, defaultStem + ".html"));
            }

            string basePath = Path.GetFullPath(output, currentDirectory);

            return (Path.ChangeExtension(basePath, ".md"), Path.ChangeExtension(basePath, ".html"));
        }

        protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            string masterDir = settings.ResolveSourceDirectory();
            string metadataDir = settings.ResolveDirectory();
            (string markdownPath, string htmlPath) = ResolveOutputs(settings.OutputFile, Directory.GetCurrentDirectory());

            AnsiConsole.MarkupLineInterpolated($"[cyan]Master folder:[/] {masterDir}");
            AnsiConsole.MarkupLineInterpolated($"[cyan]Metadata     :[/] {metadataDir}");

            // Tuples of (Scryfall card, absolute file path).
            List<(Card Card, string FilePath)>? matchedCards = await CardImageMatcher.ScanAndMatchAsync(masterDir);
            if (matchedCards is null)
            {
                return 0;
            }

            AnsiConsole.MarkupLine($"[green]Matched {matchedCards.Count} valid cards in the database.[/]");

            if (matchedCards.Count == 0) return 0;

            // The same load the tagger does, so both see the same cards.
            CubeMetadata metadata = CubeMetadataStore.Load(metadataDir);
            MetadataJsonSynchronizer.SyncFromJson(matchedCards.Select(m => m.Card), metadata);

            AnsiConsole.MarkupLine("[yellow]Generating the report...[/]");

            // Every matched card goes in: StatsPayload.Build keeps the active pool
            // (rating 3-5, no Banned/Reference/Jolly/Heirloom) for the distributions, so the
            // unrated backlog and excluded status cards cannot skew them, and the
            // bench (rating 2) apart.
            List<Card> cards = matchedCards.Select(m => m.Card).ToList();
            DateTime now = DateTime.Now;
            StatsPayload payload = StatsPayload.Build(cards);
            StatsDocument document = StatsDocument.ForCube(now);

            WriteStatsFiles(payload, document, now, markdownPath, htmlPath);

            return 0;
        }

        /// <summary>Writes the statistics as Markdown and HTML, creating their folders, and says where.</summary>
        internal static void WriteStatsFiles(
            StatsPayload payload, StatsDocument document, DateTime generatedAt, string markdownPath, string htmlPath)
        {
            foreach (string path in new[] { markdownPath, htmlPath })
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }

            File.WriteAllText(markdownPath, StatsMarkdown.Render(payload, document));
            File.WriteAllText(htmlPath, StatsReport.RenderHtml(payload, document, generatedAt));

            AnsiConsole.MarkupLineInterpolated($"[green]Markdown saved to: {markdownPath}[/]");
            AnsiConsole.MarkupLineInterpolated($"[green]HTML saved to    : {htmlPath}[/]");
        }
    }
}
