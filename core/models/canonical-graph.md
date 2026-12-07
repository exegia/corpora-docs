# CanonicalGraph (https://docs.exegia.co/core/models/canonical-graph)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `schemaVersion` | `String` | Context Fabric schema version; currently 1.0.0. |
| `corpus` | `Map<String, Json>?` | New corpus when no existing corpus ID was supplied. |
| `work` | `Map<String, Json>` | Work entity for the parsed document. |
| `edition` | `Map<String, Json>` | Edition entity for the parsed document. |
| `sourceAsset` | `Map<String, Json>` | Source asset describing the uploaded document. |
| `nodes` | `Map<String, Json>[]` | Ordered content nodes. |
| `fragments` | `Map<String, Json>[]` | Ordered text fragments. |

**Depends on** [Json](/core/models/json)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CanonicalGraph.ts" href="/reference/models/CanonicalGraph.ts">Download CanonicalGraph.ts</a>

```typescript
/** One parsed document as Context Fabric v1 entities, using legacy graph.json wire keys. */
export interface CanonicalGraph {
  /** Context Fabric schema version; currently 1.0.0. */
  schemaVersion: string
  /** New corpus when no existing corpus ID was supplied. */
  corpus?: Record<string, unknown> | null
  /** Work entity for the parsed document. */
  work: Record<string, unknown>
  /** Edition entity for the parsed document. */
  edition: Record<string, unknown>
  /** Source asset describing the uploaded document. */
  sourceAsset: Record<string, unknown>
  /** Ordered content nodes. */
  nodes: Record<string, unknown>[]
  /** Ordered text fragments. */
  fragments: Record<string, unknown>[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CanonicalGraph.rs" href="/reference/models/CanonicalGraph.rs">Download CanonicalGraph.rs</a>

```rust
/// One parsed document as Context Fabric v1 entities, using legacy graph.json wire keys.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CanonicalGraph {
    /// Context Fabric schema version; currently 1.0.0.
    #[serde(rename = "schemaVersion")]
    pub schema_version: String,
    /// New corpus when no existing corpus ID was supplied.
    #[serde(skip_serializing_if = "Option::is_none")]
    pub corpus: Option<std::collections::BTreeMap<String, serde_json::Value>>,
    /// Work entity for the parsed document.
    pub work: std::collections::BTreeMap<String, serde_json::Value>,
    /// Edition entity for the parsed document.
    pub edition: std::collections::BTreeMap<String, serde_json::Value>,
    /// Source asset describing the uploaded document.
    #[serde(rename = "sourceAsset")]
    pub source_asset: std::collections::BTreeMap<String, serde_json::Value>,
    /// Ordered content nodes.
    pub nodes: Vec<std::collections::BTreeMap<String, serde_json::Value>>,
    /// Ordered text fragments.
    pub fragments: Vec<std::collections::BTreeMap<String, serde_json::Value>>,
}
```

</Tab>
<Tab value="Python">

Generated Core binding. <a download="CanonicalGraph.py" href="/reference/models/CanonicalGraph.py">Download CanonicalGraph.py</a>

```python
class CanonicalGraph(BaseModel):
    """One document's graph with exact legacy JSON field names."""

    model_config = ConfigDict(extra="forbid", populate_by_name=True)

    schema_version: str = Field(alias="schemaVersion")
    corpus: dict[str, Any] | None = None
    work: dict[str, Any]
    edition: dict[str, Any]
    source_asset: dict[str, Any] = Field(alias="sourceAsset")
    nodes: list[dict[str, Any]]
    fragments: list[dict[str, Any]]

    def to_wire(self) -> dict[str, Any]:
        """Return the graph.json shape, omitting an absent corpus."""
        return self.model_dump(by_alias=True, exclude_none=True)
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CanonicalGraph.swift" href="/reference/models/CanonicalGraph.swift">Download CanonicalGraph.swift</a>

```swift
/// One parsed document as Context Fabric v1 entities, using legacy graph.json wire keys.
public struct CanonicalGraph: Codable, Equatable, Sendable {
    /// Context Fabric schema version; currently 1.0.0.
    public var schemaVersion: String
    /// New corpus when no existing corpus ID was supplied.
    public var corpus: [String: JSONValue]?
    /// Work entity for the parsed document.
    public var work: [String: JSONValue]
    /// Edition entity for the parsed document.
    public var edition: [String: JSONValue]
    /// Source asset describing the uploaded document.
    public var sourceAsset: [String: JSONValue]
    /// Ordered content nodes.
    public var nodes: [[String: JSONValue]]
    /// Ordered text fragments.
    public var fragments: [[String: JSONValue]]

    public init(schemaVersion: String, corpus: [String: JSONValue]? = nil, work: [String: JSONValue], edition: [String: JSONValue], sourceAsset: [String: JSONValue], nodes: [[String: JSONValue]], fragments: [[String: JSONValue]]) {
        self.schemaVersion = schemaVersion
        self.corpus = corpus
        self.work = work
        self.edition = edition
        self.sourceAsset = sourceAsset
        self.nodes = nodes
        self.fragments = fragments
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CanonicalGraph.kt" href="/reference/models/CanonicalGraph.kt">Download CanonicalGraph.kt</a>

```kotlin
@Serializable
data class CanonicalGraph(
    val `schemaVersion`: String,
    val `corpus`: Map<String, JsonElement>? = null,
    val `work`: Map<String, JsonElement>,
    val `edition`: Map<String, JsonElement>,
    val `sourceAsset`: Map<String, JsonElement>,
    val `nodes`: List<Map<String, JsonElement>>,
    val `fragments`: List<Map<String, JsonElement>>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CanonicalGraph.cs" href="/reference/models/CanonicalGraph.cs">Download CanonicalGraph.cs</a>

```csharp
public record CanonicalGraph
{
    [JsonPropertyName("schemaVersion")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("corpus")]
    public Dictionary<string, JsonElement>? @corpus { get; init; }
    [JsonPropertyName("work")]
    public required Dictionary<string, JsonElement> @work { get; init; }
    [JsonPropertyName("edition")]
    public required Dictionary<string, JsonElement> @edition { get; init; }
    [JsonPropertyName("sourceAsset")]
    public required Dictionary<string, JsonElement> @source_asset { get; init; }
    [JsonPropertyName("nodes")]
    public required List<Dictionary<string, JsonElement>> @nodes { get; init; }
    [JsonPropertyName("fragments")]
    public required List<Dictionary<string, JsonElement>> @fragments { get; init; }
}
```

</Tab>
</Tabs>
