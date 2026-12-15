# DocumentType (https://docs.exegia.co/core/models/document-type)

## Values [#values]

`book` · `scripture` · `document` · `letter`

**Used by** [CorpusManifest](/core/models/corpus-manifest), [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="DocumentType.ts" href="/reference/models/DocumentType.ts">Download DocumentType.ts</a>

```typescript
/** Document type that drives conversion. Each value names a data file in contracts/document-types/v1/. */
export type DocumentType = "book" | "scripture" | "document" | "letter"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="DocumentType.rs" href="/reference/models/DocumentType.rs">Download DocumentType.rs</a>

```rust
/// Document type that drives conversion. Each value names a data file in contracts/document-types/v1/.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum DocumentType {
    /// `book`
    #[serde(rename = "book")]
    Book,
    /// `scripture`
    #[serde(rename = "scripture")]
    Scripture,
    /// `document`
    #[serde(rename = "document")]
    Document,
    /// `letter`
    #[serde(rename = "letter")]
    Letter,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="DocumentType.py" href="/reference/models/DocumentType.py">Download DocumentType.py</a>

```python
type DocumentType = Literal["book", "scripture", "document", "letter"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="DocumentType.swift" href="/reference/models/DocumentType.swift">Download DocumentType.swift</a>

```swift
/// Document type that drives conversion. Each value names a data file in contracts/document-types/v1/.
public enum DocumentType: String, Codable, Equatable, Sendable {
    case book = "book"
    case scripture = "scripture"
    case document = "document"
    case letter = "letter"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="DocumentType.kt" href="/reference/models/DocumentType.kt">Download DocumentType.kt</a>

```kotlin
@Serializable
enum class DocumentType {
    @SerialName("book") Book,
    @SerialName("scripture") Scripture,
    @SerialName("document") Document,
    @SerialName("letter") Letter
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="DocumentType.cs" href="/reference/models/DocumentType.cs">Download DocumentType.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<DocumentType>))]
public enum DocumentType
{
    [JsonStringEnumMemberName("book")] Book,
    [JsonStringEnumMemberName("scripture")] Scripture,
    [JsonStringEnumMemberName("document")] Document,
    [JsonStringEnumMemberName("letter")] Letter
}
```

</Tab>
</Tabs>
