# ProjectLicense (https://docs.exegia.co/core/models/project-license)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `project_id` | `Uuid` | Project. References [Project](/core/models/project).`id`. |
| `licence_id` | `String` | Licence. References [License](/core/models/license).`id`. |
| `agreed_at` | `Timestamp?` | Agreement timestamp; null while pending. |
| `agreed_by_user_id` | `Uuid?` | Agreeing user; null together with agreed_at. References [User](/core/models/user).`id`. |

**Depends on** [License](/core/models/license), [Project](/core/models/project), [Timestamp](/core/models/timestamp), [User](/core/models/user), [Uuid](/core/models/uuid)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ProjectLicense.ts" href="/reference/models/ProjectLicense.ts">Download ProjectLicense.ts</a>

```typescript
/** Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null. */
export interface ProjectLicense {
  /** Project. */
  projectId: string
  /** Licence. */
  licenceId: string
  /** Agreement timestamp; null while pending. */
  agreedAt: string | null
  /** Agreeing user; null together with agreed_at. */
  agreedByUserId: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ProjectLicense.rs" href="/reference/models/ProjectLicense.rs">Download ProjectLicense.rs</a>

```rust
/// Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ProjectLicense {
    /// Project.
    pub project_id: uuid::Uuid,
    /// Licence.
    pub licence_id: String,
    /// Agreement timestamp; null while pending.
    pub agreed_at: Option<chrono::DateTime<chrono::Utc>>,
    /// Agreeing user; null together with agreed_at.
    pub agreed_by_user_id: Option<uuid::Uuid>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ProjectLicense.py" href="/reference/models/ProjectLicense.py">Download ProjectLicense.py</a>

```python
ProjectLicense = TypedDict("ProjectLicense", {
    "project_id": "str",
    "licence_id": "str",
    "agreed_at": "str | None",
    "agreed_by_user_id": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ProjectLicense.swift" href="/reference/models/ProjectLicense.swift">Download ProjectLicense.swift</a>

```swift
/// Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null.
public struct ProjectLicense: Codable, Equatable, Sendable {
    /// Project.
    public var projectId: UUID
    /// Licence.
    public var licenceId: String
    /// Agreement timestamp; null while pending.
    public var agreedAt: Date?
    /// Agreeing user; null together with agreed_at.
    public var agreedByUserId: UUID?

    private enum CodingKeys: String, CodingKey {
        case projectId = "project_id"
        case licenceId = "licence_id"
        case agreedAt = "agreed_at"
        case agreedByUserId = "agreed_by_user_id"
    }

    public init(projectId: UUID, licenceId: String, agreedAt: Date? = nil, agreedByUserId: UUID? = nil) {
        self.projectId = projectId
        self.licenceId = licenceId
        self.agreedAt = agreedAt
        self.agreedByUserId = agreedByUserId
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ProjectLicense.kt" href="/reference/models/ProjectLicense.kt">Download ProjectLicense.kt</a>

```kotlin
@Serializable
data class ProjectLicense(
    val `project_id`: String,
    val `licence_id`: String,
    val `agreed_at`: String?,
    val `agreed_by_user_id`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ProjectLicense.cs" href="/reference/models/ProjectLicense.cs">Download ProjectLicense.cs</a>

```csharp
public record ProjectLicense
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("licence_id")]
    public required string @licence_id { get; init; }
    [JsonPropertyName("agreed_at")]
    public required string? @agreed_at { get; init; }
    [JsonPropertyName("agreed_by_user_id")]
    public required string? @agreed_by_user_id { get; init; }
}
```

</Tab>
</Tabs>
