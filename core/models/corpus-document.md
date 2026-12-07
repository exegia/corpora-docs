# CorpusDocument (https://docs.exegia.co/core/models/corpus-document)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `Uuid` | Record identity. |
| `project_id` | `Uuid` | Owning project. References [Project](/core/models/project).`id`. |
| `name` | `String` | Corpus name. |
| `source` | `CorpusSource` | Origin: upload or huggingface. |
| `path` | `String` | Storage path for uploads, the full URL for Hugging Face. |
| `filename` | `String?` | Original filename. |
| `job_id` | `String?` | Conversion job id for explore routes; null on uploads. |
| `uploaded_at` | `Timestamp` | Upload time. |
| `corpus_type` | `CorpusType?` | Manifest type; null on legacy rows. |
| `source_format` | `String?` | source_format as sent to POST /convert (text-fabric, tei, ...). |
| `licence` | `String?` | Licence from the manifest. |
| `language` | `String?` | Language from the manifest. |
| `size_bytes` | `i64?` | Archive size in bytes. |
| `docs_count` | `i64?` | Document count. |
| `nodes` | `i64?` | Total node count. |
| `words` | `i64?` | Total word count. |
| `status` | `DocumentStatus?` | Processing status. |
| `converted_at` | `Timestamp?` | Conversion completion time. |
| `description` | `String?` | Manifest description, captured at conversion time. |
| `toc` | `CorpusTocSection[]?` | toc.yml section rows captured at conversion time. |

**Depends on** [CorpusSource](/core/models/corpus-source), [CorpusTocSection](/core/models/corpus-toc-section), [CorpusType](/core/models/corpus-type), [DocumentStatus](/core/models/document-status), [Project](/core/models/project), [Timestamp](/core/models/timestamp), [Uuid](/core/models/uuid)

**Used by** [CorpusCommit](/core/models/corpus-commit)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusDocument.ts" href="/reference/models/CorpusDocument.ts">Download CorpusDocument.ts</a>

```typescript
/** Corpus archive imported into a project, with conversion metadata from the corpora-py contract. */
export interface CorpusDocument {
  /** Record identity. */
  id: string
  /** Owning project. */
  projectId: string
  /** Corpus name. */
  name: string
  /** Origin: upload or huggingface. */
  source: CorpusSource
  /** Storage path for uploads, the full URL for Hugging Face. */
  path: string
  /** Original filename. */
  filename: string | null
  /** Conversion job id for explore routes; null on uploads. */
  jobId: string | null
  /** Upload time. */
  uploadedAt: string
  /** Manifest type; null on legacy rows. */
  corpusType: CorpusType | null
  /** source_format as sent to POST /convert (text-fabric, tei, ...). */
  sourceFormat: string | null
  /** Licence from the manifest. */
  licence: string | null
  /** Language from the manifest. */
  language: string | null
  /** Archive size in bytes. */
  sizeBytes: number | null
  /** Document count. */
  docsCount: number | null
  /** Total node count. */
  nodes: number | null
  /** Total word count. */
  words: number | null
  /** Processing status. */
  status: DocumentStatus | null
  /** Conversion completion time. */
  convertedAt: string | null
  /** Manifest description, captured at conversion time. */
  description: string | null
  /** toc.yml section rows captured at conversion time. */
  toc: CorpusTocSection[] | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusDocument.rs" href="/reference/models/CorpusDocument.rs">Download CorpusDocument.rs</a>

```rust
/// Corpus archive imported into a project, with conversion metadata from the corpora-py contract.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusDocument {
    /// Record identity.
    pub id: uuid::Uuid,
    /// Owning project.
    pub project_id: uuid::Uuid,
    /// Corpus name.
    pub name: String,
    /// Origin: upload or huggingface.
    pub source: CorpusSource,
    /// Storage path for uploads, the full URL for Hugging Face.
    pub path: String,
    /// Original filename.
    pub filename: Option<String>,
    /// Conversion job id for explore routes; null on uploads.
    pub job_id: Option<String>,
    /// Upload time.
    pub uploaded_at: chrono::DateTime<chrono::Utc>,
    /// Manifest type; null on legacy rows.
    pub corpus_type: Option<CorpusType>,
    /// source_format as sent to POST /convert (text-fabric, tei, ...).
    pub source_format: Option<String>,
    /// Licence from the manifest.
    pub licence: Option<String>,
    /// Language from the manifest.
    pub language: Option<String>,
    /// Archive size in bytes.
    pub size_bytes: Option<i64>,
    /// Document count.
    pub docs_count: Option<i64>,
    /// Total node count.
    pub nodes: Option<i64>,
    /// Total word count.
    pub words: Option<i64>,
    /// Processing status.
    pub status: Option<DocumentStatus>,
    /// Conversion completion time.
    pub converted_at: Option<chrono::DateTime<chrono::Utc>>,
    /// Manifest description, captured at conversion time.
    pub description: Option<String>,
    /// toc.yml section rows captured at conversion time.
    pub toc: Option<Vec<CorpusTocSection>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusDocument.py" href="/reference/models/CorpusDocument.py">Download CorpusDocument.py</a>

