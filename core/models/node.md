# Node (https://docs.exegia.co/core/models/node)

**Depends on** [Block](/core/models/block), [Section](/core/models/section)

**Used by** [Document](/core/models/document), [Section](/core/models/section)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Node.ts" href="/reference/models/Node.ts">Download Node.ts</a>

```typescript
/** A document content node: a structural section or a leaf block. */
export type Node = ({ type: "section" } & Section) | ({ type: "block" } & Block)
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Node.rs" href="/reference/models/Node.rs">Download Node.rs</a>

```rust
/// A document content node: a structural section or a leaf block.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
#[serde(tag = "type", rename_all = "snake_case")]
pub enum Node {
    /// A `Section` node.
    Section(Section),
    /// A `Block` node.
    Block(Block),
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Node.py" href="/reference/models/Node.py">Download Node.py</a>

```python
class TaggedSection(Section):
    type: Literal["section"]

class TaggedBlock(Block):
    type: Literal["block"]

type Node = TaggedSection | TaggedBlock
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Node.swift" href="/reference/models/Node.swift">Download Node.swift</a>

```swift
/// A document content node: a structural section or a leaf block.
public enum Node: Codable, Equatable, Sendable {
    case section(Section)
    case block(Block)

    private enum CodingKeys: String, CodingKey { case type }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        switch try container.decode(String.self, forKey: .type) {
        case "section": self = .section(try Section(from: decoder))
        case "block": self = .block(try Block(from: decoder))
        case let tag:
            throw DecodingError.dataCorruptedError(forKey: .type, in: container, debugDescription: "unknown Node type \(tag)")
        }
    }

    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        switch self {
        case .section(let value):
            try container.encode("section", forKey: .type)
            try value.encode(to: encoder)
        case .block(let value):
            try container.encode("block", forKey: .type)
            try value.encode(to: encoder)
        }
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Node.kt" href="/reference/models/Node.kt">Download Node.kt</a>

```kotlin
@Serializable
sealed interface Node
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Node.cs" href="/reference/models/Node.cs">Download Node.cs</a>

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Section), "section")]
[JsonDerivedType(typeof(Block), "block")]
public abstract record Node;
```

</Tab>
</Tabs>
