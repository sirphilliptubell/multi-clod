using Microsoft.Win32;
using System.Diagnostics;
using System.Security;

namespace MultiClod.Git.Tortoise;

/// <summary>
/// Detects a local TortoiseGit install. Reads the registry key TortoiseGit itself writes on install
/// (<c>HKLM\SOFTWARE\TortoiseGit</c>) rather than probing well-known Program Files paths or enumerating
/// shell-extension CLSIDs - it's a single targeted read, present regardless of where the user chose to install,
/// and its <c>ProcPath</c> value is also exactly what's needed to launch <c>TortoiseGitProc.exe</c>.
/// </summary>
public interface ITortoiseGitLocator
{
    /// <summary>True when TortoiseGit has recorded a non-empty executable path.</summary>
    Task<bool> IsInstalledAsync(CancellationToken cancellationToken);

    /// <summary>The path of <c>TortoiseGitProc.exe</c> as TortoiseGit recorded it, or null when it is not installed or the key is unreadable.</summary>
    Task<string?> TryGetProcPathAsync(CancellationToken cancellationToken);
}

// Read via the 64-bit registry view explicitly (rather than the process's default view) since
// that's the hive TortoiseGit's installer writes to regardless of this app's own bitness.
internal sealed class TortoiseGitLocator : ITortoiseGitLocator
{
    private const string RegistryKeyPath = @"SOFTWARE\TortoiseGit";

    public async Task<bool> IsInstalledAsync(CancellationToken cancellationToken)
    {
        return await this.TryGetProcPathAsync(cancellationToken) is not null;
    }

    public Task<string?> TryGetProcPathAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var tortoiseGitKey = baseKey.OpenSubKey(RegistryKeyPath);
            var procPath = tortoiseGitKey?.GetValue("ProcPath") as string;
            return Task.FromResult(string.IsNullOrEmpty(procPath) ? null : procPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            return Task.FromResult<string?>(null);
        }
    }
}

/// <summary>Optional settings for <see cref="ITortoiseGitDiff"/>. None exist yet; present so a future flag does not change the signature.</summary>
public sealed class TortoiseGitDiffOptions
{
}

/// <summary>Opens TortoiseGit's diff viewer.</summary>
public interface ITortoiseGitDiff
{
    /// <summary>
    /// Opens TortoiseGitProc's diff view against <paramref name="path"/> (a repo root, submodule folder, or file) -
    /// it resolves the containing repository itself, so callers don't need to know which. Returns as soon as the
    /// viewer is launched, without waiting for it to close. A no-op when TortoiseGit isn't installed; callers are
    /// expected to have already gated the control that leads here on <see cref="ITortoiseGitLocator.IsInstalledAsync"/>.
    /// </summary>
    Task DiffAsync(string path, Action<TortoiseGitDiffOptions>? configure, CancellationToken cancellationToken);
}

internal sealed class TortoiseGitDiff(ITortoiseGitLocator locator, IShellLauncher launcher) : ITortoiseGitDiff
{
    public async Task DiffAsync(string path, Action<TortoiseGitDiffOptions>? configure, CancellationToken cancellationToken)
    {
        var options = new TortoiseGitDiffOptions();
        configure?.Invoke(options);

        var procPath = await locator.TryGetProcPathAsync(cancellationToken);
        if (procPath is null)
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();
        launcher.Launch(procPath, $"/command:diff /path:\"{path}\"");
    }
}

/// <summary>
/// Starts a process through the shell without waiting for it. A seam of its own because
/// <see cref="ICliRunner"/> captures output and waits for exit, which a shell-executed GUI does neither of.
/// </summary>
internal interface IShellLauncher
{
    void Launch(string fileName, string arguments);
}

internal sealed class ShellLauncher : IShellLauncher
{
    public void Launch(string fileName, string arguments)
    {
        Process.Start(new ProcessStartInfo(fileName, arguments) { UseShellExecute = true });
    }
}
