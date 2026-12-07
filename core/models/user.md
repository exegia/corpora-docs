# User (https://docs.exegia.co/core/models/user)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `Uuid` | User identity. |
| `username` | `String` | Handle used in mentions and links, without the @. |
| `email` | `String` | Email address. |
| `name` | `String?` | Full name, shown across Corpora. |
| `avatar_url` | `String?` | Portrait image URL; the UI falls back to initials. |
| `vocation` | `String?` | One of VOCATIONS, or a value written before the list existed. |
| `tradition` | `String?` | One of TRADITIONS, or a value written before the list existed. |
| `languages` | `String?` | Working languages, freeform. |
| `affiliation` | `String?` | Institution or society. |
| `website` | `String?` | Personal or academic site, without the scheme. |
| `bio` | `String?` | Short profile summary. |
| `created_at` | `Timestamp` | Account creation time. |
| `updated_at` | `Timestamp?` | Last profile update. |

**Depends on** [Timestamp](/core/models/timestamp), [Uuid](/core/models/uuid)

**Used by** [Project](/core/models/project), [ProjectLicense](/core/models/project-license)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="User.ts" href="/reference/models/User.ts">Download User.ts</a>

```typescript
/** Directory user with profile fields. */
export interface User {
  /** User identity. */
  id: string
  /** Handle used in mentions and links, without the @. */
  username: string
  /** Email address. */
  email: string
  /** Full name, shown across Corpora. */
  name: string | null
  /** Portrait image URL; the UI falls back to initials. */
  avatarUrl: string | null
  /** One of VOCATIONS, or a value written before the list existed. */
  vocation: string | null
  /** One of TRADITIONS, or a value written before the list existed. */
  tradition: string | null
  /** Working languages, freeform. */
  languages: string | null
  /** Institution or society. */
  affiliation: string | null
  /** Personal or academic site, without the scheme. */
  website: string | null
  /** Short profile summary. */
  bio: string | null
  /** Account creation time. */
  createdAt: string
  /** Last profile update. */
  updatedAt: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="User.rs" href="/reference/models/User.rs">Download User.rs</a>

```rust
/// Directory user with profile fields.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct User {
    /// User identity.
    pub id: uuid::Uuid,
    /// Handle used in mentions and links, without the @.
    pub username: String,
    /// Email address.
    pub email: String,
    /// Full name, shown across Corpora.
    pub name: Option<String>,
    /// Portrait image URL; the UI falls back to initials.
    pub avatar_url: Option<String>,
    /// One of VOCATIONS, or a value written before the list existed.
    pub vocation: Option<String>,
    /// One of TRADITIONS, or a value written before the list existed.
    pub tradition: Option<String>,
    /// Working languages, freeform.
    pub languages: Option<String>,
    /// Institution or society.
    pub affiliation: Option<String>,
    /// Personal or academic site, without the scheme.
    pub website: Option<String>,
    /// Short profile summary.
    pub bio: Option<String>,
    /// Account creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last profile update.
    pub updated_at: Option<chrono::DateTime<chrono::Utc>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="User.py" href="/reference/models/User.py">Download User.py</a>

```python
User = TypedDict("User", {
    "id": "str",
    "username": "str",
    "email": "str",
    "name": "str | None",
    "avatar_url": "str | None",
    "vocation": "str | None",
    "tradition": "str | None",
    "languages": "str | None",
    "affiliation": "str | None",
    "website": "str | None",
    "bio": "str | None",
    "created_at": "str",
    "updated_at": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="User.swift" href="/reference/models/User.swift">Download User.swift</a>

```swift
/// Directory user with profile fields.
public struct User: Codable, Equatable, Sendable {
    /// User identity.
    public var id: UUID
    /// Handle used in mentions and links, without the @.
    public var username: String
    /// Email address.
    public var email: String
    /// Full name, shown across Corpora.
    public var name: String?
    /// Portrait image URL; the UI falls back to initials.
    public var avatarUrl: String?
    /// One of VOCATIONS, or a value written before the list existed.
    public var vocation: String?
    /// One of TRADITIONS, or a value written before the list existed.
    public var tradition: String?
    /// Working languages, freeform.
    public var languages: String?
    /// Institution or society.
    public var affiliation: String?
    /// Personal or academic site, without the scheme.
    public var website: String?
    /// Short profile summary.
    public var bio: String?
    /// Account creation time.
    public var createdAt: Date
    /// Last profile update.
    public var updatedAt: Date?

    private enum CodingKeys: String, CodingKey {
        case id
        case username
        case email
        case name
        case avatarUrl = "avatar_url"
        case vocation
        case tradition
        case languages
        case affiliation
        case website
        case bio
        case createdAt = "created_at"
        case updatedAt = "updated_at"
    }

    public init(id: UUID, username: String, email: String, name: String? = nil, avatarUrl: String? = nil, vocation: String? = nil, tradition: String? = nil, languages: String? = nil, affiliation: String? = nil, website: String? = nil, bio: String? = nil, createdAt: Date, updatedAt: Date? = nil) {
        self.id = id
        self.username = username
        self.email = email
        self.name = name
        self.avatarUrl = avatarUrl
        self.vocation = vocation
        self.tradition = tradition
        self.languages = languages
        self.affiliation = affiliation
        self.website = website
        self.bio = bio
        self.createdAt = createdAt
        self.updatedAt = updatedAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="User.kt" href="/reference/models/User.kt">Download User.kt</a>

```kotlin
@Serializable
data class User(
    val `id`: String,
    val `username`: String,
    val `email`: String,
    val `name`: String?,
    val `avatar_url`: String?,
    val `vocation`: String?,
    val `tradition`: String?,
    val `languages`: String?,
    val `affiliation`: String?,
    val `website`: String?,
    val `bio`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="User.cs" href="/reference/models/User.cs">Download User.cs</a>

```csharp
public record User
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("username")]
    public required string @username { get; init; }
    [JsonPropertyName("email")]
    public required string @email { get; init; }
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("avatar_url")]
    public required string? @avatar_url { get; init; }
    [JsonPropertyName("vocation")]
    public required string? @vocation { get; init; }
    [JsonPropertyName("tradition")]
    public required string? @tradition { get; init; }
    [JsonPropertyName("languages")]
    public required string? @languages { get; init; }
    [JsonPropertyName("affiliation")]
    public required string? @affiliation { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("bio")]
    public required string? @bio { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}
```

</Tab>
</Tabs>
