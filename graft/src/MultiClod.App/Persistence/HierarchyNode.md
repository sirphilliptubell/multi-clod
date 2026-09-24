# src/MultiClod.App/Persistence/HierarchyNode.cs

- HierarchyNode · class · L10-L16 — [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
- Children · variable · L15-L15 — public List<HierarchyNode> Children { get; init; } = [];
- ProjectHierarchyNode · class · L23-L28 — public sealed class ProjectHierarchyNode : HierarchyNode
- Id · variable · L25-L25 — public required Guid Id { get; init; }
- Name · variable · L27-L27 — public required string Name { get; set; }
- SessionHierarchyNode · class · L34-L37 — public sealed class SessionHierarchyNode : HierarchyNode
- SessionId · variable · L36-L36 — public required Guid SessionId { get; init; }
