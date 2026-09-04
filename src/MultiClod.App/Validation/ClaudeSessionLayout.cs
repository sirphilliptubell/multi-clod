using System.IO;

namespace MultiClod.App.Validation;

/// <summary>
/// The on-disk shape of one Claude Code session below its project directory: the Subagents
/// Directory (`&lt;sessionDirectory&gt;/subagents/`) and its `agent-*.jsonl` glob (see LEXICON.md).
/// Every consumer that needs to locate a session's subagent files was independently re-deriving
/// this same shape - this type gives them one place to read it from instead.
/// </summary>
internal readonly record struct ClaudeSessionLayout
{
    public const string SubagentGlob = "agent-*.jsonl";

    public string SessionDirectory { get; }

    public string SubagentsDirectory { get; }

    public ClaudeSessionLayout(string sessionDirectory)
    {
        this.SessionDirectory = sessionDirectory;
        this.SubagentsDirectory = Path.Combine(sessionDirectory, "subagents");
    }

    /// <summary>
    /// A Main Log's file name (without extension) is the session's id - ClaudeProjectPath.
    /// GetSessionFilePath names it that way - so the session directory can be read back from a
    /// main log path alone, without a caller needing to also carry the session id separately.
    /// </summary>
    public static ClaudeSessionLayout FromMainLogPath(string mainLogPath)
    {
        var projectDirectory = Path.GetDirectoryName(mainLogPath)!;
        var sessionId = Path.GetFileNameWithoutExtension(mainLogPath);
        return new ClaudeSessionLayout(Path.Combine(projectDirectory, sessionId));
    }

    public IEnumerable<string> EnumerateSubagentFiles() =>
        Directory.Exists(this.SubagentsDirectory)
            ? Directory.EnumerateFiles(this.SubagentsDirectory, SubagentGlob)
            : [];
}
