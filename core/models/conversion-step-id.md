# ConversionStepId (https://docs.exegia.co/core/models/conversion-step-id)

## Values [#values]

`receive` · `validate` · `convert` · `index`

**Used by** [ConversionLog](/core/models/conversion-log), [ConversionStep](/core/models/conversion-step)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ConversionStepId.ts" href="/reference/models/ConversionStepId.ts">Download ConversionStepId.ts</a>

```typescript
/** Conversion pipeline step. */
export type ConversionStepId = "receive" | "validate" | "convert" | "index"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ConversionStepId.rs" href="/reference/models/ConversionStepId.rs">Download ConversionStepId.rs</a>

```rust
/// Conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStepId {
    /// `receive`
    #[serde(rename = "receive")]
    Receive,
    /// `validate`
    #[serde(rename = "validate")]
    Validate,
    /// `convert`
    #[serde(rename = "convert")]
    Convert,
    /// `index`
    #[serde(rename = "index")]
    Index,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ConversionStepId.py" href="/reference/models/ConversionStepId.py">Download ConversionStepId.py</a>

```python
type ConversionStepId = Literal["receive", "validate", "convert", "index"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ConversionStepId.swift" href="/reference/models/ConversionStepId.swift">Download ConversionStepId.swift</a>

```swift
/// Conversion pipeline step.
public enum ConversionStepId: String, Codable, Equatable, Sendable {
    case receive = "receive"
    case validate = "validate"
    case convert = "convert"
    case index = "index"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ConversionStepId.kt" href="/reference/models/ConversionStepId.kt">Download ConversionStepId.kt</a>

```kotlin
@Serializable
enum class ConversionStepId {
    @SerialName("receive") Receive,
    @SerialName("validate") Validate,
    @SerialName("convert") Convert,
    @SerialName("index") Index
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ConversionStepId.cs" href="/reference/models/ConversionStepId.cs">Download ConversionStepId.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepId>))]
public enum ConversionStepId
{
    [JsonStringEnumMemberName("receive")] Receive,
    [JsonStringEnumMemberName("validate")] Validate,
    [JsonStringEnumMemberName("convert")] Convert,
    [JsonStringEnumMemberName("index")] Index
}
```

</Tab>
</Tabs>
