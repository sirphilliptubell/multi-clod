using System.IO;
using MultiClod.App.Provisioning;

namespace MultiClod.App.Validation;

public enum SessionValidationProblem
{
    None,
    WorkingDirectoryMissing,
    ClaudeDataMissing,
}

internal static class SessionValidator
{
    public static SessionValidationProblem Validate(SessionNodeViewModel node)
    {
        // A Provisioning session's WorkingDirectory not existing yet is expected (git worktree add
        // hasn't run yet, or hasn't finished) - not the WorkingDirectoryMissing problem this would
        // otherwise report. See SessionProvisioningService, the only writer of this state.
        if (node.ProvisioningState == SessionProvisioningState.InProgress)
        {
            return SessionValidationProblem.None;
        }

        if (!Directory.Exists(node.WorkingDirectory))
        {
            return SessionValidationProblem.WorkingDirectoryMissing;
        }

        // Only meaningful once we've actually launched with --session-id at least once - a
        // never-started node has no claude-side data yet, and that's expected, not a problem.
        if (node.HasBeenStarted && !File.Exists(ClaudeProjectPath.GetSessionFilePath(node.WorkingDirectory, node.ClaudeSessionId)))
        {
            return SessionValidationProblem.ClaudeDataMissing;
        }

        return SessionValidationProblem.None;
    }
}
