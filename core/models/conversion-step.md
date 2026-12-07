# ConversionStep (https://docs.exegia.co/core/models/conversion-step)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `ConversionStepId` | Step identifier. |
| `title` | `String` | Display title. |
| `state` | `ConversionStepState` | Current state. |
| `logs` | `ConversionLog[]` | Step logs. |

**Depends on** [ConversionLog](/core/models/conversion-log), [ConversionStepId](/core/models/conversion-step-id), [ConversionStepState](/core/models/conversion-step-state)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ConversionStep.ts" href="/reference/models/ConversionStep.ts">Download ConversionStep.ts</a>

```typescript
/** State of a conversion pipeline step. */
export interface ConversionStep {
  /** Step identifier. */
  id: ConversionStepId
  /** Display title. */
  title: string
  /** Current state. */
  state: ConversionStepState
  /** Step logs. */
  logs: ConversionLog[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ConversionStep.rs" href="/reference/models/ConversionStep.rs">Download ConversionStep.rs</a>

```rust
/// State of a conversion pipeline step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ConversionStep {
    /// Step identifier.
    pub id: ConversionStepId,
    /// Display title.
    pub title: String,
    /// Current state.
    pub state: ConversionStepState,
    /// Step logs.
    pub logs: Vec<ConversionLog>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ConversionStep.py" href="/reference/models/ConversionStep.py">Download ConversionStep.py</a>

```python
ConversionStep = TypedDict("ConversionStep", {
    "id": "ConversionStepId",
    "title": "str",
    "state": "ConversionStepState",
    "logs": "list[ConversionLog]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ConversionStep.swift" href="/reference/models/ConversionStep.swift">Download ConversionStep.swift</a>

```swift
/// State of a conversion pipeline step.
public struct ConversionStep: Codable, Equatable, Sendable {
    /// Step identifier.
    public var id: ConversionStepId
    /// Display title.
    public var title: String
    /// Current state.
    public var state: ConversionStepState
    /// Step logs.
    public var logs: [ConversionLog]

    public init(id: ConversionStepId, title: String, state: ConversionStepState, logs: [ConversionLog]) {
        self.id = id
        self.title = title
        self.state = state
        self.logs = logs
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ConversionStep.kt" href="/reference/models/ConversionStep.kt">Download ConversionStep.kt</a>

```kotlin
@Serializable
data class ConversionStep(
    val `id`: ConversionStepId,
    val `title`: String,
    val `state`: ConversionStepState,
    val `logs`: List<ConversionLog>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ConversionStep.cs" href="/reference/models/ConversionStep.cs">Download ConversionStep.cs</a>

```csharp
public record ConversionStep
{
    [JsonPropertyName("id")]
    public required ConversionStepId @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("state")]
    public required ConversionStepState @state { get; init; }
    [JsonPropertyName("logs")]
    public required List<ConversionLog> @logs { get; init; }
}
```

</Tab>
</Tabs>
