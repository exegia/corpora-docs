# JobStatus (https://docs.exegia.co/core/models/job-status)

## Values [#values]

`queued` · `running` · `succeeded` · `failed`

**Used by** [JobStatusMessage](/core/models/job-status-message)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="JobStatus.ts" href="/reference/models/JobStatus.ts">Download JobStatus.ts</a>

```typescript
/** Server-side conversion job lifecycle. */
export type JobStatus = "queued" | "running" | "succeeded" | "failed"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="JobStatus.rs" href="/reference/models/JobStatus.rs">Download JobStatus.rs</a>

```rust
/// Server-side conversion job lifecycle.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum JobStatus {
    /// `queued`
    #[serde(rename = "queued")]
    Queued,
    /// `running`
    #[serde(rename = "running")]
    Running,
    /// `succeeded`
    #[serde(rename = "succeeded")]
    Succeeded,
    /// `failed`
    #[serde(rename = "failed")]
    Failed,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="JobStatus.py" href="/reference/models/JobStatus.py">Download JobStatus.py</a>

```python
type JobStatus = Literal["queued", "running", "succeeded", "failed"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="JobStatus.swift" href="/reference/models/JobStatus.swift">Download JobStatus.swift</a>

```swift
/// Server-side conversion job lifecycle.
public enum JobStatus: String, Codable, Equatable, Sendable {
    case queued = "queued"
    case running = "running"
    case succeeded = "succeeded"
    case failed = "failed"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="JobStatus.kt" href="/reference/models/JobStatus.kt">Download JobStatus.kt</a>

```kotlin
@Serializable
enum class JobStatus {
    @SerialName("queued") Queued,
    @SerialName("running") Running,
    @SerialName("succeeded") Succeeded,
    @SerialName("failed") Failed
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="JobStatus.cs" href="/reference/models/JobStatus.cs">Download JobStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<JobStatus>))]
public enum JobStatus
{
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("running")] Running,
    [JsonStringEnumMemberName("succeeded")] Succeeded,
    [JsonStringEnumMemberName("failed")] Failed
}
```

</Tab>
</Tabs>
