# NodeTypeCount (https://docs.exegia.co/core/models/node-type-count)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `type` | `String` | Node type name. |
| `count` | `i64` | Number of nodes. |
| `avg_slots` | `f64?` | Average slot count. |
| `is_slot` | `bool?` | True for the slot type. |

**Used by** [CorpusIndex](/core/models/corpus-index)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="NodeTypeCount.ts" href="/reference/models/NodeTypeCount.ts">Download NodeTypeCount.ts</a>

```typescript
/** Statistics for one node type. */
export interface NodeTypeCount {
  /** Node type name. */
  type: string
  /** Number of nodes. */
  count: number
  /** Average slot count. */
  avgSlots: number | null
  /** True for the slot type. */
  isSlot: boolean | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="NodeTypeCount.rs" href="/reference/models/NodeTypeCount.rs">Download NodeTypeCount.rs</a>

```rust
/// Statistics for one node type.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct NodeTypeCount {
    /// Node type name.
    #[serde(rename = "type")]
    pub r#type: String,
    /// Number of nodes.
    pub count: i64,
    /// Average slot count.
    pub avg_slots: Option<f64>,
    /// True for the slot type.
    pub is_slot: Option<bool>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="NodeTypeCount.py" href="/reference/models/NodeTypeCount.py">Download NodeTypeCount.py</a>

```python
NodeTypeCount = TypedDict("NodeTypeCount", {
    "type": "str",
    "count": "int",
    "avg_slots": "float | None",
    "is_slot": "bool | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="NodeTypeCount.swift" href="/reference/models/NodeTypeCount.swift">Download NodeTypeCount.swift</a>

```swift
/// Statistics for one node type.
public struct NodeTypeCount: Codable, Equatable, Sendable {
    /// Node type name.
    public var type: String
    /// Number of nodes.
    public var count: Int64
    /// Average slot count.
    public var avgSlots: Double?
    /// True for the slot type.
    public var isSlot: Bool?

    private enum CodingKeys: String, CodingKey {
        case type
        case count
        case avgSlots = "avg_slots"
        case isSlot = "is_slot"
    }

    public init(type: String, count: Int64, avgSlots: Double? = nil, isSlot: Bool? = nil) {
        self.type = type
        self.count = count
        self.avgSlots = avgSlots
        self.isSlot = isSlot
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="NodeTypeCount.kt" href="/reference/models/NodeTypeCount.kt">Download NodeTypeCount.kt</a>

```kotlin
@Serializable
data class NodeTypeCount(
    val `type`: String,
    val `count`: Long,
    val `avg_slots`: Double?,
    val `is_slot`: Boolean?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="NodeTypeCount.cs" href="/reference/models/NodeTypeCount.cs">Download NodeTypeCount.cs</a>

```csharp
public record NodeTypeCount
{
    [JsonPropertyName("type")]
    public required string @type { get; init; }
    [JsonPropertyName("count")]
    public required long @count { get; init; }
    [JsonPropertyName("avg_slots")]
    public required double? @avg_slots { get; init; }
    [JsonPropertyName("is_slot")]
    public required bool? @is_slot { get; init; }
}
```

</Tab>
</Tabs>
