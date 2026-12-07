# CorpusDescriptor (https://docs.exegia.co/core/models/corpus-descriptor)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `name` | `String?` | Manifest display name. |
| `description` | `String?` | Manifest description. |
| `language` | `String?` | Manifest language identifier. |
| `kind` | `CorpusType?` | Extensible manifest type. |
| `version` | `String?` | Source corpus version; distinct from crate version. |
| `licence` | `String?` | Manifest licence statement. |

**Depends on** [CorpusType](/core/models/corpus-type)

**Used by** [Corpus](/core/models/corpus)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusDescriptor.ts" href="/reference/models/CorpusDescriptor.ts">Download CorpusDescriptor.ts</a>

```typescript
/** Discovery metadata from corpus manifests. */
export interface CorpusDescriptor {
  /** Manifest display name. */
  name: string | null
  /** Manifest description. */
  description: string | null
  /** Manifest language identifier. */
  language: string | null
  /** Extensible manifest type. */
  kind: CorpusType | null
  /** Source corpus version; distinct from crate version. */
  version: string | null
  /** Manifest licence statement. */
  licence: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusDescriptor.rs" href="/reference/models/CorpusDescriptor.rs">Download CorpusDescriptor.rs</a>

```rust
/// Discovery metadata from corpus manifests.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusDescriptor {
    /// Manifest display name.
    pub name: Option<String>,
    /// Manifest description.
    pub description: Option<String>,
    /// Manifest language identifier.
    pub language: Option<String>,
    /// Extensible manifest type.
    pub kind: Option<CorpusType>,
    /// Source corpus version; distinct from crate version.
    pub version: Option<String>,
    /// Manifest licence statement.
    pub licence: Option<String>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusDescriptor.py" href="/reference/models/CorpusDescriptor.py">Download CorpusDescriptor.py</a>

```python
CorpusDescriptor = TypedDict("CorpusDescriptor", {
    "name": "str | None",
    "description": "str | None",
    "language": "str | None",
    "kind": "CorpusType | None",
    "version": "str | None",
    "licence": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusDescriptor.swift" href="/reference/models/CorpusDescriptor.swift">Download CorpusDescriptor.swift</a>

```swift
/// Discovery metadata from corpus manifests.
public struct CorpusDescriptor: Codable, Equatable, Sendable {
    /// Manifest display name.
    public var name: String?
    /// Manifest description.
    public var description: String?
    /// Manifest language identifier.
    public var language: String?
    /// Extensible manifest type.
    public var kind: CorpusType?
    /// Source corpus version; distinct from crate version.
    public var version: String?
    /// Manifest licence statement.
    public var licence: String?

    public init(name: String? = nil, description: String? = nil, language: String? = nil, kind: CorpusType? = nil, version: String? = nil, licence: String? = nil) {
        self.name = name
        self.description = description
        self.language = language
        self.kind = kind
        self.version = version
        self.licence = licence
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusDescriptor.kt" href="/reference/models/CorpusDescriptor.kt">Download CorpusDescriptor.kt</a>

```kotlin
@Serializable
data class CorpusDescriptor(
    val `name`: String?,
    val `description`: String?,
    val `language`: String?,
    val `kind`: CorpusType?,
    val `version`: String?,
    val `licence`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusDescriptor.cs" href="/reference/models/CorpusDescriptor.cs">Download CorpusDescriptor.cs</a>

```csharp
public record CorpusDescriptor
{
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("kind")]
    public required CorpusType? @kind { get; init; }
    [JsonPropertyName("version")]
    public required string? @version { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
}
```

</Tab>
</Tabs>
