# LogTone (https://docs.exegia.co/core/models/log-tone)

## Values [#values]

`info` · `success` · `error`

**Used by** [ConversionLog](/core/models/conversion-log)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="LogTone.ts" href="/reference/models/LogTone.ts">Download LogTone.ts</a>

```typescript
/** Severity of a conversion log line. */
export type LogTone = "info" | "success" | "error"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="LogTone.rs" href="/reference/models/LogTone.rs">Download LogTone.rs</a>

```rust
/// Severity of a conversion log line.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LogTone {
    /// `info`
    #[serde(rename = "info")]
    Info,
    /// `success`
    #[serde(rename = "success")]
    Success,
    /// `error`
    #[serde(rename = "error")]
    Error,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="LogTone.py" href="/reference/models/LogTone.py">Download LogTone.py</a>

```python
type LogTone = Literal["info", "success", "error"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="LogTone.swift" href="/reference/models/LogTone.swift">Download LogTone.swift</a>

```swift
/// Severity of a conversion log line.
public enum LogTone: String, Codable, Equatable, Sendable {
    case info = "info"
    case success = "success"
    case error = "error"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="LogTone.kt" href="/reference/models/LogTone.kt">Download LogTone.kt</a>

```kotlin
@Serializable
enum class LogTone {
    @SerialName("info") Info,
    @SerialName("success") Success,
    @SerialName("error") Error
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="LogTone.cs" href="/reference/models/LogTone.cs">Download LogTone.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<LogTone>))]
public enum LogTone
{
    [JsonStringEnumMemberName("info")] Info,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}
```

</Tab>
</Tabs>
