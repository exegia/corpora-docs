# Document (https://docs.exegia.co/core/models/document)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `DocumentId` | Identity within its corpus. |
| `title` | `String?` | Optional display title. |
| `children` | `Node[]` | Ordered document content. |
| `metadata` | `Metadata` | Descriptive properties. |
| `provenance` | `Provenance[]` | Origin and transformations of this document. |

**Depends on** [DocumentId](/core/models/document-id), [Metadata](/core/models/metadata), [Node](/core/models/node), [Provenance](/core/models/provenance)

**Used by** [Corpus](/core/models/corpus)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Document.ts" href="/reference/models/Document.ts">Download Document.ts</a>

```typescript
/** A single document within a corpus. */
export interface Document {
  /** Identity within its corpus. */
  id: string
  /** Optional display title. */
  title: string | null
  /** Ordered document content. */
  children: Node[]
  /** Descriptive properties. */
  metadata: Metadata
  /** Origin and transformations of this document. */
  provenance: Provenance[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Document.rs" href="/reference/models/Document.rs">Download Document.rs</a>

```rust
/// A single document within a corpus.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Document {
    /// Identity within its corpus.
    pub id: String,
    /// Optional display title.
    pub title: Option<String>,
    /// Ordered document content.
    pub children: Vec<Node>,
    /// Descriptive properties.
    pub metadata: Metadata,
    /// Origin and transformations of this document.
    pub provenance: Vec<Provenance>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Document.py" href="/reference/models/Document.py">Download Document.py</a>

```python
Document = TypedDict("Document", {
    "id": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
    "provenance": "list[Provenance]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Document.swift" href="/reference/models/Document.swift">Download Document.swift</a>

```swift
/// A single document within a corpus.
public struct Document: Codable, Equatable, Sendable {
    /// Identity within its corpus.
    public var id: String
    /// Optional display title.
    public var title: String?
    /// Ordered document content.
    public var children: [Node]
    /// Descriptive properties.
    public var metadata: Metadata
    /// Origin and transformations of this document.
    public var provenance: [Provenance]

    public init(id: String, title: String? = nil, children: [Node], metadata: Metadata, provenance: [Provenance]) {
        self.id = id
        self.title = title
        self.children = children
        self.metadata = metadata
        self.provenance = provenance
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Document.kt" href="/reference/models/Document.kt">Download Document.kt</a>

```kotlin
@Serializable
data class Document(
    val `id`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
    val `provenance`: List<Provenance>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Document.cs" href="/reference/models/Document.cs">Download Document.cs</a>

```csharp
public record Document
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("provenance")]
    public required List<Provenance> @provenance { get; init; }
}
```

</Tab>
</Tabs>
