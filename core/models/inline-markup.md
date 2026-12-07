# InlineMarkup (https://docs.exegia.co/core/models/inline-markup)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `kind` | `InlineKind` | Neutral semantic classification of source inline markup. |
| `attributes` | `Property[]` | Source attributes with namespace-qualified keys; values are not resolved. |

**Depends on** [InlineKind](/core/models/inline-kind), [Property](/core/models/property)

**Used by** [InlineAnnotation](/core/models/inline-annotation)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="InlineMarkup.ts" href="/reference/models/InlineMarkup.ts">Download InlineMarkup.ts</a>

```typescript
/** Neutral representation of source inline markup. */
export interface InlineMarkup {
  /** Neutral semantic classification of source inline markup. */
  kind: InlineKind
  /** Source attributes with namespace-qualified keys; values are not resolved. */
  attributes: Property[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="InlineMarkup.rs" href="/reference/models/InlineMarkup.rs">Download InlineMarkup.rs</a>

```rust
/// Neutral representation of source inline markup.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct InlineMarkup {
    /// Neutral semantic classification of source inline markup.
    pub kind: InlineKind,
    /// Source attributes with namespace-qualified keys; values are not resolved.
    pub attributes: Vec<Property>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="InlineMarkup.py" href="/reference/models/InlineMarkup.py">Download InlineMarkup.py</a>

```python
InlineMarkup = TypedDict("InlineMarkup", {
    "kind": "InlineKind",
    "attributes": "list[Property]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="InlineMarkup.swift" href="/reference/models/InlineMarkup.swift">Download InlineMarkup.swift</a>

```swift
/// Neutral representation of source inline markup.
public struct InlineMarkup: Codable, Equatable, Sendable {
    /// Neutral semantic classification of source inline markup.
    public var kind: InlineKind
    /// Source attributes with namespace-qualified keys; values are not resolved.
    public var attributes: [Property]

    public init(kind: InlineKind, attributes: [Property]) {
        self.kind = kind
        self.attributes = attributes
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="InlineMarkup.kt" href="/reference/models/InlineMarkup.kt">Download InlineMarkup.kt</a>

```kotlin
@Serializable
data class InlineMarkup(
    val `kind`: InlineKind,
    val `attributes`: List<Property>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="InlineMarkup.cs" href="/reference/models/InlineMarkup.cs">Download InlineMarkup.cs</a>

```csharp
public record InlineMarkup
{
    [JsonPropertyName("kind")]
    public required InlineKind @kind { get; init; }
    [JsonPropertyName("attributes")]
    public required List<Property> @attributes { get; init; }
}
```

</Tab>
</Tabs>
