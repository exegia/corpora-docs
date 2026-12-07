# TextRange (https://docs.exegia.co/core/models/text-range)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `start` | `u32` | Start offset, inclusive. |
| `end` | `u32` | End offset, exclusive. |

**Used by** [Reference](/core/models/reference)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="TextRange.ts" href="/reference/models/TextRange.ts">Download TextRange.ts</a>

```typescript
/** Unicode scalar range within a block's text. */
export interface TextRange {
  /** Start offset, inclusive. */
  start: number
  /** End offset, exclusive. */
  end: number
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="TextRange.rs" href="/reference/models/TextRange.rs">Download TextRange.rs</a>

```rust
/// Unicode scalar range within a block's text.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct TextRange {
    /// Start offset, inclusive.
    pub start: u32,
    /// End offset, exclusive.
    pub end: u32,
}
```

</Tab>
<Tab value="Python">

Generated Core binding. <a download="TextRange.py" href="/reference/models/TextRange.py">Download TextRange.py</a>

```python
class TextRange(BaseModel):
    "Unicode scalar range within a block's text."
    model_config = ConfigDict(extra="ignore")

    start: Annotated[
        int,
        Field(strict=True, ge=0, le=4294967295, description="Start offset, inclusive."),
    ]
    end: Annotated[
        int,
        Field(strict=True, ge=0, le=4294967295, description="End offset, exclusive."),
    ]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="TextRange.swift" href="/reference/models/TextRange.swift">Download TextRange.swift</a>

```swift
/// Unicode scalar range within a block's text.
public struct TextRange: Codable, Equatable, Sendable {
    /// Start offset, inclusive.
    public var start: UInt32
    /// End offset, exclusive.
    public var end: UInt32

    public init(start: UInt32, end: UInt32) {
        self.start = start
        self.end = end
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="TextRange.kt" href="/reference/models/TextRange.kt">Download TextRange.kt</a>

```kotlin
@Serializable
data class TextRange(
    val `start`: UInt,
    val `end`: UInt,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="TextRange.cs" href="/reference/models/TextRange.cs">Download TextRange.cs</a>

```csharp
public record TextRange
{
    [JsonPropertyName("start")]
    public required uint @start { get; init; }
    [JsonPropertyName("end")]
    public required uint @end { get; init; }
}
```

</Tab>
</Tabs>
