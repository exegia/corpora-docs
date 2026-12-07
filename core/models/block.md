# Block (https://docs.exegia.co/core/models/block)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `NodeId` | Identity within the document. |
| `kind` | `String` | Namespaced semantic role, such as text:paragraph or manuscript:line. |
| `text` | `String` | Canonical text to which byte offsets apply. |
| `metadata` | `Metadata` | Descriptive properties. |

**Depends on** [Metadata](/core/models/metadata), [NodeId](/core/models/node-id)

**Used by** [Node](/core/models/node)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Block.ts" href="/reference/models/Block.ts">Download Block.ts</a>

```typescript
/** Leaf content node carrying canonical text. */
export interface Block {
  /** Identity within the document. */
  id: number
  /** Namespaced semantic role, such as text:paragraph or manuscript:line. */
  kind: string
  /** Canonical text to which byte offsets apply. */
  text: string
  /** Descriptive properties. */
  metadata: Metadata
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Block.rs" href="/reference/models/Block.rs">Download Block.rs</a>

```rust
/// Leaf content node carrying canonical text.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Block {
    /// Identity within the document.
    pub id: u64,
    /// Namespaced semantic role, such as text:paragraph or manuscript:line.
    pub kind: String,
    /// Canonical text to which byte offsets apply.
    pub text: String,
    /// Descriptive properties.
    pub metadata: Metadata,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Block.py" href="/reference/models/Block.py">Download Block.py</a>

```python
Block = TypedDict("Block", {
    "id": "int",
    "kind": "str",
    "text": "str",
    "metadata": "Metadata",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Block.swift" href="/reference/models/Block.swift">Download Block.swift</a>

```swift
/// Leaf content node carrying canonical text.
public struct Block: Codable, Equatable, Sendable {
    /// Identity within the document.
    public var id: UInt64
    /// Namespaced semantic role, such as text:paragraph or manuscript:line.
    public var kind: String
    /// Canonical text to which byte offsets apply.
    public var text: String
    /// Descriptive properties.
    public var metadata: Metadata

    public init(id: UInt64, kind: String, text: String, metadata: Metadata) {
        self.id = id
        self.kind = kind
        self.text = text
        self.metadata = metadata
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Block.kt" href="/reference/models/Block.kt">Download Block.kt</a>

```kotlin
@SerialName("block")
@Serializable
data class Block(
    val `id`: ULong,
    val `kind`: String,
    val `text`: String,
    val `metadata`: Metadata,
) : Node
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Block.cs" href="/reference/models/Block.cs">Download Block.cs</a>

```csharp
public record Block : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}
```

</Tab>
</Tabs>
