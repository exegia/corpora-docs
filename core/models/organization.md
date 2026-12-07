# Organization (https://docs.exegia.co/core/models/organization)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `Uuid` | Organization identity. |
| `name` | `String` | Organization name. |
| `website` | `String?` | Organization website. |
| `created_at` | `Timestamp` | Creation time. |

**Depends on** [Timestamp](/core/models/timestamp), [Uuid](/core/models/uuid)

**Used by** [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Organization.ts" href="/reference/models/Organization.ts">Download Organization.ts</a>

```typescript
/** Organization or institution owning projects. */
export interface Organization {
  /** Organization identity. */
  id: string
  /** Organization name. */
  name: string
  /** Organization website. */
  website: string | null
  /** Creation time. */
  createdAt: string
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Organization.rs" href="/reference/models/Organization.rs">Download Organization.rs</a>

```rust
/// Organization or institution owning projects.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Organization {
    /// Organization identity.
    pub id: uuid::Uuid,
    /// Organization name.
    pub name: String,
    /// Organization website.
    pub website: Option<String>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Organization.py" href="/reference/models/Organization.py">Download Organization.py</a>

```python
Organization = TypedDict("Organization", {
    "id": "str",
    "name": "str",
    "website": "str | None",
    "created_at": "str",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Organization.swift" href="/reference/models/Organization.swift">Download Organization.swift</a>

```swift
/// Organization or institution owning projects.
public struct Organization: Codable, Equatable, Sendable {
    /// Organization identity.
    public var id: UUID
    /// Organization name.
    public var name: String
    /// Organization website.
    public var website: String?
    /// Creation time.
    public var createdAt: Date

    private enum CodingKeys: String, CodingKey {
        case id
        case name
        case website
        case createdAt = "created_at"
    }

    public init(id: UUID, name: String, website: String? = nil, createdAt: Date) {
        self.id = id
        self.name = name
        self.website = website
        self.createdAt = createdAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Organization.kt" href="/reference/models/Organization.kt">Download Organization.kt</a>

```kotlin
@Serializable
data class Organization(
    val `id`: String,
    val `name`: String,
    val `website`: String?,
    val `created_at`: String,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Organization.cs" href="/reference/models/Organization.cs">Download Organization.cs</a>

```csharp
public record Organization
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
}
```

</Tab>
</Tabs>
