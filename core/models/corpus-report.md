# CorpusReport (https://docs.exegia.co/core/models/corpus-report)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `cache_key` | `String` | Digest of the worker version, input archive and operation options. |
| `source_digest` | `String` | SHA-256 of the input ZIP bytes. |
| `operation` | `String` | Report operation used to create the export. |
| `archive_base64` | `String` | Base64-encoded ZIP containing the portable report files. |
| `validation_passed` | `bool?` | TEI validation outcome when applicable. |

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusReport.ts" href="/reference/models/CorpusReport.ts">Download CorpusReport.ts</a>

```typescript
/** Owner-scoped export of a corpus report operation on an immutable source archive. */
export interface CorpusReport {
  /** Digest of the worker version, input archive and operation options. */
  cacheKey: string
  /** SHA-256 of the input ZIP bytes. */
  sourceDigest: string
  /** Report operation used to create the export. */
  operation: string
  /** Base64-encoded ZIP containing the portable report files. */
  archiveBase64: string
  /** TEI validation outcome when applicable. */
  validationPassed: boolean | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusReport.rs" href="/reference/models/CorpusReport.rs">Download CorpusReport.rs</a>

```rust
/// Owner-scoped export of a corpus report operation on an immutable source archive.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusReport {
    /// Digest of the worker version, input archive and operation options.
    pub cache_key: String,
    /// SHA-256 of the input ZIP bytes.
    pub source_digest: String,
    /// Report operation used to create the export.
    pub operation: String,
    /// Base64-encoded ZIP containing the portable report files.
    pub archive_base64: String,
    /// TEI validation outcome when applicable.
    pub validation_passed: Option<bool>,
}
```

</Tab>
<Tab value="Python">

Generated Core binding. <a download="CorpusReport.py" href="/reference/models/CorpusReport.py">Download CorpusReport.py</a>

```python
class CorpusReport(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)

    cache_key: str
    source_digest: str
    operation: str
    archive_base64: str
    validation_passed: bool | None
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusReport.swift" href="/reference/models/CorpusReport.swift">Download CorpusReport.swift</a>

```swift
/// Owner-scoped export of a corpus report operation on an immutable source archive.
public struct CorpusReport: Codable, Equatable, Sendable {
    /// Digest of the worker version, input archive and operation options.
    public var cacheKey: String
    /// SHA-256 of the input ZIP bytes.
    public var sourceDigest: String
    /// Report operation used to create the export.
    public var operation: String
    /// Base64-encoded ZIP containing the portable report files.
    public var archiveBase64: String
    /// TEI validation outcome when applicable.
    public var validationPassed: Bool?

    private enum CodingKeys: String, CodingKey {
        case cacheKey = "cache_key"
        case sourceDigest = "source_digest"
        case operation
        case archiveBase64 = "archive_base64"
        case validationPassed = "validation_passed"
    }

    public init(cacheKey: String, sourceDigest: String, operation: String, archiveBase64: String, validationPassed: Bool? = nil) {
        self.cacheKey = cacheKey
        self.sourceDigest = sourceDigest
        self.operation = operation
        self.archiveBase64 = archiveBase64
        self.validationPassed = validationPassed
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusReport.kt" href="/reference/models/CorpusReport.kt">Download CorpusReport.kt</a>

```kotlin
@Serializable
data class CorpusReport(
    val `cache_key`: String,
    val `source_digest`: String,
    val `operation`: String,
    val `archive_base64`: String,
    val `validation_passed`: Boolean?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusReport.cs" href="/reference/models/CorpusReport.cs">Download CorpusReport.cs</a>

```csharp
public record CorpusReport
{
    [JsonPropertyName("cache_key")]
    public required string @cache_key { get; init; }
    [JsonPropertyName("source_digest")]
    public required string @source_digest { get; init; }
    [JsonPropertyName("operation")]
    public required string @operation { get; init; }
    [JsonPropertyName("archive_base64")]
    public required string @archive_base64 { get; init; }
    [JsonPropertyName("validation_passed")]
    public required bool? @validation_passed { get; init; }
}
```

</Tab>
</Tabs>
