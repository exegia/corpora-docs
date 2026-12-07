# CorpusCommit (https://docs.exegia.co/core/models/corpus-commit)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `Uuid` | Commit record identity. |
| `document_id` | `Uuid` | Parent corpus document. References [CorpusDocument](/core/models/corpus-document).`id`. |
| `sha` | `String` | Commit SHA. |
| `message` | `String` | Commit message. |
| `author_name` | `String?` | Author name. |
| `author_email` | `String?` | Author email. |
| `branch` | `String?` | Branch name. |
| `committed_at` | `Timestamp?` | Commit timestamp. |

**Depends on** [CorpusDocument](/core/models/corpus-document), [Timestamp](/core/models/timestamp), [Uuid](/core/models/uuid)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusCommit.ts" href="/reference/models/CorpusCommit.ts">Download CorpusCommit.ts</a>

```typescript
/** One commit from the corpus' nested .git, newest first. */
export interface CorpusCommit {
  /** Commit record identity. */
  id: string
  /** Parent corpus document. */
  documentId: string
  /** Commit SHA. */
  sha: string
  /** Commit message. */
  message: string
  /** Author name. */
  authorName: string | null
  /** Author email. */
  authorEmail: string | null
  /** Branch name. */
  branch: string | null
  /** Commit timestamp. */
  committedAt: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusCommit.rs" href="/reference/models/CorpusCommit.rs">Download CorpusCommit.rs</a>

```rust
/// One commit from the corpus' nested .git, newest first.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusCommit {
    /// Commit record identity.
    pub id: uuid::Uuid,
    /// Parent corpus document.
    pub document_id: uuid::Uuid,
    /// Commit SHA.
    pub sha: String,
    /// Commit message.
    pub message: String,
    /// Author name.
    pub author_name: Option<String>,
    /// Author email.
    pub author_email: Option<String>,
    /// Branch name.
    pub branch: Option<String>,
    /// Commit timestamp.
    pub committed_at: Option<chrono::DateTime<chrono::Utc>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusCommit.py" href="/reference/models/CorpusCommit.py">Download CorpusCommit.py</a>

```python
CorpusCommit = TypedDict("CorpusCommit", {
    "id": "str",
    "document_id": "str",
    "sha": "str",
    "message": "str",
    "author_name": "str | None",
    "author_email": "str | None",
    "branch": "str | None",
    "committed_at": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusCommit.swift" href="/reference/models/CorpusCommit.swift">Download CorpusCommit.swift</a>

```swift
/// One commit from the corpus' nested .git, newest first.
public struct CorpusCommit: Codable, Equatable, Sendable {
    /// Commit record identity.
    public var id: UUID
    /// Parent corpus document.
    public var documentId: UUID
    /// Commit SHA.
    public var sha: String
    /// Commit message.
    public var message: String
    /// Author name.
    public var authorName: String?
    /// Author email.
    public var authorEmail: String?
    /// Branch name.
    public var branch: String?
    /// Commit timestamp.
    public var committedAt: Date?

    private enum CodingKeys: String, CodingKey {
        case id
        case documentId = "document_id"
        case sha
        case message
        case authorName = "author_name"
        case authorEmail = "author_email"
        case branch
        case committedAt = "committed_at"
    }

    public init(id: UUID, documentId: UUID, sha: String, message: String, authorName: String? = nil, authorEmail: String? = nil, branch: String? = nil, committedAt: Date? = nil) {
        self.id = id
        self.documentId = documentId
        self.sha = sha
        self.message = message
        self.authorName = authorName
        self.authorEmail = authorEmail
        self.branch = branch
        self.committedAt = committedAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusCommit.kt" href="/reference/models/CorpusCommit.kt">Download CorpusCommit.kt</a>

```kotlin
@Serializable
data class CorpusCommit(
    val `id`: String,
    val `document_id`: String,
    val `sha`: String,
    val `message`: String,
    val `author_name`: String?,
    val `author_email`: String?,
    val `branch`: String?,
    val `committed_at`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusCommit.cs" href="/reference/models/CorpusCommit.cs">Download CorpusCommit.cs</a>

```csharp
public record CorpusCommit
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("document_id")]
    public required string @document_id { get; init; }
    [JsonPropertyName("sha")]
    public required string @sha { get; init; }
    [JsonPropertyName("message")]
    public required string @message { get; init; }
    [JsonPropertyName("author_name")]
    public required string? @author_name { get; init; }
    [JsonPropertyName("author_email")]
    public required string? @author_email { get; init; }
    [JsonPropertyName("branch")]
    public required string? @branch { get; init; }
    [JsonPropertyName("committed_at")]
    public required string? @committed_at { get; init; }
}
```

</Tab>
</Tabs>
