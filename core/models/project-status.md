# ProjectStatus (https://docs.exegia.co/core/models/project-status)

## Values [#values]

`draft` · `started` · `ready-for-review` · `published` · `failed`

**Used by** [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ProjectStatus.ts" href="/reference/models/ProjectStatus.ts">Download ProjectStatus.ts</a>

```typescript
/** Workflow status for a project. */
export type ProjectStatus = "draft" | "started" | "ready-for-review" | "published" | "failed"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ProjectStatus.rs" href="/reference/models/ProjectStatus.rs">Download ProjectStatus.rs</a>

```rust
/// Workflow status for a project.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ProjectStatus {
    /// `draft`
    #[serde(rename = "draft")]
    Draft,
    /// `started`
    #[serde(rename = "started")]
    Started,
    /// `ready-for-review`
    #[serde(rename = "ready-for-review")]
    ReadyForReview,
    /// `published`
    #[serde(rename = "published")]
    Published,
    /// `failed`
    #[serde(rename = "failed")]
    Failed,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ProjectStatus.py" href="/reference/models/ProjectStatus.py">Download ProjectStatus.py</a>

```python
type ProjectStatus = Literal["draft", "started", "ready-for-review", "published", "failed"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ProjectStatus.swift" href="/reference/models/ProjectStatus.swift">Download ProjectStatus.swift</a>

```swift
/// Workflow status for a project.
public enum ProjectStatus: String, Codable, Equatable, Sendable {
    case draft = "draft"
    case started = "started"
    case readyForReview = "ready-for-review"
    case published = "published"
    case failed = "failed"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ProjectStatus.kt" href="/reference/models/ProjectStatus.kt">Download ProjectStatus.kt</a>

```kotlin
@Serializable
enum class ProjectStatus {
    @SerialName("draft") Draft,
    @SerialName("started") Started,
    @SerialName("ready-for-review") ReadyForReview,
    @SerialName("published") Published,
    @SerialName("failed") Failed
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ProjectStatus.cs" href="/reference/models/ProjectStatus.cs">Download ProjectStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<ProjectStatus>))]
public enum ProjectStatus
{
    [JsonStringEnumMemberName("draft")] Draft,
    [JsonStringEnumMemberName("started")] Started,
    [JsonStringEnumMemberName("ready-for-review")] ReadyForReview,
    [JsonStringEnumMemberName("published")] Published,
    [JsonStringEnumMemberName("failed")] Failed
}
```

</Tab>
</Tabs>
