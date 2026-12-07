# Doc4cfVerdict (https://docs.exegia.co/core/models/doc4cf-verdict)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `schema_version` | `String` | Version of the Corpora verdict format. |
| `passed` | `bool` | Whether all TEI coverage rules passed. |
| `source_sha256` | `String` | Digest measured by the Doc4CF inventory. |
| `findings` | `Map<String, Json>[]` | Feature name, expected coverage and observed measurements for each violation. |

**Depends on** [Json](/core/models/json)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Doc4cfVerdict.ts" href="/reference/models/Doc4cfVerdict.ts">Download Doc4cfVerdict.ts</a>

```typescript
/** Versioned TEI feature coverage check bound to an inventory source digest. */
export interface Doc4cfVerdict {
  /** Version of the Corpora verdict format. */
  schemaVersion: string
  /** Whether all TEI coverage rules passed. */
  passed: boolean
  /** Digest measured by the Doc4CF inventory. */
  sourceSha256: string
  /** Feature name, expected coverage and observed measurements for each violation. */
  findings: Record<string, unknown>[]
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Doc4cfVerdict.rs" href="/reference/models/Doc4cfVerdict.rs">Download Doc4cfVerdict.rs</a>

```rust
/// Versioned TEI feature coverage check bound to an inventory source digest.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Doc4cfVerdict {
    /// Version of the Corpora verdict format.
    pub schema_version: String,
    /// Whether all TEI coverage rules passed.
    pub passed: bool,
    /// Digest measured by the Doc4CF inventory.
    pub source_sha256: String,
    /// Feature name, expected coverage and observed measurements for each violation.
    pub findings: Vec<std::collections::BTreeMap<String, serde_json::Value>>,
}
```

</Tab>
<Tab value="Python">

Generated Core binding. <a download="Doc4cfVerdict.py" href="/reference/models/Doc4cfVerdict.py">Download Doc4cfVerdict.py</a>

```python
class Doc4cfVerdict(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)

    schema_version: str
    passed: bool
    source_sha256: str
    findings: list[dict[str, Any]]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Doc4cfVerdict.swift" href="/reference/models/Doc4cfVerdict.swift">Download Doc4cfVerdict.swift</a>

```swift
/// Versioned TEI feature coverage check bound to an inventory source digest.
public struct Doc4cfVerdict: Codable, Equatable, Sendable {
    /// Version of the Corpora verdict format.
    public var schemaVersion: String
    /// Whether all TEI coverage rules passed.
    public var passed: Bool
    /// Digest measured by the Doc4CF inventory.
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

Wire-shape example. <a download="Doc4cfVerdict.kt" href="/reference/models/Doc4cfVerdict.kt">Download Doc4cfVerdict.kt</a>

```kotlin
@Serializable
data class Doc4cfVerdict(
    val `schema_version`: String,
    val `passed`: Boolean,
    val `source_sha256`: String,
    val `findings`: List<Map<String, JsonElement>>,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Doc4cfVerdict.cs" href="/reference/models/Doc4cfVerdict.cs">Download Doc4cfVerdict.cs</a>

```csharp
public record Doc4cfVerdict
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
