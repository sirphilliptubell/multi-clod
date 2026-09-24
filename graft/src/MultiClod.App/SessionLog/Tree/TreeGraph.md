# src/MultiClod.App/SessionLog/Tree/TreeGraph.cs

- TreeSize · class · L7-L7 — public readonly record struct TreeSize(double Width, double Height);
- TreePoint · class · L12-L12 — public readonly record struct TreePoint(double X, double Y);
- TreeConnectorKind · enum · L14-L18 — public enum TreeConnectorKind
- TreeConnector · class · L27-L27 — public sealed record TreeConnector(TreeConnectorKind Kind, IReadOnlyList<TreePoint> Points, string ColorHex);
- TreeGraph · class · L35-L55 — public sealed class TreeGraph
- TreeGraph · method · L37-L44 — public TreeGraph(AgentNode mainSession, IReadOnlyList<AgentNode> agents, IReadOnlyList<BoxNode> boxes, IReadOnlyList<TreeConnector> connectors, TreeSize pixelExtent)
- MainSession · variable · L46-L46 — public AgentNode MainSession { get; }
- Agents · variable · L48-L48 — public IReadOnlyList<AgentNode> Agents { get; }
- Boxes · variable · L50-L50 — public IReadOnlyList<BoxNode> Boxes { get; }
- Connectors · variable · L52-L52 — public IReadOnlyList<TreeConnector> Connectors { get; }
- PixelExtent · variable · L54-L54 — public TreeSize PixelExtent { get; }
