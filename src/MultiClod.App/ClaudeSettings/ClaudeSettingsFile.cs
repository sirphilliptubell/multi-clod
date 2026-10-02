using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using MultiClod.App.ClaudeSettings.Json;
using MultiClod.App.Context;

namespace MultiClod.App.ClaudeSettings;

/// <summary>The settings file could not be read or written (locked, read-only, missing permissions, ...).</summary>
internal sealed class SettingsIoException : Exception
{
    public SettingsIoException(string message, Exception inner)
        : base(message, inner)
    {
    }
}

/// <summary>
/// The user-level Claude Code <c>settings.json</c> (in <see cref="ClaudeConfigDirectory.Root"/>, so
/// <c>CLAUDE_CONFIG_DIR</c> is honored). Claude Code itself and the user both write this file, so
/// every edit re-reads it fresh, changes one thing through <see cref="JsonKeyPathEditor"/>, and writes
/// only when something actually changed. Nothing is cached between calls.
/// </summary>
internal sealed class ClaudeSettingsFile
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    public ClaudeSettingsFile(string? path = null)
    {
        this.Path = path ?? System.IO.Path.Combine(ClaudeConfigDirectory.Root, "settings.json");
    }

    public string Path { get; }

    /// <summary>Reads the file's text; a missing file is empty text (an empty document).</summary>
    /// <exception cref="SettingsIoException">The file exists but could not be read.</exception>
    public string ReadText()
    {
        try
        {
            return File.Exists(this.Path) ? File.ReadAllText(this.Path) : string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SettingsIoException($"Could not read '{this.Path}': {ex.Message}", ex);
        }
    }

    /// <summary>Reads and parses the file as a JSON object document.</summary>
    /// <exception cref="SettingsIoException">The file could not be read.</exception>
    /// <exception cref="SettingsFormatException">The file is not a JSON object.</exception>
    public JsonObject ReadDocument()
    {
        try
        {
            return JsonKeyPathEditor.Parse(this.ReadText());
        }
        catch (SettingsFormatException ex)
        {
            throw new SettingsFormatException($"'{this.Path}': {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Reads the file, applies <paramref name="edit"/>, and writes the result atomically if
    /// <paramref name="edit"/> returned true. The file (and its folder) is created only by an edit
    /// that changes something; an unparsable file is never written to.
    /// </summary>
    /// <returns>Whether the file was written.</returns>
    /// <exception cref="SettingsFormatException">The file is not editable (see <see cref="ReadDocument"/>), or <paramref name="edit"/> found an unexpected shape.</exception>
    /// <exception cref="SettingsConflictException"><paramref name="edit"/> detected the file changed since the caller read it.</exception>
    /// <exception cref="SettingsIoException">The file could not be read or written.</exception>
    public bool Edit(Func<JsonObject, bool> edit)
    {
        var root = this.ReadDocument();
        if (!edit(root))
        {
            return false;
        }

        this.WriteAtomically(JsonKeyPathEditor.Serialize(root));
        return true;
    }

    // Temp file + replace in the same folder, so a crash or full disk can never leave a truncated
    // settings.json behind. A one-time retry covers another process (often Claude Code itself)
    // briefly holding the file open.
    private void WriteAtomically(string text)
    {
        // A settings.json symlinked from a dotfiles repo must stay a symlink, so write to its target
        // rather than letting the replace swap the link for a regular file.
        var target = ResolveLinkTarget(this.Path);

        try
        {
            this.WriteOnce(target, text);
        }
        catch (IOException)
        {
            Thread.Sleep(100);
            try
            {
                this.WriteOnce(target, text);
            }
            catch (IOException ex)
            {
                throw new SettingsIoException($"Could not save '{this.Path}': {ex.Message}", ex);
            }
        }
    }

    private void WriteOnce(string target, string text)
    {
        var temp = $"{target}.{Guid.NewGuid():N}.tmp";
        try
        {
            var directory = System.IO.Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(temp, text, Utf8NoBom);
            if (File.Exists(target))
            {
                File.Replace(temp, target, destinationBackupFileName: null);
            }
            else
            {
                File.Move(temp, target);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TryDelete(temp);
            if (ex is IOException)
            {
                // Let the caller's retry see the original IOException.
                throw;
            }

            throw new SettingsIoException($"Could not save '{this.Path}': {ex.Message}", ex);
        }
    }

    private static string ResolveLinkTarget(string path)
    {
        try
        {
            var info = new FileInfo(path);
            return info.Exists && info.ResolveLinkTarget(returnFinalTarget: true) is { } resolved
                ? resolved.FullName
                : path;
        }
        catch (IOException)
        {
            return path;
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best-effort cleanup of our own temp file; the original error is what matters.
        }
    }
}
