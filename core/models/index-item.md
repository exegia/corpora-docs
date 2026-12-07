# IndexItem (https://docs.exegia.co/core/models/index-item)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `title` | `String` | Section title. |
| `ref` | `String` | Section reference. |
| `otype` | `String?` | Node type. |
| `child_count` | `i64?` | Number of children. |
| `nodes` | `i64?` | Node count. |
| `words` | `i64?` | Word count. |
| `truncated` | `bool?` | Children truncated. |
| `children` | `SectionEntry[]` | Child sections. |

**Depends on** [SectionEntry](/core/models/section-entry)

**Used by** [IndexSections](/core/models/index-sections)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="IndexItem.ts" href="/reference/models/IndexItem.ts">Download IndexItem.ts</a>

```typescript
/** Index entry with resolved children. */
export interface IndexItem extends SectionEntry {
  /** Child sections. */
  children: SectionEntry[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="IndexItem.rs" href="/reference/models/IndexItem.rs">Download IndexItem.rs</a>

```rust
/// Index entry with resolved children.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct IndexItem {
    /// Section title.
    pub title: String,
    /// Section reference.
    #[serde(rename = "ref")]
    pub r#ref: String,
    /// Node type.
    pub otype: Option<String>,
    /// Number of children.
    pub child_count: Option<i64>,
    /// Node count.
    pub nodes: Option<i64>,
    /// Word count.
    pub words: Option<i64>,
    /// Children truncated.
    pub truncated: Option<bool>,
    /// Child sections.
    pub children: Vec<SectionEntry>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="IndexItem.py" href="/reference/models/IndexItem.py">Download IndexItem.py</a>

```python
IndexItem = TypedDict("IndexItem", {
    "title": "str",
    "ref": "str",
    "otype": "str | None",
    "child_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "truncated": "bool | None",
    "children": "list[SectionEntry]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="IndexItem.swift" href="/reference/models/IndexItem.swift">Download IndexItem.swift</a>

```swift
/// Index entry with resolved children.
public struct IndexItem: Codable, Equatable, Sendable {
    /// Section title.
    public var title: String
    /// Section reference.
    public var ref: String
    /// Node type.
    public var otype: String?
    /// Number of children.
    public var childCount: Int64?
    /// Node count.
    public var nodes: Int64?
    /// Word count.
    public var words: Int64?
    /// Children truncated.
    public var truncated: Bool?
    /// Child sections.
    public var children: [SectionEntry]

    private enum CodingKeys: String, CodingKey {
        case title
        case ref
        case otype
        case childCount = "child_count"
        case nodes
        case words
        case truncated
        case children
    }

    public init(title: String, ref: String, otype: String? = nil, childCount: Int64? = nil, nodes: Int64? = nil, words: Int64? = nil, truncated: Bool? = nil, children: [SectionEntry]) {
        self.title = title
        self.ref = ref
        self.otype = otype
        self.childCount = childCount
        self.nodes = nodes
        self.words = words
        self.truncated = truncated
        self.children = children
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="IndexItem.kt" href="/reference/models/IndexItem.kt">Download IndexItem.kt</a>

```kotlin
@Serializable
data class IndexItem(
    val `title`: String,
    val `ref`: String,
    val `otype`: String?,
    val `child_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `truncated`: Boolean?,
    val `children`: List<SectionEntry>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="IndexItem.cs" href="/reference/models/IndexItem.cs">Download IndexItem.cs</a>

```csharp
public record IndexItem
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("otype")]
    public required string? @otype { get; init; }
    [JsonPropertyName("child_count")]
    public required long? @child_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("truncated")]
    public required bool? @truncated { get; init; }
    [JsonPropertyName("children")]
    public required List<SectionEntry> @children { get; init; }
}
```

</Tab>
</Tabs>
