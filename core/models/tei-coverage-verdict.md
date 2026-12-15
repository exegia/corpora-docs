# TeiCoverageVerdict (https://docs.exegia.co/core/models/tei-coverage-verdict)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `schema_version` | `String` | Version of the Corpora verdict format. |
| `passed` | `bool` | Whether all TEI coverage rules passed. |
| `source_sha256` | `String` | Digest measured by the feature inventory. |
| `findings` | `Map<String, Json>[]` | Feature name, expected coverage and observed measurements for each violation. |

**Depends on** [Json](/core/models/json)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="TeiCoverageVerdict.ts" href="/reference/models/TeiCoverageVerdict.ts">Download TeiCoverageVerdict.ts</a>

```typescript
/** Versioned TEI feature coverage check bound to an inventory source digest. */
export interface TeiCoverageVerdict {
  /** Version of the Corpora verdict format. */
  schemaVersion: string
  /** Whether all TEI coverage rules passed. */
  passed: boolean
  /** Digest measured by the feature inventory. */
  sourceSha256: string
  /** Feature name, expected coverage and observed measurements for each violation. */
  findings: Record<string, unknown>[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="TeiCoverageVerdict.rs" href="/reference/models/TeiCoverageVerdict.rs">Download TeiCoverageVerdict.rs</a>

```rust
/// Versioned TEI feature coverage check bound to an inventory source digest.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct TeiCoverageVerdict {
    /// Version of the Corpora verdict format.
    pub schema_version: String,
    /// Whether all TEI coverage rules passed.
    pub passed: bool,
    /// Digest measured by the feature inventory.
    pub source_sha256: String,
    /// Feature name, expected coverage and observed measurements for each violation.
    pub findings: Vec<std::collections::BTreeMap<String, serde_json::Value>>,
}
```

</Tab>
<Tab value="Python">

Generated Core binding. <a download="TeiCoverageVerdict.py" href="/reference/models/TeiCoverageVerdict.py">Download TeiCoverageVerdict.py</a>

```python
class TeiCoverageVerdict(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)

    schema_version: str
    passed: bool
    source_sha256: str
    findings: list[dict[str, Any]]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="TeiCoverageVerdict.swift" href="/reference/models/TeiCoverageVerdict.swift">Download TeiCoverageVerdict.swift</a>

```swift
/// Versioned TEI feature coverage check bound to an inventory source digest.
public struct TeiCoverageVerdict: Codable, Equatable, Sendable {
    /// Version of the Corpora verdict format.
    public var schemaVersion: String
    /// Whether all TEI coverage rules passed.
    public var passed: Bool
    /// Digest measured by the feature inventory.
    public var sourceSha256: String
    /// Feature name, expected coverage and observed measurements for each violation.
    public var findings: [[String: JSONValue]]

    private enum CodingKeys: String, CodingKey {
        case schemaVersion = "schema_version"
        case passed
        case sourceSha256 = "source_sha256"
        case findings
    }

    public init(schemaVersion: String, passed: Bool, sourceSha256: String, findings: [[String: JSONValue]]) {
        self.schemaVersion = schemaVersion
        self.passed = passed
        self.sourceSha256 = sourceSha256
        self.findings = findings
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="TeiCoverageVerdict.kt" href="/reference/models/TeiCoverageVerdict.kt">Download TeiCoverageVerdict.kt</a>

```kotlin
@Serializable
data class TeiCoverageVerdict(
    val `schema_version`: String,
    val `passed`: Boolean,
    val `source_sha256`: String,
    val `findings`: List<Map<String, JsonElement>>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="TeiCoverageVerdict.cs" href="/reference/models/TeiCoverageVerdict.cs">Download TeiCoverageVerdict.cs</a>

```csharp
public record TeiCoverageVerdict
{
    [JsonPropertyName("schema_version")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("passed")]
    public required bool @passed { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("findings")]
    public required List<Dictionary<string, JsonElement>> @findings { get; init; }
}
```

</Tab>
</Tabs>
