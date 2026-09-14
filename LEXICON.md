# multi-clod Lexicon

Domain vocabulary for how a Claude Code session is laid out on disk and watched for changes.

## Language

**Main Log**: a session's own transcript file, `<sessionId>.jsonl`, directly under its encoded project directory (see `ClaudeProjectPath`).
_Avoid_: transcript (too broad - also covers Subagent Transcripts), main file.

**Subagents Directory**: the `subagents` folder sibling to a session's Main Log, holding every Subagent Transcript spawned during that session. Modeled by `ClaudeSessionLayout`.
_Avoid_: subagent folder, agents dir.

**Subagent Transcript**: one spawned subagent's own transcript file, `agent-<agentId>.jsonl`, inside a session's Subagents Directory.
_Avoid_: agent file, agent log.

**Aggregate Repository**: A git repo that coordinates changes across 2+ (configurable) submodules registered directly in its own `.gitmodules`, whose name - from its `origin` remote, or the local folder name if there's no `origin` - matches a user-configured pattern (e.g. `agg-*`). Only meaningful to `WorktreeRemovalModel`'s delete-worktree safety check: a matching worktree's own uncommitted submodule-pointer bumps are forgiven; every other dirty/unpushed check (the repo itself, and every submodule, recursively) still applies.
_Avoid_: superproject (git's own broader term for any repo with submodules at all - every Aggregate Repository is one, but not every repo with submodules is an Aggregate Repository).
