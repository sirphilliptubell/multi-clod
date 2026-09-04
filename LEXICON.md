# multi-clod Lexicon

Domain vocabulary for how a Claude Code session is laid out on disk and watched for changes.

## Language

**Main Log**: a session's own transcript file, `<sessionId>.jsonl`, directly under its encoded project directory (see `ClaudeProjectPath`).
_Avoid_: transcript (too broad - also covers Subagent Transcripts), main file.

**Subagents Directory**: the `subagents` folder sibling to a session's Main Log, holding every Subagent Transcript spawned during that session. Modeled by `ClaudeSessionLayout`.
_Avoid_: subagent folder, agents dir.

**Subagent Transcript**: one spawned subagent's own transcript file, `agent-<agentId>.jsonl`, inside a session's Subagents Directory.
_Avoid_: agent file, agent log.
