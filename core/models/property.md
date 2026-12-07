# Property (https://docs.exegia.co/core/models/property)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `key` | `String` | Namespaced property key. |
| `value` | `String` | Textual descriptive value; structured analysis belongs in typed annotations. |

**Used by** [InlineMarkup](/core/models/inline-markup), [Metadata](/core/models/metadata)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Property.ts" href="/reference/models/Property.ts">Download Property.ts</a>

```typescript
/** Ordered, repeatable descriptive property. */
export interface Property {
  /** Namespaced property key. */
  key: string
  /** Textual descriptive value; structured analysis belongs in typed annotations. */
  value: string
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Property.rs" href="/reference/models/Property.rs">Download Property.rs</a>

```rust
/// Ordered, repeatable descriptive property.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Property {
    /// Namespaced property key.
    pub key: String,
    /// Textual descriptive value; structured analysis belongs in typed annotations.
    pub value: String,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Property.py" href="/reference/models/Property.py">Download Property.py</a>

```python
Property = TypedDict("Property", {
    "key": "str",
    "value": "str",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Property.swift" href="/reference/models/Property.swift">Download Property.swift</a>

```swift
/// Ordered, repeatable descriptive property.
public struct Property: Codable, Equatable, Sendable {
    /// Namespaced property key.
    public var key: String
    /// Textual descriptive value; structured analysis belongs in typed annotations.
    public var value: String

    public init(key: String, value: String) {
        self.key = key
        self.value = value
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Property.kt" href="/reference/models/Property.kt">Download Property.kt</a>

```kotlin
@Serializable
data class Property(
    val `key`: String,
    val `value`: String,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Property.cs" href="/reference/models/Property.cs">Download Property.cs</a>

```csharp
public record Property
{
    [JsonPropertyName("key")]
    public required string @key { get; init; }
    [JsonPropertyName("value")]
    public required string @value { get; init; }
}
```

</Tab>
</Tabs>
