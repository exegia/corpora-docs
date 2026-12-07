# ConversionLog (https://docs.exegia.co/core/models/conversion-log)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `step` | `ConversionStepId` | Pipeline step. |
| `text` | `String` | Log message. |
| `tone` | `LogTone` | Severity level. |

**Depends on** [ConversionStepId](/core/models/conversion-step-id), [LogTone](/core/models/log-tone)

**Used by** [ConversionStep](/core/models/conversion-step)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ConversionLog.ts" href="/reference/models/ConversionLog.ts">Download ConversionLog.ts</a>

```typescript
/** Log entry emitted by a conversion step. */
export interface ConversionLog {
  /** Pipeline step. */
  step: ConversionStepId
  /** Log message. */
  text: string
  /** Severity level. */
  tone: LogTone
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ConversionLog.rs" href="/reference/models/ConversionLog.rs">Download ConversionLog.rs</a>

```rust
/// Log entry emitted by a conversion step.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ConversionLog {
    /// Pipeline step.
    pub step: ConversionStepId,
    /// Log message.
    pub text: String,
    /// Severity level.
    pub tone: LogTone,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ConversionLog.py" href="/reference/models/ConversionLog.py">Download ConversionLog.py</a>

```python
ConversionLog = TypedDict("ConversionLog", {
    "step": "ConversionStepId",
    "text": "str",
    "tone": "LogTone",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ConversionLog.swift" href="/reference/models/ConversionLog.swift">Download ConversionLog.swift</a>

```swift
/// Log entry emitted by a conversion step.
public struct ConversionLog: Codable, Equatable, Sendable {
    /// Pipeline step.
    public var step: ConversionStepId
    /// Log message.
    public var text: String
    /// Severity level.
    public var tone: LogTone

    public init(step: ConversionStepId, text: String, tone: LogTone) {
        self.step = step
        self.text = text
        self.tone = tone
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ConversionLog.kt" href="/reference/models/ConversionLog.kt">Download ConversionLog.kt</a>

```kotlin
@Serializable
data class ConversionLog(
    val `step`: ConversionStepId,
    val `text`: String,
    val `tone`: LogTone,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ConversionLog.cs" href="/reference/models/ConversionLog.cs">Download ConversionLog.cs</a>

```csharp
public record ConversionLog
{
    [JsonPropertyName("step")]
    public required ConversionStepId @step { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("tone")]
    public required LogTone @tone { get; init; }
}
```

</Tab>
</Tabs>
