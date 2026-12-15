# Project (https://docs.exegia.co/core/models/project)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `Uuid` | Project identity. |
| `name` | `String` | Project name. |
| `description` | `String?` | Project description. |
| `status` | `ProjectStatus` | Workflow status. |
| `type` | `DocumentType?` | Document type that drives conversion. |
| `language` | `LanguageType[]?` | Source languages for scriptural types; empty when not applicable. |
| `category` | `CategoryType?` | Content category for categorized types. |
| `creator_id` | `Uuid` | Creating user; never null (FR-015). References [User](/core/models/user).`id`. |
| `organization_id` | `Uuid?` | Owning organization. References [Organization](/core/models/organization).`id`. |
| `created_at` | `Timestamp` | Creation time. |
| `updated_at` | `Timestamp` | Last update time. |

**Depends on** [CategoryType](/core/models/category-type), [DocumentType](/core/models/document-type), [LanguageType](/core/models/language-type), [Organization](/core/models/organization), [ProjectStatus](/core/models/project-status), [Timestamp](/core/models/timestamp), [User](/core/models/user), [Uuid](/core/models/uuid)

**Used by** [CorpusDocument](/core/models/corpus-document), [ProjectCorpusLink](/core/models/project-corpus-link), [ProjectLicense](/core/models/project-license)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Project.ts" href="/reference/models/Project.ts">Download Project.ts</a>

```typescript
/** A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007). */
export interface Project {
  /** Project identity. */
  id: string
  /** Project name. */
  name: string
  /** Project description. */
  description: string | null
  /** Workflow status. */
  status: ProjectStatus
  /** Document type that drives conversion. */
  type: DocumentType | null
  /** Source languages for scriptural types; empty when not applicable. */
  language: LanguageType[] | null
  /** Content category for categorized types. */
  category: CategoryType | null
  /** Creating user; never null (FR-015). */
  creatorId: string
  /** Owning organization. */
  organizationId: string | null
  /** Creation time. */
  createdAt: string
  /** Last update time. */
  updatedAt: string
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Project.rs" href="/reference/models/Project.rs">Download Project.rs</a>

```rust
/// A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Project {
    /// Project identity.
    pub id: uuid::Uuid,
    /// Project name.
    pub name: String,
    /// Project description.
    pub description: Option<String>,
    /// Workflow status.
    pub status: ProjectStatus,
    /// Document type that drives conversion.
    #[serde(rename = "type")]
    pub r#type: Option<DocumentType>,
    /// Source languages for scriptural types; empty when not applicable.
    pub language: Option<Vec<LanguageType>>,
    /// Content category for categorized types.
    pub category: Option<CategoryType>,
    /// Creating user; never null (FR-015).
    pub creator_id: uuid::Uuid,
    /// Owning organization.
    pub organization_id: Option<uuid::Uuid>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last update time.
    pub updated_at: chrono::DateTime<chrono::Utc>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Project.py" href="/reference/models/Project.py">Download Project.py</a>

```python
Project = TypedDict("Project", {
    "id": "str",
    "name": "str",
    "description": "str | None",
    "status": "ProjectStatus",
    "type": "DocumentType | None",
    "language": "list[LanguageType] | None",
    "category": "CategoryType | None",
    "creator_id": "str",
    "organization_id": "str | None",
    "created_at": "str",
    "updated_at": "str",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Project.swift" href="/reference/models/Project.swift">Download Project.swift</a>

```swift
/// A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007).
public struct Project: Codable, Equatable, Sendable {
    /// Project identity.
    public var id: UUID
    /// Project name.
    public var name: String
    /// Project description.
    public var description: String?
    /// Workflow status.
    public var status: ProjectStatus
    /// Document type that drives conversion.
    public var type: DocumentType?
    /// Source languages for scriptural types; empty when not applicable.
    public var language: [LanguageType]?
    /// Content category for categorized types.
    public var category: CategoryType?
    /// Creating user; never null (FR-015).
    public var creatorId: UUID
    /// Owning organization.
    public var organizationId: UUID?
    /// Creation time.
    public var createdAt: Date
    /// Last update time.
    public var updatedAt: Date

    private enum CodingKeys: String, CodingKey {
        case id
        case name
        case description
        case status
        case type
        case language
        case category
        case creatorId = "creator_id"
        case organizationId = "organization_id"
        case createdAt = "created_at"
        case updatedAt = "updated_at"
    }

    public init(id: UUID, name: String, description: String? = nil, status: ProjectStatus, type: DocumentType? = nil, language: [LanguageType]? = nil, category: CategoryType? = nil, creatorId: UUID, organizationId: UUID? = nil, createdAt: Date, updatedAt: Date) {
        self.id = id
        self.name = name
        self.description = description
        self.status = status
        self.type = type
        self.language = language
        self.category = category
        self.creatorId = creatorId
        self.organizationId = organizationId
        self.createdAt = createdAt
        self.updatedAt = updatedAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Project.kt" href="/reference/models/Project.kt">Download Project.kt</a>

```kotlin
@Serializable
data class Project(
    val `id`: String,
    val `name`: String,
    val `description`: String?,
    val `status`: ProjectStatus,
    val `type`: DocumentType?,
    val `language`: List<LanguageType>?,
    val `category`: CategoryType?,
    val `creator_id`: String,
    val `organization_id`: String?,
    val `created_at`: String,
    val `updated_at`: String,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Project.cs" href="/reference/models/Project.cs">Download Project.cs</a>

```csharp
public record Project
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("status")]
    public required ProjectStatus @status { get; init; }
    [JsonPropertyName("type")]
    public required DocumentType? @type { get; init; }
    [JsonPropertyName("language")]
    public required List<LanguageType>? @language { get; init; }
    [JsonPropertyName("category")]
    public required CategoryType? @category { get; init; }
    [JsonPropertyName("creator_id")]
    public required string @creator_id { get; init; }
    [JsonPropertyName("organization_id")]
    public required string? @organization_id { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string @updated_at { get; init; }
}
```

</Tab>
</Tabs>
