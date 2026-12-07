# InlineKind (https://docs.exegia.co/core/models/inline-kind)

## Values [#values]

`emphasis` · `strong` · `quote` · `note` · `reference` · `foreign` · `term` · `correction` · `supplied` · `unclear` · `other`

**Used by** [InlineMarkup](/core/models/inline-markup)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="InlineKind.ts" href="/reference/models/InlineKind.ts">Download InlineKind.ts</a>

```typescript
/** Neutral semantic classification of source inline markup. */
export type InlineKind = "emphasis" | "strong" | "quote" | "note" | "reference" | "foreign" | "term" | "correction" | "supplied" | "unclear" | "other"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="InlineKind.rs" href="/reference/models/InlineKind.rs">Download InlineKind.rs</a>

```rust
/// Neutral semantic classification of source inline markup.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum InlineKind {
    /// `emphasis`
    #[serde(rename = "emphasis")]
    Emphasis,
    /// `strong`
    #[serde(rename = "strong")]
    Strong,
    /// `quote`
    #[serde(rename = "quote")]
    Quote,
    /// `note`
    #[serde(rename = "note")]
    Note,
    /// `reference`
    #[serde(rename = "reference")]
    Reference,
    /// `foreign`
    #[serde(rename = "foreign")]
    Foreign,
    /// `term`
    #[serde(rename = "term")]
    Term,
    /// `correction`
    #[serde(rename = "correction")]
    Correction,
    /// `supplied`
    #[serde(rename = "supplied")]
    Supplied,
    /// `unclear`
    #[serde(rename = "unclear")]
    Unclear,
    /// `other`
    #[serde(rename = "other")]
    Other,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="InlineKind.py" href="/reference/models/InlineKind.py">Download InlineKind.py</a>

```python
type InlineKind = Literal["emphasis", "strong", "quote", "note", "reference", "foreign", "term", "correction", "supplied", "unclear", "other"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="InlineKind.swift" href="/reference/models/InlineKind.swift">Download InlineKind.swift</a>

```swift
/// Neutral semantic classification of source inline markup.
public enum InlineKind: String, Codable, Equatable, Sendable {
    case emphasis = "emphasis"
    case strong = "strong"
    case quote = "quote"
    case note = "note"
    case reference = "reference"
    case foreign = "foreign"
    case term = "term"
    case correction = "correction"
    case supplied = "supplied"
    case unclear = "unclear"
    case other = "other"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="InlineKind.kt" href="/reference/models/InlineKind.kt">Download InlineKind.kt</a>

```kotlin
@Serializable
enum class InlineKind {
    @SerialName("emphasis") Emphasis,
    @SerialName("strong") Strong,
    @SerialName("quote") Quote,
    @SerialName("note") Note,
    @SerialName("reference") Reference,
    @SerialName("foreign") Foreign,
    @SerialName("term") Term,
    @SerialName("correction") Correction,
    @SerialName("supplied") Supplied,
    @SerialName("unclear") Unclear,
    @SerialName("other") Other
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="InlineKind.cs" href="/reference/models/InlineKind.cs">Download InlineKind.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<InlineKind>))]
public enum InlineKind
{
    [JsonStringEnumMemberName("emphasis")] Emphasis,
    [JsonStringEnumMemberName("strong")] Strong,
    [JsonStringEnumMemberName("quote")] Quote,
    [JsonStringEnumMemberName("note")] Note,
    [JsonStringEnumMemberName("reference")] Reference,
    [JsonStringEnumMemberName("foreign")] Foreign,
    [JsonStringEnumMemberName("term")] Term,
    [JsonStringEnumMemberName("correction")] Correction,
    [JsonStringEnumMemberName("supplied")] Supplied,
    [JsonStringEnumMemberName("unclear")] Unclear,
    [JsonStringEnumMemberName("other")] Other
}
```

</Tab>
</Tabs>
