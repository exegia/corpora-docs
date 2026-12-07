# CorpusPassage (https://docs.exegia.co/core/models/corpus-passage)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `ref` | `String` | Passage reference. |
| `text` | `String` | Plain text. |
| `node` | `i64?` | Node number. |
| `tokens` | `PassageToken[]?` | Tokenized form. |

**Depends on** [PassageToken](/core/models/passage-token)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusPassage.ts" href="/reference/models/CorpusPassage.ts">Download CorpusPassage.ts</a>

```typescript
/** Text passage from a corpus. */
export interface CorpusPassage {
  /** Passage reference. */
  ref: string
  /** Plain text. */
  text: string
  /** Node number. */
  node: number | null
  /** Tokenized form. */
  tokens: PassageToken[] | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusPassage.rs" href="/reference/models/CorpusPassage.rs">Download CorpusPassage.rs</a>

```rust
/// Text passage from a corpus.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusPassage {
    /// Passage reference.
    #[serde(rename = "ref")]
    pub r#ref: String,
    /// Plain text.
    pub text: String,
    /// Node number.
    pub node: Option<i64>,
    /// Tokenized form.
    pub tokens: Option<Vec<PassageToken>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusPassage.py" href="/reference/models/CorpusPassage.py">Download CorpusPassage.py</a>

```python
CorpusPassage = TypedDict("CorpusPassage", {
    "ref": "str",
    "text": "str",
    "node": "int | None",
    "tokens": "list[PassageToken] | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusPassage.swift" href="/reference/models/CorpusPassage.swift">Download CorpusPassage.swift</a>

```swift
/// Text passage from a corpus.
public struct CorpusPassage: Codable, Equatable, Sendable {
    /// Passage reference.
    public var ref: String
    /// Plain text.
    public var text: String
    /// Node number.
    public var node: Int64?
    /// Tokenized form.
    public var tokens: [PassageToken]?

    public init(ref: String, text: String, node: Int64? = nil, tokens: [PassageToken]? = nil) {
        self.ref = ref
        self.text = text
        self.node = node
        self.tokens = tokens
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusPassage.kt" href="/reference/models/CorpusPassage.kt">Download CorpusPassage.kt</a>

```kotlin
@Serializable
data class CorpusPassage(
    val `ref`: String,
    val `text`: String,
    val `node`: Long?,
    val `tokens`: List<PassageToken>?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusPassage.cs" href="/reference/models/CorpusPassage.cs">Download CorpusPassage.cs</a>

```csharp
public record CorpusPassage
{
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
    [JsonPropertyName("tokens")]
    public required List<PassageToken>? @tokens { get; init; }
}
```

</Tab>
</Tabs>
