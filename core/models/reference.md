# Reference (https://docs.exegia.co/core/models/reference)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `corpus` | `CorpusId` | Target corpus. |
| `document` | `DocumentId` | Target document. |
| `node` | `NodeId?` | Target node, or the whole document. |
| `range` | `TextRange?` | Optional Unicode scalar range; requires a block node. |

**Depends on** [CorpusId](/core/models/corpus-id), [DocumentId](/core/models/document-id), [NodeId](/core/models/node-id), [TextRange](/core/models/text-range)

**Used by** [InlineAnnotation](/core/models/inline-annotation), [Provenance](/core/models/provenance)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Reference.ts" href="/reference/models/Reference.ts">Download Reference.ts</a>

```typescript
/** Cross-reference to another corpus location. */
export interface Reference {
  /** Target corpus. */
  corpus: string
  /** Target document. */
  document: string
  /** Target node, or the whole document. */
  node: number | null
  /** Optional Unicode scalar range; requires a block node. */
  range: TextRange | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Reference.rs" href="/reference/models/Reference.rs">Download Reference.rs</a>

```rust
/// Cross-reference to another corpus location.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Reference {
    /// Target corpus.
    pub corpus: String,
    /// Target document.
    pub document: String,
    /// Target node, or the whole document.
    pub node: Option<u64>,
    /// Optional Unicode scalar range; requires a block node.
    pub range: Option<TextRange>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Reference.py" href="/reference/models/Reference.py">Download Reference.py</a>

```python
Reference = TypedDict("Reference", {
    "corpus": "str",
    "document": "str",
    "node": "int | None",
    "range": "TextRange | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Reference.swift" href="/reference/models/Reference.swift">Download Reference.swift</a>

```swift
/// Cross-reference to another corpus location.
public struct Reference: Codable, Equatable, Sendable {
    /// Target corpus.
    public var corpus: String
    /// Target document.
    public var document: String
    /// Target node, or the whole document.
    public var node: UInt64?
    /// Optional Unicode scalar range; requires a block node.
    public var range: TextRange?

    public init(corpus: String, document: String, node: UInt64? = nil, range: TextRange? = nil) {
        self.corpus = corpus
        self.document = document
        self.node = node
        self.range = range
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Reference.kt" href="/reference/models/Reference.kt">Download Reference.kt</a>

```kotlin
@Serializable
data class Reference(
    val `corpus`: String,
    val `document`: String,
    val `node`: ULong?,
    val `range`: TextRange?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Reference.cs" href="/reference/models/Reference.cs">Download Reference.cs</a>

```csharp
public record Reference
{
    [JsonPropertyName("corpus")]
    public required string @corpus { get; init; }
    [JsonPropertyName("document")]
    public required string @document { get; init; }
    [JsonPropertyName("node")]
    public required ulong? @node { get; init; }
    [JsonPropertyName("range")]
    public required TextRange? @range { get; init; }
}
```

</Tab>
</Tabs>
