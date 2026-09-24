# src/MultiClod.App/SessionLog/Costs/CostTimelineController.cs

- CostTimelineController · class · L14-L112 — internal sealed class CostTimelineController : IDisposable
- BucketIndex · variable · L23-L23 — public CostBucketIndex BucketIndex { get; private set; } = new();
- MainNode · variable · L25-L25 — public CostAgentNode MainNode { get; private set; } = null!;
- Initialize · method · L38-L56 — public void Initialize(string mainFilePath, string sessionDir, bool includeAllLines)
- OnSubagentDiscovered · method · L63-L87 — private void OnSubagentDiscovered(SessionLogSourceViewModel source)
- OnPointsAvailable · method · L89-L97 — private void OnPointsAvailable(IReadOnlyList<CostTimelinePoint> points)
- Dispose · method · L99-L99 — public void Dispose() => this.TearDown();
- TearDown · method · L101-L111 — private void TearDown()
