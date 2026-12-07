# Provenance (https://docs.exegia.co/core/models/provenance)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `method` | `String` | Namespaced derivation method, for example source:transcription or ai:inference. |
| `agent` | `String?` | Responsible person, software, or model and version. |
| `sources` | `Source[]` | Evidence consulted. |
| `derived_from` | `Reference[]` | Inputs from which this value was derived. |

**Depends on** [Reference](/core/models/reference), [Source](/core/models/source)

**Used by** [Document](/core/models/document), [InlineAnnotation](/core/models/inline-annotation)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Provenance.ts" href="/reference/models/Provenance.ts">Download Provenance.ts</a>

```typescript
/** Origin and transformation history of a value. */
export interface Provenance {
  /** Namespaced derivation method, for example source:transcription or ai:inference. */
  method: string
  /** Responsible person, software, or model and version. */
  agent: string | null
  /** Evidence consulted. */
  sources: Source[]
  /** Inputs from which this value was derived. */
  derivedFrom: Reference[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Provenance.rs" href="/reference/models/Provenance.rs">Download Provenance.rs</a>

```rust
/// Origin and transformation history of a value.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Provenance {
    /// Namespaced derivation method, for example source:transcription or ai:inference.
    pub method: String,
    /// Responsible person, software, or model and version.
    pub agent: Option<String>,
    /// Evidence consulted.
    pub sources: Vec<Source>,
    /// Inputs from which this value was derived.
    pub derived_from: Vec<Reference>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Provenance.py" href="/reference/models/Provenance.py">Download Provenance.py</a>

```python
Provenance = TypedDict("Provenance", {
    "method": "str",
    "agent": "str | None",
    "sources": "list[Source]",
    "derived_from": "list[Reference]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Provenance.swift" href="/reference/models/Provenance.swift">Download Provenance.swift</a>

```swift
/// Origin and transformation history of a value.
public struct Provenance: Codable, Equatable, Sendable {
    /// Namespaced derivation method, for example source:transcription or ai:inference.
    public var method: String
    /// Responsible person, software, or model and version.
    public var agent: String?
    /// Evidence consulted.
    public var sources: [Source]
    /// Inputs from which this value was derived.
    public var derivedFrom: [Reference]

    private enum CodingKeys: String, CodingKey {
        case method
        case agent
        case sources
        case derivedFrom = "derived_from"
    }

    public init(method: String, agent: String? = nil, sources: [Source], derivedFrom: [Reference]) {
        self.method = method
        self.agent = agent
        self.sources = sources
        self.derivedFrom = derivedFrom
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Provenance.kt" href="/reference/models/Provenance.kt">Download Provenance.kt</a>

```kotlin
@Serializable
data class Provenance(
    val `method`: String,
    val `agent`: String?,
    val `sources`: List<Source>,
    val `derived_from`: List<Reference>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Provenance.cs" href="/reference/models/Provenance.cs">Download Provenance.cs</a>

```csharp
public record Provenance
{
    [JsonPropertyName("method")]
    public required string @method { get; init; }
    [JsonPropertyName("agent")]
    public required string? @agent { get; init; }
    [JsonPropertyName("sources")]
    public required List<Source> @sources { get; init; }
    [JsonPropertyName("derived_from")]
    public required List<Reference> @derived_from { get; init; }
}
```

</Tab>
</Tabs>
