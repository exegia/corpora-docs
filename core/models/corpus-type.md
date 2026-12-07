# CorpusType (https://docs.exegia.co/core/models/corpus-type)

## Values [#values]

`text` · `web` · `parallel` · `speech` · `docs`

**Used by** [CorpusDescriptor](/core/models/corpus-descriptor), [CorpusDocument](/core/models/corpus-document)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusType.ts" href="/reference/models/CorpusType.ts">Download CorpusType.ts</a>

```typescript
/** Manifest type in the corpora-py contract. */
export type CorpusType = "text" | "web" | "parallel" | "speech" | "docs"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusType.rs" href="/reference/models/CorpusType.rs">Download CorpusType.rs</a>

```rust
/// Manifest type in the corpora-py contract.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CorpusType {
    /// `text`
    #[serde(rename = "text")]
    Text,
    /// `web`
    #[serde(rename = "web")]
    Web,
    /// `parallel`
    #[serde(rename = "parallel")]
    Parallel,
    /// `speech`
    #[serde(rename = "speech")]
    Speech,
    /// `docs`
    #[serde(rename = "docs")]
    Docs,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusType.py" href="/reference/models/CorpusType.py">Download CorpusType.py</a>

```python
type CorpusType = Literal["text", "web", "parallel", "speech", "docs"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusType.swift" href="/reference/models/CorpusType.swift">Download CorpusType.swift</a>

```swift
/// Manifest type in the corpora-py contract.
public enum CorpusType: String, Codable, Equatable, Sendable {
    case text = "text"
    case web = "web"
    case parallel = "parallel"
    case speech = "speech"
    case docs = "docs"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusType.kt" href="/reference/models/CorpusType.kt">Download CorpusType.kt</a>

```kotlin
@Serializable
enum class CorpusType {
    @SerialName("text") Text,
    @SerialName("web") Web,
    @SerialName("parallel") Parallel,
    @SerialName("speech") Speech,
    @SerialName("docs") Docs
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusType.cs" href="/reference/models/CorpusType.cs">Download CorpusType.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<CorpusType>))]
public enum CorpusType
{
    [JsonStringEnumMemberName("text")] Text,
    [JsonStringEnumMemberName("web")] Web,
    [JsonStringEnumMemberName("parallel")] Parallel,
    [JsonStringEnumMemberName("speech")] Speech,
    [JsonStringEnumMemberName("docs")] Docs
}
```

</Tab>
</Tabs>
