# Token (https://docs.exegia.co/core/models/token)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `text` | `String` | Token text without normalization. |
| `after` | `String` | Exact following whitespace or punctuation. |

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Token.ts" href="/reference/models/Token.ts">Download Token.ts</a>

```typescript
/** A single token with its exact trailing separator. */
export interface Token {
  /** Token text without normalization. */
  text: string
  /** Exact following whitespace or punctuation. */
  after: string
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Token.rs" href="/reference/models/Token.rs">Download Token.rs</a>

```rust
/// A single token with its exact trailing separator.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Token {
    /// Token text without normalization.
    pub text: String,
    /// Exact following whitespace or punctuation.
    pub after: String,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Token.py" href="/reference/models/Token.py">Download Token.py</a>

```python
Token = TypedDict("Token", {
    "text": "str",
    "after": "str",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Token.swift" href="/reference/models/Token.swift">Download Token.swift</a>

```swift
/// A single token with its exact trailing separator.
public struct Token: Codable, Equatable, Sendable {
    /// Token text without normalization.
    public var text: String
    /// Exact following whitespace or punctuation.
    public var after: String

    public init(text: String, after: String) {
        self.text = text
        self.after = after
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Token.kt" href="/reference/models/Token.kt">Download Token.kt</a>

```kotlin
@Serializable
data class Token(
    val `text`: String,
    val `after`: String,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Token.cs" href="/reference/models/Token.cs">Download Token.cs</a>

```csharp
public record Token
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
}
```

</Tab>
</Tabs>
