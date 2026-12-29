using System.IO;
using MultiClod.Shared;

namespace MultiClod.App.Persistence;

/// <summary>
/// The app's single dotfile-style data root, ~/.multi-clod - deliberately not %LOCALAPPDATA%,
/// to match ~/.claude itself. Shared by <see cref="SessionStore"/> (sessions.json) and the
/// "from here" feature (from-here-tool/, from-here-config.json) so both agree on one location
/// without either hardcoding it.
///
/// Debug and Release resolve to separate roots by default (~/.multi-clod-debug vs ~/.multi-clod,
/// see FromHereProtocol.DataDirectoryName), so neither touches the other's data. Setting
/// MULTICLOD_DATA_DIR points a one-off instance at a scratch directory instead, for a manual test
/// harness that needs a guaranteed-fresh root, without changing default behavior for anyone who
/// hasn't set it.
/// </summary>
public static class MultiClodDataDirectory
{
    public static string Root { get; } = Environment.GetEnvironmentVariable("MULTICLOD_DATA_DIR") is { Length: > 0 } overridePath
        ? overridePath
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), FromHereProtocol.DataDirectoryName);
}
