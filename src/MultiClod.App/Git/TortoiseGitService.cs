using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace MultiClod.App.Git;

/// <summary>
/// Detects a local TortoiseGit install and launches its diff viewer. Reads the registry key
/// TortoiseGit itself writes on install (HKLM\SOFTWARE\TortoiseGit) rather than probing well-known
/// Program Files paths or enumerating shell-extension CLSIDs - it's a single targeted read,
/// present regardless of where the user chose to install, and its ProcPath value is also exactly
/// what's needed to launch TortoiseGitProc.exe. Read via the 64-bit registry view explicitly
/// (rather than the process's default view) since that's the hive TortoiseGit's installer writes
/// to regardless of this app's own bitness.
/// </summary>
internal sealed class TortoiseGitService
{
    private const string RegistryKeyPath = @"SOFTWARE\TortoiseGit";

    public bool IsInstalled() => this.TryGetProcPath(out _);

    /// <summary>
    /// Opens TortoiseGitProc's diff view against <paramref name="path"/> (a repo root, submodule
    /// folder, or file) - it resolves the containing repository itself, so callers don't need to
    /// know which. No-op if TortoiseGit isn't installed; callers are expected to have already
    /// gated the button that leads here on <see cref="IsInstalled"/>.
    /// </summary>
    public void OpenDiff(string path)
    {
        if (!this.TryGetProcPath(out var procPath))
        {
            return;
        }

        Process.Start(new ProcessStartInfo(procPath, $"/command:diff /path:\"{path}\"") { UseShellExecute = true });
    }

    private bool TryGetProcPath(out string procPath)
    {
        try
        {
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var tortoiseGitKey = baseKey.OpenSubKey(RegistryKeyPath);
            procPath = tortoiseGitKey?.GetValue("ProcPath") as string ?? string.Empty;
            return procPath.Length > 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            procPath = string.Empty;
            return false;
        }
    }
}
