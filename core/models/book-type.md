# BookType (https://docs.exegia.co/core/models/book-type)

## Values [#values]

`bible` · `commentary` · `lexicon` · `biography` · `review` · `manuscript` · `tanakh` · `quran` · `apocrypha` · `regular`

**Used by** [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="BookType.ts" href="/reference/models/BookType.ts">Download BookType.ts</a>

```typescript
/** Classification of textual works. */
export type BookType = "bible" | "commentary" | "lexicon" | "biography" | "review" | "manuscript" | "tanakh" | "quran" | "apocrypha" | "regular"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="BookType.rs" href="/reference/models/BookType.rs">Download BookType.rs</a>

```rust
/// Classification of textual works.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum BookType {
    /// `bible`
    #[serde(rename = "bible")]
    Bible,
    /// `commentary`
    #[serde(rename = "commentary")]
    Commentary,
    /// `lexicon`
    #[serde(rename = "lexicon")]
    Lexicon,
    /// `biography`
    #[serde(rename = "biography")]
    Biography,
    /// `review`
    #[serde(rename = "review")]
    Review,
    /// `manuscript`
    #[serde(rename = "manuscript")]
    Manuscript,
    /// `tanakh`
    #[serde(rename = "tanakh")]
    Tanakh,
    /// `quran`
    #[serde(rename = "quran")]
    Quran,
    /// `apocrypha`
    #[serde(rename = "apocrypha")]
    Apocrypha,
    /// `regular`
    #[serde(rename = "regular")]
    Regular,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="BookType.py" href="/reference/models/BookType.py">Download BookType.py</a>

```python
type BookType = Literal["bible", "commentary", "lexicon", "biography", "review", "manuscript", "tanakh", "quran", "apocrypha", "regular"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="BookType.swift" href="/reference/models/BookType.swift">Download BookType.swift</a>

```swift
/// Classification of textual works.
public enum BookType: String, Codable, Equatable, Sendable {
    case bible = "bible"
    case commentary = "commentary"
    case lexicon = "lexicon"
    case biography = "biography"
    case review = "review"
    case manuscript = "manuscript"
    case tanakh = "tanakh"
    case quran = "quran"
    case apocrypha = "apocrypha"
    case regular = "regular"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="BookType.kt" href="/reference/models/BookType.kt">Download BookType.kt</a>

```kotlin
@Serializable
enum class BookType {
    @SerialName("bible") Bible,
    @SerialName("commentary") Commentary,
    @SerialName("lexicon") Lexicon,
    @SerialName("biography") Biography,
    @SerialName("review") Review,
    @SerialName("manuscript") Manuscript,
    @SerialName("tanakh") Tanakh,
    @SerialName("quran") Quran,
    @SerialName("apocrypha") Apocrypha,
    @SerialName("regular") Regular
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="BookType.cs" href="/reference/models/BookType.cs">Download BookType.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<BookType>))]
public enum BookType
{
    [JsonStringEnumMemberName("bible")] Bible,
    [JsonStringEnumMemberName("commentary")] Commentary,
    [JsonStringEnumMemberName("lexicon")] Lexicon,
    [JsonStringEnumMemberName("biography")] Biography,
    [JsonStringEnumMemberName("review")] Review,
    [JsonStringEnumMemberName("manuscript")] Manuscript,
    [JsonStringEnumMemberName("tanakh")] Tanakh,
    [JsonStringEnumMemberName("quran")] Quran,
    [JsonStringEnumMemberName("apocrypha")] Apocrypha,
    [JsonStringEnumMemberName("regular")] Regular
}
```

</Tab>
</Tabs>
