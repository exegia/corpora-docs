# CorpusIndex (https://docs.exegia.co/core/models/corpus-index)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `toc` | `Json` | Raw table of contents. |
| `sections` | `IndexSections?` | Section hierarchy. |
| `node_types` | `NodeTypeCount[]` | Node type statistics. |

**Depends on** [IndexSections](/core/models/index-sections), [Json](/core/models/json), [NodeTypeCount](/core/models/node-type-count)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusIndex.ts" href="/reference/models/CorpusIndex.ts">Download CorpusIndex.ts</a>

```typescript
/** GET .../index response. */
export interface CorpusIndex {
  /** Raw table of contents. */
  toc: unknown
  /** Section hierarchy. */
  sections: IndexSections | null
  /** Node type statistics. */
  nodeTypes: NodeTypeCount[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusIndex.rs" href="/reference/models/CorpusIndex.rs">Download CorpusIndex.rs</a>

```rust
/// GET .../index response.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusIndex {
    /// Raw table of contents.
    pub toc: serde_json::Value,
    /// Section hierarchy.
    pub sections: Option<IndexSections>,
    /// Node type statistics.
    pub node_types: Vec<NodeTypeCount>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusIndex.py" href="/reference/models/CorpusIndex.py">Download CorpusIndex.py</a>

```python
CorpusIndex = TypedDict("CorpusIndex", {
    "toc": "object",
    "sections": "IndexSections | None",
    "node_types": "list[NodeTypeCount]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusIndex.swift" href="/reference/models/CorpusIndex.swift">Download CorpusIndex.swift</a>

```swift
/// GET .../index response.
public struct CorpusIndex: Codable, Equatable, Sendable {
    /// Raw table of contents.
    public var toc: JSONValue
    /// Section hierarchy.
    public var sections: IndexSections?
    /// Node type statistics.
    public var nodeTypes: [NodeTypeCount]

    private enum CodingKeys: String, CodingKey {
        case toc
        case sections
        case nodeTypes = "node_types"
    }

    public init(toc: JSONValue, sections: IndexSections? = nil, nodeTypes: [NodeTypeCount]) {
        self.toc = toc
        self.sections = sections
        self.nodeTypes = nodeTypes
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusIndex.kt" href="/reference/models/CorpusIndex.kt">Download CorpusIndex.kt</a>

```kotlin
@Serializable
data class CorpusIndex(
    val `toc`: JsonElement,
    val `sections`: IndexSections?,
    val `node_types`: List<NodeTypeCount>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusIndex.cs" href="/reference/models/CorpusIndex.cs">Download CorpusIndex.cs</a>

```csharp
public record CorpusIndex
{
    [JsonPropertyName("toc")]
    public required JsonElement @toc { get; init; }
    [JsonPropertyName("sections")]
    public required IndexSections? @sections { get; init; }
    [JsonPropertyName("node_types")]
    public required List<NodeTypeCount> @node_types { get; init; }
}
```

</Tab>
</Tabs>
