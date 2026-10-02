using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MultiClod.App.OutputStyles;
using MultiClod.App.Skills;
using MultiClod.Git.Operations;

namespace MultiClod.App.SessionScope;

/// <summary>
/// Whether the session-scoped sub-panel has anything to show for a given working directory -
/// drives both the grey-out state of its three icons and whether the panel auto-collapses/expands
/// when the foreground tab switches. Computed fresh on every foreground-tab change rather than
/// cached: it's a handful of cheap filesystem checks plus one `git rev-parse` for the repo root.
/// <see cref="RepoRoot"/> carries that resolved root (null when the directory isn't in a repo) so
/// callers that also need it - the session's CLAUDE.md/skills/output-styles lists, and the
/// right-click "Add new" menus - don't have to ask git a second time.
/// </summary>
internal readonly record struct SessionPanelAvailability(bool HasMemories, bool HasContextSkills, bool HasOutputStyles, string? RepoRoot = null)
{
    public static async Task<SessionPanelAvailability> ComputeAsync(IRepositoryInspector repository, string workingDirectory, CancellationToken cancellationToken = default)
    {
        var hasMemories = HasAnyMemoryFile(SessionScopedPaths.GetMemoryDirectory(workingDirectory));
        var repoRoot = await repository.TryGetRepoRootAsync(workingDirectory, cancellationToken);
        var hasContextSkills = repoRoot is not null && HasContextOrSkills(repoRoot);
        var hasOutputStyles = repoRoot is not null && HasAnyOutputStyle(repoRoot);
        return new SessionPanelAvailability(hasMemories, hasContextSkills, hasOutputStyles, repoRoot);
    }

    // Split out from ComputeAsync so tests can exercise the actual filesystem logic against a scratch
    // directory directly, without needing a real git repo or mutating CLAUDE_CONFIG_DIR (which
    // ClaudeConfigDirectory.Root - and therefore SessionScopedPaths.GetMemoryDirectory - can't
    // observe reliably anyway, since Root is a static field evaluated only once per process).
    internal static bool HasAnyMemoryFile(string memoryDirectory) =>
        Directory.Exists(memoryDirectory) && Directory.EnumerateFiles(memoryDirectory, "*.md").Any();

    internal static bool HasContextOrSkills(string repoRoot) =>
        File.Exists(Path.Combine(repoRoot, "CLAUDE.md")) || HasAnySkill(repoRoot);

    private static bool HasAnySkill(string repoRoot)
    {
        var skillsRoot = Path.Combine(repoRoot, ".claude", "skills");
        return Directory.Exists(skillsRoot)
            && Directory.EnumerateDirectories(skillsRoot).Any(dir => File.Exists(Path.Combine(dir, SkillDiscoveryService.SkillFileName)));
    }

    internal static bool HasAnyOutputStyle(string repoRoot)
    {
        var outputStylesRoot = Path.Combine(repoRoot, ".claude", "output-styles");
        return Directory.Exists(outputStylesRoot)
            && Directory.EnumerateFiles(outputStylesRoot, "*" + OutputStyleDiscoveryService.OutputStyleFileExtension).Any();
    }
}
