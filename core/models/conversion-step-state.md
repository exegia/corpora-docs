# ConversionStepState (https://docs.exegia.co/core/models/conversion-step-state)

## Values [#values]

`pending` · `active` · `completed` · `failed`

**Used by** [ConversionStep](/core/models/conversion-step)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ConversionStepState.ts" href="/reference/models/ConversionStepState.ts">Download ConversionStepState.ts</a>

```typescript
/** State of a conversion pipeline step. */
export type ConversionStepState = "pending" | "active" | "completed" | "failed"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ConversionStepState.rs" href="/reference/models/ConversionStepState.rs">Download ConversionStepState.rs</a>

```rust
/// State of a conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStepState {
    /// `pending`
    #[serde(rename = "pending")]
    Pending,
    /// `active`
    #[serde(rename = "active")]
    Active,
    /// `completed`
    #[serde(rename = "completed")]
    Completed,
    /// `failed`
    #[serde(rename = "failed")]
    Failed,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ConversionStepState.py" href="/reference/models/ConversionStepState.py">Download ConversionStepState.py</a>

```python
type ConversionStepState = Literal["pending", "active", "completed", "failed"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ConversionStepState.swift" href="/reference/models/ConversionStepState.swift">Download ConversionStepState.swift</a>

```swift
/// State of a conversion pipeline step.
public enum ConversionStepState: String, Codable, Equatable, Sendable {
    case pending = "pending"
    case active = "active"
    case completed = "completed"
    case failed = "failed"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ConversionStepState.kt" href="/reference/models/ConversionStepState.kt">Download ConversionStepState.kt</a>

```kotlin
@Serializable
enum class ConversionStepState {
    @SerialName("pending") Pending,
    @SerialName("active") Active,
    @SerialName("completed") Completed,
    @SerialName("failed") Failed
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ConversionStepState.cs" href="/reference/models/ConversionStepState.cs">Download ConversionStepState.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepState>))]
public enum ConversionStepState
{
    [JsonStringEnumMemberName("pending")] Pending,
    [JsonStringEnumMemberName("active")] Active,
    [JsonStringEnumMemberName("completed")] Completed,
    [JsonStringEnumMemberName("failed")] Failed
}
```

</Tab>
</Tabs>
