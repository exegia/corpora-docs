# JobStatusMessage (https://docs.exegia.co/core/models/job-status-message)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `String` | Job id. |
| `source_format` | `String` | Input format. |
| `name` | `String` | Original file name. |
| `display_name` | `String?` | Source-derived title; null while queued. |
| `status` | `JobStatus` | Job status. |
| `created_at` | `EpochMillis` | Job creation time. |
| `started_at` | `EpochMillis?` | Processing start time. |
| `finished_at` | `EpochMillis?` | Completion time. |
| `error` | `String?` | Error message. |
| `logs` | `String[]` | Log lines. |
| `last_log` | `String?` | Most recent log line. |
| `result_filename` | `String` | Slug of display_name, always *.corpus. |
| `download_ready` | `bool` | Archive available for download. |

**Depends on** [EpochMillis](/core/models/epoch-millis), [JobStatus](/core/models/job-status)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="JobStatusMessage.ts" href="/reference/models/JobStatusMessage.ts">Download JobStatusMessage.ts</a>

```typescript
/** ConversionJob.to_dict() - identical shape for polling and WS frames. */
export interface JobStatusMessage {
  /** Job id. */
  id: string
  /** Input format. */
  sourceFormat: string
  /** Original file name. */
  name: string
  /** Source-derived title; null while queued. */
  displayName: string | null
  /** Job status. */
  status: JobStatus
  /** Job creation time. */
  createdAt: number
  /** Processing start time. */
  startedAt: number | null
  /** Completion time. */
  finishedAt: number | null
  /** Error message. */
  error: string | null
  /** Log lines. */
  logs: string[]
  /** Most recent log line. */
  lastLog: string | null
  /** Slug of display_name, always *.corpus. */
  resultFilename: string
  /** Archive available for download. */
  downloadReady: boolean
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="JobStatusMessage.rs" href="/reference/models/JobStatusMessage.rs">Download JobStatusMessage.rs</a>

```rust
/// ConversionJob.to_dict() - identical shape for polling and WS frames.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct JobStatusMessage {
    /// Job id.
    pub id: String,
    /// Input format.
    pub source_format: String,
    /// Original file name.
    pub name: String,
    /// Source-derived title; null while queued.
    pub display_name: Option<String>,
    /// Job status.
    pub status: JobStatus,
    /// Job creation time.
    pub created_at: i64,
    /// Processing start time.
    pub started_at: Option<i64>,
    /// Completion time.
    pub finished_at: Option<i64>,
    /// Error message.
    pub error: Option<String>,
    /// Log lines.
    pub logs: Vec<String>,
    /// Most recent log line.
    pub last_log: Option<String>,
    /// Slug of display_name, always *.corpus.
    pub result_filename: String,
    /// Archive available for download.
    pub download_ready: bool,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="JobStatusMessage.py" href="/reference/models/JobStatusMessage.py">Download JobStatusMessage.py</a>

```python
JobStatusMessage = TypedDict("JobStatusMessage", {
    "id": "str",
    "source_format": "str",
    "name": "str",
    "display_name": "str | None",
    "status": "JobStatus",
    "created_at": "int",
    "started_at": "int | None",
    "finished_at": "int | None",
    "error": "str | None",
    "logs": "list[str]",
    "last_log": "str | None",
    "result_filename": "str",
    "download_ready": "bool",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="JobStatusMessage.swift" href="/reference/models/JobStatusMessage.swift">Download JobStatusMessage.swift</a>

```swift
/// ConversionJob.to_dict() - identical shape for polling and WS frames.
public struct JobStatusMessage: Codable, Equatable, Sendable {
    /// Job id.
    public var id: String
    /// Input format.
    public var sourceFormat: String
    /// Original file name.
    public var name: String
    /// Source-derived title; null while queued.
    public var displayName: String?
    /// Job status.
    public var status: JobStatus
    /// Job creation time.
    public var createdAt: Int64
    /// Processing start time.
    public var startedAt: Int64?
    /// Completion time.
    public var finishedAt: Int64?
    /// Error message.
    public var error: String?
    /// Log lines.
    public var logs: [String]
    /// Most recent log line.
    public var lastLog: String?
    /// Slug of display_name, always *.corpus.
    public var resultFilename: String
    /// Archive available for download.
    public var downloadReady: Bool

    private enum CodingKeys: String, CodingKey {
        case id
        case sourceFormat = "source_format"
        case name
        case displayName = "display_name"
        case status
        case createdAt = "created_at"
        case startedAt = "started_at"
        case finishedAt = "finished_at"
        case error
        case logs
        case lastLog = "last_log"
        case resultFilename = "result_filename"
        case downloadReady = "download_ready"
    }

    public init(id: String, sourceFormat: String, name: String, displayName: String? = nil, status: JobStatus, createdAt: Int64, startedAt: Int64? = nil, finishedAt: Int64? = nil, error: String? = nil, logs: [String], lastLog: String? = nil, resultFilename: String, downloadReady: Bool) {
        self.id = id
        self.sourceFormat = sourceFormat
        self.name = name
        self.displayName = displayName
        self.status = status
        self.createdAt = createdAt
        self.startedAt = startedAt
        self.finishedAt = finishedAt
        self.error = error
        self.logs = logs
        self.lastLog = lastLog
        self.resultFilename = resultFilename
        self.downloadReady = downloadReady
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="JobStatusMessage.kt" href="/reference/models/JobStatusMessage.kt">Download JobStatusMessage.kt</a>

```kotlin
@Serializable
data class JobStatusMessage(
    val `id`: String,
    val `source_format`: String,
    val `name`: String,
    val `display_name`: String?,
    val `status`: JobStatus,
    val `created_at`: Long,
    val `started_at`: Long?,
    val `finished_at`: Long?,
    val `error`: String?,
    val `logs`: List<String>,
    val `last_log`: String?,
    val `result_filename`: String,
    val `download_ready`: Boolean,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="JobStatusMessage.cs" href="/reference/models/JobStatusMessage.cs">Download JobStatusMessage.cs</a>

```csharp
public record JobStatusMessage
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("source_format")]
    public required string @source_format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("display_name")]
    public required string? @display_name { get; init; }
    [JsonPropertyName("status")]
    public required JobStatus @status { get; init; }
    [JsonPropertyName("created_at")]
    public required long @created_at { get; init; }
    [JsonPropertyName("started_at")]
    public required long? @started_at { get; init; }
    [JsonPropertyName("finished_at")]
    public required long? @finished_at { get; init; }
    [JsonPropertyName("error")]
    public required string? @error { get; init; }
    [JsonPropertyName("logs")]
    public required List<string> @logs { get; init; }
    [JsonPropertyName("last_log")]
    public required string? @last_log { get; init; }
    [JsonPropertyName("result_filename")]
    public required string @result_filename { get; init; }
    [JsonPropertyName("download_ready")]
    public required bool @download_ready { get; init; }
}
```

</Tab>
</Tabs>
