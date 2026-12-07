# LibraryCorpus (https://docs.exegia.co/core/models/library-corpus)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `uid` | `String` | Unique corpus identifier. |
| `name` | `String` | Display name. |
| `language` | `String?` | Primary language. |
| `type` | `String?` | Corpus type. |
| `category` | `String?` | Content category. |
| `version` | `String` | Corpus version. |
| `available` | `bool` | Availability flag. |

**Used by** [ProjectCorpusLink](/core/models/project-corpus-link)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="LibraryCorpus.ts" href="/reference/models/LibraryCorpus.ts">Download LibraryCorpus.ts</a>

```typescript
/** Published corpus in the library catalog. */
export interface LibraryCorpus {
  /** Unique corpus identifier. */
  uid: string
  /** Display name. */
  name: string
  /** Primary language. */
  language: string | null
  /** Corpus type. */
  type: string | null
  /** Content category. */
  category: string | null
  /** Corpus version. */
  version: string
  /** Availability flag. */
  available: boolean
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="LibraryCorpus.rs" href="/reference/models/LibraryCorpus.rs">Download LibraryCorpus.rs</a>

```rust
/// Published corpus in the library catalog.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct LibraryCorpus {
    /// Unique corpus identifier.
    pub uid: String,
    /// Display name.
    pub name: String,
    /// Primary language.
    pub language: Option<String>,
    /// Corpus type.
    #[serde(rename = "type")]
    pub r#type: Option<String>,
    /// Content category.
    pub category: Option<String>,
    /// Corpus version.
    pub version: String,
    /// Availability flag.
    pub available: bool,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="LibraryCorpus.py" href="/reference/models/LibraryCorpus.py">Download LibraryCorpus.py</a>

```python
LibraryCorpus = TypedDict("LibraryCorpus", {
    "uid": "str",
    "name": "str",
    "language": "str | None",
    "type": "str | None",
    "category": "str | None",
    "version": "str",
    "available": "bool",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="LibraryCorpus.swift" href="/reference/models/LibraryCorpus.swift">Download LibraryCorpus.swift</a>

```swift
/// Published corpus in the library catalog.
public struct LibraryCorpus: Codable, Equatable, Sendable {
    /// Unique corpus identifier.
    public var uid: String
    /// Display name.
    public var name: String
    /// Primary language.
    public var language: String?
    /// Corpus type.
    public var type: String?
    /// Content category.
    public var category: String?
    /// Corpus version.
    public var version: String
    /// Availability flag.
    public var available: Bool

    public init(uid: String, name: String, language: String? = nil, type: String? = nil, category: String? = nil, version: String, available: Bool) {
        self.uid = uid
        self.name = name
        self.language = language
        self.type = type
        self.category = category
        self.version = version
        self.available = available
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="LibraryCorpus.kt" href="/reference/models/LibraryCorpus.kt">Download LibraryCorpus.kt</a>

```kotlin
@Serializable
data class LibraryCorpus(
    val `uid`: String,
    val `name`: String,
    val `language`: String?,
    val `type`: String?,
    val `category`: String?,
    val `version`: String,
    val `available`: Boolean,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="LibraryCorpus.cs" href="/reference/models/LibraryCorpus.cs">Download LibraryCorpus.cs</a>

```csharp
public record LibraryCorpus
{
    [JsonPropertyName("uid")]
    public required string @uid { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("type")]
    public required string? @type { get; init; }
    [JsonPropertyName("category")]
    public required string? @category { get; init; }
    [JsonPropertyName("version")]
    public required string @version { get; init; }
    [JsonPropertyName("available")]
    public required bool @available { get; init; }
}
```

</Tab>
</Tabs>
