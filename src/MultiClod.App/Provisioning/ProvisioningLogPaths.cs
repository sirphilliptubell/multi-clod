using System.IO;
using MultiClod.App.Persistence;

namespace MultiClod.App.Provisioning;

/// <summary>
/// Where SessionProvisioningService writes a checkout's live git output - under
/// MultiClodDataDirectory.Root (~/.multi-clod), the same root sessions.json and debug-*.log
/// already use, not a system temp dir (see the spec this feature was designed from). Each call
/// mints a fresh, randomly-named file rather than keying off the session's own id, so a retry can
/// just create another one and drop the old file without needing to coordinate with whatever a
/// still-open ProvisioningLogWindow has the previous path locked for reading.
/// </summary>
internal static class ProvisioningLogPaths
{
    public static string CreateLogPath()
    {
        var directory = Path.Combine(MultiClodDataDirectory.Root, "provisioning-logs");
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, $"{Guid.NewGuid()}.log");
    }

    public static void TryDelete(string? logPath)
    {
        if (logPath is not { Length: > 0 })
        {
            return;
        }

        try
        {
            if (File.Exists(logPath))
            {
                File.Delete(logPath);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup - a locked file (e.g. a viewer window still has it open for
            // read) is left behind rather than failing the caller's own success/delete path.
        }
    }
}
