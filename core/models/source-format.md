# SourceFormat (https://docs.exegia.co/core/models/source-format)

## Values [#values]

`epub` · `html` · `tei` · `pdf` · `plain` · `tf_zip` · `tei_zip`

**Used by** [CorpusManifest](/core/models/corpus-manifest)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="SourceFormat.ts" href="/reference/models/SourceFormat.ts">Download SourceFormat.ts</a>

```typescript
/** Formats the conversion service accepts; .xml routes to tei (corpora-py#105). */
export type SourceFormat = "epub" | "html" | "tei" | "pdf" | "plain" | "tf_zip" | "tei_zip"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="SourceFormat.rs" href="/reference/models/SourceFormat.rs">Download SourceFormat.rs</a>

```rust
/// Formats the conversion service accepts; .xml routes to tei (corpora-py#105).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum SourceFormat {
    /// `epub`
    #[serde(rename = "epub")]
    Epub,
    /// `html`
    #[serde(rename = "html")]
    Html,
    /// `tei`
    #[serde(rename = "tei")]
    Tei,
    /// `pdf`
    #[serde(rename = "pdf")]
    Pdf,
    /// `plain`
    #[serde(rename = "plain")]
    Plain,
    /// `tf_zip`
    #[serde(rename = "tf_zip")]
    TfZip,
    /// `tei_zip`
    #[serde(rename = "tei_zip")]
    TeiZip,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="SourceFormat.py" href="/reference/models/SourceFormat.py">Download SourceFormat.py</a>

```python
type SourceFormat = Literal["epub", "html", "tei", "pdf", "plain", "tf_zip", "tei_zip"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="SourceFormat.swift" href="/reference/models/SourceFormat.swift">Download SourceFormat.swift</a>

```swift
/// Formats the conversion service accepts; .xml routes to tei (corpora-py#105).
public enum SourceFormat: String, Codable, Equatable, Sendable {
    case epub = "epub"
    case html = "html"
    case tei = "tei"
    case pdf = "pdf"
    case plain = "plain"
    case tfZip = "tf_zip"
    case teiZip = "tei_zip"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="SourceFormat.kt" href="/reference/models/SourceFormat.kt">Download SourceFormat.kt</a>

```kotlin
@Serializable
enum class SourceFormat {
    @SerialName("epub") Epub,
    @SerialName("html") Html,
    @SerialName("tei") Tei,
    @SerialName("pdf") Pdf,
    @SerialName("plain") Plain,
    @SerialName("tf_zip") TfZip,
    @SerialName("tei_zip") TeiZip
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="SourceFormat.cs" href="/reference/models/SourceFormat.cs">Download SourceFormat.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<SourceFormat>))]
public enum SourceFormat
{
    [JsonStringEnumMemberName("epub")] Epub,
    [JsonStringEnumMemberName("html")] Html,
    [JsonStringEnumMemberName("tei")] Tei,
    [JsonStringEnumMemberName("pdf")] Pdf,
    [JsonStringEnumMemberName("plain")] Plain,
    [JsonStringEnumMemberName("tf_zip")] TfZip,
    [JsonStringEnumMemberName("tei_zip")] TeiZip
}
```

</Tab>
</Tabs>
