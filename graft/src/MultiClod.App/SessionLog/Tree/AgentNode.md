# src/MultiClod.App/SessionLog/Tree/AgentNode.cs

- AgentNode · class · L11-L60 — public sealed class AgentNode
- AgentNode · method · L15-L22 — public AgentNode(string agentId, string filePath, int depth, string? parentAgentId, string? spawnToolUseId)
- AgentId · variable · L24-L24 — public string AgentId { get; }
- FilePath · variable · L26-L26 — public string FilePath { get; }
- Depth · variable · L32-L32 — public int Depth { get; internal set; }
- ParentAgentId · variable · L34-L34 — public string? ParentAgentId { get; }
- SpawnToolUseId · variable · L38-L38 — public string? SpawnToolUseId { get; }
- IsOrphan · variable · L42-L42 — public bool IsOrphan { get; internal set; }
- Boxes · variable · L44-L44 — public List<BoxNode> Boxes { get; } = new();
- SpawnBox · variable · L48-L48 — public BoxNode? SpawnBox { get; internal set; }
- ReturnBox · variable · L53-L53 — public BoxNode? ReturnBox { get; internal set; }
- Column · variable · L55-L55 — public int Column { get; internal set; }
- FirstRow · variable · L57-L57 — public int FirstRow { get; internal set; }
- LastRow · variable · L59-L59 — public int LastRow { get; internal set; }
