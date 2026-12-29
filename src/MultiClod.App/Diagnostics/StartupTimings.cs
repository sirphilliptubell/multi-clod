using System.Diagnostics;
using System.IO;
using MultiClod.App.Persistence;

namespace MultiClod.App.Diagnostics;

/// <summary>
/// Always-on (Release too) timing log for startup and background work, written to
/// <c>startup-timings.log</c> in the data directory. Unlike <see cref="DebugLog"/> this ships in
/// Release, because "the installed app is slow to open" is exactly the case that needs evidence.
/// Lines carry milliseconds since process start; the file is trimmed to its newest half once it
/// passes <see cref="MaxBytes"/>. Never throws.
/// </summary>
public static class StartupTimings
{
    private const long MaxBytes = 256 * 1024;
    private static readonly object WriteLock = new();
    private static bool checkedSize;

    /// <summary>Appends one timestamped line.</summary>
    public static void Log(string message)
    {
        try
        {
            var sinceStart = (long)(DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds;
            var line = $"[{DateTimeOffset.Now:HH:mm:ss.fff} +{sinceStart}ms] {message}{Environment.NewLine}";

            lock (WriteLock)
            {
                var path = Path.Combine(MultiClodDataDirectory.Root, "startup-timings.log");
                Directory.CreateDirectory(MultiClodDataDirectory.Root);
                TrimOncePerProcess(path);
                File.AppendAllText(path, line);
            }
        }
        catch (Exception)
        {
            // Diagnostics must never break the app.
        }
    }

    /// <summary>Logs how long <paramref name="body"/> took, even if it throws.</summary>
    public static T Measure<T>(string label, Func<T> body)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            return body();
        }
        finally
        {
            Log($"{label}: {timer.ElapsedMilliseconds} ms");
        }
    }

    /// <summary>Logs how long <paramref name="body"/> took, even if it throws.</summary>
    public static void Measure(string label, Action body) => Measure(label, () =>
    {
        body();
        return 0;
    });

    private static void TrimOncePerProcess(string path)
    {
        if (checkedSize)
        {
            return;
        }

        checkedSize = true;
        var info = new FileInfo(path);
        if (info.Exists && info.Length > MaxBytes)
        {
            var text = File.ReadAllText(path);
            File.WriteAllText(path, text[(text.Length / 2)..]);
        }
    }
}
