# Section (https://docs.exegia.co/core/models/section)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `NodeId` | Identity within the document. |
| `kind` | `String` | Namespaced semantic role, such as bible:chapter or paper:section. |
| `title` | `String?` | Optional display title. |
| `children` | `Node[]` | Ordered nested sections and blocks. |
| `metadata` | `Metadata` | Descriptive properties. |

**Depends on** [Metadata](/core/models/metadata), [Node](/core/models/node), [NodeId](/core/models/node-id)

**Used by** [Node](/core/models/node)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="Section.ts" href="/reference/models/Section.ts">Download Section.ts</a>

```typescript
/** Structural node containing ordered children. */
export interface Section {
  /** Identity within the document. */
  id: number
  /** Namespaced semantic role, such as bible:chapter or paper:section. */
  kind: string
  /** Optional display title. */
  title: string | null
  /** Ordered nested sections and blocks. */
  children: Node[]
  /** Descriptive properties. */
  metadata: Metadata
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="Section.rs" href="/reference/models/Section.rs">Download Section.rs</a>

```rust
/// Structural node containing ordered children.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Section {
    /// Identity within the document.
    pub id: u64,
    /// Namespaced semantic role, such as bible:chapter or paper:section.
    pub kind: String,
    /// Optional display title.
    pub title: Option<String>,
    /// Ordered nested sections and blocks.
    pub children: Vec<Node>,
    /// Descriptive properties.
    pub metadata: Metadata,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="Section.py" href="/reference/models/Section.py">Download Section.py</a>

```python
Section = TypedDict("Section", {
    "id": "int",
    "kind": "str",
    "title": "str | None",
    "children": "list[Node]",
    "metadata": "Metadata",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="Section.swift" href="/reference/models/Section.swift">Download Section.swift</a>

```swift
/// Structural node containing ordered children.
public struct Section: Codable, Equatable, Sendable {
    /// Identity within the document.
    public var id: UInt64
    /// Namespaced semantic role, such as bible:chapter or paper:section.
    public var kind: String
    /// Optional display title.
    public var title: String?
    /// Ordered nested sections and blocks.
    public var children: [Node]
    /// Descriptive properties.
    public var metadata: Metadata

    public init(id: UInt64, kind: String, title: String? = nil, children: [Node], metadata: Metadata) {
        self.id = id
        self.kind = kind
        self.title = title
        self.children = children
        self.metadata = metadata
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="Section.kt" href="/reference/models/Section.kt">Download Section.kt</a>

```kotlin
@SerialName("section")
@Serializable
data class Section(
    val `id`: ULong,
    val `kind`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
) : Node
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="Section.cs" href="/reference/models/Section.cs">Download Section.cs</a>

```csharp
public record Section : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}
```

</Tab>
</Tabs>
