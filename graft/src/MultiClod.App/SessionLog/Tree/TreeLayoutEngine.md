# src/MultiClod.App/SessionLog/Tree/TreeLayoutEngine.cs

- TreeLayoutEngine · class · L8-L217 — internal static class TreeLayoutEngine
- Metrics · class · L10-L10 — public sealed record Metrics(double BoxWidth, double BoxHeight, double HorizontalGap, double VerticalGap, double Padding, double ConnectorGap);
- Layout · method · L17-L56 — public static TreeGraph Layout(IReadOnlyList<AgentNode> agents, Metrics metrics)
- LayoutAgentRows · method · L62-L107 — private static int LayoutAgentRows(AgentNode agent, int startRow, Dictionary<string, AgentNode> childByToolUseId, Dictionary<AgentNode, int> childTailRow)
- AssignColumns · method · L113-L153 — private static void AssignColumns(IReadOnlyList<AgentNode> agents)
- BuildConnectors · method · L159-L216 — private static IReadOnlyList<TreeConnector> BuildConnectors(IReadOnlyList<AgentNode> agents, Metrics metrics)
