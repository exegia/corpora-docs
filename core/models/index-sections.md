# IndexSections (https://docs.exegia.co/core/models/index-sections)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `levels` | `String[]` | Section level names. |
| `items` | `IndexItem[]` | Top-level items. |

**Depends on** [IndexItem](/core/models/index-item)

**Used by** [CorpusIndex](/core/models/corpus-index)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="IndexSections.ts" href="/reference/models/IndexSections.ts">Download IndexSections.ts</a>

```typescript
/** Hierarchical section index. */
export interface IndexSections {
  /** Section level names. */
  levels: string[]
  /** Top-level items. */
  items: IndexItem[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="IndexSections.rs" href="/reference/models/IndexSections.rs">Download IndexSections.rs</a>

```rust
/// Hierarchical section index.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct IndexSections {
    /// Section level names.
    pub levels: Vec<String>,
    /// Top-level items.
    pub items: Vec<IndexItem>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="IndexSections.py" href="/reference/models/IndexSections.py">Download IndexSections.py</a>

```python
IndexSections = TypedDict("IndexSections", {
    "levels": "list[str]",
    "items": "list[IndexItem]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="IndexSections.swift" href="/reference/models/IndexSections.swift">Download IndexSections.swift</a>

```swift
/// Hierarchical section index.
public struct IndexSections: Codable, Equatable, Sendable {
    /// Section level names.
    public var levels: [String]
    /// Top-level items.
    public var items: [IndexItem]

    public init(levels: [String], items: [IndexItem]) {
        self.levels = levels
        self.items = items
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="IndexSections.kt" href="/reference/models/IndexSections.kt">Download IndexSections.kt</a>

```kotlin
@Serializable
data class IndexSections(
    val `levels`: List<String>,
    val `items`: List<IndexItem>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="IndexSections.cs" href="/reference/models/IndexSections.cs">Download IndexSections.cs</a>

```csharp
public record IndexSections
{
    [JsonPropertyName("levels")]
    public required List<string> @levels { get; init; }
    [JsonPropertyName("items")]
    public required List<IndexItem> @items { get; init; }
}
```

</Tab>
</Tabs>
