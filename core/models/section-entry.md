# SectionEntry (https://docs.exegia.co/core/models/section-entry)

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

**Used by** [IndexItem](/core/models/index-item)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="SectionEntry.ts" href="/reference/models/SectionEntry.ts">Download SectionEntry.ts</a>

```typescript
/** Navigation section entry. */
export interface SectionEntry {
  /** Section title. */
  title: string
  /** Section reference. */
  ref: string
  /** Node type. */
  otype: string | null
  /** Number of children. */
  childCount: number | null
  /** Node count. */
  nodes: number | null
  /** Word count. */
  words: number | null
  /** Children truncated. */
  truncated: boolean | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="SectionEntry.rs" href="/reference/models/SectionEntry.rs">Download SectionEntry.rs</a>

```rust
/// Navigation section entry.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct SectionEntry {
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
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="SectionEntry.py" href="/reference/models/SectionEntry.py">Download SectionEntry.py</a>

```python
SectionEntry = TypedDict("SectionEntry", {
    "title": "str",
    "ref": "str",
    "otype": "str | None",
    "child_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "truncated": "bool | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="SectionEntry.swift" href="/reference/models/SectionEntry.swift">Download SectionEntry.swift</a>

```swift
/// Navigation section entry.
public struct SectionEntry: Codable, Equatable, Sendable {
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

    private enum CodingKeys: String, CodingKey {
        case title
        case ref
        case otype
        case childCount = "child_count"
        case nodes
        case words
        case truncated
    }

    public init(title: String, ref: String, otype: String? = nil, childCount: Int64? = nil, nodes: Int64? = nil, words: Int64? = nil, truncated: Bool? = nil) {
        self.title = title
        self.ref = ref
        self.otype = otype
        self.childCount = childCount
        self.nodes = nodes
        self.words = words
        self.truncated = truncated
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="SectionEntry.kt" href="/reference/models/SectionEntry.kt">Download SectionEntry.kt</a>

```kotlin
@Serializable
data class SectionEntry(
    val `title`: String,
    val `ref`: String,
    val `otype`: String?,
    val `child_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `truncated`: Boolean?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="SectionEntry.cs" href="/reference/models/SectionEntry.cs">Download SectionEntry.cs</a>

```csharp
public record SectionEntry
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
}
```

</Tab>
</Tabs>
