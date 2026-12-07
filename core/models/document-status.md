# DocumentStatus (https://docs.exegia.co/core/models/document-status)

## Values [#values]

`uploaded` · `converted`

**Used by** [CorpusDocument](/core/models/corpus-document)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="DocumentStatus.ts" href="/reference/models/DocumentStatus.ts">Download DocumentStatus.ts</a>

```typescript
/** Processing status of a corpus document. */
export type DocumentStatus = "uploaded" | "converted"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="DocumentStatus.rs" href="/reference/models/DocumentStatus.rs">Download DocumentStatus.rs</a>

```rust
/// Processing status of a corpus document.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum DocumentStatus {
    /// `uploaded`
    #[serde(rename = "uploaded")]
    Uploaded,
    /// `converted`
    #[serde(rename = "converted")]
    Converted,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="DocumentStatus.py" href="/reference/models/DocumentStatus.py">Download DocumentStatus.py</a>

```python
type DocumentStatus = Literal["uploaded", "converted"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="DocumentStatus.swift" href="/reference/models/DocumentStatus.swift">Download DocumentStatus.swift</a>

```swift
/// Processing status of a corpus document.
public enum DocumentStatus: String, Codable, Equatable, Sendable {
    case uploaded = "uploaded"
    case converted = "converted"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="DocumentStatus.kt" href="/reference/models/DocumentStatus.kt">Download DocumentStatus.kt</a>

```kotlin
@Serializable
enum class DocumentStatus {
    @SerialName("uploaded") Uploaded,
    @SerialName("converted") Converted
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="DocumentStatus.cs" href="/reference/models/DocumentStatus.cs">Download DocumentStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<DocumentStatus>))]
public enum DocumentStatus
{
    [JsonStringEnumMemberName("uploaded")] Uploaded,
    [JsonStringEnumMemberName("converted")] Converted
}
```

</Tab>
</Tabs>
