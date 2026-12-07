# CorpusSource (https://docs.exegia.co/core/models/corpus-source)

## Values [#values]

`upload` · `huggingface`

**Used by** [CorpusDocument](/core/models/corpus-document)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusSource.ts" href="/reference/models/CorpusSource.ts">Download CorpusSource.ts</a>

```typescript
/** Origin of a corpus document. */
export type CorpusSource = "upload" | "huggingface"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusSource.rs" href="/reference/models/CorpusSource.rs">Download CorpusSource.rs</a>

```rust
/// Origin of a corpus document.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CorpusSource {
    /// `upload`
    #[serde(rename = "upload")]
    Upload,
    /// `huggingface`
    #[serde(rename = "huggingface")]
    Huggingface,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusSource.py" href="/reference/models/CorpusSource.py">Download CorpusSource.py</a>

```python
type CorpusSource = Literal["upload", "huggingface"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusSource.swift" href="/reference/models/CorpusSource.swift">Download CorpusSource.swift</a>

```swift
/// Origin of a corpus document.
public enum CorpusSource: String, Codable, Equatable, Sendable {
    case upload = "upload"
    case huggingface = "huggingface"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusSource.kt" href="/reference/models/CorpusSource.kt">Download CorpusSource.kt</a>

```kotlin
@Serializable
enum class CorpusSource {
    @SerialName("upload") Upload,
    @SerialName("huggingface") Huggingface
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusSource.cs" href="/reference/models/CorpusSource.cs">Download CorpusSource.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<CorpusSource>))]
public enum CorpusSource
{
    [JsonStringEnumMemberName("upload")] Upload,
    [JsonStringEnumMemberName("huggingface")] Huggingface
}
```

</Tab>
</Tabs>