```python
CorpusDocument = TypedDict("CorpusDocument", {
    "id": "str",
    "project_id": "str",
    "name": "str",
    "source": "CorpusSource",
    "path": "str",
    "filename": "str | None",
    "job_id": "str | None",
    "uploaded_at": "str",
    "corpus_type": "CorpusType | None",
    "source_format": "str | None",
    "licence": "str | None",
    "language": "str | None",
    "size_bytes": "int | None",
    "docs_count": "int | None",
    "nodes": "int | None",
    "words": "int | None",
    "status": "DocumentStatus | None",
    "converted_at": "str | None",
    "description": "str | None",
    "toc": "list[CorpusTocSection] | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusDocument.swift" href="/reference/models/CorpusDocument.swift">Download CorpusDocument.swift</a>

```swift
/// Corpus archive imported into a project, with conversion metadata from the corpora-py contract.
public struct CorpusDocument: Codable, Equatable, Sendable {
    /// Record identity.
    public var id: UUID
    /// Owning project.
    public var projectId: UUID
    /// Corpus name.
    public var name: String
    /// Origin: upload or huggingface.
    public var source: CorpusSource
    /// Storage path for uploads, the full URL for Hugging Face.
    public var path: String
    /// Original filename.
    public var filename: String?
    /// Conversion job id for explore routes; null on uploads.
    public var jobId: String?
    /// Upload time.
    public var uploadedAt: Date
    /// Manifest type; null on legacy rows.
    public var corpusType: CorpusType?
    /// source_format as sent to POST /convert (text-fabric, tei, ...).
    public var sourceFormat: String?
    /// Licence from the manifest.
    public var licence: String?
    /// Language from the manifest.
    public var language: String?
    /// Archive size in bytes.
    public var sizeBytes: Int64?
    /// Document count.
    public var docsCount: Int64?
    /// Total node count.
    public var nodes: Int64?
    /// Total word count.
    public var words: Int64?
    /// Processing status.
    public var status: DocumentStatus?
    /// Conversion completion time.
    public var convertedAt: Date?
    /// Manifest description, captured at conversion time.
    public var description: String?
    /// toc.yml section rows captured at conversion time.
    public var toc: [CorpusTocSection]?

    private enum CodingKeys: String, CodingKey {
        case id
        case projectId = "project_id"
        case name
        case source
        case path
        case filename
        case jobId = "job_id"
        case uploadedAt = "uploaded_at"
        case corpusType = "corpus_type"
        case sourceFormat = "source_format"
        case licence
        case language
        case sizeBytes = "size_bytes"
        case docsCount = "docs_count"
        case nodes
        case words
        case status
        case convertedAt = "converted_at"
        case description
        case toc
    }

    public init(id: UUID, projectId: UUID, name: String, source: CorpusSource, path: String, filename: String? = nil, jobId: String? = nil, uploadedAt: Date, corpusType: CorpusType? = nil, sourceFormat: String? = nil, licence: String? = nil, language: String? = nil, sizeBytes: Int64? = nil, docsCount: Int64? = nil, nodes: Int64? = nil, words: Int64? = nil, status: DocumentStatus? = nil, convertedAt: Date? = nil, description: String? = nil, toc: [CorpusTocSection]? = nil) {
        self.id = id
        self.projectId = projectId
        self.name = name
        self.source = source
        self.path = path
        self.filename = filename
        self.jobId = jobId
        self.uploadedAt = uploadedAt
        self.corpusType = corpusType
        self.sourceFormat = sourceFormat
        self.licence = licence
        self.language = language
        self.sizeBytes = sizeBytes
        self.docsCount = docsCount
        self.nodes = nodes
        self.words = words
        self.status = status
        self.convertedAt = convertedAt
        self.description = description
        self.toc = toc
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusDocument.kt" href="/reference/models/CorpusDocument.kt">Download CorpusDocument.kt</a>

```kotlin
@Serializable
data class CorpusDocument(
    val `id`: String,
    val `project_id`: String,
    val `name`: String,
    val `source`: CorpusSource,
    val `path`: String,
    val `filename`: String?,
    val `job_id`: String?,
    val `uploaded_at`: String,
    val `corpus_type`: CorpusType?,
    val `source_format`: String?,
    val `licence`: String?,
    val `language`: String?,
    val `size_bytes`: Long?,
    val `docs_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `status`: DocumentStatus?,
    val `converted_at`: String?,
    val `description`: String?,
    val `toc`: List<CorpusTocSection>?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusDocument.cs" href="/reference/models/CorpusDocument.cs">Download CorpusDocument.cs</a>

```csharp
public record CorpusDocument
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("source")]
    public required CorpusSource @source { get; init; }
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("filename")]
    public required string? @filename { get; init; }
    [JsonPropertyName("job_id")]
    public required string? @job_id { get; init; }
    [JsonPropertyName("uploaded_at")]
    public required string @uploaded_at { get; init; }
    [JsonPropertyName("corpus_type")]
    public required CorpusType? @corpus_type { get; init; }
    [JsonPropertyName("source_format")]
    public required string? @source_format { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("size_bytes")]
    public required long? @size_bytes { get; init; }
    [JsonPropertyName("docs_count")]
    public required long? @docs_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("status")]
    public required DocumentStatus? @status { get; init; }
    [JsonPropertyName("converted_at")]
    public required string? @converted_at { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("toc")]
    public required List<CorpusTocSection>? @toc { get; init; }
}
```

</Tab>
</Tabs>
