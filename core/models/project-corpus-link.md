# ProjectCorpusLink (https://docs.exegia.co/core/models/project-corpus-link)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `project_id` | `Uuid` | Project. References [Project](/core/models/project).`id`. |
| `corpus_id` | `String` | Library corpus. References [LibraryCorpus](/core/models/library-corpus).`uid`. |
| `linked_at` | `Timestamp` | Link creation time. |

**Depends on** [LibraryCorpus](/core/models/library-corpus), [Project](/core/models/project), [Timestamp](/core/models/timestamp), [Uuid](/core/models/uuid)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ProjectCorpusLink.ts" href="/reference/models/ProjectCorpusLink.ts">Download ProjectCorpusLink.ts</a>

```typescript
/** Library corpora loaded alongside a project's dataset. */
export interface ProjectCorpusLink {
  /** Project. */
  projectId: string
  /** Library corpus. */
  corpusId: string
  /** Link creation time. */
  linkedAt: string
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ProjectCorpusLink.rs" href="/reference/models/ProjectCorpusLink.rs">Download ProjectCorpusLink.rs</a>

```rust
/// Library corpora loaded alongside a project's dataset.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ProjectCorpusLink {
    /// Project.
    pub project_id: uuid::Uuid,
    /// Library corpus.
    pub corpus_id: String,
    /// Link creation time.
    pub linked_at: chrono::DateTime<chrono::Utc>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ProjectCorpusLink.py" href="/reference/models/ProjectCorpusLink.py">Download ProjectCorpusLink.py</a>

```python
ProjectCorpusLink = TypedDict("ProjectCorpusLink", {
    "project_id": "str",
    "corpus_id": "str",
    "linked_at": "str",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ProjectCorpusLink.swift" href="/reference/models/ProjectCorpusLink.swift">Download ProjectCorpusLink.swift</a>

```swift
/// Library corpora loaded alongside a project's dataset.
public struct ProjectCorpusLink: Codable, Equatable, Sendable {
    /// Project.
    public var projectId: UUID
    /// Library corpus.
    public var corpusId: String
    /// Link creation time.
    public var linkedAt: Date

    private enum CodingKeys: String, CodingKey {
        case projectId = "project_id"
        case corpusId = "corpus_id"
        case linkedAt = "linked_at"
    }

    public init(projectId: UUID, corpusId: String, linkedAt: Date) {
        self.projectId = projectId
        self.corpusId = corpusId
        self.linkedAt = linkedAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ProjectCorpusLink.kt" href="/reference/models/ProjectCorpusLink.kt">Download ProjectCorpusLink.kt</a>

```kotlin
@Serializable
data class ProjectCorpusLink(
    val `project_id`: String,
    val `corpus_id`: String,
    val `linked_at`: String,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ProjectCorpusLink.cs" href="/reference/models/ProjectCorpusLink.cs">Download ProjectCorpusLink.cs</a>

```csharp
public record ProjectCorpusLink
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("corpus_id")]
    public required string @corpus_id { get; init; }
    [JsonPropertyName("linked_at")]
    public required string @linked_at { get; init; }
}
```

</Tab>
</Tabs>
