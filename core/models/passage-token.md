# PassageToken (https://docs.exegia.co/core/models/passage-token)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `text` | `String` | Token text. |
| `after` | `String` | Following whitespace or punctuation. |
| `node` | `i64?` | Node number. |

**Used by** [CorpusPassage](/core/models/corpus-passage)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="PassageToken.ts" href="/reference/models/PassageToken.ts">Download PassageToken.ts</a>

```typescript
/** Token within a passage. */
export interface PassageToken {
  /** Token text. */
  text: string
  /** Following whitespace or punctuation. */
  after: string
  /** Node number. */
  node: number | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="PassageToken.rs" href="/reference/models/PassageToken.rs">Download PassageToken.rs</a>

```rust
/// Token within a passage.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct PassageToken {
    /// Token text.
    pub text: String,
    /// Following whitespace or punctuation.
    pub after: String,
    /// Node number.
    pub node: Option<i64>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="PassageToken.py" href="/reference/models/PassageToken.py">Download PassageToken.py</a>

```python
PassageToken = TypedDict("PassageToken", {
    "text": "str",
    "after": "str",
    "node": "int | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="PassageToken.swift" href="/reference/models/PassageToken.swift">Download PassageToken.swift</a>

```swift
/// Token within a passage.
public struct PassageToken: Codable, Equatable, Sendable {
    /// Token text.
    public var text: String
    /// Following whitespace or punctuation.
    public var after: String
    /// Node number.
    public var node: Int64?

    public init(text: String, after: String, node: Int64? = nil) {
        self.text = text
        self.after = after
        self.node = node
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="PassageToken.kt" href="/reference/models/PassageToken.kt">Download PassageToken.kt</a>

```kotlin
@Serializable
data class PassageToken(
    val `text`: String,
    val `after`: String,
    val `node`: Long?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="PassageToken.cs" href="/reference/models/PassageToken.cs">Download PassageToken.cs</a>

```csharp
public record PassageToken
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
}
```

</Tab>
</Tabs>
