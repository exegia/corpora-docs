# CorpusManifest (https://docs.exegia.co/core/models/corpus-manifest)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `format` | `String` | Always "corpus". |
| `name` | `String` | Display name. |
| `document_type` | `DocumentType` | Document type the dataset was built with. |
| `document_type_version` | `String` | Version of that document type. |
| `slot_type` | `String` | Slot node type of the dataset. |
| `language` | `String?` | Main language as a BCP 47 tag. |
| `licence` | `String?` | Licence statement. |
| `source_format` | `SourceFormat` | Format of the original file. |
| `source_sha256` | `String` | SHA-256 of the original file, which is not in the archive. |
| `tei_sha256` | `String` | SHA-256 of the TEI the dataset was built from, which is not in the archive. |
| `tools` | `Map<String, String>` | Name and version of each tool that produced the dataset. |

**Depends on** [DocumentType](/core/models/document-type), [SourceFormat](/core/models/source-format)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusManifest.ts" href="/reference/models/CorpusManifest.ts">Download CorpusManifest.ts</a>

```typescript
/** The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file. */
export interface CorpusManifest {
  /** Always "corpus". */
  format: string
  /** Display name. */
  name: string
  /** Document type the dataset was built with. */
  documentType: DocumentType
  /** Version of that document type. */
  documentTypeVersion: string
  /** Slot node type of the dataset. */
  slotType: string
  /** Main language as a BCP 47 tag. */
  language: string | null
  /** Licence statement. */
  licence: string | null
  /** Format of the original file. */
  sourceFormat: SourceFormat
  /** SHA-256 of the original file, which is not in the archive. */
  sourceSha256: string
  /** SHA-256 of the TEI the dataset was built from, which is not in the archive. */
  teiSha256: string
  /** Name and version of each tool that produced the dataset. */
  tools: Record<string, string>
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusManifest.rs" href="/reference/models/CorpusManifest.rs">Download CorpusManifest.rs</a>

```rust
/// The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusManifest {
    /// Always "corpus".
    pub format: String,
    /// Display name.
    pub name: String,
    /// Document type the dataset was built with.
    pub document_type: DocumentType,
    /// Version of that document type.
    pub document_type_version: String,
    /// Slot node type of the dataset.
    pub slot_type: String,
    /// Main language as a BCP 47 tag.
    pub language: Option<String>,
    /// Licence statement.
    pub licence: Option<String>,
    /// Format of the original file.
    pub source_format: SourceFormat,
    /// SHA-256 of the original file, which is not in the archive.
    pub source_sha256: String,
    /// SHA-256 of the TEI the dataset was built from, which is not in the archive.
    pub tei_sha256: String,
    /// Name and version of each tool that produced the dataset.
    pub tools: std::collections::BTreeMap<String, String>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusManifest.py" href="/reference/models/CorpusManifest.py">Download CorpusManifest.py</a>

```python
CorpusManifest = TypedDict("CorpusManifest", {
    "format": "str",
    "name": "str",
    "document_type": "DocumentType",
    "document_type_version": "str",
    "slot_type": "str",
    "language": "str | None",
    "licence": "str | None",
    "source_format": "SourceFormat",
    "source_sha256": "str",
    "tei_sha256": "str",
    "tools": "dict[str, str]",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusManifest.swift" href="/reference/models/CorpusManifest.swift">Download CorpusManifest.swift</a>

```swift
/// The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file.
public struct CorpusManifest: Codable, Equatable, Sendable {
    /// Always "corpus".
    public var format: String
    /// Display name.
    public var name: String
    /// Document type the dataset was built with.
    public var documentType: DocumentType
    /// Version of that document type.
    public var documentTypeVersion: String
    /// Slot node type of the dataset.
    public var slotType: String
    /// Main language as a BCP 47 tag.
    public var language: String?
    /// Licence statement.
    public var licence: String?
    /// Format of the original file.
    public var sourceFormat: SourceFormat
    /// SHA-256 of the original file, which is not in the archive.
    public var sourceSha256: String
    /// SHA-256 of the TEI the dataset was built from, which is not in the archive.
    public var teiSha256: String
    /// Name and version of each tool that produced the dataset.
    public var tools: [String: String]

    private enum CodingKeys: String, CodingKey {
        case format
        case name
        case documentType = "document_type"
        case documentTypeVersion = "document_type_version"
        case slotType = "slot_type"
        case language
        case licence
        case sourceFormat = "source_format"
        case sourceSha256 = "source_sha256"
        case teiSha256 = "tei_sha256"
        case tools
    }

    public init(format: String, name: String, documentType: DocumentType, documentTypeVersion: String, slotType: String, language: String? = nil, licence: String? = nil, sourceFormat: SourceFormat, sourceSha256: String, teiSha256: String, tools: [String: String]) {
        self.format = format
        self.name = name
        self.documentType = documentType
        self.documentTypeVersion = documentTypeVersion
        self.slotType = slotType
        self.language = language
        self.licence = licence
        self.sourceFormat = sourceFormat
        self.sourceSha256 = sourceSha256
        self.teiSha256 = teiSha256
        self.tools = tools
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusManifest.kt" href="/reference/models/CorpusManifest.kt">Download CorpusManifest.kt</a>

```kotlin
@Serializable
data class CorpusManifest(
    val `format`: String,
    val `name`: String,
    val `document_type`: DocumentType,
    val `document_type_version`: String,
    val `slot_type`: String,
    val `language`: String?,
    val `licence`: String?,
    val `source_format`: SourceFormat,
    val `source_sha256`: String,
    val `tei_sha256`: String,
    val `tools`: Map<String, String>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusManifest.cs" href="/reference/models/CorpusManifest.cs">Download CorpusManifest.cs</a>

```csharp
public record CorpusManifest
{
    [JsonPropertyName("format")]
    public required string @format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("document_type")]
    public required DocumentType @document_type { get; init; }
    [JsonPropertyName("document_type_version")]
    public required string @document_type_version { get; init; }
    [JsonPropertyName("slot_type")]
    public required string @slot_type { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("source_format")]
    public required SourceFormat @source_format { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("tei_sha256")]
    public required string @tei_sha256 { get; init; }
    [JsonPropertyName("tools")]
    public required Dictionary<string, string> @tools { get; init; }
}
```

</Tab>
</Tabs>
