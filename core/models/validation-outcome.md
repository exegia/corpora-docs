# ValidationOutcome (https://docs.exegia.co/core/models/validation-outcome)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `status` | `ValidationStatus` | Validation verdict. |
| `reasons` | `String[]?` | Failure reasons. |
| `stats` | `Map<String, i64>?` | Raw CorpusStats (max_slot, node_types, node_features, edge_features). |

**Depends on** [ValidationStatus](/core/models/validation-status)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ValidationOutcome.ts" href="/reference/models/ValidationOutcome.ts">Download ValidationOutcome.ts</a>

```typescript
/** Verdict of the post-conversion validation (corpora-py POST /validate). */
export interface ValidationOutcome {
  /** Validation verdict. */
  status: ValidationStatus
  /** Failure reasons. */
  reasons: string[] | null
  /** Raw CorpusStats (max_slot, node_types, node_features, edge_features). */
  stats: Record<string, number> | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ValidationOutcome.rs" href="/reference/models/ValidationOutcome.rs">Download ValidationOutcome.rs</a>

```rust
/// Verdict of the post-conversion validation (corpora-py POST /validate).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ValidationOutcome {
    /// Validation verdict.
    pub status: ValidationStatus,
    /// Failure reasons.
    pub reasons: Option<Vec<String>>,
    /// Raw CorpusStats (max_slot, node_types, node_features, edge_features).
    pub stats: Option<std::collections::BTreeMap<String, i64>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ValidationOutcome.py" href="/reference/models/ValidationOutcome.py">Download ValidationOutcome.py</a>

```python
ValidationOutcome = TypedDict("ValidationOutcome", {
    "status": "ValidationStatus",
    "reasons": "list[str] | None",
    "stats": "dict[str, int] | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ValidationOutcome.swift" href="/reference/models/ValidationOutcome.swift">Download ValidationOutcome.swift</a>

```swift
/// Verdict of the post-conversion validation (corpora-py POST /validate).
public struct ValidationOutcome: Codable, Equatable, Sendable {
    /// Validation verdict.
    public var status: ValidationStatus
    /// Failure reasons.
    public var reasons: [String]?
    /// Raw CorpusStats (max_slot, node_types, node_features, edge_features).
    public var stats: [String: Int64]?

    public init(status: ValidationStatus, reasons: [String]? = nil, stats: [String: Int64]? = nil) {
        self.status = status
        self.reasons = reasons
        self.stats = stats
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ValidationOutcome.kt" href="/reference/models/ValidationOutcome.kt">Download ValidationOutcome.kt</a>

```kotlin
@Serializable
data class ValidationOutcome(
    val `status`: ValidationStatus,
    val `reasons`: List<String>?,
    val `stats`: Map<String, Long>?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ValidationOutcome.cs" href="/reference/models/ValidationOutcome.cs">Download ValidationOutcome.cs</a>

```csharp
public record ValidationOutcome
{
    [JsonPropertyName("status")]
    public required ValidationStatus @status { get; init; }
    [JsonPropertyName("reasons")]
    public required List<string>? @reasons { get; init; }
    [JsonPropertyName("stats")]
    public required Dictionary<string, long>? @stats { get; init; }
}
```

</Tab>
</Tabs>
