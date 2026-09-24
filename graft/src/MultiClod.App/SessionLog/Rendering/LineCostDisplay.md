# src/MultiClod.App/SessionLog/Rendering/LineCostDisplay.cs

- LineCostKind · enum · L12-L17 — internal enum LineCostKind
- LineCostDisplay · struct · L19-L43 — internal readonly struct LineCostDisplay
- LineCostDisplay · method · L24-L28 — private LineCostDisplay(LineCostKind kind, decimal? amountUsd)
- Kind · variable · L30-L30 — public LineCostKind Kind { get; }
- AmountUsd · variable · L32-L32 — public decimal? AmountUsd { get; }
- KnownAmount · method · L34-L34 — public static LineCostDisplay KnownAmount(decimal amountUsd) => new(LineCostKind.Known, amountUsd);
- ToDisplayText · method · L37-L42 — public string? ToDisplayText() => this.Kind switch
