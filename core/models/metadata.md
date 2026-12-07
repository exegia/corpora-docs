# Metadata (https://docs.exegia.co/core/models/metadata)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `title` | `String?` | Bibliographic title. |
| `creators` | `String[]` | Ordered creator names as supplied by the source. |
| `language` | `String?` | Language identifier as supplied; no normalization is imposed. |
| `publisher` | `String?` | Publisher name. |
| `date` | `String?` | Publication date, preserving uncertain or partial dates. |
| `description` | `String?` | Descriptive summary. |
| `identifier` | `String?` | External bibliographic identifier; distinct from domain identity. |
| `rights` | `String?` | Rights or licence statement. |
| `subjects` | `String[]` | Subject terms. |
| `properties` | `Property[]` | Ordered, repeatable descriptive properties. |

**Depends on** [Property](/core/models/property)

**Used by** [Block](/core/models/block), [Corpus](/core/models/corpus), [Document](/core/models/document), [Section](/core/models/section)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Metadata.ts" href="/reference/models/Metadata.ts">Download Metadata.ts</a>

```typescript
/** Bibliographic and descriptive metadata. */
export interface Metadata {
  /** Bibliographic title. */
  title: string | null
  /** Ordered creator names as supplied by the source. */
  creators: string[]
  /** Language identifier as supplied; no normalization is imposed. */
  language: string | null
  /** Publisher name. */
  publisher: string | null
  /** Publication date, preserving uncertain or partial dates. */
  date: string | null
  /** Descriptive summary. */
  description: string | null
  /** External bibliographic identifier; distinct from domain identity. */
  identifier: string | null
  /** Rights or licence statement. */
  rights: string | null
  /** Subject terms. */
  subjects: string[]
  /** Ordered, repeatable descriptive properties. */
  properties: Property[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Metadata.rs" href="/reference/models/Metadata.rs">Download Metadata.rs</a>

```rust
/// Bibliographic and descriptive metadata.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Metadata {
    /// Bibliographic title.
    pub title: Option<String>,
    /// Ordered creator names as supplied by the source.
    pub creators: Vec<String>,
    /// Language identifier as supplied; no normalization is imposed.
    pub language: Option<String>,
    /// Publisher name.
    pub publisher: Option<String>,
    /// Publication date, preserving uncertain or partial dates.
    pub date: Option<String>,
    /// Descriptive summary.
    pub description: Option<String>,
    /// External bibliographic identifier; distinct from domain identity.
    pub identifier: Option<String>,
    /// Rights or licence statement.
    pub rights: Option<String>,
    /// Subject terms.
    pub subjects: Vec<String>,
    /// Ordered, repeatable descriptive properties.
    pub properties: Vec<Property>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Metadata.py" href="/reference/models/Metadata.py">Download Metadata.py</a>

```python
Metadata = TypedDict("Metadata", {
    "title": "str | None",
    "creators": "list[str]",
    "language": "str | None",
    "publisher": "str | None",
    "date": "str | None",
    "description": "str | None",
    "identifier": "str | None",
    "rights": "str | None",
    "subjects": "list[str]",
    "properties": "list[Property]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Metadata.swift" href="/reference/models/Metadata.swift">Download Metadata.swift</a>

```swift
/// Bibliographic and descriptive metadata.
public struct Metadata: Codable, Equatable, Sendable {
    /// Bibliographic title.
    public var title: String?
    /// Ordered creator names as supplied by the source.
    public var creators: [String]
    /// Language identifier as supplied; no normalization is imposed.
    public var language: String?
    /// Publisher name.
    public var publisher: String?
    /// Publication date, preserving uncertain or partial dates.
    public var date: String?
    /// Descriptive summary.
    public var description: String?
    /// External bibliographic identifier; distinct from domain identity.
    public var identifier: String?
    /// Rights or licence statement.
    public var rights: String?
    /// Subject terms.
    public var subjects: [String]
    /// Ordered, repeatable descriptive properties.
    public var properties: [Property]

    public init(title: String? = nil, creators: [String], language: String? = nil, publisher: String? = nil, date: String? = nil, description: String? = nil, identifier: String? = nil, rights: String? = nil, subjects: [String], properties: [Property]) {
        self.title = title
        self.creators = creators
        self.language = language
        self.publisher = publisher
        self.date = date
        self.description = description
        self.identifier = identifier
        self.rights = rights
        self.subjects = subjects
        self.properties = properties
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Metadata.kt" href="/reference/models/Metadata.kt">Download Metadata.kt</a>

```kotlin
@Serializable
data class Metadata(
    val `title`: String?,
    val `creators`: List<String>,
    val `language`: String?,
    val `publisher`: String?,
    val `date`: String?,
    val `description`: String?,
    val `identifier`: String?,
    val `rights`: String?,
    val `subjects`: List<String>,
    val `properties`: List<Property>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Metadata.cs" href="/reference/models/Metadata.cs">Download Metadata.cs</a>

```csharp
public record Metadata
{
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("creators")]
    public required List<string> @creators { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("publisher")]
    public required string? @publisher { get; init; }
    [JsonPropertyName("date")]
    public required string? @date { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("identifier")]
    public required string? @identifier { get; init; }
    [JsonPropertyName("rights")]
    public required string? @rights { get; init; }
    [JsonPropertyName("subjects")]
    public required List<string> @subjects { get; init; }
    [JsonPropertyName("properties")]
    public required List<Property> @properties { get; init; }
}
```

</Tab>
</Tabs>
