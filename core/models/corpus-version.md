# CorpusVersion (https://docs.exegia.co/core/models/corpus-version)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `String` | Version id. |
| `label` | `String` | Version label. |
| `title` | `String` | Version title. |
| `at` | `String` | Version timestamp. |
| `current` | `bool` | True for the current version. |
| `snapshot_key` | `String?` | Snapshot storage key. |
| `files` | `CorpusVersionFile[]?` | Changed files. |
| `notes` | `String[]?` | Version notes. |

**Depends on** [CorpusVersionFile](/core/models/corpus-version-file)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusVersion.ts" href="/reference/models/CorpusVersion.ts">Download CorpusVersion.ts</a>

```typescript
/** GET .../versions row - history.yml. */
export interface CorpusVersion {
  /** Version id. */
  id: string
  /** Version label. */
  label: string
  /** Version title. */
  title: string
  /** Version timestamp. */
  at: string
  /** True for the current version. */
  current: boolean
  /** Snapshot storage key. */
  snapshotKey: string | null
  /** Changed files. */
  files: CorpusVersionFile[] | null
  /** Version notes. */
  notes: string[] | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusVersion.rs" href="/reference/models/CorpusVersion.rs">Download CorpusVersion.rs</a>

```rust
/// GET .../versions row - history.yml.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusVersion {
    /// Version id.
    pub id: String,
    /// Version label.
    pub label: String,
    /// Version title.
    pub title: String,
    /// Version timestamp.
    pub at: String,
    /// True for the current version.
    pub current: bool,
    /// Snapshot storage key.
    pub snapshot_key: Option<String>,
    /// Changed files.
    pub files: Option<Vec<CorpusVersionFile>>,
    /// Version notes.
    pub notes: Option<Vec<String>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusVersion.py" href="/reference/models/CorpusVersion.py">Download CorpusVersion.py</a>

```python
CorpusVersion = TypedDict("CorpusVersion", {
    "id": "str",
    "label": "str",
    "title": "str",
    "at": "str",
    "current": "bool",
    "snapshot_key": "str | None",
    "files": "list[CorpusVersionFile] | None",
    "notes": "list[str] | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusVersion.swift" href="/reference/models/CorpusVersion.swift">Download CorpusVersion.swift</a>

```swift
/// GET .../versions row - history.yml.
public struct CorpusVersion: Codable, Equatable, Sendable {
    /// Version id.
    public var id: String
    /// Version label.
    public var label: String
    /// Version title.
    public var title: String
    /// Version timestamp.
    public var at: String
    /// True for the current version.
    public var current: Bool
    /// Snapshot storage key.
    public var snapshotKey: String?
    /// Changed files.
    public var files: [CorpusVersionFile]?
    /// Version notes.
    public var notes: [String]?

    private enum CodingKeys: String, CodingKey {
        case id
        case label
        case title
        case at
        case current
        case snapshotKey = "snapshot_key"
        case files
        case notes
    }

    public init(id: String, label: String, title: String, at: String, current: Bool, snapshotKey: String? = nil, files: [CorpusVersionFile]? = nil, notes: [String]? = nil) {
        self.id = id
        self.label = label
        self.title = title
        self.at = at
        self.current = current
        self.snapshotKey = snapshotKey
        self.files = files
        self.notes = notes
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusVersion.kt" href="/reference/models/CorpusVersion.kt">Download CorpusVersion.kt</a>

```kotlin
@Serializable
data class CorpusVersion(
    val `id`: String,
    val `label`: String,
    val `title`: String,
    val `at`: String,
    val `current`: Boolean,
    val `snapshot_key`: String?,
    val `files`: List<CorpusVersionFile>?,
    val `notes`: List<String>?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusVersion.cs" href="/reference/models/CorpusVersion.cs">Download CorpusVersion.cs</a>

```csharp
public record CorpusVersion
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("label")]
    public required string @label { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("at")]
    public required string @at { get; init; }
    [JsonPropertyName("current")]
    public required bool @current { get; init; }
    [JsonPropertyName("snapshot_key")]
    public required string? @snapshot_key { get; init; }
    [JsonPropertyName("files")]
    public required List<CorpusVersionFile>? @files { get; init; }
    [JsonPropertyName("notes")]
    public required List<string>? @notes { get; init; }
}
```

</Tab>
</Tabs>
