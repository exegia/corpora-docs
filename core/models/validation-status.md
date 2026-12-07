# ValidationStatus (https://docs.exegia.co/core/models/validation-status)

## Values [#values]

`running` · `valid` · `invalid` · `skipped`

**Used by** [ValidationOutcome](/core/models/validation-outcome)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ValidationStatus.ts" href="/reference/models/ValidationStatus.ts">Download ValidationStatus.ts</a>

```typescript
/** Post-conversion validation verdict. */
export type ValidationStatus = "running" | "valid" | "invalid" | "skipped"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ValidationStatus.rs" href="/reference/models/ValidationStatus.rs">Download ValidationStatus.rs</a>

```rust
/// Post-conversion validation verdict.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ValidationStatus {
    /// `running`
    #[serde(rename = "running")]
    Running,
    /// `valid`
    #[serde(rename = "valid")]
    Valid,
    /// `invalid`
    #[serde(rename = "invalid")]
    Invalid,
    /// `skipped`
    #[serde(rename = "skipped")]
    Skipped,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ValidationStatus.py" href="/reference/models/ValidationStatus.py">Download ValidationStatus.py</a>

```python
type ValidationStatus = Literal["running", "valid", "invalid", "skipped"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ValidationStatus.swift" href="/reference/models/ValidationStatus.swift">Download ValidationStatus.swift</a>

```swift
/// Post-conversion validation verdict.
public enum ValidationStatus: String, Codable, Equatable, Sendable {
    case running = "running"
    case valid = "valid"
    case invalid = "invalid"
    case skipped = "skipped"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ValidationStatus.kt" href="/reference/models/ValidationStatus.kt">Download ValidationStatus.kt</a>

```kotlin
@Serializable
enum class ValidationStatus {
    @SerialName("running") Running,
    @SerialName("valid") Valid,
    @SerialName("invalid") Invalid,
    @SerialName("skipped") Skipped
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ValidationStatus.cs" href="/reference/models/ValidationStatus.cs">Download ValidationStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<ValidationStatus>))]
public enum ValidationStatus
{
    [JsonStringEnumMemberName("running")] Running,
    [JsonStringEnumMemberName("valid")] Valid,
    [JsonStringEnumMemberName("invalid")] Invalid,
    [JsonStringEnumMemberName("skipped")] Skipped
}
```

</Tab>
</Tabs>
