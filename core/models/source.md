# Source (https://docs.exegia.co/core/models/source)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `locator` | `String` | Opaque source locator. |
| `description` | `String?` | Human-readable source description. |
| `format` | `String?` | Source format label, such as tei or epub; extensible, not a parser registry. |

**Used by** [Provenance](/core/models/provenance)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Source.ts" href="/reference/models/Source.ts">Download Source.ts</a>

```typescript
/** Reference to external evidence; never fetched by this crate. */
export interface Source {
  /** Opaque source locator. */
  locator: string
  /** Human-readable source description. */
  description: string | null
  /** Source format label, such as tei or epub; extensible, not a parser registry. */
  format: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Source.rs" href="/reference/models/Source.rs">Download Source.rs</a>

```rust
/// Reference to external evidence; never fetched by this crate.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Source {
    /// Opaque source locator.
    pub locator: String,
    /// Human-readable source description.
    pub description: Option<String>,
    /// Source format label, such as tei or epub; extensible, not a parser registry.
    pub format: Option<String>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Source.py" href="/reference/models/Source.py">Download Source.py</a>

```python
Source = TypedDict("Source", {
    "locator": "str",
    "description": "str | None",
    "format": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Source.swift" href="/reference/models/Source.swift">Download Source.swift</a>

```swift
/// Reference to external evidence; never fetched by this crate.
public struct Source: Codable, Equatable, Sendable {
    /// Opaque source locator.
    public var locator: String
    /// Human-readable source description.
    public var description: String?
    /// Source format label, such as tei or epub; extensible, not a parser registry.
    public var format: String?

    public init(locator: String, description: String? = nil, format: String? = nil) {
        self.locator = locator
        self.description = description
        self.format = format
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Source.kt" href="/reference/models/Source.kt">Download Source.kt</a>

```kotlin
@Serializable
data class Source(
    val `locator`: String,
    val `description`: String?,
    val `format`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Source.cs" href="/reference/models/Source.cs">Download Source.cs</a>

```csharp
public record Source
{
    [JsonPropertyName("locator")]
    public required string @locator { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("format")]
    public required string? @format { get; init; }
}
```

</Tab>
</Tabs>
