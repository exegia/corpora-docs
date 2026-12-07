# CorpusTocSection (https://docs.exegia.co/core/models/corpus-toc-section)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `title` | `String` | Section title. |
| `nodes` | `i64?` | Node count. |
| `words` | `i64?` | Word count. |

**Used by** [CorpusDocument](/core/models/corpus-document)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusTocSection.ts" href="/reference/models/CorpusTocSection.ts">Download CorpusTocSection.ts</a>

```typescript
/** One toc.yml section row (mirrors corpus-archive's CorpusSection). */
export interface CorpusTocSection {
  /** Section title. */
  title: string
  /** Node count. */
  nodes: number | null
  /** Word count. */
  words: number | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusTocSection.rs" href="/reference/models/CorpusTocSection.rs">Download CorpusTocSection.rs</a>

```rust
/// One toc.yml section row (mirrors corpus-archive's CorpusSection).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusTocSection {
    /// Section title.
    pub title: String,
    /// Node count.
    pub nodes: Option<i64>,
    /// Word count.
    pub words: Option<i64>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusTocSection.py" href="/reference/models/CorpusTocSection.py">Download CorpusTocSection.py</a>

```python
CorpusTocSection = TypedDict("CorpusTocSection", {
    "title": "str",
    "nodes": "int | None",
    "words": "int | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusTocSection.swift" href="/reference/models/CorpusTocSection.swift">Download CorpusTocSection.swift</a>

```swift
/// One toc.yml section row (mirrors corpus-archive's CorpusSection).
public struct CorpusTocSection: Codable, Equatable, Sendable {
    /// Section title.
    public var title: String
    /// Node count.
    public var nodes: Int64?
    /// Word count.
    public var words: Int64?

    public init(title: String, nodes: Int64? = nil, words: Int64? = nil) {
        self.title = title
        self.nodes = nodes
        self.words = words
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusTocSection.kt" href="/reference/models/CorpusTocSection.kt">Download CorpusTocSection.kt</a>

```kotlin
@Serializable
data class CorpusTocSection(
    val `title`: String,
    val `nodes`: Long?,
    val `words`: Long?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusTocSection.cs" href="/reference/models/CorpusTocSection.cs">Download CorpusTocSection.cs</a>

```csharp
public record CorpusTocSection
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
}
```

</Tab>
</Tabs>
