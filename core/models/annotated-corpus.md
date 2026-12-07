# AnnotatedCorpus (https://docs.exegia.co/core/models/annotated-corpus)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `format_version` | `String` | Envelope version; supported version is ANNOTATED_CORPUS_VERSION. |
| `corpus` | `Corpus` | Complete corpus tree. |
| `annotations` | `InlineAnnotation[]` | Inline layer including its original provenance. |

**Depends on** [Corpus](/core/models/corpus), [InlineAnnotation](/core/models/inline-annotation)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="AnnotatedCorpus.ts" href="/reference/models/AnnotatedCorpus.ts">Download AnnotatedCorpus.ts</a>

```typescript
/** Corpus with an inline annotation layer. */
export interface AnnotatedCorpus {
  /** Envelope version; supported version is ANNOTATED_CORPUS_VERSION. */
  formatVersion: string
  /** Complete corpus tree. */
  corpus: Corpus
  /** Inline layer including its original provenance. */
  annotations: InlineAnnotation[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="AnnotatedCorpus.rs" href="/reference/models/AnnotatedCorpus.rs">Download AnnotatedCorpus.rs</a>

```rust
/// Corpus with an inline annotation layer.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct AnnotatedCorpus {
    /// Envelope version; supported version is ANNOTATED_CORPUS_VERSION.
    pub format_version: String,
    /// Complete corpus tree.
    pub corpus: Corpus,
    /// Inline layer including its original provenance.
    pub annotations: Vec<InlineAnnotation>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="AnnotatedCorpus.py" href="/reference/models/AnnotatedCorpus.py">Download AnnotatedCorpus.py</a>

```python
AnnotatedCorpus = TypedDict("AnnotatedCorpus", {
    "format_version": "str",
    "corpus": "Corpus",
    "annotations": "list[InlineAnnotation]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="AnnotatedCorpus.swift" href="/reference/models/AnnotatedCorpus.swift">Download AnnotatedCorpus.swift</a>

```swift
/// Corpus with an inline annotation layer.
public struct AnnotatedCorpus: Codable, Equatable, Sendable {
    /// Envelope version; supported version is ANNOTATED_CORPUS_VERSION.
    public var formatVersion: String
    /// Complete corpus tree.
    public var corpus: Corpus
    /// Inline layer including its original provenance.
    public var annotations: [InlineAnnotation]

    private enum CodingKeys: String, CodingKey {
        case formatVersion = "format_version"
        case corpus
        case annotations
    }

    public init(formatVersion: String, corpus: Corpus, annotations: [InlineAnnotation]) {
        self.formatVersion = formatVersion
        self.corpus = corpus
        self.annotations = annotations
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="AnnotatedCorpus.kt" href="/reference/models/AnnotatedCorpus.kt">Download AnnotatedCorpus.kt</a>

```kotlin
@Serializable
data class AnnotatedCorpus(
    val `format_version`: String,
    val `corpus`: Corpus,
    val `annotations`: List<InlineAnnotation>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="AnnotatedCorpus.cs" href="/reference/models/AnnotatedCorpus.cs">Download AnnotatedCorpus.cs</a>

```csharp
public record AnnotatedCorpus
{
    [JsonPropertyName("format_version")]
    public required string @format_version { get; init; }
    [JsonPropertyName("corpus")]
    public required Corpus @corpus { get; init; }
    [JsonPropertyName("annotations")]
    public required List<InlineAnnotation> @annotations { get; init; }
}
```

</Tab>
</Tabs>
