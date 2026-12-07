# Corpus (https://docs.exegia.co/core/models/corpus)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `CorpusId` | Corpus identity. |
| `documents` | `Document[]` | Ordered documents. |
| `metadata` | `Metadata` | Descriptive properties. |
| `descriptor` | `CorpusDescriptor` | Discovery metadata from corpus manifests. |

**Depends on** [CorpusDescriptor](/core/models/corpus-descriptor), [CorpusId](/core/models/corpus-id), [Document](/core/models/document), [Metadata](/core/models/metadata)

**Used by** [AnnotatedCorpus](/core/models/annotated-corpus)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Corpus.ts" href="/reference/models/Corpus.ts">Download Corpus.ts</a>

```typescript
/** A collection of related documents. */
export interface Corpus {
  /** Corpus identity. */
  id: string
  /** Ordered documents. */
  documents: Document[]
  /** Descriptive properties. */
  metadata: Metadata
  /** Discovery metadata from corpus manifests. */
  descriptor: CorpusDescriptor
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Corpus.rs" href="/reference/models/Corpus.rs">Download Corpus.rs</a>

```rust
/// A collection of related documents.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Corpus {
    /// Corpus identity.
    pub id: String,
    /// Ordered documents.
    pub documents: Vec<Document>,
    /// Descriptive properties.
    pub metadata: Metadata,
    /// Discovery metadata from corpus manifests.
    pub descriptor: CorpusDescriptor,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Corpus.py" href="/reference/models/Corpus.py">Download Corpus.py</a>

```python
Corpus = TypedDict("Corpus", {
    "id": "str",
    "documents": "list[Document]",
    "metadata": "Metadata",
    "descriptor": "CorpusDescriptor",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Corpus.swift" href="/reference/models/Corpus.swift">Download Corpus.swift</a>

```swift
/// A collection of related documents.
public struct Corpus: Codable, Equatable, Sendable {
    /// Corpus identity.
    public var id: String
    /// Ordered documents.
    public var documents: [Document]
    /// Descriptive properties.
    public var metadata: Metadata
    /// Discovery metadata from corpus manifests.
    public var descriptor: CorpusDescriptor

    public init(id: String, documents: [Document], metadata: Metadata, descriptor: CorpusDescriptor) {
        self.id = id
        self.documents = documents
        self.metadata = metadata
        self.descriptor = descriptor
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Corpus.kt" href="/reference/models/Corpus.kt">Download Corpus.kt</a>

```kotlin
@Serializable
data class Corpus(
    val `id`: String,
    val `documents`: List<Document>,
    val `metadata`: Metadata,
    val `descriptor`: CorpusDescriptor,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Corpus.cs" href="/reference/models/Corpus.cs">Download Corpus.cs</a>

```csharp
public record Corpus
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("documents")]
    public required List<Document> @documents { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("descriptor")]
    public required CorpusDescriptor @descriptor { get; init; }
}
```

</Tab>
</Tabs>
