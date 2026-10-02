using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.FileSystemGlobbing;

namespace MultiClod.App.Git;

/// <summary>
/// Matches a repo's name (see <c>IRepositoryInspector.GetRepositoryNameAsync</c>) against
/// AppSettings.AggregateRepositoryPatterns - one "*"-wildcard pattern per entry (e.g. "agg-*"),
/// case-insensitive, any pattern matching is enough. Built on Microsoft.Extensions.FileSystemGlobbing
/// (the same engine behind dotnet publish/MSBuild's own Include globbing) purely for its
/// single-string Match overload - repo names never contain '/', so its path/directory semantics
/// never actually engage.
/// </summary>
internal static class AggregateRepositoryPatternMatcher
{
    public static bool Matches(string repositoryName, IReadOnlyList<string> patterns)
    {
        var nonBlankPatterns = patterns.Where(pattern => !string.IsNullOrWhiteSpace(pattern)).ToList();
        if (nonBlankPatterns.Count == 0)
        {
            return false;
        }

        var matcher = new Matcher();
        matcher.AddIncludePatterns(nonBlankPatterns);
        return matcher.Match(repositoryName).HasMatches;
    }
}
