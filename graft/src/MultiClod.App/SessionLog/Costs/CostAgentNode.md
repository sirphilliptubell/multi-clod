# src/MultiClod.App/SessionLog/Costs/CostAgentNode.cs

- CostAgentNode · class · L14-L86 — internal sealed class CostAgentNode : INotifyPropertyChanged
- CostAgentNode · method · L19-L28 — public CostAgentNode(string agentId, string filePath, CostAgentNode? parent, string colorHex, string displayName)
- AgentId · variable · L32-L32 — public string AgentId { get; }
- FilePath · variable · L34-L34 — public string FilePath { get; }
- Parent · variable · L36-L36 — public CostAgentNode? Parent { get; }
- Children · variable · L38-L38 — public ObservableCollection<CostAgentNode> Children { get; } = new();
- ColorHex · variable · L40-L40 — public string ColorHex { get; }
- ColorBrush · variable · L42-L42 — public Brush ColorBrush { get; }
- DisplayName · variable · L44-L44 — public string DisplayName { get; }
- Timeline · variable · L48-L48 — public CostSeriesTimeline? Timeline { get; internal set; }
- IsVisible · variable · L50-L54 — public bool IsVisible
- TotalCostText · variable · L56-L60 — public string TotalCostText
- RefreshTotalCostText · method · L65-L74 — public void RefreshTotalCostText()
- SetField · method · L76-L85 — private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
