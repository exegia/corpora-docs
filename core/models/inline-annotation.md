# InlineAnnotation (https://docs.exegia.co/core/models/inline-annotation)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `target` | `Reference` | Anchored corpus location; requires a block node and range. |
| `value` | `InlineMarkup` | The inline markup payload. |
| `provenance` | `Provenance` | Origin of this annotation. |

**Depends on** [InlineMarkup](/core/models/inline-markup), [Provenance](/core/models/provenance), [Reference](/core/models/reference)

**Used by** [AnnotatedCorpus](/core/models/annotated-corpus)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="InlineAnnotation.ts" href="/reference/models/InlineAnnotation.ts">Download InlineAnnotation.ts</a>

```typescript
/** An inline markup annotation anchored to a corpus location, with provenance. */
export interface InlineAnnotation {
  /** Anchored corpus location; requires a block node and range. */
  target: Reference
  /** The inline markup payload. */
  value: InlineMarkup
  /** Origin of this annotation. */
  provenance: Provenance
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="InlineAnnotation.rs" href="/reference/models/InlineAnnotation.rs">Download InlineAnnotation.rs</a>

```rust
/// An inline markup annotation anchored to a corpus location, with provenance.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct InlineAnnotation {
    /// Anchored corpus location; requires a block node and range.
    pub target: Reference,
    /// The inline markup payload.
    pub value: InlineMarkup,
    /// Origin of this annotation.
    pub provenance: Provenance,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="InlineAnnotation.py" href="/reference/models/InlineAnnotation.py">Download InlineAnnotation.py</a>

```python
InlineAnnotation = TypedDict("InlineAnnotation", {
    "target": "Reference",
    "value": "InlineMarkup",
    "provenance": "Provenance",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="InlineAnnotation.swift" href="/reference/models/InlineAnnotation.swift">Download InlineAnnotation.swift</a>

```swift
/// An inline markup annotation anchored to a corpus location, with provenance.
public struct InlineAnnotation: Codable, Equatable, Sendable {
    /// Anchored corpus location; requires a block node and range.
    public var target: Reference
    /// The inline markup payload.
    public var value: InlineMarkup
    /// Origin of this annotation.
    public var provenance: Provenance

    public init(target: Reference, value: InlineMarkup, provenance: Provenance) {
        self.target = target
        self.value = value
        self.provenance = provenance
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="InlineAnnotation.kt" href="/reference/models/InlineAnnotation.kt">Download InlineAnnotation.kt</a>

```kotlin
@Serializable
data class InlineAnnotation(
    val `target`: Reference,
    val `value`: InlineMarkup,
    val `provenance`: Provenance,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="InlineAnnotation.cs" href="/reference/models/InlineAnnotation.cs">Download InlineAnnotation.cs</a>

```csharp
public record InlineAnnotation
{
    [JsonPropertyName("target")]
    public required Reference @target { get; init; }
    [JsonPropertyName("value")]
    public required InlineMarkup @value { get; init; }
    [JsonPropertyName("provenance")]
    public required Provenance @provenance { get; init; }
}
```

</Tab>
</Tabs>
